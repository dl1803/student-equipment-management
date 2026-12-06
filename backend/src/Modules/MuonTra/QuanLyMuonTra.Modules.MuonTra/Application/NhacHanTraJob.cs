using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.MuonTra.Application;

public sealed class NhacHanTraJob(
    DbContext db,
    IClock dongHo,
    IThongBaoOutbox outbox,
    ILogger<NhacHanTraJob> nhatKy) : IJob
{
    public const string TienToKhoaTrungLap = "NHAC_HAN";
    public const string DoiTuongLoai = "PHIEU_MUON";

    private static readonly TimeSpan TruocHan = TimeSpan.FromHours(1);

    public string MaJob => "J1";

    public string TenJob => "NhacHanTra";

    public TimeSpan ChuKy => TimeSpan.FromMinutes(1);

    public async Task<int> ChayAsync(CancellationToken ct)
    {
        var giaoDich = db.Database.CurrentTransaction
            ?? throw new InvalidOperationException("Job NhacHanTra phải chạy trong giao dịch của bộ chạy lịch.");

        var bayGio = dongHo.UtcNow.ToUniversalTime();
        var gioiHan = bayGio.Add(TruocHan);

        var dsPhieu = await db.Database.SqlQuery<DongPhieuTheoDoiHan>($"""
                SELECT p.ma_phieu AS "MaPhieu", p.ma_sv AS "MaSv", p.ngay_gio_hen_tra AS "HanTra"
                FROM muon_tra.phieu_muon p
                WHERE p.trang_thai = 'DANG_MUON'
                  AND p.ngay_gio_hen_tra > {bayGio}
                  AND p.ngay_gio_hen_tra <= {gioiHan}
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
            GhiNhacAsync,
            ct);
    }

    private static string TaoKhoaTrungLap(string maPhieu, DateTimeOffset hanTra)
    {
        var han = hanTra.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'", CultureInfo.InvariantCulture);

        return $"{TienToKhoaTrungLap}:{maPhieu}:{han}";
    }

    private async Task<bool> GhiNhacAsync(DongPhieuTheoDoiHan dong, CancellationToken ct)
    {
        await outbox.GhiAsync(
            new YeuCauGhiThongBao(
                MaLoaiThongBao.NhacHanTra,
                dong.MaSv,
                null,
                new Dictionary<string, string>
                {
                    [ThamSoThongBao.MaPhieu] = dong.MaPhieu,
                    [ThamSoThongBao.HanTra] = DinhDangThoiDiemThongBao.Tao(dong.HanTra)
                },
                DoiTuongLoai,
                dong.MaPhieu,
                TaoKhoaTrungLap(dong.MaPhieu, dong.HanTra)),
            ct);

        return true;
    }
}
