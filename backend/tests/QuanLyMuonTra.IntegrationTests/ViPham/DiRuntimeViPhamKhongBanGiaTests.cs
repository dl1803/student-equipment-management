using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Infrastructure.Auditing;
using QuanLyMuonTra.Modules.DanhMuc.Contracts;
using QuanLyMuonTra.Modules.DanhMuc.Infrastructure;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.MuonTra.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Infrastructure;
using QuanLyMuonTra.Modules.QuyDinh.Contracts;
using QuanLyMuonTra.Modules.QuyDinh.Infrastructure;
using QuanLyMuonTra.Modules.SinhVien.Contracts;
using QuanLyMuonTra.Modules.SinhVien.Infrastructure;
using QuanLyMuonTra.Modules.TaiKhoan.Contracts;
using QuanLyMuonTra.Modules.TaiKhoan.Infrastructure;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.Modules.ThongBao.Infrastructure;
using QuanLyMuonTra.Modules.ViPham.Infrastructure;
using QuanLyMuonTra.SharedKernel;
using DeXuatBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.DeXuatBienBanHandler;
using DieuChinhBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.DieuChinhBienBanHandler;
using GhiNhanDaNopHandler = QuanLyMuonTra.Modules.ViPham.Application.GhiNhanDaNopHandler;
using HuyBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.HuyBienBanHandler;
using LapBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.LapBienBanHandler;
using XacNhanNhanDuThietBiHandler = QuanLyMuonTra.Modules.ViPham.Application.XacNhanNhanDuThietBiHandler;

namespace QuanLyMuonTra.IntegrationTests.ViPham;

public class DiRuntimeViPhamKhongBanGiaTests
{
    [Fact]
    public void UC08_UC09_RuntimeDangKyBanThatChoNhanTraLapBienBanVaMoKhoa()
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

        Assert.IsType<PhieuMuonReader>(dichVu.GetRequiredService<IPhieuMuonReader>());
        Assert.IsType<PortGhiNhanMat>(dichVu.GetRequiredService<IPortGhiNhanMat>());
        Assert.IsType<DanhMucReader>(dichVu.GetRequiredService<IDanhMucReader>());
        Assert.IsType<QuyDinhReader>(dichVu.GetRequiredService<IQuyDinhReader>());
        Assert.IsType<QuyenPhongService>(dichVu.GetRequiredService<IQuyenPhongService>());
        Assert.IsType<QuyenMuonService>(dichVu.GetRequiredService<IQuyenMuonService>());
        Assert.IsType<BienBanChuaNopReader>(dichVu.GetRequiredService<IBienBanChuaNopReader>());
        Assert.IsType<ThongBaoOutbox>(dichVu.GetRequiredService<IThongBaoOutbox>());
        Assert.IsType<AuditLogger>(dichVu.GetRequiredService<IAuditLogger>());

        Assert.NotNull(dichVu.GetRequiredService<GhiKetQuaKiemTraHandler>());
        Assert.NotNull(dichVu.GetRequiredService<DeXuatBienBanHandler>());
        Assert.NotNull(dichVu.GetRequiredService<LapBienBanHandler>());
        Assert.NotNull(dichVu.GetRequiredService<GhiNhanDaNopHandler>());
        Assert.NotNull(dichVu.GetRequiredService<HuyBienBanHandler>());
        Assert.NotNull(dichVu.GetRequiredService<DieuChinhBienBanHandler>());
        Assert.NotNull(dichVu.GetRequiredService<XacNhanNhanDuThietBiHandler>());
    }
}

