using System.Collections.Concurrent;
using AxiomRAG.Domain.Interfaces;
using AxiomRAG.Domain.Models;

namespace AxiomRAG.Infrastructure.VectorStore;

public class InMemoryVectorStore : IVectorStore
{
    private readonly ConcurrentDictionary<string, DocumentChunk> _chunks = new();

    public Task StoreAsync(DocumentChunk chunk, CancellationToken ct = default)
    {
        _chunks[chunk.Id] = chunk;
        return Task.CompletedTask;
    }

    public Task StoreBatchAsync(IEnumerable<DocumentChunk> chunks, CancellationToken ct = default)
    {
        foreach (var chunk in chunks)
            _chunks[chunk.Id] = chunk;
        return Task.CompletedTask;
    }

    public Task<IEnumerable<DocumentChunk>> SearchAsync(float[] queryEmbedding, int topK = 3, string? documentId = null, CancellationToken ct = default)
    {
        var candidates = _chunks.Values.AsEnumerable();

        if (documentId is not null)
            candidates = candidates.Where(c => c.DocumentId == documentId);

        var scored = candidates
            .Select(c => (Chunk: c, Score: CosineSimilarity(queryEmbedding, c.Embedding)))
            .OrderByDescending(x => x.Score)
            .Take(topK)
            .Select(x => x.Chunk);

        return Task.FromResult(scored);
    }

    private static float CosineSimilarity(float[] a, float[] b)
    {
        if (a.Length != b.Length) return 0;

        float dot = 0, normA = 0, normB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }

        float magnitude = MathF.Sqrt(normA) * MathF.Sqrt(normB);
        return magnitude == 0 ? 0 : dot / magnitude;
    }
}
