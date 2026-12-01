using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed class XemBaoCaoViPhamSinhVienHandler(DbContext db, IClock dongHo)
{
    public async Task<KetQuaBaoCao<DongBaoCaoViPhamSinhVienDto>> XuLyAsync(
        DateOnly? tuNgay,
        DateOnly? denNgay,
        CancellationToken ct)
    {
        var taoLuc = dongHo.UtcNow;
        var tu = tuNgay ?? DateOnly.MinValue;
        var den = denNgay ?? DateOnly.MaxValue;

        var cacDong = await db.Database
            .SqlQuery<DongViPhamSinhVien>($"""
                SELECT s.ma_sv AS "MaSv",
                       s.ho_ten AS "HoTen",
                       s.lop AS "Lop",
                       (count(*) FILTER (WHERE v.loai_vi_pham = 'TRA_TRE'))::integer AS "SoTraTre",
                       (count(*) FILTER (WHERE v.loai_vi_pham = 'HU_HONG'))::integer AS "SoHuHong",
                       (count(*) FILTER (WHERE v.loai_vi_pham = 'MAT'))::integer AS "SoMat",
                       (count(*) FILTER (WHERE v.loai_vi_pham = 'KHONG_DEN_NHAN'))::integer AS "SoKhongDenNhan",
                       count(*)::integer AS "TongSoViPham"
                FROM vi_pham.vi_pham v
                JOIN sinh_vien.sinh_vien s ON s.ma_sv = v.ma_sv
                WHERE (v.thoi_diem_ghi_nhan AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {tu}::date AND {den}::date
                GROUP BY s.ma_sv, s.ho_ten, s.lop
                ORDER BY s.ma_sv
                """)
            .ToListAsync(ct);

        var dsDong = cacDong
            .Select(d => new DongBaoCaoViPhamSinhVienDto(
                d.MaSv,
                d.HoTen,
                d.Lop,
                d.SoTraTre,
                d.SoHuHong,
                d.SoMat,
                d.SoKhongDenNhan,
                d.TongSoViPham))
            .ToList();

        return new KetQuaBaoCao<DongBaoCaoViPhamSinhVienDto>(taoLuc, dsDong);
    }
}
