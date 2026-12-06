using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

[Collection(BaoCaoDuLieu.TenBoSuuTap)]
public sealed class BaoCaoViPhamSinhVienCsdlTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [CanKetNoiTestFact]
    public async Task UC16_ViPhamSinhVien_GiaTriCuThe_DemTheoBanGhiKhongTheoThietBi()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepViPham);

        var ketQua = await mt.ViPhamSinhVien().XuLyAsync(null, null, Ct);

        var cacDong = DongFixture(ketQua);
        (string, string, string?, int, int, int, int, int)[] mong =
        [
            ("D19-SV-A", "Sinh viên D19 A", "L1", 1, 2, 1, 1, 5),
            ("D19-SV-B", "Sinh viên D19 B", null, 1, 0, 0, 2, 3),
            ("D19-SV-D", "Sinh viên D19 D", "L2", 0, 0, 1, 0, 1),
        ];
        Assert.Equal(
            mong,
            cacDong
                .Select(d => (d.MaSV, d.HoTen, d.Lop, d.SoTraTre, d.SoHuHong, d.SoMat, d.SoKhongDenNhan, d.TongSoViPham))
                .ToArray());
        Assert.Equal(BaoCaoDuLieu.BayGio, ketQua.TaoLuc);
        Assert.DoesNotContain(cacDong, d => d.MaSV == "D19-SV-C");
    }

    [CanKetNoiTestFact]
    public async Task UC16_ViPhamSinhVien_BienBanDaHuyVanDuocDem_KhongDenNhanKhongCanBienBan()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepViPham);

        var ngay15 = await mt.ViPhamSinhVien().XuLyAsync(new DateOnly(2026, 11, 15), new DateOnly(2026, 11, 15), Ct);
        var trangThai = await mt.Db.Database
            .SqlQuery<string>($"""
                SELECT trang_thai AS "Value"
                FROM vi_pham.bien_ban_vi_pham
                WHERE ma_bien_ban = 'BB-261129-919002'
                """)
            .SingleAsync(Ct);

        Assert.Equal("DA_HUY", trangThai);
        var a = Assert.Single(DongFixture(ngay15), d => d.MaSV == "D19-SV-A");
        Assert.Equal(1, a.SoHuHong);
        Assert.Equal(1, a.TongSoViPham);
        var b = Assert.Single(DongFixture(ngay15), d => d.MaSV == "D19-SV-B");
        Assert.Equal(1, b.SoKhongDenNhan);
        Assert.Equal(1, b.TongSoViPham);
    }

    [CanKetNoiTestFact]
    public async Task UC16_ViPhamSinhVien_LocTheoNgayGhiNhanLichVietNam_GomHaiDau()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepViPham);
        var boXuLy = mt.ViPhamSinhVien();

        var ngay10 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 10), new DateOnly(2026, 11, 10), Ct);
        var ngay14 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 14), new DateOnly(2026, 11, 14), Ct);
        var ngay15 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 15), new DateOnly(2026, 11, 15), Ct);
        var tuNgay15 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 15), null, Ct);
        var denNgay12 = await boXuLy.XuLyAsync(null, new DateOnly(2026, 11, 12), Ct);
        var khongCo = await boXuLy.XuLyAsync(new DateOnly(2001, 1, 1), new DateOnly(2001, 1, 2), Ct);

        Assert.Equal(new[] { ("D19-SV-A", 1, 1, 1, 0, 3) }, Tom(ngay10));
        Assert.Equal(new[] { ("D19-SV-B", 1, 0, 0, 0, 1) }, Tom(ngay14));
        Assert.Equal(new[] { ("D19-SV-A", 0, 1, 0, 0, 1), ("D19-SV-B", 0, 0, 0, 1, 1) }, Tom(ngay15));
        Assert.Equal(new[] { ("D19-SV-A", 0, 1, 0, 1, 2), ("D19-SV-B", 0, 0, 0, 2, 2) }, Tom(tuNgay15));
        Assert.Equal(new[] { ("D19-SV-A", 1, 1, 1, 0, 3), ("D19-SV-D", 0, 0, 1, 0, 1) }, Tom(denNgay12));
        Assert.Empty(khongCo.DsDong);
    }

    [CanKetNoiTestFact]
    public async Task UC16_ViPhamSinhVien_KhopSqlDoiChieuDocLap_VoiNhieuKhoangNgay()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepViPham);
        (DateOnly?, DateOnly?)[] cacKhoang =
        [
            (null, null),
            (new DateOnly(2026, 11, 10), new DateOnly(2026, 11, 10)),
            (new DateOnly(2026, 11, 14), new DateOnly(2026, 11, 15)),
            (new DateOnly(2026, 11, 15), null),
            (null, new DateOnly(2026, 11, 12)),
            (new DateOnly(2001, 1, 1), new DateOnly(2001, 1, 2)),
        ];

        foreach (var (tu, den) in cacKhoang)
        {
            var ketQua = await mt.ViPhamSinhVien().XuLyAsync(tu, den, Ct);
            var doiChieu = await DoiChieuAsync(mt, tu, den);

            Assert.Equal(
                doiChieu,
                ketQua.DsDong.OrderBy(d => d.MaSV, StringComparer.Ordinal).ToList());
        }
    }

    [CanKetNoiTestFact]
    public async Task UC16_ViPhamSinhVien_TongBangTongBonLoai_MoiSinhVienDungMotDong()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepViPham);

        var ketQua = await mt.ViPhamSinhVien().XuLyAsync(null, null, Ct);
        var soViPham = await mt.Db.Database
            .SqlQuery<int>($"""
                SELECT count(*)::integer AS "Value"
                FROM vi_pham.vi_pham
                """)
            .SingleAsync(Ct);

        Assert.Equal(soViPham, ketQua.DsDong.Sum(d => d.TongSoViPham));
        Assert.All(
            ketQua.DsDong,
            d => Assert.Equal(d.SoTraTre + d.SoHuHong + d.SoMat + d.SoKhongDenNhan, d.TongSoViPham));
        Assert.Equal(
            ketQua.DsDong.Count,
            ketQua.DsDong.Select(d => d.MaSV).Distinct().Count());
    }

    [Fact]
    public async Task UC16_ViPhamSinhVien_DtoDungTamCotTheoThuTuOracle()
    {
        var oracle = await OracleCsv.DocAsync("BaoCao", "D12-N-oracle-cot-bao-cao.csv");

        var kyVong = oracle
            .Where(d => d["Loai"] == "vi-pham-sinh-vien")
            .OrderBy(d => int.Parse(d["Stt"]))
            .Select(d => d["KhoaJson"])
            .ToList();
        var thucTe = typeof(DongBaoCaoViPhamSinhVienDto)
            .GetProperties()
            .Select(p => char.ToLowerInvariant(p.Name[0]) + p.Name[1..])
            .ToList();

        Assert.Equal(8, thucTe.Count);
        Assert.Equal(kyVong, thucTe);
    }

    private static List<DongBaoCaoViPhamSinhVienDto> DongFixture(KetQuaBaoCao<DongBaoCaoViPhamSinhVienDto> ketQua) =>
        ketQua.DsDong
            .Where(d => d.MaSV.StartsWith("D19-SV-", StringComparison.Ordinal))
            .ToList();

    private static (string, int, int, int, int, int)[] Tom(KetQuaBaoCao<DongBaoCaoViPhamSinhVienDto> ketQua) =>
        DongFixture(ketQua)
            .Select(d => (d.MaSV, d.SoTraTre, d.SoHuHong, d.SoMat, d.SoKhongDenNhan, d.TongSoViPham))
            .ToArray();

    private static async Task<List<DongBaoCaoViPhamSinhVienDto>> DoiChieuAsync(BaoCaoMoiTruong mt, DateOnly? tuNgay, DateOnly? denNgay)
    {
        var cacBanGhi = await mt.Db.Database
            .SqlQuery<BanGhiViPham>($"""
                SELECT v.ma_sv AS "MaSv",
                       s.ho_ten AS "HoTen",
                       s.lop AS "Lop",
                       v.loai_vi_pham AS "Loai",
                       v.thoi_diem_ghi_nhan AS "ThoiDiem"
                FROM vi_pham.vi_pham v, sinh_vien.sinh_vien s
                WHERE s.ma_sv = v.ma_sv
                """)
            .ToListAsync();

        return cacBanGhi
            .Where(b =>
            {
                var ngay = VnTime.NgayLich(b.ThoiDiem);
                return (tuNgay is null || ngay >= tuNgay) && (denNgay is null || ngay <= denNgay);
            })
            .GroupBy(b => (b.MaSv, b.HoTen, b.Lop))
            .Select(g => new DongBaoCaoViPhamSinhVienDto(
                g.Key.MaSv,
                g.Key.HoTen,
                g.Key.Lop,
                g.Count(b => b.Loai == "TRA_TRE"),
                g.Count(b => b.Loai == "HU_HONG"),
                g.Count(b => b.Loai == "MAT"),
                g.Count(b => b.Loai == "KHONG_DEN_NHAN"),
                g.Count()))
            .OrderBy(d => d.MaSV, StringComparer.Ordinal)
            .ToList();
    }

    public sealed class BanGhiViPham
    {
        public string MaSv { get; set; } = string.Empty;

        public string HoTen { get; set; } = string.Empty;

        public string? Lop { get; set; }

        public string Loai { get; set; } = string.Empty;

        public DateTimeOffset ThoiDiem { get; set; }
    }
}
