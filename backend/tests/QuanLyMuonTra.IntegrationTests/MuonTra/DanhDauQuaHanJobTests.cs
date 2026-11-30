using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using QuanLyMuonTra.Modules.MuonTra;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.QuyDinh.Infrastructure;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.MuonTra.JobMuonTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class DanhDauQuaHanJobTests
{
    private const string QuaHan16 = "PM-261129-918011";
    private const string DungMoc = "PM-261129-918012";
    private const string QuaHan30 = "PM-261129-918013";
    private const string DaQuaHan = "PM-261129-918014";
    private const string DaTra = "PM-261129-918015";
    private const string QuaNuaDem = "PM-261129-918016";
    private const string ChuaDenHan = "PM-261129-918001";
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static DanhDauQuaHanJob TaoJob(DbContext db, IClock dongHo, IThongBaoOutbox? outbox = null) =>
        new(db, dongHo, new QuyDinhReader(db), outbox ?? TaoOutbox(db, dongHo), NullLogger<DanhDauQuaHanJob>.Instance);

    [Fact]
    public void UC17_J2_ThongTinJobVaDangKyTrongAddMuonTraModule()
    {
        var job = new DanhDauQuaHanJob(null!, null!, null!, null!, NullLogger<DanhDauQuaHanJob>.Instance);
        var dichVu = new ServiceCollection().AddMuonTraModule();

        Assert.Equal("J2", job.MaJob);
        Assert.Equal("DanhDauQuaHan", job.TenJob);
        Assert.Equal(TimeSpan.FromMinutes(1), job.ChuKy);
        Assert.Contains(
            dichVu,
            d => d.ServiceType == typeof(IJob) && d.ImplementationType == typeof(DanhDauQuaHanJob));
    }

    [Fact]
    public async Task UC17_J2_KhongCoGiaoDich_NemInvalidOperation()
    {
        var options = new DbContextOptionsBuilder<MuonTraTestContext>()
            .UseNpgsql("Host=localhost;Database=khong-dung;Username=khong-dung;Password=khong-dung")
            .Options;
        await using var db = new MuonTraTestContext(options);
        var job = new DanhDauQuaHanJob(db, new DongHoDoi(BayGio), null!, null!, NullLogger<DanhDauQuaHanJob>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() => job.ChayAsync(Ct));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J2_DungMocAnHanChuaChuyen_VuotMocMoiChuyenQuaHan()
    {
        await using var gd = await GiaoDichTestRollback.BatDauAsync();
        await using var db = await TaoContextAsync(gd);
        var dongHo = new DongHoDoi(BayGio);
        var job = TaoJob(db, dongHo);

        await job.ChayAsync(Ct);

        Assert.Equal("QUA_HAN", await TrangThaiPhieuMuonAsync(db, QuaHan16));
        Assert.Equal("QUA_HAN", await TrangThaiPhieuMuonAsync(db, QuaHan30));
        Assert.Equal("DANG_MUON", await TrangThaiPhieuMuonAsync(db, DungMoc));
        Assert.Equal("DANG_MUON", await TrangThaiPhieuMuonAsync(db, ChuaDenHan));

        dongHo.UtcNow = BayGio.AddSeconds(1);
        await job.ChayAsync(Ct);

        Assert.Equal("QUA_HAN", await TrangThaiPhieuMuonAsync(db, DungMoc));
        Assert.Equal("DANG_MUON", await TrangThaiPhieuMuonAsync(db, ChuaDenHan));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J2_GhiThongBaoQuaHanMotLanVaKhongDungPhieuDaQuaHanHoacDaTra()
    {
        await using var gd = await GiaoDichTestRollback.BatDauAsync();
        await using var db = await TaoContextAsync(gd);
        var dongHo = new DongHoDoi(BayGio);

        await TaoJob(db, dongHo).ChayAsync(Ct);
        await TaoJob(db, dongHo).ChayAsync(Ct);

        Assert.Equal(4, await DemThongBaoAsync(db, "QUA_HAN:PM-261129-918%"));
        Assert.Equal(1, await DemTheoKhoaKenhAsync(db, $"QUA_HAN:{QuaHan16}", "UNG_DUNG"));
        Assert.Equal(1, await DemTheoKhoaKenhAsync(db, $"QUA_HAN:{QuaHan16}", "EMAIL"));
        Assert.Equal(0, await DemThongBaoAsync(db, $"QUA_HAN:{DaQuaHan}"));
        Assert.Equal(0, await DemThongBaoAsync(db, $"QUA_HAN:{DaTra}"));
        Assert.Equal("QUA_HAN", await TrangThaiPhieuMuonAsync(db, DaQuaHan));
        Assert.Equal("DA_TRA", await TrangThaiPhieuMuonAsync(db, DaTra));
        Assert.Equal(
            "Phiếu mượn PM-261129-918011 đã quá hạn trả (hạn trả: 09:44 ngày 29/11/2026). Vui lòng mang thiết bị đến quầy để trả.",
            await NoiDungAsync(db, $"QUA_HAN:{QuaHan16}", "UNG_DUNG"));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J2_QuaNuaDemGioVietNam_DungMocAnHanChuaChuyenVuotMocMoiChuyen()
    {
        await using var gd = await GiaoDichTestRollback.BatDauAsync();
        await using var db = await TaoContextAsync(gd);
        var dongHo = new DongHoDoi(new DateTimeOffset(2026, 11, 29, 17, 5, 0, TimeSpan.Zero));
        var job = TaoJob(db, dongHo);

        await job.ChayAsync(Ct);
        Assert.Equal("DANG_MUON", await TrangThaiPhieuMuonAsync(db, QuaNuaDem));

        dongHo.UtcNow = new DateTimeOffset(2026, 11, 29, 17, 6, 0, TimeSpan.Zero);
        await job.ChayAsync(Ct);

        Assert.Equal("QUA_HAN", await TrangThaiPhieuMuonAsync(db, QuaNuaDem));
        Assert.Equal(
            "Phiếu mượn PM-261129-918016 đã quá hạn trả (hạn trả: 23:50 ngày 29/11/2026). Vui lòng mang thiết bị đến quầy để trả.",
            await NoiDungAsync(db, $"QUA_HAN:{QuaNuaDem}", "UNG_DUNG"));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J2_AnHanDoiTheoCauHinh_ChuyenTheoGiaTriMoi()
    {
        await using var gd = await GiaoDichTestRollback.BatDauAsync();
        await using var db = await TaoContextAsync(gd);
        await db.Database.ExecuteSqlRawAsync("UPDATE quy_dinh.tham_so_he_thong SET an_han_phut = 30 WHERE id = 1", Ct);
        var dongHo = new DongHoDoi(BayGio);
        var job = TaoJob(db, dongHo);

        await job.ChayAsync(Ct);

        Assert.Equal("DANG_MUON", await TrangThaiPhieuMuonAsync(db, QuaHan16));
        Assert.Equal("DANG_MUON", await TrangThaiPhieuMuonAsync(db, QuaHan30));

        dongHo.UtcNow = BayGio.AddSeconds(1);
        await job.ChayAsync(Ct);

        Assert.Equal("DANG_MUON", await TrangThaiPhieuMuonAsync(db, QuaHan16));
        Assert.Equal("QUA_HAN", await TrangThaiPhieuMuonAsync(db, QuaHan30));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J2_LoiGhiThongBaoMotPhieu_HoanTacPhieuDoVaVanDanhDauPhieuKhac()
    {
        await using var gd = await GiaoDichTestRollback.BatDauAsync();
        await using var db = await TaoContextAsync(gd);
        var dongHo = new DongHoDoi(BayGio);
        var outbox = new OutboxLoiMotDoiTuong(TaoOutbox(db, dongHo), QuaHan16);

        var ketQua = await TaoJob(db, dongHo, outbox).ChayAsync(Ct);

        Assert.True(ketQua >= 1);
        Assert.Equal("DANG_MUON", await TrangThaiPhieuMuonAsync(db, QuaHan16));
        Assert.Equal(0, await DemThongBaoAsync(db, $"QUA_HAN:{QuaHan16}"));
        Assert.Equal("QUA_HAN", await TrangThaiPhieuMuonAsync(db, QuaHan30));
        Assert.Equal(2, await DemThongBaoAsync(db, $"QUA_HAN:{QuaHan30}"));
    }
}
