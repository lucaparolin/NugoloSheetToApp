using Newtonsoft.Json;
using System.Text;

namespace PromptBuilder.Services;

public class ChatGPTProvider : IAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly string? _apiKey;
    private readonly string _model;

    public string ProviderName => "ChatGPT (OpenAI)";

    public bool IsConfigured => !string.IsNullOrEmpty(_apiKey);

    public ChatGPTProvider(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _apiKey = _configuration["OpenAI:ApiKey"];
        _model = _configuration["OpenAI:Model"] ?? "gpt-4o";

        _httpClient.BaseAddress = new Uri("https://api.openai.com/v1/");
        if (!string.IsNullOrEmpty(_apiKey))
        {
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }
    }

    public async Task<string> GeneratePromptAsync(string systemPrompt, string userPrompt)
    {
        if (!IsConfigured)
        {
            throw new InvalidOperationException("ChatGPT provider non è configurato. Aggiungere la chiave API in appsettings.json");
        }

        var requestBody = new
        {
            model = _model,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            temperature = 0.7,
            max_tokens = 2000
        };

        var json = JsonConvert.SerializeObject(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync("chat/completions", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var responseObject = JsonConvert.DeserializeObject<ChatGPTResponse>(responseJson);

            return responseObject?.Choices?.FirstOrDefault()?.Message?.Content
                   ?? throw new Exception("Risposta vuota da ChatGPT");
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Errore nella chiamata a ChatGPT: {ex.Message}", ex);
        }
    }

    private class ChatGPTResponse
    {
        [JsonProperty("choices")]
        public List<Choice>? Choices { get; set; }
    }

    private class Choice
    {
        [JsonProperty("message")]
        public Message? Message { get; set; }
    }

    private class Message
    {
        [JsonProperty("content")]
        public string? Content { get; set; }
    }
}
