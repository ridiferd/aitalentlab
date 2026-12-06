// Demo 04: membandingkan pola prompt pada kasus yang sama.
// Studi kasus: klasifikasi keluhan pelanggan layanan internet.
//   dotnet run --project src/03-PromptLab -- --provider local
//   dotnet run --project src/03-PromptLab -- --provider gemini --pola 3
//   Provider: local | foundry | gemini | github | groq | compat
using System.Text.Json;
using Katetigama.AiLab.Core;
using OpenAI.Chat;

var provider = AiSettings.ParseProvider(args, AiProvider.Local);
var settings = await AiSettings.LoadAsync(provider);
var client = ChatClientFactory.Create(settings);
var only = ParsePola(args);

const string Keluhan =
    "Sudah 3 hari internet di rumah saya mati total, padahal tagihan bulan ini sudah dibayar. " +
    "CS tidak bisa dihubungi. Kalau besok belum beres saya mau berhenti langganan.";

Console.WriteLine($"Terhubung: {settings}\nKeluhan: {Keluhan}\n");

// POLA 1: Zero-shot tanpa struktur (prompt "malas")
if (only is null or 1)
{
    await Run("POLA 1  Zero-shot tanpa struktur",
        [new UserChatMessage($"Klasifikasikan keluhan ini: {Keluhan}")]);
}

// POLA 2: Prompt terstruktur PKTFB (Peran, Konteks, Tugas, Format, Batasan)
if (only is null or 2)
{
    await Run("POLA 2  Prompt terstruktur PKTFB",
    [
        new SystemChatMessage(
            "Peran: analis layanan pelanggan ISP.\n" +
            "Konteks: keluhan masuk dari kanal WhatsApp, perlu diteruskan ke tim yang tepat.\n" +
            "Tugas: tentukan kategori, tingkat urgensi, dan risiko churn.\n" +
            "Format: tiga baris, 'Kategori: ...', 'Urgensi: ...', 'Risiko churn: ...'.\n" +
            "Batasan: kategori hanya JARINGAN, TAGIHAN, LAYANAN_CS, LAINNYA. Urgensi hanya RENDAH, SEDANG, TINGGI."),
        new UserChatMessage(Keluhan)
    ]);
}

// POLA 3: Few-shot + output JSON yang divalidasi kode
if (only is null or 3)
{
    var options = new ChatCompletionOptions { Temperature = 0f };
    if (settings.SupportsJsonMode)
    {
        // JSON mode bila penyedia mendukung. Lainnya dikendalikan lewat prompt + validasi di bawah.
        options.ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat();
    }

    var json = await Run("POLA 3  Few-shot + JSON",
    [
        new SystemChatMessage(
            "Anda pengklasifikasi keluhan ISP. Balas HANYA JSON valid tanpa teks lain, dengan skema: " +
            "{\"kategori\":\"JARINGAN|TAGIHAN|LAYANAN_CS|LAINNYA\",\"urgensi\":\"RENDAH|SEDANG|TINGGI\"," +
            "\"risiko_churn\":true|false,\"ringkasan\":\"maks 15 kata\"}"),
        // Contoh 1
        new UserChatMessage("Tagihan saya bulan ini dobel, mohon dicek."),
        new AssistantChatMessage(
            "{\"kategori\":\"TAGIHAN\",\"urgensi\":\"SEDANG\",\"risiko_churn\":false,\"ringkasan\":\"Tagihan tercatat dua kali\"}"),
        // Contoh 2
        new UserChatMessage("Wifi lemot tiap malam, kalau begini terus saya pindah provider."),
        new AssistantChatMessage(
            "{\"kategori\":\"JARINGAN\",\"urgensi\":\"SEDANG\",\"risiko_churn\":true,\"ringkasan\":\"Koneksi lambat malam hari, ancam pindah\"}"),
        // Kasus nyata
        new UserChatMessage(Keluhan)
    ], options);

    ValidateJson(json);
}

static int? ParsePola(string[] args)
{
    var i = Array.IndexOf(args, "--pola");
    return i >= 0 && i < args.Length - 1 && int.TryParse(args[i + 1], out var n) ? n : null;
}

async Task<string> Run(string title, List<ChatMessage> messages, ChatCompletionOptions? options = null)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"=== {title} ===");
    Console.ResetColor();
    options ??= new ChatCompletionOptions { Temperature = 0.2f };
    ChatCompletion result = await client.CompleteChatAsync(messages, options);
    var text = result.Content[0].Text.Trim();
    Console.WriteLine(text);
    Console.WriteLine($"(token input {result.Usage?.InputTokenCount}, output {result.Usage?.OutputTokenCount})\n");
    return text;
}

static void ValidateJson(string raw)
{
    // Model kadang membungkus JSON dengan ```json ... ```; bersihkan dulu.
    var cleaned = raw.Replace("```json", "").Replace("```", "").Trim();
    try
    {
        using var doc = JsonDocument.Parse(cleaned);
        var r = doc.RootElement;
        string[] kategoriValid = ["JARINGAN", "TAGIHAN", "LAYANAN_CS", "LAINNYA"];
        var kategori = r.GetProperty("kategori").GetString();
        var ok = kategoriValid.Contains(kategori);
        Console.ForegroundColor = ok ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine(ok
            ? $"[Validasi] JSON valid. Kategori={kategori}, Urgensi={r.GetProperty("urgensi").GetString()}, Churn={r.GetProperty("risiko_churn").GetBoolean()}"
            : $"[Validasi] Kategori '{kategori}' di luar daftar yang diizinkan.");
    }
    catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[Validasi] Output bukan JSON sesuai skema: {ex.Message}");
    }
    Console.ResetColor();
}
