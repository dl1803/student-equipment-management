using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using QuanLyMuonTra.SharedKernel.Contracts;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD18V;
using DongHoDoi = QuanLyMuonTra.IntegrationTests.MuonTra.JobMuonTraTestSupport.DongHoDoi;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class D24VDungSchedulerTests
{
    private const string Chon = "SELECT 1;";
    private const string YcChoDuyet = "YC-261130-928013";
    private const string SvChoDuyet = "D18V-SV-C";
    private const string MaGiuChoHetHan = "GIU_CHO_HET_HAN";
    private const string MaTrangThaiKhongHopLe = "TRANG_THAI_KHONG_HOP_LE";
    private static readonly Guid LoaiE = Guid.Parse("019c0000-0000-7000-8000-0d180c000005");
    private static readonly DateTimeOffset TruocNuaDem = new(2026, 11, 30, 16, 59, 59, TimeSpan.Zero);
    private static readonly DateTimeOffset DungNuaDem = new(2026, 11, 30, 17, 0, 0, TimeSpan.Zero);
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static IReadOnlyList<ThietBiGiaoYeuCau> DsGiaoE1() =>
        [new ThietBiGiaoYeuCau(ThietBiE1, "Tình trạng tốt", null)];

    private static T LayJob<T>(MoiTruongTichHopMuonTra moi)
        where T : class, IJob =>
        moi.Lay<IEnumerable<IJob>>().OfType<T>().Single();

    private static Task<string> ChupAnhAsync(DbContext db) =>
        db.Database.SqlQuery<string>($"""
            SELECT md5(concat_ws('#',
                (SELECT coalesce(string_agg(t::text, '|' ORDER BY t::text), '') FROM muon_tra.phieu_yeu_cau_muon t WHERE t.ma_sv LIKE 'D18V-SV-%'),
                (SELECT coalesce(string_agg(t::text, '|' ORDER BY t::text), '') FROM muon_tra.dang_ky_cho t WHERE t.ma_sv LIKE 'D18V-SV-%'),
                (SELECT coalesce(string_agg(t::text, '|' ORDER BY t::text), '') FROM muon_tra.phieu_muon t WHERE t.ma_sv LIKE 'D18V-SV-%'),
                (SELECT coalesce(string_agg(t::text, '|' ORDER BY t::text), '') FROM muon_tra.chi_tiet_phieu_muon t WHERE t.ma_thiet_bi LIKE 'D18V-TB-%'),
                (SELECT coalesce(string_agg(t::text, '|' ORDER BY t::text), '') FROM danh_muc.thiet_bi t WHERE t.ma_thiet_bi LIKE 'D18V-TB-%'),
                (SELECT coalesce(string_agg(t::text, '|' ORDER BY t::text), '') FROM thong_bao.thong_bao t WHERE t.ma_sv_nhan LIKE 'D18V-SV-%'),
                (SELECT coalesce(string_agg(t::text, '|' ORDER BY t::text), '') FROM vi_pham.vi_pham t WHERE t.ma_sv LIKE 'D18V-SV-%'),
                (SELECT count(*)::text FROM nhat_ky.nhat_ky_he_thong n
                 WHERE n.doi_tuong_id LIKE 'YC-261130-928%' OR n.doi_tuong_id LIKE 'DK-261130-928%'
                    OR n.doi_tuong_id LIKE 'D18V-%' OR n.ma_sv LIKE 'D18V-SV-%'))) AS "Value"
            """).SingleAsync();

    private static Task<int> DemThongBaoSvAsync(DbContext db, string maSv) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao WHERE ma_sv_nhan = {maSv}
            """).SingleAsync();

    private static Task<int> LayThoiGianGiuChoPhutAsync(DbContext db) =>
        db.Database.SqlQuery<int>($"""
            SELECT thoi_gian_giu_cho_phut AS "Value" FROM quy_dinh.tham_so_he_thong WHERE id = 1
            """).SingleAsync();

    [CanKetNoiTestFact]
    public async Task UC07_UC10_NFR08_DungSchedulerDungMocHetHan_BuocKiemTraKhongGhiVaGiaoBiChanKhiJobChuaChay()
    {
        var dongHo = new DongHoDoi(TruocHan);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);
        var kiemNguon = moi.Lay<KiemTraNguonGiaoHandler>();
        var giao = moi.Lay<GiaoThietBiHandler>();
        var khaDung = moi.Lay<IAvailabilityService>();

        var truocMoc = await kiemNguon.KiemTraPhieuYeuCauAsync(Nv, YcE1, Ct);
        Assert.True(truocMoc.HopLe);
        Assert.Equal(1, await khaDung.TinhKhaDungAsync(P1, LoaiE, Ct));
        Assert.Equal(0, await khaDung.TinhKhaDungAsync(P1, LoaiF, Ct));

        dongHo.UtcNow = HanGiuCho;
        var anhTruoc = await ChupAnhAsync(moi.Db);

        var nguonYeuCau = await kiemNguon.KiemTraPhieuYeuCauAsync(Nv, YcE1, Ct);
        var nguonDangKy = await kiemNguon.KiemTraDangKyChoAsync(Nv, DkF1, Ct);

        Assert.False(nguonYeuCau.HopLe);
        Assert.Equal(MaGiuChoHetHan, Assert.Single(nguonYeuCau.DsLyDo).MaLoi);
        Assert.False(nguonDangKy.HopLe);
        Assert.Equal(MaGiuChoHetHan, Assert.Single(nguonDangKy.DsLyDo).MaLoi);
        Assert.Equal(2, await khaDung.TinhKhaDungAsync(P1, LoaiE, Ct));
        Assert.Equal(1, await khaDung.TinhKhaDungAsync(P1, LoaiF, Ct));
        Assert.Equal(anhTruoc, await ChupAnhAsync(moi.Db));

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => giao.GiaoTheoPhieuYeuCauAsync(Nv, YcE1, DsGiaoE1(), Ct));

        Assert.Equal(MaGiuChoHetHan, loi.MaLoi);
        Assert.Equal(409, loi.MaHttp);
        Assert.Equal(anhTruoc, await ChupAnhAsync(moi.Db));
        Assert.Equal("DA_DUYET", await TrangThaiYeuCauAsync(moi.Db, YcE1));
        Assert.Equal("DA_THONG_BAO", (await DocDangKyAsync(moi.Db, DkF1)).TrangThai);
        Assert.Equal("SAN_SANG", await TinhTrangThietBiAsync(moi.Db, ThietBiE1));
        Assert.Equal(0, await DemPhieuMuonTheoYeuCauAsync(moi.Db, YcE1));
    }

    [CanKetNoiTestFact]
    public async Task UC10_UC17_NFR08_KhoiDongLaiSauKhiDungBaGio_J4ChayBuMotViPhamMoiNguonVaKhongThongBaoTrung()
    {
        var dongHo = new DongHoDoi(TruocHan);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);
        var job = LayJob<HetHanGiuChoJob>(moi);
        var giao = moi.Lay<GiaoThietBiHandler>();
        var giuChoPhut = await LayThoiGianGiuChoPhutAsync(moi.Db);

        await job.ChayAsync(Ct);

        Assert.Equal("DA_DUYET", await TrangThaiYeuCauAsync(moi.Db, YcE1));
        Assert.Equal("DA_THONG_BAO", (await DocDangKyAsync(moi.Db, DkF1)).TrangThai);

        dongHo.UtcNow = HanGiuCho.AddHours(3);

        Assert.Equal("DA_DUYET", await TrangThaiYeuCauAsync(moi.Db, YcE1));
        Assert.Equal(0, await DemViPhamNguonAsync(moi.Db, YcE1));
        Assert.Equal(0, await DemViPhamNguonAsync(moi.Db, DkF1));
        Assert.Equal(0, await DemThongBaoGiuChoAsync(moi.Db, DkF2));
        var loiKhiDung = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => giao.GiaoTheoPhieuYeuCauAsync(Nv, YcE1, DsGiaoE1(), Ct));
        Assert.Equal(409, loiKhiDung.MaHttp);

        await job.ChayAsync(Ct);

        Assert.Equal("HET_HAN", await TrangThaiYeuCauAsync(moi.Db, YcE1));
        Assert.Equal("HET_HAN", (await DocDangKyAsync(moi.Db, DkF1)).TrangThai);
        Assert.Equal(1, await DemViPhamNguonAsync(moi.Db, YcE1));
        Assert.Equal(1, await DemViPhamNguonAsync(moi.Db, DkF1));
        var dkF2 = await DocDangKyAsync(moi.Db, DkF2);
        Assert.Equal("DA_THONG_BAO", dkF2.TrangThai);
        Assert.Equal(dongHo.UtcNow.AddMinutes(giuChoPhut), dkF2.HanGiuCho);
        Assert.Equal(2, await DemThongBaoGiuChoAsync(moi.Db, DkF2));
        Assert.Equal(0, await moi.Lay<IAvailabilityService>().TinhKhaDungAsync(P1, LoaiF, Ct));
        Assert.Equal(2, await moi.Lay<IAvailabilityService>().TinhKhaDungAsync(P1, LoaiE, Ct));

        var anhSauLanMot = await ChupAnhAsync(moi.Db);
        await job.ChayAsync(Ct);

        Assert.Equal(anhSauLanMot, await ChupAnhAsync(moi.Db));
        Assert.Equal(1, await DemViPhamNguonAsync(moi.Db, YcE1));
        Assert.Equal(1, await DemViPhamNguonAsync(moi.Db, DkF1));
        Assert.Equal(2, await DemThongBaoGiuChoAsync(moi.Db, DkF2));

        var loiSauKhiChay = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => giao.GiaoTheoPhieuYeuCauAsync(Nv, YcE1, DsGiaoE1(), Ct));
        Assert.Equal(409, loiSauKhiChay.MaHttp);
        Assert.Equal(0, await DemPhieuMuonTheoYeuCauAsync(moi.Db, YcE1));
        Assert.Equal("SAN_SANG", await TinhTrangThietBiAsync(moi.Db, ThietBiE1));
    }

    [CanKetNoiTestFact]
    public async Task UC06_UC17_NFR08_DungSchedulerQuaNuaDemVn_KiemTraVaDuyetCungQuyTacVoiJ5VaJ5KhongGhiThem()
    {
        var dongHo = new DongHoDoi(TruocNuaDem);
        await using var moi = await TaoMoiTruongAsync(true, dongHo);
        await moi.NapDuLieuAsync(TenTep, Chon);
        var kiemTra = moi.Lay<KiemTraPhieuYeuCauMuonHandler>();
        var duyet = moi.Lay<DuyetPhieuYeuCauMuonHandler>();
        var j5 = LayJob<HetHieuLucPhieuChoDuyetJob>(moi);

        var truocNuaDem = await kiemTra.XuLyAsync(Nv, YcChoDuyet, Ct);
        Assert.DoesNotContain(truocNuaDem.DsLyDo, l => l.MaLoi == MaTrangThaiKhongHopLe);

        dongHo.UtcNow = DungNuaDem;
        var anhTruoc = await ChupAnhAsync(moi.Db);

        var sauNuaDem = await kiemTra.XuLyAsync(Nv, YcChoDuyet, Ct);

        Assert.False(sauNuaDem.DuocDuyet);
        Assert.Equal(MaTrangThaiKhongHopLe, Assert.Single(sauNuaDem.DsLyDo).MaLoi);
        Assert.Equal(anhTruoc, await ChupAnhAsync(moi.Db));

        var loiDuyet = await Assert.ThrowsAsync<LoiNghiepVuException>(() => duyet.XuLyAsync(Nv, YcChoDuyet, Ct));

        Assert.Equal(MaTrangThaiKhongHopLe, loiDuyet.MaLoi);
        Assert.Equal(409, loiDuyet.MaHttp);
        Assert.Equal(anhTruoc, await ChupAnhAsync(moi.Db));
        Assert.Equal("CHO_DUYET", await TrangThaiYeuCauAsync(moi.Db, YcChoDuyet));

        var thongBaoTruoc = await DemThongBaoSvAsync(moi.Db, SvChoDuyet);
        await j5.ChayAsync(Ct);

        Assert.Equal("HET_HAN", await TrangThaiYeuCauAsync(moi.Db, YcChoDuyet));
        Assert.Equal(0, await DemViPhamNguonAsync(moi.Db, YcChoDuyet));
        Assert.Equal(thongBaoTruoc, await DemThongBaoSvAsync(moi.Db, SvChoDuyet));

        var anhSauJ5 = await ChupAnhAsync(moi.Db);
        await j5.ChayAsync(Ct);

        Assert.Equal(anhSauJ5, await ChupAnhAsync(moi.Db));
        var loiSauJ5 = await Assert.ThrowsAsync<LoiNghiepVuException>(() => duyet.XuLyAsync(Nv, YcChoDuyet, Ct));
        Assert.Equal(MaTrangThaiKhongHopLe, loiSauJ5.MaLoi);
        Assert.Equal(409, loiSauJ5.MaHttp);
    }
}
