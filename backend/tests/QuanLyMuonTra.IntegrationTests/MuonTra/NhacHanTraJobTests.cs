using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using QuanLyMuonTra.Modules.MuonTra;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.MuonTra.JobMuonTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class NhacHanTraJobTests
{
    private const string Sap1 = "PM-261129-918001";
    private const string Sap2 = "PM-261129-918002";
    private const string Sap3 = "PM-261129-918003";
    private const string KhoaSap1 = "NHAC_HAN:PM-261129-918001:2026-11-29T03:30:00.000000Z";
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static NhacHanTraJob TaoJob(DbContext db, IClock dongHo, IThongBaoOutbox? outbox = null) =>
        new(db, dongHo, outbox ?? TaoOutbox(db, dongHo), NullLogger<NhacHanTraJob>.Instance);

    [Fact]
    public void UC17_J1_ThongTinJobVaDangKyTrongAddMuonTraModule()
    {
        var job = new NhacHanTraJob(null!, null!, null!, NullLogger<NhacHanTraJob>.Instance);
        var dichVu = new ServiceCollection().AddMuonTraModule();

        Assert.Equal("J1", job.MaJob);
        Assert.Equal("NhacHanTra", job.TenJob);
        Assert.Equal(TimeSpan.FromMinutes(1), job.ChuKy);
        Assert.Contains(
            dichVu,
            d => d.ServiceType == typeof(IJob) && d.ImplementationType == typeof(NhacHanTraJob));
    }

    [Fact]
    public async Task UC17_J1_KhongCoGiaoDich_NemInvalidOperation()
    {
        var options = new DbContextOptionsBuilder<MuonTraTestContext>()
            .UseNpgsql("Host=localhost;Database=khong-dung;Username=khong-dung;Password=khong-dung")
            .Options;
        await using var db = new MuonTraTestContext(options);
        var job = new NhacHanTraJob(db, new DongHoDoi(BayGio), null!, NullLogger<NhacHanTraJob>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() => job.ChayAsync(Ct));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J1_ChiNhacPhieuDangMuonCoHanTraTrongMotGioToi_ChayLaiKhongTrung()
    {
        await using var gd = await GiaoDichTestRollback.BatDauAsync();
        await using var db = await TaoContextAsync(gd);
        var dongHo = new DongHoDoi(BayGio);

        var lanMot = await TaoJob(db, dongHo).ChayAsync(Ct);
        await TaoJob(db, dongHo).ChayAsync(Ct);

        Assert.True(lanMot >= 2);
        Assert.Equal(2, await DemThongBaoAsync(db, $"NHAC_HAN:{Sap1}:%"));
        Assert.Equal(2, await DemThongBaoAsync(db, $"NHAC_HAN:{Sap2}:%"));
        Assert.Equal(4, await DemThongBaoAsync(db, "NHAC_HAN:PM-261129-918%"));
        Assert.Equal(1, await DemTheoKhoaKenhAsync(db, KhoaSap1, "UNG_DUNG"));
        Assert.Equal(1, await DemTheoKhoaKenhAsync(db, KhoaSap1, "EMAIL"));
        Assert.Equal(
            "Phiếu mượn PM-261129-918001 sắp đến hạn trả lúc 10:30 ngày 29/11/2026. Vui lòng trả thiết bị đúng hạn.",
            await NoiDungAsync(db, KhoaSap1, "UNG_DUNG"));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J1_HanTraDaQuaKhiJobChayLanDau_KhongGuiBu()
    {
        await using var gd = await GiaoDichTestRollback.BatDauAsync();
        await using var db = await TaoContextAsync(gd);
        var dongHo = new DongHoDoi(BayGio.AddMinutes(31));

        await TaoJob(db, dongHo).ChayAsync(Ct);

        Assert.Equal(0, await DemThongBaoAsync(db, $"NHAC_HAN:{Sap1}:%"));
        Assert.Equal(0, await DemThongBaoAsync(db, "NHAC_HAN:PM-261129-918005:%"));
        Assert.Equal(2, await DemThongBaoAsync(db, $"NHAC_HAN:{Sap2}:%"));
        Assert.Equal(2, await DemThongBaoAsync(db, $"NHAC_HAN:{Sap3}:%"));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J1_DoiHanTra_TaoKhoaMoiTheoHanMoiVaGiuKhoaCu()
    {
        await using var gd = await GiaoDichTestRollback.BatDauAsync();
        await using var db = await TaoContextAsync(gd);
        var dongHo = new DongHoDoi(BayGio);
        await TaoJob(db, dongHo).ChayAsync(Ct);

        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE muon_tra.phieu_muon
            SET ngay_gio_hen_tra = TIMESTAMPTZ '2026-11-29 03:45:00+00'
            WHERE ma_phieu = {Sap1}
            """, Ct);
        await TaoJob(db, dongHo).ChayAsync(Ct);

        Assert.Equal(4, await DemThongBaoAsync(db, $"NHAC_HAN:{Sap1}:%"));
        Assert.Equal(
            2,
            await DemThongBaoAsync(db, "NHAC_HAN:PM-261129-918001:2026-11-29T03:45:00.000000Z"));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J1_LoiMotPhanTu_HoanTacPhanTuDoVaVanNhacCacPhieuKhac()
    {
        await using var gd = await GiaoDichTestRollback.BatDauAsync();
        await using var db = await TaoContextAsync(gd);
        var dongHo = new DongHoDoi(BayGio);
        var outbox = new OutboxLoiMotDoiTuong(TaoOutbox(db, dongHo), Sap1);

        var ketQua = await TaoJob(db, dongHo, outbox).ChayAsync(Ct);

        Assert.True(ketQua >= 1);
        Assert.Equal(0, await DemThongBaoAsync(db, $"NHAC_HAN:{Sap1}:%"));
        Assert.Equal(2, await DemThongBaoAsync(db, $"NHAC_HAN:{Sap2}:%"));
    }
}
