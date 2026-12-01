using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.IntegrationTests.Anh;
using QuanLyMuonTra.SharedKernel;
using DongHoDoi = QuanLyMuonTra.IntegrationTests.MuonTra.JobMuonTraTestSupport.DongHoDoi;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

internal static class DuLieuD18V
{
    public const string TenTep = "D18-V-du-lieu-thu.sql";
    public const string YcA = "YC-261130-928001";
    public const string YcC = "YC-261130-928003";
    public const string YcE1 = "YC-261130-928021";
    public const string YcI1 = "YC-261130-928022";
    public const string YcD1 = "YC-261130-928011";
    public const string YcD2 = "YC-261130-928012";
    public const string YcD3 = "YC-261130-928013";
    public const string YcD4 = "YC-261130-928014";
    public const string DkA1 = "DK-261130-928001";
    public const string DkA2 = "DK-261130-928002";
    public const string DkA3 = "DK-261130-928003";
    public const string DkB1 = "DK-261130-928011";
    public const string DkB2 = "DK-261130-928012";
    public const string DkB3 = "DK-261130-928013";
    public const string DkD1 = "DK-261130-928021";
    public const string DkD2 = "DK-261130-928022";
    public const string DkD3 = "DK-261130-928023";
    public const string DkD4 = "DK-261130-928024";
    public const string DkD5 = "DK-261130-928025";
    public const string DkF1 = "DK-261130-928031";
    public const string DkF2 = "DK-261130-928032";
    public const string DkG1 = "DK-261130-928041";
    public const string DkG2 = "DK-261130-928042";
    public const string DkH1 = "DK-261130-928051";
    public const string DkH2 = "DK-261130-928052";
    public const string DkI1 = "DK-261130-928061";
    public const string SvDkF1 = "D18V-SV-R2";
    public const string ThietBiE1 = "D18V-TB-E1";

    public static readonly Guid Nv = Guid.Parse("019c0000-0000-7000-8000-0d180a000001");
    public static readonly Guid P1 = Guid.Parse("019c0000-0000-7000-8000-0d180b000001");
    public static readonly Guid LoaiX = Guid.Parse("019c0000-0000-7000-8000-0d180c000001");
    public static readonly Guid LoaiY = Guid.Parse("019c0000-0000-7000-8000-0d180c000002");
    public static readonly Guid LoaiZ = Guid.Parse("019c0000-0000-7000-8000-0d180c000003");
    public static readonly Guid LoaiF = Guid.Parse("019c0000-0000-7000-8000-0d180c000006");
    public static readonly Guid LoaiG = Guid.Parse("019c0000-0000-7000-8000-0d180c000007");

