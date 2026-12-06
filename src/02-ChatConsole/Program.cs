// Demo 06 (hands-on): chatbot konsol dengan streaming dan riwayat percakapan.
// KODE YANG SAMA berjalan di cloud maupun lokal; yang berubah hanya --provider.
//   dotnet run --project src/02-ChatConsole -- --provider local
//   dotnet run --project src/02-ChatConsole -- --provider foundry
//   Alternatif gratis tanpa Azure: --provider gemini | github | groq
// Perintah dalam chat: /reset (hapus riwayat), /info (lihat koneksi), /keluar
using Katetigama.AiLab.Core;
using OpenAI.Chat;

var provider = AiSettings.ParseProvider(args, AiProvider.Local);
var settings = await AiSettings.LoadAsync(provider);
var client = ChatClientFactory.Create(settings);

const string SystemPrompt =
    "Peran: Anda mentor AI Engineer untuk program KATETIGAMA AI Talents. " +
    "Konteks: peserta adalah profesional pemula yang belajar membangun aplikasi AI dengan C#. " +
    "Tugas: jawab pertanyaan teknis secara akurat dan praktis. " +
    "Format: Bahasa Indonesia, poin singkat, sertakan contoh kode C# bila relevan. " +
    "Batasan: jika tidak yakin, katakan tidak tahu; jangan mengarang nama paket atau API.";

var history = new List<ChatMessage> { new SystemChatMessage(SystemPrompt) };
var options = new ChatCompletionOptions { Temperature = 0.4f, MaxOutputTokenCount = 800 };

Console.WriteLine($"Terhubung: {settings}");
Console.WriteLine("Ketik pertanyaan. Perintah: /reset, /info, /keluar\n");

while (true)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("Anda > ");
    Console.ResetColor();
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) continue;

    switch (input.Trim().ToLowerInvariant())
    {
        case "/keluar":
            return;
        case "/reset":
            history.RemoveRange(1, history.Count - 1);
            Console.WriteLine("(riwayat dihapus)\n");
            continue;
        case "/info":
            Console.WriteLine($"{settings} | pesan dalam riwayat: {history.Count}\n");
            continue;
    }

    history.Add(new UserChatMessage(input));

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("AI    > ");
    Console.ResetColor();
    try
    {
        var answer = await ChatClientFactory.StreamToConsoleAsync(client, history, options);
        history.Add(new AssistantChatMessage(answer));
    }
    catch (Exception ex)
    {
        history.RemoveAt(history.Count - 1); // buang pesan yang gagal agar riwayat tetap konsisten
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n[Error] {ex.Message}");
        Console.ResetColor();
    }
    Console.WriteLine();

    // Jaga context window: simpan system prompt + 10 pesan terakhir
    if (history.Count > 11) history.RemoveRange(1, history.Count - 11);
}
