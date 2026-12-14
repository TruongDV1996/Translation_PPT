using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using PPTTranslator.Core.Models;

namespace PPTTranslator.Core.Services
{
    public class OpenAITranslationService : ITranslationService
    {
        private static readonly HttpClient HttpClient = new HttpClient();
        private static readonly SemaphoreSlim RequestGate = new SemaphoreSlim(1, 1);
        private static DateTime LastRequestUtc = DateTime.MinValue;
        private static readonly TimeSpan MinimumRequestInterval = TimeSpan.FromSeconds(13);
        private static readonly string[] ApiVersions = { "v1", "v1beta" };
        private static readonly string[] ModelCandidates =
        {
            "gemini-3.6-flash",
            "gemini-3.1-pro",
            "gemini-2.0-flash",
            "gemini-1.5-flash-latest",
            "gemini-1.5-flash"
        };
        private const string EndpointTemplate = "https://generativelanguage.googleapis.com/{0}/models/{1}:generateContent?key={2}";
        private readonly string _apiKey;
        private readonly JavaScriptSerializer _serializer;

        public OpenAITranslationService(string apiKey)
        {
            _apiKey = apiKey ?? string.Empty;
            _serializer = new JavaScriptSerializer();
        }

        public async Task<TranslationServiceResult> TranslateAsync(
            string text,
            string sourceLanguage,
            string targetLanguage,
            IReadOnlyList<string> highlightedTerms,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(text))
            {
                return new TranslationServiceResult { TranslatedText = string.Empty };
            }

            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                throw new InvalidOperationException("Gemini API key is required.");
            }

            var request = BuildTranslateRequest(text, sourceLanguage, targetLanguage, highlightedTerms);

