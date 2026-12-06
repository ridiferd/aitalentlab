# Instruksi proyek KatetigamaAiLab

- Ikuti `.specify/memory/constitution.md` (atau `spec-cadangan/.specify/memory/constitution.md`).
- Bahasa: C# (.NET 10), nullable aktif, komentar dalam Bahasa Indonesia.
- Akses model HANYA lewat `AiSettings` + `AiClients` (Microsoft.Extensions.AI). Jangan tambah SDK khusus penyedia.
- API key HANYA dari environment variable. Jangan hardcode.
- Aritmetika tanggal dan aturan bisnis di kode deterministik (tool/validator), bukan di prompt.
- Setiap acceptance criteria di spec punya uji di `tests/` yang tidak memanggil LLM.
- Sebelum menyatakan selesai: `dotnet build` dan `dotnet test` harus hijau.
