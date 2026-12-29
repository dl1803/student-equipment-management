using System.Reflection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using QuanLyMuonTra.Api.Anh;
using QuanLyMuonTra.Api.Auth;
using QuanLyMuonTra.Api.BaoCao;
using QuanLyMuonTra.Api.BaoMat;
using QuanLyMuonTra.Api.BaoTri;
using QuanLyMuonTra.Api.DanhMuc;
using QuanLyMuonTra.Api.Health;
using QuanLyMuonTra.Api.Loi;
using QuanLyMuonTra.Api.MuonTra;
using QuanLyMuonTra.Api.NgonNgu;
using QuanLyMuonTra.Api.QuyDinh;
using QuanLyMuonTra.Api.SinhVien;
using QuanLyMuonTra.Api.ViPham;
using QuanLyMuonTra.Infrastructure;
using QuanLyMuonTra.Infrastructure.Email;
using QuanLyMuonTra.Infrastructure.LuuTru;
using QuanLyMuonTra.Infrastructure.Scheduler;
using QuanLyMuonTra.Modules.BaoCao;
using QuanLyMuonTra.Modules.BaoTri;
using QuanLyMuonTra.Modules.BaoTri.Infrastructure;
using QuanLyMuonTra.Modules.DanhMuc;
using QuanLyMuonTra.Modules.DanhMuc.Infrastructure;
using QuanLyMuonTra.Modules.MuonTra;
using QuanLyMuonTra.Modules.MuonTra.Infrastructure;
using QuanLyMuonTra.Modules.QuyDinh;
using QuanLyMuonTra.Modules.QuyDinh.Infrastructure;
using QuanLyMuonTra.Modules.SinhVien;
using QuanLyMuonTra.Modules.TaiKhoan;
using QuanLyMuonTra.Modules.TaiKhoan.Domain;
using QuanLyMuonTra.Modules.TaiKhoan.Infrastructure;
using QuanLyMuonTra.Modules.ThongBao;
using QuanLyMuonTra.Modules.ViPham;
using QuanLyMuonTra.Modules.ViPham.Infrastructure;
using QuanLyMuonTra.SharedKernel;

var builder = WebApplication.CreateBuilder(args);

var congLangNghe = builder.Configuration["PORT"];
if (!string.IsNullOrWhiteSpace(congLangNghe))
{
    if (!int.TryParse(congLangNghe, out var cong) || cong is < 1 or > 65535)
    {
        throw new InvalidOperationException("Biến PORT phải là số nguyên từ 1 đến 65535.");
    }

    builder.WebHost.UseUrls($"http://0.0.0.0:{cong}");
}

var chuoiKetNoi = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(chuoiKetNoi))
{
    throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:Default.");
}

var jwt = XacThucJwt.DocCauHinh(builder.Configuration);
var dsMienChoPhep = CauHinhBaoMat.DocDsMienChoPhep(builder.Configuration);
if (dsMienChoPhep.Length == 0 && builder.Environment.IsDevelopment())
{
    dsMienChoPhep = ["http://localhost:3000", "http://localhost:5173"];
}
var gioiHanTanSuatAuth = CauHinhBaoMat.DocGioiHanTanSuatAuth(builder.Configuration);

IReadOnlyCollection<Assembly> assemblyCauHinhEf = [
    typeof(NguoiDungHeThong).Assembly,
    typeof(DanhMucModelBuilderExtensions).Assembly,
    typeof(QuyDinhModelBuilderExtensions).Assembly,
    typeof(MuonTraModelBuilderExtensions).Assembly,
    typeof(ViPhamModelBuilderExtensions).Assembly,
    typeof(BaoTriModelBuilderExtensions).Assembly,
    typeof(ThongBaoModule).Assembly
];

builder.Services.Configure<TuyChonHeThongNgonNgu>(
    builder.Configuration.GetSection(TuyChonHeThongNgonNgu.TenMucCauHinh));
TaiNguyenLoi.KiemTraHopLe();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<ICurrentUser, HttpContextCurrentUser>();
builder.Services.AddSingleton<GioiHanTanSuatTuyChonNgonNgu>();
builder.Services.AddInfrastructure(chuoiKetNoi, assemblyCauHinhEf);
builder.Services.AddAnhLuuTru(new SupabaseStorageOptions(
    builder.Configuration["Supabase:Url"],
    builder.Configuration["Supabase:ServiceRoleKey"]));
