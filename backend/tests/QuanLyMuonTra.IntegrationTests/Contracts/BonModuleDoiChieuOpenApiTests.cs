using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace QuanLyMuonTra.IntegrationTests.Contracts;

public class BonModuleDoiChieuOpenApiTests
{
    private static readonly (string Khoa, string OperationId, string MaThanhCong)[] ThaoTacBonModule =
    [
        ("GET /api/v1/quan-tri/phong-thiet-bi", "qtDsPhongThietBi", "200"),
        ("POST /api/v1/quan-tri/phong-thiet-bi", "qtTaoPhongThietBi", "201"),
        ("PUT /api/v1/quan-tri/phong-thiet-bi/{ma}", "qtSuaPhongThietBi", "200"),
        ("GET /api/v1/quan-tri/loai-thiet-bi", "qtDsLoaiThietBi", "200"),
        ("POST /api/v1/quan-tri/loai-thiet-bi", "qtTaoLoaiThietBi", "201"),
        ("PUT /api/v1/quan-tri/loai-thiet-bi/{ma}", "qtSuaLoaiThietBi", "200"),
        ("DELETE /api/v1/quan-tri/loai-thiet-bi/{ma}", "qtXoaLoaiThietBi", "204"),
        ("POST /api/v1/quan-tri/loai-thiet-bi/{ma}/ngung-su-dung", "qtNgungSuDungLoaiThietBi", "200"),
        ("GET /api/v1/quan-tri/thiet-bi", "qtDsThietBi", "200"),
        ("POST /api/v1/quan-tri/thiet-bi", "qtTaoThietBi", "201"),
        ("PUT /api/v1/quan-tri/thiet-bi/{ma}", "qtSuaThietBi", "200"),
        ("DELETE /api/v1/quan-tri/thiet-bi/{ma}", "qtXoaThietBi", "204"),
        ("POST /api/v1/quan-tri/thiet-bi/{ma}/ngung-su-dung", "qtNgungSuDungThietBi", "200"),
        ("PUT /api/v1/quan-tri/thiet-bi/{ma}/gia-tri", "qtCapNhatGiaTriThietBi", "200"),
        ("GET /api/v1/quan-tri/nha-cung-cap", "qtDsNhaCungCap", "200"),
        ("GET /api/v1/quan-tri/cau-hinh/quy-dinh-muon", "qtLayQuyDinhMuon", "200"),
        ("PUT /api/v1/quan-tri/cau-hinh/quy-dinh-muon", "qtCapNhatQuyDinhMuon", "200"),
        ("GET /api/v1/quan-tri/cau-hinh/tham-so", "qtLayThamSo", "200"),
        ("PUT /api/v1/quan-tri/cau-hinh/tham-so", "qtCapNhatThamSo", "200"),
        ("GET /api/v1/quan-tri/cau-hinh/khung-phat", "qtDsKhungPhat", "200"),
        ("POST /api/v1/quan-tri/cau-hinh/khung-phat", "qtTaoKhungPhat", "201"),
        ("PUT /api/v1/quan-tri/cau-hinh/khung-phat/{ma}", "qtSuaKhungPhat", "200"),
        ("DELETE /api/v1/quan-tri/cau-hinh/khung-phat/{ma}", "qtXoaKhungPhat", "204"),
        ("POST /api/v1/quan-tri/cau-hinh/khung-phat/{ma}/tat", "qtTatKhungPhat", "200"),
        ("PUT /api/v1/quan-tri/cau-hinh/phi-tre/{maLoai}", "qtCapNhatPhiTre", "200"),
        ("GET /api/v1/quay/khung-phat", "quayDsKhungPhat", "200"),
        ("GET /api/v1/quay/bao-tri/den-han", "quayDsThietBiDenHanBaoTri", "200"),
        ("GET /api/v1/quay/bao-tri/cho-tiep-nhan-sua-chua", "quayDsChoTiepNhanSuaChua", "200"),
        ("GET /api/v1/quay/bao-tri/dang-mo", "quayDsBaoTriDangMo", "200"),
        ("POST /api/v1/quay/bao-tri", "quayLapBaoTri", "201"),
        ("POST /api/v1/quay/bao-tri/{ma}/hoan-thanh", "quayHoanThanhBaoTri", "200"),
        ("GET /api/v1/quan-tri/thanh-ly/cho-quyet-dinh", "qtDsChoQuyetDinhThanhLy", "200"),
        ("POST /api/v1/quan-tri/quyet-dinh-thanh-ly", "qtLapQuyetDinhThanhLy", "201"),
        ("GET /api/v1/quan-tri/bao-cao/{loai}", "qtBaoCao", "200")
    ];

