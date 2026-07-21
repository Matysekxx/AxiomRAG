namespace AxiomRAG.Domain.Models;

public class IngestRequest
{
    public string DocumentId { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public Dictionary<string, string>? Metadata { get; set; }
}
