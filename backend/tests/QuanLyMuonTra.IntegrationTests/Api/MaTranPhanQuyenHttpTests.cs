using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Api.Auth;
using QuanLyMuonTra.IntegrationTests.Contracts;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.IntegrationTests.TaiKhoan;
using QuanLyMuonTra.Modules.TaiKhoan.Application;
using QuanLyMuonTra.Modules.TaiKhoan.Domain;
using Xunit.Abstractions;

namespace QuanLyMuonTra.IntegrationTests.Api;

public sealed class MaTranPhanQuyenHttpTests(ITestOutputHelper output) : NhanVienQuanTriTestBase
{
    private const string MaSvThu = "KT21-SV-MATRAN";
    private static readonly string[] TatCaVaiTro = [MaVaiTro.SinhVien, MaVaiTro.NhanVien, MaVaiTro.QuanTri];

    [CanKetNoiTestFact]
    public async Task NFR01_MaTran_ThieuToken_SaiVaiTro_DungVaiTro_MoiThaoTacDaCai()
    {
        await ThucThiAsync($"""
            INSERT INTO sinh_vien.nhom_sinh_vien (ma_nhom, ten_nhom)
            VALUES ('DAI_HOC', 'Đại học')
            ON CONFLICT (ma_nhom) DO NOTHING
            """);
        await ThucThiAsync($"""
            INSERT INTO sinh_vien.sinh_vien
                (ma_sv, ho_ten, email, ma_nhom, han_the, trang_thai_hoc, hoc_ky, trang_thai_quyen_muon)
            VALUES
                ({MaSvThu}, 'SV kiem thu D21', 'kt21@example.com', 'DAI_HOC', DATE '2030-01-01',
                 'DANG_HOC', 'HK1', 'BINH_THUONG')
            ON CONFLICT (ma_sv) DO NOTHING
            """);

        try
        {
            var daCai = MaTranPhanQuyen.LayChinhSachDaCai(Factory.Services);
            var dsThaoTac = MaTranPhanQuyen.DocOpenApi()
                .Where(t => t.ChinhSach is not null && daCai.ContainsKey(t.Khoa))
                .ToList();

            var tokenSv = Factory.Services.GetRequiredService<IPhatHanhAccessToken>().Tao(MaSvThu, MaVaiTro.SinhVien);
            var nhanVien = await TaoNhanVienQuaApiAsync();
            var tokenNv = (await DangNhapNhanVienAsync(nhanVien.TenDangNhap, MatKhauNhanVien)).AccessToken;
            var tokenTheoVaiTro = new Dictionary<string, string>
            {
                [MaVaiTro.SinhVien] = tokenSv,
                [MaVaiTro.NhanVien] = tokenNv,
                [MaVaiTro.QuanTri] = TokenQuanTri,
            };

            var loi = new List<string>();
            foreach (var thaoTac in dsThaoTac)
            {
                var chinhSach = thaoTac.ChinhSach!;
                var duocPhep = VaiTroDuocPhep(chinhSach);
                var ghi = new List<string>();

                var khongToken = await GoiAsync(thaoTac, null);
                ghi.Add($"khongToken={(int)khongToken.Status}/{khongToken.MaLoi}");
                if (khongToken.Status != HttpStatusCode.Unauthorized || khongToken.MaLoi != "CHUA_XAC_THUC")
                {
                    loi.Add($"{thaoTac.Khoa}: không token phải 401/CHUA_XAC_THUC, thực tế {(int)khongToken.Status}/{khongToken.MaLoi}");
                }

                foreach (var vaiTro in TatCaVaiTro)
                {
                    var ketQua = await GoiAsync(thaoTac, tokenTheoVaiTro[vaiTro]);
                    ghi.Add($"{vaiTro}={(int)ketQua.Status}/{ketQua.MaLoi}");
                    if (duocPhep.Contains(vaiTro))
                    {
                        if (ketQua.MaLoi is "CHUA_XAC_THUC" or "KHONG_DU_QUYEN" or "TAI_KHOAN_BI_KHOA")
                        {
                            loi.Add($"{thaoTac.Khoa}: vai trò {vaiTro} đúng chính sách {chinhSach} nhưng bị chặn {(int)ketQua.Status}/{ketQua.MaLoi}");
                        }
                    }
                    else if (ketQua.Status != HttpStatusCode.Forbidden || ketQua.MaLoi != "KHONG_DU_QUYEN")
                    {
                        loi.Add($"{thaoTac.Khoa}: vai trò {vaiTro} sai chính sách {chinhSach} phải 403/KHONG_DU_QUYEN, thực tế {(int)ketQua.Status}/{ketQua.MaLoi}");
                    }
                }

                output.WriteLine($"MATRAN-HTTP|{thaoTac.Khoa}|{chinhSach}|{string.Join("; ", ghi)}");
            }

            output.WriteLine($"MATRAN-HTTP|TONG|{dsThaoTac.Count} thao tác có chính sách đã cài; lỗi {loi.Count}");
            Assert.Empty(loi);
        }
        finally
        {
            await ThucThiAsync($"DELETE FROM sinh_vien.sinh_vien WHERE ma_sv = {MaSvThu}");
        }
    }

