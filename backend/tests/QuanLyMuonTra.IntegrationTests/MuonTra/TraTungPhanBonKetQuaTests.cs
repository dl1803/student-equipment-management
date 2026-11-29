using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.MuonTra.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Infrastructure;
using QuanLyMuonTra.SharedKernel;
using DeXuatBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.DeXuatBienBanHandler;
using KhoanDeXuatDto = QuanLyMuonTra.Modules.ViPham.Application.KhoanDeXuatDto;
using static QuanLyMuonTra.IntegrationTests.MuonTra.BanGiaoTestSupport;
using static QuanLyMuonTra.IntegrationTests.MuonTra.GhiKetQuaKiemTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public class TraTungPhanBonKetQuaTests
{
    private const string DkB = "DK-261126-915001";
    private const string DkA = "DK-261126-915002";

    private const string HaiNguoiCho = """
        INSERT INTO muon_tra.dang_ky_cho (ma_dang_ky, ma_sv, ma_phong, ma_loai, thoi_diem_dang_ky, so_thu_tu_cho, trang_thai)
        VALUES
            ('DK-261126-915001', 'D14-SV-B', '019c0000-0000-7000-8000-0000000d14b1', '019c0000-0000-7000-8000-0000000d14c2', TIMESTAMPTZ '2026-11-26 02:00:00+00', 1, 'DANG_CHO'),
            ('DK-261126-915002', 'D14-SV-A', '019c0000-0000-7000-8000-0000000d14b1', '019c0000-0000-7000-8000-0000000d14c2', TIMESTAMPTZ '2026-11-26 02:30:00+00', 2, 'DANG_CHO');
        """;

    private const string PhieuQuaHan = """
        UPDATE muon_tra.phieu_muon SET trang_thai = 'QUA_HAN' WHERE ma_phieu = 'PM-261126-914001';
        """;

    private const string SvTamKhoa = """
        UPDATE sinh_vien.sinh_vien SET trang_thai_quyen_muon = 'TAM_KHOA' WHERE ma_sv = 'D14-SV-A';
        """;

    private const string SvCamDaiHan = """
        UPDATE sinh_vien.sinh_vien SET trang_thai_quyen_muon = 'CAM_MUON_DAI_HAN' WHERE ma_sv = 'D14-SV-A';
        """;

    private static readonly DateTimeOffset SauHanTra = new(2026, 11, 27, 3, 0, 0, TimeSpan.Zero);

    private sealed class DongHoDoi(DateTimeOffset batDau) : IClock
    {
        public DateTimeOffset UtcNow { get; set; } = batDau;
    }

    private static async Task<MoiTruongTichHopMuonTra> TaoMoiTruongAsync(DongHoDoi dongHo)
    {
        var moi = await MoiTruongTichHopMuonTra.TaoAsync(
            Nv1, dongHo.UtcNow, true, dichVu => dichVu.AddSingleton<IClock>(dongHo));
        await moi.NapDuLieuAsync(FileDuLieu, QuyenP1P2);
        return moi;
    }

    private static Task<string> DocQuyenMuonAsync(DbContext db, string maSv) =>
        db.Database.SqlQuery<string>($"""
            SELECT trang_thai_quyen_muon AS "Value" FROM sinh_vien.sinh_vien WHERE ma_sv = {maSv}
            """).SingleAsync();

    private static Task<int> DemNhatKyKetQuaAsync(DbContext db) =>
        DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE thao_tac = 'GHI_KET_QUA_KIEM_TRA' AND doi_tuong_id LIKE '019c0000-0000-7000-8000-0000000d14f%'
            """);

    private static Task<int> DemThongBaoD14Async(DbContext db) =>
        DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao WHERE ma_sv_nhan LIKE 'D14-SV-%'
            """);

    [CanKetNoiTestFact]
    public async Task UC08_PhieuQuaHanTraTungPhan_GiuQuaHanCapLuotNgayVaChiDongKhiMatCungCoKetQua()
    {
        var dongHo = new DongHoDoi(SauHanTra);
        await using var moi = await TaoMoiTruongAsync(dongHo);
        await moi.ThucThiSqlAsync(HaiNguoiCho);
        await moi.ThucThiSqlAsync(PhieuQuaHan);
        var boXuLy = moi.Lay<GhiKetQuaKiemTraHandler>();

        var gio1 = dongHo.UtcNow;
        var buoc1 = await boXuLy.XuLyAsync(Nv1, PmA, [NguyenVen(T3)], Ct);

        Assert.Equal("QUA_HAN", buoc1.TrangThai);
        Assert.Equal("QUA_HAN", await DocTrangThaiPhieuAsync(moi.Db, PmA));
        Assert.Equal("SAN_SANG", await DocTinhTrangThietBiAsync(moi.Db, T3));
        var dauHang = await DuLieuD13.DocAsync(moi.Db, DkB);
        Assert.Equal("DA_THONG_BAO", dauHang.TrangThai);
        Assert.True(dauHang.HanGiuCho > gio1);
        Assert.Equal("DANG_CHO", (await DuLieuD13.DocAsync(moi.Db, DkA)).TrangThai);
        foreach (var ma in new[] { T1, T2, T4 })
        {
            Assert.Null((await DocChiTietAsync(moi.Db, ma)).KetQua);
            Assert.Equal("DANG_DUOC_MUON", await DocTinhTrangThietBiAsync(moi.Db, ma));
        }

        dongHo.UtcNow = gio1.AddHours(1);
        var gio2 = dongHo.UtcNow;
        var buoc2 = await boXuLy.XuLyAsync(Nv1, PmA, [ThieuPhuKien(T1), HuHong(T2)], Ct);

        Assert.Equal("QUA_HAN", buoc2.TrangThai);
        Assert.Equal("QUA_HAN", await DocTrangThaiPhieuAsync(moi.Db, PmA));
        var t1 = await DocChiTietAsync(moi.Db, T1);
        var t2 = await DocChiTietAsync(moi.Db, T2);
        var t3 = await DocChiTietAsync(moi.Db, T3);
        Assert.Equal("THIEU_PHU_KIEN", t1.KetQua);
        Assert.Equal("HU_HONG", t2.KetQua);
        Assert.Equal(gio2, t1.NgayGioTra);
        Assert.Equal(gio2, t2.NgayGioTra);
        Assert.Equal(gio1, t3.NgayGioTra);
        Assert.Equal("DANG_BAO_TRI_SUA_CHUA", await DocTinhTrangThietBiAsync(moi.Db, T1));
        Assert.Equal("DANG_BAO_TRI_SUA_CHUA", await DocTinhTrangThietBiAsync(moi.Db, T2));
        Assert.Null((await DocChiTietAsync(moi.Db, T4)).KetQua);
        Assert.Equal("DANG_DUOC_MUON", await DocTinhTrangThietBiAsync(moi.Db, T4));

        dongHo.UtcNow = gio1.AddHours(2);
        var buoc3 = await boXuLy.XuLyAsync(Nv1, PmA, [Mat(T4)], Ct);

        Assert.Equal("DA_TRA", buoc3.TrangThai);
        Assert.Equal("DA_TRA", await DocTrangThaiPhieuAsync(moi.Db, PmA));
        var t4 = await DocChiTietAsync(moi.Db, T4);
        Assert.Equal("MAT", t4.KetQua);
        Assert.Null(t4.NgayGioTra);
        Assert.Equal(Nv1, t4.MaNv);
        Assert.Null(t4.MaKhung);
        Assert.Equal("DA_BAO_MAT", await DocTinhTrangThietBiAsync(moi.Db, T4));
        Assert.Equal(gio1, (await DocChiTietAsync(moi.Db, T3)).NgayGioTra);
        Assert.Equal(gio2, (await DocChiTietAsync(moi.Db, T2)).NgayGioTra);
    }

    [CanKetNoiTestFact]
    public async Task UC08_SinhVienBiKhoaQuyenMuon_VanTraDuocVaKhongDoiTrangThaiQuyenMuon()
    {
        var dongHo = new DongHoDoi(BayGio);
        await using var moi = await TaoMoiTruongAsync(dongHo);
        var boXuLy = moi.Lay<GhiKetQuaKiemTraHandler>();

        await moi.ThucThiSqlAsync(SvTamKhoa);
        var buoc1 = await boXuLy.XuLyAsync(Nv1, PmA, [NguyenVen(T1)], Ct);

        Assert.Equal("DANG_MUON", buoc1.TrangThai);
        Assert.Equal("SAN_SANG", await DocTinhTrangThietBiAsync(moi.Db, T1));
        Assert.Equal("TAM_KHOA", await DocQuyenMuonAsync(moi.Db, SvA));

        await moi.ThucThiSqlAsync(SvCamDaiHan);
        var buoc2 = await boXuLy.XuLyAsync(Nv1, PmA, [HuHong(T2)], Ct);

        Assert.Equal("DANG_MUON", buoc2.TrangThai);
        Assert.Equal("DANG_BAO_TRI_SUA_CHUA", await DocTinhTrangThietBiAsync(moi.Db, T2));
        Assert.Equal("CAM_MUON_DAI_HAN", await DocQuyenMuonAsync(moi.Db, SvA));

        var buoc3 = await boXuLy.XuLyAsync(Nv1, PmA, [NguyenVen(T3), Mat(T4)], Ct);

        Assert.Equal("DA_TRA", buoc3.TrangThai);
        Assert.Equal("DA_TRA", await DocTrangThaiPhieuAsync(moi.Db, PmA));
        Assert.Equal("CAM_MUON_DAI_HAN", await DocQuyenMuonAsync(moi.Db, SvA));
    }

    [CanKetNoiTestFact]
    public async Task UC08_GuiLapCungLo_Tra422VaKhongGhiHayCapLuotThemLan()
    {
        var dongHo = new DongHoDoi(BayGio);
        await using var moi = await TaoMoiTruongAsync(dongHo);
        await moi.ThucThiSqlAsync(HaiNguoiCho);
        var boXuLy = moi.Lay<GhiKetQuaKiemTraHandler>();
        IReadOnlyList<KetQuaKiemTraYeuCau> lo = [NguyenVen(T3), HuHong(T4)];

        await boXuLy.XuLyAsync(Nv1, PmA, lo, Ct);
        var t3Truoc = await DocChiTietAsync(moi.Db, T3);
        var t4Truoc = await DocChiTietAsync(moi.Db, T4);
        var dauHangTruoc = await DuLieuD13.DocAsync(moi.Db, DkB);
        var keTiepTruoc = await DuLieuD13.DocAsync(moi.Db, DkA);
        var nhatKyTruoc = await DemNhatKyKetQuaAsync(moi.Db);
        var thongBaoTruoc = await DemThongBaoD14Async(moi.Db);

        dongHo.UtcNow = BayGio.AddHours(1);
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => boXuLy.XuLyAsync(Nv1, PmA, lo, Ct));

        Assert.Equal("THIET_BI_KHONG_THUOC_PHIEU", loi.MaLoi);
        Assert.Equal(422, loi.MaHttp);
        var t3Sau = await DocChiTietAsync(moi.Db, T3);
        var t4Sau = await DocChiTietAsync(moi.Db, T4);
        Assert.Equal(t3Truoc.KetQua, t3Sau.KetQua);
        Assert.Equal(BayGio, t3Sau.NgayGioTra);
        Assert.Equal(t3Truoc.MaNv, t3Sau.MaNv);
        Assert.Equal(t4Truoc.KetQua, t4Sau.KetQua);
        Assert.Equal(BayGio, t4Sau.NgayGioTra);
        Assert.Equal(t4Truoc.MaKhung, t4Sau.MaKhung);
        var dauHangSau = await DuLieuD13.DocAsync(moi.Db, DkB);
        var keTiepSau = await DuLieuD13.DocAsync(moi.Db, DkA);
        Assert.Equal(dauHangTruoc.TrangThai, dauHangSau.TrangThai);
        Assert.Equal(dauHangTruoc.HanGiuCho, dauHangSau.HanGiuCho);
        Assert.Equal("DANG_CHO", keTiepSau.TrangThai);
        Assert.Equal(keTiepTruoc.SoThuTuCho, keTiepSau.SoThuTuCho);
        Assert.Equal(nhatKyTruoc, await DemNhatKyKetQuaAsync(moi.Db));
        Assert.Equal(thongBaoTruoc, await DemThongBaoD14Async(moi.Db));
        Assert.Equal("DANG_MUON", await DocTrangThaiPhieuAsync(moi.Db, PmA));
    }

    private static void KiemKhoan(
        KhoanDeXuatDto khoan,
        string maThietBi,
        string loaiViPham,
        int? soNgayTre,
        long soTien,
        Guid? maKhungPhat)
    {
        Assert.Equal(maThietBi, khoan.MaThietBi);
        Assert.Equal(loaiViPham, khoan.LoaiViPham);
        Assert.Equal(soNgayTre, khoan.SoNgayTre);
        Assert.Equal(soTien, khoan.SoTien);
        Assert.Equal(maKhungPhat, khoan.MaKhungPhat);
    }

    [CanKetNoiTestFact]
    public async Task UC09_PhiTheoThoiDiemTraThucTeTungThietBi_DeXuatTinhDungTungKhoan()
    {
        var gioT1 = new DateTimeOffset(2026, 11, 26, 9, 15, 0, TimeSpan.Zero);
        var gioT2 = new DateTimeOffset(2026, 11, 27, 3, 0, 0, TimeSpan.Zero);
        var gioT3 = new DateTimeOffset(2026, 11, 29, 3, 0, 0, TimeSpan.Zero);
        var dongHo = new DongHoDoi(gioT1);
        await using var moi = await TaoMoiTruongAsync(dongHo);
        var boXuLy = moi.Lay<GhiKetQuaKiemTraHandler>();

        await boXuLy.XuLyAsync(Nv1, PmA, [NguyenVen(T1)], Ct);
        dongHo.UtcNow = gioT2;
        await boXuLy.XuLyAsync(Nv1, PmA, [HuHong(T2)], Ct);
        dongHo.UtcNow = gioT3;
        await boXuLy.XuLyAsync(Nv1, PmA, [ThieuPhuKien(T3), Mat(T4)], Ct);

        Assert.Equal(gioT1, (await DocChiTietAsync(moi.Db, T1)).NgayGioTra);
        Assert.Equal(gioT2, (await DocChiTietAsync(moi.Db, T2)).NgayGioTra);
        Assert.Equal(gioT3, (await DocChiTietAsync(moi.Db, T3)).NgayGioTra);
        Assert.Null((await DocChiTietAsync(moi.Db, T4)).NgayGioTra);

        var deXuat = await moi.Lay<DeXuatBienBanHandler>().XuLyAsync(Nv1, PmA, Ct);

        Assert.Equal(PmA, deXuat.MaPhieu);
        Assert.Collection(
            deXuat.DsKhoan,
            khoan => KiemKhoan(khoan, T2, "TRA_TRE", 1, 50000L, null),
            khoan => KiemKhoan(khoan, T2, "HU_HONG", null, 1500000L, Khung),
            khoan => KiemKhoan(khoan, T3, "TRA_TRE", 3, 90000L, null),
            khoan => KiemKhoan(khoan, T3, "HU_HONG", null, 1500000L, Khung),
            khoan => KiemKhoan(khoan, T4, "MAT", null, 10000000L, null));
        Assert.Equal(13140000L, deXuat.TongTien);
    }

    private sealed class CapLuotRoiNem(IFifoService thuc) : IFifoService
    {
        public async Task<DangKyChoDto?> CapLuotChoAsync(Guid maPhong, Guid maLoai, CancellationToken ct)
        {
            await thuc.CapLuotChoAsync(maPhong, maLoai, ct);
            throw new InvalidOperationException("Lỗi cố ý sau khi cấp lượt chờ.");
        }
    }

    [CanKetNoiTestFact]
    public async Task UC08_LoiSauKhiCapLuotCho_HoanTacKetQuaTrangThaiThietBiGiuChoVaThongBao()
    {
        await using var moi = await MoiTruongTichHopMuonTra.TaoAsync(
            Nv1,
            BayGio,
            false,
            dichVu => dichVu.AddScoped<IFifoService>(
                sp => new CapLuotRoiNem(ActivatorUtilities.CreateInstance<FifoService>(sp))));

        try
        {
            await moi.ThucThiSqlAsync(XoaD14);
            await moi.NapDuLieuAsync(FileDuLieu, QuyenP1P2);
            await moi.ThucThiSqlAsync(HaiNguoiCho);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => moi.Lay<GhiKetQuaKiemTraHandler>().XuLyAsync(Nv1, PmA, [NguyenVen(T3), NguyenVen(T4)], Ct));

            foreach (var ma in new[] { T3, T4 })
            {
                Assert.Null((await DocChiTietAsync(moi.Db, ma)).KetQua);
                Assert.Equal("DANG_DUOC_MUON", await DocTinhTrangThietBiAsync(moi.Db, ma));
            }

            var dauHang = await DuLieuD13.DocAsync(moi.Db, DkB);
            var keTiep = await DuLieuD13.DocAsync(moi.Db, DkA);
            Assert.Equal("DANG_CHO", dauHang.TrangThai);
            Assert.Null(dauHang.HanGiuCho);
            Assert.Equal(1, dauHang.SoThuTuCho);
            Assert.Equal("DANG_CHO", keTiep.TrangThai);
            Assert.Equal(2, keTiep.SoThuTuCho);
            Assert.Equal(0, await DemThongBaoD14Async(moi.Db));
            Assert.Equal(0, await DemNhatKyKetQuaAsync(moi.Db));
            Assert.Equal("DANG_MUON", await DocTrangThaiPhieuAsync(moi.Db, PmA));
        }
        finally
        {
            await moi.ThucThiSqlAsync(XoaD14);
        }
    }
}
