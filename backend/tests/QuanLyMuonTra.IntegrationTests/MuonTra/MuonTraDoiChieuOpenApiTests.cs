using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public class MuonTraDoiChieuOpenApiTests
{
    private static readonly string[] ThaoTacMuonTra =
    [
        "GET /api/v1/sv/tra-cuu/thiet-bi",
        "GET /api/v1/sv/tra-cuu/thiet-bi/{maLoai}",
        "POST /api/v1/sv/phieu-yeu-cau-muon",
        "GET /api/v1/sv/phieu-yeu-cau-muon",
        "GET /api/v1/sv/phieu-yeu-cau-muon/{ma}",
        "POST /api/v1/sv/dang-ky-cho",
        "GET /api/v1/sv/dang-ky-cho",
        "POST /api/v1/sv/dang-ky-cho/{ma}/roi",
        "GET /api/v1/sv/phieu-muon",
        "GET /api/v1/sv/phieu-muon/{ma}",
        "GET /api/v1/sv/phong-thiet-bi",
        "GET /api/v1/sv/loai-thiet-bi",
        "GET /api/v1/quay/loai-thiet-bi",
        "GET /api/v1/quay/phieu-yeu-cau-muon",
        "GET /api/v1/quay/phieu-yeu-cau-muon/{ma}/kiem-tra",
        "POST /api/v1/quay/phieu-yeu-cau-muon/{ma}/duyet",
        "POST /api/v1/quay/phieu-yeu-cau-muon/{ma}/tu-choi",
        "POST /api/v1/quay/phieu-muon/kiem-tra-thiet-bi",
        "POST /api/v1/quay/phieu-muon/kiem-tra-nguon",
        "POST /api/v1/quay/phieu-muon",
        "GET /api/v1/quay/phieu-muon",
        "GET /api/v1/quay/phieu-muon/qua-han-30-ngay",
        "GET /api/v1/quay/phieu-muon/{ma}",
        "GET /api/v1/quay/thiet-bi/{maThietBi}/ban-giao",
        "POST /api/v1/quay/phieu-muon/{ma}/ket-qua-kiem-tra",
        "GET /api/v1/quay/danh-sach-cho",
        "POST /api/v1/quay/danh-sach-cho/{ma}/chuyen-luot"
    ];

    [Fact]
    public void ThaoTacMuonTra_CoDu27ThaoTacVaChinhSachTrongMaKhopOpenApi()
    {
        Assert.Equal(27, ThaoTacMuonTra.Distinct().Count());

        var openApi = DocChinhSachOpenApi();
        var trongMa = DocChinhSachTrongMa();
        var saiLech = new List<string>();

        foreach (var khoa in ThaoTacMuonTra)
        {
            if (!openApi.TryGetValue(khoa, out var chinhSachOpenApi))
            {
                saiLech.Add($"{khoa}: OpenAPI không ghi dòng Chính sách");
                continue;
            }

            if (!trongMa.TryGetValue(khoa, out var chinhSachMa))
            {
                saiLech.Add($"{khoa}: không có route trong mã");
                continue;
            }

            if (chinhSachMa.Length != 1 || chinhSachMa[0] != chinhSachOpenApi)
            {
                saiLech.Add($"{khoa}: OpenAPI={chinhSachOpenApi}, mã=[{string.Join(",", chinhSachMa)}]");
            }
        }

        Assert.Empty(saiLech);
    }

    private static Dictionary<string, string> DocChinhSachOpenApi()
    {
        var ketQua = new Dictionary<string, string>();
        var trongPaths = false;
        string? duongDan = null;
        string? khoa = null;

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
                duongDan = khopDuongDan.Groups[1].Value;
                khoa = null;
                continue;
            }

            var khopPhuongThuc = Regex.Match(dong, @"^    (get|post|put|delete|patch):\s*$");
            if (khopPhuongThuc.Success && duongDan is not null)
            {
                khoa = $"{khopPhuongThuc.Groups[1].Value.ToUpperInvariant()} {duongDan}";
                continue;
            }

            if (khoa is not null && !ketQua.ContainsKey(khoa))
            {
                var khopChinhSach = Regex.Match(dong, @"\*\*Chính sách:\*\* `(\w+)`");
                if (khopChinhSach.Success)
                {
                    ketQua[khoa] = khopChinhSach.Groups[1].Value;
                }
            }
        }

        return ketQua;
    }

    private static Dictionary<string, string[]> DocChinhSachTrongMa()
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:Default", "Host=localhost;Database=khong-dung;Username=khong-dung;Password=khong-dung");
                builder.UseSetting("Jwt:Secret", "khoa-kiem-thu-khong-phai-bi-mat-0123456789");
                builder.UseSetting("Jwt:Issuer", "kiem-thu");
                builder.UseSetting("Jwt:Audience", "kiem-thu");
            });

        var nguon = factory.Services.GetRequiredService<EndpointDataSource>();
        var ketQua = new Dictionary<string, string[]>();

        foreach (var endpoint in nguon.Endpoints.OfType<RouteEndpoint>())
        {
            var duongDan = "/" + Regex.Replace(endpoint.RoutePattern.RawText ?? string.Empty, @"\{([^}:?]+)[^}]*\}", "{$1}").TrimStart('/');
            var chinhSach = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>()
                .Select(d => d.Policy ?? string.Empty)
                .ToArray();
            var phuongThuc = endpoint.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? ["GET"];

            foreach (var method in phuongThuc)
            {
                ketQua[$"{method.ToUpperInvariant()} {duongDan}"] = chinhSach;
            }
        }

        return ketQua;
    }
}
