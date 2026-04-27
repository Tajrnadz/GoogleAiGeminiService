using Google.GenAI;
using Google.GenAI.Types;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using GenAiThinkingLevel = Google.GenAI.Types.ThinkingLevel;

namespace GoogleAiGeminiService;

public class GeminiService
{
    private readonly GeminiConfig _geminiConfig;
    private readonly ILogger<GeminiService>? _logger;

    public GeminiService(IOptionsMonitor<GeminiConfig> optionsMonitor,
        ILogger<GeminiService>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(optionsMonitor);
        _geminiConfig = optionsMonitor.CurrentValue;
        ValidateConfig(_geminiConfig);
        _logger = logger;
    }

    public GeminiService(GeminiConfig geminiConfig,
        ILogger<GeminiService>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(geminiConfig);
        ValidateConfig(geminiConfig);
        _geminiConfig = geminiConfig;
        _logger = logger;
    }

    private static void ValidateConfig(GeminiConfig config)
    {
        if (string.IsNullOrWhiteSpace(config.ApiKey))
            throw new ArgumentException("Gemini API key (ApiKey) is required but not configured.", nameof(config));

        if (string.IsNullOrWhiteSpace(config.GeminiModel))
            throw new ArgumentException("Gemini model name (GeminiModel) is required but not configured.", nameof(config));
    }

    private static ThinkingConfig? BuildThinkingConfig(GeminiThinkingOptions? options)
    {
        if (options is null)
            return null;

        return new ThinkingConfig
        {
            ThinkingLevel = options.ThinkingLevel switch
            {
                "Minimal" => GenAiThinkingLevel.Minimal,
                "Low"     => GenAiThinkingLevel.Low,
                "Medium"  => GenAiThinkingLevel.Medium,
                "High"    => GenAiThinkingLevel.High,
                _         => null
            },
            ThinkingBudget = options.ThinkingBudget,
            IncludeThoughts = options.IncludeThoughts,
        };
    }

    private Client BuildClient()
    {
        HttpOptions? httpOptions = null;

        if (!string.IsNullOrWhiteSpace(_geminiConfig.ApiBaseUrl) || _geminiConfig.NetworkTimeoutMs.HasValue)
        {
            httpOptions = new HttpOptions();

            if (!string.IsNullOrWhiteSpace(_geminiConfig.ApiBaseUrl))
                httpOptions.BaseUrl = _geminiConfig.ApiBaseUrl;

            if (_geminiConfig.NetworkTimeoutMs.HasValue)
                httpOptions.Timeout = _geminiConfig.NetworkTimeoutMs.Value;
        }

        return new Client(apiKey: _geminiConfig.ApiKey, httpOptions: httpOptions);
    }

    /// <summary>
    /// Выполняет запрос к Gemini с системным промтом из конфигурации и пользовательским текстом.
    /// Аналог OpenAIService.CompleteChatConfiguredAsync.
    /// </summary>
    public async Task<GenerateContentResponse> GenerateContentConfiguredAsync(string userText, CancellationToken cancellationToken = default)
    {
        var client = BuildClient();

        var sampling = _geminiConfig.SamplingOptions;
        var config = new GenerateContentConfig
        {
            SystemInstruction = new Content
            {
                Parts = [new Part { Text = _geminiConfig.GetAdminPrompt() }]
            },
            Temperature = sampling.Temperature,
            TopP = sampling.TopP,
            MaxOutputTokens = sampling.MaxOutputTokens,
            ThinkingConfig = BuildThinkingConfig(_geminiConfig.ThinkingOptions),
        };

        _logger?.LogDebug("Gemini Client created with model: {@Model}, apiBaseUrl: {@ApiBaseUrl}",
            _geminiConfig.GeminiModel, _geminiConfig.ApiBaseUrl);

        var response = await client.Models.GenerateContentAsync(
            model: _geminiConfig.GeminiModel,
            contents: userText,
            config: config);

        return response;
    }
}
