using System.Diagnostics;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using QuanLyMuonTra.Api.NgonNgu;
using QuanLyMuonTra.Modules.ThongBao.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Api.Auth;

public sealed record TuyChonNgonNguResponse(string? NgonNgu);

public sealed record NgonNguDaLuuResponse(string NgonNgu);

public sealed class GioiHanTanSuatTuyChonNgonNgu(IClock dongHo)
{
    public const int GioiHanGet = 60;
    public const int GioiHanPut = 10;
    public static readonly TimeSpan CuaSo = TimeSpan.FromSeconds(60);
    private const int NguongDonDep = 10_000;

    private readonly object _khoa = new();
    private readonly Dictionary<string, TrangThaiCuaSo> _boDem = new(StringComparer.Ordinal);

    public bool ThuNhan(string khoa, int gioiHan, out int giayCho)
    {
        var bayGio = dongHo.UtcNow;
        lock (_khoa)
        {
            if (_boDem.Count >= NguongDonDep)
            {
                DonDepHetHan(bayGio);
            }

            if (!_boDem.TryGetValue(khoa, out var trangThai) || bayGio >= trangThai.HetHanLuc)
            {
                _boDem[khoa] = new TrangThaiCuaSo(1, bayGio.Add(CuaSo));
                giayCho = 0;
                return true;
            }

            if (trangThai.SoLuong >= gioiHan)
            {
                var conLai = (trangThai.HetHanLuc - bayGio).TotalSeconds;
                giayCho = Math.Max(1, (int)Math.Ceiling(conLai));
                return false;
            }

            _boDem[khoa] = trangThai with { SoLuong = trangThai.SoLuong + 1 };
            giayCho = 0;
            return true;
        }
    }

    private void DonDepHetHan(DateTimeOffset bayGio)
    {
        var hetHan = new List<string>();
        foreach (var cap in _boDem)
        {
            if (bayGio >= cap.Value.HetHanLuc)
            {
                hetHan.Add(cap.Key);
            }
        }

        foreach (var khoa in hetHan)
        {
            _boDem.Remove(khoa);
        }
    }

    private readonly record struct TrangThaiCuaSo(int SoLuong, DateTimeOffset HetHanLuc);
}

public sealed class BoLocGioiHanTuyChonNgonNgu(
    GioiHanTanSuatTuyChonNgonNgu boGioiHan,
    ICurrentUser nguoiDung,
    int gioiHan,
    string loaiThaoTac) : IEndpointFilter
{
    public ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var khoaChuThe = TuyChonNgonNguEndpoints.LayKhoaGioiHan(nguoiDung, loaiThaoTac);
        if (!boGioiHan.ThuNhan(khoaChuThe, gioiHan, out var giayCho))
        {
            var retryAfter = giayCho.ToString(CultureInfo.InvariantCulture);
            context.HttpContext.Response.OnStarting(() =>
            {
                context.HttpContext.Response.Headers.RetryAfter = retryAfter;
                return Task.CompletedTask;
            });
            throw new LoiNghiepVuException("QUA_NHIEU_YEU_CAU", "Quá nhiều yêu cầu, vui lòng thử lại sau.");
        }

        return next(context);
    }
}

public static class TuyChonNgonNguEndpoints
{
    public const int GioiHanBodyByte = 1024;
    private const string TenTruongNgonNgu = "ngonNgu";

