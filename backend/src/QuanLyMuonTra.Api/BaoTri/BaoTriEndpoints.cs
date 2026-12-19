using Microsoft.AspNetCore.Mvc;
using QuanLyMuonTra.Api.Auth;
using QuanLyMuonTra.Modules.BaoTri.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Api.BaoTri;

public static class BaoTriEndpoints
{
    public static IEndpointRouteBuilder MapBaoTriEndpoints(this IEndpointRouteBuilder duongDan)
    {
        var nhomQuayBaoTri = duongDan.MapGroup("/api/v1/quay/bao-tri")
            .RequireAuthorization(ChinhSach.NhanVien);

        nhomQuayBaoTri.MapGet("/den-han", async (
                [FromQuery] Guid? maPhong,
                [FromServices] ICurrentUser nguoiDung,
                [FromServices] DsThietBiDenHanBaoTriHandler boXuLy,
                CancellationToken ct,
                [FromQuery] int trang = 1,
                [FromQuery] int kichThuoc = 20) =>
                Results.Ok(await boXuLy.XuLyAsync(LayMaNguoiDung(nguoiDung), maPhong, trang, kichThuoc, ct)));

        nhomQuayBaoTri.MapGet("/cho-tiep-nhan-sua-chua", async (
                [FromQuery] Guid? maPhong,
                [FromServices] ICurrentUser nguoiDung,
                [FromServices] DsChoTiepNhanSuaChuaHandler boXuLy,
                CancellationToken ct,
                [FromQuery] int trang = 1,
                [FromQuery] int kichThuoc = 20) =>
                Results.Ok(await boXuLy.XuLyAsync(LayMaNguoiDung(nguoiDung), maPhong, trang, kichThuoc, ct)));

        nhomQuayBaoTri.MapGet("/dang-mo", async (
                [FromQuery] Guid? maPhong,
                [FromServices] ICurrentUser nguoiDung,
                [FromServices] DsBaoTriDangMoHandler boXuLy,
                CancellationToken ct,
                [FromQuery] int trang = 1,
                [FromQuery] int kichThuoc = 20) =>
                Results.Ok(await boXuLy.XuLyAsync(LayMaNguoiDung(nguoiDung), maPhong, trang, kichThuoc, ct)));

        duongDan.MapPost("/api/v1/quay/bao-tri", async (
                LapBaoTriRequest yeuCau,
                [FromServices] ICurrentUser nguoiDung,
                [FromServices] LapBaoTriHandler boXuLy,
                CancellationToken ct) =>
            {
                var baoTri = await boXuLy.XuLyAsync(LayMaNguoiDung(nguoiDung), yeuCau, ct);
                return Results.Created($"/api/v1/quay/bao-tri/{baoTri.MaBaoTri}", baoTri);
            })
            .RequireAuthorization(ChinhSach.NhanVien);

        nhomQuayBaoTri.MapPost("/{ma:guid}/hoan-thanh", async (
                Guid ma,
                HoanThanhBaoTriRequest yeuCau,
                [FromServices] ICurrentUser nguoiDung,
                [FromServices] HoanThanhBaoTriHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(LayMaNguoiDung(nguoiDung), ma, yeuCau, ct)));

        var nhomQuanTri = duongDan.MapGroup("/api/v1/quan-tri")
            .RequireAuthorization(ChinhSach.QuanTri);

        nhomQuanTri.MapGet("/thanh-ly/cho-quyet-dinh", async (
                [FromServices] DsChoQuyetDinhThanhLyHandler boXuLy,
                CancellationToken ct,
                [FromQuery] int trang = 1,
                [FromQuery] int kichThuoc = 20) =>
                Results.Ok(await boXuLy.XuLyAsync(trang, kichThuoc, ct)));

        nhomQuanTri.MapPost("/quyet-dinh-thanh-ly", async (
                LapQuyetDinhThanhLyRequest yeuCau,
                [FromServices] ICurrentUser nguoiDung,
                [FromServices] LapQuyetDinhThanhLyHandler boXuLy,
                CancellationToken ct) =>
            {
                var quyetDinh = await boXuLy.XuLyAsync(LayMaNguoiDung(nguoiDung), yeuCau, ct);
                return Results.Created($"/api/v1/quan-tri/quyet-dinh-thanh-ly/{quyetDinh.MaQuyetDinh}", quyetDinh);
            });

        return duongDan;
    }

    private static Guid LayMaNguoiDung(ICurrentUser nguoiDung)
        => nguoiDung.MaNguoiDung ?? throw new LoiNghiepVuException("CHUA_XAC_THUC", "Thiếu định danh người dùng.");
}