            var json = _serializer.Serialize(request);
            try
            {
                var responseContent = await SendWithModelFallbackAsync(json, cancellationToken);
                var parsed = _serializer.Deserialize<GeminiResponse>(responseContent);
                var result = ParseTranslationPayload(parsed?.candidates?[0]?.content?.parts?[0]?.text);
                if (string.IsNullOrWhiteSpace(result.TranslatedText))
                {
                    throw new InvalidOperationException("Gemini response does not contain translated text.");
                }

                return result;
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw new TimeoutException("Gemini request timed out. Please retry.");
            }
        }

        private async Task<string> SendWithModelFallbackAsync(string json, CancellationToken cancellationToken)
        {
            string latestNotFoundError = null;
            foreach (var apiVersion in ApiVersions)
            {
                foreach (var model in ModelCandidates)
                {
                    var result = await SendWithRetryAsync(json, apiVersion, model, cancellationToken);
                    if (result.IsSuccess)
                    {
                        return result.Body;
                    }

                    if (result.ModelNotFound)
                    {
                        latestNotFoundError = result.ErrorMessage;
                        continue;
                    }
                }
            }

            throw new InvalidOperationException(
                "No available Gemini model was found for generateContent. " +
                "Please verify API key access and model availability. " +
                (latestNotFoundError ?? string.Empty));
        }

        private TranslationServiceResult ParseTranslationPayload(string rawText)
        {
            if (string.IsNullOrWhiteSpace(rawText))
            {
                return new TranslationServiceResult { TranslatedText = string.Empty };
            }

            var cleaned = rawText.Trim();
            cleaned = cleaned.Replace("```json", string.Empty).Replace("```", string.Empty).Trim();

            var translatedMatch = Regex.Match(
                cleaned,
                "\"translated_content\"\\s*:\\s*\"(?<value>(?:\\\\.|[^\"])*)\"",
                RegexOptions.Singleline);

            if (translatedMatch.Success)
            {
                var escaped = translatedMatch.Groups["value"].Value;
                var translated = Regex.Unescape(escaped).Trim();
                var highlighted = ParseHighlightedTerms(cleaned);
                return new TranslationServiceResult
                {
                    TranslatedText = translated,
                    HighlightedTerms = highlighted
                };
            }

            return new TranslationServiceResult
            {
                TranslatedText = cleaned,
                HighlightedTerms = new List<string>()
            };
        }

        private static List<string> ParseHighlightedTerms(string jsonText)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(jsonText))
            {
                return result;
            }

            var arrayMatch = Regex.Match(
                jsonText,
                "\"highlighted_terms\"\\s*:\\s*\\[(?<arr>.*?)\\]",
                RegexOptions.Singleline);

            if (!arrayMatch.Success)
            {
                return result;
            }

            var arrContent = arrayMatch.Groups["arr"].Value;
            var itemMatches = Regex.Matches(arrContent, "\"(?<v>(?:\\\\.|[^\"])*)\"", RegexOptions.Singleline);
            for (var i = 0; i < itemMatches.Count; i++)
            {
                var value = Regex.Unescape(itemMatches[i].Groups["v"].Value).Trim();
                if (!string.IsNullOrWhiteSpace(value) && !result.Contains(value, StringComparer.OrdinalIgnoreCase))
                {
                    result.Add(value);
                }
            }

            return result;
        }

        private GeminiRequest BuildTranslateRequest(
            string text,
            string sourceLanguage,
            string targetLanguage,
            IReadOnlyList<string> highlightedTerms)
        {
            var normalizedHighlightedTerms = highlightedTerms == null
                ? new List<string>()
                : highlightedTerms
                    .Where(t => !string.IsNullOrWhiteSpace(t))
                    .Select(t => t.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

            var payload = new TranslationContextPayload
            {
                original_content = text,
                translated_content = string.Empty,
                highlighted_terms = normalizedHighlightedTerms
            };

            var payloadJson = _serializer.Serialize(payload);
            return new GeminiRequest
            {
                contents = new List<GeminiContent>
                {
                    new GeminiContent
                    {
                        parts = new List<GeminiPart>
                        {
                            new GeminiPart
                            {
                                text =
                                    $"You are a translation service.\n" +
                                    $"Translate from {sourceLanguage} to {targetLanguage}.\n" +
                                    "Input JSON contains original_content, translated_content (empty), and highlighted_terms.\n" +
                                    "Return ONLY JSON with this schema: " +
                                    "{\"original_content\":\"...\",\"translated_content\":\"...\",\"highlighted_terms\":[\"...\"]}.\n" +
                                    "Preserve highlighted_terms as translated terms aligned with translated_content.\n" +
                                    payloadJson
                            }
                        }
                    }
                },
                generationConfig = new GeminiGenerationConfig
                {
                    temperature = 0.05m,
                    topP = 0.95m
                }
            };
        }

        private async Task<GeminiCallResult> SendWithRetryAsync(string json, string apiVersion, string model, CancellationToken cancellationToken)
        {
            const int maxAttempts = 6;
            var endpoint = string.Format(
                EndpointTemplate,
                apiVersion,
                model,
                Uri.EscapeDataString(_apiKey));

            for (var attempt = 1; attempt <= maxAttempts; attempt++)
            {
                await WaitForRequestSlotAsync(cancellationToken);

                using (var request = new HttpRequestMessage(HttpMethod.Post, endpoint))
                {
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                    using (var response = await HttpClient.SendAsync(request, cancellationToken))
                    {
                        var body = await response.Content.ReadAsStringAsync();
                        if (response.IsSuccessStatusCode)
                        {
                            return GeminiCallResult.Success(body);
                        }

                        if (response.StatusCode == HttpStatusCode.NotFound)
                        {
                            return GeminiCallResult.NotFound(
                                $"Tried {apiVersion}/{model}: {(int)response.StatusCode} {response.ReasonPhrase}. {body}");
                        }

                        if ((int)response.StatusCode == 429)
                        {
                            if (attempt == maxAttempts)
                            {
                                throw new InvalidOperationException($"Gemini API call failed: {(int)response.StatusCode} {response.ReasonPhrase}. {body}");
                            }

                            var retryDelay = GetRetryDelay(response, body) ?? TimeSpan.FromSeconds(20);
                            await Task.Delay(retryDelay, cancellationToken);
                            continue;
                        }

                        if (!ShouldRetry(response.StatusCode) || attempt == maxAttempts)
                        {
                            throw new InvalidOperationException($"Gemini API call failed: {(int)response.StatusCode} {response.ReasonPhrase}. {body}");
                        }
                    }
                }

                await Task.Delay(TimeSpan.FromMilliseconds(500 * attempt), cancellationToken);
            }

            throw new InvalidOperationException("Gemini API call failed after retries.");
        }

        private static async Task WaitForRequestSlotAsync(CancellationToken cancellationToken)
        {
            await RequestGate.WaitAsync(cancellationToken);
            try
            {
                var waitTime = (LastRequestUtc + MinimumRequestInterval) - DateTime.UtcNow;
                if (waitTime > TimeSpan.Zero)
                {
                    await Task.Delay(waitTime, cancellationToken);
                }

                LastRequestUtc = DateTime.UtcNow;
            }
            finally
            {
                RequestGate.Release();
            }
        }

        private static TimeSpan? GetRetryDelay(HttpResponseMessage response, string body)
        {
            if (response.Headers != null && response.Headers.RetryAfter != null)
            {
                if (response.Headers.RetryAfter.Delta.HasValue && response.Headers.RetryAfter.Delta.Value > TimeSpan.Zero)
                {
                    return response.Headers.RetryAfter.Delta.Value;
                }
            }

            var retryInfoMatch = Regex.Match(body ?? string.Empty, "\"retryDelay\"\\s*:\\s*\"(?<sec>\\d+)s\"");
            if (retryInfoMatch.Success)
            {
                int seconds;
                if (int.TryParse(retryInfoMatch.Groups["sec"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out seconds))
                {
                    return TimeSpan.FromSeconds(Math.Max(seconds, 1));
                }
            }

            var messageMatch = Regex.Match(body ?? string.Empty, "Please retry in\\s+(?<value>[0-9]+(\\.[0-9]+)?)s", RegexOptions.IgnoreCase);
            if (messageMatch.Success)
            {
                double seconds;
                if (double.TryParse(messageMatch.Groups["value"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out seconds))
                {
                    return TimeSpan.FromSeconds(Math.Max(seconds, 1));
                }
            }

            return null;
        }

        private static bool ShouldRetry(HttpStatusCode statusCode)
        {
            return statusCode == HttpStatusCode.GatewayTimeout
                || statusCode == HttpStatusCode.RequestTimeout
                || (int)statusCode >= 500;
        }

        private class GeminiCallResult
        {
            public bool IsSuccess { get; private set; }
            public bool ModelNotFound { get; private set; }
            public string Body { get; private set; }
            public string ErrorMessage { get; private set; }

            public static GeminiCallResult Success(string body)
            {
                return new GeminiCallResult { IsSuccess = true, Body = body };
            }

            public static GeminiCallResult NotFound(string errorMessage)
            {
                return new GeminiCallResult { ModelNotFound = true, ErrorMessage = errorMessage };
            }
        }

        private class GeminiRequest
        {
            public List<GeminiContent> contents { get; set; }
            public GeminiGenerationConfig generationConfig { get; set; }
        }

        private class GeminiContent
        {
            public List<GeminiPart> parts { get; set; }
        }

        private class GeminiPart
        {
            public string text { get; set; }
        }

        private class GeminiGenerationConfig
        {
            public decimal temperature { get; set; }
            public decimal topP { get; set; }
        }

        private class GeminiResponse
        {
            public List<GeminiCandidate> candidates { get; set; }
        }

        private class GeminiCandidate
        {
            public GeminiContent content { get; set; }
        }

        private class TranslationContextPayload
        {
            public string original_content { get; set; }
            public string translated_content { get; set; }
            public List<string> highlighted_terms { get; set; }
        }
    }
}