    public static readonly DateTimeOffset HanGiuCho = new(2026, 11, 30, 2, 30, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset BayGio = new(2026, 11, 30, 3, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset TruocHan = HanGiuCho.AddSeconds(-1);
    public static readonly DateTimeOffset SauHan = HanGiuCho.AddSeconds(1);

    public const string XoaTatCa = """
        DELETE FROM thong_bao.thong_bao WHERE ma_sv_nhan LIKE 'D18V-SV-%';
        DELETE FROM vi_pham.vi_pham WHERE ma_sv LIKE 'D18V-SV-%';
        DELETE FROM muon_tra.chi_tiet_phieu_muon WHERE ma_thiet_bi LIKE 'D18V-TB-%';
        DELETE FROM muon_tra.phieu_muon WHERE ma_sv LIKE 'D18V-SV-%';
        DELETE FROM muon_tra.dang_ky_cho WHERE ma_sv LIKE 'D18V-SV-%';
        DELETE FROM muon_tra.chi_tiet_yeu_cau_muon WHERE ma_yeu_cau LIKE 'YC-261130-928%';
        DELETE FROM muon_tra.phieu_yeu_cau_muon WHERE ma_sv LIKE 'D18V-SV-%';
        DELETE FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi LIKE 'D18V-TB-%';
        DELETE FROM danh_muc.thiet_bi WHERE ma_thiet_bi LIKE 'D18V-TB-%';
        DELETE FROM sinh_vien.sinh_vien WHERE ma_sv LIKE 'D18V-SV-%';
        DELETE FROM quy_dinh.quy_dinh_muon WHERE ma_nhom = 'D18V-NHOM';
        DELETE FROM sinh_vien.nhom_sinh_vien WHERE ma_nhom = 'D18V-NHOM';
        """;

    public static Task<MoiTruongTichHopMuonTra> TaoMoiTruongAsync(bool hoanTacCuoiTest, DongHoDoi dongHo) =>
        MoiTruongTichHopMuonTra.TaoAsync(Nv, dongHo.UtcNow, hoanTacCuoiTest, dichVu =>
        {
            dichVu.AddSingleton<IClock>(dongHo);
            dichVu.AddSingleton<ICurrentUser>(new NguoiDungGia(null));
        });

    public static Task<string> TrangThaiYeuCauAsync(DbContext db, string maYeuCau) =>
        db.Database.SqlQuery<string>($"""
            SELECT trang_thai AS "Value" FROM muon_tra.phieu_yeu_cau_muon WHERE ma_yeu_cau = {maYeuCau}
            """).SingleAsync();

    public static Task<DongDangKyKiemTra> DocDangKyAsync(DbContext db, string maDangKy) =>
        db.Database.SqlQuery<DongDangKyKiemTra>($"""
            SELECT trang_thai AS "TrangThai", so_thu_tu_cho AS "SoThuTuCho", han_giu_cho AS "HanGiuCho"
            FROM muon_tra.dang_ky_cho
            WHERE ma_dang_ky = {maDangKy}
            """).SingleAsync();

    public static Task<string> TinhTrangThietBiAsync(DbContext db, string maThietBi) =>
        db.Database.SqlQuery<string>($"""
            SELECT tinh_trang AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {maThietBi}
            """).SingleAsync();

    public static Task<int> DemPhieuMuonTheoYeuCauAsync(DbContext db, string maYeuCau) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM muon_tra.phieu_muon WHERE ma_yeu_cau = {maYeuCau}
            """).SingleAsync();

    public static Task<int> DemViPhamNguonAsync(DbContext db, string maNguon) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM vi_pham.vi_pham
            WHERE loai_vi_pham = 'KHONG_DEN_NHAN' AND (ma_yeu_cau = {maNguon} OR ma_dang_ky = {maNguon})
            """).SingleAsync();

    public static Task<int> DemViPhamSvAsync(DbContext db) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM vi_pham.vi_pham WHERE ma_sv LIKE 'D18V-SV-%'
            """).SingleAsync();

    public static Task<int> DemViPhamTheoMauAsync(DbContext db, string mauYeuCau, string mauDangKy) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM vi_pham.vi_pham
            WHERE ma_yeu_cau LIKE {mauYeuCau} OR ma_dang_ky LIKE {mauDangKy}
            """).SingleAsync();

    public static Task<int> DemNhatKyViPhamHeThongAsync(DbContext db, string maNguon) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value"
            FROM nhat_ky.nhat_ky_he_thong n
            JOIN vi_pham.vi_pham v ON n.doi_tuong_id = v.ma_vi_pham::text
            WHERE n.thao_tac = 'GHI_VI_PHAM_KHONG_DEN_NHAN'
              AND n.ma_nguoi_dung IS NULL AND n.ma_sv IS NULL
              AND (v.ma_yeu_cau = {maNguon} OR v.ma_dang_ky = {maNguon})
            """).SingleAsync();

    public static Task<int> DemThongBaoGiuChoAsync(DbContext db, string maDangKy)
    {
        var khoa = $"GIU_CHO:{maDangKy}";

        return db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao WHERE khoa_trung_lap = {khoa}
            """).SingleAsync();
    }

    public static Task<int> DemThongBaoGiuChoTatCaAsync(DbContext db) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao
            WHERE khoa_trung_lap LIKE 'GIU_CHO:DK-261130-928%'
            """).SingleAsync();
}
