using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.QuyDinh.Contracts;
using QuanLyMuonTra.SharedKernel;
using QuanLyMuonTra.SharedKernel.Contracts;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD18V;
using DongHoDoi = QuanLyMuonTra.IntegrationTests.MuonTra.JobMuonTraTestSupport.DongHoDoi;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class HetHanGiuChoJobTests
{
    private const string Chon = "SELECT 1;";
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static HetHanGiuChoJob LayJob(MoiTruongTichHopMuonTra moi) =>
        moi.Lay<IEnumerable<IJob>>().OfType<HetHanGiuChoJob>().Single();

    [CanKetNoiTestFact]
    public async Task UC10_J4_YeuCauDaDuyetHetHan_GhiMotViPhamVaCapLuotChoHaiNguoiDauHang()
    {
        var dongHo = new DongHoDoi(BayGio);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);
        var thamSo = await moi.Lay<IQuyDinhReader>().LayThamSoAsync(Ct);

        var soXuLy = await LayJob(moi).ChayAsync(Ct);

        Assert.True(soXuLy >= 8);
        Assert.Equal("HET_HAN", await TrangThaiYeuCauAsync(moi.Db, YcA));
        Assert.Equal(1, await DemViPhamNguonAsync(moi.Db, YcA));
        Assert.Equal(1, await DemNhatKyViPhamHeThongAsync(moi.Db, YcA));

        var dk1 = await DocDangKyAsync(moi.Db, DkA1);
        var dk2 = await DocDangKyAsync(moi.Db, DkA2);
        var dk3 = await DocDangKyAsync(moi.Db, DkA3);
        Assert.Equal("DA_THONG_BAO", dk1.TrangThai);
        Assert.Equal("DA_THONG_BAO", dk2.TrangThai);
        Assert.Equal(BayGio.AddMinutes(thamSo.ThoiGianGiuChoPhut), dk1.HanGiuCho);
        Assert.Equal(BayGio.AddMinutes(thamSo.ThoiGianGiuChoPhut), dk2.HanGiuCho);
        Assert.Null(dk1.SoThuTuCho);
        Assert.Equal("DANG_CHO", dk3.TrangThai);
        Assert.Equal(1, dk3.SoThuTuCho);
        Assert.Equal(0, await moi.Lay<IAvailabilityService>().TinhKhaDungAsync(P1, LoaiX, Ct));
        Assert.Equal(2, await DemThongBaoGiuChoAsync(moi.Db, DkA1));
        Assert.Equal(2, await DemThongBaoGiuChoAsync(moi.Db, DkA2));
        Assert.Equal(0, await DemThongBaoGiuChoAsync(moi.Db, DkA3));
    }

    [CanKetNoiTestFact]
    public async Task UC10_J4_DangKyDaThongBaoHetHan_GhiMotViPhamVaChuyenLuotChoNguoiKe()
    {
        var dongHo = new DongHoDoi(BayGio);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);
        var thamSo = await moi.Lay<IQuyDinhReader>().LayThamSoAsync(Ct);

        await LayJob(moi).ChayAsync(Ct);

        var dk1 = await DocDangKyAsync(moi.Db, DkB1);
        var dk2 = await DocDangKyAsync(moi.Db, DkB2);
        var dk3 = await DocDangKyAsync(moi.Db, DkB3);
        Assert.Equal("HET_HAN", dk1.TrangThai);
        Assert.Equal(1, await DemViPhamNguonAsync(moi.Db, DkB1));
        Assert.Equal(1, await DemNhatKyViPhamHeThongAsync(moi.Db, DkB1));
        Assert.Equal("DA_THONG_BAO", dk2.TrangThai);
        Assert.Equal(BayGio.AddMinutes(thamSo.ThoiGianGiuChoPhut), dk2.HanGiuCho);
        Assert.Equal("DANG_CHO", dk3.TrangThai);
        Assert.Equal(1, dk3.SoThuTuCho);
        Assert.Equal(0, await moi.Lay<IAvailabilityService>().TinhKhaDungAsync(P1, LoaiY, Ct));
        Assert.Equal(2, await DemThongBaoGiuChoAsync(moi.Db, DkB2));
    }

    [CanKetNoiTestFact]
    public async Task UC10_J4_HetHanKhongConAiCho_KhaDungTangVaDungMocHanGiuChoMoiHetHan()
    {
        var dongHo = new DongHoDoi(TruocHan);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);
        var job = LayJob(moi);
        var khaDung = moi.Lay<IAvailabilityService>();
        Assert.Equal(1, await khaDung.TinhKhaDungAsync(P1, LoaiZ, Ct));

        await job.ChayAsync(Ct);

        Assert.Equal("DA_DUYET", await TrangThaiYeuCauAsync(moi.Db, YcC));
        Assert.Equal("DA_THONG_BAO", (await DocDangKyAsync(moi.Db, DkB1)).TrangThai);
        Assert.Equal(0, await DemViPhamSvAsync(moi.Db));
        Assert.Equal(1, await khaDung.TinhKhaDungAsync(P1, LoaiZ, Ct));

        dongHo.UtcNow = HanGiuCho;
        await job.ChayAsync(Ct);

        Assert.Equal("HET_HAN", await TrangThaiYeuCauAsync(moi.Db, YcC));
        Assert.Equal(1, await DemViPhamNguonAsync(moi.Db, YcC));
        Assert.Equal(2, await khaDung.TinhKhaDungAsync(P1, LoaiZ, Ct));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J4_NguonDaNhanDaHuyConHanHoacChoDuyet_KhongBiPhatVaKhongDoiTrangThai()
    {
        var dongHo = new DongHoDoi(BayGio);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);

        await LayJob(moi).ChayAsync(Ct);

        Assert.Equal("DA_NHAN", await TrangThaiYeuCauAsync(moi.Db, YcD1));
        Assert.Equal("DA_DUYET", await TrangThaiYeuCauAsync(moi.Db, YcD2));
        Assert.Equal("CHO_DUYET", await TrangThaiYeuCauAsync(moi.Db, YcD3));
        Assert.Equal("TU_CHOI", await TrangThaiYeuCauAsync(moi.Db, YcD4));
        Assert.Equal("DA_NHAN", (await DocDangKyAsync(moi.Db, DkD1)).TrangThai);
        Assert.Equal("DA_HUY", (await DocDangKyAsync(moi.Db, DkD2)).TrangThai);
        var dangCho = await DocDangKyAsync(moi.Db, DkD3);
        Assert.Equal("DANG_CHO", dangCho.TrangThai);
        Assert.Equal(1, dangCho.SoThuTuCho);
        Assert.Equal("DA_THONG_BAO", (await DocDangKyAsync(moi.Db, DkD4)).TrangThai);
        Assert.Equal("HET_HAN", (await DocDangKyAsync(moi.Db, DkD5)).TrangThai);
        Assert.Equal(0, await DemViPhamTheoMauAsync(moi.Db, "YC-261130-92801%", "DK-261130-92802%"));
        Assert.Equal(0, await DemThongBaoGiuChoAsync(moi.Db, DkD3));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J4_ChayLaiHaiLan_KhongNhanDoiViPhamVaThongBao()
    {
        var dongHo = new DongHoDoi(BayGio);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);
        var job = LayJob(moi);

        var lanMot = await job.ChayAsync(Ct);
        var viPhamSauLanMot = await DemViPhamSvAsync(moi.Db);
        var thongBaoSauLanMot = await DemThongBaoGiuChoTatCaAsync(moi.Db);
        var lanHai = await job.ChayAsync(Ct);

        Assert.True(lanMot >= 8);
        Assert.Equal(8, viPhamSauLanMot);
        Assert.Equal(14, thongBaoSauLanMot);
        Assert.Equal(0, lanHai);
        Assert.Equal(viPhamSauLanMot, await DemViPhamSvAsync(moi.Db));
        Assert.Equal(thongBaoSauLanMot, await DemThongBaoGiuChoTatCaAsync(moi.Db));
        Assert.Equal(1, await DemViPhamNguonAsync(moi.Db, YcA));
        Assert.Equal(1, await DemNhatKyViPhamHeThongAsync(moi.Db, YcA));
    }
}