    [Fact]
    public void ThaoTacBonModule_Du34ThaoTacVaKhopOpenApi()
    {
        Assert.Equal(34, ThaoTacBonModule.Select(t => t.Khoa).Distinct().Count());
        Assert.Equal(34, ThaoTacBonModule.Select(t => t.OperationId).Distinct().Count());

        var openApi = DocThaoTacOpenApi();
        var trongMa = DocThaoTacTrongMa();
        var saiLech = new List<string>();

        foreach (var (khoa, operationId, maThanhCong) in ThaoTacBonModule)
        {
            if (!openApi.TryGetValue(khoa, out var yaml))
            {
                saiLech.Add($"{khoa}: openapi.yaml không có thao tác");
                continue;
            }

            if (yaml.OperationId != operationId)
            {
                saiLech.Add($"{khoa}: operationId openapi.yaml là {yaml.OperationId}, mong đợi {operationId}");
            }

            foreach (var maTrangThai in new[] { maThanhCong, "401", "403", "500" })
            {
                if (!yaml.MaTrangThai.Contains(maTrangThai))
                {
                    saiLech.Add($"{khoa}: openapi.yaml không khai báo mã {maTrangThai}");
                }
            }

            if (!trongMa.TryGetValue(khoa, out var ma))
            {
                saiLech.Add($"{khoa}: mã nguồn không có endpoint tương ứng");
                continue;
            }

            if (ma.ChinhSach.Length != 1 || ma.ChinhSach[0] != yaml.ChinhSach)
            {
                saiLech.Add($"{khoa}: chính sách mã nguồn [{string.Join(",", ma.ChinhSach)}], openapi.yaml {yaml.ChinhSach}");
            }

            if (!ma.ThamSoDuongDan.Order(StringComparer.Ordinal).SequenceEqual(yaml.ThamSoDuongDan.Order(StringComparer.Ordinal)))
            {
                saiLech.Add($"{khoa}: tham số đường dẫn mã nguồn [{string.Join(",", ma.ThamSoDuongDan)}], openapi.yaml [{string.Join(",", yaml.ThamSoDuongDan)}]");
            }

            if (!ma.ThamSoTruyVan.Order(StringComparer.Ordinal).SequenceEqual(yaml.ThamSoTruyVan.Order(StringComparer.Ordinal)))
            {
                saiLech.Add($"{khoa}: tham số truy vấn mã nguồn [{string.Join(",", ma.ThamSoTruyVan)}], openapi.yaml [{string.Join(",", yaml.ThamSoTruyVan)}]");
            }
        }

        Assert.Empty(saiLech);
    }

    private static Dictionary<string, ThaoTacTrongMa> DocThaoTacTrongMa()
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
        var ketQua = new Dictionary<string, ThaoTacTrongMa>();

        foreach (var endpoint in nguon.Endpoints.OfType<RouteEndpoint>())
        {
            var duongDan = "/" + Regex.Replace(endpoint.RoutePattern.RawText ?? string.Empty, @"\{([^}:?]+)[^}]*\}", "{$1}").TrimStart('/');
            var chinhSach = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(d => d.Policy ?? string.Empty).ToArray();
            var thamSoDuongDan = endpoint.RoutePattern.Parameters.Select(p => p.Name).ToArray();
            var thamSoTruyVan = (endpoint.Metadata.GetMetadata<MethodInfo>()?.GetParameters() ?? Array.Empty<ParameterInfo>())
                .Select(p => p.GetCustomAttribute<FromQueryAttribute>() is { } thuocTinh ? thuocTinh.Name ?? p.Name : null)
                .OfType<string>()
                .ToArray();
            var phuongThuc = endpoint.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? ["GET"];

            foreach (var method in phuongThuc)
            {
                ketQua[$"{method.ToUpperInvariant()} {duongDan}"] = new ThaoTacTrongMa(chinhSach, thamSoDuongDan, thamSoTruyVan);
            }
        }

