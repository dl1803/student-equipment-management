using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.ThongBao.Application;

public sealed class DsThongBaoSvHandler(DbContext db)
{
    public Task<KetQuaPhanTrang<ThongBaoDto>> XuLyAsync(string maSv, int trang, int kichThuoc, CancellationToken ct) =>
        XuLyAsync(maSv, trang, kichThuoc, NgonNguUngDung.Vi, ct);

    public async Task<KetQuaPhanTrang<ThongBaoDto>> XuLyAsync(
        string maSv,
        int trang,
        int kichThuoc,
        NgonNguUngDung ngonNgu,
        CancellationToken ct)
    {
        PhanTrang.KiemTra(trang, kichThuoc);

        var goc = db.Database.SqlQuery<DongThongBao>($"""
            SELECT ma_thong_bao AS "MaThongBao", loai_thong_bao AS "LoaiThongBao", noi_dung AS "NoiDung",
                   noi_dung_en AS "NoiDungEn", thoi_diem_gui AS "ThoiDiemGui",
                   doi_tuong_loai AS "DoiTuongLoai", doi_tuong_id AS "DoiTuongId"
            FROM thong_bao.thong_bao
            WHERE ma_sv_nhan = {maSv} AND kenh_gui = 'UNG_DUNG'
            """);

        var tongSo = await goc.CountAsync(ct);
        var batDau = PhanTrang.ViTriBatDau(trang, kichThuoc);
        if (batDau >= tongSo)
        {
            return PhanTrang.Rong<ThongBaoDto>(tongSo, trang, kichThuoc);
        }

        var cacDong = await goc
            .OrderByDescending(d => d.ThoiDiemGui)
            .ThenBy(d => d.MaThongBao)
            .Skip((int)batDau)
            .Take(kichThuoc)
            .ToListAsync(ct);

        var danhSach = cacDong
            .Select(d =>
            {
                var dungEn = ngonNgu == NgonNguUngDung.En && !string.IsNullOrWhiteSpace(d.NoiDungEn);
                var noiDung = dungEn ? d.NoiDungEn! : d.NoiDung;
                var ngonNguNoiDung = dungEn ? NgonNguUngDungExtensions.MaEn : NgonNguUngDungExtensions.MaVi;

                return new ThongBaoDto(
                    d.MaThongBao,
                    d.LoaiThongBao,
                    noiDung,
                    ngonNguNoiDung,
                    d.ThoiDiemGui,
                    d.DoiTuongLoai,
                    d.DoiTuongId);
            })
            .ToList();

        return new KetQuaPhanTrang<ThongBaoDto>(tongSo, trang, kichThuoc, danhSach);
    }

    public sealed class DongThongBao
    {
        public Guid MaThongBao { get; set; }

        public string LoaiThongBao { get; set; } = string.Empty;

        public string NoiDung { get; set; } = string.Empty;

        public string? NoiDungEn { get; set; }

        public DateTimeOffset ThoiDiemGui { get; set; }

        public string? DoiTuongLoai { get; set; }

        public string? DoiTuongId { get; set; }
    }
}
