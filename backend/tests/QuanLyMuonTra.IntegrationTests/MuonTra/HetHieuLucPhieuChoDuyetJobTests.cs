using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using QuanLyMuonTra.Modules.MuonTra;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.MuonTra.JobMuonTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class HetHieuLucPhieuChoDuyetJobTests
{
    private const string HetHieuLuc1 = "YC-261129-918001";
    private const string HetHieuLuc2 = "YC-261129-918002";
    private const string DauNgayHomNay = "YC-261129-918003";
    private const string GuiSangHomNay = "YC-261129-918004";
    private const string DaDuyet = "YC-261129-918005";
    private const string TuChoi = "YC-261129-918006";
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static HetHieuLucPhieuChoDuyetJob TaoJob(DbContext db, IClock dongHo) =>
        new(db, dongHo, NullLogger<HetHieuLucPhieuChoDuyetJob>.Instance);

    [Fact]
    public void UC17_J5_ThongTinJobVaDangKyTrongAddMuonTraModule()
    {
        var job = new HetHieuLucPhieuChoDuyetJob(null!, null!, NullLogger<HetHieuLucPhieuChoDuyetJob>.Instance);
        var dichVu = new ServiceCollection().AddMuonTraModule();

        Assert.Equal("J5", job.MaJob);
        Assert.Equal("HetHieuLucPhieuChoDuyet", job.TenJob);
        Assert.Equal(TimeSpan.FromMinutes(1), job.ChuKy);
        Assert.Contains(
            dichVu,
            d => d.ServiceType == typeof(IJob) && d.ImplementationType == typeof(HetHieuLucPhieuChoDuyetJob));
    }

    [Fact]
    public async Task UC17_J5_KhongCoGiaoDich_NemInvalidOperation()
    {
        var options = new DbContextOptionsBuilder<MuonTraTestContext>()
            .UseNpgsql("Host=localhost;Database=khong-dung;Username=khong-dung;Password=khong-dung")
            .Options;
        await using var db = new MuonTraTestContext(options);
        var job = new HetHieuLucPhieuChoDuyetJob(db, new DongHoDoi(BayGio), NullLogger<HetHieuLucPhieuChoDuyetJob>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() => job.ChayAsync(Ct));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J5_PhieuChoDuyetSangNgayKeTiep_HetHanKhongViPhamKhongThongBaoChayLaiKhongDoi()
    {
        await using var gd = await GiaoDichTestRollback.BatDauAsync();
        await using var db = await TaoContextAsync(gd);
        var dongHo = new DongHoDoi(BayGio);
        var viPhamTruoc = await DemViPhamAsync(db);

        var lanMot = await TaoJob(db, dongHo).ChayAsync(Ct);
        await TaoJob(db, dongHo).ChayAsync(Ct);

        Assert.True(lanMot >= 2);
        Assert.Equal("HET_HAN", await TrangThaiYeuCauAsync(db, HetHieuLuc1));
        Assert.Equal("HET_HAN", await TrangThaiYeuCauAsync(db, HetHieuLuc2));
        Assert.Equal("CHO_DUYET", await TrangThaiYeuCauAsync(db, DauNgayHomNay));
        Assert.Equal("CHO_DUYET", await TrangThaiYeuCauAsync(db, GuiSangHomNay));
        Assert.Equal("DA_DUYET", await TrangThaiYeuCauAsync(db, DaDuyet));
        Assert.Equal("TU_CHOI", await TrangThaiYeuCauAsync(db, TuChoi));
        Assert.Equal(viPhamTruoc, await DemViPhamAsync(db));
        Assert.Equal(0, await DemThongBaoTheoDoiTuongAsync(db, "YC-261129-918%"));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J5_DungMocNuaDemGioVietNam_TruocMocConHieuLucSauMocHetHan()
    {
        await using var gd = await GiaoDichTestRollback.BatDauAsync();
        await using var db = await TaoContextAsync(gd);
        var dongHo = new DongHoDoi(new DateTimeOffset(2026, 11, 29, 16, 59, 59, TimeSpan.Zero));
        var job = TaoJob(db, dongHo);

        await job.ChayAsync(Ct);

        Assert.Equal("CHO_DUYET", await TrangThaiYeuCauAsync(db, DauNgayHomNay));
        Assert.Equal("CHO_DUYET", await TrangThaiYeuCauAsync(db, GuiSangHomNay));

        dongHo.UtcNow = new DateTimeOffset(2026, 11, 29, 17, 0, 0, TimeSpan.Zero);
        await job.ChayAsync(Ct);

        Assert.Equal("HET_HAN", await TrangThaiYeuCauAsync(db, DauNgayHomNay));
        Assert.Equal("HET_HAN", await TrangThaiYeuCauAsync(db, GuiSangHomNay));
    }
}
