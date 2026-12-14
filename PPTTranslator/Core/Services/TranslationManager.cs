using PPTTranslator.Core.Models;
using PPTTranslator.Infrastructure.Logging;
using PPTTranslator.Infrastructure.PowerPoint;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PPTTranslator.Core.Services
{
    public class TranslationManager
    {
        private readonly LoggerService _logger;
        private readonly PptDocumentReader _documentReader;
        private readonly PptDocumentWriter _documentWriter;

        public TranslationManager(LoggerService logger)
        {
            _logger = logger;
            _documentReader = new PptDocumentReader();
            _documentWriter = new PptDocumentWriter();
        }

        public async Task TranslateAsync(
            string inputFilePath,
            string outputFilePath,
            string sourceLanguage,
            string targetLanguage,
            ITranslationService translationService,
            IProgress<TranslationProgress> progress,
            CancellationToken cancellationToken)
        {
            if (translationService == null)
            {
                throw new ArgumentNullException(nameof(translationService));
            }

            ValidateFilePaths(inputFilePath, outputFilePath);

            _logger.LogInfo("Translation started.");
            File.Copy(inputFilePath, outputFilePath, true);

            var items = _documentReader.ReadTranslatableItems(outputFilePath);
            var total = items.Count;
            progress?.Report(new TranslationProgress
            {
                CompletedItems = 0,
                TotalItems = total,
                Message = total == 0 ? "No translatable text found." : "Loaded PPTX content."
            });

            if (total == 0)
            {
                _logger.LogInfo("No translatable content found.");
                return;
            }

            for (var index = 0; index < items.Count; index++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var item = items[index];
                item.Status = "Translating";
                var translationResult = await translationService.TranslateAsync(
                    item.OriginalText,
                    sourceLanguage,
                    targetLanguage,
                    new List<string>(),
                    cancellationToken);
                item.TranslatedText = translationResult == null ? string.Empty : translationResult.TranslatedText;
                item.Status = "Done";

                progress?.Report(new TranslationProgress
                {
                    CompletedItems = index + 1,
                    TotalItems = total,
                    Message = "Translating...",
                    LatestItem = item
                });
            }

            _documentWriter.ApplyTranslations(
                outputFilePath,
                items.Where(i => string.Equals(i.Status, "Done", StringComparison.OrdinalIgnoreCase)));

            _logger.LogInfo("Translation completed.");
        }

        private static void ValidateFilePaths(string inputFilePath, string outputFilePath)
        {
            if (string.IsNullOrWhiteSpace(inputFilePath))
            {
                throw new InvalidOperationException("Input file is required.");
            }

            if (!File.Exists(inputFilePath))
            {
                throw new FileNotFoundException("Input file does not exist.", inputFilePath);
            }

            if (!string.Equals(Path.GetExtension(inputFilePath), ".pptx", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Input file must be .pptx format.");
            }

            if (string.IsNullOrWhiteSpace(outputFilePath))
            {
                throw new InvalidOperationException("Output file is required.");
            }

            if (!string.Equals(Path.GetExtension(outputFilePath), ".pptx", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Output file must be .pptx format.");
            }
        }
    }
}
