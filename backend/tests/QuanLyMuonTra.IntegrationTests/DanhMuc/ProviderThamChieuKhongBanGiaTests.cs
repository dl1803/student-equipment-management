using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Modules.BaoTri.Infrastructure;
using QuanLyMuonTra.Modules.DanhMuc.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Infrastructure;
using QuanLyMuonTra.Modules.QuyDinh.Contracts;
using QuanLyMuonTra.Modules.QuyDinh.Infrastructure;
using QuanLyMuonTra.Modules.ViPham.Infrastructure;

namespace QuanLyMuonTra.IntegrationTests.DanhMuc;

public sealed class ProviderThamChieuKhongBanGiaTests
{
    [Fact]
    public void UC12_UC13_Runtime_ChiCoBanHienThucThatCuaBonModuleChoMoiHopDongThamChieu()
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting(
                    "ConnectionStrings:Default",
                    "Host=localhost;Database=khong-dung;Username=khong-dung;Password=khong-dung");
                builder.UseSetting("Jwt:Secret", "chuoi-khoa-jwt-kiem-thu-it-nhat-32-ky-tu-tro-len");
            });
        using var phamVi = factory.Services.CreateScope();
        var dichVu = phamVi.ServiceProvider;

        var danhMuc = TenKieu(dichVu.GetServices<IThamChieuDanhMucProvider>().Select(p => p.GetType()));
        var khungPhat = TenKieu(dichVu.GetServices<IThamChieuKhungPhatProvider>().Select(p => p.GetType()));

        Assert.Equal(
            TenKieu(
            [
                typeof(ThamChieuBaoTriProvider),
                typeof(ThamChieuDanhMucViPhamProvider),
                typeof(ThamChieuMuonTraProvider),
                typeof(ThamChieuQuyDinhProvider)
            ]),
            danhMuc);
        Assert.Equal(
            TenKieu([typeof(ThamChieuKhungPhatViPhamProvider), typeof(ThamChieuMuonTraProvider)]),
            khungPhat);
        Assert.IsType<ThamChieuMuonTraProvider>(dichVu.GetRequiredService<IThamChieuMuonTraProvider>());
    }

    private static string[] TenKieu(IEnumerable<Type> cacKieu) =>
        cacKieu.Select(k => k.FullName!).OrderBy(t => t, StringComparer.Ordinal).ToArray();
}
