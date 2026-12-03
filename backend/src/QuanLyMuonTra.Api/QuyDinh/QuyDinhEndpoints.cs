using Microsoft.AspNetCore.Mvc;
using QuanLyMuonTra.Api.Auth;
using QuanLyMuonTra.Api.Loi;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.Modules.QuyDinh.Application;

namespace QuanLyMuonTra.Api.QuyDinh;

public static class QuyDinhEndpoints
{
    public static IEndpointRouteBuilder MapQuyDinhEndpoints(this IEndpointRouteBuilder duongDan)
    {
        duongDan.MapGet("/api/v1/quay/khung-phat", async (
                [FromServices] DsKhungPhatHandler boXuLy,
                CancellationToken ct,
                [FromQuery] int trang = 1,
                [FromQuery] int kichThuoc = 20) =>
                Results.Ok(await boXuLy.XuLyAsync(chiDangSuDung: true, trang, kichThuoc, ct)))
            .RequireAuthorization(ChinhSach.NhanVien);

        var nhomCauHinh = duongDan.MapGroup("/api/v1/quan-tri/cau-hinh")
            .RequireAuthorization(ChinhSach.QuanTri);

        nhomCauHinh.MapGet("/quy-dinh-muon", async (
                [FromServices] LayQuyDinhMuonHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(ct)));

        nhomCauHinh.MapPut("/quy-dinh-muon", async (
                CapNhatQuyDinhMuonRequest yeuCau,
                [FromServices] CapNhatQuyDinhMuonHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(yeuCau, ct)))
            .AddEndpointFilter<KiemTraDuLieuFilter<CapNhatQuyDinhMuonRequest>>();

        nhomCauHinh.MapGet("/tham-so", async (
                [FromServices] LayThamSoHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(ct)));

        nhomCauHinh.MapPut("/tham-so", async (
                CapNhatThamSoRequest yeuCau,
                [FromServices] CapNhatThamSoHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(yeuCau, ct)));

        nhomCauHinh.MapGet("/khung-phat", async (
                [FromServices] DsKhungPhatHandler boXuLy,
                CancellationToken ct,
                [FromQuery] int trang = 1,
                [FromQuery] int kichThuoc = 20) =>
                Results.Ok(await boXuLy.XuLyAsync(chiDangSuDung: false, trang, kichThuoc, ct)));

        nhomCauHinh.MapPost("/khung-phat", async (
                KhungPhatRequest yeuCau,
                [FromServices] TaoKhungPhatHandler boXuLy,
                CancellationToken ct) =>
            {
                var khung = await boXuLy.XuLyAsync(yeuCau, ct);
                return Results.Created($"/api/v1/quan-tri/cau-hinh/khung-phat/{khung.MaKhung}", khung);
            })
            .AddEndpointFilter<KiemTraDuLieuFilter<KhungPhatRequest>>();

        nhomCauHinh.MapPut("/khung-phat/{ma:guid}", async (
                Guid ma,
                KhungPhatRequest yeuCau,
                [FromServices] SuaKhungPhatHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(ma, yeuCau, ct)))
            .AddEndpointFilter<KiemTraDuLieuFilter<KhungPhatRequest>>();

        nhomCauHinh.MapDelete("/khung-phat/{ma:guid}", async (
                Guid ma,
                [FromServices] XoaKhungPhatHandler boXuLy,
                CancellationToken ct) =>
            {
                await boXuLy.XuLyAsync(ma, ct);
                return Results.NoContent();
            });

        nhomCauHinh.MapPost("/khung-phat/{ma:guid}/tat", async (
                Guid ma,
                [FromServices] TatKhungPhatHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(ma, ct)));

        nhomCauHinh.MapPut("/phi-tre/{maLoai:guid}", async (
                Guid maLoai,
                PhiTreRequest yeuCau,
                [FromServices] CapNhatPhiTreHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(maLoai, yeuCau, ct)));

        return duongDan;
    }
}
