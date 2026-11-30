using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.Infrastructure.Persistence;

namespace QuanLyMuonTra.IntegrationTests.ViPham;

internal sealed record PhieuHuHong(string MaPhieu, string MaThietBi);

internal static class ViPhamTichHopDuLieu
{
    public const string TienToSv = "KT18-SV-";
    public const string TienToThietBi = "KT18-TB-";
    public const string TienToPhieu = "PM-999990-";
    public const string TienToBienBan = "BB-999990-";
    public const long TongTienBienBan = 250000;

    public static readonly DateTimeOffset BayGio = new(2026, 11, 28, 3, 0, 0, TimeSpan.Zero);

    public static readonly Guid PhongA = Guid.Parse("019c0000-0000-7000-8000-0000000d18c1");
    public static readonly Guid PhongB = Guid.Parse("019c0000-0000-7000-8000-0000000d18c2");
    public static readonly Guid LoaiThietBi = Guid.Parse("019c0000-0000-7000-8000-0000000d18d1");
    public static readonly Guid KhungPhat = Guid.Parse("019c0000-0000-7000-8000-0000000d18e1");
    public static readonly Guid NhanVienA1 = Guid.Parse("019c0000-0000-7000-8000-0000000d18a1");
    public static readonly Guid NhanVienA2 = Guid.Parse("019c0000-0000-7000-8000-0000000d18a2");
    public static readonly Guid NhanVienB = Guid.Parse("019c0000-0000-7000-8000-0000000d18b1");
    public static readonly Guid QuanTri = Guid.Parse("019c0000-0000-7000-8000-0000000d18f1");

    public static string MaSv(string hau) => $"{TienToSv}{hau}";

