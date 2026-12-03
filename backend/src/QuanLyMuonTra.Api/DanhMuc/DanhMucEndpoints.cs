using Microsoft.AspNetCore.Mvc;
using QuanLyMuonTra.Api.Auth;
using QuanLyMuonTra.Api.Loi;
using QuanLyMuonTra.Modules.DanhMuc.Application;

namespace QuanLyMuonTra.Api.DanhMuc;

public static class DanhMucEndpoints
{
    public static IEndpointRouteBuilder MapDanhMucEndpoints(this IEndpointRouteBuilder duongDan)
    {
        var nhomQuanTri = duongDan.MapGroup("/api/v1/quan-tri")
            .RequireAuthorization(ChinhSach.QuanTri);

        nhomQuanTri.MapGet("/phong-thiet-bi", async (
                [FromServices] DsPhongThietBiHandler boXuLy,
                CancellationToken ct,
                [FromQuery] int trang = 1,
                [FromQuery] int kichThuoc = 20) =>
                Results.Ok(await boXuLy.XuLyAsync(trang, kichThuoc, ct)));

        nhomQuanTri.MapPost("/phong-thiet-bi", async (
                PhongThietBiRequest yeuCau,
                [FromServices] TaoPhongThietBiHandler boXuLy,
                CancellationToken ct) =>
            {
                var phong = await boXuLy.XuLyAsync(yeuCau, ct);
                return Results.Created($"/api/v1/quan-tri/phong-thiet-bi/{phong.MaPhong}", phong);
            })
            .AddEndpointFilter<KiemTraDuLieuFilter<PhongThietBiRequest>>();

        nhomQuanTri.MapPut("/phong-thiet-bi/{ma:guid}", async (
                Guid ma,
                PhongThietBiRequest yeuCau,
                [FromServices] SuaPhongThietBiHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(ma, yeuCau, ct)))
            .AddEndpointFilter<KiemTraDuLieuFilter<PhongThietBiRequest>>();

        nhomQuanTri.MapGet("/loai-thiet-bi", async (
                [FromQuery] bool? ngungSuDung,
                [FromServices] DsLoaiThietBiHandler boXuLy,
                CancellationToken ct,
                [FromQuery] int trang = 1,
                [FromQuery] int kichThuoc = 20) =>
                Results.Ok(await boXuLy.XuLyAsync(ngungSuDung, trang, kichThuoc, ct)));

        nhomQuanTri.MapPost("/loai-thiet-bi", async (
                LoaiThietBiTaoMoiRequest yeuCau,
                [FromServices] TaoLoaiThietBiHandler boXuLy,
                CancellationToken ct) =>
            {
                var loai = await boXuLy.XuLyAsync(yeuCau, ct);
                return Results.Created($"/api/v1/quan-tri/loai-thiet-bi/{loai.MaLoai}", loai);
            })
            .AddEndpointFilter<KiemTraDuLieuFilter<LoaiThietBiTaoMoiRequest>>();

        nhomQuanTri.MapPut("/loai-thiet-bi/{ma:guid}", async (
                Guid ma,
                LoaiThietBiCapNhatRequest yeuCau,
                [FromServices] SuaLoaiThietBiHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(ma, yeuCau, ct)))
            .AddEndpointFilter<KiemTraDuLieuFilter<LoaiThietBiCapNhatRequest>>();

        nhomQuanTri.MapDelete("/loai-thiet-bi/{ma:guid}", async (
                Guid ma,
                [FromServices] XoaLoaiThietBiHandler boXuLy,
                CancellationToken ct) =>
            {
                await boXuLy.XuLyAsync(ma, ct);
                return Results.NoContent();
            });

        nhomQuanTri.MapPost("/loai-thiet-bi/{ma:guid}/ngung-su-dung", async (
                Guid ma,
                [FromServices] NgungSuDungLoaiThietBiHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(ma, ct)));

        nhomQuanTri.MapGet("/thiet-bi", async (
                [FromQuery] string? ten,
                [FromQuery] Guid? maLoai,
                [FromQuery] Guid? maPhong,
                [FromQuery] string? tinhTrang,
                [FromServices] DsThietBiHandler boXuLy,
                CancellationToken ct,
                [FromQuery] int trang = 1,
                [FromQuery] int kichThuoc = 20) =>
                Results.Ok(await boXuLy.XuLyAsync(ten, maLoai, maPhong, tinhTrang, trang, kichThuoc, ct)));

        nhomQuanTri.MapPost("/thiet-bi", async (
                ThietBiTaoMoiRequest yeuCau,
                [FromServices] TaoThietBiHandler boXuLy,
                CancellationToken ct) =>
            {
                var thietBi = await boXuLy.XuLyAsync(yeuCau, ct);
                return Results.Created($"/api/v1/quan-tri/thiet-bi/{thietBi.MaThietBi}", thietBi);
            })
            .AddEndpointFilter<KiemTraDuLieuFilter<ThietBiTaoMoiRequest>>();

        nhomQuanTri.MapPut("/thiet-bi/{ma}", async (
                string ma,
                ThietBiCapNhatRequest yeuCau,
                [FromServices] SuaThietBiHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(ma, yeuCau, ct)))
            .AddEndpointFilter<KiemTraDuLieuFilter<ThietBiCapNhatRequest>>();

        nhomQuanTri.MapDelete("/thiet-bi/{ma}", async (
                string ma,
                [FromServices] XoaThietBiHandler boXuLy,
                CancellationToken ct) =>
            {
                await boXuLy.XuLyAsync(ma, ct);
                return Results.NoContent();
            });

        nhomQuanTri.MapPost("/thiet-bi/{ma}/ngung-su-dung", async (
                string ma,
                [FromServices] NgungSuDungThietBiHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(ma, ct)));

        nhomQuanTri.MapPut("/thiet-bi/{ma}/gia-tri", async (
                string ma,
                GiaTriThietBiRequest yeuCau,
                [FromServices] CapNhatGiaTriThietBiHandler boXuLy,
                CancellationToken ct) =>
                Results.Ok(await boXuLy.XuLyAsync(ma, yeuCau, ct)))
            .AddEndpointFilter<KiemTraDuLieuFilter<GiaTriThietBiRequest>>();

        nhomQuanTri.MapGet("/nha-cung-cap", async (
                [FromServices] DsNhaCungCapHandler boXuLy,
                CancellationToken ct,
                [FromQuery] int trang = 1,
                [FromQuery] int kichThuoc = 20) =>
                Results.Ok(await boXuLy.XuLyAsync(trang, kichThuoc, ct)));

        return duongDan;
    }
}
