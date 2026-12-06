using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Logging;

namespace QuanLyMuonTra.IntegrationTests.Api;

public sealed class RoRiBiMat500HttpTests
{
    private const string MatKhauThu = "MatKhauThu-D22K-KhongDuocLo";
    private const string MatKhauDb = "MatKhauDb-D22K-KhongDuocLo";

    private static readonly string[] CumTuCam =
    [
        "Npgsql", "Microsoft.", "System.", "StackTrace", "   at ", "SELECT ", "INSERT INTO",
        "Host=", "Password=", "127.0.0.1", "bi_mat_d22k", "nguoi_dung_d22k", MatKhauThu, MatKhauDb,
    ];

    [Fact]
    public async Task NFR05_LoiKetNoiDb_Tra500KhongLoChiTietVaLogKhongLoMatKhau()
    {
        var boThuLog = new BoThuLog();
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting(
                "ConnectionStrings:Default",
                $"Host=127.0.0.1;Port=1;Database=bi_mat_d22k;Username=nguoi_dung_d22k;Password={MatKhauDb};Timeout=2;Command Timeout=2");
            builder.UseSetting("Jwt:Secret", "chuoi-khoa-jwt-kiem-thu-it-nhat-32-ky-tu-tro-len");
            builder.UseSetting("Jwt:Issuer", "quan-ly-muon-tra-d22k");
            builder.UseSetting("Jwt:Audience", "quan-ly-muon-tra-d22k");
            builder.ConfigureLogging(logging => logging.AddProvider(boThuLog));
        });
        using var client = factory.CreateClient();

        var phanHoi = await client.PostAsJsonAsync(
            "/api/v1/auth/nhan-vien/dang-nhap",
            new { tenDangNhap = "nv-d22k", matKhau = MatKhauThu });
        var noiDung = await phanHoi.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.InternalServerError, phanHoi.StatusCode);
        using var json = JsonDocument.Parse(noiDung);
        Assert.False(json.RootElement.TryGetProperty("maLoi", out _));
        Assert.False(json.RootElement.TryGetProperty("detail", out _));
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("traceId").GetString()));
        foreach (var cum in CumTuCam)
        {
            Assert.DoesNotContain(cum, noiDung, StringComparison.OrdinalIgnoreCase);
        }

        var log = string.Join(Environment.NewLine, boThuLog.DsDong);
        Assert.DoesNotContain(MatKhauThu, log);
        Assert.DoesNotContain(MatKhauDb, log);
        Assert.DoesNotContain("Password=", log, StringComparison.OrdinalIgnoreCase);
    }
}