builder.Services.AddEmailSender(new EmailOptions(
    builder.Configuration["Email:Provider"],
    builder.Configuration["Email:ApiKey"],
    builder.Configuration["Email:From"]));
builder.Services.AddTaiKhoanModule(jwt);
builder.Services.AddSinhVienModule();
builder.Services.AddDanhMucModule();
builder.Services.AddQuyDinhModule();
builder.Services.AddXacThucJwt(jwt);
builder.Services.AddChinhSachPhanQuyen();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.AddExceptionHandler<XuLyLoiToanCuc>();
builder.Services.AddViPhamModule();
builder.Services.AddThongBaoModule(
    builder.Configuration.GetValue<bool>(
        $"{TuyChonHeThongNgonNgu.TenMucCauHinh}:{nameof(TuyChonHeThongNgonNgu.BatEmailTheoTuyChon)}"));
builder.Services.AddBaoTriModule();
builder.Services.AddBaoCaoModule();
builder.Services.AddMuonTraModule();
if (builder.Configuration.GetValue<bool>("Scheduler:Bat"))
{
    builder.Services.AddScheduler();
}
builder.Services.AddScoped<LayHoSoSinhVienHandler>();
if (dsMienChoPhep.Length > 0)
{
    builder.Services.AddCorsTheoMien(dsMienChoPhep);
}

if (gioiHanTanSuatAuth is not null)
{
    builder.Services.AddGioiHanTanSuatAuth(gioiHanTanSuatAuth);
}

builder.Services.AddHealthChecks()
    .AddCheck<CsdlHealthCheck>("csdl", tags: ["ready"]);
builder.Services.AddScoped<FluentValidation.IValidator<DangNhapNhanVienRequest>, DangNhapNhanVienValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<DangNhapSinhVienRequest>, DangNhapSinhVienValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<LamMoiRequest>, LamMoiValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<DangXuatRequest>, DangXuatValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<NhanVienTaoMoiRequest>, NhanVienTaoMoiValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<NhanVienCapNhatRequest>, NhanVienCapNhatValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<DatLaiMatKhauRequest>, DatLaiMatKhauValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<QuyenPhongRequest>, QuyenPhongValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<GuiYeuCauMuonRequest>, GuiYeuCauMuonValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<TuChoiRequest>, TuChoiValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<KiemTraThietBiRequest>, KiemTraThietBiValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<KiemTraNguonRequest>, KiemTraNguonValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<LapPhieuMuonRequest>, LapPhieuMuonValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<DangKyChoRequest>, DangKyChoValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<GhiKetQuaKiemTraRequest>, GhiKetQuaKiemTraValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<LapBienBanRequest>, LapBienBanValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<DieuChinhBienBanRequest>, DieuChinhBienBanValidator>();

var app = builder.Build();

var tenQuanTriKhoiTao = builder.Configuration["Seed:AdminUser"];
var matKhauQuanTriKhoiTao = builder.Configuration["Seed:AdminPassword"];
if (!string.IsNullOrWhiteSpace(tenQuanTriKhoiTao) || !string.IsNullOrEmpty(matKhauQuanTriKhoiTao))
{
    await using var phamViKhoiTao = app.Services.CreateAsyncScope();
    var boKhoiTao = phamViKhoiTao.ServiceProvider.GetRequiredService<QuanTriVienSeeder>();
    await boKhoiTao.ChayAsync(tenQuanTriKhoiTao, matKhauQuanTriKhoiTao, app.Lifetime.ApplicationStopping);
}

app.UseTieuDeBaoMat();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseMiddleware<MiddlewareNgonNgu>();
app.UseExceptionHandler(_ => { });

if (dsMienChoPhep.Length > 0)
{
    app.UseCors(CauHinhBaoMat.TenChinhSachCors);
}

if (gioiHanTanSuatAuth is not null)
{
    app.UseRateLimiter();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });
app.MapTaiKhoanEndpoints();
app.MapTuyChonNgonNguEndpoints();
app.MapMuonTraEndpoints();
app.MapSinhVienEndpoints();
app.MapViPhamEndpoints();
app.MapAnhEndpoints();
app.MapDanhMucEndpoints();
app.MapQuyDinhEndpoints();
app.MapBaoTriEndpoints();
app.MapBaoCaoEndpoints();

app.Run();

public partial class Program { }
