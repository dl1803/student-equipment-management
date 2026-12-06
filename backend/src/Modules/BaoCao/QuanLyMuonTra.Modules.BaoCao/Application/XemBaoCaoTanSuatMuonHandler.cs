using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed class XemBaoCaoTanSuatMuonHandler(DbContext db, IClock dongHo)
{
    public async Task<KetQuaBaoCao<DongBaoCaoTanSuatMuonDto>> XuLyAsync(
        DateOnly? tuNgay,
        DateOnly? denNgay,
        CancellationToken ct)
    {
        var taoLuc = dongHo.UtcNow;
        var tu = tuNgay ?? DateOnly.MinValue;
        var den = denNgay ?? DateOnly.MaxValue;

        var cacDong = await db.Database
            .SqlQuery<DongTanSuatMuon>($"""
                SELECT l.ma_loai AS "MaLoai",
                       l.ten_loai AS "TenLoai",
                       count(*)::integer AS "SoLuotMuon",
                       count(DISTINCT p.ma_phieu)::integer AS "SoPhieuMuon"
                FROM muon_tra.chi_tiet_phieu_muon c
                JOIN muon_tra.phieu_muon p ON p.ma_phieu = c.ma_phieu
                JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = c.ma_thiet_bi
                JOIN danh_muc.loai_thiet_bi l ON l.ma_loai = t.ma_loai
                WHERE (p.ngay_gio_muon AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {tu}::date AND {den}::date
                GROUP BY l.ma_loai, l.ten_loai
                ORDER BY l.ten_loai, l.ma_loai
                """)
            .ToListAsync(ct);

        var dsDong = cacDong
            .Select(d => new DongBaoCaoTanSuatMuonDto(
                d.MaLoai,
                d.TenLoai,
                d.SoLuotMuon,
                d.SoPhieuMuon))
            .ToList();

        return new KetQuaBaoCao<DongBaoCaoTanSuatMuonDto>(taoLuc, dsDong);
    }
}
