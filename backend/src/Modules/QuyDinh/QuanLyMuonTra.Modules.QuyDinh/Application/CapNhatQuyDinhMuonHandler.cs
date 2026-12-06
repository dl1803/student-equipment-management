using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.Modules.QuyDinh.Domain;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.QuyDinh.Application;

public sealed class CapNhatQuyDinhMuonHandler
{
    private readonly DbContext _db;

    public CapNhatQuyDinhMuonHandler(DbContext db)
    {
        _db = db;
    }

    public async Task<QuyDinhNhomChiTietDto> XuLyAsync(CapNhatQuyDinhMuonRequest yeuCau, CancellationToken ct)
    {
        var maNhom = yeuCau.MaNhom.Trim();
        var nhom = await _db.Database
            .SqlQuery<NhomSinhVienRow>($"SELECT ma_nhom AS \"MaNhom\", ten_nhom AS \"TenNhom\" FROM sinh_vien.nhom_sinh_vien WHERE ma_nhom = {maNhom}")
            .SingleOrDefaultAsync(ct)
            ?? throw new LoiNghiepVuException("KHONG_TIM_THAY", $"Không tìm thấy nhóm sinh viên {maNhom}.");

        var dsNgoaiLe = yeuCau.DsNgoaiLeTheoLoai ?? [];
        var dsMaLoai = dsNgoaiLe.Select(x => x.MaLoai).ToList();
        if (dsMaLoai.Distinct().Count() != dsMaLoai.Count)
        {
            throw new LoiNghiepVuException("DU_LIEU_KHONG_HOP_LE", "Mỗi loại thiết bị chỉ được khai báo tối đa một ngoại lệ.");
        }

        var dsTenLoai = await _db.Database
            .SqlQuery<LoaiThietBiRow>($"SELECT ma_loai AS \"MaLoai\", ten_loai AS \"TenLoai\" FROM danh_muc.loai_thiet_bi")
            .ToDictionaryAsync(x => x.MaLoai, x => x.TenLoai, ct);

        foreach (var maLoai in dsMaLoai)
        {
            if (!dsTenLoai.ContainsKey(maLoai))
            {
                throw new LoiNghiepVuException("KHONG_TIM_THAY", $"Không tìm thấy loại thiết bị {maLoai}.");
            }
        }

        var cacDongMoi = new List<QuyDinhMuon>(1 + dsNgoaiLe.Count)
        {
            QuyDinhMuon.TaoChung(maNhom, yeuCau.SoThietBiToiDa, yeuCau.ThoiGianMuonToiDaGio),
        };

        foreach (var item in dsNgoaiLe)
        {
            cacDongMoi.Add(QuyDinhMuon.TaoNgoaiLe(maNhom, item.MaLoai, item.ThoiGianMuonToiDaGio));
        }

        var giaoDichNgoai = _db.Database.CurrentTransaction;
        await using var giaoDichRieng = giaoDichNgoai is null ? await _db.Database.BeginTransactionAsync(ct) : null;

        var cacDongCu = await _db.Set<QuyDinhMuon>()
            .Where(x => x.MaNhom == maNhom)
            .ToListAsync(ct);

        _db.Set<QuyDinhMuon>().RemoveRange(cacDongCu);
        await _db.SaveChangesAsync(ct);

        _db.Set<QuyDinhMuon>().AddRange(cacDongMoi);
        await _db.SaveChangesAsync(ct);

        if (giaoDichRieng is not null)
        {
            await giaoDichRieng.CommitAsync(ct);
        }

        var ketQuaNgoaiLe = dsNgoaiLe
            .OrderBy(x => x.MaLoai)
            .Select(x => new NgoaiLeTheoLoaiChiTietDto(x.MaLoai, dsTenLoai[x.MaLoai], x.ThoiGianMuonToiDaGio))
            .ToList();

        return new QuyDinhNhomChiTietDto(
            nhom.MaNhom,
            nhom.TenNhom,
            yeuCau.SoThietBiToiDa,
            yeuCau.ThoiGianMuonToiDaGio,
            ketQuaNgoaiLe);
    }

    private sealed record NhomSinhVienRow(string MaNhom, string TenNhom);

    private sealed record LoaiThietBiRow(Guid MaLoai, string TenLoai);
}
