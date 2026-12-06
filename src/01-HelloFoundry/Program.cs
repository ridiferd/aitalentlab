// Demo 05: panggilan pertama ke model (satu request, tanpa streaming).
// Jalankan:
//   dotnet run --project src/01-HelloFoundry -- --provider foundry
//   dotnet run --project src/01-HelloFoundry -- --provider local
//   Alternatif gratis: --provider gemini | github | groq
using Katetigama.AiLab.Core;
using OpenAI.Chat;

var provider = AiSettings.ParseProvider(args, AiProvider.Foundry);
var settings = await AiSettings.LoadAsync(provider);
Console.WriteLine($"[Koneksi] {settings}\n");

// Opsi: tampilkan daftar model lalu keluar, misal: -- --provider gemini --models
if (args.Contains("--models"))
{
    foreach (var m in await ModelLister.ListAsync(settings)) Console.WriteLine(m);
    return;
}

ChatClient client = ChatClientFactory.Create(settings);

List<ChatMessage> messages =
[
    new SystemChatMessage(
        "Anda adalah asisten pelatihan KATETIGAMA AI Talents. " +
        "Jawab dalam Bahasa Indonesia, maksimal 3 kalimat."),
    new UserChatMessage("Jelaskan apa itu token pada Large Language Model dengan analogi sederhana.")
];

var options = new ChatCompletionOptions
{
    Temperature = 0.3f,
    MaxOutputTokenCount = 300
};

var started = DateTime.Now;
ChatCompletion completion = await client.CompleteChatAsync(messages, options);
var elapsed = DateTime.Now - started;

Console.WriteLine(completion.Content[0].Text);
Console.WriteLine();
Console.WriteLine($"[Token] input: {completion.Usage?.InputTokenCount}, " +
                  $"output: {completion.Usage?.OutputTokenCount}, " +
                  $"waktu: {elapsed.TotalSeconds:F1} detik, finish: {completion.FinishReason}");
