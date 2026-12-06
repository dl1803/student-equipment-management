using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuanLyMuonTra.Modules.MuonTra.Domain;
using QuanLyMuonTra.Modules.QuyDinh.Contracts;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.MuonTra.Application;

public sealed class DanhDauQuaHanJob(
    DbContext db,
    IClock dongHo,
    IQuyDinhReader quyDinh,
    IThongBaoOutbox outbox,
    ILogger<DanhDauQuaHanJob> nhatKy) : IJob
{
    public const string TienToKhoaTrungLap = "QUA_HAN";
    public const string DoiTuongLoai = "PHIEU_MUON";

    public string MaJob => "J2";

    public string TenJob => "DanhDauQuaHan";

    public TimeSpan ChuKy => TimeSpan.FromMinutes(1);

    public async Task<int> ChayAsync(CancellationToken ct)
    {
        var giaoDich = db.Database.CurrentTransaction
            ?? throw new InvalidOperationException("Job DanhDauQuaHan phải chạy trong giao dịch của bộ chạy lịch.");

        var thamSo = await quyDinh.LayThamSoAsync(ct);
        var bayGio = dongHo.UtcNow.ToUniversalTime();
        var nguongHanTra = bayGio.AddMinutes(-thamSo.AnHanPhut);

        var dsPhieu = await db.Database.SqlQuery<DongPhieuTheoDoiHan>($"""
                SELECT p.ma_phieu AS "MaPhieu", p.ma_sv AS "MaSv", p.ngay_gio_hen_tra AS "HanTra"
                FROM muon_tra.phieu_muon p
                WHERE p.trang_thai = 'DANG_MUON'
                  AND p.ngay_gio_hen_tra < {nguongHanTra}
                ORDER BY p.ngay_gio_hen_tra, p.ma_phieu
                """)
            .ToListAsync(ct);

        return await XuLyTungPhanTuTrongJob.ChayAsync(
            db,
            giaoDich,
            nhatKy,
            TenJob,
            dsPhieu,
            d => d.MaPhieu,
            DanhDauAsync,
            ct);
    }

    private async Task<bool> DanhDauAsync(DongPhieuTheoDoiHan dong, CancellationToken ct)
    {
        var phieu = await db.Set<PhieuMuon>().SingleAsync(p => p.MaPhieu == dong.MaPhieu, ct);
        if (phieu.TrangThai != TrangThaiPhieuMuon.DangMuon)
        {
            return false;
        }

        phieu.DanhDauQuaHan();
        await db.SaveChangesAsync(ct);

        await outbox.GhiAsync(
            new YeuCauGhiThongBao(
                MaLoaiThongBao.QuaHan,
                phieu.MaSv,
                null,
                new Dictionary<string, string>
                {
                    [ThamSoThongBao.MaPhieu] = phieu.MaPhieu,
                    [ThamSoThongBao.HanTra] = DinhDangThoiDiemThongBao.Tao(phieu.NgayGioHenTra)
                },
                DoiTuongLoai,
                phieu.MaPhieu,
                $"{TienToKhoaTrungLap}:{phieu.MaPhieu}"),
            ct);

        return true;
    }
}
