using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuanLyMuonTra.Modules.QuyDinh.Contracts;
using QuanLyMuonTra.Modules.SinhVien.Contracts;
using QuanLyMuonTra.Modules.ViPham.Domain;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.ViPham.Application;

public sealed class KhoaQuyenMuonJob(
    DbContext db,
    IClock dongHo,
    IQuyDinhReader quyDinh,
    IQuyenMuonService quyenMuon,
    ILogger<KhoaQuyenMuonJob> nhatKy) : IJob
{
    private const string TenDiemLuu = "khoa_mot_sinh_vien";

    public string MaJob => "J3";

    public string TenJob => "KhoaQuyenMuon";

    public TimeSpan ChuKy => TimeSpan.FromMinutes(1);

    public async Task<int> ChayAsync(CancellationToken ct)
    {
        var giaoDich = db.Database.CurrentTransaction
            ?? throw new InvalidOperationException("Job KhoaQuyenMuon phải chạy trong giao dịch của bộ chạy lịch.");

        var thamSo = await quyDinh.LayThamSoAsync(ct);
        var bayGio = dongHo.UtcNow;
        var dsUngVien = await LayDsCanKhoaAsync(null, thamSo, bayGio, ct);
        var soDaKhoa = 0;

        foreach (var maSv in dsUngVien)
        {
            ct.ThrowIfCancellationRequested();
            await giaoDich.CreateSavepointAsync(TenDiemLuu, ct);

            try
            {
                var daKhoa = await KhoaMotSinhVienAsync(maSv, thamSo, bayGio, ct);
                await giaoDich.ReleaseSavepointAsync(TenDiemLuu, ct);

                if (daKhoa)
                {
                    soDaKhoa++;
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception loi)
            {
                await giaoDich.RollbackToSavepointAsync(TenDiemLuu, CancellationToken.None);
                await giaoDich.ReleaseSavepointAsync(TenDiemLuu, CancellationToken.None);

                nhatKy.LogWarning(loi, "Khóa quyền mượn sinh viên {MaSv} lỗi; bỏ qua sinh viên này và tiếp tục.", maSv);
            }
        }

        return soDaKhoa;
    }

    private async Task<bool> KhoaMotSinhVienAsync(
        string maSv,
        ThamSoHeThongDto thamSo,
        DateTimeOffset bayGio,
        CancellationToken ct)
    {
        await GiaoDichViPham.KhoaDongSinhVienAsync(db, maSv, ct);

        var conCanKhoa = await LayDsCanKhoaAsync(maSv, thamSo, bayGio, ct);
        if (conCanKhoa.Count == 0)
        {
            return false;
        }

        var ketQua = await quyenMuon.KhoaAsync(maSv, ct);

        return ketQua.DaThayDoi;
    }

    private async Task<IReadOnlyList<string>> LayDsCanKhoaAsync(
        string? maSv,
        ThamSoHeThongDto thamSo,
        DateTimeOffset bayGio,
        CancellationToken ct)
    {
        var dsCoBienBan = await db.Database.SqlQuery<string>($"""
                SELECT DISTINCT s.ma_sv AS "Value"
                FROM sinh_vien.sinh_vien s
                JOIN vi_pham.vi_pham vp ON vp.ma_sv = s.ma_sv
                JOIN vi_pham.bien_ban_vi_pham bb ON bb.ma_bien_ban = vp.ma_bien_ban
                WHERE s.trang_thai_quyen_muon = 'BINH_THUONG'
                  AND bb.trang_thai = 'CHUA_NOP'
                  AND ({maSv}::text IS NULL OR s.ma_sv = {maSv})
                """)
            .ToListAsync(ct);

        var dsQuaHan = await db.Database.SqlQuery<DongQuaHan>($"""
                SELECT p.ma_sv AS "MaSv", MIN(p.ngay_gio_hen_tra) AS "HanTraSomNhat"
                FROM muon_tra.phieu_muon p
                JOIN sinh_vien.sinh_vien s ON s.ma_sv = p.ma_sv
                WHERE s.trang_thai_quyen_muon = 'BINH_THUONG'
                  AND p.trang_thai = 'QUA_HAN'
                  AND EXISTS (
                      SELECT 1 FROM muon_tra.chi_tiet_phieu_muon c
                      WHERE c.ma_phieu = p.ma_phieu AND c.ket_qua_kiem_tra IS NULL)
                  AND ({maSv}::text IS NULL OR p.ma_sv = {maSv})
                GROUP BY p.ma_sv
                """)
            .ToListAsync(ct);

        var dsQuaNguong = dsQuaHan
            .Where(d => TinhPhi.SoNgayTre(d.HanTraSomNhat, bayGio, thamSo.AnHanPhut) > thamSo.SoNgayKhoa)
            .Select(d => d.MaSv);

        return dsCoBienBan.Union(dsQuaNguong).Order(StringComparer.Ordinal).ToList();
    }

    public sealed class DongQuaHan
    {
        public string MaSv { get; set; } = string.Empty;

        public DateTimeOffset HanTraSomNhat { get; set; }
    }
}

