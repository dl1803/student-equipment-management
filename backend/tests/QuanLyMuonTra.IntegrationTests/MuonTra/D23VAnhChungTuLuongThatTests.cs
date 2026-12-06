using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using KetQuaKiemTra = QuanLyMuonTra.Modules.MuonTra.Domain.KetQuaKiemTra;
using static QuanLyMuonTra.IntegrationTests.MuonTra.D23VAnhSupport;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class D23VAnhChungTuLuongThatTests
{
    private const string FileD09 = "D09-V-du-lieu-thu.sql";
    private const string YcGiao = "YC-261121-998001";
    private const string X1 = "D09-TB-X1";
    private const string X2 = "D09-TB-X2";
    private const string Y1 = "D09-TB-Y1";

    private const string QuyenD9 = """
        INSERT INTO tai_khoan.nhan_vien_phong (ma_nguoi_dung, ma_phong)
        VALUES ('019c0000-0000-7000-8000-0000000d9a01', '019c0000-0000-7000-8000-0000000d9b01');
        """;

    private static readonly Guid NvD9 = Guid.Parse("019c0000-0000-7000-8000-0000000d9a01");
    private static readonly Guid LoaiXD9 = Guid.Parse("019c0000-0000-7000-8000-0000000d9c01");
    private static readonly DateTimeOffset BayGioD9 = new(2026, 11, 21, 3, 0, 0, TimeSpan.Zero);
    private static readonly CancellationToken Ct = CancellationToken.None;

    private sealed record KichBan(
        string MaPhieu,
        Guid CtX1,
        Guid CtX2,
        Guid CtY1,
        Guid AnhBanDauX1,
        Guid AnhBanDauX2,
        Guid AnhBanDauY1,
        Guid AnhKhiTraY1,
        Guid AnhMoCoCu,
        Guid AnhMoCoMoi)
    {
        public IReadOnlyList<Guid> AnhChungTu => [AnhBanDauX1, AnhBanDauX2, AnhBanDauY1, AnhKhiTraY1];
    }

    private static Task<int> DemAsync(DbContext db, FormattableString cauLenh) =>
        db.Database.SqlQuery<int>(cauLenh).SingleAsync();

    private static Task<long> DocLongAsync(DbContext db, FormattableString cauLenh) =>
        db.Database.SqlQuery<long>(cauLenh).SingleAsync();

    private static Task<string> DocChuoiAsync(DbContext db, FormattableString cauLenh) =>
        db.Database.SqlQuery<string>(cauLenh).SingleAsync();

    private static async Task<KichBan> DungKichBanAsync(MoiTruongTichHopMuonTra moi)
    {
        await moi.NapDuLieuAsync(FileD09, QuyenD9);

        var anhBanDauX1 = await TaiAnhD23VAsync(moi, MaGiaiDoanAnh.BanDau);
        var anhBanDauX2 = await TaiAnhD23VAsync(moi, MaGiaiDoanAnh.BanDau);
        var anhBanDauY1 = await TaiAnhD23VAsync(moi, MaGiaiDoanAnh.BanDau);
        IReadOnlyList<ThietBiGiaoYeuCau> dsThietBi =
        [
            new ThietBiGiaoYeuCau(X1, "Tốt", [anhBanDauX1]),
            new ThietBiGiaoYeuCau(X2, "Tốt", [anhBanDauX2]),
            new ThietBiGiaoYeuCau(Y1, "Tốt", [anhBanDauY1])
        ];

        var phieu = await moi.Lay<GiaoThietBiHandler>().GiaoTheoPhieuYeuCauAsync(NvD9, YcGiao, dsThietBi, Ct);

        var anhKhiTraY1 = await TaiAnhD23VAsync(moi, MaGiaiDoanAnh.KhiTra);
        await moi.Lay<GhiKetQuaKiemTraHandler>().XuLyAsync(
            NvD9,
            phieu.MaPhieu,
            [new KetQuaKiemTraYeuCau(Y1, KetQuaKiemTra.NguyenVen, null, null, [anhKhiTraY1])],
            Ct);

        var anhMoCoCu = await TaiAnhD23VAsync(moi, MaGiaiDoanAnh.BanDau);
        var anhMoCoMoi = await TaiAnhD23VAsync(moi, MaGiaiDoanAnh.KhiTra);

        var kichBan = new KichBan(
            phieu.MaPhieu,
            phieu.DsChiTiet.Single(c => c.MaThietBi == X1).MaChiTiet,
            phieu.DsChiTiet.Single(c => c.MaThietBi == X2).MaChiTiet,
            phieu.DsChiTiet.Single(c => c.MaThietBi == Y1).MaChiTiet,
            anhBanDauX1,
            anhBanDauX2,
            anhBanDauY1,
            anhKhiTraY1,
            anhMoCoCu,
            anhMoCoMoi);

        foreach (var maAnh in kichBan.AnhChungTu)
        {
            await DatThoiDiemAnhD23VAsync(moi.Db, maAnh, BayGioD9.AddDays(-40));
        }

        await DatThoiDiemAnhD23VAsync(moi.Db, anhMoCoCu, MocRatCu);
        await DatThoiDiemAnhD23VAsync(moi.Db, anhMoCoMoi, BayGioD9.AddHours(-23));

        return kichBan;
    }

    private static async Task KiemTraGanAsync(
        DbContext db,
        Guid maAnh,
        Guid maChiTiet,
        string giaiDoan,
        string tienToKhoa)
    {
        var anh = await DocAnhD23VAsync(db, maAnh);

        Assert.Equal(MaDoiTuongAnh.ChiTietPhieuMuon, anh.DoiTuongLoai);
        Assert.Equal(maChiTiet.ToString(), anh.DoiTuongId);
        Assert.Equal(giaiDoan, anh.GiaiDoan);
        Assert.Equal("tinh-trang-anh", anh.Bucket);
        Assert.StartsWith(tienToKhoa, anh.KhoaLuuTru);
    }

    private static async Task KiemTraLienKetAnhAsync(DbContext db, KichBan kb)
    {
        await KiemTraGanAsync(db, kb.AnhBanDauX1, kb.CtX1, MaGiaiDoanAnh.BanDau, "ban-dau/");
        await KiemTraGanAsync(db, kb.AnhBanDauX2, kb.CtX2, MaGiaiDoanAnh.BanDau, "ban-dau/");
        await KiemTraGanAsync(db, kb.AnhBanDauY1, kb.CtY1, MaGiaiDoanAnh.BanDau, "ban-dau/");
        await KiemTraGanAsync(db, kb.AnhKhiTraY1, kb.CtY1, MaGiaiDoanAnh.KhiTra, "khi-tra/");
    }

    private static async Task<PhieuMuonDayDuDto> KiemTraDocPhieuAsync(
        MoiTruongTichHopMuonTra moi,
        KichBan kb)
    {
        var phieu = await moi.Lay<ChiTietPhieuMuonQuayHandler>().XuLyAsync(NvD9, kb.MaPhieu, Ct);
        var x1 = phieu.DsChiTiet.Single(c => c.MaThietBi == X1);
        var x2 = phieu.DsChiTiet.Single(c => c.MaThietBi == X2);
        var y1 = phieu.DsChiTiet.Single(c => c.MaThietBi == Y1);

        Assert.Equal(kb.AnhBanDauX1, Assert.Single(x1.DsAnhBanDau).MaAnh);
        Assert.Empty(x1.DsAnhKhiTra);
        Assert.Equal(kb.AnhBanDauX2, Assert.Single(x2.DsAnhBanDau).MaAnh);
        Assert.Empty(x2.DsAnhKhiTra);
        Assert.Equal(kb.AnhBanDauY1, Assert.Single(y1.DsAnhBanDau).MaAnh);
        Assert.Equal(kb.AnhKhiTraY1, Assert.Single(y1.DsAnhKhiTra).MaAnh);

        return phieu;
    }

    private static async Task KiemTraJ9Async(MoiTruongTichHopMuonTra moi, KichBan kb)
    {
        var khoa = new Dictionary<Guid, DongAnhD23V>();
        foreach (var maAnh in kb.AnhChungTu.Append(kb.AnhMoCoCu).Append(kb.AnhMoCoMoi))
        {
            khoa[maAnh] = await DocAnhD23VAsync(moi.Db, maAnh);
        }

        bool DaXoaKhoiStorage(Guid maAnh) =>
            moi.LuuTru.DaXoa.Contains((khoa[maAnh].Bucket, khoa[maAnh].KhoaLuuTru));

        var soDaDon = await ChayJ9D23VAsync(moi);

        Assert.True(soDaDon >= 1);
        Assert.True(DaXoaKhoiStorage(kb.AnhMoCoCu));
        Assert.False(await TonTaiAnhD23VAsync(moi.Db, kb.AnhMoCoCu));

        foreach (var maAnh in kb.AnhChungTu.Append(kb.AnhMoCoMoi))
        {
            Assert.False(DaXoaKhoiStorage(maAnh));
            Assert.True(await TonTaiAnhD23VAsync(moi.Db, maAnh));
        }
    }

    private static Task<string> ChupChungTuAsync(DbContext db, string maPhieu) =>
        DocChuoiAsync(db, $"""
            SELECT coalesce(string_agg(
                c.ma_thiet_bi || ':' || c.phi_tre_moi_ngay::text || ':' || c.tinh_trang_ban_dau || ':' || coalesce(c.ket_qua_kiem_tra, '-'),
                '|' ORDER BY c.ma_thiet_bi), '') AS "Value"
            FROM muon_tra.chi_tiet_phieu_muon c
            WHERE c.ma_phieu = {maPhieu}
            """);

    private static Task<string> ChupAnhGanAsync(DbContext db) =>
        DocChuoiAsync(db, $"""
            SELECT coalesce(string_agg(
                a.ma_anh::text || ':' || a.doi_tuong_loai || ':' || a.doi_tuong_id || ':' || a.giai_doan,
                '|' ORDER BY a.ma_anh), '') AS "Value"
            FROM luu_tru.anh_tai_len a
            WHERE a.nguoi_tai_len = {NvD9} AND a.doi_tuong_loai IS NOT NULL
            """);

    [CanKetNoiTestFact]
    public async Task NFR07_GiaoRoiTra_AnhChungTuGanDungChiTietVaJ9ChiDonAnhMoCoQuaHan()
    {
        await using var moi = await MoiTruongTichHopMuonTra.TaoAsync(NvD9, BayGioD9, true);
        var soMatDichTruoc = await DemAnhMatDichD23VAsync(moi.Db, NvD9);
        var kb = await DungKichBanAsync(moi);

        await KiemTraLienKetAnhAsync(moi.Db, kb);
        await KiemTraDocPhieuAsync(moi, kb);
        var anhTruoc = await ChupAnhGanAsync(moi.Db);

        await KiemTraJ9Async(moi, kb);

        Assert.Equal(anhTruoc, await ChupAnhGanAsync(moi.Db));
        await KiemTraLienKetAnhAsync(moi.Db, kb);
        await KiemTraDocPhieuAsync(moi, kb);
        Assert.Equal(soMatDichTruoc, await DemAnhMatDichD23VAsync(moi.Db, NvD9));
    }

    [CanKetNoiTestFact]
    public async Task NFR07_BR18_XoaNgungThietBiDaCoPhieuRoiDoiGiaTriPhiVaNgungLoai_AnhVaLichSuPhieuKhongDoi()
    {
        await using var moi = await MoiTruongTichHopMuonTra.TaoAsync(NvD9, BayGioD9, true);
        var soMatDichTruoc = await DemAnhMatDichD23VAsync(moi.Db, NvD9);
        var kb = await DungKichBanAsync(moi);
        var chungTuTruoc = await ChupChungTuAsync(moi.Db, kb.MaPhieu);
        var anhTruoc = await ChupAnhGanAsync(moi.Db);

        var loiXoaY1 = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => moi.Lay<XoaThietBiHandler>().XuLyAsync(Y1, Ct));
        var loiXoaX1 = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => moi.Lay<XoaThietBiHandler>().XuLyAsync(X1, Ct));
        Assert.Equal("DA_CO_LICH_SU_CHI_NGUNG_SU_DUNG", loiXoaY1.MaLoi);
        Assert.Equal("DA_CO_LICH_SU_CHI_NGUNG_SU_DUNG", loiXoaX1.MaLoi);
        Assert.Equal(3, await DemAsync(moi.Db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi IN ({X1}, {X2}, {Y1})
            """));

        Assert.True((await moi.Lay<NgungSuDungThietBiHandler>().XuLyAsync(Y1, Ct)).NgungSuDung);
        Assert.True((await moi.Lay<NgungSuDungThietBiHandler>().XuLyAsync(X1, Ct)).NgungSuDung);
        await moi.Lay<CapNhatGiaTriThietBiHandler>().XuLyAsync(X1, new GiaTriThietBiRequest(12_000_000), Ct);
        await moi.Lay<CapNhatPhiTreHandler>().XuLyAsync(LoaiXD9, new PhiTreRequest(70_000), Ct);
        await moi.Lay<NgungSuDungLoaiThietBiHandler>().XuLyAsync(LoaiXD9, Ct);

        Assert.Equal("SAN_SANG", await DocChuoiAsync(moi.Db, $"""
            SELECT tinh_trang AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {Y1}
            """));
        Assert.Equal("DANG_DUOC_MUON", await DocChuoiAsync(moi.Db, $"""
            SELECT tinh_trang AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {X1}
            """));
        Assert.Equal(2, await DemAsync(moi.Db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = {X1}
            """));
        Assert.Equal(70_000L, await DocLongAsync(moi.Db, $"""
            SELECT phi_tre_moi_ngay::bigint AS "Value" FROM danh_muc.loai_thiet_bi WHERE ma_loai = {LoaiXD9}
            """));
        Assert.Equal(50_000L, await DocLongAsync(moi.Db, $"""
            SELECT phi_tre_moi_ngay::bigint AS "Value" FROM muon_tra.chi_tiet_phieu_muon
            WHERE ma_phieu = {kb.MaPhieu} AND ma_thiet_bi = {X1}
            """));
        Assert.Equal(1, await DemAsync(moi.Db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.loai_thiet_bi WHERE ma_loai = {LoaiXD9} AND ngung_su_dung
            """));

        Assert.Equal(chungTuTruoc, await ChupChungTuAsync(moi.Db, kb.MaPhieu));
        Assert.Equal(anhTruoc, await ChupAnhGanAsync(moi.Db));
        var phieu = await KiemTraDocPhieuAsync(moi, kb);
        var chiTietX1 = phieu.DsChiTiet.Single(c => c.MaThietBi == X1);
        Assert.Equal(50_000L, chiTietX1.PhiTreMoiNgay);
        Assert.Equal("D09 Loai X", chiTietX1.TenLoai);

        await KiemTraJ9Async(moi, kb);

        await KiemTraLienKetAnhAsync(moi.Db, kb);
        await KiemTraDocPhieuAsync(moi, kb);
        Assert.Equal(soMatDichTruoc, await DemAnhMatDichD23VAsync(moi.Db, NvD9));
    }
}
