using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed class XemBaoCaoTinhTrangKhoHandler(DbContext db, IClock dongHo)
{
    public async Task<KetQuaBaoCao<DongBaoCaoTinhTrangKhoDto>> XuLyAsync(CancellationToken ct)
    {
        var taoLuc = dongHo.UtcNow;

        var cacDong = await db.Database
            .SqlQuery<DongTinhTrangKho>($"""
                SELECT l.ma_loai AS "MaLoai",
                       l.ten_loai AS "TenLoai",
                       p.ma_phong AS "MaPhong",
                       p.ten_phong AS "TenPhong",
                       (count(*) FILTER (WHERE t.tinh_trang = 'SAN_SANG'))::integer AS "SoSanSang",
                       (count(*) FILTER (WHERE t.tinh_trang = 'DANG_DUOC_MUON'))::integer AS "SoDangDuocMuon",
                       (count(*) FILTER (WHERE t.tinh_trang = 'DANG_BAO_TRI_SUA_CHUA'))::integer AS "SoDangBaoTriSuaChua",
                       (count(*) FILTER (WHERE t.tinh_trang = 'DA_THANH_LY'))::integer AS "SoDaThanhLy",
                       (count(*) FILTER (WHERE t.tinh_trang = 'DA_BAO_MAT'))::integer AS "SoDaBaoMat",
                       count(*)::integer AS "Tong"
                FROM danh_muc.thiet_bi t
                JOIN danh_muc.loai_thiet_bi l ON l.ma_loai = t.ma_loai
                JOIN danh_muc.phong_thiet_bi p ON p.ma_phong = t.ma_phong
                GROUP BY l.ma_loai, l.ten_loai, p.ma_phong, p.ten_phong
                ORDER BY l.ten_loai, p.ten_phong, l.ma_loai, p.ma_phong
                """)
            .ToListAsync(ct);

        var dsDong = cacDong
            .Select(d => new DongBaoCaoTinhTrangKhoDto(
                d.MaLoai,
                d.TenLoai,
                d.MaPhong,
                d.TenPhong,
                d.SoSanSang,
                d.SoDangDuocMuon,
                d.SoDangBaoTriSuaChua,
                d.SoDaThanhLy,
                d.SoDaBaoMat,
                d.Tong))
            .ToList();

        return new KetQuaBaoCao<DongBaoCaoTinhTrangKhoDto>(taoLuc, dsDong);
    }
}
