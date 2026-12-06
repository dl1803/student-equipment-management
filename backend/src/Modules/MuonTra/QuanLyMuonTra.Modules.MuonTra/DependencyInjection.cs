using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Modules.DanhMuc.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.MuonTra.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Domain;
using QuanLyMuonTra.Modules.MuonTra.Infrastructure;
using QuanLyMuonTra.Modules.QuyDinh.Contracts;
using QuanLyMuonTra.SharedKernel;
using QuanLyMuonTra.SharedKernel.Contracts;

namespace QuanLyMuonTra.Modules.MuonTra;

public static class DependencyInjection
{
    public static IServiceCollection AddMuonTraModule(this IServiceCollection services)
    {
        services.AddScoped<IMuonTraReader, MuonTraReader>();
        services.AddScoped<ThamChieuMuonTraProvider>();
        services.AddScoped<IThamChieuMuonTraProvider>(sp => sp.GetRequiredService<ThamChieuMuonTraProvider>());
        services.AddScoped<IThamChieuDanhMucProvider>(sp => sp.GetRequiredService<ThamChieuMuonTraProvider>());
        services.AddScoped<IThamChieuKhungPhatProvider>(sp => sp.GetRequiredService<ThamChieuMuonTraProvider>());
        services.AddScoped<IAdvisoryLockService, AdvisoryLockService>();
        services.AddScoped<IAvailabilityService, AvailabilityService>();
        services.AddScoped<IBoTinhHanTra, BoTinhHanTra>();
        services.AddScoped<IFifoService, FifoService>();
        services.AddScoped<IPortGhiNhanMat, PortGhiNhanMat>();
        services.AddScoped<TraCuuThietBiHandler>();
        services.AddScoped<TraCuuThietBiChiTietHandler>();
        services.AddScoped<DsPhongThietBiSvHandler>();
        services.AddScoped<DsLoaiThietBiSvHandler>();
        services.AddScoped<QuayDsLoaiThietBiHandler>();
        services.AddScoped<GuiYeuCauMuonHandler>();
        services.AddScoped<DsPhieuYeuCauMuonSvHandler>();
        services.AddScoped<ChiTietPhieuYeuCauMuonSvHandler>();
        services.AddScoped<DsPhieuYeuCauMuonQuayHandler>();
        services.AddScoped<KiemTraPhieuYeuCauMuonHandler>();
        services.AddScoped<IThongBaoDuyetOutbox, ThongBaoDuyetOutbox>();
        services.AddScoped<TuChoiPhieuYeuCauMuonHandler>();
        services.AddScoped<DuyetPhieuYeuCauMuonHandler>();
        services.AddScoped<KiemTraThietBiGiaoHandler>();
        services.AddScoped<KiemTraNguonGiaoHandler>();
        services.AddScoped<GiaoThietBiHandler>();
        services.AddScoped<DsPhieuMuonSvHandler>();
        services.AddScoped<DsDangKyChoSvHandler>();
        services.AddScoped<DangKyChoHandler>();
        services.AddScoped<RoiDangKyChoHandler>();
        services.AddScoped<DsDanhSachChoQuayHandler>();
        services.AddScoped<ChuyenLuotDanhSachChoHandler>();
        services.AddScoped<ChiTietPhieuMuonSvHandler>();
        services.AddScoped<DsPhieuMuonQuayHandler>();
        services.AddScoped<ChiTietPhieuMuonQuayHandler>();
        services.AddScoped<BanGiaoThietBiQuayHandler>();
        services.AddScoped<GhiDongKetQuaNhanTra>();
        services.AddScoped<GhiKetQuaKiemTraHandler>();
        services.AddScoped<DsPhieuQuaHan30NgayHandler>();
        services.AddScoped<IPhieuMuonReader, PhieuMuonReader>();
        services.AddScoped<IJob, NhacHanTraJob>();
        services.AddScoped<IJob, DanhDauQuaHanJob>();
        services.AddScoped<IJob, HetHieuLucPhieuChoDuyetJob>();
        services.AddScoped<IJob, HetHanGiuChoJob>();
        return services;
    }
}
