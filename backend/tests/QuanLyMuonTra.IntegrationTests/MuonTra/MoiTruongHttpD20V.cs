using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

internal sealed class DongHoD20V(DateTimeOffset batDau) : IClock
{
    public DateTimeOffset UtcNow { get; set; } = batDau;
}

internal sealed record PhanHoiHttp(HttpStatusCode Ma, JsonElement Json)
{
    public JsonElement this[string ten] => Json.GetProperty(ten);

    public bool LaNull(string ten) =>
        !Json.TryGetProperty(ten, out var giaTri) || giaTri.ValueKind == JsonValueKind.Null;

    public JsonElement Tim(string truongMang, string truong, string giaTri) =>
        Json.GetProperty(truongMang).EnumerateArray().Single(p => p.GetProperty(truong).GetString() == giaTri);
}

internal static class DuLieuD20V
{
    public const string TenTep = "D20-V-du-lieu-thu.sql";
    public const string SvA = "D20V-SV-A";
    public const string SvB = "D20V-SV-B";
    public const string SvC = "D20V-SV-C";
    public const string A1 = "D20V-TB-A1";
    public const string B1 = "D20V-TB-B1";
    public const string C1 = "D20V-TB-C1";
    public const string D1 = "D20V-TB-D1";

    public static readonly Guid Nv = Guid.Parse("019c0000-0000-7000-8000-0d200a000001");
    public static readonly Guid P1 = Guid.Parse("019c0000-0000-7000-8000-0d200b000001");
    public static readonly Guid LoaiA = Guid.Parse("019c0000-0000-7000-8000-0d200c000001");
    public static readonly Guid LoaiB = Guid.Parse("019c0000-0000-7000-8000-0d200c000002");
    public static readonly Guid LoaiC = Guid.Parse("019c0000-0000-7000-8000-0d200c000003");
    public static readonly Guid LoaiD = Guid.Parse("019c0000-0000-7000-8000-0d200c000004");
    public static readonly Guid KhungPhat = Guid.Parse("019c0000-0000-7000-8000-0d200e000001");

    public static readonly DateTimeOffset BayGio = new(2026, 11, 30, 3, 0, 0, TimeSpan.Zero);

    public const string SqlTinhTrangThietBi =
        "SELECT tinh_trang::text FROM danh_muc.thiet_bi WHERE ma_thiet_bi = $1";

    public const string SqlTrangThaiYeuCau =
        "SELECT trang_thai::text FROM muon_tra.phieu_yeu_cau_muon WHERE ma_yeu_cau = $1";

    public const string SqlTrangThaiDangKy =
        "SELECT trang_thai::text FROM muon_tra.dang_ky_cho WHERE ma_dang_ky = $1";

    public const string SqlTrangThaiPhieu =
        "SELECT trang_thai::text FROM muon_tra.phieu_muon WHERE ma_phieu = $1";

    public const string SqlQuyenMuon =
        "SELECT trang_thai_quyen_muon::text FROM sinh_vien.sinh_vien WHERE ma_sv = $1";

    public const string SqlDemViPhamSv =
        "SELECT count(*) FROM vi_pham.vi_pham WHERE ma_sv = $1";

    public const string SqlDemPhieuTheoSv =
        "SELECT count(*) FROM muon_tra.phieu_muon WHERE ma_sv = $1";

    public const string SqlDemThongBaoTheoKhoa =
        "SELECT count(*) FROM thong_bao.thong_bao WHERE khoa_trung_lap = $1";

    public const string SqlDemThongBaoTheoDuoiKhoa =
        "SELECT count(*) FROM thong_bao.thong_bao WHERE khoa_trung_lap LIKE '%:' || $1";

    public const string XoaTatCa = """
        DELETE FROM thong_bao.thong_bao WHERE ma_sv_nhan LIKE 'D20V-SV-%';
        DELETE FROM vi_pham.vi_pham WHERE ma_sv LIKE 'D20V-SV-%' OR ma_bien_ban IN (SELECT ma_bien_ban FROM vi_pham.chi_tiet_bien_ban WHERE ma_thiet_bi LIKE 'D20V-TB-%');
        DELETE FROM vi_pham.chi_tiet_bien_ban WHERE ma_thiet_bi LIKE 'D20V-TB-%' OR ma_phieu_muon IN (SELECT ma_phieu FROM muon_tra.phieu_muon WHERE ma_sv LIKE 'D20V-SV-%');
        DELETE FROM vi_pham.bien_ban_vi_pham WHERE ma_phieu_muon IN (SELECT ma_phieu FROM muon_tra.phieu_muon WHERE ma_sv LIKE 'D20V-SV-%') OR ma_bien_ban NOT IN (SELECT ma_bien_ban FROM vi_pham.chi_tiet_bien_ban);
        DELETE FROM muon_tra.chi_tiet_phieu_muon WHERE ma_thiet_bi LIKE 'D20V-TB-%';
        DELETE FROM muon_tra.phieu_muon WHERE ma_sv LIKE 'D20V-SV-%';
        DELETE FROM muon_tra.dang_ky_cho WHERE ma_sv LIKE 'D20V-SV-%';
        DELETE FROM muon_tra.chi_tiet_yeu_cau_muon WHERE ma_yeu_cau IN (SELECT ma_yeu_cau FROM muon_tra.phieu_yeu_cau_muon WHERE ma_sv LIKE 'D20V-SV-%');
        DELETE FROM muon_tra.phieu_yeu_cau_muon WHERE ma_sv LIKE 'D20V-SV-%';
        DELETE FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi LIKE 'D20V-TB-%';
        DELETE FROM danh_muc.thiet_bi WHERE ma_thiet_bi LIKE 'D20V-TB-%';
        """;
}

