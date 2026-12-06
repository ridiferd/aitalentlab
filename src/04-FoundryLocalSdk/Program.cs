// BONUS (Windows): Foundry Local SDK in-process.
// Bandingkan dengan 02-ChatConsole: di sini aplikasi sendiri yang mengurus katalog,
// unduhan, dan pemuatan model. Cocok untuk aplikasi desktop yang dibagikan ke pengguna.
//   dotnet run --project src/04-FoundryLocalSdk
using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Logging.Abstractions;
using Betalgo.Ranul.OpenAI.ObjectModels.RequestModels;

const string Alias = "phi-4-mini";

// 1. Inisialisasi Foundry Local SDK
await FoundryLocalManager.CreateAsync(
    new Configuration { AppName = "katetigama-ai-lab" },
    NullLogger.Instance);

var manager = FoundryLocalManager.Instance;
try
{
    // 2. Cari model di katalog berdasarkan alias
    var catalog = await manager.GetCatalogAsync();
    var model = await catalog.GetModelAsync(Alias)
        ?? throw new Exception($"Model '{Alias}' tidak ada di katalog. Cek koneksi internet.");

    // 3. Unduh bila belum ada di cache
    if (!await model.IsCachedAsync())
    {
        await model.DownloadAsync(p => Console.Write($"\rMengunduh {Alias} {p,5:F1}%"));
        Console.WriteLine();
    }

    // 4. Muat ke memori (CPU, GPU, atau NPU dipilih otomatis)
    await model.LoadAsync();

    // 5. Chat completion
    var chatClient = await model.GetChatClientAsync();
    var response = await chatClient.CompleteChatAsync(new[]
    {
        new ChatMessage { Role = "system", Content = "Jawab dalam Bahasa Indonesia, maksimal 3 kalimat." },
        new ChatMessage { Role = "user", Content = "Apa keuntungan menjalankan model AI secara lokal?" }
    });

    if (!response.Successful)
        throw new Exception($"Gagal: {response.Error?.Message} (kode: {response.Error?.Code})");

    Console.WriteLine(response.Choices![0].Message.Content);
}
finally
{
    // 6. Lepaskan resource native
    manager.Dispose();
}
