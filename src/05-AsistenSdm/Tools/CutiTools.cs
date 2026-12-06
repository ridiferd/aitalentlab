using System.ComponentModel;
using System.Globalization;
using System.Text;
using AsistenSdm.Rag;

namespace AsistenSdm.Tools;

/// <summary>Data pegawai fiktif (pengganti HRIS).</summary>
public sealed record Pegawai(string Nip, string Nama, DateOnly TanggalMasuk, int SisaCutiTahunIni, int SisaCutiTahunLalu);

/// <summary>
/// Fungsi C# yang dapat dipanggil model (tool calling).
/// Atribut [Description] menjadi bagian skema tool yang dibaca model:
/// tulis deskripsi seperti dokumentasi API untuk manusia.
/// </summary>
public sealed class CutiTools(IRetriever retriever, DateOnly? today = null)
{
    public static readonly IReadOnlyDictionary<string, Pegawai> DataPegawai = new Dictionary<string, Pegawai>
    {
        ["1001"] = new("1001", "Budi Santoso", new DateOnly(2021, 3, 1), 8, 2),
        ["1002"] = new("1002", "Sari Wulandari", new DateOnly(2026, 4, 6), 0, 0),
        ["1003"] = new("1003", "Andi Pratama", new DateOnly(2019, 8, 19), 0, 0),
    };

    // Libur nasional fiktif yang relevan untuk demo (akhir pekan dihitung otomatis)
    public static readonly HashSet<DateOnly> LiburNasional =
    [
        new(2026, 12, 25), new(2027, 1, 1), new(2027, 2, 17), new(2027, 3, 10)
    ];

    public DateOnly Today { get; } = today ?? DateOnly.FromDateTime(DateTime.Today);

    [Description("Mengembalikan tanggal hari ini dalam format yyyy-MM-dd. Panggil sebelum menghitung tenggat pengajuan.")]
    public string HariIni() => Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    [Description("Mencari pasal kebijakan cuti perusahaan yang relevan. Gunakan untuk SEMUA pertanyaan tentang aturan cuti. Hasil berisi teks pasal dan label sumber untuk sitasi.")]
    public async Task<string> CariKebijakan(
        [Description("Pertanyaan atau kata kunci, misal 'tenggat pengajuan cuti 5 hari'")] string pertanyaan)
    {
        var hits = await retriever.SearchAsync(pertanyaan, top: 3);
        if (hits.Count == 0) return "Tidak ada pasal yang relevan.";
        var sb = new StringBuilder();
        foreach (var h in hits) sb.AppendLine($"[{h.Chunk.Citation}]\n{h.Chunk.Text}\n");
        return sb.ToString();
    }

    [Description("Mengecek data pegawai dan sisa hak cuti tahunan berdasarkan NIP.")]
    public string CekSisaCuti([Description("Nomor induk pegawai, misal 1001")] string nip)
    {
        if (!DataPegawai.TryGetValue(nip.Trim(), out var p)) return $"NIP {nip} tidak ditemukan.";
        var masaKerjaBulan = (Today.Year - p.TanggalMasuk.Year) * 12 + Today.Month - p.TanggalMasuk.Month;
        return $"Nama: {p.Nama}; masa kerja: {masaKerjaBulan} bulan; " +
               $"sisa cuti tahun ini: {p.SisaCutiTahunIni} hari; sisa cuti tahun lalu: {p.SisaCutiTahunLalu} hari " +
               $"(berlaku sampai 30 Juni {Today.Year + 1}); total tersedia: {p.SisaCutiTahunIni + p.SisaCutiTahunLalu} hari.";
    }

    [Description("Menghitung jumlah hari kerja (tanpa akhir pekan dan libur nasional) di antara dua tanggal, inklusif.")]
    public string HitungHariKerja(
        [Description("Tanggal mulai, format yyyy-MM-dd")] string tanggalMulai,
        [Description("Tanggal selesai, format yyyy-MM-dd")] string tanggalSelesai)
    {
        if (!TryParse(tanggalMulai, out var a) || !TryParse(tanggalSelesai, out var b))
            return "Format tanggal harus yyyy-MM-dd.";
        if (b < a) return "Tanggal selesai lebih awal dari tanggal mulai.";
        return $"{CountWorkDays(a, b)} hari kerja";
    }

    [Description("Menghitung jumlah hari kerja dari hari ini sampai sebelum tanggal mulai cuti, untuk mengecek tenggat pengajuan.")]
    public string HitungTenggat([Description("Tanggal mulai cuti, format yyyy-MM-dd")] string tanggalMulai)
    {
        if (!TryParse(tanggalMulai, out var a)) return "Format tanggal harus yyyy-MM-dd.";
        if (a <= Today) return "Tanggal mulai sudah lewat atau hari ini.";
        return $"{CountWorkDays(Today.AddDays(1), a.AddDays(-1))} hari kerja sebelum tanggal mulai";
    }

    // ---------- Logika deterministik (dipakai tool dan validator) ----------
    public static int CountWorkDays(DateOnly start, DateOnly end)
    {
        var n = 0;
        for (var d = start; d <= end; d = d.AddDays(1))
        {
            if (d.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !LiburNasional.Contains(d)) n++;
        }
        return n;
    }

    public static bool TryParse(string s, out DateOnly d) =>
        DateOnly.TryParseExact(s.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d);
}
