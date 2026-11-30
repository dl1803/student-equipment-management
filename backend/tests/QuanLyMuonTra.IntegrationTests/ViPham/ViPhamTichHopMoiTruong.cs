using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using QuanLyMuonTra.Infrastructure.Persistence;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.ViPham;

internal sealed record KetQuaLuot(object? GiaTri, LoiNghiepVuException? Loi)
{
    public bool ThanhCong => Loi is null;
}

internal sealed class ViPhamTichHopMoiTruong : IAsyncDisposable
{
    private const string BiMatJwt = "chuoi-khoa-jwt-kiem-thu-it-nhat-32-ky-tu-tro-len";
    private const string NguoiPhatHanh = "quan-ly-muon-tra-d18k";
    private const string DoiTuongNhan = "quan-ly-muon-tra-d18k";

    private readonly WebApplicationFactory<Program> _factory;

    private ViPhamTichHopMoiTruong(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        Client = factory.CreateClient();
    }

    public HttpClient Client { get; }

    public static ViPhamTichHopMoiTruong? Tao()
    {
        try
        {
            _ = KetNoiKiemThu.LayChuoiKetNoi();
        }
        catch
        {
            return null;
        }

        var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:Default", KetNoiKiemThu.LayChuoiKetNoi());
                builder.UseSetting("Jwt:Secret", BiMatJwt);
                builder.UseSetting("Jwt:Issuer", NguoiPhatHanh);
                builder.UseSetting("Jwt:Audience", DoiTuongNhan);
                builder.UseSetting("Jwt:ExpiryMinutes", "60");
                builder.UseSetting("Jwt:RefreshTokenDays", "7");
            });

        return new ViPhamTichHopMoiTruong(factory);
    }

    public static Func<IServiceProvider, Task<object?>> Luot<T>(Func<IServiceProvider, Task<T>> viec) =>
        async dichVu => await viec(dichVu);

    public static Task<long> DemAsync(AppDbContext db, FormattableString sql) =>
        db.Database.SqlQuery<long>(sql).SingleAsync();

    public static Task<string> DocChuoiAsync(AppDbContext db, FormattableString sql) =>
        db.Database.SqlQuery<string>(sql).SingleAsync();

    public static Task<string> TrangThaiBienBanAsync(AppDbContext db, string maBienBan) =>
        DocChuoiAsync(db, $"""
            SELECT trang_thai AS "Value" FROM vi_pham.bien_ban_vi_pham WHERE ma_bien_ban = {maBienBan}
            """);

    public static Task<string> TrangThaiQuyenMuonAsync(AppDbContext db, string maSv) =>
        DocChuoiAsync(db, $"""
            SELECT trang_thai_quyen_muon AS "Value" FROM sinh_vien.sinh_vien WHERE ma_sv = {maSv}
            """);

    public static Task<long> TongTienBienBanDbAsync(AppDbContext db, string maBienBan) =>
        DemAsync(db, $"""
            SELECT tong_tien::bigint AS "Value" FROM vi_pham.bien_ban_vi_pham WHERE ma_bien_ban = {maBienBan}
            """);

    public static Task<long> TongChiTietBienBanAsync(AppDbContext db, string maBienBan) =>
        DemAsync(db, $"""
            SELECT COALESCE(sum(so_tien), 0)::bigint AS "Value"
            FROM vi_pham.chi_tiet_bien_ban WHERE ma_bien_ban = {maBienBan}
            """);

    public static Task<long> DemBienBanChuaNopAsync(AppDbContext db, string maSv) =>
        DemAsync(db, $"""
            SELECT count(*) AS "Value"
            FROM vi_pham.bien_ban_vi_pham bb
            JOIN muon_tra.phieu_muon p ON p.ma_phieu = bb.ma_phieu_muon
            WHERE p.ma_sv = {maSv} AND bb.trang_thai = 'CHUA_NOP'
            """);

    public static Task<long> DemNhatKyAsync(AppDbContext db, string thaoTac, string doiTuongId) =>
        DemAsync(db, $"""
            SELECT count(*) AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE thao_tac = {thaoTac} AND doi_tuong_id = {doiTuongId}
            """);

    public static Task<long> DemNhatKySuaSvAsync(AppDbContext db, string maSv) =>
        DemAsync(db, $"""
            SELECT count(*) AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE thao_tac = 'SUA' AND doi_tuong = 'sinh_vien.sinh_vien' AND doi_tuong_id = {maSv}
            """);

    public AsyncServiceScope TaoPhamVi() => _factory.Services.CreateAsyncScope();

    public async Task NapDuLieuAsync(Func<AppDbContext, Task> napDuLieu)
    {
        await using var phamVi = TaoPhamVi();
        var db = phamVi.ServiceProvider.GetRequiredService<AppDbContext>();
        await ViPhamTichHopDuLieu.DamBaoNenCoDinhAsync(db);
        await ViPhamTichHopDuLieu.TrongGiaoDichAsync(db, () => napDuLieu(db));
    }

    public async Task DonDepAsync()
    {
        await using var phamVi = TaoPhamVi();
        await ViPhamTichHopDuLieu.XoaDuLieuThuAsync(phamVi.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public async Task<T> DocAsync<T>(Func<AppDbContext, Task<T>> doc)
    {
        await using var phamVi = TaoPhamVi();
        return await doc(phamVi.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public async Task KiemTraAsync(Func<AppDbContext, Task> kiemTra)
    {
        await using var phamVi = TaoPhamVi();
        await kiemTra(phamVi.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public async Task<KetQuaLuot[]> ChayDongThoiAsync(params Func<IServiceProvider, Task<object?>>[] cacLuot)
    {
        using var raoChan = new Barrier(cacLuot.Length);
        var cacTacVu = cacLuot
            .Select(luot => Task.Run(async () =>
            {
                await using var phamVi = TaoPhamVi();
                var db = phamVi.ServiceProvider.GetRequiredService<AppDbContext>();
                await db.Database.OpenConnectionAsync();
                if (!raoChan.SignalAndWait(TimeSpan.FromSeconds(30)))
                {
                    throw new TimeoutException("Một bên không tới được rào chắn đồng bộ trong 30 giây.");
                }

                try
                {
                    return new KetQuaLuot(await luot(phamVi.ServiceProvider), null);
                }
                catch (LoiNghiepVuException loi)
                {
                    return new KetQuaLuot(null, loi);
                }
            }))
            .ToArray();

        return await Task.WhenAll(cacTacVu);
    }

    public string TaoToken(Guid maNguoiDung, string vaiTro)
    {
        var khoa = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(BiMatJwt));
        var thongTinKy = new SigningCredentials(khoa, SecurityAlgorithms.HmacSha256);
        var bayGio = DateTime.UtcNow;
        var cacClaim = new[]
        {
            new Claim("sub", maNguoiDung.ToString()),
            new Claim("role", vaiTro),
            new Claim("jti", Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(NguoiPhatHanh, DoiTuongNhan, cacClaim, bayGio, bayGio.AddMinutes(15), thongTinKy);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await _factory.DisposeAsync();
    }
}

