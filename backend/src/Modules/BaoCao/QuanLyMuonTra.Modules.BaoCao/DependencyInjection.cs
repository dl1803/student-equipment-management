using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Modules.BaoCao.Application;

namespace QuanLyMuonTra.Modules.BaoCao;

public static class DependencyInjection
{
    public static IServiceCollection AddBaoCaoModule(this IServiceCollection services)
    {
        services.AddScoped<XemBaoCaoTinhTrangKhoHandler>();
        services.AddScoped<XemBaoCaoQuaHanHandler>();
        services.AddScoped<XemBaoCaoHuHongMatHandler>();
        services.AddScoped<XemBaoCaoTanSuatMuonHandler>();
        services.AddScoped<XemBaoCaoViPhamSinhVienHandler>();
        services.AddScoped<XemBaoCaoBaoTriThanhLyHandler>();
        services.AddScoped<XuatBaoCaoHandler>();
        return services;
    }
}
