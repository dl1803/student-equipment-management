using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using DeXuatBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.DeXuatBienBanHandler;
using KhoanLapBienBanYeuCau = QuanLyMuonTra.Modules.ViPham.Application.KhoanLapBienBanYeuCau;
using LapBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.LapBienBanHandler;
using LapBienBanLenh = QuanLyMuonTra.Modules.ViPham.Application.LapBienBanLenh;
using static QuanLyMuonTra.IntegrationTests.MuonTra.BanGiaoTestSupport;
using static QuanLyMuonTra.IntegrationTests.MuonTra.GhiKetQuaKiemTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class D23VLichSuPhiTests
{
    private static readonly Guid LoaiX = Guid.Parse("019c0000-0000-7000-8000-0000000d14c1");
    private static readonly Guid LoaiY = Guid.Parse("019c0000-0000-7000-8000-0000000d14c2");
    private static readonly DateTimeOffset SauHanBaNgay = new(2026, 11, 29, 3, 0, 0, TimeSpan.Zero);

    private sealed class DongHoDoi(DateTimeOffset batDau) : IClock
    {
        public DateTimeOffset UtcNow { get; set; } = batDau;
    }

    private static LapBienBanLenh Lenh(string maPhieu, params KhoanLapBienBanYeuCau[] dsKhoan) =>
        new(maPhieu, dsKhoan);

    private static KhoanLapBienBanYeuCau Khoan(string maThietBi, string loaiViPham, Guid? maKhungPhat = null) =>
        new(maThietBi, loaiViPham, maKhungPhat);

    private static Task<long> DocLongAsync(DbContext db, FormattableString cauLenh) =>
        db.Database.SqlQuery<long>(cauLenh).SingleAsync();

    [CanKetNoiTestFact]
    public async Task NFR07_BR58_DoiPhiGiaTriVaNgungLoai_BoTinhPhiDungPhiDaLuuVaGiaTriHienHanh_BienBanDaLapKhongDoi()
    {
        var dongHo = new DongHoDoi(SauHanBaNgay);
        await using var moi = await MoiTruongTichHopMuonTra.TaoAsync(
            Nv1, dongHo.UtcNow, true, dichVu => dichVu.AddSingleton<IClock>(dongHo));
        await moi.NapDuLieuAsync(FileDuLieu, QuyenP1P2);
        var db = moi.Db;
        await moi.ThucThiSqlAsync("""
            UPDATE danh_muc.lich_su_gia_tri
            SET ngay_cap_nhat = TIMESTAMPTZ '2026-01-02 00:00:00+00'
            WHERE ma_thiet_bi LIKE 'D14-TB-%';
            """);

        await moi.Lay<CapNhatPhiTreHandler>().XuLyAsync(LoaiX, new PhiTreRequest(70_000), Ct);
        await moi.Lay<CapNhatGiaTriThietBiHandler>().XuLyAsync(T5, new GiaTriThietBiRequest(12_000_000), Ct);
        await moi.Lay<CapNhatGiaTriThietBiHandler>().XuLyAsync(T6, new GiaTriThietBiRequest(60_000), Ct);
        await moi.Lay<NgungSuDungLoaiThietBiHandler>().XuLyAsync(LoaiX, Ct);

        var phieuDaTra = await moi.Lay<GhiKetQuaKiemTraHandler>()
            .XuLyAsync(Nv1, PmB, [NguyenVen(T5), NguyenVen(T6)], Ct);

        Assert.Equal("DA_TRA", phieuDaTra.TrangThai);
        Assert.Equal(50_000L, phieuDaTra.DsChiTiet.Single(c => c.MaThietBi == T5).PhiTreMoiNgay);
        Assert.Equal(30_000L, phieuDaTra.DsChiTiet.Single(c => c.MaThietBi == T6).PhiTreMoiNgay);

        var deXuat = await moi.Lay<DeXuatBienBanHandler>().XuLyAsync(Nv1, PmB, Ct);

        Assert.Collection(
            deXuat.DsKhoan,
            khoan =>
            {
                Assert.Equal(T5, khoan.MaThietBi);
                Assert.Equal(3, khoan.SoNgayTre);
                Assert.Equal(150_000L, khoan.SoTien);
            },
            khoan =>
            {
                Assert.Equal(T6, khoan.MaThietBi);
                Assert.Equal(3, khoan.SoNgayTre);
                Assert.Equal(60_000L, khoan.SoTien);
            });
        Assert.Equal(210_000L, deXuat.TongTien);

        var bienBan = await moi.Lay<LapBienBanHandler>()
            .XuLyAsync(Nv1, Lenh(PmB, Khoan(T5, "TRA_TRE"), Khoan(T6, "TRA_TRE")), Ct);

        Assert.Equal(210_000L, bienBan.TongTien);
        Assert.Equal(210_000L, await DocLongAsync(db, $"""
            SELECT tong_tien::bigint AS "Value" FROM vi_pham.bien_ban_vi_pham WHERE ma_bien_ban = {bienBan.MaBienBan}
            """));
        Assert.Equal(150_000L, await DocLongAsync(db, $"""
            SELECT so_tien::bigint AS "Value" FROM vi_pham.chi_tiet_bien_ban
            WHERE ma_bien_ban = {bienBan.MaBienBan} AND ma_thiet_bi = {T5}
            """));
        Assert.Equal(60_000L, await DocLongAsync(db, $"""
            SELECT so_tien::bigint AS "Value" FROM vi_pham.chi_tiet_bien_ban
            WHERE ma_bien_ban = {bienBan.MaBienBan} AND ma_thiet_bi = {T6}
            """));

        dongHo.UtcNow = SauHanBaNgay.AddMinutes(1);
        await moi.Lay<CapNhatGiaTriThietBiHandler>().XuLyAsync(T6, new GiaTriThietBiRequest(5_000_000), Ct);
        await moi.Lay<CapNhatPhiTreHandler>().XuLyAsync(LoaiY, new PhiTreRequest(99_000), Ct);

        Assert.Equal(210_000L, await DocLongAsync(db, $"""
            SELECT tong_tien::bigint AS "Value" FROM vi_pham.bien_ban_vi_pham WHERE ma_bien_ban = {bienBan.MaBienBan}
            """));
        Assert.Equal(60_000L, await DocLongAsync(db, $"""
            SELECT so_tien::bigint AS "Value" FROM vi_pham.chi_tiet_bien_ban
            WHERE ma_bien_ban = {bienBan.MaBienBan} AND ma_thiet_bi = {T6}
            """));
        Assert.Equal(30_000L, await DocLongAsync(db, $"""
            SELECT phi_tre_moi_ngay::bigint AS "Value" FROM muon_tra.chi_tiet_phieu_muon WHERE ma_thiet_bi = {T6}
            """));
        Assert.Equal(2, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = {T5}
            """));
        Assert.Equal(3, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = {T6}
            """));
        Assert.Equal(1, await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.loai_thiet_bi WHERE ma_loai = {LoaiX} AND ngung_su_dung
            """));

        await moi.ThucThiSqlAsync("SET CONSTRAINTS ALL IMMEDIATE;");
    }

    [CanKetNoiTestFact]
    public async Task BR60_GhiNhanMatTruocKhiDoiGia_DeXuatVaLapBienBanDungGiaTriTaiThoiDiemMat()
    {
        var dongHo = new DongHoDoi(SauHanBaNgay);
        await using var moi = await MoiTruongTichHopMuonTra.TaoAsync(
            Nv1, dongHo.UtcNow, true, dichVu => dichVu.AddSingleton<IClock>(dongHo));
        await moi.NapDuLieuAsync(FileDuLieu, QuyenP1P2);
        var db = moi.Db;
        await moi.ThucThiSqlAsync("""
            UPDATE danh_muc.lich_su_gia_tri
            SET ngay_cap_nhat = TIMESTAMPTZ '2026-01-02 00:00:00+00'
            WHERE ma_thiet_bi LIKE 'D14-TB-%';
            """);

        await moi.Lay<CapNhatGiaTriThietBiHandler>().XuLyAsync(T5, new GiaTriThietBiRequest(7_000_000), Ct);

        dongHo.UtcNow = SauHanBaNgay.AddMinutes(5);
        var phieuDaTra = await moi.Lay<GhiKetQuaKiemTraHandler>()
            .XuLyAsync(Nv1, PmB, [Mat(T5), NguyenVen(T6)], Ct);
        Assert.Equal("DA_TRA", phieuDaTra.TrangThai);

        dongHo.UtcNow = SauHanBaNgay.AddMinutes(10);
        await moi.Lay<CapNhatGiaTriThietBiHandler>().XuLyAsync(T5, new GiaTriThietBiRequest(8_000_000), Ct);

        var deXuat = await moi.Lay<DeXuatBienBanHandler>().XuLyAsync(Nv1, PmB, Ct);
        var khoanMat = Assert.Single(deXuat.DsKhoan, k => k.MaThietBi == T5 && k.LoaiViPham == "MAT");
        Assert.Equal(7_000_000L, khoanMat.SoTien);

        var bienBan = await moi.Lay<LapBienBanHandler>()
            .XuLyAsync(Nv1, Lenh(PmB, Khoan(T5, "MAT")), Ct);
        var chiTietMat = Assert.Single(bienBan.DsChiTiet, c => c.MaThietBi == T5 && c.LoaiViPham == "MAT");
        Assert.Equal(7_000_000L, chiTietMat.SoTien);
        Assert.Equal(7_000_000L, await DocLongAsync(db, $"""
            SELECT so_tien::bigint AS "Value" FROM vi_pham.chi_tiet_bien_ban
            WHERE ma_bien_ban = {bienBan.MaBienBan} AND ma_thiet_bi = {T5} AND loai_vi_pham = 'MAT'
            """));

        await moi.ThucThiSqlAsync("SET CONSTRAINTS ALL IMMEDIATE;");
    }
}
