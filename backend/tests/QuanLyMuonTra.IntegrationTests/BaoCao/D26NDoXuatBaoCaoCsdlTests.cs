using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using QuanLyMuonTra.Modules.BaoCao.Application;
using Xunit.Abstractions;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

public sealed class D26NDoXuatBaoCaoCsdlTests(ITestOutputHelper output)
{
    private const int SoLanDo = 7;

    private static readonly CancellationToken Ct = CancellationToken.None;

    private static readonly string[] CacDinhDang = ["json", "xlsx", "csv"];

    [CanBatDoTestFact]
    public async Task NFR03_D26N_DoThoiGianVaBoNhoXuatMuoiTamDauRa()
    {
        await using var mt = await D25NMoiTruongDo.TaoAsync();
        var boXuLy = mt.Lay<XuatBaoCaoHandler>();

        output.WriteLine("Dữ liệu đo: " + D25NDoTruyVanCsdlTests.TepDuLieu);
        output.WriteLine("Mục | trung vị ms | cao nhất ms | byte cấp phát (trung vị) | kích thước tệp byte | số dòng dữ liệu | hash dòng dữ liệu");
        foreach (var loai in LoaiBaoCao.TatCa)
        {
            foreach (var dinhDang in CacDinhDang)
            {
                var kq = await DoAsync(boXuLy, loai, dinhDang);
                output.WriteLine(string.Create(
                    CultureInfo.InvariantCulture,
                    $"{loai}.{dinhDang} | {kq.TrungVi:F1} | {kq.CaoNhat:F1} | {kq.ByteCapPhat} | {kq.KichThuocTep} | {kq.SoDong} | {kq.Bam}"));
            }
        }

        using var tienTrinh = Process.GetCurrentProcess();
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"Đỉnh bộ nhớ làm việc của tiến trình kiểm thử (MB): {tienTrinh.PeakWorkingSet64 / 1048576.0:F1}"));
    }

    private static async Task<KetQuaDoXuat> DoAsync(XuatBaoCaoHandler boXuLy, string loai, string dinhDang)
    {
        await boXuLy.XuLyAsync(loai, dinhDang, null, null, Ct);

        var cacLan = new List<double>();
        var cacByte = new List<long>();
        KetQuaXuatBaoCao? ketQua = null;
        for (var i = 0; i < SoLanDo; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            var truoc = GC.GetTotalAllocatedBytes(precise: true);
            var dongHo = Stopwatch.StartNew();
            ketQua = await boXuLy.XuLyAsync(loai, dinhDang, null, null, Ct);
            cacLan.Add(dongHo.Elapsed.TotalMilliseconds);
            cacByte.Add(GC.GetTotalAllocatedBytes(precise: true) - truoc);
        }

        cacLan.Sort();
        cacByte.Sort();

        var tatCaDong = DocBaoCaoXuat.DocTheoDinhDang(dinhDang, ketQua!.NoiDung, OracleSqlBaoCao.SoCot[loai]);
        var dongDuLieu = dinhDang == "json" ? tatCaDong : tatCaDong.Skip(1).ToList();
        var chuoi = string.Join("\n", dongDuLieu.Select(d => string.Join('\u001f', d)));
        var bam = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(chuoi)))[..12];

        return new KetQuaDoXuat(
            cacLan[cacLan.Count / 2],
            cacLan[^1],
            cacByte[cacByte.Count / 2],
            ketQua.NoiDung.Length,
            dongDuLieu.Count,
            bam);
    }

    private sealed record KetQuaDoXuat(
        double TrungVi,
        double CaoNhat,
        long ByteCapPhat,
        int KichThuocTep,
        int SoDong,
        string Bam);
}
