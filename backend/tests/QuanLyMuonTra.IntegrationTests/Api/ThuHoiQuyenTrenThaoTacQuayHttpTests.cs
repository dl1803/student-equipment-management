using System.Net;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.IntegrationTests.TaiKhoan;

namespace QuanLyMuonTra.IntegrationTests.Api;

public sealed class ThuHoiQuyenTrenThaoTacQuayHttpTests : NhanVienQuanTriTestBase
{
    private const string DuongDanKiemTraThietBi = "/api/v1/quay/phieu-muon/kiem-tra-thiet-bi";

    [CanKetNoiTestFact]
    public async Task NFR01_CapThuHoiPhongVaKhoaTaiKhoan_TokenConHan_CoHieuLucNgayTrenThaoTacQuay()
    {
        var nhanVien = await TaoNhanVienQuaApiAsync();
        var phong = await ThemPhongAsync();
        var token = (await DangNhapNhanVienAsync(nhanVien.TenDangNhap, MatKhauNhanVien)).AccessToken;
        var yeuCau = new { maThietBi = "KT21-TB-KHONG-CO", maPhong = phong, maLoai = Guid.NewGuid() };

        await KiemTraAsync(token, yeuCau, HttpStatusCode.Forbidden, "PHONG_CHUA_CAP_QUYEN");

        var capQuyen = await GuiAsync(HttpMethod.Put, $"{DuongDan}/{nhanVien.Ma}/quyen-phong", TokenQuanTri, new { dsMaPhong = new[] { phong } });
        Assert.Equal(HttpStatusCode.OK, capQuyen.StatusCode);
        await KiemTraAsync(token, yeuCau, HttpStatusCode.NotFound, "KHONG_TIM_THAY");

        var thuHoi = await GuiAsync(HttpMethod.Put, $"{DuongDan}/{nhanVien.Ma}/quyen-phong", TokenQuanTri, new { dsMaPhong = Array.Empty<Guid>() });
        Assert.Equal(HttpStatusCode.OK, thuHoi.StatusCode);
        await KiemTraAsync(token, yeuCau, HttpStatusCode.Forbidden, "PHONG_CHUA_CAP_QUYEN");

        var khoa = await GuiAsync(HttpMethod.Post, $"{DuongDan}/{nhanVien.Ma}/khoa", TokenQuanTri);
        Assert.Equal(HttpStatusCode.OK, khoa.StatusCode);
        await KiemTraAsync(token, yeuCau, HttpStatusCode.Forbidden, "TAI_KHOAN_BI_KHOA");
    }

    private async Task KiemTraAsync(string token, object yeuCau, HttpStatusCode trangThai, string maLoi)
    {
        var phanHoi = await GuiAsync(HttpMethod.Post, DuongDanKiemTraThietBi, token, yeuCau);
        Assert.Equal(trangThai, phanHoi.StatusCode);
        Assert.Equal(maLoi, (await DocJsonAsync(phanHoi)).GetProperty("maLoi").GetString());
    }
}

