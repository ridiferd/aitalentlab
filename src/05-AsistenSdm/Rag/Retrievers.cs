using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace AsistenSdm.Rag;

public sealed record SearchHit(Chunk Chunk, double Score);

/// <summary>Kontrak retrieval: diberi pertanyaan, kembalikan potongan paling relevan.</summary>
public interface IRetriever
{
    string Name { get; }
    Task<IReadOnlyList<SearchHit>> SearchAsync(string query, int top = 3, CancellationToken ct = default);
}

/// <summary>
/// Retrieval kata kunci (TF-IDF sederhana). Tidak butuh model embedding,
/// sehingga jalan di Foundry Local dan Groq. Lemah terhadap sinonim.
/// </summary>
public sealed class KeywordRetriever : IRetriever
{
    private static readonly HashSet<string> StopWords =
    [
        "yang", "dan", "di", "ke", "dari", "untuk", "dengan", "atau", "pada", "saya", "aku", "apa", "apakah",
        "berapa", "bagaimana", "kapan", "jika", "kalau", "bisa", "dapat", "boleh", "ini", "itu", "ada", "tidak",
        "harus", "wajib", "sebagai", "oleh", "dalam", "the", "mau", "ingin", "hari"
    ];

    private readonly IReadOnlyList<Chunk> _chunks;
    private readonly List<Dictionary<string, int>> _tf;
    private readonly Dictionary<string, double> _idf;

    public string Name => "kata kunci (TF-IDF)";

    public KeywordRetriever(IReadOnlyList<Chunk> chunks)
    {
        _chunks = chunks;
        _tf = chunks.Select(c => Tokenize(c.Text).GroupBy(t => t).ToDictionary(g => g.Key, g => g.Count())).ToList();
        var df = _tf.SelectMany(d => d.Keys).GroupBy(k => k).ToDictionary(g => g.Key, g => g.Count());
        _idf = df.ToDictionary(kv => kv.Key, kv => Math.Log(1.0 + chunks.Count / (double)kv.Value));
    }

    public Task<IReadOnlyList<SearchHit>> SearchAsync(string query, int top = 3, CancellationToken ct = default)
    {
        var q = Tokenize(query).Distinct().ToList();
        var hits = _chunks
            .Select((c, i) => new SearchHit(c, q.Sum(t => _tf[i].TryGetValue(t, out var f) ? (1 + Math.Log(f)) * _idf[t] : 0)))
            .Where(h => h.Score > 0)
            .OrderByDescending(h => h.Score)
            .Take(top)
            .ToList();
        return Task.FromResult<IReadOnlyList<SearchHit>>(hits);
    }

    internal static IEnumerable<string> Tokenize(string text) =>
        Regex.Matches(text.ToLowerInvariant(), @"[a-z0-9]+")
            .Select(m => Stem(m.Value))
            .Where(t => t.Length > 2 && !StopWords.Contains(t));

    // Stemming sangat sederhana untuk Bahasa Indonesia (hapus akhiran umum)
    private static string Stem(string w)
    {
        foreach (var suffix in new[] { "nya", "kan", "an", "lah" })
        {
            if (w.Length > suffix.Length + 3 && w.EndsWith(suffix)) return w[..^suffix.Length];
        }
        return w;
    }
}

/// <summary>
/// Retrieval semantik: dokumen dan pertanyaan diubah menjadi vektor embedding,
/// lalu dibandingkan dengan cosine similarity. Untuk produksi ganti dengan vector store
/// (Microsoft.Extensions.VectorData + Azure AI Search, Qdrant, dll.).
/// </summary>
public sealed class VectorRetriever : IRetriever
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _generator;
    private readonly List<(Chunk Chunk, ReadOnlyMemory<float> Vector)> _index = [];

    public string Name => "vektor (embedding + cosine similarity)";

    private VectorRetriever(IEmbeddingGenerator<string, Embedding<float>> generator) => _generator = generator;

    public static async Task<VectorRetriever> BuildAsync(
        IReadOnlyList<Chunk> chunks, IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken ct = default)
    {
        var r = new VectorRetriever(generator);
        var embeddings = await generator.GenerateAsync(chunks.Select(c => c.Text), cancellationToken: ct);
        for (var i = 0; i < chunks.Count; i++) r._index.Add((chunks[i], embeddings[i].Vector));
        return r;
    }

    public async Task<IReadOnlyList<SearchHit>> SearchAsync(string query, int top = 3, CancellationToken ct = default)
    {
        var q = await _generator.GenerateVectorAsync(query, cancellationToken: ct);
        return _index
            .Select(e => new SearchHit(e.Chunk, Cosine(q.Span, e.Vector.Span)))
            .OrderByDescending(h => h.Score)
            .Take(top)
            .ToList();
    }

    internal static double Cosine(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        double dot = 0, na = 0, nb = 0;
        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            na += a[i] * a[i];
            nb += b[i] * b[i];
        }
        return na == 0 || nb == 0 ? 0 : dot / (Math.Sqrt(na) * Math.Sqrt(nb));
    }
}
