using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.Modules.ViPham.Domain;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

[Collection(BaoCaoDuLieu.TenBoSuuTap)]
public sealed class BaoCaoQuaHanCsdlTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [CanKetNoiTestFact]
    public async Task UC16_QuaHan_GiaTriCuThe_PhieuTraMotPhanChiGomThietBiChuaTra()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepKho, BaoCaoDuLieu.TepQuaHan);
        var anHanPhut = await mt.Db.Database
            .SqlQuery<int>($"""SELECT an_han_phut::integer AS "Value" FROM quy_dinh.tham_so_he_thong WHERE id = 1""")
            .SingleAsync(Ct);
        Assert.Equal(15, anHanPhut);

        var ketQua = await mt.QuaHan().XuLyAsync(null, null, Ct);

        var cacDong = ketQua.DsDong
            .Where(d => d.MaThietBi.StartsWith("D17-TB-", StringComparison.Ordinal))
            .Select(d => (d.MaPhieu, d.MaThietBi, d.SoNgayTre, d.TenPhong, d.HoTen, d.Lop))
            .ToArray();
        (string, string, int, string, string, string?)[] mong =
        [
            ("PM-261128-917005", "D17-TB-11", 30, "Phòng D17 P1", "Sinh viên D17 B", null),
            ("PM-261128-917008", "D17-TB-09", 14, "Phòng D17 P1", "Sinh viên D17 A", "L1"),
            ("PM-261128-917009", "D17-TB-13", 13, "Phòng D17 P2", "Sinh viên D17 B", null),
            ("PM-261128-917001", "D17-TB-03", 3, "Phòng D17 P1", "Sinh viên D17 A", "L1"),
            ("PM-261128-917001", "D17-TB-10", 3, "Phòng D17 P2", "Sinh viên D17 A", "L1"),
            ("PM-261128-917002", "D17-TB-04", 1, "Phòng D17 P1", "Sinh viên D17 B", null),
            ("PM-261128-917003", "D17-TB-05", 1, "Phòng D17 P1", "Sinh viên D17 A", "L1"),
            ("PM-261128-917004", "D17-TB-12", 0, "Phòng D17 P1", "Sinh viên D17 A", "L1"),
        ];
        Assert.Equal(mong, cacDong);
        Assert.Equal(BaoCaoDuLieu.BayGio, ketQua.TaoLuc);
    }

    [CanKetNoiTestFact]
    public async Task UC16_QuaHan_KhopSqlDoiChieuDocLap_VoiNhieuKhoangNgay()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepKho, BaoCaoDuLieu.TepQuaHan);
        (DateOnly?, DateOnly?)[] cacKhoang =
        [
            (null, null),
            (new DateOnly(2026, 11, 14), new DateOnly(2026, 11, 14)),
            (new DateOnly(2026, 11, 15), null),
            (null, new DateOnly(2026, 11, 14)),
            (new DateOnly(2026, 11, 25), new DateOnly(2026, 11, 28)),
            (new DateOnly(2001, 1, 1), new DateOnly(2001, 1, 2)),
        ];

        foreach (var (tu, den) in cacKhoang)
        {
            var ketQua = await mt.QuaHan().XuLyAsync(tu, den, Ct);
            var doiChieu = await DoiChieuAsync(mt, tu, den);

            Assert.Equal(doiChieu, ketQua.DsDong.ToList());
        }
    }

    [CanKetNoiTestFact]
    public async Task UC16_QuaHan_LocNgayHenTraTheoNgayLichVietNam_GomHaiDau()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepKho, BaoCaoDuLieu.TepQuaHan);
        var boXuLy = mt.QuaHan();

        var ngay14 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 14), new DateOnly(2026, 11, 14), Ct);
        var ngay15 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 15), new DateOnly(2026, 11, 15), Ct);
        var tuNgay15 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 15), null, Ct);
        var denNgay14 = await boXuLy.XuLyAsync(null, new DateOnly(2026, 11, 14), Ct);
        var homNay = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 28), new DateOnly(2026, 11, 28), Ct);
        var khongCo = await boXuLy.XuLyAsync(new DateOnly(2001, 1, 1), new DateOnly(2001, 1, 2), Ct);

        Assert.Equal(["PM-261128-917008"], Phieu(ngay14));
        Assert.Equal(["PM-261128-917009"], Phieu(ngay15));
        Assert.Equal(
            ["PM-261128-917009", "PM-261128-917001", "PM-261128-917002", "PM-261128-917003", "PM-261128-917004"],
            Phieu(tuNgay15));
        Assert.Equal(["PM-261128-917005", "PM-261128-917008"], Phieu(denNgay14));
        Assert.Equal(["PM-261128-917003", "PM-261128-917004"], Phieu(homNay));
        Assert.Empty(khongCo.DsDong);
    }

    [CanKetNoiTestFact]
    public async Task UC16_QuaHan_JoinKhongNhanDong_MoiThietBiChuaTraDungMotDong()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepKho, BaoCaoDuLieu.TepQuaHan);

        var ketQua = await mt.QuaHan().XuLyAsync(null, null, Ct);
        var soChiTietChuaTra = await mt.Db.Database
            .SqlQuery<int>($"""
                SELECT count(*)::integer AS "Value"
                FROM muon_tra.chi_tiet_phieu_muon c
                WHERE c.ket_qua_kiem_tra IS NULL
                  AND EXISTS (SELECT 1 FROM muon_tra.phieu_muon p WHERE p.ma_phieu = c.ma_phieu AND p.trang_thai = 'QUA_HAN')
                """)
            .SingleAsync(Ct);

        Assert.Equal(soChiTietChuaTra, ketQua.DsDong.Count);
        Assert.Equal(
            ketQua.DsDong.Count,
            ketQua.DsDong.Select(d => (d.MaPhieu, d.MaThietBi)).Distinct().Count());
    }

    private static string[] Phieu(KetQuaBaoCao<DongBaoCaoQuaHanDto> ketQua) =>
        ketQua.DsDong
            .Where(d => d.MaThietBi.StartsWith("D17-TB-", StringComparison.Ordinal))
            .Select(d => d.MaPhieu)
            .Distinct()
            .ToArray();

    private static async Task<List<DongBaoCaoQuaHanDto>> DoiChieuAsync(BaoCaoMoiTruong mt, DateOnly? tuNgay, DateOnly? denNgay)
    {
        var anHanPhut = await mt.Db.Database
            .SqlQuery<int>($"""SELECT an_han_phut::integer AS "Value" FROM quy_dinh.tham_so_he_thong WHERE id = 1""")
            .SingleAsync();
        var cacDong = await mt.Db.Database
            .SqlQuery<DongQuaHanDoiChieu>($"""
                SELECT p.ma_phieu AS "MaPhieu",
                       p.ma_sv AS "MaSv",
                       s.ho_ten AS "HoTen",
                       s.lop AS "Lop",
                       p.ngay_gio_muon AS "NgayGioMuon",
                       p.ngay_gio_hen_tra AS "NgayGioHenTra",
                       c.ma_thiet_bi AS "MaThietBi",
                       t.ten_thiet_bi AS "TenThietBi",
                       ph.ten_phong AS "TenPhong"
                FROM muon_tra.chi_tiet_phieu_muon c,
                     muon_tra.phieu_muon p,
                     sinh_vien.sinh_vien s,
                     danh_muc.thiet_bi t,
                     danh_muc.phong_thiet_bi ph
                WHERE c.ma_phieu = p.ma_phieu
                  AND s.ma_sv = p.ma_sv
                  AND t.ma_thiet_bi = c.ma_thiet_bi
                  AND ph.ma_phong = t.ma_phong
                  AND p.trang_thai = 'QUA_HAN'
                  AND c.ket_qua_kiem_tra IS NULL
                ORDER BY p.ngay_gio_hen_tra, p.ma_phieu, c.ma_thiet_bi
                """)
            .ToListAsync();

        return cacDong
            .Where(d =>
            {
                var ngay = VnTime.NgayLich(d.NgayGioHenTra);
                return (tuNgay is null || ngay >= tuNgay) && (denNgay is null || ngay <= denNgay);
            })
            .Select(d => new DongBaoCaoQuaHanDto(
                d.MaPhieu,
                d.MaSv,
                d.HoTen,
                d.Lop,
                d.NgayGioMuon,
                d.NgayGioHenTra,
                TinhPhi.SoNgayTre(d.NgayGioHenTra, BaoCaoDuLieu.BayGio, anHanPhut),
                d.MaThietBi,
                d.TenThietBi,
                d.TenPhong))
            .ToList();
    }
}

public sealed class DongQuaHanDoiChieu
{
    public string MaPhieu { get; set; } = string.Empty;

    public string MaSv { get; set; } = string.Empty;

    public string HoTen { get; set; } = string.Empty;

    public string? Lop { get; set; }

    public DateTimeOffset NgayGioMuon { get; set; }

    public DateTimeOffset NgayGioHenTra { get; set; }

    public string MaThietBi { get; set; } = string.Empty;

    public string TenThietBi { get; set; } = string.Empty;

    public string TenPhong { get; set; } = string.Empty;
}
