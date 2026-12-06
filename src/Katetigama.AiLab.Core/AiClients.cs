using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Embeddings;

namespace Katetigama.AiLab.Core;

/// <summary>
/// Pabrik klien Microsoft.Extensions.AI (sesi 2).
/// IChatClient dan IEmbeddingGenerator membuat kode RAG, tool calling, dan structured output
/// tidak terikat ke satu penyedia.
/// </summary>
public static class AiClients
{
    public const string EmbeddingModelVar = "EMBEDDING_MODEL";                     // override untuk semua provider
    public const string FoundryEmbeddingDeploymentVar = "FOUNDRY_EMBEDDING_DEPLOYMENT";

    /// <summary>IChatClient dengan function invocation otomatis (tool calling loop ditangani middleware).</summary>
    public static IChatClient CreateChatClient(AiSettings settings, bool enableTools = true)
    {
        IChatClient inner = ChatClientFactory.Create(settings).AsIChatClient();
        var builder = new ChatClientBuilder(inner);
        if (enableTools)
        {
            builder.UseFunctionInvocation();
        }
        return builder.Build();
    }

    /// <summary>
    /// Embedding generator bila provider punya model embedding.
    /// Mengembalikan null untuk provider tanpa embedding (local, groq), sehingga RAG memakai pencarian kata kunci.
    /// </summary>
    public static IEmbeddingGenerator<string, Embedding<float>>? TryCreateEmbeddingGenerator(AiSettings settings)
    {
        var model = Environment.GetEnvironmentVariable(EmbeddingModelVar) is { Length: > 0 } m
            ? m
            : settings.Provider switch
            {
                AiProvider.GitHub => "openai/text-embedding-3-small",
                AiProvider.Gemini => "gemini-embedding-001",
                AiProvider.Foundry => Environment.GetEnvironmentVariable(FoundryEmbeddingDeploymentVar),
                _ => null
            };

        if (string.IsNullOrWhiteSpace(model)) return null;

        var client = new EmbeddingClient(
            model,
            new ApiKeyCredential(settings.ApiKey),
            new OpenAIClientOptions { Endpoint = new Uri(settings.Endpoint) });

        return client.AsIEmbeddingGenerator();
    }
}
