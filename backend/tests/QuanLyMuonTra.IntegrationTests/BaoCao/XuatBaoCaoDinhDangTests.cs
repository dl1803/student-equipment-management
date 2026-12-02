using System.Text;
using ClosedXML.Excel;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.Modules.BaoCao.Application;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

public sealed class XuatBaoCaoDinhDangTests
{
    private static readonly Guid Id1 = Guid.Parse("019c0000-0000-7000-8000-0000000c2001");

    private static readonly Guid Id2 = Guid.Parse("019c0000-0000-7000-8000-0000000c2002");

    private static readonly DateTimeOffset TaoLuc = new(2026, 11, 28, 5, 0, 0, TimeSpan.Zero);

    private static readonly IReadOnlyList<CotBaoCao<DongThu>> CotThu =
    [
        new("ma", "Mã", d => d.Ma),
        new("ten", "Tên", d => d.Ten),
        new("so", "Số", d => d.So),
        new("id", "Id", d => d.Id),
        new("luc", "Lúc", d => d.Luc),
        new("ngay", "Ngày", d => d.Ngay)
    ];

    private static readonly IReadOnlyList<DongThu> DongMau =
    [
        new("A1", "Nguyễn, \"Văn\"\nA", 5, Id1, new DateTimeOffset(2026, 11, 28, 12, 0, 0, TimeSpan.FromHours(7)), new DateOnly(2026, 11, 28)),
        new("A2", null, 0, Id2, null, null)
    ];

    private static readonly string[] TieuDeThu = ["Mã", "Tên", "Số", "Id", "Lúc", "Ngày"];

    private static readonly string[] Dong1 = ["A1", "Nguyễn, \"Văn\"\nA", "5", Id1.ToString("D"), "2026-11-28T05:00:00Z", "2026-11-28"];

    private static readonly string[] Dong2 = ["A2", "", "0", Id2.ToString("D"), "", ""];

    [Fact]
    public void UC16_Csv_CoBomUtf8CrlfVaOPhucTapDuocBaoNhayKep()
    {
        var noiDung = GhiCsvBaoCao.Ghi(CotThu, DongMau);

        var van = new UTF8Encoding(false, true).GetString(noiDung, 3, noiDung.Length - 3);
        Assert.EndsWith("\r\n", van);
        Assert.Contains("\"Nguyễn, \"\"Văn\"\"\nA\"", van);
        var hang = DocBaoCaoXuat.Csv(noiDung);
        Assert.Equal(3, hang.Count);
        Assert.Equal(TieuDeThu, hang[0]);
        Assert.Equal(Dong1, hang[1]);
        Assert.Equal(Dong2, hang[2]);
    }

    [Fact]
    public void UC16_Csv_BaoCaoTrong_ChiCoDongTieuDe()
    {
        var noiDung = GhiCsvBaoCao.Ghi(CotThu, []);

        var hang = DocBaoCaoXuat.Csv(noiDung);
        Assert.Single(hang);
        Assert.Equal(TieuDeThu, hang[0]);
    }

    [Theory]
    [InlineData("=SUM(A1:A2)", "'=SUM(A1:A2)")]
    [InlineData("+1+1", "'+1+1")]
    [InlineData("-1+1", "'-1+1")]
    [InlineData("@SUM(1,1)", "'@SUM(1,1)")]
    [InlineData("\t=1+1", "'\t=1+1")]
    [InlineData("\r=1+1", "'\r=1+1")]
    public void UC16_Csv_ChuoiBatDauBangKyTuCongThuc_DuocThemDauNhayDon(string giaTriGoc, string kyVong)
    {
        IReadOnlyList<DongThu> dong = [new("A1", giaTriGoc, -5, Id1, null, null)];

        var hang = DocBaoCaoXuat.Csv(GhiCsvBaoCao.Ghi(CotThu, dong));

        Assert.Equal(kyVong, hang[1][1]);
        Assert.Equal("-5", hang[1][2]);
    }

    [Fact]
    public void UC16_Xlsx_MotTrangTinhSoLaOSoNullLaOTrong()
    {
        var noiDung = GhiXlsxBaoCao.Ghi("tong-hop", CotThu, DongMau);

        using var luong = new MemoryStream(noiDung);
        using var sach = new XLWorkbook(luong);
        var trang = Assert.Single(sach.Worksheets);
        Assert.Equal("tong-hop", trang.Name);
        Assert.Equal(XLDataType.Number, trang.Cell(2, 3).DataType);
        Assert.Equal(5d, trang.Cell(2, 3).GetDouble());
        Assert.Equal(XLDataType.Text, trang.Cell(2, 5).DataType);
        Assert.Equal(XLDataType.Blank, trang.Cell(3, 2).DataType);
        var hang = DocBaoCaoXuat.Xlsx(noiDung, 6);
        Assert.Equal(3, hang.Count);
        Assert.Equal(TieuDeThu, hang[0]);
        Assert.Equal(Dong1, hang[1]);
        Assert.Equal(Dong2, hang[2]);
    }

