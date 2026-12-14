using PPTTranslator.Core.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PPTTranslator.Core.Services
{
    public interface IContextAwareTranslationService
    {
        Task<TranslationServiceResult> TranslateWithContextAsync(
            string text,
            string sourceLanguage,
            string targetLanguage,
            IReadOnlyList<string> highlightedTerms,
            CancellationToken cancellationToken);
    }
}
