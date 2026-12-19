using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD18V;
using DongHoDoi = QuanLyMuonTra.IntegrationTests.MuonTra.JobMuonTraTestSupport.DongHoDoi;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class D36VGiuChoQuaHanRoiChuyenLuotTests
{
    private const string Chon = "SELECT 1;";
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static HetHanGiuChoJob LayJob(MoiTruongTichHopMuonTra moi) =>
        moi.Lay<IEnumerable<IJob>>().OfType<HetHanGiuChoJob>().Single();

    private static async Task KiemTraMotViPhamSauJ4Async(MoiTruongTichHopMuonTra moi, string maDangKy, Func<Task> thaoTac)
    {
        var loi = await Record.ExceptionAsync(thaoTac);
        Assert.True(
            loi is null or LoiNghiepVuException { MaLoi: "TRANG_THAI_KHONG_HOP_LE" or "GIU_CHO_HET_HAN" },
            $"Thao tác phải thành công hoặc bị chặn vì giữ chỗ hết hạn, thực tế: {loi}");

        await LayJob(moi).ChayAsync(Ct);

        Assert.Equal("HET_HAN", (await DocDangKyAsync(moi.Db, maDangKy)).TrangThai);
        Assert.Equal(1, await DemViPhamNguonAsync(moi.Db, maDangKy));
    }

    [CanKetNoiTestFact]
    public async Task UC10_BR36_RoiSauHanGiuCho_RoiJ4_DungMotViPhamKhongDenNhan()
    {
        var dongHo = new DongHoDoi(SauHan);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);

        await KiemTraMotViPhamSauJ4Async(
            moi,
            DkF1,
            () => moi.Lay<RoiDangKyChoHandler>().XuLyAsync(SvDkF1, DkF1, Ct));
    }

    [CanKetNoiTestFact]
    public async Task UC10_BR36_ChuyenLuotSauHanGiuCho_RoiJ4_DungMotViPhamKhongDenNhan()
    {
        var dongHo = new DongHoDoi(SauHan);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);

        await KiemTraMotViPhamSauJ4Async(
            moi,
            DkG1,
            () => moi.Lay<ChuyenLuotDanhSachChoHandler>().XuLyAsync(Nv, DkG1, Ct));
    }

    [CanKetNoiTestFact]
    public async Task UC03_BR37_RoiTruocHanGiuCho_VanChuyenDaHuyVaKhongGhiViPham()
    {
        var dongHo = new DongHoDoi(TruocHan);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);

        var ketQua = await moi.Lay<RoiDangKyChoHandler>().XuLyAsync(SvDkF1, DkF1, Ct);
        await LayJob(moi).ChayAsync(Ct);

        Assert.Equal("DA_HUY", ketQua.TrangThai);
        Assert.Equal(0, await DemViPhamNguonAsync(moi.Db, DkF1));
    }

    [CanKetNoiTestFact]
    public async Task UC10_BR36_PhuongAnA_RoiSauHan_Tra409VaGiuDaThongBaoChoJ4()
    {
        var dongHo = new DongHoDoi(SauHan);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => moi.Lay<RoiDangKyChoHandler>().XuLyAsync(SvDkF1, DkF1, Ct));

        Assert.Equal("TRANG_THAI_KHONG_HOP_LE", loi.MaLoi);
        Assert.Equal("DA_THONG_BAO", (await DocDangKyAsync(moi.Db, DkF1)).TrangThai);
        Assert.Equal(0, await DemViPhamNguonAsync(moi.Db, DkF1));
    }

    [CanKetNoiTestFact]
    public async Task UC10_BR36_PhuongAnA_ChuyenLuotSauHan_Tra409VaGiuDaThongBaoChoJ4()
    {
        var dongHo = new DongHoDoi(SauHan);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => moi.Lay<ChuyenLuotDanhSachChoHandler>().XuLyAsync(Nv, DkG1, Ct));

        Assert.Equal("TRANG_THAI_KHONG_HOP_LE", loi.MaLoi);
        Assert.Equal("DA_THONG_BAO", (await DocDangKyAsync(moi.Db, DkG1)).TrangThai);
        Assert.Equal(0, await DemViPhamNguonAsync(moi.Db, DkG1));
    }
}
