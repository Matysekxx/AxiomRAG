using System.Net.Http.Json;
using System.Text.Json.Serialization;
using AxiomRAG.Domain.Interfaces;

namespace AxiomRAG.Infrastructure.Embedding;

public class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly string _model;

    public OllamaEmbeddingService(HttpClient httpClient, string model = "nomic-embed-text")
    {
        _httpClient = httpClient;
        _model = model;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken ct = default)
    {
        var request = new OllamaEmbedRequest
        {
            Model = _model,
            Prompt = text
        };

        var response = await _httpClient.PostAsJsonAsync("/api/embeddings", request, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaEmbedResponse>(cancellationToken: ct);
        return result?.Embedding ?? [];
    }
}

internal class OllamaEmbedRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("prompt")]
    public string Prompt { get; set; } = string.Empty;
}

internal class OllamaEmbedResponse
{
    [JsonPropertyName("embedding")]
    public float[] Embedding { get; set; } = [];
}
