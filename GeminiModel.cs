namespace GoogleAiGeminiService;

public class GeminiModel
{
    public string ModelName { get; set; }

    /// <summary>
    /// gemini-2.0-flash
    /// </summary>
    public static GeminiModel Gemini20Flash => new("gemini-2.0-flash");

    /// <summary>
    /// gemini-2.5-flash
    /// </summary>
    public static GeminiModel Gemini25Flash => new("gemini-2.5-flash");

    /// <summary>
    /// gemini-2.5-pro
    /// </summary>
    public static GeminiModel Gemini25Pro => new("gemini-2.5-pro");

    public static implicit operator string(GeminiModel model) => model?.ModelName!;

    public static implicit operator GeminiModel(string name) => new(name);

    public GeminiModel() { }

    public GeminiModel(string name)
    {
        ModelName = name;
    }
}
