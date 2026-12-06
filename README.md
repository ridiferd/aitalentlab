# KatetigamaAiLab

Proyek lab untuk sesi **AI Generatif, Anatomi Aplikasi AI, Copilot, Microsoft Foundry API, Prompt Engineering, dan Integrasi API dengan Foundry Local** pada Program KATETIGAMA AI Talents (AI Engineer).

Satu kode C#, banyak tujuan. Semua penyedia memakai API yang kompatibel dengan OpenAI, jadi perbedaannya hanya di konfigurasi (`--provider`).

| `--provider` | Penyedia | Biaya | Kredensial |
|---|---|---|---|
| `local` | Foundry Local (laptop) | gratis, offline | tidak perlu |
| `gemini` | Google Gemini API | kuota gratis | `GEMINI_API_KEY` dari Google AI Studio |
| `github` | GitHub Models | kuota gratis setiap akun GitHub | `GITHUB_TOKEN` (PAT, izin Models: read) |
| `groq` | Groq | kuota gratis | `GROQ_API_KEY` dari console.groq.com |
| `foundry` | Microsoft Foundry | berbayar (langganan Azure) | `FOUNDRY_ENDPOINT`, `FOUNDRY_API_KEY`, `FOUNDRY_DEPLOYMENT` |
| `compat` | lainnya (OpenRouter, Ollama, LM Studio) | bervariasi | `COMPAT_ENDPOINT`, `COMPAT_API_KEY`, `COMPAT_MODEL` |

Kuota gratis dibatasi per menit dan per hari dan dapat berubah; cocok untuk belajar dan prototipe, bukan produksi.

## Struktur

| Proyek | Isi | Dipakai di sesi |
|---|---|---|
| `Katetigama.AiLab.Core` | `AiSettings`, `ChatClientFactory`, `LocalModelResolver`, `ModelLister` | semua |
| `01-HelloFoundry` | satu request, tampilkan pemakaian token; `--models` untuk daftar model | 05 Foundry API |
| `02-ChatConsole` | chatbot streaming + riwayat, `--provider local/foundry` | 06 Hands-on |
| `03-PromptLab` | zero-shot vs PKTFB vs few-shot + JSON tervalidasi | 04 Prompt Engineering |
| `04-FoundryLocalSdk` | bonus, Windows 11: SDK in-process tanpa CLI | 06 Bonus |
| `05-AsistenSdm` | **Sesi 2**: RAG + tool calling + structured output, mode `rag`, `agen`, `json`, `cari` | Sesi 2 |
| `tests/AsistenSdm.Tests` | uji penerimaan dari spec (tanpa LLM) | Sesi 2 |
| `spec-cadangan/` | constitution, spec, plan, tasks hasil Spec Kit (cadangan) | Sesi 2 |

## Prasyarat