    private static readonly UTF8Encoding Utf8NghiemNgat = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    public static IEndpointRouteBuilder MapTuyChonNgonNguEndpoints(this IEndpointRouteBuilder duongDan)
    {
        var tuyChon = duongDan.ServiceProvider.GetRequiredService<IOptions<TuyChonHeThongNgonNgu>>().Value;
        if (!tuyChon.BatApiTuyChon)
        {
            return duongDan;
        }

        var nhom = duongDan.MapGroup("/api/v1/auth")
            .RequireAuthorization(ChinhSach.TuyChonNgonNgu);

        nhom.MapGet("/ngon-ngu", async (
                HttpContext httpContext,
                [FromServices] ICurrentUser nguoiDung,
                [FromServices] TuyChonNgonNguHandler boXuLy,
                CancellationToken ct) =>
            {
                var (maSv, maNguoiDung) = LayChuThe(nguoiDung);
                KiemTraQueryRong(httpContext.Request);
                await KiemTraBodyRongAsync(httpContext.Request, ct);

                var ngonNgu = maSv is not null
                    ? await boXuLy.LayCuaSinhVienAsync(maSv, ct)
                    : await boXuLy.LayCuaNguoiDungAsync(maNguoiDung!.Value, ct);

                return Results.Json(new TuyChonNgonNguResponse(ngonNgu), JsonOptions);
            })
            .AddEndpointFilter(async (context, next) =>
            {
                var boGioiHan = context.HttpContext.RequestServices.GetRequiredService<GioiHanTanSuatTuyChonNgonNgu>();
                var nguoiDung = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
                var boLoc = new BoLocGioiHanTuyChonNgonNgu(boGioiHan, nguoiDung, GioiHanTanSuatTuyChonNgonNgu.GioiHanGet, "GET");
                return await boLoc.InvokeAsync(context, next);
            });

        nhom.MapPut("/ngon-ngu", async (
                HttpContext httpContext,
                [FromServices] ICurrentUser nguoiDung,
                [FromServices] TuyChonNgonNguHandler boXuLy,
                CancellationToken ct) =>
            {
                var (maSv, maNguoiDung) = LayChuThe(nguoiDung);
                KiemTraQueryRong(httpContext.Request);
                KiemTraContentTypeJsonUtf8(httpContext.Request);
                var duLieu = await DocBodyCoGioiHanAsync(httpContext.Request, ct);

                var ketQuaDoc = PhanTichYeuCauLuu(duLieu);
                if (!ketQuaDoc.HopLe)
                {
                    if (ketQuaDoc.LoiTruongNgonNgu)
                    {
                        return TaoLoiTruongNgonNgu(httpContext);
                    }

                    throw new LoiNghiepVuException(
                        "DU_LIEU_KHONG_HOP_LE",
                        "Dữ liệu gửi lên không hợp lệ.",
                        "validation.du_lieu_khong_hop_le");
                }

                var daLuu = maSv is not null
                    ? await boXuLy.LuuCuaSinhVienAsync(maSv, ketQuaDoc.NgonNgu!, ct)
                    : await boXuLy.LuuCuaNguoiDungAsync(maNguoiDung!.Value, ketQuaDoc.NgonNgu!, ct);

                return Results.Json(new NgonNguDaLuuResponse(daLuu), JsonOptions);
            })
            .AddEndpointFilter(async (context, next) =>
            {
                var boGioiHan = context.HttpContext.RequestServices.GetRequiredService<GioiHanTanSuatTuyChonNgonNgu>();
                var nguoiDung = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
                var boLoc = new BoLocGioiHanTuyChonNgonNgu(boGioiHan, nguoiDung, GioiHanTanSuatTuyChonNgonNgu.GioiHanPut, "PUT");
                return await boLoc.InvokeAsync(context, next);
            });

        return duongDan;
    }

    internal static string LayKhoaGioiHan(ICurrentUser nguoiDung, string loaiThaoTac)
    {
        var (maSv, maNguoiDung) = LayChuThe(nguoiDung);
        return maSv is not null
            ? $"SV:{maSv}:{loaiThaoTac}"
            : $"ND:{maNguoiDung!.Value:D}:{loaiThaoTac}";
    }

    private static (string? MaSv, Guid? MaNguoiDung) LayChuThe(ICurrentUser nguoiDung)
    {
        var maSv = string.IsNullOrEmpty(nguoiDung.MaSv) ? null : nguoiDung.MaSv;
        var maNguoiDung = nguoiDung.MaNguoiDung;
        if ((maSv is not null) == (maNguoiDung is not null))
        {
            throw new LoiNghiepVuException("KHONG_DU_QUYEN", "Không đủ quyền thực hiện thao tác này.");
        }

        return (maSv, maNguoiDung);
    }

    private static void KiemTraQueryRong(HttpRequest request)
    {
        if (request.Query.Count > 0 || request.QueryString.HasValue)
        {
            throw new LoiNghiepVuException(
                "DU_LIEU_KHONG_HOP_LE",
                "Dữ liệu gửi lên không hợp lệ.",
                "validation.du_lieu_khong_hop_le");
        }
    }

    private static async Task KiemTraBodyRongAsync(HttpRequest request, CancellationToken ct)
    {
        if (request.ContentLength is > 0)
        {
            throw new LoiNghiepVuException(
                "DU_LIEU_KHONG_HOP_LE",
                "Dữ liệu gửi lên không hợp lệ.",
                "validation.du_lieu_khong_hop_le");
        }

        var boDem = new byte[1];
        var daDoc = await request.Body.ReadAsync(boDem.AsMemory(0, 1), ct);
        if (daDoc > 0)
        {
            throw new LoiNghiepVuException(
                "DU_LIEU_KHONG_HOP_LE",
                "Dữ liệu gửi lên không hợp lệ.",
                "validation.du_lieu_khong_hop_le");
        }
    }

    private static void KiemTraContentTypeJsonUtf8(HttpRequest request)
    {
        if (request.Headers.ContentType.Count != 1
            || !MediaTypeHeaderValue.TryParse(request.ContentType, out var mediaType)
            || !string.Equals(mediaType.MediaType, "application/json", StringComparison.OrdinalIgnoreCase))
        {
            throw new BadHttpRequestException("Unsupported media type", StatusCodes.Status415UnsupportedMediaType);
        }

        if (!string.IsNullOrEmpty(mediaType.CharSet))
        {
            var charset = mediaType.CharSet.Trim('"');
            if (!string.Equals(charset, "utf-8", StringComparison.OrdinalIgnoreCase))
            {
                throw new BadHttpRequestException("Unsupported media type", StatusCodes.Status415UnsupportedMediaType);
            }
        }
    }

