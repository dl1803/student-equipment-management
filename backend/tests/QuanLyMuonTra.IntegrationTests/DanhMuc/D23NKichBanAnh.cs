using System.Text;
using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.IntegrationTests.BaoCao;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.MuonTra.BanGiaoTestSupport;
using static QuanLyMuonTra.IntegrationTests.MuonTra.GhiKetQuaKiemTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.DanhMuc;

internal sealed class DongAnhKhoaLuuTru
{
    public string Bucket { get; set; } = string.Empty;

    public string KhoaLuuTru { get; set; } = string.Empty;
}

internal sealed class DongAnhGanDoiTuong
{
    public string? DoiTuongLoai { get; set; }

    public string? DoiTuongId { get; set; }

    public string? GiaiDoan { get; set; }
}

internal static class D23NKichBanAnh
{
    internal const string TbAnhNgung = "D23-TB-ANH";
    internal const string TbAnhXoa = "D23-TB-XOA";

    internal static readonly Guid LoaiX = Guid.Parse("019c0000-0000-7000-8000-0000000d14c1");

    private static readonly string[] CacLoaiBaoCao =
    [
        LoaiBaoCao.TinhTrangKho,
        LoaiBaoCao.QuaHan,
        LoaiBaoCao.HuHongMat,
        LoaiBaoCao.TanSuatMuon,
        LoaiBaoCao.ViPhamSinhVien,
        LoaiBaoCao.BaoTriThanhLy
    ];

    internal static async Task<KichBanBaoCaoThat> TaoKichBanAsync()
    {
        var kichBan = await KichBanBaoCaoThat.TaoAsync();
        try
        {
            await kichBan.ChayTraAsync();
            await kichBan.ChayBienBanVaBaoTriAsync();
            kichBan.DatGioXuat();
            return kichBan;
        }
        catch
        {
            await kichBan.DisposeAsync();
            throw;
        }
    }

    internal static ThietBiTaoMoiRequest ThietBiMoi(string ma, Guid maAnh) =>
        new(ma, LoaiX, P1, $"Thiet bi {ma}", null, null, new DateOnly(2026, 1, 5), null, null, null, null, [maAnh], 1_000_000);

    internal static async Task<Guid> TaiAnhAsync(KichBanBaoCaoThat kichBan, string giaiDoan)
    {
        using var noiDung = new MemoryStream(AnhJpeg);
        return await kichBan.Moi.Lay<IAnhService>().TaiLenAsync(giaiDoan, noiDung, Ct);
    }

    internal static Task<Guid> DocMaChiTietAsync(DbContext db, string maThietBi) =>
        db.Database.SqlQuery<Guid>($"""
            SELECT ma_chi_tiet AS "Value" FROM muon_tra.chi_tiet_phieu_muon WHERE ma_thiet_bi = {maThietBi}
            """).SingleAsync();

    internal static async Task<Guid> GanAnhChungTuAsync(KichBanBaoCaoThat kichBan, string maThietBi, string giaiDoan)
    {
        var maAnh = await TaiAnhAsync(kichBan, giaiDoan);
        var maChiTiet = await DocMaChiTietAsync(kichBan.Moi.Db, maThietBi);
        await kichBan.Moi.Lay<IAnhService>().GanAsync(
            [maAnh],
            MaDoiTuongAnh.ChiTietPhieuMuon,
            maChiTiet.ToString(),
            giaiDoan,
            Ct);
        return maAnh;
    }

