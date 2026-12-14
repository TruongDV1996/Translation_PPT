using System.Collections.Generic;

namespace PPTTranslator.Core.Models
{
    public class TranslationServiceResult
    {
        public string TranslatedText { get; set; }
        public List<string> HighlightedTerms { get; set; } = new List<string>();
    }
}
