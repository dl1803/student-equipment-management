using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using QuanLyMuonTra.Infrastructure;
using QuanLyMuonTra.Infrastructure.Scheduler;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.Scheduler;

public sealed class GhiNhanJobChin
{
    private int _soLanChay;

    public int SoLanChay => Volatile.Read(ref _soLanChay);

    public bool NemLoi { get; set; }

    public bool ChoVoHan { get; set; }

    public TaskCompletionSource? DaVao { get; set; }

    public Task? ChoPhep { get; set; }

    public void GhiNhanMotLanChay() => Interlocked.Increment(ref _soLanChay);
}

public sealed class DongHoChin : IClock
{
    public DateTimeOffset UtcNow { get; set; }
}

public sealed class NhatKyThuThapChin : ILogger<BoChayLich>
{
    private readonly object _khoa = new();
    private readonly List<(LogLevel Muc, string NoiDung)> _dong = [];

    public IReadOnlyList<(LogLevel Muc, string NoiDung)> Dong
    {
        get
        {
            lock (_khoa)
            {
                return _dong.ToArray();
            }
        }
    }

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        var noiDung = formatter(state, exception);
        lock (_khoa)
        {
            _dong.Add((logLevel, noiDung));
        }
    }
}

internal sealed class JobGiaLapChin(string maJob, string tenJob, TimeSpan chuKy, GhiNhanJobChin ghiNhan) : IJob
{
    public string MaJob => maJob;

    public string TenJob => tenJob;

    public TimeSpan ChuKy => chuKy;

    public async Task<int> ChayAsync(CancellationToken ct)
    {
        ghiNhan.GhiNhanMotLanChay();
        ghiNhan.DaVao?.TrySetResult();

        if (ghiNhan.ChoPhep is not null)
        {
            await ghiNhan.ChoPhep.WaitAsync(ct);
        }

        if (ghiNhan.ChoVoHan)
        {
            await Task.Delay(Timeout.Infinite, ct);
        }

        if (ghiNhan.NemLoi)
        {
            throw new InvalidOperationException($"Lỗi giả lập của {maJob}.");
        }

        return 1;
    }
}

public sealed class MoiTruongChinJob : IAsyncDisposable
{
    public const string TienToTen = "D24K-";

    private readonly ServiceProvider _dichVu;

    private MoiTruongChinJob(
        ServiceProvider dichVu,
        DongHoChin dongHo,
        NhatKyThuThapChin nhatKy,
        IReadOnlyDictionary<string, GhiNhanJobChin> ghiNhan)
    {
        _dichVu = dichVu;
        DongHo = dongHo;
        NhatKy = nhatKy;
        GhiNhan = ghiNhan;
        BoChay = new BoChayLich(dichVu.GetRequiredService<IServiceScopeFactory>(), dongHo, nhatKy);
    }

    public DongHoChin DongHo { get; }

    public NhatKyThuThapChin NhatKy { get; }

    public IReadOnlyDictionary<string, GhiNhanJobChin> GhiNhan { get; }

    public BoChayLich BoChay { get; }

    public static MoiTruongChinJob Tao(DateTimeOffset bayGio)
    {
        var dongHo = new DongHoChin { UtcNow = bayGio };
        var ghiNhan = DanhSachJobKt92.ChinJob.ToDictionary(j => j.MaJob, _ => new GhiNhanJobChin());
        var dichVu = new ServiceCollection()
            .AddLogging()
            .AddInfrastructure(KetNoiKiemThu.LayChuoiKetNoi());
        dichVu.AddSingleton<IClock>(dongHo);

        foreach (var (ma, ten, chuKy) in DanhSachJobKt92.ChinJob)
        {
            var theoDoi = ghiNhan[ma];
            dichVu.AddScoped<IJob>(_ => new JobGiaLapChin(ma, TienToTen + ten, chuKy, theoDoi));
        }

        return new MoiTruongChinJob(dichVu.BuildServiceProvider(), dongHo, new NhatKyThuThapChin(), ghiNhan);
    }

    public static string TenGia(string maJob) =>
        TienToTen + DanhSachJobKt92.ChinJob.Single(j => j.MaJob == maJob).TenJob;

    public static async Task<bool> LayDuocKhoaAsync(string tenJob)
    {
        await using var ketNoi = await KetNoiKiemThu.MoAsync();
        await using var giaoDich = await ketNoi.BeginTransactionAsync();
        await using var lenh = new NpgsqlCommand("SELECT pg_try_advisory_xact_lock(@khoa)", ketNoi, giaoDich);
        lenh.Parameters.AddWithValue("khoa", BoChayLich.SuyKhoaJob(tenJob));
        var ketQua = (bool)(await lenh.ExecuteScalarAsync())!;
        await giaoDich.RollbackAsync();

        return ketQua;
    }

    public static async Task ChoDenAsync(Func<bool> dieuKien, TimeSpan? han = null)
    {
        var hetHan = DateTime.UtcNow + (han ?? TimeSpan.FromSeconds(30));
        while (!dieuKien())
        {
            if (DateTime.UtcNow > hetHan)
            {
                Assert.Fail("Quá hạn chờ điều kiện của bộ chạy lịch.");
            }

            await Task.Delay(100);
        }
    }

    public ValueTask DisposeAsync() => _dichVu.DisposeAsync();
}

