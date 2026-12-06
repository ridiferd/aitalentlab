# Artefak Spec Kit cadangan

Artefak ini adalah hasil alur Spec Kit untuk fitur AsistenSDM, disiapkan sebagai **cadangan** bila peserta:
- kehabisan kuota Copilot Free saat `/speckit.*`, atau
- tidak bisa memasang `uv` / `specify` di laptop kantor.

## Cara pakai
1. Jalankan `specify init --here` (pilih GitHub Copilot saat ditanya) di root KatetigamaAiLab (atau lewati bila tidak bisa).
2. Salin `spec-cadangan/.specify/memory/constitution.md` ke `.specify/memory/constitution.md`.
3. Salin `spec-cadangan/specs/001-asisten-sdm/` ke `specs/001-asisten-sdm/`.
4. Lanjutkan dari `/speckit.analyze` atau `/speckit.implement`.

Implementasi referensinya ada di `src/05-AsistenSdm` dan `tests/AsistenSdm.Tests`. Untuk hands-on, peserta boleh memulai dari branch kosong lalu membandingkan hasil agent dengan implementasi referensi.
