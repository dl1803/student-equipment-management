using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoTri.Application;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using QuanLyMuonTra.SharedKernel.Contracts;

namespace QuanLyMuonTra.IntegrationTests.DanhMuc;

public sealed class GiuChoGiamKhaDungThatTests
{
    private const string FileD07 = "D07-V-du-lieu-thu.sql";
    private const string YcSuatCuoiY = "YC-261118-997003";
    private const string ThietBiY = "D07-TB-04";
    private static readonly Guid NvD7 = Guid.Parse("019c0000-0000-7000-8000-0000000d7a01");
    private static readonly Guid P1D7 = Guid.Parse("019c0000-0000-7000-8000-0000000d7b01");
    private static readonly Guid LoaiY = Guid.Parse("019c0000-0000-7000-8000-0000000d7c02");
    private static readonly Guid LoaiX = Guid.Parse("019c0000-0000-7000-8000-0000000d7c01");
    private static readonly Guid LoaiZ = Guid.Parse("019c0000-0000-7000-8000-0000000d7c03");
    private static readonly DateTimeOffset BayGio = new(2026, 11, 18, 3, 0, 0, TimeSpan.Zero);
    private static readonly CancellationToken Ct = CancellationToken.None;

    private const string QuyenD7 = """
        INSERT INTO tai_khoan.nhan_vien_phong (ma_nguoi_dung, ma_phong)
        VALUES ('019c0000-0000-7000-8000-0000000d7a01', '019c0000-0000-7000-8000-0000000d7b01');
        """;

    private static async Task<MoiTruongTichHopMuonTra> TaoMoiTruongCoGiuChoAsync()
    {
        var moi = await MoiTruongTichHopMuonTra.TaoAsync(NvD7, BayGio, true);
        try
        {
            await moi.NapDuLieuAsync(FileD07, QuyenD7);
            await moi.Lay<DuyetPhieuYeuCauMuonHandler>().XuLyAsync(NvD7, YcSuatCuoiY, Ct);
            Assert.Equal(0, await moi.Lay<IAvailabilityService>().TinhKhaDungAsync(P1D7, LoaiY, Ct));
            return moi;
        }
        catch
        {
            await moi.DisposeAsync();
            throw;
        }
    }

    private static Task<string> DauVetAsync(DbContext db) =>
        db.Database.SqlQuery<string>($"""
            SELECT md5(
                coalesce((SELECT t::text FROM danh_muc.thiet_bi t WHERE t.ma_thiet_bi = {ThietBiY}), '') ||
                (SELECT count(*) FROM bao_tri.bao_tri_sua_chua WHERE ma_thiet_bi = {ThietBiY})::text ||
                (SELECT count(*) FROM bao_tri.chi_tiet_thanh_ly WHERE ma_thiet_bi = {ThietBiY})::text ||
                (SELECT count(*) FROM nhat_ky.nhat_ky_he_thong WHERE doi_tuong_id = {ThietBiY})::text) AS "Value"
            """).SingleAsync();

    private static ThietBiCapNhatRequest YeuCauSua(Guid maLoai, Guid maPhong, string ten) =>
        new(maLoai, maPhong, ten, null, null, new DateOnly(2026, 1, 1), null, null, null, null, null);

    private static Task<Guid> DocLoaiAsync(DbContext db, string ma) =>
        db.Database.SqlQuery<Guid>($"""
            SELECT ma_loai AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {ma}
            """).SingleAsync();

    private static async Task Nem409KhaDungAsync(Func<Task> thaoTac)
    {
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac);
        Assert.Equal("SO_LUONG_KHA_DUNG_THAY_DOI", loi.MaLoi);
        Assert.Equal(409, loi.MaHttp);
    }

    [CanKetNoiTestFact]
    public async Task UC12_UC11_UC15_GiuChoThat_NgungXoaBaoTriThanhLy_Nem409VaGiuNguyenThietBi()
    {
        await using var moi = await TaoMoiTruongCoGiuChoAsync();
        var db = moi.Db;
        var truoc = await DauVetAsync(db);

        await Nem409KhaDungAsync(() => moi.Lay<NgungSuDungThietBiHandler>().XuLyAsync(ThietBiY, Ct));
        await Nem409KhaDungAsync(() => moi.Lay<XoaThietBiHandler>().XuLyAsync(ThietBiY, Ct));
        await Nem409KhaDungAsync(() => moi.Lay<LapBaoTriHandler>()
            .XuLyAsync(NvD7, new LapBaoTriRequest(ThietBiY, "BAO_TRI_DINH_KY"), Ct));
        await Nem409KhaDungAsync(() => moi.Lay<LapQuyetDinhThanhLyHandler>().XuLyAsync(
            Guid.Empty,
            new LapQuyetDinhThanhLyRequest(new DateOnly(2026, 11, 18), [ThietBiY]),
            Ct));

        Assert.Equal(truoc, await DauVetAsync(db));
        Assert.Equal(0, await moi.Lay<IAvailabilityService>().TinhKhaDungAsync(P1D7, LoaiY, Ct));
    }

    [CanKetNoiTestFact]
    public async Task UC12_SuaThietBi_DoiLoaiKhiKhaDungBangKhong_Nem409VaGiuNguyenCap()
    {
        await using var moi = await TaoMoiTruongCoGiuChoAsync();

        await Nem409KhaDungAsync(() => moi.Lay<SuaThietBiHandler>()
            .XuLyAsync(ThietBiY, YeuCauSua(LoaiZ, P1D7, "D07 TB 04 doi loai"), Ct));

        Assert.Equal(LoaiY, await DocLoaiAsync(moi.Db, ThietBiY));
        Assert.Equal(0, await moi.Lay<IAvailabilityService>().TinhKhaDungAsync(P1D7, LoaiY, Ct));
    }

    [CanKetNoiTestFact]
    public async Task UC12_SuaThietBi_ChiDoiTenKhiKhaDungBangKhong_VanChoPhep()
    {
        await using var moi = await TaoMoiTruongCoGiuChoAsync();

        var ketQua = await moi.Lay<SuaThietBiHandler>()
            .XuLyAsync(ThietBiY, YeuCauSua(LoaiY, P1D7, "D07 TB 04 doi ten"), Ct);

        Assert.Equal("D07 TB 04 doi ten", ketQua.TenThietBi);
        Assert.Equal(LoaiY, await DocLoaiAsync(moi.Db, ThietBiY));
    }

    [CanKetNoiTestFact]
    public async Task UC12_SuaThietBi_DoiLoaiKhiKhaDungConLai_VanChoPhep()
    {
        await using var moi = await TaoMoiTruongCoGiuChoAsync();
        var khaDung = moi.Lay<IAvailabilityService>();
        Assert.Equal(1, await khaDung.TinhKhaDungAsync(P1D7, LoaiZ, Ct));

        await moi.Lay<SuaThietBiHandler>().XuLyAsync("D07-TB-05", YeuCauSua(LoaiX, P1D7, "D07 TB 05 doi loai"), Ct);

        Assert.Equal(LoaiX, await DocLoaiAsync(moi.Db, "D07-TB-05"));
        Assert.Equal(0, await khaDung.TinhKhaDungAsync(P1D7, LoaiZ, Ct));
    }
}
