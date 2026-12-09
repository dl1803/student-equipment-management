using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Npgsql;
using QuanLyMuonTra.Infrastructure.Auditing;
using QuanLyMuonTra.Infrastructure.Persistence;
using QuanLyMuonTra.IntegrationTests.Api;
using QuanLyMuonTra.IntegrationTests.BaoTri;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.Modules.BaoCao;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.Modules.BaoTri.Application;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.Modules.QuyDinh.Application;
using Xunit.Abstractions;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

public sealed class CanBatDoTestFactAttribute : FactAttribute
{
    public const string TenBienMoiTruong = "D25N_CHAY_DO";

    public CanBatDoTestFactAttribute()
    {
        if (Environment.GetEnvironmentVariable(TenBienMoiTruong) != "1")
        {
            Skip = "Đặt biến môi trường D25N_CHAY_DO=1 để chạy phép đo D25-N (không chạy trong CI).";
            return;
        }

        try
        {
            _ = D25NDoTruyVanCsdlTests.LayChuoiKetNoiBenchmark();
        }
        catch
        {
            Skip = "Chưa cấu hình ConnectionStrings:Benchmark (qua user-secrets hoặc biến môi trường) để chạy trên DB riêng.";
        }
    }
}

internal sealed class D25NMoiTruongDo : IAsyncDisposable
{
    private const string SqlKhoiPhucThongKe = """
        ANALYZE danh_muc.thiet_bi;
        ANALYZE danh_muc.lich_su_gia_tri;
        ANALYZE danh_muc.thiet_bi_nha_cung_cap;
        ANALYZE luu_tru.anh_tai_len;
        ANALYZE sinh_vien.sinh_vien;
        ANALYZE muon_tra.phieu_muon;
        ANALYZE muon_tra.chi_tiet_phieu_muon;
        ANALYZE vi_pham.bien_ban_vi_pham;
        ANALYZE vi_pham.chi_tiet_bien_ban;
        ANALYZE vi_pham.vi_pham;
        ANALYZE bao_tri.bao_tri_sua_chua;
        ANALYZE bao_tri.chi_tiet_thanh_ly;
        """;

    private readonly ServiceProvider _dichVu;
    private readonly AsyncServiceScope _phamVi;
    private readonly AppDbContext _db;
    private readonly IDbContextTransaction _giaoDich;

    private D25NMoiTruongDo(
        ServiceProvider dichVu,
        AsyncServiceScope phamVi,
        AppDbContext db,
        IDbContextTransaction giaoDich,
        BoThuLog boLog)
    {
        _dichVu = dichVu;
        _phamVi = phamVi;
        _db = db;
        _giaoDich = giaoDich;
        BoLog = boLog;
    }

    public AppDbContext Db => _db;

    public BoThuLog BoLog { get; }

    public static async Task<D25NMoiTruongDo> TaoAsync()
    {
        var chuoiKetNoi = D25NDoTruyVanCsdlTests.LayChuoiKetNoiBenchmark();
        var boLog = new BoThuLog();
        var dichVu = BaoTriTestSupport.TaoDichVu(s =>
        {
            s.RemoveAll<DbContextOptions<AppDbContext>>();
            s.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            s.AddDbContext<AppDbContext>((dv, options) => options
                .UseNpgsql(chuoiKetNoi)
                .ReplaceService<IModelCacheKeyFactory, AppDbContextModelCacheKeyFactory>()
                .AddInterceptors(dv.GetRequiredService<NhatKyInterceptor>()));
            s.AddBaoCaoModule();
            s.AddSingleton<ILoggerProvider>(boLog);
        });
        var phamVi = dichVu.CreateAsyncScope();
        var db = phamVi.ServiceProvider.GetRequiredService<AppDbContext>();
        var giaoDich = await db.Database.BeginTransactionAsync();
        db.Database.SetCommandTimeout(300);
        var duongDan = Path.Combine(AppContext.BaseDirectory, "BaoCao", D25NDoTruyVanCsdlTests.TepDuLieu);
        await db.Database.ExecuteSqlRawAsync(await File.ReadAllTextAsync(duongDan));
        db.Database.SetCommandTimeout((int?)null);

        return new D25NMoiTruongDo(dichVu, phamVi, db, giaoDich, boLog);
    }

