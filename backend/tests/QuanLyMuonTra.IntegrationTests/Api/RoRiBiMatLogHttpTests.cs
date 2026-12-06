using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.IntegrationTests.TaiKhoan;

namespace QuanLyMuonTra.IntegrationTests.Api;

public sealed class RoRiBiMatLogHttpTests : NhanVienQuanTriTestBase
{
    private const string DangNhapNhanVien = "/api/v1/auth/nhan-vien/dang-nhap";
    private const string MatKhauSai = "MatKhauSai-D22K-1";

    private static readonly string[] CumTuCamTrongPhanHoi =
    [
        "Npgsql", "Microsoft.", "System.", "StackTrace", "   at ", "SELECT ", "INSERT INTO",
        "UPDATE ", "DELETE FROM", "Host=", "Password=", "Bearer ",
    ];

    [CanKetNoiTestFact]
    public async Task NFR05_DangNhapVaNgoaiQuyen_PhanHoiVaLogKhongLoBiMat()
    {
        var nhanVien = await TaoNhanVienQuaApiAsync();
        var boThuLog = new BoThuLog();
        using var factoryGhiLog = Factory.WithWebHostBuilder(
            builder => builder.ConfigureLogging(logging => logging.AddProvider(boThuLog)));
        using var client = factoryGhiLog.CreateClient();
        var dsBiMat = new List<string> { MatKhauAdminSeed, MatKhauNhanVien, MatKhauSai };
        var dsPhanHoi = new List<string>();

        var dangNhapSai = await client.PostAsJsonAsync(
            DangNhapNhanVien, new { tenDangNhap = nhanVien.TenDangNhap, matKhau = MatKhauSai });
        Assert.InRange((int)dangNhapSai.StatusCode, 400, 499);
        dsPhanHoi.Add(await dangNhapSai.Content.ReadAsStringAsync());

        var dangNhapDung = await client.PostAsJsonAsync(
            DangNhapNhanVien, new { tenDangNhap = nhanVien.TenDangNhap, matKhau = MatKhauNhanVien });
        Assert.Equal(HttpStatusCode.OK, dangNhapDung.StatusCode);
        var json = await DocJsonAsync(dangNhapDung);
        var tokenNhanVien = json.GetProperty("accessToken").GetString()!;
        dsBiMat.Add(tokenNhanVien);
        dsBiMat.Add(json.GetProperty("refreshToken").GetString()!);

        var khongToken = await GoiQuanTriAsync(client, null);
        var tokenRac = await GoiQuanTriAsync(client, "khong.phai.jwt");
        var saiVaiTro = await GoiQuanTriAsync(client, tokenNhanVien);
        Assert.Equal(HttpStatusCode.Unauthorized, khongToken.Status);
        Assert.Equal(HttpStatusCode.Unauthorized, tokenRac.Status);
        Assert.Equal(HttpStatusCode.Forbidden, saiVaiTro.Status);
        dsPhanHoi.Add(khongToken.NoiDung);
        dsPhanHoi.Add(tokenRac.NoiDung);
        dsPhanHoi.Add(saiVaiTro.NoiDung);

        foreach (var phanHoi in dsPhanHoi)
        {
            foreach (var cum in CumTuCamTrongPhanHoi)
            {
                Assert.DoesNotContain(cum, phanHoi, StringComparison.OrdinalIgnoreCase);
            }

            foreach (var biMat in dsBiMat)
            {
                Assert.DoesNotContain(biMat, phanHoi);
            }
        }

        var log = string.Join(Environment.NewLine, boThuLog.DsDong);
        foreach (var biMat in dsBiMat)
        {
            Assert.DoesNotContain(biMat, log);
        }

        Assert.DoesNotContain("DbCommand", log);
        Assert.DoesNotContain("SELECT ", log);

        var maNv = nhanVien.Ma.ToString();
        var noiDungNhatKy = await TruyVanDonAsync<string>($"""
            SELECT COALESCE(string_agg(COALESCE(gia_tri_truoc::text, '') || COALESCE(gia_tri_sau::text, ''), ' '), '') AS "Value"
            FROM nhat_ky.nhat_ky_he_thong WHERE doi_tuong_id = {maNv}
            """);
        var tacNhanThem = await TruyVanDonAsync<string>($"""
            SELECT COALESCE(string_agg(DISTINCT COALESCE(ma_nguoi_dung::text, 'NULL'), ','), '') AS "Value"
            FROM nhat_ky.nhat_ky_he_thong WHERE doi_tuong_id = {maNv} AND thao_tac = 'THEM'
            """);
        var maQuanTri = await LayMaNguoiDungQuanTriAsync();

        Assert.Equal(maQuanTri.ToString(), tacNhanThem);
        Assert.DoesNotContain("MatKhauBam", noiDungNhatKy);
        Assert.DoesNotContain("AQAAAA", noiDungNhatKy);
        Assert.DoesNotContain(MatKhauNhanVien, noiDungNhatKy);
    }

    private static async Task<(HttpStatusCode Status, string NoiDung)> GoiQuanTriAsync(HttpClient client, string? token)
    {
        using var yeuCau = new HttpRequestMessage(HttpMethod.Get, DuongDan);
        if (token is not null)
        {
            yeuCau.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        using var phanHoi = await client.SendAsync(yeuCau);

        return (phanHoi.StatusCode, await phanHoi.Content.ReadAsStringAsync());
    }
}

