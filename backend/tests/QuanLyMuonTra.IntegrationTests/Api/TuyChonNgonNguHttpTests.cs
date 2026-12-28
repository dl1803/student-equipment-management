using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using QuanLyMuonTra.Api.Auth;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.TaiKhoan.Domain;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.Api;

public sealed class TuyChonNgonNguHttpTests : IAsyncLifetime
{
    private const string BiMatJwt = "chuoi-khoa-jwt-kiem-thu-it-nhat-32-ky-tu-tro-len";
    private const string NguoiPhatHanh = "quan-ly-muon-tra-b2";
    private const string DoiTuongNhan = "quan-ly-muon-tra-b2";
    private const string DuongDan = "/api/v1/auth/ngon-ngu";

    private readonly DongHoGia _dongHo = new(new DateTimeOffset(2026, 12, 28, 9, 0, 0, TimeSpan.Zero));
    private readonly List<string> _cacMaSv = [];
    private readonly List<Guid> _cacMaNguoiDung = [];

    private WebApplicationFactory<Program>? _factory;
    private HttpClient? _client;

    public Task InitializeAsync()
    {
        try
        {
            _ = KetNoiKiemThu.LayChuoiKetNoi();
        }
        catch
        {
            return Task.CompletedTask;
        }

        _factory = TaoFactory(batApiTuyChon: true);
        _client = _factory.CreateClient();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        if (_factory is not null)
        {
            try
            {
                await DonDuLieuAsync();
            }
            catch
            {
            }
        }

        _client?.Dispose();
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }
    }

    private WebApplicationFactory<Program> TaoFactory(bool batApiTuyChon) =>
        new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:Default", KetNoiKiemThu.LayChuoiKetNoi());
                builder.UseSetting("Jwt:Secret", BiMatJwt);
                builder.UseSetting("Jwt:Issuer", NguoiPhatHanh);
                builder.UseSetting("Jwt:Audience", DoiTuongNhan);
                builder.UseSetting("Jwt:ExpiryMinutes", "60");
                builder.UseSetting("Jwt:RefreshTokenDays", "7");
                builder.UseSetting("Cors:AllowedOrigins", "http://localhost:5173");
                builder.UseSetting("NgonNgu:BatApiTuyChon", batApiTuyChon ? "true" : "false");
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IClock>();
                    services.AddSingleton<IClock>(_dongHo);
                });
            });

    [CanKetNoiTestFact]
    public async Task B05_F01_SinhVienNhanVienQuanTri_DocNullKhongInsert_GhiVaDocLai()
    {
        var maSv = await TaoSinhVienAsync($"B2-SV-{Guid.NewGuid():N}"[..18]);
        var maNv = await TaoNhanVienAsync(MaTrangThaiKhoa.HoatDong);
        var maQt = await TaoQuanTriAsync(MaTrangThaiKhoa.HoatDong);

        var cacTruongHop = new[]
        {
            (Token: TaoToken(maSv, MaVaiTro.SinhVien), MaSv: (string?)maSv, MaNd: (Guid?)null),
            (Token: TaoToken(maNv.ToString(), MaVaiTro.NhanVien), MaSv: (string?)null, MaNd: (Guid?)maNv),
            (Token: TaoToken(maQt.ToString(), MaVaiTro.QuanTri), MaSv: (string?)null, MaNd: (Guid?)maQt)
        };

        foreach (var tc in cacTruongHop)
        {
            var getDau = await GoiAsync(HttpMethod.Get, DuongDan, tc.Token, "en");
            Assert.Equal(HttpStatusCode.OK, getDau.StatusCode);
            Assert.Equal("en", LayContentLanguage(getDau));
            Assert.Equal("{\"ngonNgu\":null}", await getDau.Content.ReadAsStringAsync());
            Assert.Equal(0L, await DemHangTuyChonAsync(tc.MaSv, tc.MaNd));

            var putEn = await GoiPutThoAsync(DuongDan, tc.Token, "{\"ngonNgu\":\"en\"}", "application/json", "en");
            Assert.Equal(HttpStatusCode.OK, putEn.StatusCode);
            Assert.Equal("{\"ngonNgu\":\"en\"}", await putEn.Content.ReadAsStringAsync());
            Assert.Equal(1L, await DemHangTuyChonAsync(tc.MaSv, tc.MaNd));

            var getVoiHeaderVi = await GoiAsync(HttpMethod.Get, DuongDan, tc.Token, "vi");
            Assert.Equal(HttpStatusCode.OK, getVoiHeaderVi.StatusCode);
            Assert.Equal("vi", LayContentLanguage(getVoiHeaderVi));
            Assert.Equal("{\"ngonNgu\":\"en\"}", await getVoiHeaderVi.Content.ReadAsStringAsync());

            var putVi = await GoiPutThoAsync(DuongDan, tc.Token, "{\"ngonNgu\":\"vi\"}", "application/json", "vi");
            Assert.Equal(HttpStatusCode.OK, putVi.StatusCode);
            Assert.Equal("{\"ngonNgu\":\"vi\"}", await putVi.Content.ReadAsStringAsync());
            Assert.Equal(1L, await DemHangTuyChonAsync(tc.MaSv, tc.MaNd));
        }

        var maSv2 = await TaoSinhVienAsync($"B2-SV-{Guid.NewGuid():N}"[..18]);
        var songSong = await Task.WhenAll(
            GoiPutThoAsync(DuongDan, TaoToken(maSv, MaVaiTro.SinhVien), "{\"ngonNgu\":\"en\"}", "application/json", "en"),
            GoiPutThoAsync(DuongDan, TaoToken(maSv2, MaVaiTro.SinhVien), "{\"ngonNgu\":\"vi\"}", "application/json", "vi"));

        Assert.All(songSong, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(1L, await DemHangTuyChonAsync(maSv, null));
        Assert.Equal(1L, await DemHangTuyChonAsync(maSv2, null));
    }

    [CanKetNoiTestFact]
    public async Task B06_CungTaiKhoanGhiDongThoi_KhongLoiVaKhongTaoEmail()
    {
        var maSv = await TaoSinhVienAsync($"B2-CC-{Guid.NewGuid():N}"[..18]);
        var token = TaoToken(maSv, MaVaiTro.SinhVien);
        var emailTruoc = await DemEmailCuaSinhVienAsync(maSv);

        var ketQua = await Task.WhenAll(
            Enumerable.Range(0, 6).Select(i =>
                GoiPutThoAsync(DuongDan, token, i % 2 == 0 ? "{\"ngonNgu\":\"en\"}" : "{\"ngonNgu\":\"vi\"}", "application/json", "en")));

        Assert.All(ketQua, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(1L, await DemHangTuyChonAsync(maSv, null));
        Assert.Equal(emailTruoc, await DemEmailCuaSinhVienAsync(maSv));

        var getCuoi = await GoiAsync(HttpMethod.Get, DuongDan, token, "en");
        Assert.Equal(HttpStatusCode.OK, getCuoi.StatusCode);
        var json = await DocJsonAsync(getCuoi);
        var giaTri = json.GetProperty("ngonNgu").GetString();
        Assert.True(giaTri is "vi" or "en");
    }

    [CanKetNoiTestFact]
    public async Task B07_F02_TuChoiDuLieuAm_MediaType_VaKichThuoc()
    {
        var maSv = await TaoSinhVienAsync($"B2-NEG-{Guid.NewGuid():N}"[..18]);
        var token = TaoToken(maSv, MaVaiTro.SinhVien);

        var putKhoiTao = await GoiPutThoAsync(DuongDan, token, "{\"ngonNgu\":\"vi\"}", "application/json", "en");
        Assert.Equal(HttpStatusCode.OK, putKhoiTao.StatusCode);

        var f02 = await GoiPutThoAsync(DuongDan, token, "{\"ngonNgu\":\"en-US\"}", "application/json", "en");
        Assert.Equal(HttpStatusCode.BadRequest, f02.StatusCode);
        Assert.Equal("application/problem+json", f02.Content.Headers.ContentType?.MediaType);
        var f02Json = await DocJsonAsync(f02);
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", f02Json.GetProperty("maLoi").GetString());
        Assert.Equal("Invalid data", f02Json.GetProperty("title").GetString());
        Assert.Equal("The submitted data is invalid.", f02Json.GetProperty("detail").GetString());
        Assert.Equal(DuongDan, f02Json.GetProperty("instance").GetString());
        Assert.Equal("Choose Vietnamese or English.", f02Json.GetProperty("errors").GetProperty("ngonNgu")[0].GetString());

        var cacBodyCoLoiTruong = new[]
        {
            "{}",
            "{\"ngonNgu\":null}",
            "{\"ngonNgu\":123}",
            "{\"ngonNgu\":{}}",
            "{\"ngonNgu\":\" en \"}"
        };

        foreach (var body in cacBodyCoLoiTruong)
        {
            var resp = await GoiPutThoAsync(DuongDan, token, body, "application/json", "en");
            Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
            var json = await DocJsonAsync(resp);
            Assert.Equal("DU_LIEU_KHONG_HOP_LE", json.GetProperty("maLoi").GetString());
            Assert.True(json.GetProperty("errors").TryGetProperty("ngonNgu", out _));
        }

        var cacBodyLoiChung = new[]
        {
            string.Empty,
            "{\"NgonNgu\":\"en\"}",
            "{\"ngonNgu\":\"vi\",\"ngonNgu\":\"en\"}",
            "{\"ngonNgu\":\"vi\",\"ngon\\u004Egu\":\"en\"}",
            "{\"ngonNgu\":\"en\",\"maSV\":\"SV-B\"}",
            "{\"ngonNgu\":\"en\",\"role\":\"QUAN_TRI\"}",
            "{invalid",
            "/* comment */{\"ngonNgu\":\"en\"}",
            "{\"ngonNgu\":\"en\",}",
            "{\"ngonNgu\":\"en\"}{\"ngonNgu\":\"vi\"}",
            "{\"ngonNgu\":\"\\uD800\"}",
            "{\"ngon\\uD800\":\"en\"}"
        };

        foreach (var body in cacBodyLoiChung)
        {
            var maSvRieng = await TaoSinhVienAsync($"B2-BC-{Guid.NewGuid():N}"[..18]);
            var tokenRieng = TaoToken(maSvRieng, MaVaiTro.SinhVien);
            var resp = await GoiPutThoAsync(DuongDan, tokenRieng, body, "application/json", "en");
            Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
            Assert.Equal("DU_LIEU_KHONG_HOP_LE", (await DocJsonAsync(resp)).GetProperty("maLoi").GetString());
            Assert.Equal(0L, await DemHangTuyChonAsync(maSvRieng, null));
        }

        var saiMedia = await GoiPutThoAsync(DuongDan, token, "{\"ngonNgu\":\"en\"}", "text/plain", "en");
        Assert.Equal(HttpStatusCode.UnsupportedMediaType, saiMedia.StatusCode);
        Assert.False((await DocJsonAsync(saiMedia)).TryGetProperty("maLoi", out _));

        var saiCharset = await GoiPutThoAsync(DuongDan, token, "{\"ngonNgu\":\"en\"}", "application/json; charset=iso-8859-1", "en");
        Assert.Equal(HttpStatusCode.UnsupportedMediaType, saiCharset.StatusCode);

        var maSvPad = await TaoSinhVienAsync($"B2-PD-{Guid.NewGuid():N}"[..18]);
        var tokenPad = TaoToken(maSvPad, MaVaiTro.SinhVien);
        var jsonNho = "{\"ngonNgu\":\"en\"}";
        var dung1024 = jsonNho + new string(' ', 1024 - Encoding.UTF8.GetByteCount(jsonNho));
        var vuot1025 = jsonNho + new string(' ', 1025 - Encoding.UTF8.GetByteCount(jsonNho));

        var ok1024 = await GoiPutThoAsync(DuongDan, tokenPad, dung1024, "application/json; charset=utf-8", "en");
        Assert.Equal(HttpStatusCode.OK, ok1024.StatusCode);

        var qua1025 = await GoiPutThoAsync(DuongDan, tokenPad, vuot1025, "application/json", "en");
        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, qua1025.StatusCode);
        Assert.False((await DocJsonAsync(qua1025)).TryGetProperty("maLoi", out _));

        var qua1025Chunked = await GoiPutChunkedAsync(DuongDan, tokenPad, Encoding.UTF8.GetBytes(vuot1025), "en");
        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, qua1025Chunked.StatusCode);

        var getCoBody = new HttpRequestMessage(HttpMethod.Get, DuongDan)
        {
            Content = new StringContent(" ", Encoding.UTF8, "text/plain")
        };
        getCoBody.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        Assert.Equal(HttpStatusCode.BadRequest, (await _client!.SendAsync(getCoBody)).StatusCode);

        var getCoQuery = await GoiAsync(HttpMethod.Get, $"{DuongDan}?maSV=SV-B", token, "en");
        Assert.Equal(HttpStatusCode.BadRequest, getCoQuery.StatusCode);
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", (await DocJsonAsync(getCoQuery)).GetProperty("maLoi").GetString());

        var putCoQuery = await GoiPutThoAsync($"{DuongDan}?maSV=SV-B", token, "{\"ngonNgu\":\"en\"}", "application/json", "en");
        Assert.Equal(HttpStatusCode.BadRequest, putCoQuery.StatusCode);

        var getKiemTra = await GoiAsync(HttpMethod.Get, DuongDan, token, "en");
        Assert.Equal("{\"ngonNgu\":\"vi\"}", await getKiemTra.Content.ReadAsStringAsync());
    }

    [CanKetNoiTestFact]
    public async Task B08_PhanQuyen_ChinhSachHaiNhanh_VaCoTat()
    {
        var khongToken = await GoiAsync(HttpMethod.Get, DuongDan, null, "en");
        Assert.Equal(HttpStatusCode.Unauthorized, khongToken.StatusCode);
        Assert.Equal("CHUA_XAC_THUC", (await DocJsonAsync(khongToken)).GetProperty("maLoi").GetString());

        var hetHan = await GoiAsync(HttpMethod.Get, DuongDan, TaoToken("SV-X", MaVaiTro.SinhVien, DateTime.UtcNow.AddMinutes(-10)), "en");
        Assert.Equal(HttpStatusCode.Unauthorized, hetHan.StatusCode);

        var thieuSub = await GoiAsync(HttpMethod.Get, DuongDan, TaoToken(null, MaVaiTro.SinhVien), "en");
        Assert.Equal(HttpStatusCode.Forbidden, thieuSub.StatusCode);
        Assert.Equal("KHONG_DU_QUYEN", (await DocJsonAsync(thieuSub)).GetProperty("maLoi").GetString());

        var roleLa = await GoiAsync(HttpMethod.Get, DuongDan, TaoToken("SV-X", "KHACH"), "en");
        Assert.Equal(HttpStatusCode.Forbidden, roleLa.StatusCode);
        Assert.Equal("KHONG_DU_QUYEN", (await DocJsonAsync(roleLa)).GetProperty("maLoi").GetString());

        var nvBiKhoa = await TaoNhanVienAsync(MaTrangThaiKhoa.BiKhoa);
        var respNvBiKhoa = await GoiAsync(HttpMethod.Get, DuongDan, TaoToken(nvBiKhoa.ToString(), MaVaiTro.NhanVien), "en");
        Assert.Equal(HttpStatusCode.Forbidden, respNvBiKhoa.StatusCode);
        Assert.Equal("TAI_KHOAN_BI_KHOA", (await DocJsonAsync(respNvBiKhoa)).GetProperty("maLoi").GetString());

        var nvTamKhoaDangNhap = await TaoNhanVienAsync(MaTrangThaiKhoa.TamKhoaDangNhap);
        var respNvTamKhoa = await GoiAsync(HttpMethod.Get, DuongDan, TaoToken(nvTamKhoaDangNhap.ToString(), MaVaiTro.NhanVien), "en");
        Assert.Equal(HttpStatusCode.Forbidden, respNvTamKhoa.StatusCode);
        Assert.Equal("TAI_KHOAN_BI_KHOA", (await DocJsonAsync(respNvTamKhoa)).GetProperty("maLoi").GetString());

        var svKhongTonTai = await GoiAsync(HttpMethod.Get, DuongDan, TaoToken($"NO-SV-{Guid.NewGuid():N}", MaVaiTro.SinhVien), "en");
        Assert.Equal(HttpStatusCode.Forbidden, svKhongTonTai.StatusCode);
        Assert.Equal("KHONG_DU_QUYEN", (await DocJsonAsync(svKhongTonTai)).GetProperty("maLoi").GetString());

        var svKhoaQuyenMuon = await TaoSinhVienAsync($"B2-KM-{Guid.NewGuid():N}"[..18], "TAM_KHOA");
        var respSvKhoaMuon = await GoiAsync(HttpMethod.Get, DuongDan, TaoToken(svKhoaQuyenMuon, MaVaiTro.SinhVien), "en");
        Assert.Equal(HttpStatusCode.OK, respSvKhoaMuon.StatusCode);

        var svMaUuid = await TaoSinhVienAsync(Guid.NewGuid().ToString());
        var putSvUuid = await GoiPutThoAsync(DuongDan, TaoToken(svMaUuid, MaVaiTro.SinhVien), "{\"ngonNgu\":\"en\"}", "application/json", "en");
        Assert.Equal(HttpStatusCode.OK, putSvUuid.StatusCode);
        Assert.Equal(1L, await DemHangTuyChonAsync(svMaUuid, null));

        await using var factoryTat = TaoFactory(batApiTuyChon: false);
        using var clientTat = factoryTat.CreateClient();
        var reqTat = new HttpRequestMessage(HttpMethod.Get, DuongDan);
        reqTat.Headers.Authorization = new AuthenticationHeaderValue("Bearer", TaoToken(svKhoaQuyenMuon, MaVaiTro.SinhVien));
        var respTat = await clientTat.SendAsync(reqTat);
        Assert.Equal(HttpStatusCode.NotFound, respTat.StatusCode);
    }

    [CanKetNoiTestFact]
    public async Task B20_GioiHanTanSuat_PutRiengTheoChuThe_VaResetCuaSo()
    {
        var maSvA = await TaoSinhVienAsync($"B2-RL-{Guid.NewGuid():N}"[..18]);
        var maSvB = await TaoSinhVienAsync($"B2-RL-{Guid.NewGuid():N}"[..18]);
        var tokenA = TaoToken(maSvA, MaVaiTro.SinhVien);
        var tokenB = TaoToken(maSvB, MaVaiTro.SinhVien);

        for (var i = 0; i < GioiHanTanSuatTuyChonNgonNgu.GioiHanPut; i++)
        {
            var ngonNgu = i % 2 == 0 ? "en" : "vi";
            var resp = await GoiPutThoAsync(DuongDan, tokenA, $"{{\"ngonNgu\":\"{ngonNgu}\"}}", "application/json", ngonNgu);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        }

        var vuot = await GoiPutThoAsync(DuongDan, tokenA, "{\"ngonNgu\":\"en\"}", "application/json", "en", "http://localhost:5173");
        Assert.Equal(HttpStatusCode.TooManyRequests, vuot.StatusCode);
        Assert.Equal("QUA_NHIEU_YEU_CAU", (await DocJsonAsync(vuot)).GetProperty("maLoi").GetString());
        Assert.True(vuot.Headers.RetryAfter?.Delta is not null);
        Assert.True(vuot.Headers.TryGetValues("Access-Control-Expose-Headers", out var exposedHeaders));
        Assert.Contains(exposedHeaders, h => h.Contains("Retry-After", StringComparison.OrdinalIgnoreCase));

        var getA = await GoiAsync(HttpMethod.Get, DuongDan, tokenA, "en");
        Assert.Equal(HttpStatusCode.OK, getA.StatusCode);
        Assert.Equal("{\"ngonNgu\":\"vi\"}", await getA.Content.ReadAsStringAsync());

        var putB = await GoiPutThoAsync(DuongDan, tokenB, "{\"ngonNgu\":\"en\"}", "application/json", "en");
        Assert.Equal(HttpStatusCode.OK, putB.StatusCode);

        _dongHo.Tien(TimeSpan.FromSeconds(61));

        var putASauCuaSo = await GoiPutThoAsync(DuongDan, tokenA, "{\"ngonNgu\":\"en\"}", "application/json", "en");
        Assert.Equal(HttpStatusCode.OK, putASauCuaSo.StatusCode);

        for (var i = 0; i < GioiHanTanSuatTuyChonNgonNgu.GioiHanGet; i++)
        {
            var respGet = await GoiAsync(HttpMethod.Get, DuongDan, tokenA, "en");
            Assert.Equal(HttpStatusCode.OK, respGet.StatusCode);
        }

        var vuotGet = await GoiAsync(HttpMethod.Get, DuongDan, tokenA, "en");
        Assert.Equal(HttpStatusCode.TooManyRequests, vuotGet.StatusCode);
        Assert.Equal("QUA_NHIEU_YEU_CAU", (await DocJsonAsync(vuotGet)).GetProperty("maLoi").GetString());
        Assert.True(vuotGet.Headers.RetryAfter?.Delta is not null);
    }

    private static string TaoToken(string? dinhDanh, string vaiTro, DateTime? hetHan = null)
    {
        var khoa = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(BiMatJwt));
        var thongTinKy = new SigningCredentials(khoa, SecurityAlgorithms.HmacSha256);
        var bayGio = hetHan?.AddMinutes(-15) ?? DateTime.UtcNow;
        var cacClaim = new List<Claim>
        {
            new("role", vaiTro),
            new("jti", Guid.NewGuid().ToString())
        };
        if (dinhDanh is not null)
        {
            cacClaim.Add(new Claim("sub", dinhDanh));
        }

        var token = new JwtSecurityToken(NguoiPhatHanh, DoiTuongNhan, cacClaim, bayGio, hetHan ?? bayGio.AddMinutes(15), thongTinKy);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private Task<HttpResponseMessage> GoiAsync(HttpMethod method, string duongDan, string? token, string? ngonNgu)
    {
        var req = new HttpRequestMessage(method, duongDan);
        if (token is not null)
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        if (ngonNgu is not null)
        {
            req.Headers.Add(NgonNguUngDungExtensions.TenHeaderYeuCau, ngonNgu);
        }

        return _client!.SendAsync(req);
    }

    private Task<HttpResponseMessage> GoiPutThoAsync(string duongDan, string token, string body, string contentType, string? ngonNgu, string? origin = null)
    {
        var req = new HttpRequestMessage(HttpMethod.Put, duongDan)
        {
            Content = new ByteArrayContent(Encoding.UTF8.GetBytes(body))
        };
        req.Content.Headers.TryAddWithoutValidation("Content-Type", contentType);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (ngonNgu is not null)
        {
            req.Headers.Add(NgonNguUngDungExtensions.TenHeaderYeuCau, ngonNgu);
        }

        if (origin is not null)
        {
            req.Headers.Add("Origin", origin);
        }

        return _client!.SendAsync(req);
    }

    private Task<HttpResponseMessage> GoiPutChunkedAsync(string duongDan, string token, byte[] bytes, string ngonNgu)
    {
        var req = new HttpRequestMessage(HttpMethod.Put, duongDan)
        {
            Content = new StreamContent(new MemoryStream(bytes))
        };
        req.Headers.TransferEncodingChunked = true;
        req.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Headers.Add(NgonNguUngDungExtensions.TenHeaderYeuCau, ngonNgu);
        return _client!.SendAsync(req);
    }

    private static string? LayContentLanguage(HttpResponseMessage resp) =>
        resp.Content.Headers.TryGetValues(NgonNguUngDungExtensions.TenHeaderPhanHoi, out var values)
            ? values.FirstOrDefault()
            : resp.Headers.TryGetValues(NgonNguUngDungExtensions.TenHeaderPhanHoi, out var hValues)
                ? hValues.FirstOrDefault()
                : null;

    private static async Task<JsonElement> DocJsonAsync(HttpResponseMessage resp) =>
        JsonSerializer.Deserialize<JsonElement>(await resp.Content.ReadAsStringAsync());

    private async Task<string> TaoSinhVienAsync(string maSv, string trangThaiQuyenMuon = "BINH_THUONG")
    {
        await using var ketNoi = await KetNoiKiemThu.MoAsync();
        await using var lenhNhom = new NpgsqlCommand("""
            INSERT INTO sinh_vien.nhom_sinh_vien (ma_nhom, ten_nhom)
            VALUES ('DAI_HOC', 'Đại học')
            ON CONFLICT (ma_nhom) DO NOTHING
            """, ketNoi);
        await lenhNhom.ExecuteNonQueryAsync();

        await using var lenh = new NpgsqlCommand("""
            INSERT INTO sinh_vien.sinh_vien
                (ma_sv, ho_ten, email, ma_nhom, han_the, trang_thai_hoc, hoc_ky, trang_thai_quyen_muon)
            VALUES
                (@maSv, 'SV B2', 'b2@example.com', 'DAI_HOC', DATE '2030-01-01', 'DANG_HOC', 'HK1', @quyenMuon)
            """, ketNoi);
        lenh.Parameters.AddWithValue("maSv", maSv);
        lenh.Parameters.AddWithValue("quyenMuon", trangThaiQuyenMuon);
        await lenh.ExecuteNonQueryAsync();

        _cacMaSv.Add(maSv);
        return maSv;
    }

    private async Task<Guid> TaoNhanVienAsync(string trangThaiKhoa)
    {
        var id = Guid.CreateVersion7();
        await using var ketNoi = await KetNoiKiemThu.MoAsync();
        await using var lenh = new NpgsqlCommand("""
            INSERT INTO tai_khoan.nguoi_dung_he_thong
                (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten, email, trang_thai_khoa, so_lan_dang_nhap_sai)
            VALUES (@id, @user, 'hash', 'NV B2', 'nv-b2@example.com', @tt, 0);
            INSERT INTO tai_khoan.nhan_vien_quan_ly (ma_nguoi_dung, ma_nv)
            VALUES (@id, @maNv);
            """, ketNoi);
        lenh.Parameters.AddWithValue("id", id);
        lenh.Parameters.AddWithValue("user", $"b2_nv_{id:N}"[..24]);
        lenh.Parameters.AddWithValue("tt", trangThaiKhoa);
        lenh.Parameters.AddWithValue("maNv", $"NV-{id:N}"[..16]);
        await lenh.ExecuteNonQueryAsync();

        _cacMaNguoiDung.Add(id);
        return id;
    }

    private async Task<Guid> TaoQuanTriAsync(string trangThaiKhoa)
    {
        var id = Guid.CreateVersion7();
        await using var ketNoi = await KetNoiKiemThu.MoAsync();
        await using var lenh = new NpgsqlCommand("""
            INSERT INTO tai_khoan.nguoi_dung_he_thong
                (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten, email, trang_thai_khoa, so_lan_dang_nhap_sai)
            VALUES (@id, @user, 'hash', 'QT B2', 'qt-b2@example.com', @tt, 0);
            INSERT INTO tai_khoan.quan_tri_vien (ma_nguoi_dung, ma_qt)
            VALUES (@id, @maQt);
            """, ketNoi);
        lenh.Parameters.AddWithValue("id", id);
        lenh.Parameters.AddWithValue("user", $"b2_qt_{id:N}"[..24]);
        lenh.Parameters.AddWithValue("tt", trangThaiKhoa);
        lenh.Parameters.AddWithValue("maQt", $"QT-{id:N}"[..16]);
        await lenh.ExecuteNonQueryAsync();

        _cacMaNguoiDung.Add(id);
        return id;
    }

    private async Task<long> DemHangTuyChonAsync(string? maSv, Guid? maNguoiDung)
    {
        await using var ketNoi = await KetNoiKiemThu.MoAsync();
        await using var lenh = new NpgsqlCommand("""
            SELECT count(*) FROM thong_bao.tuy_chon_ngon_ngu
            WHERE (@maSv IS NOT NULL AND ma_sv = @maSv)
               OR (@maNd IS NOT NULL AND ma_nguoi_dung = @maNd)
            """, ketNoi);
        lenh.Parameters.AddWithValue("maSv", NpgsqlTypes.NpgsqlDbType.Text, (object?)maSv ?? DBNull.Value);
        lenh.Parameters.AddWithValue("maNd", NpgsqlTypes.NpgsqlDbType.Uuid, (object?)maNguoiDung ?? DBNull.Value);
        return (long)(await lenh.ExecuteScalarAsync())!;
    }

    private async Task<long> DemEmailCuaSinhVienAsync(string maSv)
    {
        await using var ketNoi = await KetNoiKiemThu.MoAsync();
        await using var lenh = new NpgsqlCommand(
            "SELECT count(*) FROM thong_bao.thong_bao WHERE ma_sv_nhan = @maSv AND kenh_gui = 'EMAIL'",
            ketNoi);
        lenh.Parameters.AddWithValue("maSv", maSv);
        return (long)(await lenh.ExecuteScalarAsync())!;
    }

    private async Task DonDuLieuAsync()
    {
        if (_cacMaSv.Count == 0 && _cacMaNguoiDung.Count == 0)
        {
            return;
        }

        await using var ketNoi = await KetNoiKiemThu.MoAsync();
        if (_cacMaSv.Count > 0)
        {
            await using var lenh = new NpgsqlCommand("DELETE FROM sinh_vien.sinh_vien WHERE ma_sv = ANY(@ids)", ketNoi);
            lenh.Parameters.AddWithValue("ids", _cacMaSv.ToArray());
            await lenh.ExecuteNonQueryAsync();
        }

        if (_cacMaNguoiDung.Count > 0)
        {
            await using var lenh = new NpgsqlCommand("DELETE FROM tai_khoan.nguoi_dung_he_thong WHERE ma_nguoi_dung = ANY(@ids)", ketNoi);
            lenh.Parameters.AddWithValue("ids", _cacMaNguoiDung.ToArray());
            await lenh.ExecuteNonQueryAsync();
        }
    }

    private sealed class DongHoGia(DateTimeOffset batDau) : IClock
    {
        private DateTimeOffset _hienTai = batDau;

        public DateTimeOffset UtcNow => _hienTai;

        public void Tien(TimeSpan khoang) => _hienTai = _hienTai.Add(khoang);
    }
}
