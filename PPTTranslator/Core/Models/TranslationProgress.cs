namespace PPTTranslator.Core.Models
{
    public class TranslationProgress
    {
        public int CompletedItems { get; set; }
        public int TotalItems { get; set; }
        public string Message { get; set; }
        public TranslationItem LatestItem { get; set; }
    }
}
