using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.IntegrationTests.BaoCao;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoTri.Application;
using QuanLyMuonTra.Modules.BaoTri.Infrastructure;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.Modules.DanhMuc.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Infrastructure;
using QuanLyMuonTra.Modules.ViPham.Infrastructure;
using QuanLyMuonTra.SharedKernel;
using QuanLyMuonTra.SharedKernel.Contracts;
using static QuanLyMuonTra.IntegrationTests.MuonTra.BanGiaoTestSupport;
using static QuanLyMuonTra.IntegrationTests.MuonTra.GhiKetQuaKiemTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.DanhMuc;

public sealed class XoaThietBiChungTuThatTests
{
    private const string MaThietBiThanhLy = "D22-TB-TL";
    private const string MaThietBiSach = "D22-TB-SACH";
    private static readonly Guid LoaiX = Guid.Parse("019c0000-0000-7000-8000-0000000d14c1");
    private static readonly Guid MaQuanTri = Guid.Parse("019c0000-0000-7000-8000-0000000d21a1");

    private static ThietBiTaoMoiRequest ThietBiMoi(string ma) =>
        new(ma, LoaiX, P1, $"Thiet bi {ma}", null, null, new DateOnly(2026, 1, 5), null, null, null, null, null, 1_000_000);

    private static async Task<KichBanBaoCaoThat> TaoKichBanDayDuAsync()
    {
        var kichBan = await KichBanBaoCaoThat.TaoAsync();
        try
        {
            await kichBan.ChayTraAsync();
            await kichBan.ChayBienBanVaBaoTriAsync();
            await HoanThanhBaoTriT8Async(kichBan);
            return kichBan;
        }
        catch
        {
            await kichBan.DisposeAsync();
            throw;
        }
    }

    private static async Task HoanThanhBaoTriT8Async(KichBanBaoCaoThat kichBan)
    {
        var maBaoTri = await kichBan.Moi.Db.Database.SqlQuery<Guid>($"""
            SELECT ma_bao_tri AS "Value" FROM bao_tri.bao_tri_sua_chua WHERE ma_thiet_bi = {T8}
            """).SingleAsync();
        kichBan.DatGioXuat();
        await kichBan.Moi.Lay<HoanThanhBaoTriHandler>().XuLyAsync(
            Nv1,
            maBaoTri,
            new HoanThanhBaoTriRequest("Bao tri dinh ky xong", "DUA_VE_SAN_SANG", KichBanBaoCaoThat.NgayXuat),
            Ct);
    }

    private static Task<string> DauVetThietBiAsync(DbContext db, string ma) =>
        db.Database.SqlQuery<string>($"""
            SELECT md5(
                coalesce((SELECT t::text FROM danh_muc.thiet_bi t WHERE t.ma_thiet_bi = {ma}), '') ||
                coalesce((SELECT string_agg(g::text, '|' ORDER BY g.ma_lich_su) FROM danh_muc.lich_su_gia_tri g WHERE g.ma_thiet_bi = {ma}), '')) AS "Value"
            """).SingleAsync();

    private static XoaThietBiHandler TaoHandlerMotProvider(MoiTruongTichHopMuonTra moi, IThamChieuDanhMucProvider provider) =>
        new(
            moi.Lay<DbContext>(),
            moi.Lay<IAdvisoryLockService>(),
            [provider],
            moi.Lay<IAnhService>(),
            moi.Lay<IAvailabilityService>());

