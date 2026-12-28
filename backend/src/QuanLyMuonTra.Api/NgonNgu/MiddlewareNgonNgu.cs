using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Api.NgonNgu;

public sealed class MiddlewareNgonNgu(RequestDelegate tiepTheo, IOptions<TuyChonHeThongNgonNgu> tuyChon)
{
    private static readonly PathString TienToApi = new("/api/v1");
    private const string TenHeaderVary = "Vary";
    private const string TenHeaderCacheControl = "Cache-Control";
    private const string GiaTriCacheRiengTu = "private, no-store";

    public async Task InvokeAsync(HttpContext httpContext)
    {
        if (!LaDuongDanApiUngDung(httpContext.Request.Path))
        {
            await tiepTheo(httpContext);
            return;
        }

        var laPreflight = HttpMethods.IsOptions(httpContext.Request.Method);
        if (laPreflight)
        {
            await tiepTheo(httpContext);
            return;
        }

        var ngonNgu = tuyChon.Value.BatTieuDePhanHoi
            ? NgonNguUngDungExtensions.PhanGiaiHeader(LayGiaTriHeaderTho(httpContext.Request.Headers))
            : NgonNguUngDungExtensions.MacDinh;

        httpContext.GanNgonNgu(ngonNgu);

        httpContext.Response.OnStarting(() =>
        {
            NoiVary(httpContext.Response.Headers, NgonNguUngDungExtensions.TenHeaderYeuCau);

            var maTrangThai = httpContext.Response.StatusCode;
            var khongCoThan = maTrangThai == StatusCodes.Status204NoContent
                || maTrangThai == StatusCodes.Status304NotModified;

            if (!khongCoThan && !httpContext.Response.Headers.ContainsKey(NgonNguUngDungExtensions.TenHeaderPhanHoi))
            {
                httpContext.Response.Headers[NgonNguUngDungExtensions.TenHeaderPhanHoi] = ngonNgu.LayMa();
            }

            if ((maTrangThai >= StatusCodes.Status400BadRequest || LaDuongDanCanKhongCache(httpContext.Request.Path))
                && !httpContext.Response.Headers.ContainsKey(TenHeaderCacheControl))
            {
                httpContext.Response.Headers[TenHeaderCacheControl] = GiaTriCacheRiengTu;
            }

            return Task.CompletedTask;
        });

        await tiepTheo(httpContext);
    }

    private static IReadOnlyCollection<string?>? LayGiaTriHeaderTho(IHeaderDictionary headers)
    {
        if (!headers.TryGetValue(NgonNguUngDungExtensions.TenHeaderYeuCau, out var giaTri)
            || StringValues.IsNullOrEmpty(giaTri))
        {
            return null;
        }

        return giaTri;
    }

    private static bool LaDuongDanApiUngDung(PathString duongDan) =>
        duongDan.StartsWithSegments(TienToApi, StringComparison.OrdinalIgnoreCase);

    private static bool LaDuongDanCanKhongCache(PathString duongDan) =>
        duongDan.StartsWithSegments(TienToApi, StringComparison.OrdinalIgnoreCase);

    public static void NoiVary(IHeaderDictionary headers, string tenHeaderCanThem)
    {
        if (!headers.TryGetValue(TenHeaderVary, out var hienCo) || StringValues.IsNullOrEmpty(hienCo))
        {
            headers[TenHeaderVary] = tenHeaderCanThem;
            return;
        }

        var dsPhanTu = new List<string>();
        var daCo = false;

        foreach (var dong in hienCo)
        {
            if (string.IsNullOrWhiteSpace(dong))
            {
                continue;
            }

            foreach (var phanTu in dong.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (phanTu == "*")
                {
                    headers[TenHeaderVary] = "*";
                    return;
                }

                if (string.Equals(phanTu, tenHeaderCanThem, StringComparison.OrdinalIgnoreCase))
                {
                    daCo = true;
                }

                if (!dsPhanTu.Contains(phanTu, StringComparer.OrdinalIgnoreCase))
                {
                    dsPhanTu.Add(phanTu);
                }
            }
        }

        if (!daCo)
        {
            dsPhanTu.Add(tenHeaderCanThem);
        }

        headers[TenHeaderVary] = string.Join(", ", dsPhanTu);
    }
}

