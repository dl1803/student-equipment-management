using System.Net;
using System.Net.Http.Headers;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.IntegrationTests.TaiKhoan;

namespace QuanLyMuonTra.IntegrationTests.Anh;

public sealed class KhoaTaiKhoanTrenTaiAnhHttpTests : NhanVienQuanTriTestBase
{
    private static readonly byte[] AnhJpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46];

    [CanKetNoiTestFact]
    public async Task NFR01_NhanVienBiKhoaConJwt_TaiAnhBiTuChoi403VaKhongGhiDongAnh()
    {
        var nhanVien = await TaoNhanVienQuaApiAsync();
        var token = (await DangNhapNhanVienAsync(nhanVien.TenDangNhap, MatKhauNhanVien)).AccessToken;
        var khoa = await GuiAsync(HttpMethod.Post, $"{DuongDan}/{nhanVien.Ma}/khoa", TokenQuanTri);
        Assert.Equal(HttpStatusCode.OK, khoa.StatusCode);

        var phanHoi = await TaiAnhAsync(token);

        Assert.Equal(HttpStatusCode.Forbidden, phanHoi.StatusCode);
        Assert.Equal("TAI_KHOAN_BI_KHOA", (await DocJsonAsync(phanHoi)).GetProperty("maLoi").GetString());
        var soAnh = await TruyVanDonAsync<int>($"""
            SELECT count(*)::int AS "Value" FROM luu_tru.anh_tai_len WHERE nguoi_tai_len = {nhanVien.Ma}
            """);
        Assert.Equal(0, soAnh);
    }

    private async Task<HttpResponseMessage> TaiAnhAsync(string token)
    {
        using var form = new MultipartFormDataContent();
        var phanTep = new ByteArrayContent(AnhJpeg);
        phanTep.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        form.Add(phanTep, "file", "anh.jpg");
        form.Add(new StringContent("BAN_DAU"), "giaiDoan");

        using var yeuCau = new HttpRequestMessage(HttpMethod.Post, "/api/v1/anh") { Content = form };
        yeuCau.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await Client.SendAsync(yeuCau);
    }
}

