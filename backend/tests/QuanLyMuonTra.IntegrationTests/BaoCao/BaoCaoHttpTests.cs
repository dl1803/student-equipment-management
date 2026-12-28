using System.Net;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.IntegrationTests.TaiKhoan;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

public sealed class BaoCaoHttpTests : NhanVienQuanTriTestBase
{
    private const string DuongDanBaoCao = "/api/v1/quan-tri/bao-cao";
    private const string KieuXlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    private static readonly CancellationToken Ct = CancellationToken.None;

    private static readonly string[] CacDinhDang = ["json", "xlsx", "csv"];

    [CanKetNoiTestFact]
    public async Task UC16_Http_MuoiTamDauRa_DungKieuNoiDungTenTepVaKhopHandlerTrenCungCsdl()
    {
        foreach (var loai in LoaiBaoCao.TatCa)
        {
            foreach (var dinhDang in CacDinhDang)
            {
                var phanHoi = await GuiAsync(
                    HttpMethod.Get,
                    $"{DuongDanBaoCao}/{loai}?dinhDang={dinhDang}",
                    TokenQuanTri);
                Assert.Equal(HttpStatusCode.OK, phanHoi.StatusCode);
                var noiDungHttp = await phanHoi.Content.ReadAsByteArrayAsync(Ct);

                KiemTraKieuVaTenTep(phanHoi, loai, dinhDang);

                using var phamVi = Factory.Services.CreateScope();
                var goc = await phamVi.ServiceProvider
                    .GetRequiredService<XuatBaoCaoHandler>()
                    .XuLyAsync(loai, dinhDang, null, null, Ct);

                var soCot = OracleSqlBaoCao.SoCot[loai];
                Assert.Equal(
                    DocBaoCaoXuat.DocTheoDinhDang(dinhDang, goc.NoiDung, soCot),
                    DocBaoCaoXuat.DocTheoDinhDang(dinhDang, noiDungHttp, soCot));
            }
        }
    }

    [CanKetNoiTestFact]
    public async Task UC16_Http_TinhTrangKho_DuLieuRieng_DungTungOBaDinhDang()
    {
        var phong = await ThemPhongAsync();
        var maLoai = await TaoLoaiAsync();
        var dsMaThietBi = new List<string>();
        try
        {
            dsMaThietBi.Add(await TaoThietBiAsync(maLoai, phong, "SAN_SANG"));
            dsMaThietBi.Add(await TaoThietBiAsync(maLoai, phong, "SAN_SANG"));
            dsMaThietBi.Add(await TaoThietBiAsync(maLoai, phong, "DANG_BAO_TRI_SUA_CHUA"));

            var soCot = OracleSqlBaoCao.SoCot[LoaiBaoCao.TinhTrangKho];
            foreach (var dinhDang in CacDinhDang)
            {
                var phanHoi = await GuiAsync(
                    HttpMethod.Get,
                    $"{DuongDanBaoCao}/{LoaiBaoCao.TinhTrangKho}?dinhDang={dinhDang}",
                    TokenQuanTri);
                Assert.Equal(HttpStatusCode.OK, phanHoi.StatusCode);
                var cacDong = DocBaoCaoXuat.DocTheoDinhDang(
                    dinhDang,
                    await phanHoi.Content.ReadAsByteArrayAsync(Ct),
                    soCot);

                var dong = Assert.Single(cacDong, d => Guid.TryParse(d[0], out var ma) && ma == maLoai);
                Assert.Equal($"D26N Loai {maLoai:N}", dong[1]);
                Assert.Equal(phong, Guid.Parse(dong[2]));
                Assert.Equal(new[] { "2", "0", "1", "0", "0", "3" }, dong[4..]);
            }
        }
        finally
        {
            await DonDepAsync(dsMaThietBi, maLoai);
        }
    }

    [CanKetNoiTestFact]
    public async Task UC16_Http_LoaiLaVaThamSoSai_Tra404Va400KemMaLoi()
    {
        await KiemTraLoiAsync(
            $"{DuongDanBaoCao}/khong-co-loai-nay",
            HttpStatusCode.NotFound,
            "KHONG_TIM_THAY");
        await KiemTraLoiAsync(
            $"{DuongDanBaoCao}/{LoaiBaoCao.QuaHan}?dinhDang=pdf",
            HttpStatusCode.BadRequest,
            "DU_LIEU_KHONG_HOP_LE");
        await KiemTraLoiAsync(
            $"{DuongDanBaoCao}/{LoaiBaoCao.QuaHan}?tuNgay=2026-13-45",
            HttpStatusCode.BadRequest,
            "DU_LIEU_KHONG_HOP_LE");
        await KiemTraLoiAsync(
            $"{DuongDanBaoCao}/{LoaiBaoCao.QuaHan}?tuNgay=2026-11-10&denNgay=2026-11-01",
            HttpStatusCode.BadRequest,
            "DU_LIEU_KHONG_HOP_LE");
        await KiemTraLoiAsync(
            $"{DuongDanBaoCao}/{LoaiBaoCao.TinhTrangKho}?tuNgay=2026-11-10&denNgay=2026-11-01",
            HttpStatusCode.BadRequest,
            "DU_LIEU_KHONG_HOP_LE");
    }

