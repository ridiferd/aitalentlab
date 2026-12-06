using System.Net.Http.Headers;
using System.Text.Json;

namespace Katetigama.AiLab.Core;

/// <summary>
/// Menampilkan daftar model yang tersedia di penyedia (GET /models).
/// Berguna saat nama model default sudah tidak berlaku, misalnya karena Gemini merilis versi baru.
/// </summary>
public static class ModelLister
{
    public static async Task<IReadOnlyList<string>> ListAsync(AiSettings s, CancellationToken ct = default)
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", s.ApiKey);

        // GitHub Models memakai endpoint katalog terpisah
        var url = s.Provider == AiProvider.GitHub
            ? "https://models.github.ai/catalog/models"
            : $"{s.Endpoint.TrimEnd('/')}/models";

        using var res = await http.GetAsync(url, ct);
        var body = await res.Content.ReadAsStringAsync(ct);
        if (!res.IsSuccessStatusCode)
            throw new InvalidOperationException($"GET {url} gagal ({(int)res.StatusCode}): {body}");

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        var items = root.ValueKind == JsonValueKind.Array ? root
                  : root.TryGetProperty("data", out var d) ? d
                  : default;

        var ids = new List<string>();
        if (items.ValueKind == JsonValueKind.Array)
        {
            foreach (var it in items.EnumerateArray())
            {
                if (it.ValueKind == JsonValueKind.String) ids.Add(it.GetString()!);
                else if (it.TryGetProperty("id", out var id) && id.GetString() is { } v)
                    ids.Add(v.StartsWith("models/") ? v["models/".Length..] : v); // Gemini memberi awalan "models/"
            }
        }
        return ids.OrderBy(x => x).ToList();
    }
}
