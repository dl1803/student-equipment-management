using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.Modules.QuyDinh.Domain;

namespace QuanLyMuonTra.Modules.QuyDinh.Application;

public sealed class LayQuyDinhMuonHandler
{
    private readonly DbContext _db;

    public LayQuyDinhMuonHandler(DbContext db)
    {
        _db = db;
    }

    public async Task<QuyDinhMuonResponse> XuLyAsync(CancellationToken ct)
    {
        var cacDong = await _db.Set<QuyDinhMuon>()
            .AsNoTracking()
            .ToListAsync(ct);

        var dsTenNhom = await _db.Database
            .SqlQuery<NhomSinhVienRow>($"SELECT ma_nhom AS \"MaNhom\", ten_nhom AS \"TenNhom\" FROM sinh_vien.nhom_sinh_vien")
            .ToDictionaryAsync(x => x.MaNhom, x => x.TenNhom, ct);

        var dsTenLoai = await _db.Database
            .SqlQuery<LoaiThietBiRow>($"SELECT ma_loai AS \"MaLoai\", ten_loai AS \"TenLoai\" FROM danh_muc.loai_thiet_bi")
            .ToDictionaryAsync(x => x.MaLoai, x => x.TenLoai, ct);

        var dsNhom = cacDong
            .GroupBy(x => x.MaNhom)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g =>
            {
                var chung = g.FirstOrDefault(x => x.MaLoai is null);
                if (chung is null || chung.SoThietBiToiDa is null)
                {
                    return null;
                }

                var tenNhom = dsTenNhom.TryGetValue(g.Key, out var ten) ? ten : g.Key;
                var ngoaiLe = g
                    .Where(x => x.MaLoai.HasValue)
                    .OrderBy(x => x.MaLoai)
                    .Select(x =>
                    {
                        var maLoai = x.MaLoai.GetValueOrDefault();
                        var tenLoai = dsTenLoai.TryGetValue(maLoai, out var tenL) ? tenL : maLoai.ToString();
                        return new NgoaiLeTheoLoaiChiTietDto(maLoai, tenLoai, x.ThoiGianMuonToiDaGio);
                    })
                    .ToList();

                return new QuyDinhNhomChiTietDto(
                    g.Key,
                    tenNhom,
                    chung.SoThietBiToiDa.Value,
                    chung.ThoiGianMuonToiDaGio,
                    ngoaiLe);
            })
            .Where(x => x is not null)
            .Cast<QuyDinhNhomChiTietDto>()
            .ToList();

        return new QuyDinhMuonResponse(dsNhom);
    }

    private sealed record NhomSinhVienRow(string MaNhom, string TenNhom);

    private sealed record LoaiThietBiRow(Guid MaLoai, string TenLoai);
}
