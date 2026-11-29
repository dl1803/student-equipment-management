using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Infrastructure;
using QuanLyMuonTra.Infrastructure.Persistence;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.Modules.ViPham.Infrastructure;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.SuKien;

public sealed class BoPhatSuKienTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    private sealed record SuKienThu(string Ten);

    private sealed class DanhSachDaGoi
    {
        public List<string> Ds { get; } = [];
    }

    private sealed class XuLyThuNhat(DanhSachDaGoi daGoi) : IXuLySuKien<SuKienThu>
    {
        public Task XuLyAsync(SuKienThu suKien, CancellationToken ct)
        {
            daGoi.Ds.Add($"1:{suKien.Ten}");
            return Task.CompletedTask;
        }
    }

    private sealed class XuLyThuHai(DanhSachDaGoi daGoi) : IXuLySuKien<SuKienThu>
    {
        public Task XuLyAsync(SuKienThu suKien, CancellationToken ct)
        {
            daGoi.Ds.Add($"2:{suKien.Ten}");
            return Task.CompletedTask;
        }
    }

    private sealed class XuLyNemLoi : IXuLySuKien<SuKienThu>
    {
        public Task XuLyAsync(SuKienThu suKien, CancellationToken ct) =>
            throw new InvalidOperationException("Lỗi giả lập của bộ xử lý.");
    }

    private static ServiceProvider TaoDichVu(Action<IServiceCollection> them)
    {
        var dsDichVu = new ServiceCollection();
        dsDichVu.AddInfrastructure(
            KetNoiKiemThu.LayChuoiKetNoi(),
            [typeof(ViPhamModelBuilderExtensions).Assembly]);
        dsDichVu.AddScoped<DanhSachDaGoi>();
        them(dsDichVu);

        return dsDichVu.BuildServiceProvider();
    }

    [Fact]
    public async Task KhongCoGiaoDich_PhatSuKien_NemInvalidOperation()
    {
        await using var dichVu = TaoDichVu(_ => { });
        await using var phamVi = dichVu.CreateAsyncScope();
        var boPhat = phamVi.ServiceProvider.GetRequiredService<IBoPhatSuKien>();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => boPhat.PhatAsync(new SuKienThu("a"), Ct));
    }

    [Fact]
    public async Task KhongCoBoXuLy_PhatSuKien_KhongLoi()
    {
        await using var dichVu = TaoDichVu(_ => { });
        await using var phamVi = dichVu.CreateAsyncScope();
        var db = phamVi.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var giaoDich = await db.Database.BeginTransactionAsync();

        await phamVi.ServiceProvider.GetRequiredService<IBoPhatSuKien>().PhatAsync(new SuKienThu("a"), Ct);
    }

    [Fact]
    public async Task NhieuBoXuLy_DuocGoiTheoThuTuDangKy()
    {
        await using var dichVu = TaoDichVu(s =>
        {
            s.AddScoped<IXuLySuKien<SuKienThu>, XuLyThuNhat>();
            s.AddScoped<IXuLySuKien<SuKienThu>, XuLyThuHai>();
        });
        await using var phamVi = dichVu.CreateAsyncScope();
        var db = phamVi.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var giaoDich = await db.Database.BeginTransactionAsync();

        await phamVi.ServiceProvider.GetRequiredService<IBoPhatSuKien>().PhatAsync(new SuKienThu("x"), Ct);

        Assert.Equal(["1:x", "2:x"], phamVi.ServiceProvider.GetRequiredService<DanhSachDaGoi>().Ds);
    }

    [Fact]
    public async Task BoXuLyNemLoi_LoiNoiLenChoBenPhat_VaKhongGoiBoXuLySau()
    {
        await using var dichVu = TaoDichVu(s =>
        {
            s.AddScoped<IXuLySuKien<SuKienThu>, XuLyNemLoi>();
            s.AddScoped<IXuLySuKien<SuKienThu>, XuLyThuNhat>();
        });
        await using var phamVi = dichVu.CreateAsyncScope();
        var db = phamVi.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var giaoDich = await db.Database.BeginTransactionAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => phamVi.ServiceProvider.GetRequiredService<IBoPhatSuKien>().PhatAsync(new SuKienThu("x"), Ct));

        Assert.Empty(phamVi.ServiceProvider.GetRequiredService<DanhSachDaGoi>().Ds);
    }
}

