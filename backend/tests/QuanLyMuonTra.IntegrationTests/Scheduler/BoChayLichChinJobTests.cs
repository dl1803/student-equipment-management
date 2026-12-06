using Microsoft.Extensions.Logging;
using static QuanLyMuonTra.IntegrationTests.Scheduler.DanhSachJobKt92;

namespace QuanLyMuonTra.IntegrationTests.Scheduler;

public sealed class BoChayLichChinJobTests
{
    private static readonly DateTimeOffset MocDau = new(2026, 12, 5, 3, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task UC17_TickDau_ChayDuChinJobMoiJobMotLan_GhiLogSoPhanTuVaThoiLuong()
    {
        await using var mt = MoiTruongChinJob.Tao(MocDau);

        await mt.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);

        foreach (var (ma, ten, _) in ChinJob)
        {
            Assert.Equal(1, mt.GhiNhan[ma].SoLanChay);
            Assert.Contains(
                mt.NhatKy.Dong,
                d => d.Muc == LogLevel.Information
                     && d.NoiDung.Contains($"Job {ma} {MoiTruongChinJob.TienToTen}{ten} xử lý 1 phần tử trong")
                     && d.NoiDung.Contains(" ms"));
        }

        Assert.DoesNotContain(mt.NhatKy.Dong, d => d.Muc >= LogLevel.Warning);
    }

    [Theory]
    [MemberData(nameof(MaJobTheoDoi), MemberType = typeof(DanhSachJobKt92))]
    public async Task UC17_LoiMotJob_CacJobConLaiVanChay_KhoaDuocNha_NhipSauThuLai(string maJobLoi)
    {
        await using var mt = MoiTruongChinJob.Tao(MocDau);
        mt.GhiNhan[maJobLoi].NemLoi = true;

        await mt.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);

        foreach (var (ma, _, _) in ChinJob)
        {
            Assert.Equal(1, mt.GhiNhan[ma].SoLanChay);
        }

        var tenLoi = MoiTruongChinJob.TenGia(maJobLoi);
        Assert.Contains(
            mt.NhatKy.Dong,
            d => d.Muc == LogLevel.Warning && d.NoiDung.Contains(tenLoi) && d.NoiDung.Contains("giao dịch đã hoàn tác"));
        var soDongThanhCong = mt.NhatKy.Dong.Count(d => d.Muc == LogLevel.Information && d.NoiDung.Contains("xử lý 1 phần tử"));
        Assert.Equal(8, soDongThanhCong);
        Assert.True(await MoiTruongChinJob.LayDuocKhoaAsync(tenLoi));

        mt.GhiNhan[maJobLoi].NemLoi = false;
        mt.DongHo.UtcNow = MocDau.AddMinutes(1);
        await mt.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);

        Assert.Equal(2, mt.GhiNhan[maJobLoi].SoLanChay);
    }

    [Fact]
    public async Task UC17_KhoiDongLai_BoChayMoiChayLaiChinJobNgayDuMoiChiMuoiGiay()
    {
        await using var truoc = MoiTruongChinJob.Tao(MocDau);
        await truoc.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);
        truoc.DongHo.UtcNow = MocDau.AddSeconds(10);
        await truoc.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);
        Assert.All(ChinJob, j => Assert.Equal(1, truoc.GhiNhan[j.MaJob].SoLanChay));

        await using var sau = MoiTruongChinJob.Tao(MocDau.AddSeconds(10));
        await sau.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);

        Assert.All(ChinJob, j => Assert.Equal(1, sau.GhiNhan[j.MaJob].SoLanChay));
    }

    [Fact]
    public async Task UC17_HaiInstance_MotJobDangChay_InstanceKiaBoQuaVaChiMotLanChay()
    {
        var daVao = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var choPhep = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var a = MoiTruongChinJob.Tao(MocDau);
        await using var b = MoiTruongChinJob.Tao(MocDau);
        a.GhiNhan["J7"].DaVao = daVao;
        a.GhiNhan["J7"].ChoPhep = choPhep.Task;

        var nhipA = a.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);
        try
        {
            await daVao.Task.WaitAsync(TimeSpan.FromSeconds(30));

            await b.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);

            Assert.Equal(0, b.GhiNhan["J7"].SoLanChay);
            Assert.Contains(
                b.NhatKy.Dong,
                d => d.NoiDung.Contains("bỏ qua tick") && d.NoiDung.Contains(MoiTruongChinJob.TenGia("J7")));
            Assert.Equal(8, ChinJob.Count(j => b.GhiNhan[j.MaJob].SoLanChay == 1));
        }
        finally
        {
            choPhep.TrySetResult();
        }

        await nhipA.WaitAsync(TimeSpan.FromSeconds(30));

        Assert.Equal(1, a.GhiNhan["J7"].SoLanChay);
        Assert.Equal(1, a.GhiNhan["J7"].SoLanChay + b.GhiNhan["J7"].SoLanChay);
    }

    [Fact]
    public async Task UC17_DichVuNguBaGio_MoiJobChayBuDungMotLanVaCanhBaoTreTruJ9()
    {
        await using var mt = MoiTruongChinJob.Tao(MocDau);
        await mt.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);

        mt.DongHo.UtcNow = MocDau.AddHours(3);
        await mt.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);

        Assert.All(ChinJob.Where(j => j.MaJob != "J9"), j => Assert.Equal(2, mt.GhiNhan[j.MaJob].SoLanChay));
        Assert.Equal(1, mt.GhiNhan["J9"].SoLanChay);
        var canhBaoTre = mt.NhatKy.Dong
            .Where(d => d.Muc == LogLevel.Warning && d.NoiDung.Contains("trễ"))
            .ToList();
        foreach (var (ma, _, _) in ChinJob.Where(j => j.MaJob != "J9"))
        {
            Assert.Single(canhBaoTre, d => d.NoiDung.Contains(MoiTruongChinJob.TenGia(ma)));
        }

        Assert.DoesNotContain(canhBaoTre, d => d.NoiDung.Contains(MoiTruongChinJob.TenGia("J9")));
    }

    [Fact]
    public async Task UC17_DoTre_DungNguongNamPhutCongChuKyKhongCanhBao_QuaNguongThiCanhBao()
    {
        await using var dungNguong = MoiTruongChinJob.Tao(MocDau);
        await dungNguong.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);
        dungNguong.DongHo.UtcNow = MocDau.AddMinutes(6);
        await dungNguong.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);
        Assert.DoesNotContain(dungNguong.NhatKy.Dong, d => d.Muc == LogLevel.Warning);

        await using var quaNguong = MoiTruongChinJob.Tao(MocDau);
        await quaNguong.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);
        quaNguong.DongHo.UtcNow = MocDau.AddMinutes(6).AddSeconds(1);
        await quaNguong.BoChay.ChayCacJobDenLuotAsync(CancellationToken.None);

        Assert.Contains(
            quaNguong.NhatKy.Dong,
            d => d.Muc == LogLevel.Warning && d.NoiDung.Contains("trễ") && d.NoiDung.Contains(MoiTruongChinJob.TenGia("J1")));
    }
}

