using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using PPTTranslator.Core.Models;
using System.Linq;

namespace PPTTranslator.Core.Services
{
    public class DeepLTranslationService : ITranslationService
    {
        private static readonly HttpClient HttpClient = new HttpClient();
        private const string Endpoint = "https://api-free.deepl.com/v2/translate";
        private readonly string _apiKey;
        private readonly JavaScriptSerializer _serializer;

        public DeepLTranslationService(string apiKey)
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
                return new TranslationServiceResult
                {
                    TranslatedText = string.Empty,
                    HighlightedTerms = new List<string>()
                };
            }

            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                throw new InvalidOperationException("DeepL API key is required.");
            }

            var sourceCode = NormalizeLanguageCode(sourceLanguage, "VI");
            var targetCode = NormalizeLanguageCode(targetLanguage, "EN");

            using (var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                linkedCts.CancelAfter(TimeSpan.FromSeconds(60));
                var translatedValues = await SendWithRetryAsync(new[] { text }, sourceCode, targetCode, linkedCts.Token);
                if (translatedValues.Count == 0 || string.IsNullOrWhiteSpace(translatedValues[0]))
                {
                    throw new InvalidOperationException("DeepL response does not contain translated text.");
                }

                return new TranslationServiceResult
                {
                    TranslatedText = translatedValues[0].Trim(),
                    HighlightedTerms = new List<string>()
                };
            }
        }

        private async Task<List<string>> SendWithRetryAsync(
            IReadOnlyList<string> texts,
            string sourceCode,
            string targetCode,
            CancellationToken cancellationToken)
        {
            const int maxAttempts = 3;
            for (var attempt = 1; attempt <= maxAttempts; attempt++)
            {
                var postFields = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("source_lang", sourceCode),
                    new KeyValuePair<string, string>("target_lang", targetCode)
                };

                foreach (var value in texts)
                {
                    postFields.Add(new KeyValuePair<string, string>("text", value));
                }

                using (var content = new FormUrlEncodedContent(postFields))
                using (var request = new HttpRequestMessage(HttpMethod.Post, Endpoint))
                {
                    request.Headers.TryAddWithoutValidation("Authorization", "DeepL-Auth-Key " + _apiKey);
                    request.Content = content;

                    using (var response = await HttpClient.SendAsync(request, cancellationToken))
                    {
                        var body = await response.Content.ReadAsStringAsync();
                        if (response.IsSuccessStatusCode)
                        {
                            var parsed = _serializer.Deserialize<DeepLResponse>(body);
                            return parsed?.translations == null
                                ? new List<string>()
                                : parsed.translations
                                    .Select(x => x == null ? string.Empty : x.text ?? string.Empty)
                                    .ToList();
                        }

                        if (!ShouldRetry(response.StatusCode) || attempt == maxAttempts)
                        {
                            throw new InvalidOperationException($"DeepL API call failed: {(int)response.StatusCode} {response.ReasonPhrase}. {body}");
                        }
                    }
                }

                await Task.Delay(TimeSpan.FromMilliseconds(500 * attempt), cancellationToken);
            }

            throw new InvalidOperationException("DeepL API call failed after retries.");
        }

        private static bool ShouldRetry(HttpStatusCode statusCode)
        {
            return statusCode == HttpStatusCode.GatewayTimeout
                || statusCode == HttpStatusCode.RequestTimeout
                || (int)statusCode >= 500;
        }

        private static string NormalizeLanguageCode(string language, string fallback)
        {
            if (string.IsNullOrWhiteSpace(language))
            {
                return fallback;
            }

            var value = language.Trim().ToUpperInvariant();
            if (value == "VIETNAMESE")
            {
                return "VI";
            }

            if (value == "ENGLISH")
            {
                return "EN";
            }

            if (value == "KOREAN")
            {
                return "KO";
            }

            return value;
        }

        private class DeepLResponse
        {
            public List<DeepLTranslation> translations { get; set; }
        }

        private class DeepLTranslation
        {
            public string text { get; set; }
        }
    }
}
