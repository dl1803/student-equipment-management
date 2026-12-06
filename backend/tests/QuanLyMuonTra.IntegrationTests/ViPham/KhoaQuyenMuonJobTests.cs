using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using QuanLyMuonTra.Infrastructure.Auditing;
using QuanLyMuonTra.Infrastructure.Persistence;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.QuyDinh.Contracts;
using QuanLyMuonTra.Modules.SinhVien.Contracts;
using QuanLyMuonTra.Modules.SinhVien.Infrastructure;
using QuanLyMuonTra.Modules.ViPham;
using QuanLyMuonTra.Modules.ViPham.Application;
using QuanLyMuonTra.Modules.ViPham.Infrastructure;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.ViPham;

public sealed class KhoaQuyenMuonJobTests
{
    private static readonly DateTimeOffset BayGio = new(2026, 11, 28, 3, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset HanTraBienBan = new(2026, 11, 20, 9, 0, 0, TimeSpan.Zero);
    private static readonly CancellationToken Ct = CancellationToken.None;

    [Fact]
    public void UC17_J3_ThongTinJobVaDangKyTrongAddViPhamModule()
    {
        var job = new KhoaQuyenMuonJob(null!, null!, null!, null!, null!);
        var dichVu = new ServiceCollection().AddViPhamModule();

        Assert.Equal("J3", job.MaJob);
        Assert.Equal("KhoaQuyenMuon", job.TenJob);
        Assert.Equal(TimeSpan.FromMinutes(1), job.ChuKy);
        Assert.Contains(
            dichVu,
            d => d.ServiceType == typeof(IJob) && d.ImplementationType == typeof(KhoaQuyenMuonJob));
    }

    [Fact]
    public async Task UC17_J3_KhongCoGiaoDich_NemInvalidOperation()
    {
        using var dichVu = ViPhamDuLieuThu.TaoDichVu();
        using var phamVi = dichVu.CreateScope();
        var db = phamVi.ServiceProvider.GetRequiredService<AppDbContext>();
        var job = TaoJob(db);

        await Assert.ThrowsAsync<InvalidOperationException>(() => job.ChayAsync(Ct));
    }

    [Fact]
    public async Task UC17_J3_ConBienBanChuaNopOPhongKhac_Khoa_ChayLaiKhongDoiVaKhongGhiThem()
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db, "BINH_THUONG");
        var phongKhac = await ViPhamDuLieuThu.TaoPhongAsync(db);
        await ThemBienBanAsync(db, nen, phongKhac, "1", "CHUA_NOP");
        var job = TaoJob(db);

        var lanMot = await job.ChayAsync(Ct);
        var lanHai = await job.ChayAsync(Ct);

