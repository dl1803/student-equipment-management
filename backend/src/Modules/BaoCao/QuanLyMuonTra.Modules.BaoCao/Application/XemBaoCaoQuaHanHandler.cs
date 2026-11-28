using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed class XemBaoCaoQuaHanHandler(DbContext db, IClock dongHo)
{
    public async Task<KetQuaBaoCao<DongBaoCaoQuaHanDto>> XuLyAsync(
        DateOnly? tuNgay,
        DateOnly? denNgay,
        CancellationToken ct)
    {
        var taoLuc = dongHo.UtcNow;
        var tu = tuNgay ?? DateOnly.MinValue;
        var den = denNgay ?? DateOnly.MaxValue;

        var cacDong = await db.Database
            .SqlQuery<DongQuaHan>($"""
                SELECT p.ma_phieu AS "MaPhieu",
                       p.ma_sv AS "MaSv",
                       s.ho_ten AS "HoTen",
                       s.lop AS "Lop",
                       p.ngay_gio_muon AS "NgayGioMuon",
                       p.ngay_gio_hen_tra AS "NgayGioHenTra",
                       (CASE
                            WHEN {taoLuc}::timestamptz <= p.ngay_gio_hen_tra + make_interval(mins => ts.an_han_phut) THEN 0
                            ELSE GREATEST(
                                1,
                                ({taoLuc}::timestamptz AT TIME ZONE 'Asia/Ho_Chi_Minh')::date
                                    - (p.ngay_gio_hen_tra AT TIME ZONE 'Asia/Ho_Chi_Minh')::date)
                        END)::integer AS "SoNgayTre",
                       c.ma_thiet_bi AS "MaThietBi",
                       t.ten_thiet_bi AS "TenThietBi",
                       ph.ten_phong AS "TenPhong"
                FROM muon_tra.phieu_muon p
                JOIN muon_tra.chi_tiet_phieu_muon c ON c.ma_phieu = p.ma_phieu
                JOIN sinh_vien.sinh_vien s ON s.ma_sv = p.ma_sv
                JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = c.ma_thiet_bi
                JOIN danh_muc.phong_thiet_bi ph ON ph.ma_phong = t.ma_phong
                CROSS JOIN (SELECT an_han_phut FROM quy_dinh.tham_so_he_thong WHERE id = 1) ts
                WHERE p.trang_thai = 'QUA_HAN'
                  AND c.ket_qua_kiem_tra IS NULL
                  AND (p.ngay_gio_hen_tra AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {tu}::date AND {den}::date
                ORDER BY p.ngay_gio_hen_tra, p.ma_phieu, c.ma_thiet_bi
                """)
            .ToListAsync(ct);

        var dsDong = cacDong
            .Select(d => new DongBaoCaoQuaHanDto(
                d.MaPhieu,
                d.MaSv,
                d.HoTen,
                d.Lop,
                d.NgayGioMuon,
                d.NgayGioHenTra,
                d.SoNgayTre,
                d.MaThietBi,
                d.TenThietBi,
                d.TenPhong))
            .ToList();

        return new KetQuaBaoCao<DongBaoCaoQuaHanDto>(taoLuc, dsDong);
    }
}