internal sealed class MoiTruongHttpD20V : IAsyncDisposable
{
    private const string BiMatJwt = "chuoi-khoa-jwt-kiem-thu-it-nhat-32-ky-tu-tro-len";
    private const string NguoiPhatHanh = "quan-ly-muon-tra-d20v";
    private const string DoiTuongNhan = "quan-ly-muon-tra-d20v";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly WebApplicationFactory<Program> _factory;

    private MoiTruongHttpD20V(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        Client = factory.CreateClient();
    }

    public HttpClient Client { get; }

    public static MoiTruongHttpD20V Tao(DongHoD20V dongHo)
    {
        var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:Default", KetNoiKiemThu.LayChuoiKetNoi());
                builder.UseSetting("Jwt:Secret", BiMatJwt);
                builder.UseSetting("Jwt:Issuer", NguoiPhatHanh);
                builder.UseSetting("Jwt:Audience", DoiTuongNhan);
                builder.UseSetting("Jwt:ExpiryMinutes", "60");
                builder.UseSetting("Jwt:RefreshTokenDays", "7");
                builder.ConfigureTestServices(dichVu => dichVu.AddSingleton<IClock>(dongHo));
            });

        return new MoiTruongHttpD20V(factory);
    }

    public static async Task ChayAsync(DongHoD20V dongHo, Func<MoiTruongHttpD20V, Task> kichBan)
    {
        await using var mt = Tao(dongHo);
        await ThucThiAsync(DuLieuD20V.XoaTatCa);
        await mt.NapDuLieuAsync();
        try
        {
            await kichBan(mt);
        }
        finally
        {
            await ThucThiAsync(DuLieuD20V.XoaTatCa);
        }
    }

    public static string TaoToken(string dinhDanh, string vaiTro)
    {
        var khoa = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(BiMatJwt));
        var thongTinKy = new SigningCredentials(khoa, SecurityAlgorithms.HmacSha256);
        var bayGio = DateTime.UtcNow;
        var cacClaim = new[]
        {
            new Claim("sub", dinhDanh),
            new Claim("role", vaiTro),
            new Claim("jti", Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(NguoiPhatHanh, DoiTuongNhan, cacClaim, bayGio, bayGio.AddMinutes(15), thongTinKy);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static string TokenSv(string maSv) => TaoToken(maSv, "SINH_VIEN");

    public static string TokenNv(Guid maNv) => TaoToken(maNv.ToString(), "NHAN_VIEN");

    public async Task NapDuLieuAsync()
    {
        var duongDan = Path.Combine(AppContext.BaseDirectory, "MuonTra", DuLieuD20V.TenTep);
        await ThucThiAsync(await File.ReadAllTextAsync(duongDan));
    }

    public static async Task ThucThiAsync(string sql)
    {
        await using var ketNoi = await KetNoiKiemThu.MoAsync();
        await using var lenh = new NpgsqlCommand(sql, ketNoi);
        await lenh.ExecuteNonQueryAsync();
    }

    public static async Task<string> DocChuoiAsync(string sql, params object[] thamSo)
    {
        await using var ketNoi = await KetNoiKiemThu.MoAsync();
        await using var lenh = TaoLenh(ketNoi, sql, thamSo);

        return (string)(await lenh.ExecuteScalarAsync())!;
    }

    public static async Task<long> DemAsync(string sql, params object[] thamSo)
    {
        await using var ketNoi = await KetNoiKiemThu.MoAsync();
        await using var lenh = TaoLenh(ketNoi, sql, thamSo);

        return Convert.ToInt64(await lenh.ExecuteScalarAsync());
    }

    public async Task<PhanHoiHttp> GoiAsync(HttpMethod phuongThuc, string duongDan, string token, object? noiDung = null)
    {
        using var yeuCau = new HttpRequestMessage(phuongThuc, duongDan);
        yeuCau.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (noiDung is not null)
        {
            yeuCau.Content = new StringContent(
                JsonSerializer.Serialize(noiDung, JsonOptions), Encoding.UTF8, "application/json");
        }

        using var phanHoi = await Client.SendAsync(yeuCau);
        var chuoi = await phanHoi.Content.ReadAsStringAsync();
        var json = string.IsNullOrWhiteSpace(chuoi)
            ? default
            : JsonSerializer.Deserialize<JsonElement>(chuoi, JsonOptions);

        return new PhanHoiHttp(phanHoi.StatusCode, json);
    }

    public Task<PhanHoiHttp> LayAsync(string duongDan, string token) =>
        GoiAsync(HttpMethod.Get, duongDan, token);

    public Task<PhanHoiHttp> GuiAsync(string duongDan, string token, object? noiDung = null) =>
        GoiAsync(HttpMethod.Post, duongDan, token, noiDung);

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await _factory.DisposeAsync();
    }

    private static NpgsqlCommand TaoLenh(NpgsqlConnection ketNoi, string sql, object[] thamSo)
    {
        var lenh = new NpgsqlCommand(sql, ketNoi);
        foreach (var giaTri in thamSo)
        {
            lenh.Parameters.Add(new NpgsqlParameter { Value = giaTri });
        }

        return lenh;
    }
}
