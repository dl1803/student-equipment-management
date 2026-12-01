using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.SharedKernel;
using ChiTietBienBanDto = QuanLyMuonTra.Modules.ViPham.Application.ChiTietBienBanDto;
using DeXuatBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.DeXuatBienBanHandler;
using DieuChinhBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.DieuChinhBienBanHandler;
using DieuChinhBienBanLenh = QuanLyMuonTra.Modules.ViPham.Application.DieuChinhBienBanLenh;
using GhiNhanDaNopHandler = QuanLyMuonTra.Modules.ViPham.Application.GhiNhanDaNopHandler;
using HuyBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.HuyBienBanHandler;
using KhoanDeXuatDto = QuanLyMuonTra.Modules.ViPham.Application.KhoanDeXuatDto;
using KhoanDieuChinhYeuCau = QuanLyMuonTra.Modules.ViPham.Application.KhoanDieuChinhYeuCau;
using KhoanLapBienBanYeuCau = QuanLyMuonTra.Modules.ViPham.Application.KhoanLapBienBanYeuCau;
using LapBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.LapBienBanHandler;
using LapBienBanLenh = QuanLyMuonTra.Modules.ViPham.Application.LapBienBanLenh;
using XacNhanNhanDuThietBiHandler = QuanLyMuonTra.Modules.ViPham.Application.XacNhanNhanDuThietBiHandler;
using static QuanLyMuonTra.IntegrationTests.MuonTra.BanGiaoTestSupport;
using static QuanLyMuonTra.IntegrationTests.MuonTra.GhiKetQuaKiemTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.ViPham;

public class TraThietBiLapBienBanThatTests
{
    private const string CtT4 = "019c0000-0000-7000-8000-0000000d14f4";

    private const string PhieuQuaHan = """
        UPDATE muon_tra.phieu_muon SET trang_thai = 'QUA_HAN' WHERE ma_phieu = 'PM-261126-914001';
        """;

