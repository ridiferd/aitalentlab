# Constitution: KatetigamaAiLab

Versi 1.0.0 | Disahkan 2026-12-02

Prinsip yang tidak boleh dilanggar oleh manusia maupun AI agent saat membuat spec, plan, tasks, dan kode.

## I. Spec dulu, kode kemudian
Setiap fitur dimulai dari `spec.md` yang menjelaskan APA dan MENGAPA, bukan BAGAIMANA. Kode tanpa spec yang disetujui tidak boleh di-merge.

## II. Grounded by default
Jawaban tentang kebijakan WAJIB berasal dari dokumen sumber melalui retrieval dan WAJIB menyertakan sitasi pasal. Jika sumber tidak memuat jawaban, sistem menyatakan "tidak ditemukan".

## III. LLM menyusun, kode memutuskan
Aritmetika tanggal, sisa cuti, dan aturan bisnis dihitung oleh kode deterministik (tool atau validator), bukan oleh model. Output model untuk proses hilir WAJIB berupa structured output yang divalidasi.

## IV. Provider-agnostic
Akses model hanya melalui `Microsoft.Extensions.AI` (`IChatClient`, `IEmbeddingGenerator`) dan `AiSettings`. Tidak ada SDK khusus penyedia di logika aplikasi. Semua fitur harus berjalan minimal di satu provider gratis (local, gemini, atau github).

## V. Keamanan kredensial dan data
API key hanya dari environment variable. Tidak ada data pribadi nyata di repositori; data pegawai bersifat fiktif. System prompt menolak instruksi pengguna yang mencoba mengubah aturan.

## VI. Teruji
Setiap acceptance criteria di spec memiliki uji otomatis untuk bagian deterministik (`tests/`). `dotnet test` harus hijau sebelum demo.

## Standar teknis
- C# .NET 10, nullable aktif, komentar dalam Bahasa Indonesia
- Aplikasi konsol, satu solusi `KatetigamaAiLab.sln`
- Tanpa layanan berbayar wajib; Azure AI Search opsional untuk produksi

## Tata kelola
Perubahan constitution memerlukan persetujuan trainer dan kenaikan versi.
