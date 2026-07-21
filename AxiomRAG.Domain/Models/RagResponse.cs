namespace AxiomRAG.Domain.Models;

public class RagResponse
{
    public string Answer { get; set; } = string.Empty;
    public List<DocumentChunk> Sources { get; set; } = [];
    public string ModelUsed { get; set; } = string.Empty;
    public TimeSpan ProcessingTime { get; set; }
}