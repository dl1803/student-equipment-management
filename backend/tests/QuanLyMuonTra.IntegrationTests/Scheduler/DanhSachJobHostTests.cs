using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Infrastructure.Scheduler;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.Scheduler;

public sealed class DanhSachJobHostTests
{
    [Fact]
    public void UC17_HostThat_DangKyDungChinJobTheoKt92_KhongTrungMaTenVaKhoa()
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:Default", "Host=localhost;Database=khong_ket_noi");
            builder.UseSetting("Jwt:Secret", "chuoi-khoa-jwt-kiem-thu-it-nhat-32-ky-tu-tro-len");
            builder.UseSetting("Jwt:Issuer", "quan-ly-muon-tra-d24k");
            builder.UseSetting("Jwt:Audience", "quan-ly-muon-tra-d24k");
        });
        using var phamVi = factory.Services.CreateScope();

        var thucTe = phamVi.ServiceProvider.GetServices<IJob>()
            .Select(j => (j.MaJob, j.TenJob, j.ChuKy))
            .OrderBy(j => j.MaJob, StringComparer.Ordinal)
            .ToList();
        var mongDoi = DanhSachJobKt92.ChinJob
            .OrderBy(j => j.MaJob, StringComparer.Ordinal)
            .ToList();

        Assert.Equal(mongDoi, thucTe);
        Assert.Equal(9, thucTe.Select(j => BoChayLich.SuyKhoaJob(j.TenJob)).Distinct().Count());
    }
}

