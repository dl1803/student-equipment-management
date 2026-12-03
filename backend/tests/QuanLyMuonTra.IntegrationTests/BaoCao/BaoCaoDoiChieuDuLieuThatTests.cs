using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoCao.Application;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

public sealed class BaoCaoDoiChieuDuLieuThatTests
{
    private static readonly CancellationToken Huy = CancellationToken.None;

    private static readonly (string? Tu, string? Den)[] CacKhoang =
    [
        (null, null),
        ("2026-11-26", "2026-11-26"),
        ("2026-11-27", null),
        (null, "2026-11-25"),
        ("2026-12-27", "2026-12-30"),
        ("2026-12-31", "2026-12-31")
    ];

    [CanKetNoiTestFact]
    public async Task UC16_SauBaoCaoBaDinhDang_KhopSqlKiemDocLapTrenDuLieuThat()
    {
        await using var kichBan = await KichBanBaoCaoThat.TaoAsync();
        await kichBan.ChayTraAsync();
        await kichBan.ChayBienBanVaBaoTriAsync();
        kichBan.DatGioXuat();
        await OracleSqlBaoCao.TaoHamAsync(kichBan.Moi.Db);
        var boXuLy = kichBan.Xuat();

        foreach (var loai in LoaiBaoCao.TatCa)
        {
            var kyVong = await OracleSqlBaoCao.DocAsync(kichBan.Moi.Db, loai, null, null, kichBan.DongHo.UtcNow);
            var json = DocBaoCaoXuat.Json((await boXuLy.XuLyAsync(loai, "json", null, null, Huy)).NoiDung);
            var csv = DocBaoCaoXuat.Csv((await boXuLy.XuLyAsync(loai, "csv", null, null, Huy)).NoiDung);
            var xlsx = DocBaoCaoXuat.Xlsx(
                (await boXuLy.XuLyAsync(loai, "xlsx", null, null, Huy)).NoiDung,
                OracleSqlBaoCao.SoCot[loai]);

            if (loai != LoaiBaoCao.QuaHan)
            {
                Assert.NotEmpty(kyVong);
            }

            Assert.Equal(kyVong, json.Dong);
            Assert.Equal(kyVong, csv.Skip(1).ToList());
            Assert.Equal(kyVong, xlsx.Skip(1).ToList());
        }
    }

    [CanKetNoiTestFact]
    public async Task UC16_QuaHan_ThietBiChuaTraCuaPhieuQuaHan_KhopSqlKiemTrenDuLieuThat()
    {
        await using var kichBan = await KichBanBaoCaoThat.TaoAsync();
        await kichBan.ChayTraAsync();
        await OracleSqlBaoCao.TaoHamAsync(kichBan.Moi.Db);
        var boXuLy = kichBan.Xuat();

        var kyVong = await OracleSqlBaoCao.DocAsync(
            kichBan.Moi.Db, LoaiBaoCao.QuaHan, null, null, kichBan.DongHo.UtcNow);
        var json = DocBaoCaoXuat.Json((await boXuLy.XuLyAsync(LoaiBaoCao.QuaHan, "json", null, null, Huy)).NoiDung);
        var csv = DocBaoCaoXuat.Csv((await boXuLy.XuLyAsync(LoaiBaoCao.QuaHan, "csv", null, null, Huy)).NoiDung);
        var xlsx = DocBaoCaoXuat.Xlsx(
            (await boXuLy.XuLyAsync(LoaiBaoCao.QuaHan, "xlsx", null, null, Huy)).NoiDung,
            OracleSqlBaoCao.SoCot[LoaiBaoCao.QuaHan]);

        Assert.Equal(kyVong, json.Dong);
        Assert.Equal(kyVong, csv.Skip(1).ToList());
        Assert.Equal(kyVong, xlsx.Skip(1).ToList());
        var dongT4 = Assert.Single(json.Dong, d => d[7] == "D14-TB-T4");
        Assert.Equal("PM-261126-914001", dongT4[0]);
        Assert.Equal("1", dongT4[6]);
        Assert.DoesNotContain(json.Dong, d => d[0] == "PM-261126-914002");
    }

    [CanKetNoiTestFact]
    public async Task UC16_NamBaoCaoLocNgay_BienNgayHaiDauKhopSqlKiemTrenDuLieuThat()
    {
        await using var kichBan = await KichBanBaoCaoThat.TaoAsync();
        await kichBan.ChayTraAsync();
        await kichBan.ChayBienBanVaBaoTriAsync();
        kichBan.DatGioXuat();
        await OracleSqlBaoCao.TaoHamAsync(kichBan.Moi.Db);
        var boXuLy = kichBan.Xuat();

        foreach (var loai in LoaiBaoCao.TatCa.Where(l => l != LoaiBaoCao.TinhTrangKho && l != LoaiBaoCao.QuaHan))
        {
            foreach (var (tu, den) in CacKhoang)
            {
                var kyVong = await OracleSqlBaoCao.DocAsync(kichBan.Moi.Db, loai, tu, den, kichBan.DongHo.UtcNow);
                var json = DocBaoCaoXuat.Json((await boXuLy.XuLyAsync(loai, "json", tu, den, Huy)).NoiDung);

                Assert.Equal(kyVong, json.Dong);
                Assert.Equal(tu, json.TuNgay);
                Assert.Equal(den, json.DenNgay);
            }
        }
    }

