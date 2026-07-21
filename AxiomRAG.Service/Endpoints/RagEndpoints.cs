using AxiomRAG.Domain.Interfaces;
using AxiomRAG.Domain.Models;

namespace AxiomRAG.Service.Endpoints;

public static class RagEndpoints
{
    public static void MapRagEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/rag");

        group.MapPost("/ingest", async (IngestRequest request, IRagService rag, CancellationToken ct) =>
        {
            await rag.IngestAsync(request, ct);
            return Results.Ok(new { message = "Document ingested successfully" });
        });

        group.MapPost("/query", async (QueryRequest request, IRagService rag, CancellationToken ct) =>
        {
            var response = await rag.QueryAsync(request, ct);
            return Results.Ok(response);
        });

        group.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
    }
}