    internal static Task DatThoiDiemAnhAsync(DbContext db, Guid maAnh, DateTimeOffset thoiDiem) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE luu_tru.anh_tai_len SET thoi_diem = {thoiDiem} WHERE ma_anh = {maAnh}
            """);

    internal static Task<DongAnhKhoaLuuTru> LayKhoaAnhAsync(DbContext db, Guid maAnh) =>
        db.Database.SqlQuery<DongAnhKhoaLuuTru>($"""
            SELECT bucket AS "Bucket", khoa_luu_tru AS "KhoaLuuTru" FROM luu_tru.anh_tai_len WHERE ma_anh = {maAnh}
            """).SingleAsync();

    internal static Task<DongAnhGanDoiTuong> DocGanAsync(DbContext db, Guid maAnh) =>
        db.Database.SqlQuery<DongAnhGanDoiTuong>($"""
            SELECT doi_tuong_loai AS "DoiTuongLoai", doi_tuong_id AS "DoiTuongId", giai_doan AS "GiaiDoan"
            FROM luu_tru.anh_tai_len WHERE ma_anh = {maAnh}
            """).SingleAsync();

    internal static async Task<bool> TonTaiAnhAsync(DbContext db, Guid maAnh) =>
        await DemAsync(db, $"""
            SELECT count(*)::integer AS "Value" FROM luu_tru.anh_tai_len WHERE ma_anh = {maAnh}
            """) == 1;

    internal static Task<long> DocLongAsync(DbContext db, FormattableString cauLenh) =>
        db.Database.SqlQuery<long>(cauLenh).SingleAsync();

    internal static Task<int> DemAnhMatDichAsync(DbContext db) =>
        DemAsync(db, $"""
            SELECT count(*)::integer AS "Value"
            FROM luu_tru.anh_tai_len a
            WHERE (a.doi_tuong_loai = 'THIET_BI'
                   AND NOT EXISTS (SELECT 1 FROM danh_muc.thiet_bi t WHERE t.ma_thiet_bi = a.doi_tuong_id))
               OR (a.doi_tuong_loai = 'CHI_TIET_PHIEU_MUON'
                   AND NOT EXISTS (SELECT 1 FROM muon_tra.chi_tiet_phieu_muon c WHERE c.ma_chi_tiet::text = a.doi_tuong_id))
            """);

    internal static Task<string> ChupChungTuAsync(DbContext db) =>
        db.Database.SqlQuery<string>($"""
            SELECT
                coalesce((SELECT string_agg(c.ma_thiet_bi || ':' || c.phi_tre_moi_ngay::text || ':' || coalesce(c.ket_qua_kiem_tra, '-'), '|' ORDER BY c.ma_thiet_bi)
                          FROM muon_tra.chi_tiet_phieu_muon c WHERE c.ma_thiet_bi LIKE 'D14-TB-%'), '')
                || '#' ||
                coalesce((SELECT string_agg(b.ma_bien_ban || ':' || b.ma_thiet_bi || ':' || b.loai_vi_pham || ':' || b.so_tien::text, '|' ORDER BY b.ma_bien_ban, b.ma_thiet_bi, b.loai_vi_pham)
                          FROM vi_pham.chi_tiet_bien_ban b WHERE b.ma_thiet_bi LIKE 'D14-TB-%'), '')
                AS "Value"
            """).SingleAsync();

    internal static Task<string> ChupAnhGanAsync(DbContext db) =>
        db.Database.SqlQuery<string>($"""
            SELECT coalesce(string_agg(a.ma_anh::text || ':' || a.doi_tuong_loai || ':' || a.doi_tuong_id || ':' || a.giai_doan, '|' ORDER BY a.ma_anh), '') AS "Value"
            FROM luu_tru.anh_tai_len a
            WHERE a.doi_tuong_loai IS NOT NULL AND a.nguoi_tai_len = {Nv1}
            """).SingleAsync();

    internal static async Task<string> ChupBaoCaoAsync(KichBanBaoCaoThat kichBan)
    {
        var boXuLy = kichBan.Xuat();
        var ketQua = new StringBuilder();
        foreach (var loai in CacLoaiBaoCao)
        {
            var noiDung = (await boXuLy.XuLyAsync(loai, "json", null, null, Ct)).NoiDung;
            ketQua.Append(loai).Append('=').Append(Encoding.UTF8.GetString(noiDung)).Append('\n');
        }

        return ketQua.ToString();
    }

    internal static Task<int> ChayJ9Async(KichBanBaoCaoThat kichBan)
    {
        var j9 = kichBan.Moi.Lay<IEnumerable<IJob>>().Single(j => j.MaJob == "J9");
        return j9.ChayAsync(Ct);
    }
}
