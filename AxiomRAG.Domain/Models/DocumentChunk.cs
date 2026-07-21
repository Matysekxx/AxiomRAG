namespace AxiomRAG.Domain.Models;

public class DocumentChunk
{
    public string Id { get; set; } = string.Empty;
    public string DocumentId { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public float[] Embedding { get; set; } = [];
    public Dictionary<string, string> Metadata { get; set; } = [];
    public int ChunkIndex { get; set; }
}