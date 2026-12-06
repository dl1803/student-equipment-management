using System.Net;
using System.Net.Http.Json;

namespace QuanLyMuonTra.IntegrationTests.TaiKhoan;

public sealed class PhienSauTamKhoaTuDongEndToEndTests : NhanVienQuanTriTestBase
{
    [Fact]
    public async Task NFR05_TamKhoaDoSaiMatKhauRoiQuanTriMoKhoa_RefreshTokenCuBiTuChoiVaDangNhapLaiDuoc()
    {
        var nhanVien = await TaoNhanVienQuaApiAsync();
        var (_, refreshTokenCu) = await DangNhapNhanVienAsync(nhanVien.TenDangNhap, MatKhauNhanVien);
        var nguong = await TruyVanDonAsync<int>($"""
            SELECT so_lan_dang_nhap_sai_toi_da AS "Value" FROM quy_dinh.tham_so_he_thong WHERE id = 1
            """);

        for (var lan = 0; lan < nguong; lan++)
        {
            var sai = await Client.PostAsJsonAsync(
                "/api/v1/auth/nhan-vien/dang-nhap",
                new { tenDangNhap = nhanVien.TenDangNhap, matKhau = "Sai-Mat-Khau-1" });
            Assert.Equal(HttpStatusCode.Unauthorized, sai.StatusCode);
        }

        var trangThai = await TruyVanDonAsync<string>($"""
            SELECT trang_thai_khoa AS "Value" FROM tai_khoan.nguoi_dung_he_thong WHERE ma_nguoi_dung = {nhanVien.Ma}
            """);
        Assert.Equal("TAM_KHOA_DANG_NHAP", trangThai);

        var moKhoa = await GuiAsync(HttpMethod.Post, $"{DuongDan}/{nhanVien.Ma}/mo-khoa", TokenQuanTri);
        Assert.Equal(HttpStatusCode.OK, moKhoa.StatusCode);

        var soTokenConHieuLuc = await TruyVanDonAsync<int>($"""
            SELECT count(*)::int AS "Value" FROM tai_khoan.refresh_token
            WHERE chu_so_huu_ma = {nhanVien.Ma.ToString()} AND da_thu_hoi = false
            """);
        Assert.Equal(0, soTokenConHieuLuc);
        var lamMoi = await Client.PostAsJsonAsync("/api/v1/auth/lam-moi", new { refreshToken = refreshTokenCu });
        Assert.Equal(HttpStatusCode.Unauthorized, lamMoi.StatusCode);
        Assert.Equal("CHUA_XAC_THUC", (await DocJsonAsync(lamMoi)).GetProperty("maLoi").GetString());

        await DangNhapNhanVienAsync(nhanVien.TenDangNhap, MatKhauNhanVien);
    }
}
