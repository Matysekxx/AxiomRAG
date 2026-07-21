namespace AxiomRAG.Domain.Interfaces;

using AxiomRAG.Domain.Models;

public interface IVectorStore
{
    Task StoreAsync(DocumentChunk chunk, CancellationToken ct = default);
    Task StoreBatchAsync(IEnumerable<DocumentChunk> chunks, CancellationToken ct = default);
    Task<IEnumerable<DocumentChunk>> SearchAsync(float[] queryEmbedding, int topK = 3, string? documentId = null, CancellationToken ct = default);
}