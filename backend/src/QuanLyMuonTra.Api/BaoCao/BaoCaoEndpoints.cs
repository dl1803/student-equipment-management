using Microsoft.AspNetCore.Mvc;
using QuanLyMuonTra.Api.Auth;
using QuanLyMuonTra.Api.NgonNgu;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Api.BaoCao;

public static class BaoCaoEndpoints
{
    public static IEndpointRouteBuilder MapBaoCaoEndpoints(this IEndpointRouteBuilder duongDan)
    {
        duongDan.MapGet("/api/v1/quan-tri/bao-cao/{loai}", async (
                HttpContext httpContext,
                string loai,
                [FromQuery] string? dinhDang,
                [FromQuery] string? tuNgay,
                [FromQuery] string? denNgay,
                [FromServices] XuatBaoCaoHandler boXuLy,
                CancellationToken ct) =>
            {
                var ketQua = await boXuLy.XuLyAsync(loai, dinhDang, tuNgay, denNgay, httpContext.LayNgonNgu(), ct);
                httpContext.Response.Headers[NgonNguUngDungExtensions.TenHeaderPhanHoi] = ketQua.NgonNguThucTe.LayMa();

                if (ketQua.KieuNoiDung == KieuNoiDungBaoCao.Json)
                {
                    return Results.Bytes(ketQua.NoiDung, ketQua.KieuNoiDung);
                }

                var duoi = ketQua.KieuNoiDung == KieuNoiDungBaoCao.Xlsx ? "xlsx" : "csv";
                return Results.File(ketQua.NoiDung, ketQua.KieuNoiDung, fileDownloadName: $"bao-cao-{loai}.{duoi}");
            })
            .RequireAuthorization(ChinhSach.QuanTri);

        return duongDan;
    }
}
