using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PPTTranslator.Core.Models;

namespace PPTTranslator.Core.Services
{
    public interface ITranslationService
    {
        Task<TranslationServiceResult> TranslateAsync(
            string text,
            string sourceLanguage,
            string targetLanguage,
            IReadOnlyList<string> highlightedTerms,
            CancellationToken cancellationToken);
    }
}