    private static async Task Nem409LichSuAsync(Func<Task> thaoTac)
    {
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac);
        Assert.Equal("DA_CO_LICH_SU_CHI_NGUNG_SU_DUNG", loi.MaLoi);
        Assert.Equal(409, loi.MaHttp);
    }

    [CanKetNoiTestFact]
    public async Task UC12_XoaThietBi_ChungTuThatCuaBonNhom_HandlerRuntimeChan409VaGiuNguyenDuLieu()
    {
        await using var kichBan = await TaoKichBanDayDuAsync();
        var db = kichBan.Moi.Db;
        var xoa = kichBan.Moi.Lay<XoaThietBiHandler>();

        foreach (var ma in new[] { T1, T3, T6, T7, T8 })
        {
            Assert.Equal("SAN_SANG", await DocTinhTrangThietBiAsync(db, ma));
            var truoc = await DauVetThietBiAsync(db, ma);

            await Nem409LichSuAsync(() => xoa.XuLyAsync(ma, Ct));

            Assert.Equal(truoc, await DauVetThietBiAsync(db, ma));
        }

        foreach (var ma in new[] { T2, T4, T5 })
        {
            Assert.NotEqual("SAN_SANG", await DocTinhTrangThietBiAsync(db, ma));

            await Nem409LichSuAsync(() => xoa.XuLyAsync(ma, Ct));
        }
    }

    [CanKetNoiTestFact]
    public async Task UC12_XoaThietBi_MoiProviderThatDonLe_TuChanDungNhomChungTuCuaMinh()
    {
        await using var kichBan = await TaoKichBanDayDuAsync();
        var moi = kichBan.Moi;
        var db = moi.Db;
        await moi.Lay<TaoThietBiHandler>().XuLyAsync(ThietBiMoi(MaThietBiThanhLy), Ct);
        await moi.Lay<LapQuyetDinhThanhLyHandler>().XuLyAsync(
            MaQuanTri,
            new LapQuyetDinhThanhLyRequest(new DateOnly(2027, 1, 5), [MaThietBiThanhLy]),
            Ct);
        var cacProvider = moi.Lay<IEnumerable<IThamChieuDanhMucProvider>>().ToList();
        var muonTra = cacProvider.OfType<ThamChieuMuonTraProvider>().Single();
        var viPham = cacProvider.OfType<ThamChieuDanhMucViPhamProvider>().Single();
        var baoTri = cacProvider.OfType<ThamChieuBaoTriProvider>().Single();

        (IThamChieuDanhMucProvider Provider, string MaThietBi)[] cacCa =
        [
            (muonTra, T6),
            (viPham, T1),
            (baoTri, T8),
            (baoTri, MaThietBiThanhLy)
        ];

        foreach (var (provider, ma) in cacCa)
        {
            Assert.True(await provider.CoThamChieuThietBiAsync(ma, Ct));
            var truoc = await DauVetThietBiAsync(db, ma);
            var handler = TaoHandlerMotProvider(moi, provider);

            await Nem409LichSuAsync(() => handler.XuLyAsync(ma, Ct));

            Assert.Equal(truoc, await DauVetThietBiAsync(db, ma));
        }

        Assert.Equal("DA_THANH_LY", await DocTinhTrangThietBiAsync(db, MaThietBiThanhLy));
        Assert.False(await muonTra.CoThamChieuThietBiAsync(MaThietBiThanhLy, Ct));
        Assert.False(await viPham.CoThamChieuThietBiAsync(MaThietBiThanhLy, Ct));
    }

    [CanKetNoiTestFact]
    public async Task UC12_XoaThietBi_ChuaCoLichSu_RuntimeThatXoaDuocKemGiaTriVaGhiNhatKy()
    {
        await using var kichBan = await TaoKichBanDayDuAsync();
        var moi = kichBan.Moi;
        var db = moi.Db;
        await moi.Lay<TaoThietBiHandler>().XuLyAsync(ThietBiMoi(MaThietBiSach), Ct);
        var soNhatKyTruoc = await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE thao_tac = 'XOA' AND doi_tuong = 'danh_muc.thiet_bi' AND doi_tuong_id = {MaThietBiSach}
            """);

        await moi.Lay<XoaThietBiHandler>().XuLyAsync(MaThietBiSach, Ct);

        Assert.Equal(0, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {MaThietBiSach}
            """));
        Assert.Equal(0, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = {MaThietBiSach}
            """));
        Assert.Equal(soNhatKyTruoc + 1, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE thao_tac = 'XOA' AND doi_tuong = 'danh_muc.thiet_bi' AND doi_tuong_id = {MaThietBiSach}
            """));
        Assert.Equal(1, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {T6}
            """));
    }
}