- .NET SDK 10 (`dotnet --version`)
- VS Code + C# Dev Kit, atau Visual Studio 2026
- Foundry Local: `winget install Microsoft.FoundryLocal` (Windows) atau `brew tap microsoft/foundrylocal && brew install foundrylocal` (macOS)
- Minimal satu penyedia cloud: Gemini API, GitHub Models, Groq (gratis), atau Microsoft Foundry (https://ai.azure.com)

## Langkah cepat (Foundry Local)

```powershell
foundry --version
foundry model run phi-4-mini        # unduh + muat model, uji chat di terminal, keluar dengan /exit
foundry service status              # catat port endpoint
. .\scripts\set-env.ps1             # atau salin ke set-env.local.ps1 lalu isi
dotnet build
dotnet run --project src/02-ChatConsole -- --provider local
```

## Langkah cepat (cloud gratis, tanpa Azure)

**Gemini API**
1. Buka https://aistudio.google.com/apikey, login akun Google, buat API key.
2. `$env:GEMINI_API_KEY = "..."`
3. `dotnet run --project src/02-ChatConsole -- --provider gemini`

**GitHub Models**
1. https://github.com/settings/personal-access-tokens > fine-grained token > Permissions: Models (read).
2. `$env:GITHUB_TOKEN = "..."`
3. `dotnet run --project src/02-ChatConsole -- --provider github`

**Groq**
1. https://console.groq.com/keys > Create API Key.
2. `$env:GROQ_API_KEY = "..."`
3. `dotnet run --project src/02-ChatConsole -- --provider groq`

Jika model default sudah tidak tersedia: `dotnet run --project src/01-HelloFoundry -- --provider gemini --models`, lalu isi `GEMINI_MODEL` (atau `GITHUB_MODEL`, `GROQ_MODEL`).

## Langkah cepat (Microsoft Foundry cloud)

1. Portal Foundry > proyek > deploy model chat (contoh `gpt-4.1-mini`).
2. Salin endpoint `https://NAMA-RESOURCE.openai.azure.com/openai/v1/` dan API key.
3. Isi `FOUNDRY_ENDPOINT`, `FOUNDRY_API_KEY`, `FOUNDRY_DEPLOYMENT` lalu:

```powershell
dotnet run --project src/01-HelloFoundry -- --provider foundry
```

Di VS Code, pilih konfigurasi pada panel **Run and Debug** (F5).

## Sesi 2: AsistenSDM (RAG, tool calling, structured output)

```powershell
dotnet test                                                                  # uji penerimaan dari spec
dotnet run --project src/05-AsistenSdm -- --provider local --mode cari       # retrieval saja, tanpa LLM
dotnet run --project src/05-AsistenSdm -- --provider github --mode rag       # RAG klasik + sitasi
dotnet run --project src/05-AsistenSdm -- --provider github --mode agen      # tool calling
dotnet run --project src/05-AsistenSdm -- --provider github --mode json "NIP 1001, cuti 14 sampai 16 Desember 2026 untuk acara keluarga"
```

- Embedding (retrieval vektor) otomatis aktif untuk `github` (openai/text-embedding-3-small), `gemini` (gemini-embedding-001), dan `foundry` (isi `FOUNDRY_EMBEDDING_DEPLOYMENT`). Provider lain memakai retrieval kata kunci. Paksa kata kunci dengan `--keyword`; ganti model dengan `EMBEDDING_MODEL`.
- Spec driven development: `uv tool install specify-cli --from git+https://github.com/github/spec-kit.git`, lalu `specify init --here` (pilih GitHub Copilot saat ditanya). Artefak cadangan di `spec-cadangan/`.
- Data pegawai dan kebijakan cuti bersifat fiktif.

## Troubleshooting

| Gejala | Penyebab umum | Solusi |
|---|---|---|
| `Connection refused` ke localhost | port Foundry Local berubah | `foundry service status`, perbarui `LOCAL_ENDPOINT` |
| `Request to local service failed` | binding port bermasalah | `foundry service restart` |
| `Model 'phi-4-mini' tidak ditemukan` | model belum dimuat | `foundry model run phi-4-mini` |
| 404 DeploymentNotFound | nilai `FOUNDRY_DEPLOYMENT` bukan nama deployment | cek nama di portal |
| 401 | key salah atau dari resource lain | salin ulang key |
| Respons lokal lambat | model berjalan di CPU | wajar untuk token pertama; pakai model lebih kecil |
| 429 Too Many Requests (Gemini, GitHub, Groq) | kuota gratis per menit/hari habis | tunggu, ganti model lebih kecil, atau pindah provider |
| 404 model not found (Gemini, Groq) | nama model default sudah diganti penyedia | `--models` lalu isi `*_MODEL` |
| `04-FoundryLocalSdk` gagal build di macOS | target Windows | build proyek lain saja: `dotnet build src/02-ChatConsole` |

## Catatan keamanan

API key dan token **tidak boleh** ditulis di source code atau di-commit. Jangan mengirim data sensitif ke layanan gratis: syarat penggunaan data pada tier gratis bisa berbeda dengan tier berbayar. Untuk produksi gunakan Microsoft Entra ID (`DefaultAzureCredential`) alih alih API key.
