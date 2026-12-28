using System.Text;
using ClosedXML.Excel;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.SharedKernel;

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

    [Fact]
    public void B17_BangCotEn_DuSauBaoCao_GiuThuTuVaPhanBietTenLoai()
    {
        var kyVongEn = new Dictionary<string, string[]>
        {
            [LoaiBaoCao.TinhTrangKho] =
            [
                "Type ID", "Equipment type", "Room ID", "Room", "Available",
                "On loan", "Under maintenance or repair", "Disposed", "Reported lost", "Total"
            ],
            [LoaiBaoCao.QuaHan] =
            [
                "Loan ID", "Student ID", "Full name", "Class", "Checked out at",
                "Due at", "Days overdue", "Equipment ID", "Equipment name", "Room"
            ],
            [LoaiBaoCao.HuHongMat] =
            [
                "Equipment ID", "Equipment name", "Equipment type", "Room", "Inspection result",
                "Condition on return", "Loan ID", "Student ID", "Full name", "Checked out at",
                "Returned at", "Violation record ID"
            ],
            [LoaiBaoCao.TanSuatMuon] =
            [
                "Type ID", "Equipment type", "Times borrowed", "Loan count"
            ],
            [LoaiBaoCao.ViPhamSinhVien] =
            [
                "Student ID", "Full name", "Class", "Late returns", "Damage incidents",
                "Losses", "Missed pickups", "Total violations"
            ],
            [LoaiBaoCao.BaoTriThanhLy] =
            [
                "Record type", "Equipment ID", "Equipment name", "Room", "Work type",
                "Created on", "Completed on", "Outcome", "Work performed", "Disposal decision ID",
                "Disposal date"
            ]
        };

        Assert.Equal(kyVongEn[LoaiBaoCao.TinhTrangKho], LayTieuDeEn(LoaiBaoCao.TinhTrangKho, BangCotBaoCao.TinhTrangKho));
        Assert.Equal(kyVongEn[LoaiBaoCao.QuaHan], LayTieuDeEn(LoaiBaoCao.QuaHan, BangCotBaoCao.QuaHan));
        Assert.Equal(kyVongEn[LoaiBaoCao.HuHongMat], LayTieuDeEn(LoaiBaoCao.HuHongMat, BangCotBaoCao.HuHongMat));
        Assert.Equal(kyVongEn[LoaiBaoCao.TanSuatMuon], LayTieuDeEn(LoaiBaoCao.TanSuatMuon, BangCotBaoCao.TanSuatMuon));
        Assert.Equal(kyVongEn[LoaiBaoCao.ViPhamSinhVien], LayTieuDeEn(LoaiBaoCao.ViPhamSinhVien, BangCotBaoCao.ViPhamSinhVien));
        Assert.Equal(kyVongEn[LoaiBaoCao.BaoTriThanhLy], LayTieuDeEn(LoaiBaoCao.BaoTriThanhLy, BangCotBaoCao.BaoTriThanhLy));

        Assert.Equal("Tên loại", BangCotBaoCao.TinhTrangKho.Single(c => c.KhoaJson == "tenLoai").TieuDe);
        Assert.Equal("Loại", BangCotBaoCao.HuHongMat.Single(c => c.KhoaJson == "tenLoai").TieuDe);
        Assert.Equal("Tên loại", BangCotBaoCao.TanSuatMuon.Single(c => c.KhoaJson == "tenLoai").TieuDe);
    }

    [Fact]
    public void B17_ThieuBanDichMotCot_DuPhongToanTepVeTiengViet()
    {
        IReadOnlyList<CotBaoCao<DongThu>> cotCoKhoaLa =
        [
            new("maLoai", "Mã loại", _ => "1"),
            new("khoaKhongTonTai", "Cột lạ", _ => "x")
        ];

        var ketQua = BangCotBaoCao.LayCot(LoaiBaoCao.TinhTrangKho, cotCoKhoaLa, NgonNguUngDung.En, out var ngonNguThucTe);

        Assert.Equal(NgonNguUngDung.Vi, ngonNguThucTe);
        Assert.Equal(["Mã loại", "Cột lạ"], ketQua.Select(c => c.TieuDe).ToArray());
    }

    [Fact]
    public void B18_CsvVaXlsx_TieuDeVaOCongThuc_AnToanVaKhongLanSongSong()
    {
        IReadOnlyList<CotBaoCao<DongThu>> cotTieuDeNguyHiem =
        [
            new("ma", "=TieuDe", d => d.Ma),
            new("ten", "+Tên, \"A\"", d => d.Ten)
        ];
        IReadOnlyList<DongThu> dongCongThuc = [new("=1+1", "=SUM(A1:A2)", 1, Id1, null, null)];

        var csv = GhiCsvBaoCao.Ghi(cotTieuDeNguyHiem, dongCongThuc);
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, csv[..3]);
        var hangCsv = DocBaoCaoXuat.Csv(csv);
        Assert.Equal(["'=TieuDe", "'+Tên, \"A\""], hangCsv[0]);
        Assert.Equal(["'=1+1", "'=SUM(A1:A2)"], hangCsv[1]);

        var xlsx = GhiXlsxBaoCao.Ghi(LoaiBaoCao.TinhTrangKho, cotTieuDeNguyHiem, dongCongThuc);
        using var luong = new MemoryStream(xlsx);
        using var sach = new XLWorkbook(luong);
        var trang = Assert.Single(sach.Worksheets);
        Assert.Equal(LoaiBaoCao.TinhTrangKho, trang.Name);
        Assert.Equal(XLDataType.Text, trang.Cell(2, 2).DataType);
        Assert.Equal("=SUM(A1:A2)", trang.Cell(2, 2).GetString());
        Assert.False(trang.Cell(2, 2).HasFormula);
    }

    [Fact]
    public async Task B18_XuatSongSongViEn_KhongLanTieuDeVaKhongSuaBangStatic()
    {
        var dong = new[]
        {
            new DongBaoCaoTinhTrangKhoDto(Id1, "Máy chiếu", Id2, "Phòng A", 2, 1, 0, 0, 0, 3)
        };
        var tacVu = Enumerable.Range(0, 50).Select(i => Task.Run(() =>
        {
            var ngonNgu = i % 2 == 0 ? NgonNguUngDung.En : NgonNguUngDung.Vi;
            var cot = BangCotBaoCao.LayCot(LoaiBaoCao.TinhTrangKho, BangCotBaoCao.TinhTrangKho, ngonNgu, out var thucTe);
            Assert.Equal(ngonNgu, thucTe);
            var csv = DocBaoCaoXuat.Csv(GhiCsvBaoCao.Ghi(cot, dong));
            var xlsx = DocBaoCaoXuat.Xlsx(GhiXlsxBaoCao.Ghi(LoaiBaoCao.TinhTrangKho, cot, dong), cot.Count);
            var mongDoi = ngonNgu == NgonNguUngDung.En ? "Equipment type" : "Tên loại";
            Assert.Equal(mongDoi, csv[0][1]);
            Assert.Equal(mongDoi, xlsx[0][1]);
        }));

        await Task.WhenAll(tacVu);
        Assert.Equal("Tên loại", BangCotBaoCao.TinhTrangKho[1].TieuDe);
    }

    private static string[] LayTieuDeEn<TDong>(string loai, IReadOnlyList<CotBaoCao<TDong>> cotGoc)
    {
        var ketQua = BangCotBaoCao.LayCot(loai, cotGoc, NgonNguUngDung.En, out var thucTe);
        Assert.Equal(NgonNguUngDung.En, thucTe);
        Assert.Equal(cotGoc.Select(c => c.KhoaJson), ketQua.Select(c => c.KhoaJson));
        return ketQua.Select(c => c.TieuDe).ToArray();
    }

    private static string[] Tom<TDong>(IReadOnlyList<CotBaoCao<TDong>> cacCot) =>
        cacCot.Select(c => $"{c.KhoaJson}|{c.TieuDe}").ToArray();

    private sealed record DongThu(string Ma, string? Ten, int So, Guid Id, DateTimeOffset? Luc, DateOnly? Ngay);
}
