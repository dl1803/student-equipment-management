using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

[Collection(BaoCaoDuLieu.TenBoSuuTap)]
public sealed class BaoCaoHuHongMatCsdlTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [CanKetNoiTestFact]
    public async Task UC16_HuHongMat_GiaTriCuThe_HaiPhieuNhieuThietBiVaMatKhongCoNgayTra()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepHuHongMatVaTanSuat);

        var ketQua = await mt.HuHongMat().XuLyAsync(null, null, Ct);

        var cacDong = DongFixture(ketQua);
        (string, string, string, string, string, string, string, string?)[] mong =
        [
            ("PM-261128-918001", "D18-TB-01", "HU_HONG", "Loại D18 A", "Phòng D18 P1", "Sinh viên D18 A", "L1", "BB-261128-918001"),
            ("PM-261128-918001", "D18-TB-02", "THIEU_PHU_KIEN", "Loại D18 A", "Phòng D18 P1", "Sinh viên D18 A", "L1", "BB-261128-918001"),
            ("PM-261128-918001", "D18-TB-04", "MAT", "Loại D18 A", "Phòng D18 P1", "Sinh viên D18 A", "L1", "BB-261128-918001"),
            ("PM-261128-918002", "D18-TB-06", "HU_HONG", "Loại D18 B", "Phòng D18 P1", "Sinh viên D18 B", "D18-SV-B", null),
            ("PM-261128-918002", "D18-TB-08", "MAT", "Loại D18 B", "Phòng D18 P2", "Sinh viên D18 B", "D18-SV-B", null),
            ("PM-261128-918003", "D18-TB-07", "HU_HONG", "Loại D18 B", "Phòng D18 P1", "Sinh viên D18 A", "L1", "BB-261128-918004"),
        ];
        Assert.Equal(
            mong.Select(m => (m.Item1, m.Item2, m.Item3, m.Item4, m.Item5, m.Item6, m.Item8)).ToArray(),
            cacDong.Select(d => (d.MaPhieu, d.MaThietBi, d.KetQuaKiemTra, d.TenLoai, d.TenPhong, d.HoTen, d.MaBienBan)).ToArray());
        Assert.Equal(BaoCaoDuLieu.BayGio, ketQua.TaoLuc);

        var tb01 = Assert.Single(cacDong, d => d.MaThietBi == "D18-TB-01");
        Assert.Equal("D18-SV-A", tb01.MaSV);
        Assert.Equal("Vỡ màn hình", tb01.TinhTrangKhiTra);
        Assert.Equal(new DateTimeOffset(2026, 11, 10, 8, 0, 0, TimeSpan.FromHours(7)), tb01.NgayGioMuon);
        Assert.Equal(new DateTimeOffset(2026, 11, 16, 10, 0, 0, TimeSpan.FromHours(7)), tb01.NgayGioTraThucTe);
        Assert.Null(Assert.Single(cacDong, d => d.MaThietBi == "D18-TB-04").TinhTrangKhiTra);
        Assert.All(cacDong.Where(d => d.KetQuaKiemTra == "MAT"), d => Assert.Null(d.NgayGioTraThucTe));
        Assert.All(cacDong.Where(d => d.KetQuaKiemTra != "MAT"), d => Assert.NotNull(d.NgayGioTraThucTe));
        Assert.DoesNotContain(cacDong, d => d.MaThietBi == "D18-TB-03");
    }

    [CanKetNoiTestFact]
    public async Task UC16_HuHongMat_MaBienBan_ChiLayBienBanConHieuLucDungLoaiViPham()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepHuHongMatVaTanSuat);

        var ketQua = await mt.HuHongMat().XuLyAsync(null, null, Ct);

        var cacDong = DongFixture(ketQua);
        Assert.Equal("BB-261128-918001", Assert.Single(cacDong, d => d.MaThietBi == "D18-TB-01").MaBienBan);
        Assert.Null(Assert.Single(cacDong, d => d.MaThietBi == "D18-TB-06").MaBienBan);
        Assert.Null(Assert.Single(cacDong, d => d.MaThietBi == "D18-TB-08").MaBienBan);
        Assert.Equal("BB-261128-918004", Assert.Single(cacDong, d => d.MaThietBi == "D18-TB-07").MaBienBan);
    }

    [CanKetNoiTestFact]
    public async Task UC16_HuHongMat_LocNgayMuonTheoNgayLichVietNam_GomHaiDau_KhongDungNgayTra()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepHuHongMatVaTanSuat);
        var boXuLy = mt.HuHongMat();

        var ngay14 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 14), new DateOnly(2026, 11, 14), Ct);
        var ngay15 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 15), new DateOnly(2026, 11, 15), Ct);
        var tuNgay15 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 15), null, Ct);
        var denNgay14 = await boXuLy.XuLyAsync(null, new DateOnly(2026, 11, 14), Ct);
        var ngayTra16 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 16), Ct);
        var khongCo = await boXuLy.XuLyAsync(new DateOnly(2001, 1, 1), new DateOnly(2001, 1, 2), Ct);

        Assert.Equal(["PM-261128-918002"], Phieu(ngay14));
        Assert.Equal(["PM-261128-918003"], Phieu(ngay15));
        Assert.Equal(["PM-261128-918003"], Phieu(tuNgay15));
        Assert.Equal(["PM-261128-918001", "PM-261128-918002"], Phieu(denNgay14));
        Assert.Empty(Phieu(ngayTra16));
        Assert.Empty(khongCo.DsDong);
    }

    [CanKetNoiTestFact]
    public async Task UC16_HuHongMat_KhopSqlDoiChieuDocLap_VoiNhieuKhoangNgay()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepHuHongMatVaTanSuat);
        (DateOnly?, DateOnly?)[] cacKhoang =
        [
            (null, null),
            (new DateOnly(2026, 11, 14), new DateOnly(2026, 11, 14)),
            (new DateOnly(2026, 11, 15), null),
            (null, new DateOnly(2026, 11, 14)),
            (new DateOnly(2026, 11, 10), new DateOnly(2026, 11, 14)),
            (new DateOnly(2001, 1, 1), new DateOnly(2001, 1, 2)),
        ];

        foreach (var (tu, den) in cacKhoang)
        {
            var ketQua = await mt.HuHongMat().XuLyAsync(tu, den, Ct);
            var doiChieu = await DoiChieuAsync(mt, tu, den);

            Assert.Equal(doiChieu, ketQua.DsDong.ToList());
        }
    }

    [CanKetNoiTestFact]
    public async Task UC16_HuHongMat_JoinKhongNhanDong_MoiThietBiCuaPhieuDungMotDong()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepHuHongMatVaTanSuat);

        var ketQua = await mt.HuHongMat().XuLyAsync(null, null, Ct);
        var soChiTiet = await mt.Db.Database
            .SqlQuery<int>($"""
                SELECT count(*)::integer AS "Value"
                FROM muon_tra.chi_tiet_phieu_muon c
                WHERE c.ket_qua_kiem_tra IN ('HU_HONG', 'THIEU_PHU_KIEN', 'MAT')
                """)
            .SingleAsync(Ct);

        Assert.Equal(soChiTiet, ketQua.DsDong.Count);
        Assert.Equal(
            ketQua.DsDong.Count,
            ketQua.DsDong.Select(d => (d.MaPhieu, d.MaThietBi)).Distinct().Count());
    }

    [Fact]
    public async Task UC16_HuHongMat_DtoDungMuoiHaiCotTheoThuTuOracle()
    {
        var oracle = await OracleCsv.DocAsync("BaoCao", "D12-N-oracle-cot-bao-cao.csv");

        var kyVong = oracle
            .Where(d => d["Loai"] == "hu-hong-mat")
            .OrderBy(d => int.Parse(d["Stt"]))
            .Select(d => d["KhoaJson"])
            .ToList();
        var thucTe = typeof(DongBaoCaoHuHongMatDto)
            .GetProperties()
            .Select(p => char.ToLowerInvariant(p.Name[0]) + p.Name[1..])
            .ToList();

        Assert.Equal(12, thucTe.Count);
        Assert.Equal(kyVong, thucTe);
    }

    private static List<DongBaoCaoHuHongMatDto> DongFixture(KetQuaBaoCao<DongBaoCaoHuHongMatDto> ketQua) =>
        ketQua.DsDong
            .Where(d => d.MaThietBi.StartsWith("D18-TB-", StringComparison.Ordinal))
            .ToList();

    private static string[] Phieu(KetQuaBaoCao<DongBaoCaoHuHongMatDto> ketQua) =>
        DongFixture(ketQua)
            .Select(d => d.MaPhieu)
            .Distinct()
            .ToArray();

    private static async Task<List<DongBaoCaoHuHongMatDto>> DoiChieuAsync(BaoCaoMoiTruong mt, DateOnly? tuNgay, DateOnly? denNgay)
    {
        var cacDong = await mt.Db.Database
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
                       (SELECT bb.ma_bien_ban
                        FROM vi_pham.chi_tiet_bien_ban bb, vi_pham.bien_ban_vi_pham b
                        WHERE b.ma_bien_ban = bb.ma_bien_ban
                          AND bb.ma_phieu_muon = c.ma_phieu
                          AND bb.ma_thiet_bi = c.ma_thiet_bi
                          AND b.trang_thai <> 'DA_HUY'
                          AND bb.loai_vi_pham = (CASE WHEN c.ket_qua_kiem_tra = 'MAT' THEN 'MAT' ELSE 'HU_HONG' END)
                        LIMIT 1) AS "MaBienBan"
                FROM muon_tra.chi_tiet_phieu_muon c,
                     muon_tra.phieu_muon p,
                     sinh_vien.sinh_vien s,
                     danh_muc.thiet_bi t,
                     danh_muc.loai_thiet_bi l,
                     danh_muc.phong_thiet_bi ph
                WHERE c.ma_phieu = p.ma_phieu
                  AND s.ma_sv = p.ma_sv
                  AND t.ma_thiet_bi = c.ma_thiet_bi
                  AND l.ma_loai = t.ma_loai
                  AND ph.ma_phong = t.ma_phong
                  AND c.ket_qua_kiem_tra IN ('HU_HONG', 'THIEU_PHU_KIEN', 'MAT')
                ORDER BY p.ngay_gio_muon, p.ma_phieu, c.ma_thiet_bi
                """)
            .ToListAsync();

        return cacDong
            .Where(d =>
            {
                var ngay = VnTime.NgayLich(d.NgayGioMuon);
                return (tuNgay is null || ngay >= tuNgay) && (denNgay is null || ngay <= denNgay);
            })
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
    }
}
