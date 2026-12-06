using System.ComponentModel;
using System.Text.Json.Serialization;
using AsistenSdm.Tools;

namespace AsistenSdm.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JenisCuti
{
    Tahunan,
    Sakit,
    AlasanPenting,
    Melahirkan,
    DiLuarTanggungan
}

/// <summary>
/// Kontrak output (structured output). Skema JSON dibuat otomatis dari tipe ini,
/// sehingga spec, kode, dan output model memakai satu definisi yang sama.
/// </summary>
[Description("Draf pengajuan cuti yang siap ditinjau atasan")]
public sealed record PengajuanCuti
{
    [Description("NIP pegawai")] public required string Nip { get; init; }
    [Description("Nama pegawai sesuai data HRIS")] public required string Nama { get; init; }
    [Description("Jenis cuti")] public required JenisCuti Jenis { get; init; }
    [Description("Tanggal mulai, yyyy-MM-dd")] public required string TanggalMulai { get; init; }
    [Description("Tanggal selesai, yyyy-MM-dd")] public required string TanggalSelesai { get; init; }
    [Description("Jumlah hari kerja cuti menurut hasil tool HitungHariKerja")] public required int JumlahHariKerja { get; init; }
    [Description("Alasan singkat dari pegawai")] public required string Alasan { get; init; }
    [Description("Apakah pengajuan memenuhi kebijakan menurut penilaian asisten")] public required bool MemenuhiKetentuan { get; init; }
    [Description("Catatan ketentuan yang dilanggar atau perlu perhatian")] public List<string> Catatan { get; init; } = [];
    [Description("Label sumber pasal yang dirujuk, misal kebijakan-cuti.md#Pasal 3")] public List<string> Sumber { get; init; } = [];
}

public sealed record HasilValidasi(bool Valid, IReadOnlyList<string> Pelanggaran, IReadOnlyList<string> Peringatan);

/// <summary>
/// Validator deterministik: kode memeriksa ulang hasil model terhadap kebijakan.
/// Prinsip: LLM menyusun, kode memutuskan. Aritmetika dan aturan bisnis tidak diserahkan ke model.
/// </summary>
public static class PengajuanValidator
{
    public static HasilValidasi Validasi(PengajuanCuti p, DateOnly today)
    {
        var err = new List<string>();
        var warn = new List<string>();

        if (!CutiTools.DataPegawai.TryGetValue(p.Nip, out var peg)) err.Add($"NIP {p.Nip} tidak terdaftar.");
        if (!CutiTools.TryParse(p.TanggalMulai, out var mulai)) err.Add("TanggalMulai bukan format yyyy-MM-dd.");
        if (!CutiTools.TryParse(p.TanggalSelesai, out var selesai)) err.Add("TanggalSelesai bukan format yyyy-MM-dd.");
        if (err.Count > 0) return new(false, err, warn);

        if (selesai < mulai) err.Add("Tanggal selesai lebih awal dari tanggal mulai.");
        if (mulai <= today) err.Add("Tanggal mulai harus setelah hari ini.");

        var hariKerja = CutiTools.CountWorkDays(mulai, selesai);
        if (hariKerja != p.JumlahHariKerja)
            warn.Add($"JumlahHariKerja dari model ({p.JumlahHariKerja}) dikoreksi menjadi {hariKerja} oleh validator.");

        if (p.Jenis == JenisCuti.Tahunan && peg is not null)
        {
            var masaKerjaBulan = (today.Year - peg.TanggalMasuk.Year) * 12 + today.Month - peg.TanggalMasuk.Month;
            if (masaKerjaBulan < 12) err.Add("Pasal 2: masa kerja kurang dari 12 bulan, belum berhak cuti tahunan.");

            var tersedia = peg.SisaCutiTahunIni + peg.SisaCutiTahunLalu;
            if (hariKerja > tersedia) err.Add($"Sisa cuti tidak cukup: butuh {hariKerja}, tersedia {tersedia} hari.");

            var tenggat = mulai > today ? CutiTools.CountWorkDays(today.AddDays(1), mulai.AddDays(-1)) : 0;
            var minimal = hariKerja <= 3 ? 3 : 7;
            if (tenggat < minimal) err.Add($"Pasal 3: diajukan {tenggat} hari kerja sebelumnya, minimal {minimal} hari kerja.");

            if (hariKerja > 6) warn.Add("Pasal 4: lebih dari 6 hari kerja berturut-turut, perlu persetujuan Direktur.");
        }

        if (p.Sumber.Count == 0) warn.Add("Tidak ada sitasi pasal; jawaban sulit diaudit.");
        if (p.MemenuhiKetentuan && err.Count > 0) warn.Add("Model menyatakan memenuhi ketentuan, tetapi validator menemukan pelanggaran.");

        return new(err.Count == 0, err, warn);
    }
}