    public T Lay<T>()
        where T : notnull => _phamVi.ServiceProvider.GetRequiredService<T>();

    public async ValueTask DisposeAsync()
    {
        await _giaoDich.DisposeAsync();
        await _db.Database.ExecuteSqlRawAsync(SqlKhoiPhucThongKe);
        await _phamVi.DisposeAsync();
        await _dichVu.DisposeAsync();
    }
}

public sealed class D25NDoTruyVanCsdlTests(ITestOutputHelper output)
{
    internal const string TepDuLieu = "D25-N-du-lieu-do.sql";

    private const string TepExplain = "D25-N-explain.sql";

    private const int SoLanDo = 7;

    private static readonly CancellationToken Ct = CancellationToken.None;

    private static readonly Guid MaNv = Guid.Parse("019c0000-0000-7000-8000-d25100000001");

    internal static string LayChuoiKetNoiBenchmark()
    {
        var cauHinh = new ConfigurationBuilder()
            .AddUserSecrets(typeof(KetNoiKiemThu).Assembly)
            .AddEnvironmentVariables()
            .Build();

        var chuoi = cauHinh["ConnectionStrings:Benchmark"];
        if (string.IsNullOrWhiteSpace(chuoi))
        {
            throw new InvalidOperationException(
                "Thiếu ConnectionStrings:Benchmark. Đặt bằng dotnet user-secrets (máy dev) hoặc biến môi trường ConnectionStrings__Benchmark.");
        }

        return chuoi;
    }

