using Microsoft.AspNetCore.Mvc;
using QuanLyMuonTra.Api.Auth;
using QuanLyMuonTra.Api.NgonNgu;
using QuanLyMuonTra.Modules.ThongBao.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Api.SinhVien;

public static class SinhVienEndpoints
{
    public static IEndpointRouteBuilder MapSinhVienEndpoints(this IEndpointRouteBuilder duongDan)
    {
        duongDan.MapGet("/api/v1/sv/toi", async (
                HttpContext httpContext,
                [FromServices] ICurrentUser nguoiDung,
                [FromServices] LayHoSoSinhVienHandler boXuLy,
                CancellationToken ct) =>
            {
                var maSv = nguoiDung.MaSv
                    ?? throw new LoiNghiepVuException("CHUA_XAC_THUC", "Thiếu thông tin sinh viên đăng nhập.");
                var hoSo = await boXuLy.XuLyAsync(maSv, 0, ct)
                    ?? throw new LoiNghiepVuException("CHUA_XAC_THUC", "Hồ sơ sinh viên không tồn tại.");

                return Results.Ok(BoDichLyDoF04.Dich(hoSo, httpContext.LayNgonNgu()));
            })
            .RequireAuthorization(ChinhSach.SinhVien);

        duongDan.MapGet("/api/v1/sv/thong-bao", async (
                HttpContext httpContext,
                [FromServices] ICurrentUser nguoiDung,
                [FromServices] DsThongBaoSvHandler boXuLy,
                CancellationToken ct,
                [FromQuery] int trang = 1,
                [FromQuery] int kichThuoc = 20) =>
            {
                var maSv = nguoiDung.MaSv
                    ?? throw new LoiNghiepVuException("CHUA_XAC_THUC", "Thiếu thông tin sinh viên đăng nhập.");

                return Results.Ok(await boXuLy.XuLyAsync(maSv, trang, kichThuoc, httpContext.LayNgonNgu(), ct));
            })
            .RequireAuthorization(ChinhSach.SinhVien);

        duongDan.MapGet("/api/v1/quay/sinh-vien/the/{maThe}", async (
                HttpContext httpContext,
                string maThe,
                [FromServices] LayHoSoSinhVienHandler boXuLy,
                CancellationToken ct) =>
            {
                var hoSo = await boXuLy.XuLyAsync(maThe, LayHoSoSinhVienHandler.SoThietBiMuonThemKhiQuetThe, ct)
                    ?? throw new LoiNghiepVuException("KHONG_TIM_THAY", "Không tìm thấy sinh viên theo mã thẻ.");

                return Results.Ok(BoDichLyDoF04.Dich(hoSo, httpContext.LayNgonNgu()));
            })
            .RequireAuthorization(ChinhSach.NhanVien);

        return duongDan;
    }
}

