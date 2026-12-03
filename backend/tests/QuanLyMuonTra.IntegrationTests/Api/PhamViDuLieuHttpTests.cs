using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.IntegrationTests.ViPham;
using QuanLyMuonTra.Modules.TaiKhoan.Application;
using QuanLyMuonTra.Modules.TaiKhoan.Domain;

namespace QuanLyMuonTra.IntegrationTests.Api;

public sealed class PhamViDuLieuHttpTests : IAsyncLifetime
{
    private ViPhamTichHopMoiTruong? _mt;

    public Task InitializeAsync()
    {
        _mt = ViPhamTichHopMoiTruong.Tao();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        if (_mt is not null)
        {
            await _mt.DisposeAsync();
        }
    }

    [CanKetNoiTestFact]
    public async Task NFR01_DocChiTietPhieuMuon_SvKhacVaNhanVienKhacPhongTra403_ChuPhieuVaNhanVienDungPhongDocDuoc()
    {
        var mt = _mt!;
        await mt.DonDepAsync();
        try
        {
            var hau = ViPhamDuLieuThu.MaHau();
            var maSv = ViPhamTichHopDuLieu.MaSv(hau);
            var maPhieu = string.Empty;
            await mt.NapDuLieuAsync(async db =>
            {
                await ViPhamTichHopDuLieu.TaoSinhVienAsync(db, maSv, "BINH_THUONG");
                var phieu = await ViPhamTichHopDuLieu.TaoPhieuHuHongAsync(db, maSv, hau, 1, ViPhamTichHopDuLieu.PhongA);
                maPhieu = phieu.MaPhieu;
            });

            var duongDanSv = $"/api/v1/sv/phieu-muon/{maPhieu}";
            var duongDanQuay = $"/api/v1/quay/phieu-muon/{maPhieu}";

            using var chuPhieu = await GoiAsync(mt, duongDanSv, TaoTokenSv(mt, maSv));
            Assert.Equal(HttpStatusCode.OK, chuPhieu.StatusCode);

            using var svKhac = await GoiAsync(mt, duongDanSv, TaoTokenSv(mt, ViPhamTichHopDuLieu.MaSv(hau + "9")));
            Assert.Equal(HttpStatusCode.Forbidden, svKhac.StatusCode);
            Assert.Equal("KHONG_DU_QUYEN", await DocMaLoiAsync(svKhac));

            using var nvDungPhong = await GoiAsync(mt, duongDanQuay, mt.TaoToken(ViPhamTichHopDuLieu.NhanVienA1, MaVaiTro.NhanVien));
            Assert.Equal(HttpStatusCode.OK, nvDungPhong.StatusCode);

            using var nvKhacPhong = await GoiAsync(mt, duongDanQuay, mt.TaoToken(ViPhamTichHopDuLieu.NhanVienB, MaVaiTro.NhanVien));
            Assert.Equal(HttpStatusCode.Forbidden, nvKhacPhong.StatusCode);
            Assert.Equal("PHONG_CHUA_CAP_QUYEN", await DocMaLoiAsync(nvKhacPhong));
        }
        finally
        {
            await mt.DonDepAsync();
        }
    }

    private static string TaoTokenSv(ViPhamTichHopMoiTruong mt, string maSv)
    {
        using var phamVi = mt.TaoPhamVi();
        return phamVi.ServiceProvider.GetRequiredService<IPhatHanhAccessToken>().Tao(maSv, MaVaiTro.SinhVien);
    }

    private static Task<HttpResponseMessage> GoiAsync(ViPhamTichHopMoiTruong mt, string duongDan, string token)
    {
        var yeuCau = new HttpRequestMessage(HttpMethod.Get, duongDan);
        yeuCau.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return mt.Client.SendAsync(yeuCau);
    }

    private static async Task<string?> DocMaLoiAsync(HttpResponseMessage phanHoi)
    {
        using var tai = JsonDocument.Parse(await phanHoi.Content.ReadAsStringAsync());
        return tai.RootElement.GetProperty("maLoi").GetString();
    }
}