    [CanKetNoiTestFact]
    public async Task NFR01_ThaoTacCongKhai_KhongBiCongPhanQuyenChan()
    {
        var daCai = MaTranPhanQuyen.LayChinhSachDaCai(Factory.Services);
        var dsCongKhai = MaTranPhanQuyen.DocOpenApi()
            .Where(t => t.ChinhSach is null && daCai.ContainsKey(t.Khoa))
            .ToList();

        var loi = new List<string>();
        foreach (var thaoTac in dsCongKhai)
        {
            var ketQua = await GoiAsync(thaoTac, null);
            output.WriteLine($"MATRAN-HTTP|{thaoTac.Khoa}|CONG_KHAI|khongToken={(int)ketQua.Status}/{ketQua.MaLoi}");
            if (ketQua.Status is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                loi.Add($"{thaoTac.Khoa}: công khai nhưng trả {(int)ketQua.Status}/{ketQua.MaLoi}");
            }
        }

        Assert.NotEmpty(dsCongKhai);
        Assert.Empty(loi);
    }

    private static string[] VaiTroDuocPhep(string chinhSach) => chinhSach switch
    {
        ChinhSach.SinhVien => new[] { MaVaiTro.SinhVien },
        ChinhSach.NhanVien => new[] { MaVaiTro.NhanVien },
        ChinhSach.QuanTri => new[] { MaVaiTro.QuanTri },
        ChinhSach.NhanVienQuanTri => new[] { MaVaiTro.NhanVien, MaVaiTro.QuanTri },
        ChinhSach.TuyChonNgonNgu => new[] { MaVaiTro.SinhVien, MaVaiTro.NhanVien, MaVaiTro.QuanTri },
        _ => throw new InvalidOperationException($"Chính sách lạ: {chinhSach}"),
    };

    private async Task<(HttpStatusCode Status, string? MaLoi)> GoiAsync(ThaoTacOpenApi thaoTac, string? token)
    {
        var duongDan = Regex.Replace(thaoTac.DuongDan, @"\{[^}]+\}", _ => Guid.NewGuid().ToString());
        using var yeuCau = new HttpRequestMessage(new HttpMethod(thaoTac.Method), duongDan);
        if (token is not null)
        {
            yeuCau.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        if (thaoTac.Method is "POST" or "PUT")
        {
            yeuCau.Content = new StringContent("{}", Encoding.UTF8, "application/json");
        }

        using var phanHoi = await Client.SendAsync(yeuCau);
        var noiDung = await phanHoi.Content.ReadAsStringAsync();
        return (phanHoi.StatusCode, DocMaLoi(noiDung));
    }

    private static string? DocMaLoi(string noiDung)
    {
        try
        {
            using var tai = JsonDocument.Parse(noiDung);
            return tai.RootElement.ValueKind == JsonValueKind.Object
                && tai.RootElement.TryGetProperty("maLoi", out var maLoi)
                && maLoi.ValueKind == JsonValueKind.String
                    ? maLoi.GetString()
                    : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

