using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoTri.Infrastructure;
using QuanLyMuonTra.Modules.DanhMuc.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Infrastructure;
using QuanLyMuonTra.Modules.QuyDinh.Contracts;
using QuanLyMuonTra.Modules.ViPham.Infrastructure;
using static QuanLyMuonTra.IntegrationTests.MuonTra.BanGiaoTestSupport;
using static QuanLyMuonTra.IntegrationTests.MuonTra.GhiKetQuaKiemTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

public sealed class BaoCaoDuLieuThatKichBanTests
{
    [CanKetNoiTestFact]
    public async Task UC08_UC09_UC11_UC15_KichBanThat_TrangThaiCuoiDungSauTraBienBanBaoTriVaThanhLy()
    {
        await using var kichBan = await KichBanBaoCaoThat.TaoAsync();
        await kichBan.ChayTraAsync();
        await kichBan.ChayBienBanVaBaoTriAsync();
        var db = kichBan.Moi.Db;

        Assert.Equal("DA_TRA", await DocTrangThaiPhieuAsync(db, PmA));
        Assert.Equal("DA_TRA", await DocTrangThaiPhieuAsync(db, PmB));
        Assert.Equal("SAN_SANG", await DocTinhTrangThietBiAsync(db, T1));
        Assert.Equal("SAN_SANG", await DocTinhTrangThietBiAsync(db, T3));
        Assert.Equal("SAN_SANG", await DocTinhTrangThietBiAsync(db, T6));
        Assert.Equal("DA_THANH_LY", await DocTinhTrangThietBiAsync(db, T2));
        Assert.Equal("DA_BAO_MAT", await DocTinhTrangThietBiAsync(db, T4));
        Assert.Equal("DANG_BAO_TRI_SUA_CHUA", await DocTinhTrangThietBiAsync(db, T5));
        Assert.Equal("DANG_BAO_TRI_SUA_CHUA", await DocTinhTrangThietBiAsync(db, T8));
    }

    [CanKetNoiTestFact]
    public async Task UC12_UC13_ChungTuThat_ProviderThamChieuNhinThayDungChungTuCuaMuonTraViPhamVaBaoTri()
    {
        await using var kichBan = await KichBanBaoCaoThat.TaoAsync();
        await kichBan.ChayTraAsync();
        await kichBan.ChayBienBanVaBaoTriAsync();

        var cacProvider = kichBan.Moi.Lay<IEnumerable<IThamChieuDanhMucProvider>>().ToList();
        var muonTra = cacProvider.OfType<ThamChieuMuonTraProvider>().Single();
        var viPham = cacProvider.OfType<ThamChieuDanhMucViPhamProvider>().Single();
        var baoTri = cacProvider.OfType<ThamChieuBaoTriProvider>().Single();

        (string MaThietBi, bool MuonTra, bool ViPham, bool BaoTri)[] kyVong =
        [
            (T1, true, true, false),
            (T2, true, true, true),
            (T3, true, true, true),
            (T4, true, true, false),
            (T5, true, true, true),
            (T6, true, false, false),
            (T7, true, false, false),
            (T8, false, false, true),
            ("D21-TB-KHONG-CO", false, false, false)
        ];

        foreach (var (maThietBi, coMuonTra, coViPham, coBaoTri) in kyVong)
        {
            Assert.Equal(coMuonTra, await muonTra.CoThamChieuThietBiAsync(maThietBi, Ct));
            Assert.Equal(coViPham, await viPham.CoThamChieuThietBiAsync(maThietBi, Ct));
            Assert.Equal(coBaoTri, await baoTri.CoThamChieuThietBiAsync(maThietBi, Ct));
        }

        var cacKhung = kichBan.Moi.Lay<IEnumerable<IThamChieuKhungPhatProvider>>().ToList();
        var khungMuonTra = cacKhung.OfType<ThamChieuMuonTraProvider>().Single();
        var khungViPham = cacKhung.OfType<ThamChieuKhungPhatViPhamProvider>().Single();

        Assert.True(await khungMuonTra.CoThamChieuKhungAsync(Khung, Ct));
        Assert.True(await khungViPham.CoThamChieuKhungAsync(Khung, Ct));
        Assert.False(await khungMuonTra.CoThamChieuKhungAsync(Guid.NewGuid(), Ct));
        Assert.False(await khungViPham.CoThamChieuKhungAsync(Guid.NewGuid(), Ct));
    }
}
