using System.ClientModel;
using OpenAI;
using OpenAI.Chat;

namespace Katetigama.AiLab.Core;

/// <summary>
/// Satu pabrik, dua tujuan. Kode aplikasi hanya mengenal ChatClient;
/// perbedaan cloud dan lokal cukup di konfigurasi (endpoint, key, model).
/// </summary>
public static class ChatClientFactory
{
    public static ChatClient Create(AiSettings settings)
    {
        var options = new OpenAIClientOptions
        {
            Endpoint = new Uri(settings.Endpoint),
            NetworkTimeout = TimeSpan.FromMinutes(3) // model lokal di CPU bisa lambat pada token pertama
        };

        // Foundry: "model" = NAMA DEPLOYMENT, bukan nama keluarga model.
        // Local  : "model" = id model hasil LocalModelResolver.
        return new ChatClient(settings.Model, new ApiKeyCredential(settings.ApiKey), options);
    }

    /// <summary>Helper untuk menulis respons streaming ke konsol, mengembalikan teks lengkap.</summary>
    public static async Task<string> StreamToConsoleAsync(
        ChatClient client,
        IEnumerable<ChatMessage> messages,
        ChatCompletionOptions? options = null,
        CancellationToken ct = default)
    {
        var sb = new System.Text.StringBuilder();
        await foreach (var update in client.CompleteChatStreamingAsync(messages, options, ct))
        {
            foreach (var part in update.ContentUpdate)
            {
                Console.Write(part.Text);
                sb.Append(part.Text);
            }
        }
        Console.WriteLine();
        return sb.ToString();
    }
}
