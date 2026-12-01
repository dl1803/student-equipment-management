using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

[Collection(BaoCaoDuLieu.TenBoSuuTap)]
public sealed class BaoCaoBaoTriThanhLyCsdlTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [CanKetNoiTestFact]
    public async Task UC16_BaoTriThanhLy_GiaTriCuThe_BaoTriTruocThanhLyVaGiuNhieuDot()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepBaoTriThanhLy);

        var ketQua = await mt.BaoTriThanhLy().XuLyAsync(null, null, Ct);

        var cacDong = DongFixture(ketQua);
        (string, string, string, string?, string?, string?, DateOnly?)[] mong =
        [
            ("BAO_TRI", "D19-TB-13", "Phòng D19 BT1", "SUA_CHUA", "DE_XUAT_THANH_LY", null, null),
            ("BAO_TRI", "D19-TB-14", "Phòng D19 BT2", "BAO_TRI_DINH_KY", "DE_XUAT_THANH_LY", null, null),
            ("BAO_TRI", "D19-TB-11", "Phòng D19 BT1", "BAO_TRI_DINH_KY", "DUA_VE_SAN_SANG", null, null),
            ("BAO_TRI", "D19-TB-11", "Phòng D19 BT1", "SUA_CHUA", null, null, null),
            ("BAO_TRI", "D19-TB-12", "Phòng D19 BT2", "SUA_CHUA", "DE_XUAT_THANH_LY", null, null),
            ("THANH_LY", "D19-TB-12", "Phòng D19 BT2", null, null, "QD-261129-919001", new DateOnly(2026, 11, 20)),
            ("THANH_LY", "D19-TB-13", "Phòng D19 BT1", null, null, "QD-261129-919001", new DateOnly(2026, 11, 20)),
            ("THANH_LY", "D19-TB-14", "Phòng D19 BT2", null, null, "QD-261129-919002", new DateOnly(2026, 11, 25)),
        ];
        Assert.Equal(
            mong,
            cacDong
                .Select(d => (d.LoaiBanGhi, d.MaThietBi, d.TenPhong, d.LoaiThucHien, d.KetQuaBaoTri, d.MaQuyetDinh, d.NgayThanhLy))
                .ToArray());
        Assert.Equal(BaoCaoDuLieu.BayGio, ketQua.TaoLuc);

        var tb12 = Assert.Single(cacDong, d => d.LoaiBanGhi == "BAO_TRI" && d.MaThietBi == "D19-TB-12");
        Assert.Equal("Thiết bị D19 12", tb12.TenThietBi);
        Assert.Equal("Hỏng nguồn không sửa được", tb12.NoiDungThucHien);
        Assert.Equal(new DateTimeOffset(2026, 11, 15, 0, 0, 0, TimeSpan.FromHours(7)), tb12.NgayLap);
        Assert.Equal(new DateTimeOffset(2026, 11, 16, 10, 0, 0, TimeSpan.FromHours(7)), tb12.NgayHoanThanh);

        var dangMo = Assert.Single(cacDong, d => d.LoaiBanGhi == "BAO_TRI" && d.LoaiThucHien == "SUA_CHUA" && d.MaThietBi == "D19-TB-11");
        Assert.Null(dangMo.NgayHoanThanh);
        Assert.Null(dangMo.KetQuaBaoTri);
        Assert.Null(dangMo.NoiDungThucHien);

        Assert.All(
            cacDong.Where(d => d.LoaiBanGhi == "THANH_LY"),
            d =>
            {
                Assert.Null(d.LoaiThucHien);
                Assert.Null(d.NgayLap);
                Assert.Null(d.NgayHoanThanh);
                Assert.Null(d.KetQuaBaoTri);
                Assert.Null(d.NoiDungThucHien);
            });
        Assert.All(
            cacDong.Where(d => d.LoaiBanGhi == "BAO_TRI"),
            d =>
            {
                Assert.NotNull(d.NgayLap);
                Assert.Null(d.MaQuyetDinh);
                Assert.Null(d.NgayThanhLy);
            });
    }

    [CanKetNoiTestFact]
    public async Task UC16_BaoTriThanhLy_LocBaoTriTheoNgayLapVietNam_KhongDungNgayHoanThanh()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepBaoTriThanhLy);
        var boXuLy = mt.BaoTriThanhLy();

        var ngay14 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 14), new DateOnly(2026, 11, 14), Ct);
        var ngay15 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 15), new DateOnly(2026, 11, 15), Ct);
        var ngayHoanThanh16 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 16), Ct);
        var tuNgay15 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 15), null, Ct);

        Assert.Equal(new[] { ("BAO_TRI", "D19-TB-11") }, Rut(ngay14));
        Assert.Equal(new[] { ("BAO_TRI", "D19-TB-12") }, Rut(ngay15));
        Assert.Empty(Rut(ngayHoanThanh16));
        Assert.Equal(
            new[]
            {
                ("BAO_TRI", "D19-TB-12"),
                ("THANH_LY", "D19-TB-12"),
                ("THANH_LY", "D19-TB-13"),
                ("THANH_LY", "D19-TB-14"),
            },
            Rut(tuNgay15));
    }

    [CanKetNoiTestFact]
    public async Task UC16_BaoTriThanhLy_LocThanhLyTheoNgayThanhLy_HaiDotDocLap_KhongDungNgayBaoTri()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepBaoTriThanhLy);
        var boXuLy = mt.BaoTriThanhLy();

        var dot1 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 20), new DateOnly(2026, 11, 20), Ct);
        var dot2 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 25), new DateOnly(2026, 11, 25), Ct);
        var giuaHaiDot = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 21), new DateOnly(2026, 11, 24), Ct);
        var ngayHoanThanhBaoTri4 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 4), new DateOnly(2026, 11, 4), Ct);

        Assert.Equal(
            new[] { ("THANH_LY", "D19-TB-12"), ("THANH_LY", "D19-TB-13") },
            Rut(dot1));
        Assert.All(DongFixture(dot1), d => Assert.Equal("QD-261129-919001", d.MaQuyetDinh));
        Assert.Equal(new[] { ("THANH_LY", "D19-TB-14") }, Rut(dot2));
        Assert.All(DongFixture(dot2), d => Assert.Equal("QD-261129-919002", d.MaQuyetDinh));
        Assert.Empty(Rut(giuaHaiDot));
        Assert.Empty(Rut(ngayHoanThanhBaoTri4));
    }

    [CanKetNoiTestFact]
    public async Task UC16_BaoTriThanhLy_KhopSqlDoiChieuDocLap_VoiNhieuKhoangNgay()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepBaoTriThanhLy);
        (DateOnly?, DateOnly?)[] cacKhoang =
        [
            (null, null),
            (new DateOnly(2026, 11, 14), new DateOnly(2026, 11, 14)),
            (new DateOnly(2026, 11, 15), null),
            (null, new DateOnly(2026, 11, 20)),
            (new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30)),
            (new DateOnly(2001, 1, 1), new DateOnly(2001, 1, 2)),
        ];

        foreach (var (tu, den) in cacKhoang)
        {
            var ketQua = await mt.BaoTriThanhLy().XuLyAsync(tu, den, Ct);
            var doiChieu = await DoiChieuAsync(mt, tu, den);

            Assert.Equal(
                doiChieu.Select(Khoa).OrderBy(k => k, StringComparer.Ordinal).ToList(),
                ketQua.DsDong.Select(Khoa).OrderBy(k => k, StringComparer.Ordinal).ToList());
        }
    }

    [CanKetNoiTestFact]
    public async Task UC16_BaoTriThanhLy_JoinKhongNhanDong_TongBangSoBanGhiBaoTriVaChiTietThanhLy()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepBaoTriThanhLy);

        var ketQua = await mt.BaoTriThanhLy().XuLyAsync(null, null, Ct);
        var tong = await mt.Db.Database
            .SqlQuery<int>($"""
                SELECT ((SELECT count(*) FROM bao_tri.bao_tri_sua_chua)
                      + (SELECT count(*) FROM bao_tri.chi_tiet_thanh_ly))::integer AS "Value"
                """)
            .SingleAsync(Ct);

        Assert.Equal(tong, ketQua.DsDong.Count);
    }

    [Fact]
    public async Task UC16_BaoTriThanhLy_DtoDungMuoiMotCotTheoThuTuOracle()
    {
        var oracle = await OracleCsv.DocAsync("BaoCao", "D12-N-oracle-cot-bao-cao.csv");

        var kyVong = oracle
            .Where(d => d["Loai"] == "bao-tri-thanh-ly")
            .OrderBy(d => int.Parse(d["Stt"]))
            .Select(d => d["KhoaJson"])
            .ToList();
        var thucTe = typeof(DongBaoCaoBaoTriThanhLyDto)
            .GetProperties()
            .Select(p => char.ToLowerInvariant(p.Name[0]) + p.Name[1..])
            .ToList();

        Assert.Equal(11, thucTe.Count);
        Assert.Equal(kyVong, thucTe);
    }

    private static List<DongBaoCaoBaoTriThanhLyDto> DongFixture(KetQuaBaoCao<DongBaoCaoBaoTriThanhLyDto> ketQua) =>
        ketQua.DsDong
            .Where(d => d.MaThietBi.StartsWith("D19-TB-", StringComparison.Ordinal))
            .ToList();

    private static (string, string)[] Rut(KetQuaBaoCao<DongBaoCaoBaoTriThanhLyDto> ketQua) =>
        DongFixture(ketQua)
            .Select(d => (d.LoaiBanGhi, d.MaThietBi))
            .ToArray();

    private static string Khoa(DongBaoCaoBaoTriThanhLyDto d) =>
        string.Join(
            "|",
            d.LoaiBanGhi,
            d.MaThietBi,
            d.TenThietBi,
            d.TenPhong,
            d.LoaiThucHien,
            d.NgayLap?.UtcDateTime.ToString("O"),
            d.NgayHoanThanh?.UtcDateTime.ToString("O"),
            d.KetQuaBaoTri,
            d.NoiDungThucHien,
            d.MaQuyetDinh,
            d.NgayThanhLy?.ToString("O"));

    private static async Task<List<DongBaoCaoBaoTriThanhLyDto>> DoiChieuAsync(BaoCaoMoiTruong mt, DateOnly? tuNgay, DateOnly? denNgay)
    {
        var baoTri = await mt.Db.Database
            .SqlQuery<DongBaoTriThanhLy>($"""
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
                       NULL::date AS "NgayThanhLy"
                FROM bao_tri.bao_tri_sua_chua bt,
                     danh_muc.thiet_bi t,
                     danh_muc.phong_thiet_bi ph
                WHERE t.ma_thiet_bi = bt.ma_thiet_bi
                  AND ph.ma_phong = t.ma_phong
                """)
            .ToListAsync();
        var thanhLy = await mt.Db.Database
            .SqlQuery<DongBaoTriThanhLy>($"""
                SELECT 'THANH_LY'::text AS "LoaiBanGhi",
                       ct.ma_thiet_bi AS "MaThietBi",
                       t.ten_thiet_bi AS "TenThietBi",
                       ph.ten_phong AS "TenPhong",
                       NULL::text AS "LoaiThucHien",
                       NULL::timestamptz AS "NgayLap",
                       NULL::timestamptz AS "NgayHoanThanh",
                       NULL::text AS "KetQuaBaoTri",
                       NULL::text AS "NoiDungThucHien",
                       qd.ma_quyet_dinh AS "MaQuyetDinh",
                       qd.ngay_thanh_ly AS "NgayThanhLy"
                FROM bao_tri.chi_tiet_thanh_ly ct,
                     bao_tri.quyet_dinh_thanh_ly qd,
                     danh_muc.thiet_bi t,
                     danh_muc.phong_thiet_bi ph
                WHERE qd.ma_quyet_dinh = ct.ma_quyet_dinh
                  AND t.ma_thiet_bi = ct.ma_thiet_bi
                  AND ph.ma_phong = t.ma_phong
                """)
            .ToListAsync();

        var trongKhoang = (DateOnly ngay) =>
            (tuNgay is null || ngay >= tuNgay) && (denNgay is null || ngay <= denNgay);

        return baoTri
            .Where(d => trongKhoang(VnTime.NgayLich(d.NgayLap!.Value)))
            .Concat(thanhLy.Where(d => trongKhoang(d.NgayThanhLy!.Value)))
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
    }
}
