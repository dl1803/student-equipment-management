using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed class XemBaoCaoBaoTriThanhLyHandler(DbContext db, IClock dongHo)
{
    public async Task<KetQuaBaoCao<DongBaoCaoBaoTriThanhLyDto>> XuLyAsync(
        DateOnly? tuNgay,
        DateOnly? denNgay,
        CancellationToken ct)
    {
        var taoLuc = dongHo.UtcNow;
        var tu = tuNgay ?? DateOnly.MinValue;
        var den = denNgay ?? DateOnly.MaxValue;

        var cacDong = await db.Database
            .SqlQuery<DongBaoTriThanhLy>($"""
                SELECT x."LoaiBanGhi", x."MaThietBi", x."TenThietBi", x."TenPhong", x."LoaiThucHien",
                       x."NgayLap", x."NgayHoanThanh", x."KetQuaBaoTri", x."NoiDungThucHien",
                       x."MaQuyetDinh", x."NgayThanhLy"
                FROM (
                    SELECT 'BAO_TRI'::text AS "LoaiBanGhi",
                           bt.ma_thiet_bi AS "MaThietBi",
                           t.ten_thiet_bi AS "TenThietBi",
                           ph.ten_phong AS "TenPhong",
                           bt.loai_thuc_hien AS "LoaiThucHien",
                           bt.ngay_lap AS "NgayLap",
                           bt.ngay_hoan_thanh AS "NgayHoanThanh",
                           bt.ket_qua AS "KetQuaBaoTri",
                           bt.noi_dung_thuc_hien AS "NoiDungThucHien",
                           NULL::text AS "MaQuyetDinh",
                           NULL::date AS "NgayThanhLy",
                           bt.ma_bao_tri AS "MaBaoTri"
                    FROM bao_tri.bao_tri_sua_chua bt
                    JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = bt.ma_thiet_bi
                    JOIN danh_muc.phong_thiet_bi ph ON ph.ma_phong = t.ma_phong
                    WHERE (bt.ngay_lap AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {tu}::date AND {den}::date
                    UNION ALL
                    SELECT 'THANH_LY'::text,
                           ct.ma_thiet_bi,
                           t.ten_thiet_bi,
                           ph.ten_phong,
                           NULL::text,
                           NULL::timestamptz,
                           NULL::timestamptz,
                           NULL::text,
                           NULL::text,
                           qd.ma_quyet_dinh,
                           qd.ngay_thanh_ly,
                           NULL::uuid
                    FROM bao_tri.chi_tiet_thanh_ly ct
                    JOIN bao_tri.quyet_dinh_thanh_ly qd ON qd.ma_quyet_dinh = ct.ma_quyet_dinh
                    JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = ct.ma_thiet_bi
                    JOIN danh_muc.phong_thiet_bi ph ON ph.ma_phong = t.ma_phong
                    WHERE qd.ngay_thanh_ly BETWEEN {tu}::date AND {den}::date
                ) x
                ORDER BY x."LoaiBanGhi", x."NgayLap", x."NgayThanhLy", x."MaQuyetDinh", x."MaThietBi", x."MaBaoTri"
                """)
            .ToListAsync(ct);

        var dsDong = cacDong
            .Select(d => new DongBaoCaoBaoTriThanhLyDto(
                d.LoaiBanGhi,
                d.MaThietBi,
                d.TenThietBi,
                d.TenPhong,
                d.LoaiThucHien,
                d.NgayLap,
                d.NgayHoanThanh,
                d.KetQuaBaoTri,
                d.NoiDungThucHien,
                d.MaQuyetDinh,
                d.NgayThanhLy))
            .ToList();

        return new KetQuaBaoCao<DongBaoCaoBaoTriThanhLyDto>(taoLuc, dsDong);
    }
}