    private static async Task<byte[]> DocBodyCoGioiHanAsync(HttpRequest request, CancellationToken ct)
    {
        if (request.ContentLength is > GioiHanBodyByte)
        {
            throw new BadHttpRequestException("Payload too large", StatusCodes.Status413PayloadTooLarge);
        }

        var boDem = new byte[GioiHanBodyByte + 1];
        var tongDoc = 0;

        while (tongDoc < boDem.Length)
        {
            var daDoc = await request.Body.ReadAsync(boDem.AsMemory(tongDoc, boDem.Length - tongDoc), ct);
            if (daDoc == 0)
            {
                break;
            }

            tongDoc += daDoc;
            if (tongDoc > GioiHanBodyByte)
            {
                throw new BadHttpRequestException("Payload too large", StatusCodes.Status413PayloadTooLarge);
            }
        }

        if (tongDoc == 0)
        {
            throw new LoiNghiepVuException(
                "DU_LIEU_KHONG_HOP_LE",
                "Thiếu dữ liệu gửi lên.",
                "validation.thieu_du_lieu");
        }

        return boDem[..tongDoc];
    }

    private static KetQuaPhanTich PhanTichYeuCauLuu(byte[] duLieu)
    {
        try
        {
            _ = Utf8NghiemNgat.GetCharCount(duLieu);
        }
        catch (DecoderFallbackException)
        {
            return KetQuaPhanTich.SaiChung;
        }

        try
        {
            var reader = new Utf8JsonReader(duLieu, new JsonReaderOptions
            {
                CommentHandling = JsonCommentHandling.Disallow,
                AllowTrailingCommas = false
            });

            if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
            {
                return KetQuaPhanTich.SaiChung;
            }

            var cacKhoaDaThay = new HashSet<string>(StringComparer.Ordinal);
            string? giaTriNgonNgu = null;
            var loiTruongNgonNgu = false;

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    break;
                }

                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    return KetQuaPhanTich.SaiChung;
                }

                var tenKhoa = reader.GetString();
                if (tenKhoa is null || !cacKhoaDaThay.Add(tenKhoa))
                {
                    return KetQuaPhanTich.SaiChung;
                }

                if (!string.Equals(tenKhoa, TenTruongNgonNgu, StringComparison.Ordinal))
                {
                    return KetQuaPhanTich.SaiChung;
                }

                if (!reader.Read())
                {
                    return KetQuaPhanTich.SaiChung;
                }

                if (reader.TokenType != JsonTokenType.String)
                {
                    loiTruongNgonNgu = true;
                    if (reader.TokenType is JsonTokenType.StartObject or JsonTokenType.StartArray)
                    {
                        reader.Skip();
                    }

                    continue;
                }

                var giaTri = reader.GetString();
                if (!string.Equals(giaTri, NgonNguUngDungExtensions.MaVi, StringComparison.Ordinal)
                    && !string.Equals(giaTri, NgonNguUngDungExtensions.MaEn, StringComparison.Ordinal))
                {
                    loiTruongNgonNgu = true;
                    continue;
                }

                giaTriNgonNgu = giaTri;
            }

            if (reader.Read())
            {
                return KetQuaPhanTich.SaiChung;
            }

            if (!cacKhoaDaThay.Contains(TenTruongNgonNgu) || loiTruongNgonNgu || giaTriNgonNgu is null)
            {
                return KetQuaPhanTich.SaiTruongNgonNgu;
            }

            return new KetQuaPhanTich(true, false, giaTriNgonNgu);
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            return KetQuaPhanTich.SaiChung;
        }
    }

    private static IResult TaoLoiTruongNgonNgu(HttpContext httpContext)
    {
        var ngonNgu = httpContext.LayNgonNgu();
        var thongDiepTruong = TaiNguyenLoi.LayThongDiepKhoaNoiBo("ngon_ngu.khong_hop_le", null, ngonNgu)
            ?? "Chọn tiếng Việt hoặc tiếng Anh.";
        var problem = new ValidationProblemDetails(new Dictionary<string, string[]>
        {
            [TenTruongNgonNgu] = [thongDiepTruong]
        })
        {
            Type = "about:blank",
            Title = TaiNguyenLoi.LayTieuDeHttp(StatusCodes.Status400BadRequest, ngonNgu),
            Status = StatusCodes.Status400BadRequest,
            Detail = TaiNguyenLoi.LayThongDiepKhoaNoiBo("validation.du_lieu_khong_hop_le", null, ngonNgu),
            Instance = httpContext.Request.Path
        };
        problem.Extensions["maLoi"] = "DU_LIEU_KHONG_HOP_LE";
        problem.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        return Results.Json(
            problem,
            options: null,
            contentType: "application/problem+json",
            statusCode: StatusCodes.Status400BadRequest);
    }

    private readonly record struct KetQuaPhanTich(bool HopLe, bool LoiTruongNgonNgu, string? NgonNgu)
    {
        public static readonly KetQuaPhanTich SaiChung = new(false, false, null);
        public static readonly KetQuaPhanTich SaiTruongNgonNgu = new(false, true, null);
    }
}
