using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed class XemBaoCaoHuHongMatHandler(DbContext db, IClock dongHo)
{
    public async Task<KetQuaBaoCao<DongBaoCaoHuHongMatDto>> XuLyAsync(
        DateOnly? tuNgay,
        DateOnly? denNgay,
        CancellationToken ct)
    {
        var taoLuc = dongHo.UtcNow;
        var tu = tuNgay ?? DateOnly.MinValue;
        var den = denNgay ?? DateOnly.MaxValue;

        var cacDong = await db.Database
            .SqlQuery<DongHuHongMat>($"""
                SELECT c.ma_thiet_bi AS "MaThietBi",
                       t.ten_thiet_bi AS "TenThietBi",
                       l.ten_loai AS "TenLoai",
                       ph.ten_phong AS "TenPhong",
                       c.ket_qua_kiem_tra AS "KetQuaKiemTra",
                       c.tinh_trang_khi_tra AS "TinhTrangKhiTra",
                       p.ma_phieu AS "MaPhieu",
                       p.ma_sv AS "MaSv",
                       s.ho_ten AS "HoTen",
                       p.ngay_gio_muon AS "NgayGioMuon",
                       c.ngay_gio_tra_thuc_te AS "NgayGioTraThucTe",
                       bb.ma_bien_ban AS "MaBienBan"
                FROM muon_tra.chi_tiet_phieu_muon c
                JOIN muon_tra.phieu_muon p ON p.ma_phieu = c.ma_phieu
                JOIN sinh_vien.sinh_vien s ON s.ma_sv = p.ma_sv
                JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = c.ma_thiet_bi
                JOIN danh_muc.loai_thiet_bi l ON l.ma_loai = t.ma_loai
                JOIN danh_muc.phong_thiet_bi ph ON ph.ma_phong = t.ma_phong
                LEFT JOIN vi_pham.chi_tiet_bien_ban bb
                       ON bb.ma_phieu_muon = c.ma_phieu
                      AND bb.ma_thiet_bi = c.ma_thiet_bi
                      AND bb.loai_vi_pham = (CASE WHEN c.ket_qua_kiem_tra = 'MAT' THEN 'MAT' ELSE 'HU_HONG' END)
                      AND NOT bb.bien_ban_da_huy
                WHERE c.ket_qua_kiem_tra IN ('HU_HONG', 'THIEU_PHU_KIEN', 'MAT')
                  AND (p.ngay_gio_muon AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {tu}::date AND {den}::date
                ORDER BY p.ngay_gio_muon, p.ma_phieu, c.ma_thiet_bi
                """)
            .ToListAsync(ct);

        var dsDong = cacDong
            .Select(d => new DongBaoCaoHuHongMatDto(
                d.MaThietBi,
                d.TenThietBi,
                d.TenLoai,
                d.TenPhong,
                d.KetQuaKiemTra,
                d.TinhTrangKhiTra,
                d.MaPhieu,
                d.MaSv,
                d.HoTen,
                d.NgayGioMuon,
                d.NgayGioTraThucTe,
                d.MaBienBan))
            .ToList();

        return new KetQuaBaoCao<DongBaoCaoHuHongMatDto>(taoLuc, dsDong);
    }
}
