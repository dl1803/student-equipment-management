using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.ThongBao.Application;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.Modules.ViPham.Application;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.ViPham.ViPhamTichHopDuLieu;
using static QuanLyMuonTra.IntegrationTests.ViPham.ViPhamTichHopMoiTruong;

namespace QuanLyMuonTra.IntegrationTests.ViPham;

public sealed class EmailLoiNghiepVuDaCommitTests : IAsyncLifetime
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    private ViPhamTichHopMoiTruong? _mt;

    public Task InitializeAsync()
    {
        _mt = ViPhamTichHopMoiTruong.Tao();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        if (_mt is not null)
        {
            await _mt.DonDepAsync();
            await _mt.DisposeAsync();
        }
    }

    [CanKetNoiTestFact]
    public async Task UC09_EmailGuiLoi_BienBanDaCommitVanGiuVaEmailThuLaiThanhCong()
    {
        var mt = _mt!;
        await mt.DonDepAsync();
        var hau = Random.Shared.Next(100000, 999000).ToString();
        var maSv = MaSv(hau);
        PhieuHuHong phieu = null!;
        await mt.NapDuLieuAsync(async db =>
        {
            await db.Database.ExecuteSqlRawAsync("""
                UPDATE thong_bao.thong_bao
                SET trang_thai_gui = 'DA_GUI'
                WHERE kenh_gui = 'EMAIL' AND trang_thai_gui IN ('CHO_GUI', 'LOI', 'DANG_GUI')
                """);
            await TaoSinhVienAsync(db, maSv, "BINH_THUONG");
            phieu = await TaoPhieuHuHongAsync(db, maSv, hau, 1, PhongA);
        });
        var lenh = new LapBienBanLenh(
            phieu.MaPhieu,
            [new KhoanLapBienBanYeuCau(phieu.MaThietBi, "HU_HONG", KhungPhat)]);

        BienBanViPhamDto bienBan;
        await using (var phamViLap = mt.TaoPhamVi())
        {
            bienBan = await phamViLap.ServiceProvider
                .GetRequiredService<LapBienBanHandler>()
                .XuLyAsync(NhanVienA1, lenh, Ct);
        }

        var khoa = $"{MaLoaiThongBao.ViPhamPhiPhat}:{bienBan.MaBienBan}";
        await mt.KiemTraAsync(async db =>
        {
            Assert.Equal(1L, await DemAsync(db, $"""
                SELECT count(*) AS "Value" FROM thong_bao.thong_bao
                WHERE khoa_trung_lap = {khoa} AND kenh_gui = 'UNG_DUNG' AND trang_thai_gui = 'DA_GUI'
                """));
            Assert.Equal("CHO_GUI", await DocChuoiAsync(db, $"""
                SELECT trang_thai_gui AS "Value" FROM thong_bao.thong_bao
                WHERE khoa_trung_lap = {khoa} AND kenh_gui = 'EMAIL'
                """));
        });

        var dongHo = new DongHoDieuKhien { UtcNow = BayGio };
        var boLoi = new BoGuiLoi();
        await using var phamViJob = mt.TaoPhamVi();
        var nhaMay = phamViJob.ServiceProvider.GetRequiredService<IServiceScopeFactory>();
        var jobLoi = new GuiEmailJob(nhaMay, boLoi, dongHo, NullLogger<GuiEmailJob>.Instance);

        Assert.Equal(1, await jobLoi.ChayAsync(Ct));
        Assert.Equal(1, boLoi.SoLanGoi);

        await mt.KiemTraAsync(async db =>
        {
            Assert.Equal("LOI", await DocChuoiAsync(db, $"""
                SELECT trang_thai_gui AS "Value" FROM thong_bao.thong_bao
                WHERE khoa_trung_lap = {khoa} AND kenh_gui = 'EMAIL'
                """));
            Assert.Equal(1L, await DemAsync(db, $"""
                SELECT so_lan_thu::bigint AS "Value" FROM thong_bao.thong_bao
                WHERE khoa_trung_lap = {khoa} AND kenh_gui = 'EMAIL'
                """));
            Assert.Equal(1L, await DemAsync(db, $"""
                SELECT count(*) AS "Value" FROM thong_bao.thong_bao
                WHERE khoa_trung_lap = {khoa} AND kenh_gui = 'UNG_DUNG' AND trang_thai_gui = 'DA_GUI'
                """));
            Assert.Equal("CHUA_NOP", await TrangThaiBienBanAsync(db, bienBan.MaBienBan));
            Assert.Equal(TongTienBienBan, await TongTienBienBanDbAsync(db, bienBan.MaBienBan));
            Assert.Equal("TAM_KHOA", await TrangThaiQuyenMuonAsync(db, maSv));
            Assert.Equal(1L, await DemBienBanChuaNopAsync(db, maSv));
            Assert.Equal(1L, await DemNhatKyAsync(db, "LAP_BIEN_BAN_VI_PHAM", bienBan.MaBienBan));
            Assert.Equal(1L, await DemAsync(db, $"""
                SELECT count(*) AS "Value" FROM vi_pham.vi_pham WHERE ma_sv = {maSv}
                """));
        });

        dongHo.UtcNow = BayGio.AddMinutes(1);
        var boThanhCong = new BoGuiGhiNhan();
        var jobThuLai = new GuiEmailJob(nhaMay, boThanhCong, dongHo, NullLogger<GuiEmailJob>.Instance);

        Assert.Equal(1, await jobThuLai.ChayAsync(Ct));
        Assert.Equal("kt18@example.com", boThanhCong.NguoiNhan);
        Assert.Equal(MauThongBao.TieuDe(MaLoaiThongBao.ViPhamPhiPhat), boThanhCong.TieuDe);
        Assert.Contains(bienBan.MaBienBan, boThanhCong.NoiDung);

        await mt.KiemTraAsync(async db =>
        {
            Assert.Equal("DA_GUI", await DocChuoiAsync(db, $"""
                SELECT trang_thai_gui AS "Value" FROM thong_bao.thong_bao
                WHERE khoa_trung_lap = {khoa} AND kenh_gui = 'EMAIL'
                """));
            Assert.Equal(2L, await DemAsync(db, $"""
                SELECT so_lan_thu::bigint AS "Value" FROM thong_bao.thong_bao
                WHERE khoa_trung_lap = {khoa} AND kenh_gui = 'EMAIL'
                """));
            Assert.Equal("CHUA_NOP", await TrangThaiBienBanAsync(db, bienBan.MaBienBan));
        });
    }

    private sealed class DongHoDieuKhien : IClock
    {
        public DateTimeOffset UtcNow { get; set; }
    }

    private sealed class BoGuiLoi : IEmailSender
    {
        public int SoLanGoi { get; private set; }

        public Task GuiAsync(string nguoiNhan, string tieuDe, string noiDungHtml, CancellationToken ct)
        {
            SoLanGoi++;
            throw new InvalidOperationException("Dịch vụ email trả mã 503.");
        }
    }

    private sealed class BoGuiGhiNhan : IEmailSender
    {
        public string NguoiNhan { get; private set; } = string.Empty;

        public string TieuDe { get; private set; } = string.Empty;

        public string NoiDung { get; private set; } = string.Empty;

        public Task GuiAsync(string nguoiNhan, string tieuDe, string noiDungHtml, CancellationToken ct)
        {
            NguoiNhan = nguoiNhan;
            TieuDe = tieuDe;
            NoiDung = noiDungHtml;

            return Task.CompletedTask;
        }
    }
}

