using System.Text;
using System.Text.RegularExpressions;

namespace AsistenSdm.Rag;

/// <summary>Satu potongan dokumen beserta alamat sumbernya untuk sitasi.</summary>
public sealed record Chunk(string Id, string Source, string Heading, string Text)
{
    /// <summary>Label sitasi, misal "kebijakan-cuti.md#Pasal 3".</summary>
    public string Citation => $"{Source}#{Heading.Split(' ').Take(2).Aggregate((a, b) => a + " " + b)}";
}

/// <summary>
/// Strategi chunking sederhana untuk dokumen kebijakan:
/// 1 pasal (heading ##) = 1 chunk; pasal yang terlalu panjang dipecah per paragraf.
/// Memotong di batas struktur menjaga makna lebih baik daripada memotong per jumlah karakter.
/// </summary>
public static class DocumentChunker
{
    public static IReadOnlyList<Chunk> ChunkMarkdown(string markdown, string source, int maxChars = 900)
    {
        var chunks = new List<Chunk>();
        var sections = Regex.Split(markdown, @"^##\s+", RegexOptions.Multiline).Skip(1);

        foreach (var section in sections)
        {
            var lines = section.Split('\n');
            var heading = lines[0].Trim();
            var body = string.Join('\n', lines.Skip(1)).Trim();
            if (body.Length == 0) continue;

            var paragraphs = body.Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var buffer = new StringBuilder();
            var part = 1;

            foreach (var p in paragraphs)
            {
                if (buffer.Length > 0 && buffer.Length + p.Length > maxChars)
                {
                    chunks.Add(Make(source, heading, buffer.ToString(), part++));
                    buffer.Clear();
                }
                buffer.AppendLine(p);
            }
            if (buffer.Length > 0) chunks.Add(Make(source, heading, buffer.ToString(), part));
        }
        return chunks;
    }

    private static Chunk Make(string source, string heading, string text, int part) =>
        new($"{source}#{Slug(heading)}-{part}", source, heading, $"{heading}\n{text.Trim()}");

    private static string Slug(string s) => Regex.Replace(s.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
}
