using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using QuanLyMuonTra.Infrastructure.Scheduler;
using static QuanLyMuonTra.IntegrationTests.Scheduler.DanhSachJobKt92;

namespace QuanLyMuonTra.IntegrationTests.Scheduler;

public sealed class SchedulerHostedServiceTests
{
    private static readonly DateTimeOffset MocDau = new(2026, 12, 5, 3, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task UC17_KhoiDongBoChayLich_TickDauChayDuChinJobNgayKhongChoNhipQuet()
    {
        await using var mt = MoiTruongChinJob.Tao(MocDau);
        using var dichVu = new SchedulerHostedService(mt.BoChay, NullLogger<SchedulerHostedService>.Instance);
        var dongHoThat = Stopwatch.StartNew();

        await dichVu.StartAsync(CancellationToken.None);
        try
        {
            await MoiTruongChinJob.ChoDenAsync(() => ChinJob.All(j => mt.GhiNhan[j.MaJob].SoLanChay == 1));
        }
        finally
        {
            await dichVu.StopAsync(CancellationToken.None);
        }

        Assert.True(dongHoThat.Elapsed < SchedulerHostedService.NhipQuet, "Tick đầu phải chạy trước khi hết nhịp quét đầu tiên.");
    }

    [Fact]
    public async Task UC17_DungRoiKhoiDongLai_BoChayMoiChayDuChinJobNgayLapTuc()
    {
        await using var truoc = MoiTruongChinJob.Tao(MocDau);
        using (var dichVuTruoc = new SchedulerHostedService(truoc.BoChay, NullLogger<SchedulerHostedService>.Instance))
        {
            await dichVuTruoc.StartAsync(CancellationToken.None);
            await MoiTruongChinJob.ChoDenAsync(() => ChinJob.All(j => truoc.GhiNhan[j.MaJob].SoLanChay == 1));
            await dichVuTruoc.StopAsync(CancellationToken.None);
        }

        await using var sau = MoiTruongChinJob.Tao(MocDau.AddSeconds(30));
        using (var dichVuSau = new SchedulerHostedService(sau.BoChay, NullLogger<SchedulerHostedService>.Instance))
        {
            await dichVuSau.StartAsync(CancellationToken.None);
            await MoiTruongChinJob.ChoDenAsync(() => ChinJob.All(j => sau.GhiNhan[j.MaJob].SoLanChay == 1));
            await dichVuSau.StopAsync(CancellationToken.None);
        }

        Assert.All(ChinJob, j => Assert.Equal(1, truoc.GhiNhan[j.MaJob].SoLanChay));
    }

    [Fact]
    public async Task UC17_DungDichVuKhiJobDangChay_HuyGiaoDichNhaKhoaVaBoQuaCacJobSau()
    {
        var daVao = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var mt = MoiTruongChinJob.Tao(MocDau);
        mt.GhiNhan["J7"].DaVao = daVao;
        mt.GhiNhan["J7"].ChoVoHan = true;
        using var dichVu = new SchedulerHostedService(mt.BoChay, NullLogger<SchedulerHostedService>.Instance);

        await dichVu.StartAsync(CancellationToken.None);
        await daVao.Task.WaitAsync(TimeSpan.FromSeconds(30));
        await dichVu.StopAsync(CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(30));

        Assert.Equal(1, mt.GhiNhan["J7"].SoLanChay);
        Assert.Equal(0, mt.GhiNhan["J8"].SoLanChay);
        Assert.Equal(0, mt.GhiNhan["J9"].SoLanChay);
        Assert.True(await MoiTruongChinJob.LayDuocKhoaAsync(MoiTruongChinJob.TenGia("J7")));
        Assert.DoesNotContain(mt.NhatKy.Dong, d => d.Muc == LogLevel.Warning);
    }
}

