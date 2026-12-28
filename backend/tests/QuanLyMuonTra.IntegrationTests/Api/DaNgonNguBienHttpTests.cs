using System.Globalization;
using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuanLyMuonTra.Api.Auth;
using QuanLyMuonTra.Api.Loi;
using QuanLyMuonTra.Api.MuonTra;
using QuanLyMuonTra.Api.NgonNgu;
using QuanLyMuonTra.Api.SinhVien;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.SinhVien.Contracts;
using QuanLyMuonTra.Modules.ViPham.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.Api;

/// <summary>
/// Kiểm thử B02 (catalog tài nguyên), B03–B04 (middleware HTTP/Vary/Content-Language),
/// và B09–B10 (XuLyLoiToanCuc 33 mã × vi/en, Validation, F04).
/// </summary>
public sealed class DaNgonNguBienHttpTests
{
    [Fact]
    public void B02_TaiNguyenLoi_Du33MaLoi_VaHopLeNfcPlaceholder()
    {
        TaiNguyenLoi.KiemTraHopLe();

        Assert.Equal(33, MaLoiNghiepVu.TatCa.Count);
        foreach (var maLoi in MaLoiNghiepVu.TatCa.Keys)
        {
            Assert.False(string.IsNullOrWhiteSpace(TaiNguyenLoi.LayThongDiepMaLoi(maLoi, NgonNguUngDung.Vi)));
            Assert.False(string.IsNullOrWhiteSpace(TaiNguyenLoi.LayThongDiepMaLoi(maLoi, NgonNguUngDung.En)));
        }
    }

