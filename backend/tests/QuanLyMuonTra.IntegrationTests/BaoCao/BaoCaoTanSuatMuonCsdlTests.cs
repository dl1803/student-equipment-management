using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

[Collection(BaoCaoDuLieu.TenBoSuuTap)]
public sealed class BaoCaoTanSuatMuonCsdlTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [CanKetNoiTestFact]
    public async Task UC16_TanSuat_GiaTriCuThe_TachSoLuotVaSoPhieu_LoaiKhongCoLuotBiLoai()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepHuHongMatVaTanSuat);

        var ketQua = await mt.TanSuatMuon().XuLyAsync(null, null, Ct);

        (Guid, string, int, int)[] mong =
        [
            (BaoCaoDuLieu.LoaiD18A, "Loại D18 A", 7, 4),
            (BaoCaoDuLieu.LoaiD18B, "Loại D18 B", 3, 2),
        ];
        Assert.Equal(
            mong,
            DongFixture(ketQua).Select(d => (d.MaLoai, d.TenLoai, d.SoLuotMuon, d.SoPhieuMuon)).ToArray());
        Assert.DoesNotContain(ketQua.DsDong, d => d.MaLoai == BaoCaoDuLieu.LoaiD18C);
        Assert.Equal(BaoCaoDuLieu.BayGio, ketQua.TaoLuc);
    }

    [CanKetNoiTestFact]
    public async Task UC16_TanSuat_LocNgayMuonTheoNgayLichVietNam_GomHaiDau()
    {
        await using var mt = await BaoCaoMoiTruong.TaoAsync(BaoCaoDuLieu.TepHuHongMatVaTanSuat);
        var boXuLy = mt.TanSuatMuon();

        var tu10Den14 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 10), new DateOnly(2026, 11, 14), Ct);
        var ngay15 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 15), new DateOnly(2026, 11, 15), Ct);
        var tuNgay15 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 15), null, Ct);
        var denNgay14 = await boXuLy.XuLyAsync(null, new DateOnly(2026, 11, 14), Ct);
        var ngay25 = await boXuLy.XuLyAsync(new DateOnly(2026, 11, 25), new DateOnly(2026, 11, 25), Ct);
        var khongCo = await boXuLy.XuLyAsync(new DateOnly(2001, 1, 1), new DateOnly(2001, 1, 2), Ct);

        Assert.Equal([("Loại D18 A", 4, 1), ("Loại D18 B", 2, 1)], TomTat(tu10Den14));
        Assert.Equal([("Loại D18 A", 1, 1), ("Loại D18 B", 1, 1)], TomTat(ngay15));
        Assert.Equal([("Loại D18 A", 2, 2), ("Loại D18 B", 1, 1)], TomTat(tuNgay15));
        Assert.Equal([("Loại D18 A", 5, 2), ("Loại D18 B", 2, 1)], TomTat(denNgay14));
        Assert.Equal([("Loại D18 A", 1, 1)], TomTat(ngay25));
        Assert.Empty(khongCo.DsDong);
    }

    [CanKetNoiTestFact]
    public async Task UC16_TanSuat_KhopSqlDoiChieuDocLap_VoiNhieuKhoangNgay()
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
            var ketQua = await mt.TanSuatMuon().XuLyAsync(tu, den, Ct);
            var doiChieu = await DoiChieuAsync(mt, tu, den);

            Assert.Equal(doiChieu, ketQua.DsDong.ToList());
        }
    }

    [Fact]
    public async Task UC16_TanSuat_DtoDungBonCotTheoThuTuOracle()
    {
        var oracle = await OracleCsv.DocAsync("BaoCao", "D12-N-oracle-cot-bao-cao.csv");

        var kyVong = oracle
            .Where(d => d["Loai"] == "tan-suat-muon")
            .OrderBy(d => int.Parse(d["Stt"]))
            .Select(d => d["KhoaJson"])
            .ToList();
        var thucTe = typeof(DongBaoCaoTanSuatMuonDto)
            .GetProperties()
            .Select(p => char.ToLowerInvariant(p.Name[0]) + p.Name[1..])
            .ToList();

        Assert.Equal(4, thucTe.Count);
        Assert.Equal(kyVong, thucTe);
    }

    private static List<DongBaoCaoTanSuatMuonDto> DongFixture(KetQuaBaoCao<DongBaoCaoTanSuatMuonDto> ketQua) =>
        ketQua.DsDong
            .Where(d => d.MaLoai == BaoCaoDuLieu.LoaiD18A
                || d.MaLoai == BaoCaoDuLieu.LoaiD18B
                || d.MaLoai == BaoCaoDuLieu.LoaiD18C)
            .ToList();

    private static (string, int, int)[] TomTat(KetQuaBaoCao<DongBaoCaoTanSuatMuonDto> ketQua) =>
        DongFixture(ketQua)
            .Select(d => (d.TenLoai, d.SoLuotMuon, d.SoPhieuMuon))
            .ToArray();

    private static async Task<List<DongBaoCaoTanSuatMuonDto>> DoiChieuAsync(BaoCaoMoiTruong mt, DateOnly? tuNgay, DateOnly? denNgay)
    {
        var cacDong = await mt.Db.Database
            .SqlQuery<DongTanSuatDoiChieu>($"""
                SELECT l.ma_loai AS "MaLoai",
                       l.ten_loai AS "TenLoai",
                       p.ma_phieu AS "MaPhieu",
                       p.ngay_gio_muon AS "NgayGioMuon"
                FROM muon_tra.chi_tiet_phieu_muon c,
                     muon_tra.phieu_muon p,
                     danh_muc.thiet_bi t,
                     danh_muc.loai_thiet_bi l
                WHERE c.ma_phieu = p.ma_phieu
                  AND t.ma_thiet_bi = c.ma_thiet_bi
                  AND l.ma_loai = t.ma_loai
                ORDER BY l.ten_loai, l.ma_loai
                """)
            .ToListAsync();

        return cacDong
            .Where(d =>
            {
                var ngay = VnTime.NgayLich(d.NgayGioMuon);
                return (tuNgay is null || ngay >= tuNgay) && (denNgay is null || ngay <= denNgay);
            })
            .GroupBy(d => (d.MaLoai, d.TenLoai))
            .Select(nhom => new DongBaoCaoTanSuatMuonDto(
                nhom.Key.MaLoai,
                nhom.Key.TenLoai,
                nhom.Count(),
                nhom.Select(d => d.MaPhieu).Distinct().Count()))
            .ToList();
    }
}

public sealed class DongTanSuatDoiChieu
{
    public Guid MaLoai { get; set; }

    public string TenLoai { get; set; } = string.Empty;

    public string MaPhieu { get; set; } = string.Empty;

    public DateTimeOffset NgayGioMuon { get; set; }
}