    public static async Task DamBaoNenCoDinhAsync(AppDbContext db)
    {
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO danh_muc.phong_thiet_bi (ma_phong, ten_phong, co_so)
            VALUES ({PhongA}, 'Phong KT18 A', 'CS1'), ({PhongB}, 'Phong KT18 B', 'CS1')
            ON CONFLICT DO NOTHING
            """);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO danh_muc.loai_thiet_bi (ma_loai, ten_loai, chu_ky_bao_tri, phi_tre_moi_ngay)
            VALUES ({LoaiThietBi}, 'Loai KT18', 180, 50000)
            ON CONFLICT DO NOTHING
            """);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO quy_dinh.khung_phat (ma_khung, ten_khung, ty_le_phan_tram)
            VALUES ({KhungPhat}, 'Khung KT18', 12.5)
            ON CONFLICT DO NOTHING
            """);

        await ThemNguoiDungAsync(db, NhanVienA1, "kt18-nv-a1");
        await ThemNguoiDungAsync(db, NhanVienA2, "kt18-nv-a2");
        await ThemNguoiDungAsync(db, NhanVienB, "kt18-nv-b1");
        await ThemNguoiDungAsync(db, QuanTri, "kt18-qt-1");

        await ThemNhanVienQuanLyAsync(db, NhanVienA1, "KT18-NV-A1");
        await ThemNhanVienQuanLyAsync(db, NhanVienA2, "KT18-NV-A2");
        await ThemNhanVienQuanLyAsync(db, NhanVienB, "KT18-NV-B1");
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO tai_khoan.quan_tri_vien (ma_nguoi_dung, ma_qt)
            VALUES ({QuanTri}, 'KT18-QT-1')
            ON CONFLICT DO NOTHING
            """);

        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO tai_khoan.nhan_vien_phong (ma_nguoi_dung, ma_phong)
            VALUES ({NhanVienA1}, {PhongA}), ({NhanVienA2}, {PhongA}), ({NhanVienB}, {PhongB})
            ON CONFLICT DO NOTHING
            """);
    }

    public static async Task TrongGiaoDichAsync(AppDbContext db, Func<Task> viec)
    {
        await using var giaoDich = await db.Database.BeginTransactionAsync();
        await viec();
        await giaoDich.CommitAsync();
    }

    public static async Task TaoSinhVienAsync(AppDbContext db, string maSv, string trangThaiQuyenMuon)
    {
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO sinh_vien.sinh_vien
                (ma_sv, ho_ten, email, ma_nhom, han_the, trang_thai_hoc, hoc_ky, trang_thai_quyen_muon)
            VALUES
                ({maSv}, 'SV kiem thu D18', 'kt18@example.com', 'DAI_HOC', DATE '2030-01-01',
                 'DANG_HOC', 'HK1', {trangThaiQuyenMuon})
            """);
    }

    public static async Task<PhieuHuHong> TaoPhieuHuHongAsync(
        AppDbContext db,
        string maSv,
        string hau,
        int soThuTu,
        Guid maPhong)
    {
        var maPhieu = $"{TienToPhieu}{hau}{soThuTu}";
        var maThietBi = $"{TienToThietBi}{hau}-{soThuTu}";
        var hanTra = BayGio.AddDays(-3);

        await ViPhamDuLieuThu.TaoThietBiAsync(db, maThietBi, LoaiThietBi, maPhong, 2000000);
        await ViPhamDuLieuThu.TaoPhieuAsync(db, maPhieu, maSv, NhanVienA1, hanTra);
        await ViPhamDuLieuThu.ThemChiTietPhieuAsync(
            db, maPhieu, maThietBi, 50000, "HU_HONG", "Vo man hinh", hanTra.AddHours(-1), NhanVienA1, KhungPhat);

        return new PhieuHuHong(maPhieu, maThietBi);
    }

    public static async Task<string> TaoBienBanChuaNopAsync(
        AppDbContext db,
        string maSv,
        PhieuHuHong phieu,
        string hau,
        int soThuTu)
    {
        var maBienBan = $"{TienToBienBan}{hau}{soThuTu}";

        await ViPhamDuLieuThu.TaoBienBanAsync(db, maBienBan, phieu.MaPhieu, NhanVienA1, TongTienBienBan, BayGio);
        await ViPhamDuLieuThu.ThemChiTietBienBanAsync(
            db, maBienBan, phieu.MaPhieu, phieu.MaThietBi, "HU_HONG", null, TongTienBienBan, KhungPhat);
        await ViPhamDuLieuThu.ThemViPhamAsync(db, maSv, "HU_HONG", BayGio, maBienBan, null);

        return maBienBan;
    }

    public static async Task XoaDuLieuThuAsync(AppDbContext db)
    {
        await using var giaoDich = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync("""
            DELETE FROM thong_bao.thong_bao WHERE ma_sv_nhan LIKE 'KT18-SV-%';
            DELETE FROM vi_pham.vi_pham WHERE ma_sv LIKE 'KT18-SV-%';
            DELETE FROM vi_pham.chi_tiet_bien_ban WHERE ma_phieu_muon LIKE 'PM-999990-%';
            DELETE FROM vi_pham.bien_ban_vi_pham WHERE ma_phieu_muon LIKE 'PM-999990-%';
            DELETE FROM muon_tra.chi_tiet_phieu_muon WHERE ma_phieu LIKE 'PM-999990-%';
            DELETE FROM muon_tra.phieu_muon WHERE ma_phieu LIKE 'PM-999990-%';
            DELETE FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi LIKE 'KT18-TB-%';
            DELETE FROM danh_muc.thiet_bi WHERE ma_thiet_bi LIKE 'KT18-TB-%';
            DELETE FROM sinh_vien.sinh_vien WHERE ma_sv LIKE 'KT18-SV-%';
            """);
        await giaoDich.CommitAsync();
    }

    private static Task<int> ThemNguoiDungAsync(AppDbContext db, Guid maNguoiDung, string tenDangNhap)
    {
        return db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO tai_khoan.nguoi_dung_he_thong (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten)
            VALUES ({maNguoiDung}, {tenDangNhap}, 'khong-dung', 'Tai khoan kiem thu D18')
            ON CONFLICT DO NOTHING
            """);
    }

    private static Task<int> ThemNhanVienQuanLyAsync(AppDbContext db, Guid maNguoiDung, string maNv)
    {
        return db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO tai_khoan.nhan_vien_quan_ly (ma_nguoi_dung, ma_nv)
            VALUES ({maNguoiDung}, {maNv})
            ON CONFLICT DO NOTHING
            """);
    }
}