        Assert.True(lanMot >= 1);
        Assert.Equal(0, lanHai);
        Assert.Equal("TAM_KHOA", await TrangThaiQuyenMuonAsync(db, nen.MaSv));
        Assert.Equal(1L, await DemNhatKyQuyenMuonAsync(db, nen.MaSv));
    }

    [Theory]
    [InlineData("2026-11-20T09:00:00+00:00", true)]
    [InlineData("2026-11-24T09:00:00+00:00", true)]
    [InlineData("2026-11-25T09:00:00+00:00", false)]
    [InlineData("2026-11-28T02:50:00+00:00", false)]
    public async Task UC17_J3_PhieuQuaHanChuaTra_KhoaKhiSoNgayTreLonHonSoNgayKhoa(string hanTra, bool khoa)
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db, "BINH_THUONG");
        await ThemPhieuAsync(db, nen, DateTimeOffset.Parse(hanTra, CultureInfo.InvariantCulture), false, "1", "QUA_HAN");

        await TaoJob(db).ChayAsync(Ct);

        Assert.Equal(khoa ? "TAM_KHOA" : "BINH_THUONG", await TrangThaiQuyenMuonAsync(db, nen.MaSv));
    }

    [Fact]
    public async Task UC17_J3_PhieuQuaHanDaTraHet_KhongKhoa()
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db, "BINH_THUONG");
        await ThemPhieuAsync(db, nen, HanTraBienBan, true, "1", "QUA_HAN");

        await TaoJob(db).ChayAsync(Ct);

        Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, nen.MaSv));
    }

    [Fact]
    public async Task UC17_J3_PhieuChuaDuocDanhDauQuaHan_KhongKhoa()
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db, "BINH_THUONG");
        await ThemPhieuAsync(db, nen, HanTraBienBan, false, "1", "DANG_MUON");

        await TaoJob(db).ChayAsync(Ct);

        Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, nen.MaSv));
    }

    [Theory]
    [InlineData("DA_NOP")]
    [InlineData("DA_HUY")]
    public async Task UC17_J3_BienBanDaNopHoacDaHuy_KhongKhoa(string trangThaiBienBan)
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db, "BINH_THUONG");
        await ThemBienBanAsync(db, nen, nen.MaPhong, "1", trangThaiBienBan);

        await TaoJob(db).ChayAsync(Ct);

        Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, nen.MaSv));
    }

    [Theory]
    [InlineData("TAM_KHOA")]
    [InlineData("CAM_MUON_DAI_HAN")]
    public async Task UC17_J3_SinhVienKhongPhaiBinhThuong_KhongDoiVaKhongGhiNhatKy(string trangThaiQuyenMuon)
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db, trangThaiQuyenMuon);
        await ThemBienBanAsync(db, nen, nen.MaPhong, "1", "CHUA_NOP");
        await ThemPhieuAsync(db, nen, HanTraBienBan, false, "2", "QUA_HAN");

        await TaoJob(db).ChayAsync(Ct);

        Assert.Equal(trangThaiQuyenMuon, await TrangThaiQuyenMuonAsync(db, nen.MaSv));
        Assert.Equal(0L, await DemNhatKyQuyenMuonAsync(db, nen.MaSv));
    }

    [Fact]
    public async Task UC17_J3_LoiMotSinhVien_KhongDungCacSinhVienKhac()
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nenLoi = await TaoNenAsync(db, "BINH_THUONG");
        var nenTot = await TaoNenAsync(db, "BINH_THUONG");
        await ThemBienBanAsync(db, nenLoi, nenLoi.MaPhong, "1", "CHUA_NOP");
        await ThemBienBanAsync(db, nenTot, nenTot.MaPhong, "1", "CHUA_NOP");
        var job = TaoJob(db, that => new QuyenMuonLoiVoiMotSinhVien(that, nenLoi.MaSv));

        var soDaKhoa = await job.ChayAsync(Ct);

        Assert.True(soDaKhoa >= 1);
        Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, nenLoi.MaSv));
        Assert.Equal("TAM_KHOA", await TrangThaiQuyenMuonAsync(db, nenTot.MaSv));
    }

    [Theory]
    [InlineData("DA_NOP")]
    [InlineData("DA_HUY")]
    public async Task UC17_ChuoiKhoaBangJ3_RoiMoKhoaTheoSuKien_JobKhongKhoaLai(string trangThaiMoi)
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db, "BINH_THUONG");
        var phongKhac = await ViPhamDuLieuThu.TaoPhongAsync(db);
        var maBienBan = await ThemBienBanAsync(db, nen, phongKhac, "1", "CHUA_NOP");
        var job = TaoJob(db);
        var xacNhan = TaoXacNhan(db);

        await job.ChayAsync(Ct);
        Assert.Equal("TAM_KHOA", await TrangThaiQuyenMuonAsync(db, nen.MaSv));

        var conNo = await xacNhan.XuLyAsync(nen.MaSv, Ct);
        Assert.False(conNo.DaMoKhoa);
        Assert.Single(conNo.DsLyDoConKhoa);
        Assert.Equal("TAM_KHOA", await TrangThaiQuyenMuonAsync(db, nen.MaSv));

        await DatTrangThaiBienBanAsync(db, maBienBan, trangThaiMoi);
        var heNo = await xacNhan.XuLyAsync(nen.MaSv, Ct);
        Assert.True(heNo.DaMoKhoa);
        Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, nen.MaSv));

        await job.ChayAsync(Ct);
        Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, nen.MaSv));
    }

    private sealed class ThamSoCoDinh : IQuyDinhReader
    {
        public Task<QuyDinhNhomDto?> LayQuyDinhNhomAsync(string maNhom, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task<ThamSoHeThongDto> LayThamSoAsync(CancellationToken ct) =>
            Task.FromResult(new ThamSoHeThongDto(3, 30, 15, 2, 3, 5, null, null));

        public Task<KhungPhatDto?> LayKhungPhatAsync(Guid maKhung, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<KhungPhatDto>> DsKhungPhatDangSuDungAsync(CancellationToken ct) =>
            throw new NotSupportedException();
    }

    private sealed class QuyenMuonLoiVoiMotSinhVien(IQuyenMuonService that, string maSvLoi) : IQuyenMuonService
    {
        public Task<KetQuaDoiQuyenMuon> KhoaAsync(string maSv, CancellationToken ct) =>
            maSv == maSvLoi ? throw new InvalidOperationException("Lỗi giả lập.") : that.KhoaAsync(maSv, ct);

        public Task<KetQuaDoiQuyenMuon> MoKhoaAsync(string maSv, CancellationToken ct) =>
            that.MoKhoaAsync(maSv, ct);
    }

    private static KhoaQuyenMuonJob TaoJob(AppDbContext db, Func<IQuyenMuonService, IQuyenMuonService>? boc = null)
    {
        var dongHo = new DocPhieuMuonTestSupport.DongHoCoDinh(BayGio);
        var nhatKy = new AuditLogger(db, new TacNhanHeThong(), dongHo);
        IQuyenMuonService quyenMuon = new QuyenMuonService(db, nhatKy);
        if (boc is not null)
        {
            quyenMuon = boc(quyenMuon);
        }

        return new KhoaQuyenMuonJob(db, dongHo, new ThamSoCoDinh(), quyenMuon, NullLogger<KhoaQuyenMuonJob>.Instance);
    }

    private static XacNhanNhanDuThietBiHandler TaoXacNhan(AppDbContext db)
    {
        var dongHo = new DocPhieuMuonTestSupport.DongHoCoDinh(BayGio);
        var nhatKy = new AuditLogger(db, new TacNhanHeThong(), dongHo);
        var xet = new XetMoKhoaQuyenMuon(db, new BienBanChuaNopReader(db), new QuyenMuonService(db, nhatKy));

        return new XacNhanNhanDuThietBiHandler(db, xet);
    }

    private sealed record Nen(Guid MaNv, Guid MaPhong, Guid MaLoai, Guid MaKhung, string MaSv, string Hau);

    private static async Task<Nen> TaoNenAsync(AppDbContext db, string trangThaiQuyenMuon)
    {
        var hau = ViPhamDuLieuThu.MaHau();
        var maSv = $"KT17-SV-{hau}";
        var maNv = await ViPhamDuLieuThu.TaoNhanVienAsync(db, hau);
        var maPhong = await ViPhamDuLieuThu.TaoPhongAsync(db);
        var maLoai = await ViPhamDuLieuThu.TaoLoaiAsync(db, 50000);
        var maKhung = await ViPhamDuLieuThu.TaoKhungPhatAsync(db, 12.5m);
        await ViPhamDuLieuThu.TaoSinhVienAsync(db, maSv);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE sinh_vien.sinh_vien SET trang_thai_quyen_muon = {trangThaiQuyenMuon} WHERE ma_sv = {maSv}
            """);

        return new Nen(maNv, maPhong, maLoai, maKhung, maSv, hau);
    }

    private static async Task<string> ThemBienBanAsync(
        AppDbContext db,
        Nen nen,
        Guid maPhong,
        string hauCon,
        string trangThaiBienBan)
    {
        var maPhieu = $"PM-999995-{nen.Hau}{hauCon}";
        var maBienBan = $"BB-999995-{nen.Hau}{hauCon}";
        var maThietBi = $"KT17-TB-{nen.Hau}{hauCon}-1";

        await ViPhamDuLieuThu.TaoThietBiAsync(db, maThietBi, nen.MaLoai, maPhong, 2000000);
        await ViPhamDuLieuThu.TaoPhieuAsync(db, maPhieu, nen.MaSv, nen.MaNv, HanTraBienBan);
        await ViPhamDuLieuThu.ThemChiTietPhieuAsync(
            db, maPhieu, maThietBi, 50000, "HU_HONG", "Vo man hinh", HanTraBienBan.AddHours(-1), nen.MaNv, nen.MaKhung);
        await ViPhamDuLieuThu.TaoBienBanAsync(db, maBienBan, maPhieu, nen.MaNv, 250000, HanTraBienBan.AddDays(1));
        await ViPhamDuLieuThu.ThemChiTietBienBanAsync(
            db, maBienBan, maPhieu, maThietBi, "HU_HONG", null, 250000, nen.MaKhung);
        await ViPhamDuLieuThu.ThemViPhamAsync(db, nen.MaSv, "HU_HONG", HanTraBienBan.AddDays(1), maBienBan, null);

        if (trangThaiBienBan != "CHUA_NOP")
        {
            await DatTrangThaiBienBanAsync(db, maBienBan, trangThaiBienBan);
        }

        return maBienBan;
    }

    private static async Task ThemPhieuAsync(
        AppDbContext db,
        Nen nen,
        DateTimeOffset hanTra,
        bool daTraHet,
        string hauCon,
        string trangThaiPhieu)
    {
        var maPhieu = $"PM-999994-{nen.Hau}{hauCon}";
        var maThietBi = $"KT17-TB-{nen.Hau}{hauCon}-9";

        await ViPhamDuLieuThu.TaoThietBiAsync(db, maThietBi, nen.MaLoai, nen.MaPhong, 1000000);
        await ViPhamDuLieuThu.TaoPhieuAsync(db, maPhieu, nen.MaSv, nen.MaNv, hanTra);
        if (daTraHet)
        {
            await ViPhamDuLieuThu.ThemChiTietPhieuAsync(
                db, maPhieu, maThietBi, 50000, "NGUYEN_VEN", "Nguyen ven", hanTra.AddHours(1), nen.MaNv, null);
        }
        else
        {
            await ViPhamDuLieuThu.ThemChiTietPhieuAsync(db, maPhieu, maThietBi, 50000, null, null, null, null, null);
        }

        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE muon_tra.phieu_muon SET trang_thai = {trangThaiPhieu} WHERE ma_phieu = {maPhieu}
            """);
    }

    private static Task DatTrangThaiBienBanAsync(AppDbContext db, string maBienBan, string trangThai) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE vi_pham.bien_ban_vi_pham
            SET trang_thai = {trangThai},
                thoi_diem_nop = CASE WHEN {trangThai} = 'DA_NOP' THEN {BayGio} ELSE NULL END
            WHERE ma_bien_ban = {maBienBan}
            """);

    private static Task<string> TrangThaiQuyenMuonAsync(AppDbContext db, string maSv) =>
        db.Database.SqlQuery<string>($"""
            SELECT trang_thai_quyen_muon AS "Value" FROM sinh_vien.sinh_vien WHERE ma_sv = {maSv}
            """).SingleAsync();

    private static Task<long> DemNhatKyQuyenMuonAsync(AppDbContext db, string maSv) =>
        db.Database.SqlQuery<long>($"""
            SELECT count(*) AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE doi_tuong = 'sinh_vien.sinh_vien' AND doi_tuong_id = {maSv}
            """).SingleAsync();

    private sealed class MoiTruong : IAsyncDisposable
    {
        private readonly ServiceProvider dichVu;
        private readonly AsyncServiceScope phamVi;
        private readonly Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction giaoDich;

        private MoiTruong(
            ServiceProvider dichVu,
            AsyncServiceScope phamVi,
            AppDbContext db,
            Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction giaoDich)
        {
            this.dichVu = dichVu;
            this.phamVi = phamVi;
            this.giaoDich = giaoDich;
            Db = db;
        }

        public AppDbContext Db { get; }

        public static async Task<MoiTruong> TaoAsync()
        {
            var dichVu = ViPhamDuLieuThu.TaoDichVu();
            var phamVi = dichVu.CreateAsyncScope();
            var db = phamVi.ServiceProvider.GetRequiredService<AppDbContext>();
            var giaoDich = await db.Database.BeginTransactionAsync();

            return new MoiTruong(dichVu, phamVi, db, giaoDich);
        }

        public async ValueTask DisposeAsync()
        {
            await giaoDich.DisposeAsync();
            await phamVi.DisposeAsync();
            await dichVu.DisposeAsync();
        }
    }
}

