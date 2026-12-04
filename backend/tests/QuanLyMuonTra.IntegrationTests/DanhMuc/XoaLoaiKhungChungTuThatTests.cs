using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.IntegrationTests.BaoCao;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.Modules.DanhMuc.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.MuonTra.Infrastructure;
using QuanLyMuonTra.Modules.QuyDinh.Application;
using QuanLyMuonTra.Modules.QuyDinh.Contracts;
using QuanLyMuonTra.Modules.QuyDinh.Infrastructure;
using QuanLyMuonTra.Modules.ViPham.Infrastructure;
using QuanLyMuonTra.SharedKernel;
using QuanLyMuonTra.SharedKernel.Contracts;
using static QuanLyMuonTra.IntegrationTests.MuonTra.GhiKetQuaKiemTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.DanhMuc;

public sealed class XoaLoaiKhungChungTuThatTests
{
    private const string FileD07 = "D07-V-du-lieu-thu.sql";
    private static readonly Guid NvD7 = Guid.Parse("019c0000-0000-7000-8000-0000000d7a01");
    private static readonly DateTimeOffset BayGioD7 = new(2026, 11, 18, 3, 0, 0, TimeSpan.Zero);

    private const string QuyenD7 = """
        INSERT INTO tai_khoan.nhan_vien_phong (ma_nguoi_dung, ma_phong)
        VALUES ('019c0000-0000-7000-8000-0000000d7a01', '019c0000-0000-7000-8000-0000000d7b01');
        """;

