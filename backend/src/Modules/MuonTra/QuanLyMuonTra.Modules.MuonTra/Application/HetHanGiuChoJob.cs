using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuanLyMuonTra.Modules.MuonTra.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Domain;
using QuanLyMuonTra.SharedKernel;
using QuanLyMuonTra.SharedKernel.Contracts;

namespace QuanLyMuonTra.Modules.MuonTra.Application;

public sealed class HetHanGiuChoJob(
    DbContext db,
    IClock dongHo,
    IBoPhatSuKien boPhatSuKien,
    IAdvisoryLockService khoa,
    IFifoService capLuot,
    ILogger<HetHanGiuChoJob> nhatKy) : IJob
{
    public string MaJob => "J4";

    public string TenJob => "HetHanGiuCho";

    public TimeSpan ChuKy => TimeSpan.FromMinutes(1);

    public async Task<int> ChayAsync(CancellationToken ct)
    {
        var giaoDich = db.Database.CurrentTransaction
            ?? throw new InvalidOperationException("Job HetHanGiuCho phải chạy trong giao dịch của bộ chạy lịch.");

        var bayGio = dongHo.UtcNow.ToUniversalTime();

        var dsYeuCau = await db.Database.SqlQuery<DongGiuChoHetHan>($"""
                SELECT p.ma_yeu_cau AS "Ma", p.ma_sv AS "MaSv", p.han_giu_cho AS "HanGiuCho"
                FROM muon_tra.phieu_yeu_cau_muon p
                WHERE p.trang_thai = 'DA_DUYET'
                  AND p.han_giu_cho <= {bayGio}
                ORDER BY p.han_giu_cho, p.ma_yeu_cau
                """)
            .ToListAsync(ct);

        var soYeuCau = await XuLyTungPhanTuTrongJob.ChayAsync(
            db,
            giaoDich,
            nhatKy,
            TenJob,
            dsYeuCau,
            d => d.Ma,
            HetHanYeuCauAsync,
            ct);

        var dsDangKy = await db.Database.SqlQuery<DongGiuChoHetHan>($"""
                SELECT d.ma_dang_ky AS "Ma", d.ma_sv AS "MaSv", d.han_giu_cho AS "HanGiuCho"
                FROM muon_tra.dang_ky_cho d
                WHERE d.trang_thai = 'DA_THONG_BAO'
                  AND d.han_giu_cho <= {bayGio}
                ORDER BY d.han_giu_cho, d.ma_dang_ky
                """)
            .ToListAsync(ct);

        var soDangKy = await XuLyTungPhanTuTrongJob.ChayAsync(
            db,
            giaoDich,
            nhatKy,
            TenJob,
            dsDangKy,
            d => d.Ma,
            HetHanDangKyAsync,
            ct);

        return soYeuCau + soDangKy;
    }

    private async Task<bool> HetHanYeuCauAsync(DongGiuChoHetHan dong, CancellationToken ct)
    {
        await HoSoSinhVienTruyVan.KhoaAsync(db, dong.MaSv, ct);

        var phieu = await db.Set<PhieuYeuCauMuon>()
            .Include(p => p.ChiTiet)
            .SingleAsync(p => p.MaYeuCau == dong.Ma, ct);

        if (phieu.TrangThai != TrangThaiYeuCauMuon.DaDuyet || phieu.HanGiuCho is null)
        {
            return false;
        }

        var hanGiuCho = phieu.HanGiuCho.Value;
        if (hanGiuCho > dongHo.UtcNow.ToUniversalTime())
        {
            return false;
        }

        await khoa.LockDanhSachPhongLoaiAsync(phieu.ChiTiet.Select(c => (phieu.MaPhong, c.MaLoai)), ct);

        phieu.HetHan();
        await db.SaveChangesAsync(ct);

        await boPhatSuKien.PhatAsync(new GiuChoHetHanEvent(phieu.MaSv, phieu.MaYeuCau, null, hanGiuCho), ct);

        foreach (var chiTiet in phieu.ChiTiet.OrderBy(c => c.MaLoai))
        {
            for (var lan = 0; lan < chiTiet.SoLuong; lan++)
            {
                if (await capLuot.CapLuotChoAsync(phieu.MaPhong, chiTiet.MaLoai, ct) is null)
                {
                    break;
                }
            }
        }

        return true;
    }

    private async Task<bool> HetHanDangKyAsync(DongGiuChoHetHan dong, CancellationToken ct)
    {
        await HoSoSinhVienTruyVan.KhoaAsync(db, dong.MaSv, ct);

        var dangKy = await db.Set<DangKyCho>().SingleAsync(d => d.MaDangKy == dong.Ma, ct);

        if (dangKy.TrangThai != TrangThaiDangKyCho.DaThongBao || dangKy.HanGiuCho is null)
        {
            return false;
        }

        var hanGiuCho = dangKy.HanGiuCho.Value;
        if (hanGiuCho > dongHo.UtcNow.ToUniversalTime())
        {
            return false;
        }

        await khoa.LockPhongLoaiAsync(dangKy.MaPhong, dangKy.MaLoai, ct);

        dangKy.HetHan();
        await db.SaveChangesAsync(ct);

        await boPhatSuKien.PhatAsync(new GiuChoHetHanEvent(dangKy.MaSv, null, dangKy.MaDangKy, hanGiuCho), ct);

        await capLuot.CapLuotChoAsync(dangKy.MaPhong, dangKy.MaLoai, ct);

        return true;
    }
}