    [Fact]
    public void UC16_Xlsx_BaoCaoTrong_ChiCoDongTieuDe()
    {
        var noiDung = GhiXlsxBaoCao.Ghi("tong-hop", CotThu, []);

        var hang = DocBaoCaoXuat.Xlsx(noiDung, 6);
        Assert.Single(hang);
        Assert.Equal(TieuDeThu, hang[0]);
    }

    [Fact]
    public void UC16_Json_PhongBiDungKhoaThuTuNullVanCoMatVaTiengVietKhongBiEscape()
    {
        var noiDung = GhiJsonBaoCao.Ghi("tong-hop", new DateOnly(2026, 11, 1), null, TaoLuc, CotThu, DongMau);

        var van = Encoding.UTF8.GetString(noiDung);
        Assert.Contains("\"ten\":null", van);
        Assert.Contains("\"so\":5", van);
        Assert.Contains("Nguyễn", van);
        var json = DocBaoCaoXuat.Json(noiDung);
        Assert.Equal(new[] { "loai", "tuNgay", "denNgay", "taoLuc", "dsDong" }, json.KhoaGoc);
        Assert.Equal("tong-hop", json.Loai);
        Assert.Equal("2026-11-01", json.TuNgay);
        Assert.Null(json.DenNgay);
        Assert.Equal("2026-11-28T05:00:00Z", json.TaoLuc);
        Assert.All(json.KhoaTungDong, khoa => Assert.Equal(new[] { "ma", "ten", "so", "id", "luc", "ngay" }, khoa));
        Assert.Equal(2, json.Dong.Count);
        Assert.Equal(Dong1, json.Dong[0]);
        Assert.Equal(Dong2, json.Dong[1]);
    }

    [Fact]
    public void UC16_Json_BaoCaoTrong_DsDongLaMangRong()
    {
        var noiDung = GhiJsonBaoCao.Ghi("tong-hop", null, null, TaoLuc, CotThu, []);

        Assert.Contains("\"dsDong\":[]", Encoding.UTF8.GetString(noiDung));
        Assert.Empty(DocBaoCaoXuat.Json(noiDung).Dong);
    }

    [Fact]
    public void UC16_ThoiDiem_DoiSangUtcVaGiuPhanLeGiay()
    {
        var gio7 = new DateTimeOffset(2026, 11, 28, 12, 0, 0, TimeSpan.FromHours(7));
        var nuaGiay = new DateTimeOffset(2026, 11, 28, 5, 0, 0, 500, TimeSpan.Zero);
        var viGiay = new DateTimeOffset(2026, 11, 28, 5, 0, 0, TimeSpan.Zero).AddTicks(1234560);

        Assert.Equal("2026-11-28T05:00:00Z", DinhDangGiaTri.ThoiDiem(gio7));
        Assert.Equal("2026-11-28T05:00:00.5Z", DinhDangGiaTri.ThoiDiem(nuaGiay));
        Assert.Equal("2026-11-28T05:00:00.123456Z", DinhDangGiaTri.ThoiDiem(viGiay));
        Assert.Equal("2026-11-28", DinhDangGiaTri.Ngay(new DateOnly(2026, 11, 28)));
    }

    [Fact]
    public async Task UC16_BangCot_KhopOracleD12NChoSauBaoCao()
    {
        var oracle = await OracleCsv.DocAsync("BaoCao", "D12-N-oracle-cot-bao-cao.csv");
        var bang = new Dictionary<string, string[]>
        {
            [LoaiBaoCao.TinhTrangKho] = Tom(BangCotBaoCao.TinhTrangKho),
            [LoaiBaoCao.QuaHan] = Tom(BangCotBaoCao.QuaHan),
            [LoaiBaoCao.HuHongMat] = Tom(BangCotBaoCao.HuHongMat),
            [LoaiBaoCao.TanSuatMuon] = Tom(BangCotBaoCao.TanSuatMuon),
            [LoaiBaoCao.ViPhamSinhVien] = Tom(BangCotBaoCao.ViPhamSinhVien),
            [LoaiBaoCao.BaoTriThanhLy] = Tom(BangCotBaoCao.BaoTriThanhLy)
        };

        Assert.Equal(
            LoaiBaoCao.TatCa.OrderBy(l => l, StringComparer.Ordinal),
            bang.Keys.OrderBy(l => l, StringComparer.Ordinal));
        foreach (var (loai, thucTe) in bang)
        {
            var kyVong = oracle
                .Where(d => d["Loai"] == loai)
                .OrderBy(d => int.Parse(d["Stt"]))
                .Select(d => $"{d["KhoaJson"]}|{d["TieuDeCot"]}")
                .ToArray();

            Assert.Equal(kyVong, thucTe);
        }
    }

    private static string[] Tom<TDong>(IReadOnlyList<CotBaoCao<TDong>> cacCot) =>
        cacCot.Select(c => $"{c.KhoaJson}|{c.TieuDe}").ToArray();

    private sealed record DongThu(string Ma, string? Ten, int So, Guid Id, DateTimeOffset? Luc, DateOnly? Ngay);
}
