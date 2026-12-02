using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Infrastructure.Persistence;
using QuanLyMuonTra.IntegrationTests.DanhMuc;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

internal sealed class BaoCaoMoiTruong : IAsyncDisposable
{
    private readonly ServiceProvider _dichVu;
    private readonly AsyncServiceScope _phamVi;
    private readonly IDbContextTransaction _giaoDich;

    private BaoCaoMoiTruong(
        ServiceProvider dichVu,
        AsyncServiceScope phamVi,
        AppDbContext db,
        IDbContextTransaction giaoDich)
    {
        _dichVu = dichVu;
        _phamVi = phamVi;
        Db = db;
        _giaoDich = giaoDich;
    }

    public AppDbContext Db { get; }

    public static async Task<BaoCaoMoiTruong> TaoAsync(params string[] cacTep)
    {
        var dichVu = XoaNgungTestSupport.TaoDichVu();
        var phamVi = dichVu.CreateAsyncScope();
        var db = phamVi.ServiceProvider.GetRequiredService<AppDbContext>();
        var giaoDich = await db.Database.BeginTransactionAsync();
        foreach (var tep in cacTep)
        {
            var duongDan = Path.Combine(AppContext.BaseDirectory, "BaoCao", tep);
            await db.Database.ExecuteSqlRawAsync(await File.ReadAllTextAsync(duongDan));
        }

        return new BaoCaoMoiTruong(dichVu, phamVi, db, giaoDich);
    }

    public XemBaoCaoTinhTrangKhoHandler Kho() =>
        new(Db, new DongHoCoDinh(BaoCaoDuLieu.BayGio));

    public XemBaoCaoQuaHanHandler QuaHan() =>
        new(Db, new DongHoCoDinh(BaoCaoDuLieu.BayGio));

    public XemBaoCaoHuHongMatHandler HuHongMat() =>
        new(Db, new DongHoCoDinh(BaoCaoDuLieu.BayGio));

    public XemBaoCaoTanSuatMuonHandler TanSuatMuon() =>
        new(Db, new DongHoCoDinh(BaoCaoDuLieu.BayGio));

    public XemBaoCaoViPhamSinhVienHandler ViPhamSinhVien() =>
        new(Db, new DongHoCoDinh(BaoCaoDuLieu.BayGio));

    public XemBaoCaoBaoTriThanhLyHandler BaoTriThanhLy() =>
        new(Db, new DongHoCoDinh(BaoCaoDuLieu.BayGio));

    public XuatBaoCaoHandler Xuat() =>
        new(Kho(), QuaHan(), HuHongMat(), TanSuatMuon(), ViPhamSinhVien(), BaoTriThanhLy());

    public async ValueTask DisposeAsync()
    {
        await _giaoDich.DisposeAsync();
        await _phamVi.DisposeAsync();
        await _dichVu.DisposeAsync();
    }

    private sealed class DongHoCoDinh(DateTimeOffset thoiDiem) : IClock
    {
        public DateTimeOffset UtcNow => thoiDiem;
    }
}
