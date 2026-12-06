using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

internal sealed class DongAnhD23V
{
    public string? DoiTuongLoai { get; set; }

    public string? DoiTuongId { get; set; }

    public string? GiaiDoan { get; set; }

    public string Bucket { get; set; } = string.Empty;

    public string KhoaLuuTru { get; set; } = string.Empty;
}

internal static class D23VAnhSupport
{
    internal static async Task<Guid> TaiAnhD23VAsync(MoiTruongTichHopMuonTra moi, string giaiDoan)
    {
        using var noiDung = new MemoryStream(GhiKetQuaKiemTraTestSupport.AnhJpeg);
        return await moi.Lay<IAnhService>().TaiLenAsync(giaiDoan, noiDung, CancellationToken.None);
    }

    internal static Task<DongAnhD23V> DocAnhD23VAsync(DbContext db, Guid maAnh) =>
        db.Database.SqlQuery<DongAnhD23V>($"""
            SELECT doi_tuong_loai AS "DoiTuongLoai", doi_tuong_id AS "DoiTuongId", giai_doan AS "GiaiDoan",
                   bucket AS "Bucket", khoa_luu_tru AS "KhoaLuuTru"
            FROM luu_tru.anh_tai_len WHERE ma_anh = {maAnh}
            """).SingleAsync();

    internal static readonly DateTimeOffset MocRatCu = new(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);

    internal static Task<int> DatThoiDiemAnhD23VAsync(DbContext db, Guid maAnh, DateTimeOffset thoiDiem) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE luu_tru.anh_tai_len SET thoi_diem = {thoiDiem} WHERE ma_anh = {maAnh}
            """);

    internal static async Task<bool> TonTaiAnhD23VAsync(DbContext db, Guid maAnh) =>
        await db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM luu_tru.anh_tai_len WHERE ma_anh = {maAnh}
            """).SingleAsync() == 1;

    internal static Task<int> ChayJ9D23VAsync(MoiTruongTichHopMuonTra moi) =>
        moi.Lay<IEnumerable<IJob>>().Single(j => j.MaJob == "J9").ChayAsync(CancellationToken.None);

    internal static Task<int> DemAnhMatDichD23VAsync(DbContext db, Guid nguoiTai) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value"
            FROM luu_tru.anh_tai_len a
            WHERE a.nguoi_tai_len = {nguoiTai}
              AND a.doi_tuong_loai = 'CHI_TIET_PHIEU_MUON'
              AND NOT EXISTS (
                  SELECT 1 FROM muon_tra.chi_tiet_phieu_muon c WHERE c.ma_chi_tiet::text = a.doi_tuong_id)
            """).SingleAsync();
}
