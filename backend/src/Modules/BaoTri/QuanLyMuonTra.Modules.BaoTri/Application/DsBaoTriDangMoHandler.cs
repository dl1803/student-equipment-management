using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.Modules.TaiKhoan.Contracts;

namespace QuanLyMuonTra.Modules.BaoTri.Application;

public sealed class DsBaoTriDangMoHandler(DbContext db, IQuyenPhongService quyenPhong)
{
    private const string Goc = """
        FROM bao_tri.bao_tri_sua_chua b
        JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = b.ma_thiet_bi
        WHERE b.ket_qua IS NULL
          AND t.ma_phong = ANY({0})
        """;

    private const string CauDem = "SELECT count(*)::integer AS \"Value\" " + Goc;

    private const string CauTrang = """
        SELECT b.ma_bao_tri AS "MaBaoTri", b.ma_thiet_bi AS "MaThietBi", t.ten_thiet_bi AS "TenThietBi",
               b.ma_nv_thuc_hien AS "MaNvThucHien", b.ma_phieu_muon AS "MaPhieuMuon",
               b.loai_thuc_hien AS "LoaiThucHien", b.ngay_lap AS "NgayLap",
               b.noi_dung_thuc_hien AS "NoiDungThucHien"
        """ + " " + Goc + " ORDER BY b.ngay_lap, b.ma_bao_tri OFFSET {1} LIMIT {2}";

    public async Task<KetQuaPhanTrang<BaoTriSuaChuaDto>> XuLyAsync(
        Guid maNv,
        Guid? maPhong,
        int trang,
        int kichThuoc,
        CancellationToken ct)
    {
        PhanTrang.KiemTra(trang, kichThuoc);

        var dsMaPhong = await PhamViPhongNhanVien.LayAsync(quyenPhong, maNv, maPhong, ct);
        if (dsMaPhong.Length == 0)
        {
            return PhanTrang.Rong<BaoTriSuaChuaDto>(0, trang, kichThuoc);
        }

        var tongSo = await db.Database
            .SqlQuery<int>(FormattableStringFactory.Create(CauDem, dsMaPhong))
            .SingleAsync(ct);

        var batDau = PhanTrang.ViTriBatDau(trang, kichThuoc);
        if (batDau >= tongSo)
        {
            return PhanTrang.Rong<BaoTriSuaChuaDto>(tongSo, trang, kichThuoc);
        }

        var cacDong = await db.Database
            .SqlQuery<DongBaoTriDangMo>(FormattableStringFactory.Create(CauTrang, dsMaPhong, batDau, (long)kichThuoc))
            .ToListAsync(ct);

        var danhSach = cacDong
            .Select(d => new BaoTriSuaChuaDto(
                d.MaBaoTri,
                d.MaThietBi,
                d.TenThietBi,
                d.MaNvThucHien,
                d.MaPhieuMuon,
                d.LoaiThucHien,
                d.NgayLap,
                d.NoiDungThucHien,
                null,
                null))
            .ToList();

        return new KetQuaPhanTrang<BaoTriSuaChuaDto>(tongSo, trang, kichThuoc, danhSach);
    }
}
