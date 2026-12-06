using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.DanhMuc.D23NKichBanAnh;
using static QuanLyMuonTra.IntegrationTests.MuonTra.BanGiaoTestSupport;
using static QuanLyMuonTra.IntegrationTests.MuonTra.GhiKetQuaKiemTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.DanhMuc;

public sealed class D23NAnhJ9ChungTuThatTests
{
    [CanKetNoiTestFact]
    public async Task NFR07_J9_KichBanThat_ChiDonAnhMoCoQuaHanVaGiuAnhChungTuVaAnhThietBiDangGan()
    {
        await using var kichBan = await TaoKichBanAsync();
        var moi = kichBan.Moi;
        var db = moi.Db;
        var hienTai = kichBan.DongHo.UtcNow;
        var mocRatCu = new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var soMatDichTruoc = await DemAnhMatDichAsync(db);

        var anhBanDau = await GanAnhChungTuAsync(kichBan, T1, MaGiaiDoanAnh.BanDau);
        var anhKhiTra = await GanAnhChungTuAsync(kichBan, T2, MaGiaiDoanAnh.KhiTra);
        var anhThietBiNgung = await TaiAnhAsync(kichBan, MaGiaiDoanAnh.ThietBi);
        await moi.Lay<TaoThietBiHandler>().XuLyAsync(ThietBiMoi(TbAnhNgung, anhThietBiNgung), Ct);
        var anhThietBiXoa = await TaiAnhAsync(kichBan, MaGiaiDoanAnh.ThietBi);
        await moi.Lay<TaoThietBiHandler>().XuLyAsync(ThietBiMoi(TbAnhXoa, anhThietBiXoa), Ct);
        var anhMoCoCu = await TaiAnhAsync(kichBan, MaGiaiDoanAnh.BanDau);
        var anhMoCoMoi = await TaiAnhAsync(kichBan, MaGiaiDoanAnh.KhiTra);

        await moi.Lay<NgungSuDungThietBiHandler>().XuLyAsync(TbAnhNgung, Ct);
        await moi.Lay<XoaThietBiHandler>().XuLyAsync(TbAnhXoa, Ct);

        var ganXoa = await DocGanAsync(db, anhThietBiXoa);
        Assert.Null(ganXoa.DoiTuongLoai);
        Assert.Null(ganXoa.DoiTuongId);
        Assert.Null(ganXoa.GiaiDoan);
        Assert.Equal(0, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {TbAnhXoa}
            """));
        Assert.Equal(1, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {TbAnhNgung} AND ngung_su_dung
            """));

        foreach (var maAnh in new[] { anhBanDau, anhKhiTra, anhThietBiNgung })
        {
            await DatThoiDiemAnhAsync(db, maAnh, hienTai.AddDays(-40));
        }

        await DatThoiDiemAnhAsync(db, anhThietBiXoa, mocRatCu);
        await DatThoiDiemAnhAsync(db, anhMoCoCu, mocRatCu);
        await DatThoiDiemAnhAsync(db, anhMoCoMoi, hienTai.AddHours(-23));

        var khoa = new Dictionary<Guid, DongAnhKhoaLuuTru>();
        foreach (var maAnh in new[] { anhBanDau, anhKhiTra, anhThietBiNgung, anhThietBiXoa, anhMoCoCu, anhMoCoMoi })
        {
            khoa[maAnh] = await LayKhoaAnhAsync(db, maAnh);
        }

        bool DaXoaKhoiStorage(Guid maAnh) =>
            moi.LuuTru.DaXoa.Contains((khoa[maAnh].Bucket, khoa[maAnh].KhoaLuuTru));

        var soDaDon = await ChayJ9Async(kichBan);

        Assert.True(soDaDon >= 2);
        Assert.True(DaXoaKhoiStorage(anhMoCoCu));
        Assert.True(DaXoaKhoiStorage(anhThietBiXoa));
        Assert.False(await TonTaiAnhAsync(db, anhMoCoCu));
        Assert.False(await TonTaiAnhAsync(db, anhThietBiXoa));

        foreach (var maAnh in new[] { anhMoCoMoi, anhBanDau, anhKhiTra, anhThietBiNgung })
        {
            Assert.False(DaXoaKhoiStorage(maAnh));
            Assert.True(await TonTaiAnhAsync(db, maAnh));
        }

        var ganBanDau = await DocGanAsync(db, anhBanDau);
        Assert.Equal("CHI_TIET_PHIEU_MUON", ganBanDau.DoiTuongLoai);
        Assert.Equal((await DocMaChiTietAsync(db, T1)).ToString(), ganBanDau.DoiTuongId);
        Assert.Equal("BAN_DAU", ganBanDau.GiaiDoan);

        var ganKhiTra = await DocGanAsync(db, anhKhiTra);
        Assert.Equal("CHI_TIET_PHIEU_MUON", ganKhiTra.DoiTuongLoai);
        Assert.Equal((await DocMaChiTietAsync(db, T2)).ToString(), ganKhiTra.DoiTuongId);
        Assert.Equal("KHI_TRA", ganKhiTra.GiaiDoan);

        var ganThietBi = await DocGanAsync(db, anhThietBiNgung);
        Assert.Equal("THIET_BI", ganThietBi.DoiTuongLoai);
        Assert.Equal(TbAnhNgung, ganThietBi.DoiTuongId);
        Assert.Equal("THIET_BI", ganThietBi.GiaiDoan);

        Assert.Equal(soMatDichTruoc, await DemAnhMatDichAsync(db));
    }
}
