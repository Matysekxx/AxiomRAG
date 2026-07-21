using AxiomRAG.Domain.Models;

namespace AxiomRAG.Domain.Interfaces;

public interface IRagService
{
    Task IngestAsync(IngestRequest request, CancellationToken ct = default);
    Task<RagResponse> QueryAsync(QueryRequest request, CancellationToken ct = default);
}
