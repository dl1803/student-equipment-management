using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace QuanLyMuonTra.IntegrationTests.Contracts;

internal sealed record ThaoTacOpenApi(string Method, string DuongDan, string? ChinhSach)
{
    public string Khoa => $"{Method} {DuongDan}";
}

internal static class MaTranPhanQuyen
{
    public static IReadOnlyList<ThaoTacOpenApi> DocOpenApi()
    {
        var ketQua = new List<ThaoTacOpenApi>();
        var trongPaths = false;
        string? duongDan = null;
        string? method = null;
        string? chinhSachTho = null;

        void Chot()
        {
            if (method is not null && duongDan is not null)
            {
                if (chinhSachTho is null)
                {
                    throw new InvalidOperationException($"Thiếu dòng '**Chính sách:**' ở {method} {duongDan}.");
                }

                ketQua.Add(new ThaoTacOpenApi(method, duongDan, DocChinhSach(chinhSachTho, method, duongDan)));
            }

            method = null;
            chinhSachTho = null;
        }

        foreach (var dong in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "openapi.yaml")))
        {
            if (dong.StartsWith("paths:", StringComparison.Ordinal))
            {
                trongPaths = true;
                continue;
            }

            if (!trongPaths)
            {
                continue;
            }

            if (dong.Length > 0 && !char.IsWhiteSpace(dong[0]))
            {
                break;
            }

            var khopDuongDan = Regex.Match(dong, @"^  (/[^\s:]*):\s*$");
            if (khopDuongDan.Success)
            {
                Chot();
                duongDan = khopDuongDan.Groups[1].Value;
                continue;
            }

            var khopPhuongThuc = Regex.Match(dong, @"^    (get|post|put|delete|patch):\s*$");
            if (khopPhuongThuc.Success)
            {
                Chot();
                method = khopPhuongThuc.Groups[1].Value.ToUpperInvariant();
                continue;
            }

            if (method is not null && chinhSachTho is null)
            {
                var khopChinhSach = Regex.Match(dong, @"\*\*Chính sách:\*\*\s*(.*)$");
                if (khopChinhSach.Success)
                {
                    chinhSachTho = khopChinhSach.Groups[1].Value;
                }
            }
        }

        Chot();
        return ketQua;
    }

    public static IReadOnlyDictionary<string, IReadOnlyList<string>> LayChinhSachDaCai(IServiceProvider dichVu)
    {
        var nguon = dichVu.GetRequiredService<EndpointDataSource>();
        var ketQua = new Dictionary<string, IReadOnlyList<string>>();

        foreach (var endpoint in nguon.Endpoints.OfType<RouteEndpoint>())
        {
            var duongDan = "/" + Regex.Replace(endpoint.RoutePattern.RawText ?? string.Empty, @"\{([^}:?]+)[^}]*\}", "{$1}").TrimStart('/');
            var phuongThuc = endpoint.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? ["GET"];
            var dsChinhSach = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>()
                .Select(d => d.Policy ?? "(KHONG_TEN)")
                .Distinct()
                .Order()
                .ToList();

            foreach (var method in phuongThuc)
            {
                ketQua[$"{method.ToUpperInvariant()} {duongDan}"] = dsChinhSach;
            }
        }

        return ketQua;
    }

    private static string? DocChinhSach(string tho, string method, string duongDan)
    {
        var khop = Regex.Match(tho, "^`([A-Za-z]+)`");
        if (khop.Success)
        {
            return khop.Groups[1].Value;
        }

        if (tho.StartsWith("không yêu cầu", StringComparison.Ordinal))
        {
            return null;
        }

        throw new InvalidOperationException($"Không đọc được chính sách của {method} {duongDan}: {tho}");
    }
}

