# DEMO SCRIPT: KATETIGAMA AI Talents (AI Engineer)

**Sesi:** AI Generatif, Anatomi Aplikasi AI, Copilot, Microsoft Foundry API, Prompt Engineering, Integrasi API dengan Foundry Local
**Waktu:** 09.00 sampai 13.00 WIB | **Bahasa:** Indonesia | **Kode:** C# (.NET 10) | **Proyek:** KatetigamaAiLab

---

## Persiapan H-1 (wajib)

- [ ] `dotnet --version` menunjukkan 10.x
- [ ] VS Code + C# Dev Kit + GitHub Copilot Chat aktif dan sudah login
- [ ] `winget install Microsoft.FoundryLocal`, lalu `foundry model run phi-4-mini` (unduh model beberapa GB, lakukan di jaringan cepat)
- [ ] Deployment chat di Microsoft Foundry (contoh nama: `gpt-4.1-mini`), uji di playground
- [ ] Kunci gratis cadangan: Gemini API (aistudio.google.com/apikey), GitHub Models (PAT izin Models: read), Groq (console.groq.com/keys); uji `--provider gemini`, `github`, `groq`
- [ ] Jalankan `dotnet run --project src/01-HelloFoundry -- --provider gemini --models` untuk memastikan nama model default masih berlaku
- [ ] Informasikan ke peserta H-1: siapkan akun Google atau GitHub (untuk kunci gratis) bila tidak punya langganan Azure
- [ ] Salin `scripts/set-env.ps1` ke `scripts/set-env.local.ps1`, isi endpoint dan key
- [ ] `dotnet build` sukses; jalankan ketiga konfigurasi Run and Debug sekali (cache NuGet terisi)
- [ ] Siapkan rekaman layar cadangan untuk Demo 3 (jika internet venue bermasalah)
- [ ] Bagikan ke panitia: tautan pre-test, post-test, dan zip proyek untuk peserta

## Rundown dan titik demo

| Waktu | Slide | Aktivitas |
|---|---|---|
| 09.00 | 1 sampai 3 | Pembukaan, pre-test 10 menit |
| 09.15 | 4 sampai 8 | 01 AI Generatif |
| 09.45 | 9 sampai 13 | 02 Anatomi Aplikasi AI |
| 10.15 | 14 sampai 17 | 03 Copilot + **Demo 1** |
| 10.45 | | Istirahat (minta peserta mulai `foundry model run phi-4-mini`) |
| 11.00 | 18 sampai 22 | 04 Prompt Engineering + **Demo 2** |
| 11.30 | 23 sampai 29 | 05 Foundry API + **Demo 3** + alternatif gratis |
| 12.00 | 30 sampai 36 | 06 **Hands-on** |
| 12.40 | 37 sampai 38 | Ringkasan, post-test |
| 12.50 | | Tanya jawab |

---

## Demo 1: GitHub Copilot di VS Code (10 menit, slide 16)

1. Buka folder `KatetigamaAiLab` di VS Code.
2. Buat file `.github/copilot-instructions.md`:
   ```markdown
   # Instruksi proyek KatetigamaAiLab
   - Bahasa: C# (.NET 10), nullable aktif
   - Akses model lewat ChatClientFactory
   - API key HANYA dari environment variable, jangan hardcode
   - Komentar kode dalam Bahasa Indonesia
   ```
3. **Mode Ask**, buka `ChatClientFactory.cs`, ketik:
   > Jelaskan alur kelas ini dan kenapa parameter model berbeda antara Foundry dan Foundry Local.
4. **Mode Agent**, ketik:
   > Tambahkan perintah /token di 02-ChatConsole yang menampilkan jumlah pesan dan perkiraan token riwayat (estimasi 4 karakter per token). Jangan ubah file lain selain Program.cs.
5. Tinjau diff bersama peserta. Tekankan: baca, jalankan, baru terima.
6. Jika waktu sempit: lewati langkah 4, cukup tunjukkan Ask.

**Pesan kunci:** instruksi proyek membuat saran Copilot konsisten dengan standar tim.

---

## Demo 2: Prompt Lab (10 menit, slide 21)

```powershell
. .\scripts\set-env.local.ps1
dotnet run --project src/03-PromptLab -- --provider local
```

Narasi per pola:
- **Pola 1 (zero-shot):** tunjukkan output panjang dengan kategori bebas.
- **Pola 2 (PKTFB):** output tiga baris, kategori sesuai daftar.
- **Pola 3 (few-shot + JSON):** baris hijau `[Validasi] JSON valid`.

Pertanyaan diskusi: "Prompt sudah ketat, kenapa validasi di kode tetap perlu?" Jawaban: output LLM non-deterministik; sistem hilir butuh jaminan.