    private static async Task Nem409LichSuAsync(Func<Task> thaoTac)
    {
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac);
        Assert.Equal("DA_CO_LICH_SU_CHI_NGUNG_SU_DUNG", loi.MaLoi);
        Assert.Equal(409, loi.MaHttp);
    }

    private static async Task Nem409KhungAsync(Func<Task> thaoTac)
    {
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(thaoTac);
        Assert.Equal("KHUNG_PHAT_DA_DUNG_KHONG_XOA", loi.MaLoi);
        Assert.Equal(409, loi.MaHttp);
    }

    private static Task<int> DemLoaiAsync(DbContext db, Guid maLoai) =>
        DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.loai_thiet_bi WHERE ma_loai = {maLoai}
            """);

    private static Task<int> DemKhungAsync(DbContext db, Guid maKhung) =>
        DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM quy_dinh.khung_phat WHERE ma_khung = {maKhung}
            """);

    [CanKetNoiTestFact]
    public async Task UC12_XoaLoai_YeuCauVaDangKyChoThat_ProviderMuonTraChanSauKhiThietBiDaXoa()
    {
        var dongHo = new DongHoDoiBaoCao(BayGioD7);
        await using var moi = await MoiTruongTichHopMuonTra.TaoAsync(
            NvD7, BayGioD7, true, dichVu => dichVu.AddSingleton<IClock>(dongHo));
        await moi.NapDuLieuAsync(FileD07, QuyenD7);
        var phong = await moi.Lay<TaoPhongThietBiHandler>()
            .XuLyAsync(new PhongThietBiRequest("Phong D22 loai", "Co so D22"), Ct);
        var loai = await moi.Lay<TaoLoaiThietBiHandler>()
            .XuLyAsync(new LoaiThietBiTaoMoiRequest("Loai D22 chung tu", null, null, 30, 1000), Ct);
        await moi.Lay<TaoThietBiHandler>().XuLyAsync(
            new ThietBiTaoMoiRequest(
                "D22-TB-LOAI", loai.MaLoai, phong.MaPhong, "Thiet bi D22 loai", null, null,
                new DateOnly(2026, 1, 5), null, null, null, null, null, 1_000_000),
            Ct);
        await moi.ThucThiSqlAsync($"""
            INSERT INTO tai_khoan.nhan_vien_phong (ma_nguoi_dung, ma_phong)
            VALUES ('{NvD7}', '{phong.MaPhong}');
            """);
        var xoaLoai = moi.Lay<XoaLoaiThietBiHandler>();

        await Nem409LichSuAsync(() => xoaLoai.XuLyAsync(loai.MaLoai, Ct));

        var yeuCau = await moi.Lay<GuiYeuCauMuonHandler>().XuLyAsync(
            "D07-SV-B", phong.MaPhong, 2, [new LoaiVaSoLuongYeuCau(loai.MaLoai, 1)], Ct);
        await moi.Lay<DuyetPhieuYeuCauMuonHandler>().XuLyAsync(NvD7, yeuCau.MaYeuCau, Ct);
        var khaDung = moi.Lay<IAvailabilityService>();
        Assert.Equal(0, await khaDung.TinhKhaDungAsync(phong.MaPhong, loai.MaLoai, Ct));
        await moi.Lay<DangKyChoHandler>().XuLyAsync("D07-SV-A", phong.MaPhong, loai.MaLoai, Ct);
        dongHo.UtcNow = BayGioD7.AddDays(2);
        Assert.Equal(1, await khaDung.TinhKhaDungAsync(phong.MaPhong, loai.MaLoai, Ct));

        await moi.Lay<XoaThietBiHandler>().XuLyAsync("D22-TB-LOAI", Ct);
        await Nem409LichSuAsync(() => xoaLoai.XuLyAsync(loai.MaLoai, Ct));

        var cacProvider = moi.Lay<IEnumerable<IThamChieuDanhMucProvider>>().ToList();
        Assert.True(await cacProvider.OfType<ThamChieuMuonTraProvider>().Single().CoThamChieuLoaiAsync(loai.MaLoai, Ct));
        Assert.False(await cacProvider.OfType<ThamChieuQuyDinhProvider>().Single().CoThamChieuLoaiAsync(loai.MaLoai, Ct));
        Assert.Equal(1, await DemLoaiAsync(moi.Db, loai.MaLoai));
    }

    [CanKetNoiTestFact]
    public async Task UC12_UC13_XoaLoai_NgoaiLeQuyDinhThat_ProviderQuyDinhChanRoiChoXoaKhiGoNgoaiLe()
    {
        await using var moi = await MoiTruongTichHopMuonTra.TaoAsync(NvD7, BayGioD7, true);
        await moi.NapDuLieuAsync(FileD07, QuyenD7);
        var loai = await moi.Lay<TaoLoaiThietBiHandler>()
            .XuLyAsync(new LoaiThietBiTaoMoiRequest("Loai D22 ngoai le", null, null, 30, 1000), Ct);
        var capNhat = moi.Lay<CapNhatQuyDinhMuonHandler>();
        await capNhat.XuLyAsync(
            new CapNhatQuyDinhMuonRequest("D07-NHOM", 3, 5, [new NgoaiLeTheoLoaiRequest(loai.MaLoai, 3)]),
            Ct);
        var xoaLoai = moi.Lay<XoaLoaiThietBiHandler>();

        await Nem409LichSuAsync(() => xoaLoai.XuLyAsync(loai.MaLoai, Ct));

        var cacProvider = moi.Lay<IEnumerable<IThamChieuDanhMucProvider>>().ToList();
        Assert.True(await cacProvider.OfType<ThamChieuQuyDinhProvider>().Single().CoThamChieuLoaiAsync(loai.MaLoai, Ct));
        Assert.False(await cacProvider.OfType<ThamChieuMuonTraProvider>().Single().CoThamChieuLoaiAsync(loai.MaLoai, Ct));
        Assert.Equal(1, await DemLoaiAsync(moi.Db, loai.MaLoai));

        await capNhat.XuLyAsync(new CapNhatQuyDinhMuonRequest("D07-NHOM", 3, 5, []), Ct);
        await xoaLoai.XuLyAsync(loai.MaLoai, Ct);

        Assert.Equal(0, await DemLoaiAsync(moi.Db, loai.MaLoai));
        Assert.Equal(1, await DemAsync(moi.Db, $"""
            SELECT count(*)::integer AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE thao_tac = 'XOA' AND doi_tuong = 'danh_muc.loai_thiet_bi' AND doi_tuong_id = {loai.MaLoai.ToString()}
            """));
    }

    [CanKetNoiTestFact]
    public async Task UC13_XoaKhungPhat_ChungTuThat_ChanTheoTungNguonVaChoXoaKhungChuaDung()
    {
        await using var kichBan = await KichBanBaoCaoThat.TaoAsync();
        var moi = kichBan.Moi;
        var xoaKhung = moi.Lay<XoaKhungPhatHandler>();
        var cacProvider = moi.Lay<IEnumerable<IThamChieuKhungPhatProvider>>().ToList();
        var khungMuonTra = cacProvider.OfType<ThamChieuMuonTraProvider>().Single();
        var khungViPham = cacProvider.OfType<ThamChieuKhungPhatViPhamProvider>().Single();
        Assert.False(await khungMuonTra.CoThamChieuKhungAsync(Khung, Ct));
        Assert.False(await khungViPham.CoThamChieuKhungAsync(Khung, Ct));

        await kichBan.ChayTraAsync();

        Assert.True(await khungMuonTra.CoThamChieuKhungAsync(Khung, Ct));
        Assert.False(await khungViPham.CoThamChieuKhungAsync(Khung, Ct));
        await Nem409KhungAsync(() => xoaKhung.XuLyAsync(Khung, Ct));
        Assert.Equal(1, await DemKhungAsync(moi.Db, Khung));

        await kichBan.ChayBienBanVaBaoTriAsync();

        Assert.True(await khungMuonTra.CoThamChieuKhungAsync(Khung, Ct));
        Assert.True(await khungViPham.CoThamChieuKhungAsync(Khung, Ct));
        await Nem409KhungAsync(() => xoaKhung.XuLyAsync(Khung, Ct));
        Assert.Equal(1, await DemKhungAsync(moi.Db, Khung));

        var khungMoi = await moi.Lay<TaoKhungPhatHandler>()
            .XuLyAsync(new KhungPhatRequest("Khung D22 chua dung", 10), Ct);
        await xoaKhung.XuLyAsync(khungMoi.MaKhung, Ct);

        Assert.Equal(0, await DemKhungAsync(moi.Db, khungMoi.MaKhung));
        Assert.Equal(1, await DemKhungAsync(moi.Db, Khung));
    }
}
