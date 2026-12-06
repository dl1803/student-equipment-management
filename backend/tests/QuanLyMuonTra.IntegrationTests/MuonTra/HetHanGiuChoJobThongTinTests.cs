using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using QuanLyMuonTra.Modules.MuonTra;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using DongHoDoi = QuanLyMuonTra.IntegrationTests.MuonTra.JobMuonTraTestSupport.DongHoDoi;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class HetHanGiuChoJobThongTinTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [Fact]
    public void UC17_J4_ThongTinJobVaDangKyTrongAddMuonTraModule()
    {
        var job = new HetHanGiuChoJob(null!, null!, null!, null!, null!, NullLogger<HetHanGiuChoJob>.Instance);
        var dichVu = new ServiceCollection().AddMuonTraModule();

        Assert.Equal("J4", job.MaJob);
        Assert.Equal("HetHanGiuCho", job.TenJob);
        Assert.Equal(TimeSpan.FromMinutes(1), job.ChuKy);
        Assert.Contains(
            dichVu,
            d => d.ServiceType == typeof(IJob) && d.ImplementationType == typeof(HetHanGiuChoJob));
    }

    [Fact]
    public async Task UC17_J4_KhongCoGiaoDich_NemInvalidOperation()
    {
        var options = new DbContextOptionsBuilder<MuonTraTestContext>()
            .UseNpgsql("Host=localhost;Database=khong-dung;Username=khong-dung;Password=khong-dung")
            .Options;
        await using var db = new MuonTraTestContext(options);
        var dongHo = new DongHoDoi(new DateTimeOffset(2026, 11, 30, 3, 0, 0, TimeSpan.Zero));
        var job = new HetHanGiuChoJob(db, dongHo, null!, null!, null!, NullLogger<HetHanGiuChoJob>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() => job.ChayAsync(Ct));
    }
}
