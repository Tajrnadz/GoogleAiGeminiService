using System.IO;

namespace GoogleAiGeminiService;

public class GeminiConfig
{
    public string ApiKey { get; set; } = string.Empty;
    public string GeminiModel { get; set; } = GoogleAiGeminiService.GeminiModel.Gemini25Flash;
    public string AdminPrompt { get; set; } = string.Empty;
    public string AdminPromptFile { get; set; } = string.Empty;

    /// <summary>
    /// Базовый URL API. Пустая строка — официальный Google GenAI endpoint.
    /// Аналог ApiUrlFormat в OpenAI. Передаётся через HttpOptions.BaseUrl.
    /// </summary>
    public string ApiBaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Таймаут сетевого запроса в миллисекундах. По умолчанию: SDK default.
    /// </summary>
    public int? NetworkTimeoutMs { get; set; }

    /// <summary>
    /// Параметры генерации текста.
    /// </summary>
    public GeminiSamplingOptions SamplingOptions { get; set; } = new();

    /// <summary>
    /// Параметры режима Thinking (только для gemini-2.5-flash, gemini-2.5-pro и новее).
    /// Null — не передавать (SDK default, thinking отключён).
    /// </summary>
    public GeminiThinkingOptions? ThinkingOptions { get; set; }

    /// <summary>
    /// Возвращает промт: из файла (если задан) или из строки AdminPrompt.
    /// </summary>
    public string GetAdminPrompt()
    {
        if (!string.IsNullOrWhiteSpace(AdminPromptFile) && File.Exists(AdminPromptFile))
            return File.ReadAllText(AdminPromptFile);

        return AdminPrompt;
    }
}

/// <summary>
/// Параметры семплирования для GenerateContentConfig.
/// </summary>
public class GeminiSamplingOptions
{
    /// <summary>Температура генерации (0.0–2.0).</summary>
    public float? Temperature { get; set; }

    /// <summary>Nucleus sampling (0.0–1.0).</summary>
    public float? TopP { get; set; }

    /// <summary>Максимальное число токенов в ответе.</summary>
    public int? MaxOutputTokens { get; set; }
}

/// <summary>
/// Параметры Thinking для GenerateContentConfig.ThinkingConfig.
/// Аналог SamplingOptions.ReasoningEffortLevel в OpenAI.
/// </summary>
public class GeminiThinkingOptions
{
    /// <summary>
    /// Уровень thinking: Minimal, Low, Medium, High.
    /// Null — не передавать.
    /// </summary>
    public string? ThinkingLevel { get; set; }

    /// <summary>
    /// Бюджет токенов на размышление. 0 = отключить, -1 = авто (SDK default).
    /// Null — не передавать.
    /// </summary>
    public int? ThinkingBudget { get; set; }

    /// <summary>
    /// Включать ли текст размышлений в ответ.
    /// Null — не передавать (SDK default: false).
    /// </summary>
    public bool? IncludeThoughts { get; set; }
}
