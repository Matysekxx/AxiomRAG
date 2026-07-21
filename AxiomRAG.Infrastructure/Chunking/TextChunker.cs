using AxiomRAG.Domain.Models;

namespace AxiomRAG.Infrastructure.Chunking;

public static class TextChunker
{
    public static List<DocumentChunk> Chunk(string documentId, string text, int chunkSize = 500, int overlap = 50, Dictionary<string, string>? metadata = null)
    {
        var chunks = new List<DocumentChunk>();
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int start = 0;
        int index = 0;

        while (start < words.Length)
        {
            int end = Math.Min(start + chunkSize, words.Length);
            var chunkText = string.Join(" ", words[start..end]);

            chunks.Add(new DocumentChunk
            {
                Id = $"{documentId}_{index}",
                DocumentId = documentId,
                Text = chunkText,
                ChunkIndex = index,
                Metadata = metadata ?? []
            });

            index++;

            if (end >= words.Length) break;

            start = end - overlap;
        }

        return chunks;
    }
}
