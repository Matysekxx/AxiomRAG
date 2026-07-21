namespace AxiomRAG.Domain.Models;

public class QueryRequest
{
    public string Question { get; set; } = string.Empty;
    public int TopK { get; set; } = 3;
    public string? DocumentId { get; set; }
}