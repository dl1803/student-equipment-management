using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoCao.Application;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

[Collection(BaoCaoDuLieu.TenBoSuuTap)]
public sealed class BaoCaoTinhTrangKhoCsdlTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [CanKetNoiTestFact]
    public async Task UC16_Kho_KhopSqlDoiChieuDocLap_TrenToanBoCoSoDuLieu()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepKho);

        var ketQua = await mt.Kho().XuLyAsync(Ct);
        var doiChieu = await DoiChieuAsync(mt);

        Assert.Equal(doiChieu.Select(d => Khoa(d)).ToArray(), ketQua.DsDong.Select(d => Khoa(d)).ToArray());
        Assert.Equal(BaoCaoDuLieu.BayGio, ketQua.TaoLuc);
    }

    [CanKetNoiTestFact]
    public async Task UC16_Kho_TongTungDongBangNamCot_VaTongToanKhoBangSoThietBi()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepKho);

        var ketQua = await mt.Kho().XuLyAsync(Ct);
        var tongThietBi = await mt.Db.Database
            .SqlQuery<int>($"""SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi""")
            .SingleAsync(Ct);

        Assert.All(
            ketQua.DsDong,
            d => Assert.Equal(
                d.SoSanSang + d.SoDangDuocMuon + d.SoDangBaoTriSuaChua + d.SoDaThanhLy + d.SoDaBaoMat,
                d.Tong));
        Assert.Equal(tongThietBi, ketQua.DsDong.Sum(d => d.Tong));
    }

    [CanKetNoiTestFact]
    public async Task UC16_Kho_HaiPhongNhieuLoai_DungSoLieuVaThuTuTheoHopDong()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepKho);

        var ketQua = await mt.Kho().XuLyAsync(Ct);

        var cacDong = ketQua.DsDong
            .Where(d => d.TenLoai.StartsWith("Loại D17", StringComparison.Ordinal))
            .Select(d => Khoa(d))
            .ToArray();
        var mong = new[]
        {
            (BaoCaoDuLieu.LoaiA, "Loại D17 A", BaoCaoDuLieu.P1, "Phòng D17 P1", 3, 3, 1, 1, 1, 9),
            (BaoCaoDuLieu.LoaiA, "Loại D17 A", BaoCaoDuLieu.P2, "Phòng D17 P2", 1, 0, 0, 0, 0, 1),
            (BaoCaoDuLieu.LoaiB, "Loại D17 B", BaoCaoDuLieu.P1, "Phòng D17 P1", 1, 1, 0, 0, 0, 2),
            (BaoCaoDuLieu.LoaiB, "Loại D17 B", BaoCaoDuLieu.P2, "Phòng D17 P2", 0, 0, 0, 1, 0, 1),
        };
        Assert.Equal(mong, cacDong);
    }

    [CanKetNoiTestFact]
    public async Task UC16_Kho_ThietBiNgungSuDungVanDuocDemTheoTinhTrang()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepKho);

        var ketQua = await mt.Kho().XuLyAsync(Ct);
        var ngungSuDung = await mt.Db.Database
            .SqlQuery<int>($"""SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = 'D17-TB-09' AND ngung_su_dung AND tinh_trang = 'SAN_SANG'""")
            .SingleAsync(Ct);

        var dong = ketQua.DsDong.Single(d => d.MaLoai == BaoCaoDuLieu.LoaiA && d.MaPhong == BaoCaoDuLieu.P1);
        Assert.Equal(1, ngungSuDung);
        Assert.Equal(3, dong.SoSanSang);
        Assert.Equal(9, dong.Tong);
    }

    private static (Guid, string, Guid, string, int, int, int, int, int, int) Khoa(DongBaoCaoTinhTrangKhoDto d) =>
        (d.MaLoai, d.TenLoai, d.MaPhong, d.TenPhong, d.SoSanSang, d.SoDangDuocMuon, d.SoDangBaoTriSuaChua, d.SoDaThanhLy, d.SoDaBaoMat, d.Tong);

    private static (Guid, string, Guid, string, int, int, int, int, int, int) Khoa(DongKhoDoiChieu d) =>
        (d.MaLoai, d.TenLoai, d.MaPhong, d.TenPhong, d.SoSanSang, d.SoDangDuocMuon, d.SoDangBaoTriSuaChua, d.SoDaThanhLy, d.SoDaBaoMat, d.Tong);

    private static Task<List<DongKhoDoiChieu>> DoiChieuAsync(BaoCaoMoiTruong mt) =>
        mt.Db.Database
            .SqlQuery<DongKhoDoiChieu>($"""
                SELECT l.ma_loai AS "MaLoai",
                       l.ten_loai AS "TenLoai",
                       p.ma_phong AS "MaPhong",
                       p.ten_phong AS "TenPhong",
                       (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong AND x.tinh_trang = 'SAN_SANG')::integer AS "SoSanSang",
                       (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong AND x.tinh_trang = 'DANG_DUOC_MUON')::integer AS "SoDangDuocMuon",
                       (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong AND x.tinh_trang = 'DANG_BAO_TRI_SUA_CHUA')::integer AS "SoDangBaoTriSuaChua",
                       (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong AND x.tinh_trang = 'DA_THANH_LY')::integer AS "SoDaThanhLy",
                       (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong AND x.tinh_trang = 'DA_BAO_MAT')::integer AS "SoDaBaoMat",
                       (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong)::integer AS "Tong"
                FROM danh_muc.loai_thiet_bi l
                CROSS JOIN danh_muc.phong_thiet_bi p
                WHERE EXISTS (SELECT 1 FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong)
                ORDER BY l.ten_loai, p.ten_phong, l.ma_loai, p.ma_phong
                """)
            .ToListAsync();
}

public sealed class DongKhoDoiChieu
{
    public Guid MaLoai { get; set; }

    public string TenLoai { get; set; } = string.Empty;

    public Guid MaPhong { get; set; }

    public string TenPhong { get; set; } = string.Empty;

    public int SoSanSang { get; set; }

    public int SoDangDuocMuon { get; set; }

    public int SoDangBaoTriSuaChua { get; set; }

    public int SoDaThanhLy { get; set; }

    public int SoDaBaoMat { get; set; }

    public int Tong { get; set; }
}
