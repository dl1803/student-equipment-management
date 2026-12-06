using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.IntegrationTests.Anh;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.MuonTra.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Infrastructure;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.Modules.ThongBao.Infrastructure;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD18V;
using DongHoDoi = QuanLyMuonTra.IntegrationTests.MuonTra.JobMuonTraTestSupport.DongHoDoi;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class HetHanGiuChoHoanTacTests
{
    private const string Chon = "SELECT 1;";
    private static readonly CancellationToken Ct = CancellationToken.None;

    private sealed class CongTacLoi
    {
        public bool Bat { get; set; } = true;
    }

    private sealed class BoNhanNemLoiSauViPham(string maYeuCauLoi, CongTacLoi congTac) : IXuLySuKien<GiuChoHetHanEvent>
    {
        public Task XuLyAsync(GiuChoHetHanEvent suKien, CancellationToken ct) =>
            congTac.Bat && suKien.MaYeuCau == maYeuCauLoi
                ? Task.FromException(new InvalidOperationException("Lỗi cố ý sau khi ghi vi phạm không đến nhận."))
                : Task.CompletedTask;
    }

    private sealed class CapLuotRoiNem(IFifoService thuc, Guid maLoaiLoi, CongTacLoi congTac) : IFifoService
    {
        public async Task<DangKyChoDto?> CapLuotChoAsync(Guid maPhong, Guid maLoai, CancellationToken ct)
        {
            var ketQua = await thuc.CapLuotChoAsync(maPhong, maLoai, ct);
            if (congTac.Bat && maLoai == maLoaiLoi)
            {
                throw new InvalidOperationException("Lỗi cố ý sau khi cấp lượt chờ.");
            }

            return ketQua;
        }
    }

    private static Task<MoiTruongTichHopMuonTra> TaoMoiTruongAsync(DongHoDoi dongHo, Action<IServiceCollection> tuyChinh) =>
        MoiTruongTichHopMuonTra.TaoAsync(Nv, dongHo.UtcNow, true, dichVu =>
        {
            dichVu.AddSingleton<IClock>(dongHo);
            dichVu.AddSingleton<ICurrentUser>(new NguoiDungGia(null));
            tuyChinh(dichVu);
        });

    private static HetHanGiuChoJob LayJob(MoiTruongTichHopMuonTra moi) =>
        moi.Lay<IEnumerable<IJob>>().OfType<HetHanGiuChoJob>().Single();

    private static Task<int> DemNhatKyGhiViPhamAsync(DbContext db) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE thao_tac = 'GHI_VI_PHAM_KHONG_DEN_NHAN'
            """).SingleAsync();

    [CanKetNoiTestFact]
    public async Task UC17_J4_LoiSauKhiGhiViPham_HoanTacNguonViPhamNhatKyVaChayLaiChiMotViPham()
    {
        var dongHo = new DongHoDoi(BayGio);
        var congTac = new CongTacLoi();
        await using var moi = await TaoMoiTruongAsync(
            dongHo,
            dichVu => dichVu.AddScoped<IXuLySuKien<GiuChoHetHanEvent>>(_ => new BoNhanNemLoiSauViPham(YcI1, congTac)));
        await moi.NapDuLieuAsync(TenTep, Chon);
        var job = LayJob(moi);
        var nhatKyTruoc = await DemNhatKyGhiViPhamAsync(moi.Db);

        var lanMot = await job.ChayAsync(Ct);

        Assert.True(lanMot >= 7);
        Assert.Equal("DA_DUYET", await TrangThaiYeuCauAsync(moi.Db, YcI1));
        Assert.Equal(0, await DemViPhamNguonAsync(moi.Db, YcI1));
        var dkI1 = await DocDangKyAsync(moi.Db, DkI1);
        Assert.Equal("DANG_CHO", dkI1.TrangThai);
        Assert.Equal(1, dkI1.SoThuTuCho);
        Assert.Null(dkI1.HanGiuCho);
        Assert.Equal(0, await DemThongBaoGiuChoAsync(moi.Db, DkI1));
        Assert.Equal("HET_HAN", await TrangThaiYeuCauAsync(moi.Db, YcA));
        Assert.Equal(7, await DemViPhamSvAsync(moi.Db));
        Assert.Equal(12, await DemThongBaoGiuChoTatCaAsync(moi.Db));
        Assert.Equal(nhatKyTruoc + 7, await DemNhatKyGhiViPhamAsync(moi.Db));

        congTac.Bat = false;
        var lanHai = await job.ChayAsync(Ct);

        Assert.True(lanHai >= 1);
        Assert.Equal("HET_HAN", await TrangThaiYeuCauAsync(moi.Db, YcI1));
        Assert.Equal(1, await DemViPhamNguonAsync(moi.Db, YcI1));
        Assert.Equal("DA_THONG_BAO", (await DocDangKyAsync(moi.Db, DkI1)).TrangThai);
        Assert.Equal(2, await DemThongBaoGiuChoAsync(moi.Db, DkI1));
        Assert.Equal(8, await DemViPhamSvAsync(moi.Db));
        Assert.Equal(14, await DemThongBaoGiuChoTatCaAsync(moi.Db));
        Assert.Equal(nhatKyTruoc + 8, await DemNhatKyGhiViPhamAsync(moi.Db));
    }

    [CanKetNoiTestFact]
    public async Task UC10_J4_LoiSauKhiCapLuot_HoanTacNguoiKeSoThuTuThongBaoViPhamVaNhatKy()
    {
        var dongHo = new DongHoDoi(BayGio);
        var congTac = new CongTacLoi();
        await using var moi = await TaoMoiTruongAsync(
            dongHo,
            dichVu => dichVu.AddScoped<IFifoService>(
                sp => new CapLuotRoiNem(ActivatorUtilities.CreateInstance<FifoService>(sp), LoaiG, congTac)));
        await moi.NapDuLieuAsync(TenTep, Chon);
        var job = LayJob(moi);
        var nhatKyTruoc = await DemNhatKyGhiViPhamAsync(moi.Db);

        var lanMot = await job.ChayAsync(Ct);

        Assert.True(lanMot >= 7);
        var dkG1 = await DocDangKyAsync(moi.Db, DkG1);
        Assert.Equal("DA_THONG_BAO", dkG1.TrangThai);
        Assert.Equal(HanGiuCho, dkG1.HanGiuCho);
        Assert.Equal(0, await DemViPhamNguonAsync(moi.Db, DkG1));
        var dkG2 = await DocDangKyAsync(moi.Db, DkG2);
        Assert.Equal("DANG_CHO", dkG2.TrangThai);
        Assert.Equal(1, dkG2.SoThuTuCho);
        Assert.Null(dkG2.HanGiuCho);
        Assert.Equal(0, await DemThongBaoGiuChoAsync(moi.Db, DkG2));
        Assert.Equal(7, await DemViPhamSvAsync(moi.Db));
        Assert.Equal(12, await DemThongBaoGiuChoTatCaAsync(moi.Db));
        Assert.Equal(nhatKyTruoc + 7, await DemNhatKyGhiViPhamAsync(moi.Db));

        congTac.Bat = false;
        var lanHai = await job.ChayAsync(Ct);

        Assert.True(lanHai >= 1);
        Assert.Equal("HET_HAN", (await DocDangKyAsync(moi.Db, DkG1)).TrangThai);
        Assert.Equal(1, await DemViPhamNguonAsync(moi.Db, DkG1));
        Assert.Equal("DA_THONG_BAO", (await DocDangKyAsync(moi.Db, DkG2)).TrangThai);
        Assert.Equal(2, await DemThongBaoGiuChoAsync(moi.Db, DkG2));
        Assert.Equal(8, await DemViPhamSvAsync(moi.Db));
        Assert.Equal(14, await DemThongBaoGiuChoTatCaAsync(moi.Db));
        Assert.Equal(nhatKyTruoc + 8, await DemNhatKyGhiViPhamAsync(moi.Db));
    }

    [CanKetNoiTestFact]
    public async Task UC10_J4_OutboxLoiKhiGhiThongBaoNguoiKe_HoanTacNguonNguoiKeViPhamVaNhatKy()
    {
        var dongHo = new DongHoDoi(BayGio);
        await using var moi = await TaoMoiTruongAsync(
            dongHo,
            dichVu => dichVu.AddScoped<IThongBaoOutbox>(
                sp => new JobMuonTraTestSupport.OutboxLoiMotDoiTuong(
                    ActivatorUtilities.CreateInstance<ThongBaoOutbox>(sp),
                    DkH2)));
        await moi.NapDuLieuAsync(TenTep, Chon);
        var nhatKyTruoc = await DemNhatKyGhiViPhamAsync(moi.Db);

        var soXuLy = await LayJob(moi).ChayAsync(Ct);

        Assert.True(soXuLy >= 7);
        var dkH1 = await DocDangKyAsync(moi.Db, DkH1);
        Assert.Equal("DA_THONG_BAO", dkH1.TrangThai);
        Assert.Equal(HanGiuCho, dkH1.HanGiuCho);
        Assert.Equal(0, await DemViPhamNguonAsync(moi.Db, DkH1));
        var dkH2 = await DocDangKyAsync(moi.Db, DkH2);
        Assert.Equal("DANG_CHO", dkH2.TrangThai);
        Assert.Equal(1, dkH2.SoThuTuCho);
        Assert.Null(dkH2.HanGiuCho);
        Assert.Equal(0, await DemThongBaoGiuChoAsync(moi.Db, DkH2));
        Assert.Equal(7, await DemViPhamSvAsync(moi.Db));
        Assert.Equal(12, await DemThongBaoGiuChoTatCaAsync(moi.Db));
        Assert.Equal(nhatKyTruoc + 7, await DemNhatKyGhiViPhamAsync(moi.Db));
    }
}