    [Theory]
    [InlineData("vi-VN")]
    [InlineData("en-US")]
    public void B02_TaiNguyenLoi_KhongPhuThuocCurrentCulture(string cultureName)
    {
        var cu = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
            Assert.Equal("Conflict", TaiNguyenLoi.LayTieuDeHttp(409, NgonNguUngDung.En));
            Assert.Equal("Xung đột", TaiNguyenLoi.LayTieuDeHttp(409, NgonNguUngDung.Vi));
            Assert.Equal(
                "This request expired at the end of the day.",
                TaiNguyenLoi.LayThongDiepKhoaNoiBo("duyet.het_han_trong_ngay", null, NgonNguUngDung.En));
        }
        finally
        {
            CultureInfo.CurrentCulture = cu;
        }
    }

    [Fact]
    public void B03_NoiVary_BaoToanOrigin_VaKhongGhiDeDauSao()
    {
        var headers = new HeaderDictionary { ["Vary"] = "Origin" };
        MiddlewareNgonNgu.NoiVary(headers, NgonNguUngDungExtensions.TenHeaderYeuCau);
        Assert.Equal("Origin, X-App-Language", headers["Vary"].ToString());

        MiddlewareNgonNgu.NoiVary(headers, NgonNguUngDungExtensions.TenHeaderYeuCau);
        Assert.Equal("Origin, X-App-Language", headers["Vary"].ToString());

        var wildcard = new HeaderDictionary { ["Vary"] = "*" };
        MiddlewareNgonNgu.NoiVary(wildcard, NgonNguUngDungExtensions.TenHeaderYeuCau);
        Assert.Equal("*", wildcard["Vary"].ToString());
    }

    [Fact]
    public async Task B03_MiddlewareNgonNgu_ChonEn_KhongDungAcceptLanguage_VaBoQuaHealth()
    {
        var options = Options.Create(new TuyChonHeThongNgonNgu { BatTieuDePhanHoi = true });
        NgonNguUngDung? captured = null;

        var middleware = new MiddlewareNgonNgu(ctx =>
        {
            captured = ctx.LayNgonNgu();
            ctx.Response.StatusCode = StatusCodes.Status200OK;
            return Task.CompletedTask;
        }, options);

        // API với X-App-Language: en
        var ctxEn = new DefaultHttpContext();
        ctxEn.Request.Path = "/api/v1/sv/toi";
        ctxEn.Request.Method = HttpMethods.Get;
        ctxEn.Request.Headers[NgonNguUngDungExtensions.TenHeaderYeuCau] = "en";
        await middleware.InvokeAsync(ctxEn);
        Assert.Equal(NgonNguUngDung.En, captured);

        // API thiếu X-App-Language nhưng có Accept-Language: en => vẫn phải ra vi
        var ctxAccept = new DefaultHttpContext();
        ctxAccept.Request.Path = "/api/v1/sv/toi";
        ctxAccept.Request.Method = HttpMethods.Get;
        ctxAccept.Request.Headers.AcceptLanguage = "en-US,en;q=0.9";
        await middleware.InvokeAsync(ctxAccept);
        Assert.Equal(NgonNguUngDung.Vi, captured);

        // Health endpoint => bỏ qua hoàn toàn (không ghi vào HttpContext.Items)
        var ctxHealth = new DefaultHttpContext();
        ctxHealth.Request.Path = "/health";
        ctxHealth.Request.Method = HttpMethods.Get;
        ctxHealth.Request.Headers[NgonNguUngDungExtensions.TenHeaderYeuCau] = "en";
        await middleware.InvokeAsync(ctxHealth);
        Assert.Empty(ctxHealth.Items);
    }

    [Fact]
    public async Task B09_XuLyLoiToanCuc_33MaLoi_TraVeDungStatusMaLoiVaNgonNgu()
    {
        var handler = new XuLyLoiToanCuc(NullLogger<XuLyLoiToanCuc>.Instance);

        foreach (var (maLoi, maHttpKyVong) in MaLoiNghiepVu.TatCa)
        {
            foreach (var ngonNgu in new[] { NgonNguUngDung.Vi, NgonNguUngDung.En })
            {
                var ctx = new DefaultHttpContext();
                ctx.Request.Path = "/api/v1/sv/dang-ky-cho";
                ctx.GanNgonNgu(ngonNgu);
                var body = new MemoryStream();
                ctx.Response.Body = body;

                var handled = await handler.TryHandleAsync(
                    ctx,
                    new LoiNghiepVuException(maLoi, "Thông điệp kiểm thử tiếng Việt"),
                    CancellationToken.None);

                Assert.True(handled);
                Assert.Equal(maHttpKyVong, ctx.Response.StatusCode);
                Assert.Equal(ngonNgu.LayMa(), ctx.Response.Headers[NgonNguUngDungExtensions.TenHeaderPhanHoi].ToString());

                body.Position = 0;
                using var doc = await JsonDocument.ParseAsync(body);
                Assert.Equal(maHttpKyVong, doc.RootElement.GetProperty("status").GetInt32());
                Assert.Equal(maLoi, doc.RootElement.GetProperty("maLoi").GetString());
                Assert.True(doc.RootElement.TryGetProperty("traceId", out _));
                Assert.Equal(
                    TaiNguyenLoi.LayTieuDeHttp(maHttpKyVong, ngonNgu),
                    doc.RootElement.GetProperty("title").GetString());

                if (ngonNgu == NgonNguUngDung.En)
                {
                    Assert.Equal(
                        TaiNguyenLoi.LayThongDiepMaLoi(maLoi, NgonNguUngDung.En),
                        doc.RootElement.GetProperty("detail").GetString());
                }
            }
        }
    }

    [Fact]
    public async Task B09_XuLyLoiToanCuc_500_CheChiTietVaKhongCoMaLoi()
    {
        var handler = new XuLyLoiToanCuc(NullLogger<XuLyLoiToanCuc>.Instance);
        var ctx = new DefaultHttpContext();
        ctx.Request.Path = "/api/v1/sv/toi";
        ctx.GanNgonNgu(NgonNguUngDung.En);
        var body = new MemoryStream();
        ctx.Response.Body = body;

        await handler.TryHandleAsync(ctx, new InvalidOperationException("SELECT * FROM secret_table"), CancellationToken.None);

        Assert.Equal(500, ctx.Response.StatusCode);
        body.Position = 0;
        using var doc = await JsonDocument.ParseAsync(body);
        Assert.Equal("System error", doc.RootElement.GetProperty("title").GetString());
        Assert.False(doc.RootElement.TryGetProperty("maLoi", out _));
        Assert.False(doc.RootElement.TryGetProperty("detail", out _));
        Assert.DoesNotContain("secret_table", doc.RootElement.GetRawText());
    }

    [Fact]
    public async Task B10_XuLyLoiToanCuc_Validation_BaoToanChiSoVaThuTu()
    {
        var handler = new XuLyLoiToanCuc(NullLogger<XuLyLoiToanCuc>.Instance);
        var ctx = new DefaultHttpContext();
        ctx.Request.Path = "/api/v1/sv/phieu-yeu-cau-muon";
        ctx.GanNgonNgu(NgonNguUngDung.En);
        var body = new MemoryStream();
        ctx.Response.Body = body;

        var loi = new ValidationException(
        [
            new ValidationFailure("DsLoaiVaSoLuong[0].SoLuong", "Số lượng phải lớn hơn 0.") { ErrorCode = "GreaterThanValidator" },
            new ValidationFailure("DsLoaiVaSoLuong[0].SoLuong", "Không được để trống.") { ErrorCode = "NotEmptyValidator" }
        ]);

        await handler.TryHandleAsync(ctx, loi, CancellationToken.None);

        Assert.Equal(400, ctx.Response.StatusCode);
        body.Position = 0;
        using var doc = await JsonDocument.ParseAsync(body);
        var errors = doc.RootElement.GetProperty("errors");
        var ds = errors.GetProperty("dsLoaiVaSoLuong[0].soLuong").EnumerateArray().Select(x => x.GetString()!).ToArray();
        Assert.Equal<string>(["This value must be greater than the minimum.", "This field is required."], ds);
    }

    [Fact]
    public void B10_BoDichLyDoF04_PhanBietDaNguyenNhanVaGiuTrungMa()
    {
        // KetQuaKiemTraPhieuDto: cùng maLoi TRANG_THAI_KHONG_HOP_LE nhưng 2 câu khác nhau
        var saiTrangThai = new KetQuaKiemTraPhieuDto(
            false,
            [new LyDoDto("TRANG_THAI_KHONG_HOP_LE", "Phiếu YC01 đang ở trạng thái DA_HUY.", "duyet.sai_trang_thai")],
            []);
        var hetHan = new KetQuaKiemTraPhieuDto(
            false,
            [new LyDoDto("TRANG_THAI_KHONG_HOP_LE", "Phiếu YC01 hết hiệu lực BR-30.", "duyet.het_han_trong_ngay")],
            []);

        Assert.Equal(
            "This request cannot be approved in its current state.",
            BoDichLyDoF04.Dich(saiTrangThai, NgonNguUngDung.En).DsLyDo[0].ThongDiep);
        Assert.Equal(
            "This request expired at the end of the day.",
            BoDichLyDoF04.Dich(hetHan, NgonNguUngDung.En).DsLyDo[0].ThongDiep);

        // KetQuaXetMoKhoaDto: giữ nguyên 2 dòng trùng maLoi SV_BI_KHOA_QUYEN_MUON
        var conKhoa = new KetQuaXetMoKhoaDto(
            "SV-A",
            "TAM_KHOA",
            false,
            [
                new LyDoConKhoaDto("SV_BI_KHOA_QUYEN_MUON", "Còn 2 biên bản.", "vipham.con_bien_ban_chua_nop", new Dictionary<string, string> { ["soLuong"] = "2" }),
                new LyDoConKhoaDto("SV_BI_KHOA_QUYEN_MUON", "Còn 1 thiết bị.", "vipham.con_thiet_bi_chua_tra", new Dictionary<string, string> { ["soLuong"] = "1" })
            ]);
        var daDich = BoDichLyDoF04.Dich(conKhoa, NgonNguUngDung.En);
        Assert.Equal(2, daDich.DsLyDoConKhoa.Count);
        Assert.Equal("There are 2 unpaid violation records.", daDich.DsLyDoConKhoa[0].ThongDiep);
        Assert.Equal("There is 1 unreturned item(s) on an overdue loan.", daDich.DsLyDoConKhoa[1].ThongDiep);

        // KhoaNoiBo và ThamSo không được xuất hiện trên JSON
        var json = JsonSerializer.Serialize(daDich);
        Assert.DoesNotContain("KhoaNoiBo", json);
        Assert.DoesNotContain("ThamSo", json);

        // SinhVienTheInfoResponse
        var sv = new SinhVienTheInfoResponse(
            "SV-A", "Nguyễn A", "L1", "K1", "N1", "Nhóm 1",
            new DateOnly(2026, 1, 1), "DANG_HOC", "TAM_KHOA", 0, 2, [], false,
            [new LyDoKhongHopLeDto("SV_BI_KHOA_QUYEN_MUON", "Quyền mượn bị khóa.", "sv.bi_khoa_quyen_muon")]);
        Assert.Equal(
            "Borrowing privileges are suspended.",
            BoDichLyDoF04.Dich(sv, NgonNguUngDung.En).DsLyDoKhongHopLe[0].ThongDiep);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("vi-VN")]
    public async Task P1_1_ValidationTiengViet_DungCatalog_KhongPhuThuocCultureMay(string cultureName)
    {
        var cu = CultureInfo.CurrentCulture;
        var cuUi = CultureInfo.CurrentUICulture;
        try
        {
            var culture = CultureInfo.GetCultureInfo(cultureName);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            var handler = new XuLyLoiToanCuc(NullLogger<XuLyLoiToanCuc>.Instance);

            // DangNhapNhanVienValidator thiếu tên đăng nhập
            var loginResult = await new DangNhapNhanVienValidator()
                .ValidateAsync(new DangNhapNhanVienRequest("", "mat-khau"));
            Assert.False(loginResult.IsValid);

            var ctxLogin = new DefaultHttpContext();
            ctxLogin.Request.Path = "/api/v1/auth/nhan-vien/dang-nhap";
            ctxLogin.GanNgonNgu(NgonNguUngDung.Vi);
            var bodyLogin = new MemoryStream();
            ctxLogin.Response.Body = bodyLogin;

            await handler.TryHandleAsync(ctxLogin, new ValidationException(loginResult.Errors), CancellationToken.None);
            bodyLogin.Position = 0;
            using var docLogin = await JsonDocument.ParseAsync(bodyLogin);
            var loginErrors = docLogin.RootElement.GetProperty("errors")
                .GetProperty("tenDangNhap")
                .EnumerateArray()
                .Select(x => x.GetString()!)
                .ToArray();
            Assert.Contains("Trường này không được để trống.", loginErrors);
            Assert.DoesNotContain(loginErrors, s => s.Contains("must not be empty", StringComparison.OrdinalIgnoreCase));

            // GuiYeuCauMuonValidator số lượng = 0
            var ycResult = await new GuiYeuCauMuonValidator()
                .ValidateAsync(new GuiYeuCauMuonRequest(
                    Guid.NewGuid(),
                    4,
                    [new LoaiVaSoLuongRequest(Guid.NewGuid(), 0)]));
            Assert.False(ycResult.IsValid);

            var ctxYc = new DefaultHttpContext();
            ctxYc.Request.Path = "/api/v1/sv/phieu-yeu-cau-muon";
            ctxYc.GanNgonNgu(NgonNguUngDung.Vi);
            var bodyYc = new MemoryStream();
            ctxYc.Response.Body = bodyYc;

            await handler.TryHandleAsync(ctxYc, new ValidationException(ycResult.Errors), CancellationToken.None);
            bodyYc.Position = 0;
            using var docYc = await JsonDocument.ParseAsync(bodyYc);
            var ycErrors = docYc.RootElement.GetProperty("errors")
                .GetProperty("dsLoaiVaSoLuong[0].soLuong")
                .EnumerateArray()
                .Select(x => x.GetString()!)
                .ToArray();
            Assert.Contains("Giá trị phải lớn hơn ngưỡng tối thiểu.", ycErrors);
            Assert.DoesNotContain(ycErrors, s => s.Contains("must be greater than", StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            CultureInfo.CurrentCulture = cu;
            CultureInfo.CurrentUICulture = cuUi;
        }
    }

    [Fact]
    public async Task P1_2_XuLyLoiToanCuc_DuyetPhieu_PhanBietSaiTrangThaiVaHetHanTrongNgay()
    {
        var handler = new XuLyLoiToanCuc(NullLogger<XuLyLoiToanCuc>.Instance);

        var loiSaiTrangThai = new LoiNghiepVuException(
            "TRANG_THAI_KHONG_HOP_LE",
            "Phiếu yêu cầu YC01 không còn ở trạng thái chờ duyệt.",
            "duyet.sai_trang_thai",
            new Dictionary<string, string> { ["maYeuCau"] = "YC01", ["trangThai"] = "DaHuy" });
        var loiHetHan = new LoiNghiepVuException(
            "TRANG_THAI_KHONG_HOP_LE",
            "Phiếu yêu cầu YC01 đã hết hiệu lực do quá hạn trong ngày (BR-30).",
            "duyet.het_han_trong_ngay",
            new Dictionary<string, string> { ["maYeuCau"] = "YC01" });

        var ctx1 = new DefaultHttpContext();
        ctx1.Request.Path = "/api/v1/quay/phieu-yeu-cau-muon/YC01/duyet";
        ctx1.GanNgonNgu(NgonNguUngDung.En);
        var body1 = new MemoryStream();
        ctx1.Response.Body = body1;
        await handler.TryHandleAsync(ctx1, loiSaiTrangThai, CancellationToken.None);
        body1.Position = 0;
        using var doc1 = await JsonDocument.ParseAsync(body1);

        var ctx2 = new DefaultHttpContext();
        ctx2.Request.Path = "/api/v1/quay/phieu-yeu-cau-muon/YC01/duyet";
        ctx2.GanNgonNgu(NgonNguUngDung.En);
        var body2 = new MemoryStream();
        ctx2.Response.Body = body2;
        await handler.TryHandleAsync(ctx2, loiHetHan, CancellationToken.None);
        body2.Position = 0;
        using var doc2 = await JsonDocument.ParseAsync(body2);

        Assert.Equal(409, ctx1.Response.StatusCode);
        Assert.Equal(409, ctx2.Response.StatusCode);
        Assert.Equal("This request cannot be approved in its current state.", doc1.RootElement.GetProperty("detail").GetString());
        Assert.Equal("This request expired at the end of the day.", doc2.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task P1_1_CacRuleNghiepVuMust_GiuDungThongDiepViVaDichEn()
    {
        var handler = new XuLyLoiToanCuc(NullLogger<XuLyLoiToanCuc>.Instance);

        var maLoai = Guid.NewGuid();
        var ycTrung = await new GuiYeuCauMuonValidator().ValidateAsync(new GuiYeuCauMuonRequest(
            Guid.NewGuid(),
            4,
            [new LoaiVaSoLuongRequest(maLoai, 1), new LoaiVaSoLuongRequest(maLoai, 2)]));
        Assert.False(ycTrung.IsValid);

        var maAnh = Guid.NewGuid();
        var dsAnh6Trung = new[] { maAnh, maAnh, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
        var ktAnh = await new GhiKetQuaKiemTraValidator().ValidateAsync(new GhiKetQuaKiemTraRequest(
            [new KetQuaKiemTraThietBiRequest("TB-01", "HU_HONG", "Trầy", Guid.NewGuid(), dsAnh6Trung)]));
        Assert.False(ktAnh.IsValid);

        foreach (var ngonNgu in new[] { NgonNguUngDung.Vi, NgonNguUngDung.En })
        {
            var ctxYc = new DefaultHttpContext();
            ctxYc.Request.Path = "/api/v1/sv/phieu-yeu-cau-muon";
            ctxYc.GanNgonNgu(ngonNgu);
            var bodyYc = new MemoryStream();
            ctxYc.Response.Body = bodyYc;
            await handler.TryHandleAsync(ctxYc, new ValidationException(ycTrung.Errors), CancellationToken.None);
            bodyYc.Position = 0;
            using var docYc = await JsonDocument.ParseAsync(bodyYc);
            var msgYc = docYc.RootElement.GetProperty("errors").GetProperty("dsLoaiVaSoLuong")[0].GetString();

            var ctxAnh = new DefaultHttpContext();
            ctxAnh.Request.Path = "/api/v1/quay/phieu-muon/PM01/ket-qua-kiem-tra";
            ctxAnh.GanNgonNgu(ngonNgu);
            var bodyAnh = new MemoryStream();
            ctxAnh.Response.Body = bodyAnh;
            await handler.TryHandleAsync(ctxAnh, new ValidationException(ktAnh.Errors), CancellationToken.None);
            bodyAnh.Position = 0;
            using var docAnh = await JsonDocument.ParseAsync(bodyAnh);
            var msgsAnh = docAnh.RootElement.GetProperty("errors")
                .GetProperty("dsKetQua[0].dsMaAnh")
                .EnumerateArray()
                .Select(x => x.GetString()!)
                .ToArray();

            if (ngonNgu == NgonNguUngDung.Vi)
            {
                Assert.Equal("Mỗi loại thiết bị chỉ xuất hiện một dòng.", msgYc);
                Assert.Contains("Mỗi thiết bị tối đa 5 ảnh.", msgsAnh);
                Assert.Contains("Mã ảnh không được trùng nhau.", msgsAnh);
            }
            else
            {
                Assert.Equal("Each equipment type may appear only once.", msgYc);
                Assert.Contains("Each equipment item may have at most 5 photos.", msgsAnh);
                Assert.Contains("Photo IDs must not be duplicated.", msgsAnh);
            }
        }
    }
}

