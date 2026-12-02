using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Infrastructure.SuKien;
using QuanLyMuonTra.Modules.MuonTra.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Infrastructure;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.Modules.ThongBao.Infrastructure;
using QuanLyMuonTra.SharedKernel;
using GhiViPhamKhongDenNhanHandler = QuanLyMuonTra.Modules.ViPham.Application.GhiViPhamKhongDenNhanHandler;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class HetHanGiuChoRuntimeThatTests
{
    [Fact]
    public void UC10_UC17_J4_RuntimeDungBoPhatBoNhanViPhamVaCapLuotThat()
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:Default", "Host=localhost;Database=khong-dung;Username=khong-dung;Password=khong-dung");
                builder.UseSetting("Jwt:Secret", "khoa-kiem-thu-khong-phai-bi-mat-0123456789");
                builder.UseSetting("Jwt:Issuer", "kiem-thu");
                builder.UseSetting("Jwt:Audience", "kiem-thu");
            });

        using var phamVi = factory.Services.CreateScope();
        var dichVu = phamVi.ServiceProvider;

        Assert.IsType<BoPhatSuKien>(dichVu.GetRequiredService<IBoPhatSuKien>());
        Assert.IsType<FifoService>(dichVu.GetRequiredService<IFifoService>());
        Assert.IsType<ThongBaoOutbox>(dichVu.GetRequiredService<IThongBaoOutbox>());

        var boNhan = Assert.Single(dichVu.GetServices<IXuLySuKien<GiuChoHetHanEvent>>());
        Assert.IsType<GhiViPhamKhongDenNhanHandler>(boNhan);
    }
}
