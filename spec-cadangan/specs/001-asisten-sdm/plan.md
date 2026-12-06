# Implementation Plan: AsistenSDM

**Branch**: `001-asisten-sdm` | **Spec**: [spec.md](./spec.md)

## Ringkasan
Aplikasi konsol C# `05-AsistenSdm` dengan tiga mode: `rag` (RAG klasik), `agen` (tool calling), `json` (structured output + validator). Memakai pustaka bersama `Katetigama.AiLab.Core`.

## Technical Context
- **Bahasa/Versi**: C# 13, .NET 10
- **Dependensi utama**: Microsoft.Extensions.AI, Microsoft.Extensions.AI.OpenAI, OpenAI SDK
- **Penyimpanan**: dokumen markdown + indeks di memori (tanpa database)
- **Testing**: xUnit, tanpa panggilan LLM
- **Provider**: local, gemini, github, groq, foundry, compat (lewat `AiSettings`)

## Constitution Check
| Prinsip | Status | Bukti |
|---|---|---|
| I Spec dulu | Lulus | spec.md disetujui |
| II Grounded | Lulus | FR-03, system prompt + sitasi |
| III Kode memutuskan | Lulus | `CutiTools`, `PengajuanValidator` |
| IV Provider-agnostic | Lulus | `IChatClient`, `IEmbeddingGenerator` |
| V Keamanan | Lulus | env var, data fiktif |
| VI Teruji | Lulus | `SpecAcceptanceTests` |

## Arsitektur
```
data/kebijakan-cuti.md
   └─ DocumentChunker ──> Chunk[]
          ├─ VectorRetriever (embedding, cosine)  [github, gemini, foundry]
          └─ KeywordRetriever (TF-IDF)            [local, groq, fallback]
IChatClient (UseFunctionInvocation)
   ├─ mode rag  : retrieve oleh kode -> prompt + konteks -> jawaban bersitasi
   ├─ mode agen : tools HariIni, CariKebijakan, CekSisaCuti, HitungHariKerja, HitungTenggat
   └─ mode json : tools + GetResponseAsync<PengajuanCuti> -> PengajuanValidator
```

## Struktur proyek
```
src/05-AsistenSdm/
  Program.cs
  data/kebijakan-cuti.md
  Rag/DocumentChunker.cs, Rag/Retrievers.cs
  Tools/CutiTools.cs
  Models/PengajuanCuti.cs (skema + validator)
tests/AsistenSdm.Tests/SpecAcceptanceTests.cs
```

## Keputusan desain
- **D1 Chunk per pasal**: dokumen kebijakan terstruktur; memotong per pasal menjaga satu aturan utuh.
- **D2 Dua retriever**: vektor untuk sinonim, kata kunci agar tetap gratis dan offline.
- **D3 Tool untuk aritmetika**: model sering salah menghitung tanggal (Prinsip III).
- **D4 Skema dari tipe C#**: `PengajuanCuti` menjadi satu sumber kebenaran untuk skema JSON dan kode.
- **D5 AllowMultipleToolCalls = false** saat structured output digabung tool calling.
