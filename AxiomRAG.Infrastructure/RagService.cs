using System.Diagnostics;
using AxiomRAG.Domain.Interfaces;
using AxiomRAG.Domain.Models;
using AxiomRAG.Infrastructure.Chunking;

namespace AxiomRAG.Infrastructure;

public class RagService : IRagService
{
    private readonly IVectorStore _vectorStore;
    private readonly IEmbeddingService _embeddingService;
    private readonly ILLMProvider _llmProvider;

    public RagService(IVectorStore vectorStore, IEmbeddingService embeddingService, ILLMProvider llmProvider)
    {
        _vectorStore = vectorStore;
        _embeddingService = embeddingService;
        _llmProvider = llmProvider;
    }

    public async Task IngestAsync(IngestRequest request, CancellationToken ct = default)
    {
        var chunks = TextChunker.Chunk(request.DocumentId, request.Text, metadata: request.Metadata);

        foreach (var chunk in chunks)
        {
            chunk.Embedding = await _embeddingService.GenerateEmbeddingAsync(chunk.Text, ct);
        }

        await _vectorStore.StoreBatchAsync(chunks, ct);
    }

    public async Task<RagResponse> QueryAsync(QueryRequest request, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();

        var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(request.Question, ct);

        var relevantChunks = await _vectorStore.SearchAsync(queryEmbedding, request.TopK, request.DocumentId, ct);
        var chunksList = relevantChunks.ToList();

        var context = string.Join("\n\n", chunksList.Select(c => c.Text));

        var answer = await _llmProvider.GenerateWithContextAsync(request.Question, context, ct);

        sw.Stop();

        return new RagResponse
        {
            Answer = answer,
            Sources = chunksList,
            ModelUsed = "Ollama",
            ProcessingTime = sw.Elapsed
        };
    }
}
