namespace Katetigama.AiLab.Core;

/// <summary>Penyedia model yang didukung lab. Semuanya memakai API yang kompatibel dengan OpenAI.</summary>
public enum AiProvider
{
    /// <summary>Foundry Local (di laptop, gratis, offline). Endpoint http://localhost:PORT/v1</summary>
    Local,

    /// <summary>Microsoft Foundry (cloud, butuh langganan Azure). Endpoint https://RESOURCE.openai.azure.com/openai/v1/</summary>
    Foundry,

    /// <summary>Google Gemini API, kuota gratis lewat Google AI Studio.</summary>
    Gemini,

    /// <summary>GitHub Models, kuota gratis untuk setiap akun GitHub (token dengan izin models:read).</summary>
    GitHub,

    /// <summary>Groq, kuota gratis lewat console.groq.com.</summary>
    Groq,

    /// <summary>Penyedia lain yang kompatibel OpenAI (misal OpenRouter, Ollama, LM Studio).</summary>
    Compat
}

/// <summary>
/// Konfigurasi koneksi model. Semua nilai dibaca dari environment variable
/// supaya API key tidak pernah masuk ke source code atau git.
/// </summary>
public sealed record AiSettings(AiProvider Provider, string Endpoint, string ApiKey, string Model)
{
    // ---------- Microsoft Foundry ----------
    public const string FoundryEndpointVar = "FOUNDRY_ENDPOINT";     // https://RESOURCE.openai.azure.com/openai/v1/
    public const string FoundryApiKeyVar = "FOUNDRY_API_KEY";
    public const string FoundryDeploymentVar = "FOUNDRY_DEPLOYMENT"; // NAMA DEPLOYMENT

    // ---------- Foundry Local ----------
    public const string LocalEndpointVar = "LOCAL_ENDPOINT";         // http://localhost:PORT/v1 (foundry service status)
    public const string LocalModelVar = "LOCAL_MODEL";               // alias, misal phi-4-mini

    // ---------- Alternatif gratis ----------
    public const string GeminiApiKeyVar = "GEMINI_API_KEY";          // https://aistudio.google.com/apikey
    public const string GeminiModelVar = "GEMINI_MODEL";
    public const string GitHubTokenVar = "GITHUB_TOKEN";             // PAT fine-grained, izin Models: read
    public const string GitHubModelVar = "GITHUB_MODEL";
    public const string GroqApiKeyVar = "GROQ_API_KEY";              // https://console.groq.com/keys
    public const string GroqModelVar = "GROQ_MODEL";
    public const string CompatEndpointVar = "COMPAT_ENDPOINT";
    public const string CompatApiKeyVar = "COMPAT_API_KEY";
    public const string CompatModelVar = "COMPAT_MODEL";

    // Endpoint resmi yang kompatibel OpenAI
    public const string GeminiEndpoint = "https://generativelanguage.googleapis.com/v1beta/openai";
    public const string GitHubEndpoint = "https://models.github.ai/inference";
    public const string GroqEndpoint = "https://api.groq.com/openai/v1";

    // Model default. Nama model berubah cepat: ganti lewat environment variable bila sudah tidak tersedia.
    public const string GeminiDefaultModel = "gemini-flash-latest";
    public const string GitHubDefaultModel = "openai/gpt-4.1-mini";
    public const string GroqDefaultModel = "openai/gpt-oss-20b";

    /// <summary>Baca provider dari argumen: --provider local | foundry | gemini | github | groq | compat.</summary>
    public static AiProvider ParseProvider(string[] args, AiProvider fallback = AiProvider.Local)
    {
        for (var i = 0; i < args.Length - 1; i++)
        {
            if (args[i] is "--provider" or "-p")
            {
                return Enum.TryParse<AiProvider>(args[i + 1], ignoreCase: true, out var p)
                    ? p
                    : throw new ArgumentException(
                        $"Provider '{args[i + 1]}' tidak dikenal. Pilihan: {string.Join(", ", Enum.GetNames<AiProvider>()).ToLowerInvariant()}");
            }
        }
        return fallback;
    }

    /// <summary>Membangun AiSettings dari environment variable sesuai provider.</summary>
    public static async Task<AiSettings> LoadAsync(AiProvider provider, CancellationToken ct = default)
    {
        switch (provider)
        {
            case AiProvider.Foundry:
            {
                var endpoint = Require(FoundryEndpointVar);
                if (!endpoint.EndsWith('/')) endpoint += "/";
                return new AiSettings(provider, endpoint, Require(FoundryApiKeyVar), Require(FoundryDeploymentVar));
            }

            case AiProvider.Gemini:
                return new AiSettings(provider, GeminiEndpoint, Require(GeminiApiKeyVar),
                    Optional(GeminiModelVar, GeminiDefaultModel));

            case AiProvider.GitHub:
                return new AiSettings(provider, GitHubEndpoint, Require(GitHubTokenVar),
                    Optional(GitHubModelVar, GitHubDefaultModel));

            case AiProvider.Groq:
                return new AiSettings(provider, GroqEndpoint, Require(GroqApiKeyVar),
                    Optional(GroqModelVar, GroqDefaultModel));

            case AiProvider.Compat:
                return new AiSettings(provider, Require(CompatEndpointVar).TrimEnd('/'),
                    Optional(CompatApiKeyVar, "notneeded"), Require(CompatModelVar));

            default: // Local
            {
                // Foundry Local: port dinamis, jadi endpoint wajib dicek ulang setiap service restart.
                var localEndpoint = Environment.GetEnvironmentVariable(LocalEndpointVar)
                    ?? throw new InvalidOperationException(
                        $"Environment variable {LocalEndpointVar} belum diisi. " +
                        "Jalankan 'foundry service status' lalu isi dengan http://localhost:PORT/v1");
                localEndpoint = localEndpoint.TrimEnd('/');

                var alias = Optional(LocalModelVar, "phi-4-mini");
                var modelId = await LocalModelResolver.ResolveAsync(localEndpoint, alias, ct);

                // Foundry Local tidak memeriksa API key, tetapi SDK OpenAI tetap mewajibkan nilai.
                return new AiSettings(AiProvider.Local, localEndpoint, "notneeded", modelId);
            }
        }
    }

    /// <summary>Apakah provider mendukung response_format JSON secara andal (dipakai PromptLab).</summary>
    public bool SupportsJsonMode => Provider is AiProvider.Foundry or AiProvider.GitHub or AiProvider.Groq;

    /// <summary>
    /// Apakah provider andal mendukung response_format json_schema (structured output native).
    /// Bila false, Microsoft.Extensions.AI menyisipkan skema JSON ke prompt dan kode tetap memvalidasi hasilnya.
    /// </summary>
    public bool SupportsJsonSchema => Provider is AiProvider.Foundry or AiProvider.GitHub;

    private static string Require(string name) =>
        Environment.GetEnvironmentVariable(name) is { Length: > 0 } v
            ? v
            : throw new InvalidOperationException($"Environment variable {name} belum diisi. Lihat scripts/set-env.ps1");

    private static string Optional(string name, string fallback) =>
        Environment.GetEnvironmentVariable(name) is { Length: > 0 } v ? v : fallback;

    // Jangan pernah mencetak API key
    public override string ToString() => $"{Provider} | {Endpoint} | model: {Model}";
}
