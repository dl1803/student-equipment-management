using System.Globalization;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.IntegrationTests.DanhMuc;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoCao;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

[Collection(BaoCaoDuLieu.TenBoSuuTap)]
public sealed class XuatBaoCaoCsdlTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [CanKetNoiTestFact]
    public async Task UC16_SauBaoCaoBaDinhDang_JsonXlsxCsvKhopHandlerTrenCungBoDuLieu()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TatCaTep);

        await KiemTraBaDinhDangAsync(mt, LoaiBaoCao.TinhTrangKho, await mt.Kho().XuLyAsync(Ct), BangCotBaoCao.TinhTrangKho);
        await KiemTraBaDinhDangAsync(mt, LoaiBaoCao.QuaHan, await mt.QuaHan().XuLyAsync(null, null, Ct), BangCotBaoCao.QuaHan);
        await KiemTraBaDinhDangAsync(mt, LoaiBaoCao.HuHongMat, await mt.HuHongMat().XuLyAsync(null, null, Ct), BangCotBaoCao.HuHongMat);
        await KiemTraBaDinhDangAsync(mt, LoaiBaoCao.TanSuatMuon, await mt.TanSuatMuon().XuLyAsync(null, null, Ct), BangCotBaoCao.TanSuatMuon);
        await KiemTraBaDinhDangAsync(mt, LoaiBaoCao.ViPhamSinhVien, await mt.ViPhamSinhVien().XuLyAsync(null, null, Ct), BangCotBaoCao.ViPhamSinhVien);
        await KiemTraBaDinhDangAsync(mt, LoaiBaoCao.BaoTriThanhLy, await mt.BaoTriThanhLy().XuLyAsync(null, null, Ct), BangCotBaoCao.BaoTriThanhLy);
    }

    [CanKetNoiTestFact]
    public async Task UC16_QuaHan_KhoangNgayTrongMotDauHaiDau_BaDinhDangKhopNhauVaKhopHandler()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepKho, BaoCaoDuLieu.TepQuaHan);
        (string? Tu, string? Den)[] cacKhoang =
        [
            (null, null),
            ("2026-11-14", "2026-11-15"),
            ("2026-11-14", "2026-11-14"),
            ("2026-11-27", null),
            (null, "2026-11-14"),
            ("2001-01-01", "2001-01-02")
        ];

        foreach (var (tu, den) in cacKhoang)
        {
            var goc = await mt.QuaHan().XuLyAsync(Ngay(tu), Ngay(den), Ct);
            var kyVong = DongKyVong(goc, BangCotBaoCao.QuaHan);

            var json = DocBaoCaoXuat.Json((await mt.Xuat().XuLyAsync(LoaiBaoCao.QuaHan, "json", tu, den, Ct)).NoiDung);
            var csv = DocBaoCaoXuat.Csv((await mt.Xuat().XuLyAsync(LoaiBaoCao.QuaHan, "csv", tu, den, Ct)).NoiDung);
            var xlsx = DocBaoCaoXuat.Xlsx(
                (await mt.Xuat().XuLyAsync(LoaiBaoCao.QuaHan, "xlsx", tu, den, Ct)).NoiDung,
                BangCotBaoCao.QuaHan.Count);

            Assert.Equal(tu, json.TuNgay);
            Assert.Equal(den, json.DenNgay);
            Assert.Equal(kyVong, json.Dong);
            Assert.Equal(kyVong, csv.Skip(1).ToList());
            Assert.Equal(kyVong, xlsx.Skip(1).ToList());
            Assert.Equal(1 + kyVong.Count, csv.Count);
            Assert.Equal(1 + kyVong.Count, xlsx.Count);
        }

        var haiNgay = await mt.QuaHan().XuLyAsync(new DateOnly(2026, 11, 14), new DateOnly(2026, 11, 15), Ct);
        Assert.Equal(
            new[] { "PM-261128-917008", "PM-261128-917009" },
            haiNgay.DsDong.Select(d => d.MaPhieu).OrderBy(m => m, StringComparer.Ordinal).ToArray());
        var khongCo = await mt.QuaHan().XuLyAsync(new DateOnly(2001, 1, 1), new DateOnly(2001, 1, 2), Ct);
        Assert.Empty(khongCo.DsDong);
    }

    [CanKetNoiTestFact]
    public async Task UC16_TinhTrangKho_BoQuaNgayVaNgayDaoNguocVanTra400()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepKho);
        var boXuLy = mt.Xuat();

        var khongNgay = DocBaoCaoXuat.Json((await boXuLy.XuLyAsync(LoaiBaoCao.TinhTrangKho, "json", null, null, Ct)).NoiDung);
        var coNgay = DocBaoCaoXuat.Json((await boXuLy.XuLyAsync(LoaiBaoCao.TinhTrangKho, "json", "2001-01-01", "2001-01-02", Ct)).NoiDung);

        Assert.NotEmpty(khongNgay.Dong);
        Assert.Equal(khongNgay.Dong, coNgay.Dong);
        Assert.Null(coNgay.TuNgay);
        Assert.Null(coNgay.DenNgay);
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => boXuLy.XuLyAsync(LoaiBaoCao.TinhTrangKho, "csv", "2026-11-10", "2026-11-01", Ct));
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", loi.MaLoi);
    }

    [CanKetNoiTestFact]
    public async Task UC16_ViPhamSinhVien_GiaTriCuThe_CsvJsonXlsxDungTungO()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepViPham);
        var boXuLy = mt.Xuat();
        string[] dongA = ["D19-SV-A", "Sinh viên D19 A", "L1", "1", "2", "1", "1", "5"];
        string[] dongB = ["D19-SV-B", "Sinh viên D19 B", "", "1", "0", "0", "2", "3"];

        var json = await boXuLy.XuLyAsync(LoaiBaoCao.ViPhamSinhVien, "json", null, null, Ct);
        var csv = await boXuLy.XuLyAsync(LoaiBaoCao.ViPhamSinhVien, "csv", null, null, Ct);
        var xlsx = await boXuLy.XuLyAsync(LoaiBaoCao.ViPhamSinhVien, "xlsx", null, null, Ct);

        var van = Encoding.UTF8.GetString(json.NoiDung);
        Assert.Contains(
            "\"maSV\":\"D19-SV-B\",\"hoTen\":\"Sinh viên D19 B\",\"lop\":null,\"soTraTre\":1,\"soHuHong\":0,\"soMat\":0,\"soKhongDenNhan\":2,\"tongSoViPham\":3",
            van);
        foreach (var dong in new[]
        {
            DocBaoCaoXuat.Json(json.NoiDung).Dong,
            DocBaoCaoXuat.Csv(csv.NoiDung),
            DocBaoCaoXuat.Xlsx(xlsx.NoiDung, 8)
        })
        {
            Assert.Contains(dong, d => d.SequenceEqual(dongA));
            Assert.Contains(dong, d => d.SequenceEqual(dongB));
            Assert.DoesNotContain(dong, d => d[0] == "D19-SV-C");
        }
    }

    [CanKetNoiTestFact]
    public async Task UC16_Xuat_HuyGiuaChung_NemLoiKhongTraNoiDung()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepKho, BaoCaoDuLieu.TepQuaHan);
        using var huy = new CancellationTokenSource();
        await huy.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => mt.Xuat().XuLyAsync(LoaiBaoCao.QuaHan, "xlsx", null, null, huy.Token));
    }

    [CanKetNoiTestFact]
    public async Task UC16_AddBaoCaoModule_ResolveDuocXuatBaoCaoHandler()
    {
        await using var dichVu = XoaNgungTestSupport.TaoDichVu(s => s.AddBaoCaoModule());
        await using var phamVi = dichVu.CreateAsyncScope();

        var boXuLy = phamVi.ServiceProvider.GetRequiredService<XuatBaoCaoHandler>();

        Assert.NotNull(boXuLy);
    }

    private static async Task KiemTraBaDinhDangAsync<TDong>(
        BaoCaoMoiTruong mt,
        string loai,
        KetQuaBaoCao<TDong> goc,
        IReadOnlyList<CotBaoCao<TDong>> cacCot)
    {
        Assert.NotEmpty(goc.DsDong);
        var boXuLy = mt.Xuat();
        var json = await boXuLy.XuLyAsync(loai, "json", null, null, Ct);
        var xlsx = await boXuLy.XuLyAsync(loai, "xlsx", null, null, Ct);
        var csv = await boXuLy.XuLyAsync(loai, "csv", null, null, Ct);

        Assert.Equal("application/json", json.KieuNoiDung);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", xlsx.KieuNoiDung);
        Assert.Equal("text/csv", csv.KieuNoiDung);

        var khoa = cacCot.Select(c => c.KhoaJson).ToArray();
        var tieuDe = cacCot.Select(c => c.TieuDe).ToArray();
        var kyVong = DongKyVong(goc, cacCot);

        var docJson = DocBaoCaoXuat.Json(json.NoiDung);
        Assert.Equal(new[] { "loai", "tuNgay", "denNgay", "taoLuc", "dsDong" }, docJson.KhoaGoc);
        Assert.Equal(loai, docJson.Loai);
        Assert.Null(docJson.TuNgay);
        Assert.Null(docJson.DenNgay);
        Assert.Equal("2026-11-28T05:00:00Z", docJson.TaoLuc);
        Assert.All(docJson.KhoaTungDong, k => Assert.Equal(khoa, k));
        Assert.Equal(kyVong, docJson.Dong);

        var docCsv = DocBaoCaoXuat.Csv(csv.NoiDung);
        Assert.Equal(tieuDe, docCsv[0]);
        Assert.Equal(kyVong, docCsv.Skip(1).ToList());

        var docXlsx = DocBaoCaoXuat.Xlsx(xlsx.NoiDung, cacCot.Count);
        Assert.Equal(tieuDe, docXlsx[0]);
        Assert.Equal(kyVong, docXlsx.Skip(1).ToList());
    }

    private static List<string[]> DongKyVong<TDong>(KetQuaBaoCao<TDong> goc, IReadOnlyList<CotBaoCao<TDong>> cacCot) =>
        goc.DsDong
            .Select(d => cacCot.Select(c => c.LayGiaTri(d) is { } giaTri ? DinhDangGiaTri.ChuoiHoa(giaTri) : string.Empty).ToArray())
            .ToList();

    private static DateOnly? Ngay(string? giaTri) =>
        giaTri is null ? null : DateOnly.ParseExact(giaTri, "yyyy-MM-dd", CultureInfo.InvariantCulture);
}
