namespace PPTTranslator.Infrastructure.Configuration
{
    public enum TranslationEngine
    {
        OpenAI = 0,
        DeepL = 1
    }

    public class AppConfiguration
    {
        public string LastInputFilePath { get; set; }
        public string LastOutputFilePath { get; set; }
        public string SourceLanguage { get; set; }
        public string TargetLanguage { get; set; }
        public TranslationEngine Engine { get; set; }
        public string ApiKey { get; set; }
    }
}
