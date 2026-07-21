using System.Net.Http.Json;
using System.Text.Json.Serialization;
using AxiomRAG.Domain.Interfaces;

namespace AxiomRAG.Infrastructure.LLM;

public class OllamaLLMProvider : ILLMProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _model;

    public OllamaLLMProvider(HttpClient httpClient, string model = "llama3.2")
    {
        _httpClient = httpClient;
        _model = model;
    }

    public async Task<string> GenerateAsync(string prompt, CancellationToken ct = default)
    {
        var request = new OllamaChatRequest
        {
            Model = _model,
            Messages =
            [
                new OllamaMessage { Role = "user", Content = prompt }
            ],
            Stream = false
        };

        var response = await _httpClient.PostAsJsonAsync("/api/chat", request, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(cancellationToken: ct);
        return result?.Message?.Content ?? string.Empty;
    }

    public async Task<string> GenerateWithContextAsync(string question, string context, CancellationToken ct = default)
    {
        var systemPrompt = $"You are a helpful assistant. Answer the question based only on the following context. If the context doesn't contain relevant information, say so.\n\nContext:\n{context}";

        var request = new OllamaChatRequest
        {
            Model = _model,
            Messages =
            [
                new OllamaMessage { Role = "system", Content = systemPrompt },
                new OllamaMessage { Role = "user", Content = question }
            ],
            Stream = false
        };

        var response = await _httpClient.PostAsJsonAsync("/api/chat", request, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(cancellationToken: ct);
        return result?.Message?.Content ?? string.Empty;
    }
}

internal class OllamaChatRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("messages")]
    public List<OllamaMessage> Messages { get; set; } = [];

    [JsonPropertyName("stream")]
    public bool Stream { get; set; }
}

internal class OllamaMessage
{
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}

internal class OllamaChatResponse
{
    [JsonPropertyName("message")]
    public OllamaMessage? Message { get; set; }
}
