using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using QuanLyMuonTra.Infrastructure;
using QuanLyMuonTra.Infrastructure.Email;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.SinhVien.Contracts;
using QuanLyMuonTra.Modules.SinhVien.Infrastructure;
using QuanLyMuonTra.Modules.TaiKhoan.Contracts;
using QuanLyMuonTra.Modules.TaiKhoan.Infrastructure;
using QuanLyMuonTra.Modules.ThongBao.Application;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.Modules.ThongBao.Domain;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.ThongBao;

public sealed class DongTrangThaiEmail
{
    public string TrangThaiGui { get; set; } = string.Empty;

    public int SoLanThu { get; set; }
}

public sealed class GuiEmailJobTests
{
    private const string NoiDungEmail = "<p>Nội dung kiểm thử D10-K</p>";
    private const string EmailSv = "d10k@example.test";
    private static readonly DateTimeOffset MocDau = new(2026, 11, 22, 3, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task UC17_J7_GuiThanhCong_DanhDauDaGuiVaDungNguoiNhanTieuDe()
    {
        await using var moiTruong = await MoiTruong.TaoAsync();
        var ma = await moiTruong.ChenEmailAsync("CHO_GUI", 0, null);

        var soDaXuLy = await moiTruong.Job.ChayAsync(CancellationToken.None);

        Assert.Equal(1, soDaXuLy);
        var dong = await moiTruong.DocAsync(ma);
        Assert.Equal("DA_GUI", dong.TrangThaiGui);
        Assert.Equal(1, dong.SoLanThu);
        var goi = Assert.Single(moiTruong.Email.DsGoi);
        Assert.Equal(EmailSv, goi.NguoiNhan);
        Assert.Equal(MauThongBao.TieuDe(MaLoaiThongBao.DuyetHoacTuChoi), goi.TieuDe);
        Assert.Equal(NoiDungEmail, goi.NoiDung);
    }

    [Fact]
    public async Task UC17_J7_GuiLoi_ThuLaiDungLichRoiLoiVinhVien()
    {
        await using var moiTruong = await MoiTruong.TaoAsync();
        moiTruong.Email.NemLoi = true;
        var ma = await moiTruong.ChenEmailAsync("CHO_GUI", 0, null);

        await moiTruong.Job.ChayAsync(CancellationToken.None);
        var dong = await moiTruong.DocAsync(ma);
        Assert.Equal("LOI", dong.TrangThaiGui);
        Assert.Equal(1, dong.SoLanThu);

        moiTruong.DongHo.UtcNow = MocDau.AddSeconds(30);
        await moiTruong.Job.ChayAsync(CancellationToken.None);
        Assert.Single(moiTruong.Email.DsGoi);

        var lanCuoi = MocDau;
        for (var lanThu = 1; lanThu <= 4; lanThu++)
        {
            lanCuoi += LichGuiLaiEmail.GianCachSauLanThu(lanThu);
            moiTruong.DongHo.UtcNow = lanCuoi;
            await moiTruong.Job.ChayAsync(CancellationToken.None);

            dong = await moiTruong.DocAsync(ma);
            Assert.Equal(lanThu + 1, dong.SoLanThu);
            Assert.Equal(lanThu + 1 >= 5 ? "LOI_VINH_VIEN" : "LOI", dong.TrangThaiGui);
        }

        Assert.Equal(5, moiTruong.Email.DsGoi.Count);

        moiTruong.DongHo.UtcNow = lanCuoi.AddDays(1);
        await moiTruong.Job.ChayAsync(CancellationToken.None);

        Assert.Equal(5, moiTruong.Email.DsGoi.Count);
        Assert.Contains(moiTruong.NhatKy.Dong, d => d.Muc == LogLevel.Warning && d.NoiDung.Contains("lỗi vĩnh viễn"));
    }

    [Fact]
    public async Task UC17_J7_DangGuiBoDo_QuaHanThiPhucHoi_ConHanThiGiu()
    {
        await using var moiTruong = await MoiTruong.TaoAsync();
        var boDo = await moiTruong.ChenEmailAsync("DANG_GUI", 1, MocDau.AddMinutes(-6));
        var conHan = await moiTruong.ChenEmailAsync("DANG_GUI", 1, MocDau.AddMinutes(-1));
        var heLanThu = await moiTruong.ChenEmailAsync("DANG_GUI", 5, MocDau.AddMinutes(-6));

        var soDaXuLy = await moiTruong.Job.ChayAsync(CancellationToken.None);

        Assert.Equal(1, soDaXuLy);
        var dongBoDo = await moiTruong.DocAsync(boDo);
        Assert.Equal("DA_GUI", dongBoDo.TrangThaiGui);
        Assert.Equal(2, dongBoDo.SoLanThu);
        var dongConHan = await moiTruong.DocAsync(conHan);
        Assert.Equal("DANG_GUI", dongConHan.TrangThaiGui);
        Assert.Equal(1, dongConHan.SoLanThu);
        var dongHeLanThu = await moiTruong.DocAsync(heLanThu);
        Assert.Equal("LOI_VINH_VIEN", dongHeLanThu.TrangThaiGui);
        Assert.Equal(5, dongHeLanThu.SoLanThu);
        Assert.Single(moiTruong.Email.DsGoi);
        Assert.Contains(moiTruong.NhatKy.Dong, d => d.Muc == LogLevel.Warning && d.NoiDung.Contains("Đã phục hồi"));
        Assert.Contains(moiTruong.NhatKy.Dong, d => d.Muc == LogLevel.Warning && d.NoiDung.Contains("hết số lần thử"));
    }

    [Fact]
    public async Task UC17_J7_ChiLayToiDa50DongMoiLan()
    {
        await using var moiTruong = await MoiTruong.TaoAsync();
        await moiTruong.ChenNhieuAsync(55);

        var soDaXuLy = await moiTruong.Job.ChayAsync(CancellationToken.None);

        Assert.Equal(50, soDaXuLy);
        Assert.Equal(50, moiTruong.Email.DsGoi.Count);
        Assert.Equal(50, await moiTruong.DemAsync("DA_GUI"));
        Assert.Equal(5, await moiTruong.DemAsync("CHO_GUI"));
    }

    [Fact]
    public async Task UC17_J7_HaiLanChaySongSong_MoiDongChiGuiMotLan()
    {
        await using var moiTruong = await MoiTruong.TaoAsync();
        moiTruong.Email.DoTre = TimeSpan.FromMilliseconds(20);
        await moiTruong.ChenNhieuAsync(10);

        var ketQua = await Task.WhenAll(
            moiTruong.Job.ChayAsync(CancellationToken.None),
            moiTruong.Job.ChayAsync(CancellationToken.None));

        Assert.Equal(10, ketQua.Sum());
        Assert.Equal(10, moiTruong.Email.DsGoi.Count);
        Assert.Equal(10, await moiTruong.DemAsync("DA_GUI"));
    }

    [Fact]
    public async Task UC17_J7_NhanVienKhongConEmail_ChuyenLoiVinhVienKhongGui()
    {
        await using var moiTruong = await MoiTruong.TaoAsync();
        var maNv = await moiTruong.TaoNhanVienKhongEmailAsync();
        var ma = await moiTruong.ChenEmailAsync("CHO_GUI", 0, null, maNv);

        var soDaXuLy = await moiTruong.Job.ChayAsync(CancellationToken.None);

        Assert.Equal(1, soDaXuLy);
        Assert.Equal("LOI_VINH_VIEN", (await moiTruong.DocAsync(ma)).TrangThaiGui);
        Assert.Empty(moiTruong.Email.DsGoi);
        Assert.Contains(moiTruong.NhatKy.Dong, d => d.Muc == LogLevel.Warning && d.NoiDung.Contains("không còn địa chỉ nhận"));
    }

    [Fact]
    public async Task UC17_J7_DocDiaChiLoi_KhongLamSapBatch_DoiSangLoiVaTiepTucDongKhac()
    {
        var emailSvGia = new SinhVienEmailReaderDieuKhien { SoLanGoiNemLoi = 1 };
        await using var moiTruong = await MoiTruong.TaoAsync(dichVu =>
        {
            dichVu.AddScoped<ISinhVienEmailReader>(_ => emailSvGia);
        });

        var ma1 = await moiTruong.ChenEmailAsync("CHO_GUI", 0, null);
        var ma2 = await moiTruong.ChenEmailAsync("CHO_GUI", 0, null);

        var soDaXuLy = await moiTruong.Job.ChayAsync(CancellationToken.None);
        Assert.Equal(2, soDaXuLy);

        var dong1 = await moiTruong.DocAsync(ma1);
        Assert.Equal("LOI", dong1.TrangThaiGui);
        Assert.Equal(1, dong1.SoLanThu);

        var dong2 = await moiTruong.DocAsync(ma2);
        Assert.Equal("DA_GUI", dong2.TrangThaiGui);
        Assert.Equal(1, dong2.SoLanThu);

        var goi = Assert.Single(moiTruong.Email.DsGoi);
        Assert.Equal(EmailSv, goi.NguoiNhan);
        Assert.Contains(moiTruong.NhatKy.Dong, d => d.Muc == LogLevel.Warning && d.NoiDung.Contains("InvalidOperationException"));
        Assert.DoesNotContain(moiTruong.NhatKy.Dong, d => d.NoiDung.Contains("Lỗi đọc địa chỉ email giả lập"));
    }

    [Fact]
    public async Task UC17_J7_CaseSoLanThuBatThuong_HoacLanThuCuoiNull_VanDuocChonLai()
    {
        await using var moiTruong = await MoiTruong.TaoAsync();
        var ma1 = await moiTruong.ChenEmailBatThuongAsync("LOI", 0, null, MocDau.AddMinutes(-2));
        var ma2 = await moiTruong.ChenEmailBatThuongAsync("LOI", 5, MocDau.AddMinutes(-65), MocDau.AddHours(-2));

        var soDaXuLy = await moiTruong.Job.ChayAsync(CancellationToken.None);
        Assert.Equal(2, soDaXuLy);

        var dong1 = await moiTruong.DocAsync(ma1);
        Assert.Equal("DA_GUI", dong1.TrangThaiGui);
        Assert.Equal(1, dong1.SoLanThu);

        var dong2 = await moiTruong.DocAsync(ma2);
        Assert.Equal("DA_GUI", dong2.TrangThaiGui);
        Assert.Equal(6, dong2.SoLanThu);
    }

    [Theory]
    [InlineData(429)]
    [InlineData(500)]
    [InlineData(503)]
    public async Task UC17_J7_NhaCungCapTraMaLoi_ChuyenLoiKhongLoKhoaRoiThuLaiThanhCong(int maTrangThai)
    {
        const string khoaBiMat = "khoa-bi-mat-kiem-thu";
        await using var moiTruong = await MoiTruong.TaoAsync();
        var ma = await moiTruong.ChenEmailAsync("CHO_GUI", 0, null);
        var xuLy = new XuLyHttpGia((HttpStatusCode)maTrangThai, HttpStatusCode.Created);
        using var httpClient = new HttpClient(xuLy);
        var job = moiTruong.TaoJobVoi(new HttpEmailSender(httpClient, khoaBiMat, "gui@example.test"));

        Assert.Equal(1, await job.ChayAsync(CancellationToken.None));
        var lanDau = await moiTruong.DocAsync(ma);
        Assert.Equal("LOI", lanDau.TrangThaiGui);
        Assert.Equal(1, lanDau.SoLanThu);
        Assert.Contains(moiTruong.NhatKy.Dong, d => d.Muc == LogLevel.Warning && d.NoiDung.Contains("InvalidOperationException"));
        Assert.DoesNotContain(moiTruong.NhatKy.Dong, d => d.NoiDung.Contains($"mã {maTrangThai}"));
        Assert.DoesNotContain(moiTruong.NhatKy.Dong, d => d.NoiDung.Contains(khoaBiMat));

        moiTruong.DongHo.UtcNow = MocDau.AddSeconds(30);
        Assert.Equal(0, await job.ChayAsync(CancellationToken.None));
        Assert.Equal(1, xuLy.SoLanGoi);

        moiTruong.DongHo.UtcNow = MocDau.AddMinutes(1);
        Assert.Equal(1, await job.ChayAsync(CancellationToken.None));
        var thuLai = await moiTruong.DocAsync(ma);
        Assert.Equal("DA_GUI", thuLai.TrangThaiGui);
        Assert.Equal(2, thuLai.SoLanThu);
        Assert.Equal(2, xuLy.SoLanGoi);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UC17_J7_TienTrinhDungGiuaLucGui_DongOLaiDangGuiRoiPhucHoiVaGuiLai(bool daGuiTruocKhiDung)
    {
        await using var moiTruong = await MoiTruong.TaoAsync();
        var ma = await moiTruong.ChenEmailAsync("CHO_GUI", 0, null);
        using var nguonHuy = new CancellationTokenSource();
        var boDung = new EmailDungTienTrinh(nguonHuy, daGuiTruocKhiDung);
        var jobBiDung = moiTruong.TaoJobVoi(boDung);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => jobBiDung.ChayAsync(nguonHuy.Token));

        var dongBoDo = await moiTruong.DocAsync(ma);
        Assert.Equal("DANG_GUI", dongBoDo.TrangThaiGui);
        Assert.Equal(1, dongBoDo.SoLanThu);
        Assert.Equal(daGuiTruocKhiDung ? 1 : 0, boDung.SoLanGuiThat);

        moiTruong.DongHo.UtcNow = MocDau.AddMinutes(6);
        Assert.Equal(1, await moiTruong.Job.ChayAsync(CancellationToken.None));

        var dongPhucHoi = await moiTruong.DocAsync(ma);
        Assert.Equal("DA_GUI", dongPhucHoi.TrangThaiGui);
        Assert.Equal(2, dongPhucHoi.SoLanThu);
        Assert.Single(moiTruong.Email.DsGoi);
        Assert.Equal(daGuiTruocKhiDung ? 2 : 1, boDung.SoLanGuiThat + moiTruong.Email.DsGoi.Count);
        Assert.Contains(
            moiTruong.NhatKy.Dong,
            d => d.Muc == LogLevel.Warning
                && d.NoiDung.Contains("Đã phục hồi")
                && d.NoiDung.Contains("có thể có email gửi lặp"));
    }

    [CanKetNoiTestFact]
    public async Task B14_EmailEnDaLuu_DoiTuyChonVaRetry_VanGiuTieuDeVaNoiDungEn()
    {
        await using var moiTruong = await MoiTruong.TaoAsync();
        moiTruong.Email.NemLoi = true;
        var ma = await moiTruong.ChenEmailMauVoiTieuDeAsync(
            MaLoaiThongBao.DuyetHoacTuChoi,
            "<p>Loan request YC-RETRY was approved.</p>",
            "en",
            "Loan request decision");

        Assert.Equal(1, await moiTruong.Job.ChayAsync(CancellationToken.None));
        Assert.Equal("LOI", (await moiTruong.DocAsync(ma)).TrangThaiGui);

        await moiTruong.DatTuyChonNgonNguSvAsync("vi");
        moiTruong.Email.NemLoi = false;
        moiTruong.DongHo.UtcNow = MocDau.AddMinutes(1);
        Assert.Equal(1, await moiTruong.Job.ChayAsync(CancellationToken.None));

        Assert.Equal("DA_GUI", (await moiTruong.DocAsync(ma)).TrangThaiGui);
        Assert.Equal(2, moiTruong.Email.DsGoi.Count);
        Assert.All(moiTruong.Email.DsGoi, g =>
        {
            Assert.Equal("Loan request decision", g.TieuDe);
            Assert.Equal("<p>Loan request YC-RETRY was approved.</p>", g.NoiDung);
        });
    }

    [CanKetNoiTestFact]
    public async Task B14_HangEmailCuKhongCoTieuDe_DungTieuDeViHoacDuPhongEquiLend()
    {
        await using var moiTruong = await MoiTruong.TaoAsync();
        var maCoMau = await moiTruong.ChenEmailAsync("CHO_GUI", 0, null);
        var maKhongMau = await moiTruong.ChenEmailMauAsync("NHAC_NHO_NV", "<p>Nhắc nhở thủ công</p>");

        Assert.Equal(2, await moiTruong.Job.ChayAsync(CancellationToken.None));

        Assert.Equal("DA_GUI", (await moiTruong.DocAsync(maCoMau)).TrangThaiGui);
        Assert.Equal("DA_GUI", (await moiTruong.DocAsync(maKhongMau)).TrangThaiGui);
        Assert.Contains(moiTruong.Email.DsGoi, g => g.TieuDe == "Kết quả xử lý yêu cầu mượn");
        Assert.Contains(moiTruong.Email.DsGoi, g => g.TieuDe == "Thông báo từ EquiLend" && g.NoiDung == "<p>Nhắc nhở thủ công</p>");
    }

    [CoEmailThatFact]
    public async Task UC17_J7_EmailThat_GuiDenHopThuThuVaDanhDauDaGui()
    {
        var cauHinh = CauHinhEmailThat.Doc()!;
        await using var moiTruong = await MoiTruong.TaoAsync();
        await moiTruong.DatEmailSvAsync(cauHinh.NguoiNhan);
        var noiDung = MauThongBao.TaoNoiDungEmailHtml(
            MaLoaiThongBao.ViPhamPhiPhat,
            new DuLieuViPhamPhiPhat("BB-D20K-001", 250_000));
        var ma = await moiTruong.ChenEmailMauAsync(MaLoaiThongBao.ViPhamPhiPhat, noiDung);
        using var httpClient = new HttpClient();
        var job = moiTruong.TaoJobVoi(new HttpEmailSender(httpClient, cauHinh.ApiKey, cauHinh.NguoiGui));

        Assert.Equal(1, await job.ChayAsync(CancellationToken.None));

        var dong = await moiTruong.DocAsync(ma);
        Assert.Equal("DA_GUI", dong.TrangThaiGui);
        Assert.Equal(1, dong.SoLanThu);
    }

    [CoEmailThatFact]
    public async Task UC17_J7_EmailThat_KhoaApiSai_ChuyenLoiVaKhongLoKhoa()
    {
        var cauHinh = CauHinhEmailThat.Doc()!;
        const string khoaSai = "khoa-sai-kiem-thu-d20k";
        await using var moiTruong = await MoiTruong.TaoAsync();
        await moiTruong.DatEmailSvAsync(cauHinh.NguoiNhan);
        var ma = await moiTruong.ChenEmailAsync("CHO_GUI", 0, null);
        using var httpClient = new HttpClient();
        var job = moiTruong.TaoJobVoi(new HttpEmailSender(httpClient, khoaSai, cauHinh.NguoiGui));

        Assert.Equal(1, await job.ChayAsync(CancellationToken.None));

        var dong = await moiTruong.DocAsync(ma);
        Assert.Equal("LOI", dong.TrangThaiGui);
        Assert.Equal(1, dong.SoLanThu);
        Assert.Contains(moiTruong.NhatKy.Dong, d => d.Muc == LogLevel.Warning && d.NoiDung.Contains("InvalidOperationException"));
        Assert.DoesNotContain(moiTruong.NhatKy.Dong, d => d.NoiDung.Contains("mã 401"));
        Assert.DoesNotContain(moiTruong.NhatKy.Dong, d => d.NoiDung.Contains(khoaSai));
    }

    private sealed class XuLyHttpGia(params HttpStatusCode[] cacMa) : HttpMessageHandler
    {
        private readonly Queue<HttpStatusCode> _hangDoi = new(cacMa);

        public int SoLanGoi { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            SoLanGoi++;
            var ma = _hangDoi.Count > 1 ? _hangDoi.Dequeue() : _hangDoi.Peek();

            return Task.FromResult(new HttpResponseMessage(ma));
        }
    }

    private sealed class EmailDungTienTrinh(CancellationTokenSource nguonHuy, bool daGuiTruocKhiDung) : IEmailSender
    {
        public int SoLanGuiThat { get; private set; }

        public Task GuiAsync(string nguoiNhan, string tieuDe, string noiDungHtml, CancellationToken ct)
        {
            if (daGuiTruocKhiDung)
            {
                SoLanGuiThat++;
            }

            nguonHuy.Cancel();
            ct.ThrowIfCancellationRequested();

            return Task.CompletedTask;
        }
    }

    private sealed class DongHoDieuKhien : IClock
    {
        public DateTimeOffset UtcNow { get; set; }
    }

    private sealed class EmailGia : IEmailSender
    {
        private readonly object _khoa = new();
        private readonly List<(string NguoiNhan, string TieuDe, string NoiDung)> _dsGoi = [];

        public bool NemLoi { get; set; }

        public TimeSpan DoTre { get; set; }

        public IReadOnlyList<(string NguoiNhan, string TieuDe, string NoiDung)> DsGoi
        {
            get
            {
                lock (_khoa)
                {
                    return _dsGoi.ToList();
                }
            }
        }

        public async Task GuiAsync(string nguoiNhan, string tieuDe, string noiDungHtml, CancellationToken ct)
        {
            lock (_khoa)
            {
                _dsGoi.Add((nguoiNhan, tieuDe, noiDungHtml));
            }

            if (DoTre > TimeSpan.Zero)
            {
                await Task.Delay(DoTre, ct);
            }

            if (NemLoi)
            {
                throw new InvalidOperationException("Lỗi email giả lập.");
            }
        }
    }

    private sealed class SinhVienEmailReaderDieuKhien : ISinhVienEmailReader
    {
        private int _soLanGoi;

        public int SoLanGoiNemLoi { get; set; }

        public Task<string?> LayEmailAsync(string maSv, CancellationToken ct)
        {
            _soLanGoi++;
            if (_soLanGoi <= SoLanGoiNemLoi)
            {
                throw new InvalidOperationException("Lỗi đọc địa chỉ email giả lập.");
            }

            return Task.FromResult<string?>(EmailSv);
        }
    }

    private sealed class NhatKyThuThap : ILogger<GuiEmailJob>
    {
        private readonly object _khoa = new();
        private readonly List<(LogLevel Muc, string NoiDung)> _dong = [];

        public IReadOnlyList<(LogLevel Muc, string NoiDung)> Dong
        {
            get
            {
                lock (_khoa)
                {
                    return _dong.ToList();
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
            lock (_khoa)
            {
                _dong.Add((logLevel, formatter(state, exception)));
            }
        }
    }

    private sealed class MoiTruong : IAsyncDisposable
    {
        private readonly ServiceProvider _dichVu;
        private readonly List<Guid> _dsNhanVien = [];

        private MoiTruong(ServiceProvider dichVu, DongHoDieuKhien dongHo, EmailGia email, NhatKyThuThap nhatKy)
        {
            _dichVu = dichVu;
            DongHo = dongHo;
            Email = email;
            NhatKy = nhatKy;
            Job = new GuiEmailJob(dichVu.GetRequiredService<IServiceScopeFactory>(), email, dongHo, nhatKy);
        }

        public DongHoDieuKhien DongHo { get; }

        public EmailGia Email { get; }

        public NhatKyThuThap NhatKy { get; }

        public GuiEmailJob Job { get; }

        public string MaSv { get; private set; } = string.Empty;

        public static async Task<MoiTruong> TaoAsync(Action<IServiceCollection>? cauHinhDichVu = null)
        {
            var dongHo = new DongHoDieuKhien { UtcNow = MocDau };
            var email = new EmailGia();
            var dichVu = new ServiceCollection()
                .AddLogging()
                .AddInfrastructure(KetNoiKiemThu.LayChuoiKetNoi());
            dichVu.AddSingleton<IClock>(dongHo);
            dichVu.AddSingleton<IEmailSender>(email);
            dichVu.AddScoped<ISinhVienEmailReader, SinhVienEmailReader>();
            dichVu.AddScoped<INhanVienEmailReader, NhanVienEmailReader>();

            cauHinhDichVu?.Invoke(dichVu);

            var moiTruong = new MoiTruong(dichVu.BuildServiceProvider(), dongHo, email, new NhatKyThuThap());
            await moiTruong.CoLapEmailTonDongAsync();
            await moiTruong.TaoSinhVienAsync();

            return moiTruong;
        }

        public GuiEmailJob TaoJobVoi(IEmailSender boGui) =>
            new(_dichVu.GetRequiredService<IServiceScopeFactory>(), boGui, DongHo, NhatKy);

        public async Task<Guid> ChenEmailBatThuongAsync(
            string trangThai,
            int soLanThu,
            DateTimeOffset? lanThuCuoi,
            DateTimeOffset thoiDiemGui)
        {
            var ma = Guid.CreateVersion7();
            await ThucThiAsync($"""
                INSERT INTO thong_bao.thong_bao
                    (ma_thong_bao, loai_thong_bao, noi_dung, kenh_gui, thoi_diem_gui, ma_sv_nhan,
                     trang_thai_gui, so_lan_thu, lan_thu_cuoi)
                VALUES
                    ({ma}, 'DUYET_HOAC_TU_CHOI', {NoiDungEmail}, 'EMAIL', {thoiDiemGui}, {MaSv},
                     {trangThai}, {soLanThu}, {lanThuCuoi})
                """);

            return ma;
        }

        public async Task<Guid> ChenEmailAsync(string trangThai, int soLanThu, DateTimeOffset? lanThuCuoi, Guid? maNv = null)
        {
            var ma = Guid.CreateVersion7();
            var maSvNhan = maNv is null ? MaSv : null;
            await ThucThiAsync($"""
                INSERT INTO thong_bao.thong_bao
                    (ma_thong_bao, loai_thong_bao, noi_dung, kenh_gui, thoi_diem_gui, ma_sv_nhan, ma_nv_nhan,
                     trang_thai_gui, so_lan_thu, lan_thu_cuoi)
                VALUES
                    ({ma}, 'DUYET_HOAC_TU_CHOI', {NoiDungEmail}, 'EMAIL', {MocDau}, {maSvNhan}, {maNv},
                     {trangThai}, {soLanThu}, {lanThuCuoi})
                """);

            return ma;
        }

        public Task ChenNhieuAsync(int soDong) =>
            ThucThiAsync($"""
                INSERT INTO thong_bao.thong_bao
                    (ma_thong_bao, loai_thong_bao, noi_dung, kenh_gui, thoi_diem_gui, ma_sv_nhan, trang_thai_gui, so_lan_thu)
                SELECT gen_random_uuid(), 'DUYET_HOAC_TU_CHOI', {NoiDungEmail}, 'EMAIL',
                       {MocDau} + n * interval '1 second', {MaSv}, 'CHO_GUI', 0
                FROM generate_series(1, {soDong}) AS n
                """);

        public Task DatEmailSvAsync(string email) =>
            ThucThiAsync($"UPDATE sinh_vien.sinh_vien SET email = {email} WHERE ma_sv = {MaSv}");

        public Task DatTuyChonNgonNguSvAsync(string ngonNgu) =>
            ThucThiAsync($"""
                INSERT INTO thong_bao.tuy_chon_ngon_ngu (id, ma_sv, ngon_ngu)
                VALUES ({Guid.CreateVersion7()}, {MaSv}, {ngonNgu})
                ON CONFLICT (ma_sv) DO UPDATE SET ngon_ngu = EXCLUDED.ngon_ngu
                """);

        public async Task<Guid> ChenEmailMauVoiTieuDeAsync(
            string loaiThongBao,
            string noiDung,
            string ngonNguEmail,
            string tieuDeEmail)
        {
            var ma = Guid.CreateVersion7();
            await ThucThiAsync($"""
                INSERT INTO thong_bao.thong_bao
                    (ma_thong_bao, loai_thong_bao, noi_dung, kenh_gui, thoi_diem_gui, ma_sv_nhan,
                     trang_thai_gui, so_lan_thu, ngon_ngu_email, tieu_de_email)
                VALUES
                    ({ma}, {loaiThongBao}, {noiDung}, 'EMAIL', {MocDau}, {MaSv},
                     'CHO_GUI', 0, {ngonNguEmail}, {tieuDeEmail})
                """);

            return ma;
        }

        public async Task<Guid> ChenEmailMauAsync(string loaiThongBao, string noiDung)
        {
            var ma = Guid.CreateVersion7();
            await ThucThiAsync($"""
                INSERT INTO thong_bao.thong_bao
                    (ma_thong_bao, loai_thong_bao, noi_dung, kenh_gui, thoi_diem_gui, ma_sv_nhan,
                     trang_thai_gui, so_lan_thu)
                VALUES
                    ({ma}, {loaiThongBao}, {noiDung}, 'EMAIL', {MocDau}, {MaSv}, 'CHO_GUI', 0)
                """);

            return ma;
        }

        public async Task<DongTrangThaiEmail> DocAsync(Guid ma)
        {
            await using var phamVi = _dichVu.CreateAsyncScope();
            var db = phamVi.ServiceProvider.GetRequiredService<DbContext>();

            return await db.Database.SqlQuery<DongTrangThaiEmail>($"""
                    SELECT trang_thai_gui AS "TrangThaiGui", so_lan_thu AS "SoLanThu"
                    FROM thong_bao.thong_bao
                    WHERE ma_thong_bao = {ma}
                    """)
                .SingleAsync();
        }

        public async Task<int> DemAsync(string trangThai)
        {
            await using var phamVi = _dichVu.CreateAsyncScope();
            var db = phamVi.ServiceProvider.GetRequiredService<DbContext>();

            return await db.Database.SqlQuery<int>($"""
                    SELECT count(*)::int AS "Value"
                    FROM thong_bao.thong_bao
                    WHERE ma_sv_nhan = {MaSv} AND kenh_gui = 'EMAIL' AND trang_thai_gui = {trangThai}
                    """)
                .SingleAsync();
        }

        public async Task<Guid> TaoNhanVienKhongEmailAsync()
        {
            var ma = Guid.CreateVersion7();
            var tenDangNhap = $"d10k-{ma:N}";
            await ThucThiAsync($"""
                INSERT INTO tai_khoan.nguoi_dung_he_thong (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten, email)
                VALUES ({ma}, {tenDangNhap}, 'khong-dung', 'NV kiem thu D10-K', NULL)
                """);
            await ThucThiAsync($"""
                INSERT INTO tai_khoan.nhan_vien_quan_ly (ma_nguoi_dung, ma_nv)
                VALUES ({ma}, {tenDangNhap})
                """);
            _dsNhanVien.Add(ma);

            return ma;
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                foreach (var maNv in _dsNhanVien)
                {
                    await ThucThiAsync($"DELETE FROM thong_bao.thong_bao WHERE ma_nv_nhan = {maNv}");
                    await ThucThiAsync($"DELETE FROM tai_khoan.nhan_vien_quan_ly WHERE ma_nguoi_dung = {maNv}");
                    await ThucThiAsync($"DELETE FROM tai_khoan.nguoi_dung_he_thong WHERE ma_nguoi_dung = {maNv}");
                }

                await ThucThiAsync($"DELETE FROM thong_bao.thong_bao WHERE ma_sv_nhan = {MaSv}");
                await ThucThiAsync($"DELETE FROM sinh_vien.sinh_vien WHERE ma_sv = {MaSv}");
            }
            finally
            {
                await _dichVu.DisposeAsync();
            }
        }

        private Task CoLapEmailTonDongAsync() =>
            ThucThiAsync($"""
                UPDATE thong_bao.thong_bao
                SET trang_thai_gui = 'DA_GUI'
                WHERE kenh_gui = 'EMAIL' AND trang_thai_gui IN ('CHO_GUI', 'LOI', 'DANG_GUI')
                """);

        private async Task TaoSinhVienAsync()
        {
            MaSv = $"D10K-SV-{Guid.NewGuid():N}";
            await ThucThiAsync($"""
                INSERT INTO sinh_vien.sinh_vien (ma_sv, ho_ten, email, ma_nhom, han_the, trang_thai_hoc, hoc_ky)
                VALUES ({MaSv}, 'SV kiem thu D10-K', {EmailSv}, 'DAI_HOC', DATE '2030-01-01', 'DANG_HOC', 'HK1')
                """);
        }

        private async Task ThucThiAsync(FormattableString cauLenh)
        {
            await using var phamVi = _dichVu.CreateAsyncScope();
            var db = phamVi.ServiceProvider.GetRequiredService<DbContext>();
            await db.Database.ExecuteSqlInterpolatedAsync(cauLenh);
        }
    }
}