Variasi bila waktu cukup: jalankan `--provider foundry --pola 3` untuk membandingkan model besar dan kecil.

---

## Demo 3: Microsoft Foundry API (10 menit, slide 24 sampai 26)

1. Buka https://ai.azure.com, masuk ke proyek, tunjukkan **Model catalog**.
2. Buka deployment yang sudah dibuat; tunjukkan **nama deployment** vs nama model.
3. Playground: system prompt PKTFB dari slide 19, uji satu keluhan.
4. Tunjukkan halaman endpoint dan key (sensor key di layar!).
5. Terminal:
   ```powershell
   dotnet run --project src/01-HelloFoundry -- --provider foundry
   ```
6. Tunjukkan baris `[Token] input/output`: dasar perhitungan biaya.
7. Simulasi error: ubah sementara `$env:FOUNDRY_DEPLOYMENT="salah"`, jalankan lagi, tunjukkan 404 DeploymentNotFound. Kembalikan nilainya.

**Cadangan:** jika internet venue gagal, putar rekaman layar dan lanjut ke Foundry Local.

### Demo 3c: alternatif gratis tanpa Azure (5 menit, slide 28 sampai 29)

1. Tampilkan tabel penyedia (slide 28): Gemini API, GitHub Models, Groq memakai OpenAI SDK yang sama.
2. Live: buka https://aistudio.google.com/apikey, buat API key (sensor di layar).
3. Terminal:
   ```powershell
   $env:GEMINI_API_KEY = "..."
   dotnet run --project src/01-HelloFoundry -- --provider gemini
   dotnet run --project src/01-HelloFoundry -- --provider gemini --models
   ```
4. Tekankan: kode tidak berubah, hanya `--provider`. Tier gratis dibatasi per menit dan per hari, jangan untuk data sensitif.
5. Minta setiap peserta tanpa Azure membuat satu kunci (Gemini atau GitHub Models) sebelum hands-on.

---

## Hands-on: Foundry Local + C# (40 menit, slide 33)

| Menit | Langkah | Checkpoint |
|---|---|---|
| 0 | `foundry model run phi-4-mini`, ajukan satu pertanyaan, `/exit` | model menjawab di terminal |
| 5 | Buka proyek, `dotnet build` | build sukses |
| 10 | `. .\scripts\set-env.ps1` | `LOCAL_ENDPOINT` tercetak dengan port |
| 15 | F5: **02 Chat (Foundry Local)**, coba `/info`, `/reset` | **Checkpoint 1:** chat lokal jalan |
| 25 | Isi `GEMINI_API_KEY` (atau `GITHUB_TOKEN`, `GROQ_API_KEY`, `FOUNDRY_*`), F5: **02 Chat (Gemini API, gratis)** | jawaban dari cloud |
| 30 | Tantangan dengan Copilot Agent (di bawah) | **Checkpoint 2** |
| 38 | Bagikan hasil 1 sampai 2 peserta | |

**Prompt tantangan untuk Copilot Agent:**
> Di 02-ChatConsole, tambahkan fallback: jika panggilan ke provider cloud (foundry, gemini, github, atau groq) gagal karena exception jaringan, 429, atau 5xx, tampilkan peringatan lalu ulangi permintaan yang sama ke provider local memakai AiSettings.LoadAsync(AiProvider.Local). Pertahankan riwayat percakapan.

**Bonus Windows:** `dotnet run --project src/04-FoundryLocalSdk` (SDK in-process, tanpa CLI).

### Troubleshooting peserta

| Gejala | Solusi |
|---|---|
| Connection refused | `foundry service status`, jalankan ulang `set-env.ps1` |
| Request to local service failed | `foundry service restart` |
| Model tidak ditemukan | `foundry model run phi-4-mini` |
| 404 DeploymentNotFound | cek nama deployment |
| 401 | salin ulang key/token; untuk GitHub pastikan izin Models: read |
| 429 (Gemini, GitHub, Groq) | kuota gratis habis: tunggu 1 menit atau ganti provider |
| 404 model (Gemini, Groq) | `--models`, lalu isi `GEMINI_MODEL` / `GROQ_MODEL` |
| Lambat di CPU | wajar; streaming tetap jalan |
| Restore NuGet gagal (jaringan kantor) | `dotnet nuget locals all --clear`, coba hotspot |
| Laptop tanpa admin (tidak bisa winget) | lewati Foundry Local, pakai `--provider gemini` atau `github` |

---

## Penutup

- Slide 35: lima poin bawa pulang.
- Bagikan post-test (10 menit). Kunci jawaban ada di dokumen soal; bahas singkat jika waktu tersisa.
