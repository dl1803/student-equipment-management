using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuanLyMuonTra.Modules.TaiKhoan.Contracts;
using QuanLyMuonTra.Modules.ThongBao.Application;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.ThongBao.Infrastructure;

public sealed class ThongBaoOutbox(
    DbContext db,
    IClock dongHo,
    INhanVienEmailReader emailNhanVien,
    TuyChonEmailThongBao? tuyChonEmail = null,
    ILogger<ThongBaoOutbox>? nhatKy = null) : IThongBaoOutbox
{
    private const string KenhUngDung = "UNG_DUNG";
    private const string KenhEmail = "EMAIL";
    private const string ChoGui = "CHO_GUI";
    private const string DaGui = "DA_GUI";

    private readonly TuyChonEmailThongBao _tuyChonEmail = tuyChonEmail ?? new TuyChonEmailThongBao();

    public async Task GhiAsync(YeuCauGhiThongBao yeuCau, CancellationToken ct)
    {
        var maSv = string.IsNullOrWhiteSpace(yeuCau.MaSvNhan) ? null : yeuCau.MaSvNhan.Trim();
        var khoaTrungLap = string.IsNullOrWhiteSpace(yeuCau.KhoaTrungLap) ? null : yeuCau.KhoaTrungLap.Trim();
        var doiTuongLoai = string.IsNullOrWhiteSpace(yeuCau.DoiTuongLoai) ? null : yeuCau.DoiTuongLoai.Trim();
        var doiTuongId = string.IsNullOrWhiteSpace(yeuCau.DoiTuongId) ? null : yeuCau.DoiTuongId.Trim();

        var coSv = maSv is not null;
        var coNv = yeuCau.MaNvNhan is not null;
        if (coSv == coNv)
        {
            throw new ArgumentException("Thông báo phải có đúng một người nhận: sinh viên hoặc nhân viên.", nameof(yeuCau));
        }

        if ((doiTuongLoai is null) != (doiTuongId is null))
        {
            throw new ArgumentException("Đối tượng nguồn phải có đủ loại và mã, hoặc bỏ trống cả hai.", nameof(yeuCau));
        }

        var noiDungVi = MauThongBao.TaoNoiDungUngDung(yeuCau.LoaiThongBao, yeuCau.DuLieu, NgonNguUngDung.Vi);
        string? noiDungEn = null;
        try
        {
            noiDungEn = MauThongBao.TaoNoiDungUngDung(yeuCau.LoaiThongBao, yeuCau.DuLieu, NgonNguUngDung.En);
        }
        catch (LoiTaiNguyenNgonNguException)
        {
            nhatKy?.LogWarning(
                "Thiếu tài nguyên tiếng Anh cho loại thông báo {LoaiThongBao}; lưu bản tiếng Việt.",
                yeuCau.LoaiThongBao);
        }

        if (db.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException("Ghi thông báo phải nằm trong giao dịch của thao tác nghiệp vụ.");
        }

        await ChenUngDungAsync(yeuCau.LoaiThongBao, maSv, yeuCau.MaNvNhan, khoaTrungLap, doiTuongLoai, doiTuongId, noiDungVi, noiDungEn, ct);

        var coEmailNguoiNhan = coSv || await CoEmailNhanVienAsync(yeuCau.MaNvNhan!.Value, ct);
        if (!coEmailNguoiNhan)
        {
            return;
        }

        var ngonNguEmail = NgonNguUngDung.Vi;
        if (_tuyChonEmail.BatEmailTheoTuyChon && noiDungEn is not null)
        {
            ngonNguEmail = await LayTuyChonNgonNguNguoiNhanAsync(maSv, yeuCau.MaNvNhan, ct);
        }

        string tieuDeEmail;
        string noiDungEmailVanBan;
        if (ngonNguEmail == NgonNguUngDung.En && noiDungEn is not null)
        {
            try
            {
                tieuDeEmail = MauThongBao.TieuDe(yeuCau.LoaiThongBao, NgonNguUngDung.En);
                noiDungEmailVanBan = noiDungEn;
            }
            catch (LoiTaiNguyenNgonNguException)
            {
                nhatKy?.LogWarning(
                    "Thiếu tiêu đề email tiếng Anh cho loại thông báo {LoaiThongBao}; chuyển sang tiếng Việt.",
                    yeuCau.LoaiThongBao);
                ngonNguEmail = NgonNguUngDung.Vi;
                tieuDeEmail = MauThongBao.TieuDe(yeuCau.LoaiThongBao, NgonNguUngDung.Vi);
                noiDungEmailVanBan = noiDungVi;
            }
        }
        else
        {
            ngonNguEmail = NgonNguUngDung.Vi;
            tieuDeEmail = MauThongBao.TieuDe(yeuCau.LoaiThongBao, NgonNguUngDung.Vi);
            noiDungEmailVanBan = noiDungVi;
        }

        var noiDungEmailHtml = MauThongBao.MaHoaNoiDungEmailHtml(noiDungEmailVanBan);
        await ChenEmailAsync(
            yeuCau.LoaiThongBao,
            maSv,
            yeuCau.MaNvNhan,
            khoaTrungLap,
            doiTuongLoai,
            doiTuongId,
            noiDungEmailHtml,
            ngonNguEmail.LayMa(),
            tieuDeEmail,
            ct);
    }

    private async Task<bool> CoEmailNhanVienAsync(Guid maNv, CancellationToken ct) =>
        await emailNhanVien.LayEmailAsync(maNv, ct) is not null;

    private async Task<NgonNguUngDung> LayTuyChonNgonNguNguoiNhanAsync(string? maSv, Guid? maNv, CancellationToken ct)
    {
        string? maNgonNgu;
        if (maSv is not null)
        {
            maNgonNgu = await db.Database
                .SqlQuery<string>($"""
                    SELECT ngon_ngu AS "Value"
                    FROM thong_bao.tuy_chon_ngon_ngu
                    WHERE ma_sv = {maSv}
                    LIMIT 1
                    """)
                .SingleOrDefaultAsync(ct);
        }
        else
        {
            var maNguoiDung = maNv!.Value;
            maNgonNgu = await db.Database
                .SqlQuery<string>($"""
                    SELECT ngon_ngu AS "Value"
                    FROM thong_bao.tuy_chon_ngon_ngu
                    WHERE ma_nguoi_dung = {maNguoiDung}
                    LIMIT 1
                    """)
                .SingleOrDefaultAsync(ct);
        }

        return maNgonNgu == NgonNguUngDungExtensions.MaEn
            ? NgonNguUngDung.En
            : NgonNguUngDung.Vi;
    }

    private Task<int> ChenUngDungAsync(
        string loaiThongBao,
        string? maSvNhan,
        Guid? maNvNhan,
        string? khoaTrungLap,
        string? doiTuongLoai,
        string? doiTuongId,
        string noiDung,
        string? noiDungEn,
        CancellationToken ct)
    {
        var bayGio = dongHo.UtcNow;

        return db.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO thong_bao.thong_bao
                (ma_thong_bao, loai_thong_bao, noi_dung, noi_dung_en, kenh_gui, thoi_diem_gui, ma_sv_nhan, ma_nv_nhan,
                 trang_thai_gui, so_lan_thu, khoa_trung_lap, doi_tuong_loai, doi_tuong_id)
            VALUES
                ({Guid.CreateVersion7()}, {loaiThongBao}, {noiDung}, {noiDungEn}, {KenhUngDung}, {bayGio}, {maSvNhan}, {maNvNhan},
                 {DaGui}, 0, {khoaTrungLap}, {doiTuongLoai}, {doiTuongId})
            ON CONFLICT (khoa_trung_lap, kenh_gui) WHERE khoa_trung_lap IS NOT NULL DO NOTHING
            """,
            ct);
    }

    private Task<int> ChenEmailAsync(
        string loaiThongBao,
        string? maSvNhan,
        Guid? maNvNhan,
        string? khoaTrungLap,
        string? doiTuongLoai,
        string? doiTuongId,
        string noiDungEmailHtml,
        string ngonNguEmail,
        string tieuDeEmail,
        CancellationToken ct)
    {
        var bayGio = dongHo.UtcNow;

        return db.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO thong_bao.thong_bao
                (ma_thong_bao, loai_thong_bao, noi_dung, kenh_gui, thoi_diem_gui, ma_sv_nhan, ma_nv_nhan,
                 trang_thai_gui, so_lan_thu, khoa_trung_lap, doi_tuong_loai, doi_tuong_id,
                 ngon_ngu_email, tieu_de_email)
            VALUES
                ({Guid.CreateVersion7()}, {loaiThongBao}, {noiDungEmailHtml}, {KenhEmail}, {bayGio}, {maSvNhan}, {maNvNhan},
                 {ChoGui}, 0, {khoaTrungLap}, {doiTuongLoai}, {doiTuongId},
                 {ngonNguEmail}, {tieuDeEmail})
            ON CONFLICT (khoa_trung_lap, kenh_gui) WHERE khoa_trung_lap IS NOT NULL DO NOTHING
            """,
            ct);
    }
}
