namespace Translate;

public class TranslationConfig
{
    public string ModelName { get; set; } = "translategemma:4b";
    public string OllamaUri { get; set; } = "http://127.0.0.1:11434";
    public string IncomingLanguage { get; set; } = Languages.Finnish;
    public string OutgoingLanguage { get; set; } = Languages.English;
    public bool AlwaysTranslateIncomingMessages { get; set; }
}

public static class Languages
{
    public const string English = "English";
    public const string Finnish = "Finnish";
    public const string German = "German";
    public const string Norwegian = "Norwegian";
    public const string Danish = "Danish";
    public const string French = "French";
    public const string Dutch = "Dutch";
    public const string Polish = "Polish";
    public const string Spanish = "Spanish";
    public const string Romanian = "Romanian";
    public const string Russian = "Russian";
    
}
