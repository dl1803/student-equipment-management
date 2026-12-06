using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace QuanLyMuonTra.IntegrationTests.Api;

public sealed class HealthKhongChamCsdlTests
{
    [Fact]
    public async Task KT16_6_HealthSongTra200KhiCsdlKhongKetNoiDuoc_ReadyTra503()
    {
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:Default", "Host=127.0.0.1;Port=1;Database=khong_ket_noi;Timeout=3;Command Timeout=3");
            builder.UseSetting("Jwt:Secret", "chuoi-khoa-jwt-kiem-thu-it-nhat-32-ky-tu-tro-len");
            builder.UseSetting("Jwt:Issuer", "quan-ly-muon-tra-d24k");
            builder.UseSetting("Jwt:Audience", "quan-ly-muon-tra-d24k");
        });
        using var client = factory.CreateClient();

        var song = await client.GetAsync("/health");
        var sanSang = await client.GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.OK, song.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, sanSang.StatusCode);
    }
}

