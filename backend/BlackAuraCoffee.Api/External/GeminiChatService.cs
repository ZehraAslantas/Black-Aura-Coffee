using System.Net.Http.Json;
using System.Text.Json;

namespace BlackAuraCoffee.Api.External;

public class GeminiChatService : IAiChatService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GeminiChatService> _logger;
    private readonly string _baseUrl;
    private readonly string _model;
    private readonly string _apiKey;

    public GeminiChatService(HttpClient httpClient, IConfiguration configuration, ILogger<GeminiChatService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        var gemini = configuration.GetSection("Gemini");
        _baseUrl = gemini["BaseUrl"]!;
        _model = gemini["Model"]!;
        _apiKey = gemini["ApiKey"]!;
    }

    public async Task<AiChatResult> GenerateReplyAsync(string systemPrompt, List<AiChatMessage> messages)
    {
        var body = new
        {
            systemInstruction = new { parts = new[] { new { text = systemPrompt } } },
            contents = messages.Select(m => new
            {
                role = m.Role,
                parts = new[] { new { text = m.Text } }
            }),
            generationConfig = new
            {
                temperature = 0.7,
                thinkingConfig = new { thinkingLevel = "low" }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/models/{_model}:generateContent");
        request.Headers.Add("x-goog-api-key", _apiKey);
        request.Content = JsonContent.Create(body);

        try
        {
            using var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Gemini isteği başarısız oldu. Durum: {StatusCode}, Cevap: {Error}", (int)response.StatusCode, content);
                var message = (int)response.StatusCode == 429
                    ? "Asistan şu an yoğun, lütfen daha sonra tekrar deneyin."
                    : "Asistan şu an cevap veremiyor, lütfen daha sonra tekrar deneyin.";
                return new AiChatResult(false, null, message);
            }

            using var json = JsonDocument.Parse(content);
            var root = json.RootElement;

            if (root.TryGetProperty("usageMetadata", out var usage) && usage.TryGetProperty("totalTokenCount", out var totalTokens))
                _logger.LogInformation("Gemini cevabı alındı. Model: {Model}, Token: {TotalTokens}", _model, totalTokens.GetInt32());

            if (!root.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0
                || !candidates[0].TryGetProperty("content", out var candidateContent)
                || !candidateContent.TryGetProperty("parts", out var parts))
            {
                _logger.LogWarning("Gemini boş cevap döndürdü. Cevap: {Response}", content);
                return new AiChatResult(false, null, "Bu soruya cevap veremiyorum, farklı bir şekilde sormayı deneyin.");
            }

            var reply = string.Concat(parts.EnumerateArray()
                .Where(p => !(p.TryGetProperty("thought", out var thought) && thought.GetBoolean()))
                .Select(p => p.TryGetProperty("text", out var text) ? text.GetString() : string.Empty));

            return new AiChatResult(true, reply.Trim(), null);
        }
        catch (TaskCanceledException)
        {
            _logger.LogWarning("Gemini isteği zaman aşımına uğradı. Model: {Model}", _model);
            return new AiChatResult(false, null, "Asistan şu an cevap veremiyor, lütfen daha sonra tekrar deneyin.");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Gemini'ye bağlanılamadı");
            return new AiChatResult(false, null, "Asistan şu an cevap veremiyor, lütfen daha sonra tekrar deneyin.");
        }
    }
}