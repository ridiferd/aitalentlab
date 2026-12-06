using System.Net.Http.Json;
using System.Text.Json;

namespace Katetigama.AiLab.Core;

/// <summary>
/// Foundry Local memakai id model lengkap (misal Phi-4-mini-instruct-generic-cpu),
/// sedangkan peserta biasanya mengingat alias (phi-4-mini).
/// Kelas ini membaca GET {endpoint}/models lalu memilih id yang cocok dengan alias.
/// </summary>
public static class LocalModelResolver
{
    public static async Task<string> ResolveAsync(string endpoint, string alias, CancellationToken ct = default)
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        JsonElement root;
        try
        {
            root = await http.GetFromJsonAsync<JsonElement>($"{endpoint}/models", ct);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException(
                $"Tidak bisa menghubungi Foundry Local di {endpoint}. " +
                "Cek 'foundry service status' (port bisa berubah) atau jalankan 'foundry service restart'.", ex);
        }

        var ids = ExtractIds(root).ToList();
        if (ids.Count == 0)
        {
            throw new InvalidOperationException(
                "Belum ada model yang dimuat. Jalankan dulu: foundry model run " + alias);
        }

        var normalizedAlias = Normalize(alias);
        var match = ids.FirstOrDefault(id => id.Equals(alias, StringComparison.OrdinalIgnoreCase))
                    ?? ids.FirstOrDefault(id => Normalize(id).StartsWith(normalizedAlias, StringComparison.Ordinal))
                    ?? ids.FirstOrDefault(id => Normalize(id).Contains(normalizedAlias, StringComparison.Ordinal));

        return match ?? throw new InvalidOperationException(
            $"Model '{alias}' tidak ditemukan. Model tersedia: {string.Join(", ", ids)}");
    }

    // Mendukung dua bentuk respons: {"data":[{"id":"..."}]} (OpenAI) atau ["..."] (daftar string)
    private static IEnumerable<string> ExtractIds(JsonElement root)
    {
        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var data))
        {
            foreach (var item in data.EnumerateArray())
            {
                if (item.TryGetProperty("id", out var id) && id.GetString() is { } s) yield return s;
            }
        }
        else if (root.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in root.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String && item.GetString() is { } s) yield return s;
            }
        }
    }

    private static string Normalize(string s) => s.ToLowerInvariant().Replace("_", "-").Replace(".", "-");
}
