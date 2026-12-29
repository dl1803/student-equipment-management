using System.Diagnostics;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.Api.NgonNgu;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Api.Loi;

public sealed class XuLyLoiToanCuc(ILogger<XuLyLoiToanCuc> nhatKy) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted)
        {
            nhatKy.LogWarning(exception, "Phản hồi đã bắt đầu gửi, không thể ghi đè ProblemDetails.");
            return false;
        }

        var ngonNgu = httpContext.LayNgonNgu();
        var problem = TaoProblem(httpContext, exception, ngonNgu);
        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        httpContext.Response.Headers[NgonNguUngDungExtensions.TenHeaderPhanHoi] = ngonNgu.LayMa();

        await httpContext.Response.WriteAsJsonAsync(
            problem,
            problem.GetType(),
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }

    private static string ChuyenCamelCase(string? tenTruong)
    {
        if (string.IsNullOrEmpty(tenTruong))
        {
            return string.Empty;
        }

        return string.Join('.', tenTruong.Split('.').Select(doan =>
            doan.Length == 0 ? doan : char.ToLowerInvariant(doan[0]) + doan[1..]));
    }

    private static ProblemDetails DungProblem(
        HttpContext httpContext,
        NgonNguUngDung ngonNgu,
        int maHttp,
        string? maLoi,
        string? chiTiet,
        IDictionary<string, string[]>? truongLoi = null)
    {
        var problem = truongLoi is null ? new ProblemDetails() : new ValidationProblemDetails(truongLoi);
        problem.Type = "about:blank";
        problem.Title = TaiNguyenLoi.LayTieuDeHttp(maHttp, ngonNgu);
        problem.Status = maHttp;
        problem.Detail = chiTiet;
        problem.Instance = httpContext.Request.Path;
        if (maLoi is not null)
        {
            problem.Extensions["maLoi"] = maLoi;
        }

        problem.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        return problem;
    }

    private ProblemDetails TaoProblem(HttpContext httpContext, Exception loi, NgonNguUngDung ngonNgu)
    {
        switch (loi)
        {
            case LoiNghiepVuException nghiepVu:
                return DungProblem(
                    httpContext,
                    ngonNgu,
                    nghiepVu.MaHttp,
                    nghiepVu.MaLoi,
                    TaiNguyenLoi.LayChiTietLoi(nghiepVu.MaLoi, nghiepVu.KhoaNoiBo, nghiepVu.ThamSo, nghiepVu.Message, ngonNgu));

            case NghiepVuException quyTac when MaLoiNghiepVu.TatCa.TryGetValue(quyTac.MaLoi, out var maHttpQuyTac):
                return DungProblem(
                    httpContext,
                    ngonNgu,
                    maHttpQuyTac,
                    quyTac.MaLoi,
                    TaiNguyenLoi.LayChiTietLoi(quyTac.MaLoi, quyTac.KhoaNoiBo, quyTac.ThamSo, quyTac.Message, ngonNgu));

            case ValidationException duLieu:
                var truongLoi = duLieu.Errors
                    .GroupBy(l => ChuyenCamelCase(l.PropertyName))
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(l => TaiNguyenLoi.LayThongDiepQuyTacValidation(l.ErrorCode, l.ErrorMessage, ngonNgu)).ToArray());
                return DungProblem(
                    httpContext,
                    ngonNgu,
                    StatusCodes.Status400BadRequest,
                    "DU_LIEU_KHONG_HOP_LE",
                    TaiNguyenLoi.LayThongDiepKhoaNoiBo("validation.du_lieu_khong_hop_le", null, ngonNgu),
                    truongLoi);

            case BadHttpRequestException badHttpRequest:
                if (badHttpRequest.StatusCode == StatusCodes.Status400BadRequest)
                {
                    return DungProblem(
                        httpContext,
                        ngonNgu,
                        StatusCodes.Status400BadRequest,
                        "DU_LIEU_KHONG_HOP_LE",
                        TaiNguyenLoi.LayThongDiepKhoaNoiBo("validation.sai_dinh_dang", null, ngonNgu));
                }

                return DungProblem(
                    httpContext,
                    ngonNgu,
                    badHttpRequest.StatusCode,
                    maLoi: null,
                    chiTiet: null);

            case DbUpdateConcurrencyException:
                return DungProblem(
                    httpContext,
                    ngonNgu,
                    StatusCodes.Status409Conflict,
                    "XUNG_DOT_CAP_NHAT",
                    TaiNguyenLoi.LayThongDiepKhoaNoiBo("db.xung_dot_cap_nhat", null, ngonNgu));

            default:
                nhatKy.LogError(loi, "Lỗi không xử lý được khi xử lý {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
                return DungProblem(httpContext, ngonNgu, StatusCodes.Status500InternalServerError, null, null);
        }
    }
}