    [CanKetNoiTestFact]
    public async Task UC16_GiaTriCuThe_HuHongMatTanSuatViPhamVaBaoTriThanhLyDungTrenDuLieuThat()
    {
        await using var kichBan = await KichBanBaoCaoThat.TaoAsync();
        await kichBan.ChayTraAsync();
        await kichBan.ChayBienBanVaBaoTriAsync();
        kichBan.DatGioXuat();
        var boXuLy = kichBan.Xuat();

        var huHong = DocBaoCaoXuat.Json((await boXuLy.XuLyAsync(LoaiBaoCao.HuHongMat, "json", null, null, Huy)).NoiDung).Dong
            .Where(d => d[0].StartsWith("D14-TB-", StringComparison.Ordinal))
            .ToList();
        Assert.Equal(
            new[] { "D14-TB-T2", "D14-TB-T3", "D14-TB-T4", "D14-TB-T5" },
            huHong.Select(d => d[0]).OrderBy(m => m, StringComparer.Ordinal).ToArray());
        var dongMat = Assert.Single(huHong, d => d[0] == "D14-TB-T4");
        Assert.Equal("MAT", dongMat[4]);
        Assert.Equal(string.Empty, dongMat[10]);
        Assert.All(huHong, d => Assert.NotEqual(string.Empty, d[11]));

        var tanSuat = DocBaoCaoXuat.Json((await boXuLy.XuLyAsync(LoaiBaoCao.TanSuatMuon, "json", null, null, Huy)).NoiDung).Dong;
        var loaiX = Assert.Single(tanSuat, d => d[1] == "D14 Loai X");
        var loaiY = Assert.Single(tanSuat, d => d[1] == "D14 Loai Y");
        Assert.Equal(new[] { "4", "3" }, new[] { loaiX[2], loaiX[3] });
        Assert.Equal(new[] { "3", "2" }, new[] { loaiY[2], loaiY[3] });

        var viPham = DocBaoCaoXuat.Json((await boXuLy.XuLyAsync(LoaiBaoCao.ViPhamSinhVien, "json", null, null, Huy)).NoiDung).Dong;
        Assert.Equal(
            new[] { "1", "1", "1", "0", "3" },
            Assert.Single(viPham, d => d[0] == "D14-SV-A")[3..]);
        Assert.Equal(
            new[] { "0", "1", "0", "0", "1" },
            Assert.Single(viPham, d => d[0] == "D14-SV-B")[3..]);

        var baoTri = DocBaoCaoXuat.Json((await boXuLy.XuLyAsync(LoaiBaoCao.BaoTriThanhLy, "json", null, null, Huy)).NoiDung).Dong
            .Where(d => d[1].StartsWith("D14-TB-", StringComparison.Ordinal))
            .ToList();
        Assert.Equal(4, baoTri.Count(d => d[0] == "BAO_TRI"));
        var thanhLy = Assert.Single(baoTri, d => d[0] == "THANH_LY");
        Assert.Equal("D14-TB-T2", thanhLy[1]);
        Assert.Equal("2026-12-30", thanhLy[10]);

        var homThanhLy = DocBaoCaoXuat.Json(
            (await boXuLy.XuLyAsync(LoaiBaoCao.BaoTriThanhLy, "json", "2026-12-30", "2026-12-30", Huy)).NoiDung).Dong
            .Where(d => d[1].StartsWith("D14-TB-", StringComparison.Ordinal))
            .ToList();
        Assert.Equal("THANH_LY", Assert.Single(homThanhLy)[0]);

        var homTiepNhan = DocBaoCaoXuat.Json(
            (await boXuLy.XuLyAsync(LoaiBaoCao.BaoTriThanhLy, "json", "2026-12-28", "2026-12-28", Huy)).NoiDung).Dong
            .Where(d => d[1].StartsWith("D14-TB-", StringComparison.Ordinal))
            .ToList();
        Assert.Equal(
            new[] { "D14-TB-T2", "D14-TB-T3", "D14-TB-T5" },
            homTiepNhan.Select(d => d[1]).OrderBy(m => m, StringComparer.Ordinal).ToArray());
    }
}
