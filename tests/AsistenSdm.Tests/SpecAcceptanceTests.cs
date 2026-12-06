using AsistenSdm.Models;
using AsistenSdm.Rag;
using AsistenSdm.Tools;
using Xunit;

namespace AsistenSdm.Tests;

/// <summary>
/// Uji penerimaan yang diturunkan dari spec.md (FR = functional requirement, AC = acceptance criteria).
/// Tidak memanggil LLM: yang diuji adalah bagian deterministik yang menjadi pagar pengaman.
/// </summary>
public class SpecAcceptanceTests
{
    private static readonly DateOnly Today = new(2026, 12, 2); // Rabu
    private static IReadOnlyList<Chunk> Chunks() =>
        DocumentChunker.ChunkMarkdown(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "data", "kebijakan-cuti.md")), "kebijakan-cuti.md");

    [Fact(DisplayName = "FR-01: setiap pasal menjadi chunk dengan label sitasi")]
    public void Chunker_MenghasilkanSatuChunkPerPasal()
    {
        var chunks = Chunks();
        Assert.Equal(10, chunks.Count);
        Assert.Contains(chunks, c => c.Citation == "kebijakan-cuti.md#Pasal 3");
    }

    [Theory(DisplayName = "FR-02: retrieval menemukan pasal yang tepat")]
    [InlineData("sisa cuti tahun lalu hangus kapan", "Pasal 5")]
    [InlineData("tenggat pengajuan cuti lebih dari 3 hari", "Pasal 3")]
    [InlineData("menikah dapat cuti berapa hari", "Pasal 8")]
    [InlineData("surat keterangan dokter", "Pasal 7")]
    public async Task KeywordRetriever_TopHitBenar(string q, string pasal)
    {
        var hits = await new KeywordRetriever(Chunks()).SearchAsync(q, top: 3);
        Assert.Contains(hits, h => h.Chunk.Citation.EndsWith(pasal));
    }

    [Fact(DisplayName = "FR-04: hari kerja tidak menghitung akhir pekan dan libur nasional")]
    public void HitungHariKerja_MelewatiLibur()
    {
        // 21 Des 2026 (Senin) s.d. 28 Des 2026 (Senin): 6 hari Senin sampai Jumat, dikurangi libur 25 Des = 5
        Assert.Equal(5, CutiTools.CountWorkDays(new(2026, 12, 21), new(2026, 12, 28)));
    }

    [Fact(DisplayName = "AC-01: pengajuan valid lolos validator")]
    public void Validator_PengajuanValid()
    {
        var p = Draf("1001", "2026-12-14", "2026-12-16", 3);
        Assert.True(PengajuanValidator.Validasi(p, Today).Valid);
    }

    [Fact(DisplayName = "AC-02: pegawai < 12 bulan ditolak (Pasal 2)")]
    public void Validator_MasaKerjaKurang()
    {
        var r = PengajuanValidator.Validasi(Draf("1002", "2026-12-14", "2026-12-15", 2), Today);
        Assert.False(r.Valid);
        Assert.Contains(r.Pelanggaran, e => e.StartsWith("Pasal 2"));
    }

    [Fact(DisplayName = "AC-03: tenggat kurang dari ketentuan ditolak (Pasal 3)")]
    public void Validator_TenggatKurang()
    {
        var r = PengajuanValidator.Validasi(Draf("1001", "2026-12-04", "2026-12-04", 1), Today);
        Assert.False(r.Valid);
        Assert.Contains(r.Pelanggaran, e => e.StartsWith("Pasal 3"));
    }

    [Fact(DisplayName = "AC-04: hitungan hari kerja dari model dikoreksi validator")]
    public void Validator_KoreksiAritmetika()
    {
        var r = PengajuanValidator.Validasi(Draf("1001", "2026-12-14", "2026-12-16", 5), Today);
        Assert.Contains(r.Peringatan, w => w.Contains("dikoreksi menjadi 3"));
    }

    private static PengajuanCuti Draf(string nip, string mulai, string selesai, int hari) => new()
    {
        Nip = nip, Nama = "uji", Jenis = JenisCuti.Tahunan, TanggalMulai = mulai, TanggalSelesai = selesai,
        JumlahHariKerja = hari, Alasan = "uji", MemenuhiKetentuan = true, Sumber = ["kebijakan-cuti.md#Pasal 3"]
    };
}
