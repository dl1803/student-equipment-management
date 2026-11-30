using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.Modules.TaiKhoan.Infrastructure;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.Modules.ThongBao.Infrastructure;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

internal static class JobMuonTraTestSupport
{
    internal const string FileDuLieu = "D17-V-du-lieu-thu.sql";

    internal static readonly DateTimeOffset BayGio = new(2026, 11, 29, 3, 0, 0, TimeSpan.Zero);

    internal sealed class DongHoDoi(DateTimeOffset batDau) : IClock
    {
        public DateTimeOffset UtcNow { get; set; } = batDau;
    }

    internal sealed class OutboxLoiMotDoiTuong(IThongBaoOutbox that, string maDoiTuongLoi) : IThongBaoOutbox
    {
        public Task GhiAsync(YeuCauGhiThongBao yeuCau, CancellationToken ct) =>
            yeuCau.DoiTuongId == maDoiTuongLoi
                ? throw new InvalidOperationException("Lỗi giả lập khi ghi thông báo.")
                : that.GhiAsync(yeuCau, ct);
    }

    internal static async Task<YeuCauMuonSvTests.YeuCauMuonTestContext> TaoContextAsync(GiaoDichTestRollback gd)
    {
        await gd.NapDuLieuThuAsync(FileDuLieu);
        var options = new DbContextOptionsBuilder<YeuCauMuonSvTests.YeuCauMuonTestContext>().UseNpgsql(gd.KetNoi).Options;
        var db = new YeuCauMuonSvTests.YeuCauMuonTestContext(options);
        await db.Database.UseTransactionAsync(gd.GiaoDich);

        return db;
    }

    internal static ThongBaoOutbox TaoOutbox(DbContext db, IClock dongHo) =>
        new(db, dongHo, new NhanVienEmailReader(db));

    internal static Task<int> DemThongBaoAsync(DbContext db, string mauKhoa) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao WHERE khoa_trung_lap LIKE {mauKhoa}
            """).SingleAsync();

    internal static Task<int> DemTheoKhoaKenhAsync(DbContext db, string khoa, string kenh) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao
            WHERE khoa_trung_lap = {khoa} AND kenh_gui = {kenh}
            """).SingleAsync();

    internal static Task<string> NoiDungAsync(DbContext db, string khoa, string kenh) =>
        db.Database.SqlQuery<string>($"""
            SELECT noi_dung AS "Value" FROM thong_bao.thong_bao
            WHERE khoa_trung_lap = {khoa} AND kenh_gui = {kenh}
            """).SingleAsync();

    internal static Task<string> TrangThaiPhieuMuonAsync(DbContext db, string maPhieu) =>
        db.Database.SqlQuery<string>($"""
            SELECT trang_thai AS "Value" FROM muon_tra.phieu_muon WHERE ma_phieu = {maPhieu}
            """).SingleAsync();
}