    private static readonly DateTimeOffset SauHanMotNgay = new(2026, 11, 27, 3, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset SauHanBaNgay = new(2026, 11, 29, 3, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset DungMoc30Ngay = new(2026, 12, 26, 3, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset QuaMoc30Ngay = new(2026, 12, 27, 3, 0, 0, TimeSpan.Zero);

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

    private static LapBienBanLenh Lenh(string maPhieu, params KhoanLapBienBanYeuCau[] dsKhoan) =>
        new(maPhieu, dsKhoan);

    private static KhoanLapBienBanYeuCau Khoan(string maThietBi, string loaiViPham, Guid? maKhungPhat = null) =>
        new(maThietBi, loaiViPham, maKhungPhat);

    private static void KiemKhoanDeXuatTraTre(KhoanDeXuatDto khoan, string maThietBi, int soNgayTre, long soTien)
    {
        Assert.Equal(maThietBi, khoan.MaThietBi);
        Assert.Equal("TRA_TRE", khoan.LoaiViPham);
        Assert.Equal(soNgayTre, khoan.SoNgayTre);
        Assert.Equal(soTien, khoan.SoTien);
        Assert.Null(khoan.MaKhungPhat);
    }

    private static void KiemKhoanBienBan(
        ChiTietBienBanDto khoan,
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

    private static Task<string> DocQuyenMuonAsync(DbContext db, string maSv) =>
        db.Database.SqlQuery<string>($"""
            SELECT trang_thai_quyen_muon AS "Value" FROM sinh_vien.sinh_vien WHERE ma_sv = {maSv}
            """).SingleAsync();

    private static Task<long> DocTongTienBienBanAsync(DbContext db, string maBienBan) =>
        db.Database.SqlQuery<long>($"""
            SELECT tong_tien::bigint AS "Value" FROM vi_pham.bien_ban_vi_pham WHERE ma_bien_ban = {maBienBan}
            """).SingleAsync();

    private static Task<long> DocTongChiTietBienBanAsync(DbContext db, string maBienBan) =>
        db.Database.SqlQuery<long>($"""
            SELECT COALESCE(sum(so_tien), 0)::bigint AS "Value"
            FROM vi_pham.chi_tiet_bien_ban WHERE ma_bien_ban = {maBienBan}
            """).SingleAsync();

    private static Task<string> DocTrangThaiBienBanAsync(DbContext db, string maBienBan) =>
        db.Database.SqlQuery<string>($"""
            SELECT trang_thai AS "Value" FROM vi_pham.bien_ban_vi_pham WHERE ma_bien_ban = {maBienBan}
            """).SingleAsync();

    private static Task<int> DemViPhamTheoBienBanAsync(DbContext db, string maBienBan) =>
        DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM vi_pham.vi_pham WHERE ma_bien_ban = {maBienBan}
            """);

    private static Task<int> DemThongBaoBienBanAsync(DbContext db, string maBienBan) =>
        DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao
            WHERE loai_thong_bao = 'VI_PHAM_PHI_PHAT' AND doi_tuong_id = {maBienBan}
            """);

    private static Task<int> DemBienBanAsync(DbContext db, string maPhieu) =>
        DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM vi_pham.bien_ban_vi_pham WHERE ma_phieu_muon = {maPhieu}
            """);

    private static Task<int> DemChiTietChuaCoKetQuaAsync(DbContext db, string maPhieu) =>
        DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM muon_tra.chi_tiet_phieu_muon
            WHERE ma_phieu = {maPhieu} AND ket_qua_kiem_tra IS NULL
            """);

    private static Task<int> DemNhatKyAsync(DbContext db, string thaoTac, string doiTuongId) =>
        DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE thao_tac = {thaoTac} AND doi_tuong_id = {doiTuongId}
            """);

    private static Task<int> DemNhatKySuaSvAsync(DbContext db, string maSv) =>
        DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE thao_tac = 'SUA' AND doi_tuong = 'sinh_vien.sinh_vien' AND doi_tuong_id = {maSv}
            """);

    [CanKetNoiTestFact]
    public async Task UC08_UC09_TraTre3Ngay_CaChuan240000_TuNhanTraDenNopPhatVaMoKhoa()
    {
        var dongHo = new DongHoDoi(SauHanBaNgay);
        await using var moi = await TaoMoiTruongAsync(dongHo);
        var db = moi.Db;
        var suaSvTruoc = await DemNhatKySuaSvAsync(db, SvB);

        var phieuDaTra = await moi.Lay<GhiKetQuaKiemTraHandler>()
            .XuLyAsync(Nv1, PmB, [NguyenVen(T5), NguyenVen(T6)], Ct);

        Assert.Equal("DA_TRA", phieuDaTra.TrangThai);
        Assert.Equal("BINH_THUONG", await DocQuyenMuonAsync(db, SvB));

        var deXuat = await moi.Lay<DeXuatBienBanHandler>().XuLyAsync(Nv1, PmB, Ct);

        Assert.Equal(PmB, deXuat.MaPhieu);
        Assert.Collection(
            deXuat.DsKhoan,
            khoan => KiemKhoanDeXuatTraTre(khoan, T5, 3, 150000L),
            khoan => KiemKhoanDeXuatTraTre(khoan, T6, 3, 90000L));
        Assert.Equal(240000L, deXuat.TongTien);

        var bienBan = await moi.Lay<LapBienBanHandler>()
            .XuLyAsync(Nv1, Lenh(PmB, Khoan(T5, "TRA_TRE"), Khoan(T6, "TRA_TRE")), Ct);

        Assert.Equal("CHUA_NOP", bienBan.TrangThai);
        Assert.Equal(SvB, bienBan.MaSV);
        Assert.Equal(PmB, bienBan.MaPhieuMuon);
        Assert.Equal(240000L, bienBan.TongTien);
        Assert.Collection(
            bienBan.DsChiTiet,
            khoan => KiemKhoanBienBan(khoan, T5, "TRA_TRE", 3, 150000L, null),
            khoan => KiemKhoanBienBan(khoan, T6, "TRA_TRE", 3, 90000L, null));
        Assert.Equal(240000L, await DocTongTienBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal(240000L, await DocTongChiTietBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal(1, await DemViPhamTheoBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal(2, await DemThongBaoBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal(1, await DemNhatKyAsync(db, "LAP_BIEN_BAN_VI_PHAM", bienBan.MaBienBan));
        Assert.Equal("TAM_KHOA", await DocQuyenMuonAsync(db, SvB));

        var truocKhiNop = await moi.Lay<XacNhanNhanDuThietBiHandler>().XuLyAsync(SvB, Ct);

        Assert.Equal("TAM_KHOA", truocKhiNop.TrangThaiQuyenMuon);
        Assert.False(truocKhiNop.DaMoKhoa);
        Assert.Equal("Còn 1 biên bản vi phạm chưa nộp.", Assert.Single(truocKhiNop.DsLyDoConKhoa).ThongDiep);

        var daNop = await moi.Lay<GhiNhanDaNopHandler>().XuLyAsync(Nv1, bienBan.MaBienBan, Ct);

        Assert.Equal("DA_NOP", daNop.TrangThai);
        Assert.Equal(dongHo.UtcNow, daNop.ThoiDiemNop);
        Assert.Equal(240000L, daNop.TongTien);
        Assert.Equal("BINH_THUONG", await DocQuyenMuonAsync(db, SvB));
        Assert.Equal(1, await DemNhatKyAsync(db, "GHI_NHAN_NOP_BIEN_BAN_VI_PHAM", bienBan.MaBienBan));
        Assert.Equal(2, await DemNhatKySuaSvAsync(db, SvB) - suaSvTruoc);

        await moi.ThucThiSqlAsync("SET CONSTRAINTS ALL IMMEDIATE;");
    }

    [CanKetNoiTestFact]
    public async Task UC08_UC09A3_TraMotPhanRoiBaoMatQuaMoc30Ngay_MatQuaPortThatVaDongPhieu()
    {
        var dongHo = new DongHoDoi(SauHanMotNgay);
        await using var moi = await TaoMoiTruongAsync(dongHo);
        var db = moi.Db;
        await moi.ThucThiSqlAsync(PhieuQuaHan);
        var suaSvTruoc = await DemNhatKySuaSvAsync(db, SvA);

        var buoc1 = await moi.Lay<GhiKetQuaKiemTraHandler>()
            .XuLyAsync(Nv1, PmA, [NguyenVen(T1), HuHong(T2), ThieuPhuKien(T3)], Ct);

        Assert.Equal("QUA_HAN", buoc1.TrangThai);
        Assert.Null((await DocChiTietAsync(db, T4)).KetQua);
        Assert.Equal(1, await DemChiTietChuaCoKetQuaAsync(db, PmA));

        var lapBienBan = moi.Lay<LapBienBanHandler>();

        dongHo.UtcNow = DungMoc30Ngay;
        var loiDungMoc = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => lapBienBan.XuLyAsync(Nv1, Lenh(PmA, Khoan(T4, "MAT")), Ct));

        Assert.Equal("TRANG_THAI_KHONG_HOP_LE", loiDungMoc.MaLoi);
        Assert.Equal(409, loiDungMoc.MaHttp);
        Assert.Null((await DocChiTietAsync(db, T4)).KetQua);
        Assert.Equal(0, await DemBienBanAsync(db, PmA));
        Assert.Equal(0, await DemNhatKyAsync(db, "GHI_KET_QUA_KIEM_TRA", CtT4));

        dongHo.UtcNow = QuaMoc30Ngay;
        var bienBan = await lapBienBan.XuLyAsync(
            Nv1,
            Lenh(
                PmA,
                Khoan(T1, "TRA_TRE"),
                Khoan(T2, "HU_HONG", Khung),
                Khoan(T3, "HU_HONG", Khung),
                Khoan(T4, "MAT")),
            Ct);

        Assert.Equal(13050000L, bienBan.TongTien);
        Assert.Collection(
            bienBan.DsChiTiet,
            khoan => KiemKhoanBienBan(khoan, T1, "TRA_TRE", 1, 50000L, null),
            khoan => KiemKhoanBienBan(khoan, T2, "HU_HONG", null, 1500000L, Khung),
            khoan => KiemKhoanBienBan(khoan, T3, "HU_HONG", null, 1500000L, Khung),
            khoan => KiemKhoanBienBan(khoan, T4, "MAT", null, 10000000L, null));
        Assert.Equal(13050000L, await DocTongTienBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal(13050000L, await DocTongChiTietBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal(3, await DemViPhamTheoBienBanAsync(db, bienBan.MaBienBan));

        var t4 = await DocChiTietAsync(db, T4);
        Assert.Equal("MAT", t4.KetQua);
        Assert.Null(t4.NgayGioTra);
        Assert.Equal(Nv1, t4.MaNv);
        Assert.Null(t4.MaKhung);
        Assert.Equal("DA_BAO_MAT", await DocTinhTrangThietBiAsync(db, T4));
        Assert.Equal("DA_TRA", await DocTrangThaiPhieuAsync(db, PmA));
        Assert.Equal(0, await DemChiTietChuaCoKetQuaAsync(db, PmA));
        Assert.Equal(1, await DemNhatKyAsync(db, "GHI_KET_QUA_KIEM_TRA", CtT4));

        var loiLapLai = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => lapBienBan.XuLyAsync(Nv1, Lenh(PmA, Khoan(T4, "MAT")), Ct));

        Assert.Equal("TRANG_THAI_KHONG_HOP_LE", loiLapLai.MaLoi);
        Assert.Equal(1, await DemBienBanAsync(db, PmA));
        Assert.Equal(1, await DemNhatKyAsync(db, "GHI_KET_QUA_KIEM_TRA", CtT4));

        var truocKhiNop = await moi.Lay<XacNhanNhanDuThietBiHandler>().XuLyAsync(SvA, Ct);

        Assert.Equal("TAM_KHOA", truocKhiNop.TrangThaiQuyenMuon);
        Assert.False(truocKhiNop.DaMoKhoa);
        Assert.Equal("Còn 1 biên bản vi phạm chưa nộp.", Assert.Single(truocKhiNop.DsLyDoConKhoa).ThongDiep);

        await moi.Lay<GhiNhanDaNopHandler>().XuLyAsync(Nv1, bienBan.MaBienBan, Ct);

        Assert.Equal("DA_NOP", await DocTrangThaiBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal("BINH_THUONG", await DocQuyenMuonAsync(db, SvA));
        Assert.Equal(2, await DemNhatKySuaSvAsync(db, SvA) - suaSvTruoc);

        await moi.ThucThiSqlAsync("SET CONSTRAINTS ALL IMMEDIATE;");
    }

    [CanKetNoiTestFact]
    public async Task UC09_BienBanTuNhanTraThat_DieuChinhRoiHuy_TienKhopVaMoKhoa()
    {
        var dongHo = new DongHoDoi(BayGio);
        await using var moi = await TaoMoiTruongAsync(dongHo);
        var db = moi.Db;
        await moi.Lay<GhiKetQuaKiemTraHandler>()
            .XuLyAsync(Nv1, PmB, [HuHong(T5), NguyenVen(T6)], Ct);

        var bienBan = await moi.Lay<LapBienBanHandler>()
            .XuLyAsync(Nv1, Lenh(PmB, Khoan(T5, "HU_HONG", Khung)), Ct);

        Assert.Equal(1500000L, bienBan.TongTien);
        Assert.Equal("TAM_KHOA", await DocQuyenMuonAsync(db, SvB));

        var daDieuChinh = await moi.Lay<DieuChinhBienBanHandler>().XuLyAsync(
            bienBan.MaBienBan,
            new DieuChinhBienBanLenh([new KhoanDieuChinhYeuCau(T5, "HU_HONG", 1000000L)]),
            Ct);

        Assert.Equal("CHUA_NOP", daDieuChinh.TrangThai);
        Assert.Equal(1000000L, daDieuChinh.TongTien);
        Assert.Equal(1000000L, await DocTongTienBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal(1000000L, await DocTongChiTietBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal(1, await DemNhatKyAsync(db, "DIEU_CHINH_BIEN_BAN_VI_PHAM", bienBan.MaBienBan));
        Assert.Equal("TAM_KHOA", await DocQuyenMuonAsync(db, SvB));

        var daHuy = await moi.Lay<HuyBienBanHandler>().XuLyAsync(bienBan.MaBienBan, Ct);

        Assert.Equal("DA_HUY", daHuy.TrangThai);
        Assert.Equal("DA_HUY", await DocTrangThaiBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal(1, await DemNhatKyAsync(db, "HUY_BIEN_BAN_VI_PHAM", bienBan.MaBienBan));
        Assert.Equal("BINH_THUONG", await DocQuyenMuonAsync(db, SvB));
        Assert.Equal(1, await DemViPhamTheoBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal("DANG_BAO_TRI_SUA_CHUA", await DocTinhTrangThietBiAsync(db, T5));
        Assert.Equal("DA_TRA", await DocTrangThaiPhieuAsync(db, PmB));

        await moi.ThucThiSqlAsync("SET CONSTRAINTS ALL IMMEDIATE;");
    }

    private static Task<int> DemPhongCuaPhieuAsync(DbContext db, string maPhieu) =>
        DemAsync(db, $"""
            SELECT count(DISTINCT t.ma_phong)::integer AS "Value"
            FROM muon_tra.chi_tiet_phieu_muon c
            JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = c.ma_thiet_bi
            WHERE c.ma_phieu = {maPhieu}
            """);

    [CanKetNoiTestFact]
    public async Task UC09_NoQuaHaiPhong_ChiMoKhoaKhiNopHetBienBanCuaCaHaiPhong()
    {
        var dongHo = new DongHoDoi(BayGio);
        await using var moi = await TaoMoiTruongAsync(dongHo);
        var db = moi.Db;
        Assert.Equal(2, await DemPhongCuaPhieuAsync(db, PmB));
        await moi.Lay<GhiKetQuaKiemTraHandler>().XuLyAsync(Nv1, PmB, [HuHong(T5), HuHong(T6)], Ct);
        var lapBienBan = moi.Lay<LapBienBanHandler>();

        var bienBanP1 = await lapBienBan.XuLyAsync(Nv1, Lenh(PmB, Khoan(T5, "HU_HONG", Khung)), Ct);
        var bienBanP2 = await lapBienBan.XuLyAsync(Nv1, Lenh(PmB, Khoan(T6, "HU_HONG", Khung)), Ct);

        Assert.Equal(1500000L, bienBanP1.TongTien);
        Assert.Equal(1500000L, bienBanP2.TongTien);
        Assert.Equal("TAM_KHOA", await DocQuyenMuonAsync(db, SvB));

        await moi.Lay<GhiNhanDaNopHandler>().XuLyAsync(Nv1, bienBanP1.MaBienBan, Ct);
        var conNoPhongHai = await moi.Lay<XacNhanNhanDuThietBiHandler>().XuLyAsync(SvB, Ct);

        Assert.Equal("TAM_KHOA", conNoPhongHai.TrangThaiQuyenMuon);
        Assert.False(conNoPhongHai.DaMoKhoa);
        Assert.Equal("Còn 1 biên bản vi phạm chưa nộp.", Assert.Single(conNoPhongHai.DsLyDoConKhoa).ThongDiep);

        await moi.Lay<GhiNhanDaNopHandler>().XuLyAsync(Nv1, bienBanP2.MaBienBan, Ct);

        Assert.Equal("DA_NOP", await DocTrangThaiBienBanAsync(db, bienBanP1.MaBienBan));
        Assert.Equal("DA_NOP", await DocTrangThaiBienBanAsync(db, bienBanP2.MaBienBan));
        Assert.Equal("BINH_THUONG", await DocQuyenMuonAsync(db, SvB));
    }

    [CanKetNoiTestFact]
    public async Task UC09_PhieuQuaHanConThieuThietBi_VanKhoaChoDenKhiTraNotThietBiCuoi()
    {
        var dongHo = new DongHoDoi(SauHanMotNgay);
        await using var moi = await TaoMoiTruongAsync(dongHo);
        var db = moi.Db;
        await moi.ThucThiSqlAsync(PhieuQuaHan);
        var suaSvTruoc = await DemNhatKySuaSvAsync(db, SvA);
        var traPhieu = moi.Lay<GhiKetQuaKiemTraHandler>();
        await traPhieu.XuLyAsync(Nv1, PmA, [NguyenVen(T1), HuHong(T2), NguyenVen(T3)], Ct);

        var bienBan = await moi.Lay<LapBienBanHandler>()
            .XuLyAsync(Nv1, Lenh(PmA, Khoan(T2, "HU_HONG", Khung)), Ct);
        await moi.Lay<GhiNhanDaNopHandler>().XuLyAsync(Nv1, bienBan.MaBienBan, Ct);
        var conThieu = await moi.Lay<XacNhanNhanDuThietBiHandler>().XuLyAsync(SvA, Ct);

        Assert.Equal("DA_NOP", await DocTrangThaiBienBanAsync(db, bienBan.MaBienBan));
        Assert.Equal("TAM_KHOA", conThieu.TrangThaiQuyenMuon);
        Assert.False(conThieu.DaMoKhoa);
        Assert.Equal(
            "Còn 1 thiết bị chưa trả của phiếu quá hạn.",
            Assert.Single(conThieu.DsLyDoConKhoa).ThongDiep);
        Assert.Equal("QUA_HAN", await DocTrangThaiPhieuAsync(db, PmA));

        dongHo.UtcNow = SauHanMotNgay.AddHours(1);
        var phieuDaTraHet = await traPhieu.XuLyAsync(Nv1, PmA, [NguyenVen(T4)], Ct);
        Assert.Equal("DA_TRA", phieuDaTraHet.TrangThai);
        Assert.Equal("TAM_KHOA", await DocQuyenMuonAsync(db, SvA));

        var daDu = await moi.Lay<XacNhanNhanDuThietBiHandler>().XuLyAsync(SvA, Ct);

        Assert.True(daDu.DaMoKhoa);
        Assert.Equal("BINH_THUONG", daDu.TrangThaiQuyenMuon);
        Assert.Empty(daDu.DsLyDoConKhoa);
        Assert.Equal("BINH_THUONG", await DocQuyenMuonAsync(db, SvA));
        Assert.Equal(2, await DemNhatKySuaSvAsync(db, SvA) - suaSvTruoc);
    }

    [CanKetNoiTestFact]
    public async Task UC09_PhieuChuaDenHan_KhongCanMoKhoaDuConThietBiChuaTra()
    {
        var dongHo = new DongHoDoi(BayGio);
        await using var moi = await TaoMoiTruongAsync(dongHo);
        var db = moi.Db;
        var buoc = await moi.Lay<GhiKetQuaKiemTraHandler>().XuLyAsync(Nv1, PmB, [HuHong(T5)], Ct);
        Assert.Equal("DANG_MUON", buoc.TrangThai);

        var bienBan = await moi.Lay<LapBienBanHandler>()
            .XuLyAsync(Nv1, Lenh(PmB, Khoan(T5, "HU_HONG", Khung)), Ct);
        Assert.Equal("TAM_KHOA", await DocQuyenMuonAsync(db, SvB));

        await moi.Lay<GhiNhanDaNopHandler>().XuLyAsync(Nv1, bienBan.MaBienBan, Ct);

        Assert.Equal("BINH_THUONG", await DocQuyenMuonAsync(db, SvB));
        Assert.Equal("DANG_MUON", await DocTrangThaiPhieuAsync(db, PmB));
        Assert.Null((await DocChiTietAsync(db, T6)).KetQua);
    }

    [CanKetNoiTestFact]
    public async Task UC09_CamMuonDaiHan_VanTraDuocLapBienBanVaNopNhungKhongTuMo()
    {
        var dongHo = new DongHoDoi(BayGio);
        await using var moi = await TaoMoiTruongAsync(dongHo);
        var db = moi.Db;
        await moi.ThucThiSqlAsync("""
            UPDATE sinh_vien.sinh_vien SET trang_thai_quyen_muon = 'CAM_MUON_DAI_HAN' WHERE ma_sv = 'D14-SV-A';
            """);
        var suaSvTruoc = await DemNhatKySuaSvAsync(db, SvA);

        var phieuDaTra = await moi.Lay<GhiKetQuaKiemTraHandler>()
            .XuLyAsync(Nv1, PmA, [NguyenVen(T1), HuHong(T2), NguyenVen(T3), NguyenVen(T4)], Ct);
        Assert.Equal("DA_TRA", phieuDaTra.TrangThai);

        var bienBan = await moi.Lay<LapBienBanHandler>()
            .XuLyAsync(Nv1, Lenh(PmA, Khoan(T2, "HU_HONG", Khung)), Ct);
        Assert.Equal("CAM_MUON_DAI_HAN", await DocQuyenMuonAsync(db, SvA));

        await moi.Lay<GhiNhanDaNopHandler>().XuLyAsync(Nv1, bienBan.MaBienBan, Ct);
        var ketQua = await moi.Lay<XacNhanNhanDuThietBiHandler>().XuLyAsync(SvA, Ct);

        Assert.Equal("CAM_MUON_DAI_HAN", ketQua.TrangThaiQuyenMuon);
        Assert.False(ketQua.DaMoKhoa);
        Assert.Equal("Sinh viên đang bị cấm mượn dài hạn.", Assert.Single(ketQua.DsLyDoConKhoa).ThongDiep);
        Assert.Equal("CAM_MUON_DAI_HAN", await DocQuyenMuonAsync(db, SvA));
        Assert.Equal(0, await DemNhatKySuaSvAsync(db, SvA) - suaSvTruoc);
    }

    private const string SvD19 = "D19-SV-HOANTAC";
    private const string PmD19 = "PM-261126-919001";
    private const string T4D19 = "D19-TB-T4";
    private const string CtD19T4 = "019c0000-0000-7000-8000-0000000d19f4";
    private static readonly Guid NvD19 = Guid.Parse("019c0000-0000-7000-8000-0000000d19a1");

    private const string DamBaoNenD19 = """
        INSERT INTO sinh_vien.nhom_sinh_vien (ma_nhom, ten_nhom)
        VALUES ('D19-NHOM', 'Nhóm D19')
        ON CONFLICT DO NOTHING;

        INSERT INTO sinh_vien.sinh_vien
            (ma_sv, ho_ten, lop, khoa, email, ma_nhom, han_the, trang_thai_hoc, trang_thai_quyen_muon, hoc_ky)
        VALUES
            ('D19-SV-HOANTAC', 'Sinh viên D19 hoàn tác', 'L1', 'K1', 'd19-hoantac@example.test', 'D19-NHOM',
             DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1')
        ON CONFLICT (ma_sv) DO UPDATE SET trang_thai_quyen_muon = 'BINH_THUONG';

        INSERT INTO tai_khoan.nguoi_dung_he_thong (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten)
        VALUES ('019c0000-0000-7000-8000-0000000d19a1', 'd19-nv1', 'khong-dung-de-dang-nhap', 'Nhân viên D19 1')
        ON CONFLICT DO NOTHING;

        INSERT INTO tai_khoan.nhan_vien_quan_ly (ma_nguoi_dung, ma_nv)
        VALUES ('019c0000-0000-7000-8000-0000000d19a1', 'D19-NV1')
        ON CONFLICT DO NOTHING;

        INSERT INTO danh_muc.phong_thiet_bi (ma_phong, ten_phong, co_so)
        VALUES ('019c0000-0000-7000-8000-0000000d19b1', 'D19 Phong P1', 'D19 Co so')
        ON CONFLICT DO NOTHING;

        INSERT INTO tai_khoan.nhan_vien_phong (ma_nguoi_dung, ma_phong)
        VALUES ('019c0000-0000-7000-8000-0000000d19a1', '019c0000-0000-7000-8000-0000000d19b1')
        ON CONFLICT DO NOTHING;

        INSERT INTO danh_muc.loai_thiet_bi (ma_loai, ten_loai, chu_ky_bao_tri, phi_tre_moi_ngay, ngung_su_dung)
        VALUES ('019c0000-0000-7000-8000-0000000d19c1', 'D19 Loai X', 30, 30000, false)
        ON CONFLICT DO NOTHING;
        """;

    private const string XoaDuLieuDongD19 = """
        DELETE FROM thong_bao.thong_bao WHERE ma_sv_nhan = 'D19-SV-HOANTAC';
        DELETE FROM vi_pham.vi_pham WHERE ma_sv = 'D19-SV-HOANTAC';
        DELETE FROM vi_pham.chi_tiet_bien_ban WHERE ma_phieu_muon = 'PM-261126-919001';
        DELETE FROM vi_pham.bien_ban_vi_pham WHERE ma_phieu_muon = 'PM-261126-919001';
        DELETE FROM muon_tra.chi_tiet_phieu_muon WHERE ma_phieu = 'PM-261126-919001';
        DELETE FROM muon_tra.phieu_muon WHERE ma_phieu = 'PM-261126-919001';
        DELETE FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi LIKE 'D19-TB-%';
        DELETE FROM danh_muc.thiet_bi WHERE ma_thiet_bi LIKE 'D19-TB-%';
        """;

    private const string NapDuLieuDongD19 = """
        INSERT INTO danh_muc.thiet_bi (ma_thiet_bi, ma_loai, ma_phong, ten_thiet_bi, ngay_nhap_kho, tinh_trang, ngung_su_dung)
        VALUES
            ('D19-TB-T1', '019c0000-0000-7000-8000-0000000d19c1', '019c0000-0000-7000-8000-0000000d19b1', 'D19 T1', DATE '2026-01-01', 'SAN_SANG', false),
            ('D19-TB-T2', '019c0000-0000-7000-8000-0000000d19c1', '019c0000-0000-7000-8000-0000000d19b1', 'D19 T2', DATE '2026-01-01', 'SAN_SANG', false),
            ('D19-TB-T3', '019c0000-0000-7000-8000-0000000d19c1', '019c0000-0000-7000-8000-0000000d19b1', 'D19 T3', DATE '2026-01-01', 'SAN_SANG', false),
            ('D19-TB-T4', '019c0000-0000-7000-8000-0000000d19c1', '019c0000-0000-7000-8000-0000000d19b1', 'D19 T4', DATE '2026-01-01', 'DANG_DUOC_MUON', false);

        INSERT INTO danh_muc.lich_su_gia_tri (ma_lich_su, ma_thiet_bi, gia_tri)
        VALUES
            ('019c0000-0000-7000-8000-0000000d19e1', 'D19-TB-T1', 10000000),
            ('019c0000-0000-7000-8000-0000000d19e2', 'D19-TB-T2', 10000000),
            ('019c0000-0000-7000-8000-0000000d19e3', 'D19-TB-T3', 10000000),
            ('019c0000-0000-7000-8000-0000000d19e4', 'D19-TB-T4', 10000000);

        INSERT INTO muon_tra.phieu_muon (ma_phieu, ma_sv, ma_nv_lap, ngay_gio_muon, ngay_gio_hen_tra, trang_thai)
        VALUES
            ('PM-261126-919001', 'D19-SV-HOANTAC', '019c0000-0000-7000-8000-0000000d19a1',
             TIMESTAMPTZ '2026-11-26 01:00:00+00', TIMESTAMPTZ '2026-11-26 09:00:00+00', 'QUA_HAN');

        INSERT INTO muon_tra.chi_tiet_phieu_muon
            (ma_chi_tiet, ma_phieu, ma_thiet_bi, tinh_trang_ban_dau, phi_tre_moi_ngay, tinh_trang_khi_tra, ket_qua_kiem_tra, ngay_gio_tra_thuc_te, ma_nv_nhan_tra, ma_khung)
        VALUES
            ('019c0000-0000-7000-8000-0000000d19f1', 'PM-261126-919001', 'D19-TB-T1', 'Còn tốt', 30000, 'Nguyên vẹn', 'NGUYEN_VEN', TIMESTAMPTZ '2026-11-27 03:00:00+00', '019c0000-0000-7000-8000-0000000d19a1', NULL),
            ('019c0000-0000-7000-8000-0000000d19f2', 'PM-261126-919001', 'D19-TB-T2', 'Còn tốt', 30000, 'Nguyên vẹn', 'NGUYEN_VEN', TIMESTAMPTZ '2026-11-27 03:00:00+00', '019c0000-0000-7000-8000-0000000d19a1', NULL),
            ('019c0000-0000-7000-8000-0000000d19f3', 'PM-261126-919001', 'D19-TB-T3', 'Còn tốt', 30000, 'Nguyên vẹn', 'NGUYEN_VEN', TIMESTAMPTZ '2026-11-27 03:00:00+00', '019c0000-0000-7000-8000-0000000d19a1', NULL),
            ('019c0000-0000-7000-8000-0000000d19f4', 'PM-261126-919001', 'D19-TB-T4', 'Còn tốt', 30000, NULL, NULL, NULL, NULL, NULL);
        """;

    private sealed class ThongBaoOutboxNem : IThongBaoOutbox
    {
        public Task GhiAsync(YeuCauGhiThongBao yeuCau, CancellationToken ct) =>
            throw new InvalidOperationException("Lỗi cố ý sau khi ghi nhận mất thiết bị.");
    }

    [CanKetNoiTestFact]
    public async Task UC09A3_LoiSauKhiGhiNhanMat_HoanTacMatDongPhieuBienBanThongBaoVaKhoaQuyen()
    {
        var dongHo = new DongHoDoi(QuaMoc30Ngay);
        await using var moi = await MoiTruongTichHopMuonTra.TaoAsync(
            NvD19,
            dongHo.UtcNow,
            false,
            dichVu =>
            {
                dichVu.AddSingleton<IClock>(dongHo);
                dichVu.AddScoped<IThongBaoOutbox>(_ => new ThongBaoOutboxNem());
            });

        try
        {
            await moi.ThucThiSqlAsync(XoaDuLieuDongD19);
            await moi.ThucThiSqlAsync(DamBaoNenD19);
            await moi.ThucThiSqlAsync(NapDuLieuDongD19);
            var db = moi.Db;
            var suaSvTruoc = await DemNhatKySuaSvAsync(db, SvD19);
            var nhatKyMatTruoc = await DemNhatKyAsync(db, "GHI_KET_QUA_KIEM_TRA", CtD19T4);
            Assert.Equal(1, await DemChiTietChuaCoKetQuaAsync(db, PmD19));

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => moi.Lay<LapBienBanHandler>().XuLyAsync(NvD19, Lenh(PmD19, Khoan(T4D19, "MAT")), Ct));

            var t4 = await DocChiTietAsync(db, T4D19);
            Assert.Null(t4.KetQua);
            Assert.Null(t4.NgayGioTra);
            Assert.Null(t4.MaNv);
            Assert.Equal("DANG_DUOC_MUON", await DocTinhTrangThietBiAsync(db, T4D19));
            Assert.Equal("QUA_HAN", await DocTrangThaiPhieuAsync(db, PmD19));
            Assert.Equal(1, await DemChiTietChuaCoKetQuaAsync(db, PmD19));
            Assert.Equal(0, await DemBienBanAsync(db, PmD19));
            Assert.Equal(
                0,
                await DemAsync(db, $"""
                    SELECT count(*)::integer AS "Value" FROM vi_pham.vi_pham WHERE ma_sv = {SvD19}
                    """));
            Assert.Equal(
                0,
                await DemAsync(db, $"""
                    SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao WHERE ma_sv_nhan = {SvD19}
                    """));
            Assert.Equal(0, await DemNhatKyAsync(db, "GHI_KET_QUA_KIEM_TRA", CtD19T4) - nhatKyMatTruoc);
            Assert.Equal("BINH_THUONG", await DocQuyenMuonAsync(db, SvD19));
            Assert.Equal(0, await DemNhatKySuaSvAsync(db, SvD19) - suaSvTruoc);
        }
        finally
        {
            await moi.ThucThiSqlAsync(XoaDuLieuDongD19);
        }
    }
}

