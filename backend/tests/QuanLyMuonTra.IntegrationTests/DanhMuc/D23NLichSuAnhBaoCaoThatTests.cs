using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.DanhMuc.D23NKichBanAnh;
using static QuanLyMuonTra.IntegrationTests.MuonTra.BanGiaoTestSupport;
using static QuanLyMuonTra.IntegrationTests.MuonTra.GhiKetQuaKiemTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.DanhMuc;

public sealed class D23NLichSuAnhBaoCaoThatTests
{
    [CanKetNoiTestFact]
    public async Task NFR07_UC12_UC13_DoiGiaTriPhiVaNgungSuDung_LichSuAnhChungTuVaSauBaoCaoKhongDoi()
    {
        await using var kichBan = await TaoKichBanAsync();
        var moi = kichBan.Moi;
        var db = moi.Db;

        await GanAnhChungTuAsync(kichBan, T1, MaGiaiDoanAnh.BanDau);
        await GanAnhChungTuAsync(kichBan, T2, MaGiaiDoanAnh.KhiTra);
        var anhThietBi = await TaiAnhAsync(kichBan, MaGiaiDoanAnh.ThietBi);
        await moi.Lay<TaoThietBiHandler>().XuLyAsync(ThietBiMoi(TbAnhNgung, anhThietBi), Ct);

        var chungTuTruoc = await ChupChungTuAsync(db);
        var anhTruoc = await ChupAnhGanAsync(db);
        var baoCaoTruoc = await ChupBaoCaoAsync(kichBan);
        var soMatDichTruoc = await DemAnhMatDichAsync(db);
        Assert.Equal(1, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = {T1}
            """));

        await moi.Lay<CapNhatGiaTriThietBiHandler>().XuLyAsync(T1, new GiaTriThietBiRequest(12_000_000), Ct);
        await moi.Lay<CapNhatPhiTreHandler>().XuLyAsync(LoaiX, new PhiTreRequest(70_000), Ct);

        foreach (var ma in new[] { T1, T2, T3, T8 })
        {
            var tinhTrangTruoc = await DocTinhTrangThietBiAsync(db, ma);

            var ketQua = await moi.Lay<NgungSuDungThietBiHandler>().XuLyAsync(ma, Ct);

            Assert.True(ketQua.NgungSuDung);
            Assert.Equal(tinhTrangTruoc, await DocTinhTrangThietBiAsync(db, ma));
            Assert.Equal(1, await DemAsync(db, $"""
                SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {ma} AND ngung_su_dung
                """));
        }

        await moi.Lay<NgungSuDungLoaiThietBiHandler>().XuLyAsync(LoaiX, Ct);

        Assert.Equal(2, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = {T1}
            """));
        Assert.Equal(1, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = {T1} AND gia_tri = 10000000
            """));
        Assert.Equal(1, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = {T1} AND gia_tri = 12000000
            """));
        Assert.Equal(70_000L, await DocLongAsync(db, $"""
            SELECT phi_tre_moi_ngay::bigint AS "Value" FROM danh_muc.loai_thiet_bi WHERE ma_loai = {LoaiX}
            """));
        Assert.Equal(50_000L, await DocLongAsync(db, $"""
            SELECT phi_tre_moi_ngay::bigint AS "Value" FROM muon_tra.chi_tiet_phieu_muon WHERE ma_thiet_bi = {T1}
            """));
        Assert.Equal(1, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.loai_thiet_bi WHERE ma_loai = {LoaiX} AND ngung_su_dung
            """));

        Assert.Equal(chungTuTruoc, await ChupChungTuAsync(db));
        Assert.Equal(anhTruoc, await ChupAnhGanAsync(db));
        Assert.Equal(baoCaoTruoc, await ChupBaoCaoAsync(kichBan));
        Assert.Equal(soMatDichTruoc, await DemAnhMatDichAsync(db));
    }
}