    [CanBatDoTestFact]
    public async Task NFR03_D25N_DoThoiGianSoLenhVaExplain_DocDanhMucVaBaoCao()
    {
        await using var mt = await D25NMoiTruongDo.TaoAsync();
        var db = mt.Db;
        var soThietBi = await db.Database
            .SqlQuery<int>($"""SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi LIKE 'D25-TB-%'""")
            .SingleAsync(Ct);
        var soPhieu = await db.Database
            .SqlQuery<int>($"""SELECT count(*)::integer AS "Value" FROM muon_tra.phieu_muon WHERE ma_sv LIKE 'D25SV%'""")
            .SingleAsync(Ct);
        Assert.Equal(2000, soThietBi);
        Assert.Equal(20000, soPhieu);

        var host = new NpgsqlConnectionStringBuilder(LayChuoiKetNoiBenchmark()).Host ?? string.Empty;
        var nguon = host is "localhost" or "127.0.0.1" or "::1" ? "local" : "DB kiểm thử từ xa";
        output.WriteLine("Nguồn đo: " + nguon + "; giao dịch rollback; dữ liệu = " + TepDuLieu);
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"Quy mô: {soThietBi} thiết bị, {soPhieu} phiếu mượn; số lần đo mỗi mục: {SoLanDo} (sau 1 lần khởi động)"));
        var doTre = await DoDoTreAsync(db);
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"Độ trễ một lệnh SELECT 1 (trung vị): {doTre:F1} ms"));

        var dsThietBi = mt.Lay<DsThietBiHandler>();
        var dsLoai = mt.Lay<DsLoaiThietBiHandler>();
        var dsPhong = mt.Lay<DsPhongThietBiHandler>();
        var dsNcc = mt.Lay<DsNhaCungCapHandler>();
        var dsKhungPhat = mt.Lay<DsKhungPhatHandler>();
        var quyDinh = mt.Lay<LayQuyDinhMuonHandler>();
        var denHan = mt.Lay<DsThietBiDenHanBaoTriHandler>();
        var choTiepNhan = mt.Lay<DsChoTiepNhanSuaChuaHandler>();
        var choThanhLy = mt.Lay<DsChoQuyetDinhThanhLyHandler>();
        var kho = mt.Lay<XemBaoCaoTinhTrangKhoHandler>();
        var quaHan = mt.Lay<XemBaoCaoQuaHanHandler>();
        var huHongMat = mt.Lay<XemBaoCaoHuHongMatHandler>();
        var tanSuat = mt.Lay<XemBaoCaoTanSuatMuonHandler>();
        var viPham = mt.Lay<XemBaoCaoViPhamSinhVienHandler>();
        var baoTriThanhLy = mt.Lay<XemBaoCaoBaoTriThanhLyHandler>();
        var tu = new DateOnly(2026, 6, 1);
        var den = new DateOnly(2026, 6, 30);
        var log = mt.BoLog;

        var cacKetQua = new List<KetQuaDo>
        {
            await DoAsync("DanhMuc.DsThietBi trang 1 x 20", log, () => dsThietBi.XuLyAsync(null, null, null, null, 1, 20, Ct)),
            await DoAsync("DanhMuc.DsThietBi trang 1 x 100", log, () => dsThietBi.XuLyAsync(null, null, null, null, 1, 100, Ct)),
            await DoAsync("DanhMuc.DsLoaiThietBi", log, () => dsLoai.XuLyAsync(null, 1, 100, Ct)),
            await DoAsync("DanhMuc.DsPhongThietBi", log, () => dsPhong.XuLyAsync(1, 100, Ct)),
            await DoAsync("DanhMuc.DsNhaCungCap", log, () => dsNcc.XuLyAsync(1, 100, Ct)),
            await DoAsync("QuyDinh.DsKhungPhat", log, () => dsKhungPhat.XuLyAsync(false, 1, 100, Ct)),
            await DoAsync("QuyDinh.LayQuyDinhMuon", log, () => quyDinh.XuLyAsync(Ct)),
            await DoAsync("BaoTri.DsThietBiDenHan x 100", log, () => denHan.XuLyAsync(MaNv, null, 1, 100, Ct)),
            await DoAsync("BaoTri.DsChoTiepNhanSuaChua x 100", log, () => choTiepNhan.XuLyAsync(MaNv, null, 1, 100, Ct)),
            await DoAsync("BaoTri.DsChoQuyetDinhThanhLy x 100", log, () => choThanhLy.XuLyAsync(1, 100, Ct)),
            await DoAsync("BaoCao.tinh-trang-kho", log, () => kho.XuLyAsync(Ct)),
            await DoAsync("BaoCao.qua-han (không lọc ngày)", log, () => quaHan.XuLyAsync(null, null, Ct)),
            await DoAsync("BaoCao.qua-han (tháng 06)", log, () => quaHan.XuLyAsync(tu, den, Ct)),
            await DoAsync("BaoCao.hu-hong-mat (không lọc ngày)", log, () => huHongMat.XuLyAsync(null, null, Ct)),
            await DoAsync("BaoCao.hu-hong-mat (tháng 06)", log, () => huHongMat.XuLyAsync(tu, den, Ct)),
            await DoAsync("BaoCao.tan-suat-muon (không lọc ngày)", log, () => tanSuat.XuLyAsync(null, null, Ct)),
            await DoAsync("BaoCao.tan-suat-muon (tháng 06)", log, () => tanSuat.XuLyAsync(tu, den, Ct)),
            await DoAsync("BaoCao.vi-pham-sinh-vien (không lọc ngày)", log, () => viPham.XuLyAsync(null, null, Ct)),
            await DoAsync("BaoCao.vi-pham-sinh-vien (tháng 06)", log, () => viPham.XuLyAsync(tu, den, Ct)),
            await DoAsync("BaoCao.bao-tri-thanh-ly (không lọc ngày)", log, () => baoTriThanhLy.XuLyAsync(null, null, Ct)),
            await DoAsync("BaoCao.bao-tri-thanh-ly (tháng 06)", log, () => baoTriThanhLy.XuLyAsync(tu, den, Ct)),
        };

        output.WriteLine("Mục | trung vị ms | cao nhất ms | số lệnh SQL mỗi lần gọi | hash kết quả");
        foreach (var k in cacKetQua)
        {
            output.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"{k.Ten} | {k.TrungVi:F1} | {k.CaoNhat:F1} | {k.SoLenh} | {k.Bam}"));
        }

        foreach (var (ten, sql) in await DocCauExplainAsync())
        {
            var ketQua = await ChayExplainAsync(db, sql);
            output.WriteLine("=== EXPLAIN " + ten + " ===");
            output.WriteLine(ketQua);
            Assert.Contains("Execution Time", ketQua);
        }
    }

    [CanBatDoTestFact]
    public async Task UC01_D25N_PhanTrangOnDinh_DsThietBiVaDenHanBaoTri()
    {
        await using var mt = await D25NMoiTruongDo.TaoAsync();
        var dsThietBi = mt.Lay<DsThietBiHandler>();

        var trang1 = await dsThietBi.XuLyAsync(null, null, null, null, 1, 100, Ct);
        var trang2 = await dsThietBi.XuLyAsync(null, null, null, null, 2, 100, Ct);
        var trang3 = await dsThietBi.XuLyAsync(null, null, null, null, 3, 100, Ct);
        var trang2LanHai = await dsThietBi.XuLyAsync(null, null, null, null, 2, 100, Ct);

        var dsMa = trang1.DanhSach.Concat(trang2.DanhSach).Concat(trang3.DanhSach).Select(d => d.MaThietBi).ToList();
        Assert.Equal(300, dsMa.Count);
        Assert.Equal(300, dsMa.Distinct().Count());
        Assert.Equal(trang1.TongSo, trang2.TongSo);
        Assert.Equal(
            trang2.DanhSach.Select(d => d.MaThietBi).ToList(),
            trang2LanHai.DanhSach.Select(d => d.MaThietBi).ToList());

        var denHan = mt.Lay<DsThietBiDenHanBaoTriHandler>();
        var dau = await denHan.XuLyAsync(MaNv, null, 1, 100, Ct);
        var dsMaDenHan = new List<string>();
        for (var trang = 1; (trang - 1) * 100 < dau.TongSo; trang++)
        {
            var ketQua = await denHan.XuLyAsync(MaNv, null, trang, 100, Ct);
            dsMaDenHan.AddRange(ketQua.DanhSach.Select(d => d.MaThietBi));
        }

        Assert.True(dau.TongSo > 100);
        Assert.Equal(dau.TongSo, dsMaDenHan.Count);
        Assert.Equal(dau.TongSo, dsMaDenHan.Distinct().Count());
    }

    private static int DemLenh(BoThuLog log) =>
        log.DsDong.Count(d => d.Contains("Executed DbCommand", StringComparison.Ordinal));

    private static async Task<KetQuaDo> DoAsync<T>(string ten, BoThuLog log, Func<Task<T>> chay)
    {
        await chay();
        var truoc = DemLenh(log);
        var ketQua = await chay();
        var soLenh = DemLenh(log) - truoc;

        var cacLan = new List<double>();
        for (var i = 0; i < SoLanDo; i++)
        {
            var dongHo = Stopwatch.StartNew();
            await chay();
            cacLan.Add(dongHo.Elapsed.TotalMilliseconds);
        }

        cacLan.Sort();
        var json = JsonSerializer.Serialize(ketQua);
        var bam = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)))[..12];

        return new KetQuaDo(ten, cacLan[cacLan.Count / 2], cacLan[^1], soLenh, bam);
    }

    private static async Task<double> DoDoTreAsync(AppDbContext db)
    {
        var cacLan = new List<double>();
        for (var i = 0; i < 10; i++)
        {
            var dongHo = Stopwatch.StartNew();
            await db.Database.SqlQuery<int>($"""SELECT 1 AS "Value" """).SingleAsync(Ct);
            cacLan.Add(dongHo.Elapsed.TotalMilliseconds);
        }

        cacLan.Sort();

        return cacLan[cacLan.Count / 2];
    }

    private static async Task<List<(string Ten, string Sql)>> DocCauExplainAsync()
    {
        var noiDung = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "BaoCao", TepExplain));
        var cacPhan = Regex.Split(noiDung, @"^-- @@ (.+)$", RegexOptions.Multiline);
        var ketQua = new List<(string Ten, string Sql)>();
        for (var i = 1; i < cacPhan.Length; i += 2)
        {
            ketQua.Add((cacPhan[i].Trim(), cacPhan[i + 1].Trim()));
        }

        return ketQua;
    }

    private static async Task<string> ChayExplainAsync(AppDbContext db, string sql)
    {
        await using var lenh = db.Database.GetDbConnection().CreateCommand();
        lenh.Transaction = db.Database.CurrentTransaction!.GetDbTransaction();
        lenh.CommandText = "EXPLAIN (ANALYZE, BUFFERS) " + sql;
        await using var doc = await lenh.ExecuteReaderAsync(Ct);
        var ketQua = new StringBuilder();
        while (await doc.ReadAsync(Ct))
        {
            ketQua.AppendLine(doc.GetString(0));
        }

        return ketQua.ToString();
    }

    private sealed record KetQuaDo(string Ten, double TrungVi, double CaoNhat, int SoLenh, string Bam);
}
