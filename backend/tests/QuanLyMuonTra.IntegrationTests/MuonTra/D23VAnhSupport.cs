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
}