    [CanKetNoiTestFact]
    public async Task B17_B18_Http_BaMuoiSauToHopSongNgu_DungHeaderMimeVaKhongLanTieuDe()
    {
        foreach (var loai in LoaiBaoCao.TatCa)
        {
            var soCot = OracleSqlBaoCao.SoCot[loai];
            foreach (var dinhDang in CacDinhDang)
            {
                var phanHoiVi = await GuiKemNgonNguAsync($"{DuongDanBaoCao}/{loai}?dinhDang={dinhDang}", "vi");
                var phanHoiEn = await GuiKemNgonNguAsync($"{DuongDanBaoCao}/{loai}?dinhDang={dinhDang}", "en");

                Assert.Equal(HttpStatusCode.OK, phanHoiVi.StatusCode);
                Assert.Equal(HttpStatusCode.OK, phanHoiEn.StatusCode);
                Assert.Equal(["vi"], phanHoiVi.Content.Headers.ContentLanguage);
                Assert.Equal(["en"], phanHoiEn.Content.Headers.ContentLanguage);
                KiemTraKieuVaTenTep(phanHoiVi, loai, dinhDang);
                KiemTraKieuVaTenTep(phanHoiEn, loai, dinhDang);

                var bytesVi = await phanHoiVi.Content.ReadAsByteArrayAsync(Ct);
                var bytesEn = await phanHoiEn.Content.ReadAsByteArrayAsync(Ct);
                if (dinhDang == "json")
                {
                    var jsonVi = DocBaoCaoXuat.Json(bytesVi);
                    var jsonEn = DocBaoCaoXuat.Json(bytesEn);
                    Assert.Equal(jsonVi.KhoaGoc, jsonEn.KhoaGoc);
                    Assert.Equal(jsonVi.Loai, jsonEn.Loai);
                    Assert.Equal(jsonVi.TuNgay, jsonEn.TuNgay);
                    Assert.Equal(jsonVi.DenNgay, jsonEn.DenNgay);
                    Assert.Equal(jsonVi.KhoaTungDong, jsonEn.KhoaTungDong);
                    Assert.Equal(jsonVi.Dong, jsonEn.Dong);
                }
                else
                {
                    var docVi = DocBaoCaoXuat.DocTheoDinhDang(dinhDang, bytesVi, soCot);
                    var docEn = DocBaoCaoXuat.DocTheoDinhDang(dinhDang, bytesEn, soCot);
                    Assert.NotEqual(docVi[0], docEn[0]);
                    Assert.Equal(docVi.Skip(1), docEn.Skip(1));
                }
            }
        }
    }

    private Task<HttpResponseMessage> GuiKemNgonNguAsync(string duongDan, string ngonNgu)
    {
        var yeuCau = new HttpRequestMessage(HttpMethod.Get, duongDan);
        yeuCau.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", TokenQuanTri);
        yeuCau.Headers.Add(NgonNguUngDungExtensions.TenHeaderYeuCau, ngonNgu);
        return Client.SendAsync(yeuCau, Ct);
    }

    private static void KiemTraKieuVaTenTep(HttpResponseMessage phanHoi, string loai, string dinhDang)
    {
        var kieuKyVong = dinhDang switch
        {
            "json" => "application/json",
            "xlsx" => KieuXlsx,
            _ => "text/csv"
        };
        Assert.Equal(kieuKyVong, phanHoi.Content.Headers.ContentType?.MediaType);

        var tepDinhKem = phanHoi.Content.Headers.ContentDisposition;
        if (dinhDang == "json")
        {
            Assert.Null(tepDinhKem);
            return;
        }

        Assert.NotNull(tepDinhKem);
        Assert.Equal("attachment", tepDinhKem.DispositionType);
        var tenTep = (tepDinhKem.FileNameStar ?? tepDinhKem.FileName)?.Trim('"');
        Assert.Equal($"bao-cao-{loai}.{dinhDang}", tenTep);
    }

    private async Task KiemTraLoiAsync(string duongDan, HttpStatusCode trangThai, string maLoi)
    {
        var phanHoi = await GuiAsync(HttpMethod.Get, duongDan, TokenQuanTri);
        Assert.Equal(trangThai, phanHoi.StatusCode);
        Assert.Equal(maLoi, (await DocJsonAsync(phanHoi)).GetProperty("maLoi").GetString());
    }

    private async Task<Guid> TaoLoaiAsync()
    {
        var maLoai = Guid.CreateVersion7();
        var tenLoai = $"D26N Loai {maLoai:N}";
        await ThucThiAsync($"""
            INSERT INTO danh_muc.loai_thiet_bi (ma_loai, ten_loai, chu_ky_bao_tri, phi_tre_moi_ngay, ngung_su_dung)
            VALUES ({maLoai}, {tenLoai}, 30, 50000, false)
            """);

        return maLoai;
    }

    private async Task<string> TaoThietBiAsync(Guid maLoai, Guid maPhong, string tinhTrang)
    {
        var hau = Guid.NewGuid().ToString("N")[..12];
        var maThietBi = $"D26N-TB-{hau}";
        var tenThietBi = $"D26N Thiet bi {hau}";
        await ThucThiAsync($"""
            INSERT INTO danh_muc.thiet_bi (ma_thiet_bi, ma_loai, ma_phong, ten_thiet_bi, ngay_nhap_kho, tinh_trang, ngung_su_dung)
            VALUES ({maThietBi}, {maLoai}, {maPhong}, {tenThietBi}, DATE '2026-01-01', {tinhTrang}, false);
            INSERT INTO danh_muc.lich_su_gia_tri (ma_lich_su, ma_thiet_bi, gia_tri)
            VALUES ({Guid.CreateVersion7()}, {maThietBi}, 10000000);
            """);

        return maThietBi;
    }

    private async Task DonDepAsync(IEnumerable<string> dsMaThietBi, Guid maLoai)
    {
        foreach (var maThietBi in dsMaThietBi)
        {
            await ThucThiAsync($"""
                DELETE FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = {maThietBi};
                DELETE FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {maThietBi};
                """);
        }

        await ThucThiAsync($"DELETE FROM danh_muc.loai_thiet_bi WHERE ma_loai = {maLoai}");
    }
}
