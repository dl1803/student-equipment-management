using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.IntegrationTests.Anh;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.QuyDinh.Contracts;
using QuanLyMuonTra.SharedKernel;
using QuanLyMuonTra.SharedKernel.Contracts;
using DongHoDoi = QuanLyMuonTra.IntegrationTests.MuonTra.JobMuonTraTestSupport.DongHoDoi;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

internal static class DuLieuD32V
{
    public const string TenTep = "D32-V-du-lieu-thu.sql";
    public const string Chon = "SELECT 1;";
    public const string YcC1 = "YC-261213-932001";
    public const string DkA1 = "DK-261213-932001";
    public const string DkA2 = "DK-261213-932002";
    public const string DkA3 = "DK-261213-932003";
    public const string DkB1 = "DK-261213-932011";
    public const string DkB2 = "DK-261213-932012";
    public const string DkC2 = "DK-261213-932021";
    public const string DkC3 = "DK-261213-932022";
    public const string DkD1 = "DK-261213-932031";
    public const string DkD2 = "DK-261213-932032";

    public static readonly Guid Nv = Guid.Parse("019c0000-0000-7000-8000-0d320a000001");
    public static readonly Guid P1 = Guid.Parse("019c0000-0000-7000-8000-0d320b000001");
    public static readonly Guid P2 = Guid.Parse("019c0000-0000-7000-8000-0d320b000002");
    public static readonly Guid L1 = Guid.Parse("019c0000-0000-7000-8000-0d320c000001");
    public static readonly Guid L2 = Guid.Parse("019c0000-0000-7000-8000-0d320c000002");

    public static readonly DateTimeOffset BayGio = new(2026, 12, 13, 5, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset HanB1 = new(2026, 12, 13, 5, 15, 0, TimeSpan.Zero);

    public static Task<MoiTruongTichHopMuonTra> TaoMoiTruongAsync(DongHoDoi dongHo) =>
        MoiTruongTichHopMuonTra.TaoAsync(Nv, dongHo.UtcNow, true, dichVu =>
        {
            dichVu.AddSingleton<IClock>(dongHo);
            dichVu.AddSingleton<ICurrentUser>(new NguoiDungGia(null));
        });

    public static Task<DongDangKyKiemTra> DocDangKyAsync(DbContext db, string maDangKy) =>
        db.Database.SqlQuery<DongDangKyKiemTra>($"""
            SELECT trang_thai AS "TrangThai", so_thu_tu_cho AS "SoThuTuCho", han_giu_cho AS "HanGiuCho"
            FROM muon_tra.dang_ky_cho
            WHERE ma_dang_ky = {maDangKy}
            """).SingleAsync();

    public static Task<string> TrangThaiYeuCauAsync(DbContext db, string maYeuCau) =>
        db.Database.SqlQuery<string>($"""
            SELECT trang_thai AS "Value" FROM muon_tra.phieu_yeu_cau_muon WHERE ma_yeu_cau = {maYeuCau}
            """).SingleAsync();

    public static Task<int> DemViPhamNguonAsync(DbContext db, string maNguon) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM vi_pham.vi_pham
            WHERE loai_vi_pham = 'KHONG_DEN_NHAN' AND (ma_yeu_cau = {maNguon} OR ma_dang_ky = {maNguon})
            """).SingleAsync();

    public static Task<int> DemViPhamSvAsync(DbContext db) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM vi_pham.vi_pham WHERE ma_sv LIKE 'D32V-SV-%'
            """).SingleAsync();

    public static Task<int> DemThongBaoGiuChoAsync(DbContext db, string maDangKy)
    {
        var khoa = $"GIU_CHO:{maDangKy}";

        return db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao WHERE khoa_trung_lap = {khoa}
            """).SingleAsync();
    }

    public static Task<int> DemThongBaoGiuChoTatCaAsync(DbContext db) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao
            WHERE khoa_trung_lap LIKE 'GIU_CHO:DK-261213-932%'
            """).SingleAsync();
}

