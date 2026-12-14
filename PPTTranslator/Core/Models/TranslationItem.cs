namespace PPTTranslator.Core.Models
{
    public class TranslationItem
    {
        public int SlideIndex { get; set; }
        public string ShapeId { get; set; }
        public int ParagraphIndex { get; set; }
        public string ContentKey { get; set; }
        public string OriginalText { get; set; }
        public string TranslatedText { get; set; }
        public string Status { get; set; }
        public int DisplayIndex { get; set; }
    }
}