        return ketQua;
    }

    private static Dictionary<string, ThaoTacOpenApi> DocThaoTacOpenApi()
    {
        var dong = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "openapi.yaml"));
        var thamSoThanhPhan = DocThamSoThanhPhan(dong);
        var ketQua = new Dictionary<string, ThaoTacOpenApi>();
        var trongPaths = false;
        string? duongDan = null;
        ThaoTacOpenApi? hienTai = null;
        string? muc = null;
        string? tenChoNoi = null;

        foreach (var d in dong)
        {
            if (d.StartsWith("paths:", StringComparison.Ordinal))
            {
                trongPaths = true;
                continue;
            }

            if (!trongPaths)
            {
                continue;
            }

            if (d.Length > 0 && !char.IsWhiteSpace(d[0]))
            {
                break;
            }

            var khopDuongDan = Regex.Match(d, @"^  (/[^\s:]*):\s*$");
            if (khopDuongDan.Success)
            {
                duongDan = khopDuongDan.Groups[1].Value;
                hienTai = null;
                continue;
            }

            var khopPhuongThuc = Regex.Match(d, @"^    (get|post|put|delete|patch):\s*$");
            if (khopPhuongThuc.Success && duongDan is not null)
            {
                hienTai = new ThaoTacOpenApi();
                ketQua[$"{khopPhuongThuc.Groups[1].Value.ToUpperInvariant()} {duongDan}"] = hienTai;
                muc = null;
                tenChoNoi = null;
                continue;
            }

            if (hienTai is null)
            {
                continue;
            }

            var khopId = Regex.Match(d, @"^      operationId: (\w+)\s*$");
            if (khopId.Success)
            {
                hienTai.OperationId = khopId.Groups[1].Value;
                continue;
            }

            if (hienTai.ChinhSach is null)
            {
                var khopChinhSach = Regex.Match(d, @"\*\*Chính sách:\*\* `(\w+)`");
                if (khopChinhSach.Success)
                {
                    hienTai.ChinhSach = khopChinhSach.Groups[1].Value;
                    continue;
                }
            }

            var khopMuc = Regex.Match(d, @"^      (\w[\w-]*):");
            if (khopMuc.Success)
            {
                muc = khopMuc.Groups[1].Value;
                tenChoNoi = null;
                continue;
            }

            if (muc == "parameters")
            {
                var khopThamChieu = Regex.Match(d, @"^      - \$ref: '#/components/parameters/(\w+)'\s*$");
                if (khopThamChieu.Success)
                {
                    var (ten, noi) = thamSoThanhPhan[khopThamChieu.Groups[1].Value];
                    (noi == "path" ? hienTai.ThamSoDuongDan : hienTai.ThamSoTruyVan).Add(ten);
                    continue;
                }

                var khopTen = Regex.Match(d, @"^      - name: (\w+)\s*$");
                if (khopTen.Success)
                {
                    tenChoNoi = khopTen.Groups[1].Value;
                    continue;
                }

                var khopNoi = Regex.Match(d, @"^        in: (\w+)\s*$");
                if (khopNoi.Success && tenChoNoi is not null)
                {
                    (khopNoi.Groups[1].Value == "path" ? hienTai.ThamSoDuongDan : hienTai.ThamSoTruyVan).Add(tenChoNoi);
                    tenChoNoi = null;
                }
            }
            else if (muc == "responses")
            {
                var khopMa = Regex.Match(d, @"^        '(\d{3})':\s*$");
                if (khopMa.Success)
                {
                    hienTai.MaTrangThai.Add(khopMa.Groups[1].Value);
                }
            }
        }

        return ketQua;
    }

    private static Dictionary<string, (string Ten, string Noi)> DocThamSoThanhPhan(string[] dong)
    {
        var ketQua = new Dictionary<string, (string Ten, string Noi)>();
        var trongComponents = false;
        var trongParameters = false;
        string? ma = null;
        string? ten = null;
        string? noi = null;

        foreach (var d in dong)
        {
            if (d.Length > 0 && !char.IsWhiteSpace(d[0]))
            {
                trongComponents = d.StartsWith("components:", StringComparison.Ordinal);
                trongParameters = false;
                continue;
            }

            if (!trongComponents)
            {
                continue;
            }

            var khopMuc = Regex.Match(d, @"^  (\w+):\s*$");
            if (khopMuc.Success)
            {
                trongParameters = khopMuc.Groups[1].Value == "parameters";
                continue;
            }

            if (!trongParameters)
            {
                continue;
            }

            var khopMa = Regex.Match(d, @"^    (\w+):\s*$");
            if (khopMa.Success)
            {
                ma = khopMa.Groups[1].Value;
                ten = null;
                noi = null;
                continue;
            }

            var khopThuocTinh = Regex.Match(d, @"^      (name|in): (\S+)\s*$");
            if (khopThuocTinh.Success && ma is not null)
            {
                if (khopThuocTinh.Groups[1].Value == "name")
                {
                    ten = khopThuocTinh.Groups[2].Value;
                }
                else
                {
                    noi = khopThuocTinh.Groups[2].Value;
                }

                if (ten is not null && noi is not null)
                {
                    ketQua[ma] = (ten, noi);
                }
            }
        }

        return ketQua;
    }

    private sealed record ThaoTacTrongMa(string[] ChinhSach, string[] ThamSoDuongDan, string[] ThamSoTruyVan);

    private sealed class ThaoTacOpenApi
    {
        public string? OperationId { get; set; }

        public string? ChinhSach { get; set; }

        public List<string> ThamSoDuongDan { get; } = [];

        public List<string> ThamSoTruyVan { get; } = [];

        public HashSet<string> MaTrangThai { get; } = [];
    }
}