public sealed class D32VHaiPhongHaiLoaiTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static HetHanGiuChoJob LayJob(MoiTruongTichHopMuonTra moi) =>
        moi.Lay<IEnumerable<IJob>>().OfType<HetHanGiuChoJob>().Single();

    [CanKetNoiTestFact]
    public async Task UC10_J4_HaiPhongHaiLoai_MoiNguonHetHanChiCapLuotDungHangVaDanhSoLaiDungHang()
    {
        var dongHo = new DongHoDoi(DuLieuD32V.BayGio);
        await using var moi = await DuLieuD32V.TaoMoiTruongAsync(dongHo);
        await moi.NapDuLieuAsync(DuLieuD32V.TenTep, DuLieuD32V.Chon);
        var thamSo = await moi.Lay<IQuyDinhReader>().LayThamSoAsync(Ct);
        var hanMoi = DuLieuD32V.BayGio.AddMinutes(thamSo.ThoiGianGiuChoPhut);

        var soXuLy = await LayJob(moi).ChayAsync(Ct);

        Assert.True(soXuLy >= 2);

        var a1 = await DuLieuD32V.DocDangKyAsync(moi.Db, DuLieuD32V.DkA1);
        var a2 = await DuLieuD32V.DocDangKyAsync(moi.Db, DuLieuD32V.DkA2);
        var a3 = await DuLieuD32V.DocDangKyAsync(moi.Db, DuLieuD32V.DkA3);
        Assert.Equal("HET_HAN", a1.TrangThai);
        Assert.Equal("DA_THONG_BAO", a2.TrangThai);
        Assert.Equal(hanMoi, a2.HanGiuCho);
        Assert.Null(a2.SoThuTuCho);
        Assert.Equal("DANG_CHO", a3.TrangThai);
        Assert.Equal(1, a3.SoThuTuCho);

        var b1 = await DuLieuD32V.DocDangKyAsync(moi.Db, DuLieuD32V.DkB1);
        var b2 = await DuLieuD32V.DocDangKyAsync(moi.Db, DuLieuD32V.DkB2);
        Assert.Equal("DA_THONG_BAO", b1.TrangThai);
        Assert.Equal(DuLieuD32V.HanB1, b1.HanGiuCho);
        Assert.Equal("DANG_CHO", b2.TrangThai);
        Assert.Equal(1, b2.SoThuTuCho);

        Assert.Equal("HET_HAN", await DuLieuD32V.TrangThaiYeuCauAsync(moi.Db, DuLieuD32V.YcC1));
        var c2 = await DuLieuD32V.DocDangKyAsync(moi.Db, DuLieuD32V.DkC2);
        var c3 = await DuLieuD32V.DocDangKyAsync(moi.Db, DuLieuD32V.DkC3);
        Assert.Equal("DA_THONG_BAO", c2.TrangThai);
        Assert.Equal(hanMoi, c2.HanGiuCho);
        Assert.Equal("DANG_CHO", c3.TrangThai);
        Assert.Equal(1, c3.SoThuTuCho);

        var d1 = await DuLieuD32V.DocDangKyAsync(moi.Db, DuLieuD32V.DkD1);
        var d2 = await DuLieuD32V.DocDangKyAsync(moi.Db, DuLieuD32V.DkD2);
        Assert.Equal("DANG_CHO", d1.TrangThai);
        Assert.Equal(1, d1.SoThuTuCho);
        Assert.Equal("DANG_CHO", d2.TrangThai);
        Assert.Equal(2, d2.SoThuTuCho);

        Assert.Equal(1, await DuLieuD32V.DemViPhamNguonAsync(moi.Db, DuLieuD32V.DkA1));
        Assert.Equal(1, await DuLieuD32V.DemViPhamNguonAsync(moi.Db, DuLieuD32V.YcC1));
        Assert.Equal(2, await DuLieuD32V.DemViPhamSvAsync(moi.Db));

        Assert.Equal(2, await DuLieuD32V.DemThongBaoGiuChoAsync(moi.Db, DuLieuD32V.DkA2));
        Assert.Equal(2, await DuLieuD32V.DemThongBaoGiuChoAsync(moi.Db, DuLieuD32V.DkC2));
        Assert.Equal(0, await DuLieuD32V.DemThongBaoGiuChoAsync(moi.Db, DuLieuD32V.DkA3));
        Assert.Equal(0, await DuLieuD32V.DemThongBaoGiuChoAsync(moi.Db, DuLieuD32V.DkB2));
        Assert.Equal(0, await DuLieuD32V.DemThongBaoGiuChoAsync(moi.Db, DuLieuD32V.DkC3));
        Assert.Equal(0, await DuLieuD32V.DemThongBaoGiuChoAsync(moi.Db, DuLieuD32V.DkD1));

        var khaDung = moi.Lay<IAvailabilityService>();
        Assert.Equal(0, await khaDung.TinhKhaDungAsync(DuLieuD32V.P1, DuLieuD32V.L1, Ct));
        Assert.Equal(0, await khaDung.TinhKhaDungAsync(DuLieuD32V.P1, DuLieuD32V.L2, Ct));
        Assert.Equal(0, await khaDung.TinhKhaDungAsync(DuLieuD32V.P2, DuLieuD32V.L1, Ct));
        Assert.Equal(0, await khaDung.TinhKhaDungAsync(DuLieuD32V.P2, DuLieuD32V.L2, Ct));
    }

    [CanKetNoiTestFact]
    public async Task UC17_J4_HaiPhongHaiLoai_ChayLaiKhongNhanDoiViPhamThongBaoVaSoThuTu()
    {
        var dongHo = new DongHoDoi(DuLieuD32V.BayGio);
        await using var moi = await DuLieuD32V.TaoMoiTruongAsync(dongHo);
        await moi.NapDuLieuAsync(DuLieuD32V.TenTep, DuLieuD32V.Chon);
        var job = LayJob(moi);

        await job.ChayAsync(Ct);
        var viPhamSauLanMot = await DuLieuD32V.DemViPhamSvAsync(moi.Db);
        var thongBaoSauLanMot = await DuLieuD32V.DemThongBaoGiuChoTatCaAsync(moi.Db);
        await job.ChayAsync(Ct);

        Assert.Equal(2, viPhamSauLanMot);
        Assert.Equal(4, thongBaoSauLanMot);
        Assert.Equal(viPhamSauLanMot, await DuLieuD32V.DemViPhamSvAsync(moi.Db));
        Assert.Equal(thongBaoSauLanMot, await DuLieuD32V.DemThongBaoGiuChoTatCaAsync(moi.Db));
        Assert.Equal(1, (await DuLieuD32V.DocDangKyAsync(moi.Db, DuLieuD32V.DkA3)).SoThuTuCho);
        Assert.Equal(1, (await DuLieuD32V.DocDangKyAsync(moi.Db, DuLieuD32V.DkC3)).SoThuTuCho);
    }
}
