using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuanLyMuonTra.Modules.MuonTra.Domain;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.MuonTra.Application;

public sealed class HetHieuLucPhieuChoDuyetJob(
    DbContext db,
    IClock dongHo,
    ILogger<HetHieuLucPhieuChoDuyetJob> nhatKy) : IJob
{
    public string MaJob => "J5";

    public string TenJob => "HetHieuLucPhieuChoDuyet";

    public TimeSpan ChuKy => TimeSpan.FromMinutes(1);

    public async Task<int> ChayAsync(CancellationToken ct)
    {
        var giaoDich = db.Database.CurrentTransaction
            ?? throw new InvalidOperationException("Job HetHieuLucPhieuChoDuyet phải chạy trong giao dịch của bộ chạy lịch.");

        var bayGio = dongHo.UtcNow.ToUniversalTime();
        var dauNgayHienTai = VnTime.ThoiDiem(VnTime.NgayLich(bayGio), TimeOnly.MinValue).ToUniversalTime();

        var dsYeuCau = await db.Database.SqlQuery<string>($"""
                SELECT p.ma_yeu_cau AS "Value"
                FROM muon_tra.phieu_yeu_cau_muon p
                WHERE p.trang_thai = 'CHO_DUYET'
                  AND p.thoi_gian_gui < {dauNgayHienTai}
                ORDER BY p.thoi_gian_gui, p.ma_yeu_cau
                """)
            .ToListAsync(ct);

        return await XuLyTungPhanTuTrongJob.ChayAsync(
            db,
            giaoDich,
            nhatKy,
            TenJob,
            dsYeuCau,
            ma => ma,
            HetHieuLucAsync,
            ct);
    }

    private async Task<bool> HetHieuLucAsync(string maYeuCau, CancellationToken ct)
    {
        var phieu = await db.Set<PhieuYeuCauMuon>().SingleAsync(p => p.MaYeuCau == maYeuCau, ct);
        if (phieu.TrangThai != TrangThaiYeuCauMuon.ChoDuyet)
        {
            return false;
        }

        phieu.HetHan();
        await db.SaveChangesAsync(ct);

        return true;
    }
}
