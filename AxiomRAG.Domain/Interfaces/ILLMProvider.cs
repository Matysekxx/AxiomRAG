namespace AxiomRAG.Domain.Interfaces;

public interface ILLMProvider
{
    Task<string> GenerateAsync(string prompt, CancellationToken ct = default);
    Task<string> GenerateWithContextAsync(string question, string context, CancellationToken ct = default);
}