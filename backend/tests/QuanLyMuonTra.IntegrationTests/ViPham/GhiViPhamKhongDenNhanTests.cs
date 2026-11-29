using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Infrastructure;
using QuanLyMuonTra.Infrastructure.Auditing;
using QuanLyMuonTra.Infrastructure.Persistence;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.DanhMuc.Infrastructure;
using QuanLyMuonTra.Modules.MuonTra.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Infrastructure;
using QuanLyMuonTra.Modules.QuyDinh.Infrastructure;
using QuanLyMuonTra.Modules.ViPham;
using QuanLyMuonTra.Modules.ViPham.Application;
using QuanLyMuonTra.Modules.ViPham.Infrastructure;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.ViPham;

public sealed class GhiViPhamKhongDenNhanTests
{
    private static readonly DateTimeOffset BayGio = new(2026, 11, 28, 3, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset HetHan = new(2026, 11, 28, 2, 30, 0, TimeSpan.Zero);
    private static readonly CancellationToken Ct = CancellationToken.None;

    [Fact]
    public void UC17_BoNhan_DuocDangKyTrongAddViPhamModule()
    {
        var dichVu = new ServiceCollection().AddViPhamModule();

        Assert.Contains(
            dichVu,
            d => d.ServiceType == typeof(IXuLySuKien<GiuChoHetHanEvent>)
                && d.ImplementationType == typeof(GhiViPhamKhongDenNhanHandler));
    }

    [Fact]
    public async Task UC17_NguonDangKyCho_GhiMotViPhamKhongDenNhan()
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db);
        var maDangKy = $"DK-999993-{nen.Hau}1";
        await TaoDangKyHetHanAsync(db, maDangKy, nen);

        await TaoBoNhan(db).XuLyAsync(new GiuChoHetHanEvent(nen.MaSv, null, maDangKy, HetHan), Ct);

        var dong = Assert.Single(await LayViPhamAsync(db, nen.MaSv));
        Assert.Equal("KHONG_DEN_NHAN", dong.LoaiViPham);
        Assert.Equal("HK1", dong.HocKy);
        Assert.Equal(maDangKy, dong.MaDangKy);
        Assert.Null(dong.MaYeuCau);
        Assert.Equal(BayGio, dong.ThoiDiemGhiNhan);
        Assert.Equal(1L, await DemNhatKyAsync(db, nen.MaSv));
    }

    [Fact]
    public async Task UC17_NguonPhieuYeuCau_GhiMotViPhamKhongDenNhan()
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db);
        var maYeuCau = $"YC-999993-{nen.Hau}1";
        await ViPhamDuLieuThu.TaoYeuCauHetHanAsync(db, maYeuCau, nen.MaSv, nen.MaPhong);

        await TaoBoNhan(db).XuLyAsync(new GiuChoHetHanEvent(nen.MaSv, maYeuCau, null, HetHan), Ct);

        var dong = Assert.Single(await LayViPhamAsync(db, nen.MaSv));
        Assert.Equal("KHONG_DEN_NHAN", dong.LoaiViPham);
        Assert.Equal(maYeuCau, dong.MaYeuCau);
        Assert.Null(dong.MaDangKy);
        Assert.Equal(1L, await DemNhatKyAsync(db, nen.MaSv));
    }

    [Fact]
    public async Task UC17_PhatLaiCungSuKien_KhongNhanDoiVaKhongGhiThemNhatKy()
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db);
        var maYeuCau = $"YC-999993-{nen.Hau}1";
        await ViPhamDuLieuThu.TaoYeuCauHetHanAsync(db, maYeuCau, nen.MaSv, nen.MaPhong);
        var boNhan = TaoBoNhan(db);
        var suKien = new GiuChoHetHanEvent(nen.MaSv, maYeuCau, null, HetHan);

        await boNhan.XuLyAsync(suKien, Ct);
        await boNhan.XuLyAsync(suKien, Ct);

        Assert.Single(await LayViPhamAsync(db, nen.MaSv));
        Assert.Equal(1L, await DemNhatKyAsync(db, nen.MaSv));
    }

    [Fact]
    public async Task UC17_HaiNguonKhacNhau_MoiNguonMotViPham()
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db);
        var maYeuCau = $"YC-999993-{nen.Hau}1";
        var maDangKy = $"DK-999993-{nen.Hau}1";
        await ViPhamDuLieuThu.TaoYeuCauHetHanAsync(db, maYeuCau, nen.MaSv, nen.MaPhong);
        await TaoDangKyHetHanAsync(db, maDangKy, nen);
        var boNhan = TaoBoNhan(db);

        await boNhan.XuLyAsync(new GiuChoHetHanEvent(nen.MaSv, maYeuCau, null, HetHan), Ct);
        await boNhan.XuLyAsync(new GiuChoHetHanEvent(nen.MaSv, null, maDangKy, HetHan), Ct);

        Assert.Equal(2, (await LayViPhamAsync(db, nen.MaSv)).Count);
    }

    [Theory]
    [InlineData("BINH_THUONG")]
    [InlineData("TAM_KHOA")]
    [InlineData("CAM_MUON_DAI_HAN")]
    public async Task UC17_KhongThayDoiQuyenMuonCuaSinhVien(string trangThaiQuyenMuon)
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE sinh_vien.sinh_vien SET trang_thai_quyen_muon = {trangThaiQuyenMuon} WHERE ma_sv = {nen.MaSv}
            """);
        var maYeuCau = $"YC-999993-{nen.Hau}1";
        await ViPhamDuLieuThu.TaoYeuCauHetHanAsync(db, maYeuCau, nen.MaSv, nen.MaPhong);

        await TaoBoNhan(db).XuLyAsync(new GiuChoHetHanEvent(nen.MaSv, maYeuCau, null, HetHan), Ct);

        var trangThaiSau = await db.Database.SqlQuery<string>($"""
            SELECT trang_thai_quyen_muon AS "Value" FROM sinh_vien.sinh_vien WHERE ma_sv = {nen.MaSv}
            """).SingleAsync();
        Assert.Equal(trangThaiQuyenMuon, trangThaiSau);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("YC-999993-0000011", "DK-999993-0000011")]
    public async Task UC17_SuKienKhongCoDungMotNguon_NemInvalidOperation(string? maYeuCau, string? maDangKy)
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;
        var nen = await TaoNenAsync(db);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => TaoBoNhan(db).XuLyAsync(new GiuChoHetHanEvent(nen.MaSv, maYeuCau, maDangKy, HetHan), Ct));

        Assert.Empty(await LayViPhamAsync(db, nen.MaSv));
    }

    [Fact]
    public async Task UC17_SinhVienKhongTonTai_Tra404KhongTimThay()
    {
        await using var mt = await MoiTruong.TaoAsync();
        var db = mt.Db;

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(
            () => TaoBoNhan(db).XuLyAsync(new GiuChoHetHanEvent("KT17-KHONG-CO", "YC-999993-0000011", null, HetHan), Ct));

        Assert.Equal("KHONG_TIM_THAY", loi.MaLoi);
    }

    [Fact]
    public async Task UC17_KhongCoGiaoDich_NemInvalidOperation()
    {
        using var dichVu = ViPhamDuLieuThu.TaoDichVu();
        using var phamVi = dichVu.CreateScope();
        var db = phamVi.ServiceProvider.GetRequiredService<AppDbContext>();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => TaoBoNhan(db).XuLyAsync(new GiuChoHetHanEvent("KT17-SV-1", "YC-999993-0000011", null, HetHan), Ct));
    }

    [Fact]
    public async Task UC17_QuaBoPhatSuKien_BoNhanDuocGoiTrongGiaoDichVaHoanTacCungGiaoDich()
    {
        var dsDichVu = new ServiceCollection();
        dsDichVu.AddInfrastructure(
            KetNoiKiemThu.LayChuoiKetNoi(),
            [
                typeof(MuonTraModelBuilderExtensions).Assembly,
                typeof(DanhMucModelBuilderExtensions).Assembly,
                typeof(QuyDinhModelBuilderExtensions).Assembly,
                typeof(ViPhamModelBuilderExtensions).Assembly
            ]);
        dsDichVu.AddViPhamModule();
        await using var dichVu = dsDichVu.BuildServiceProvider();
        await using var phamVi = dichVu.CreateAsyncScope();
        var db = phamVi.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var giaoDich = await db.Database.BeginTransactionAsync();
        var nen = await TaoNenAsync(db);
        var maYeuCau = $"YC-999993-{nen.Hau}1";
        await ViPhamDuLieuThu.TaoYeuCauHetHanAsync(db, maYeuCau, nen.MaSv, nen.MaPhong);

        await phamVi.ServiceProvider.GetRequiredService<IBoPhatSuKien>()
            .PhatAsync(new GiuChoHetHanEvent(nen.MaSv, maYeuCau, null, HetHan), Ct);

        Assert.Single(await LayViPhamAsync(db, nen.MaSv));
    }

    private static GhiViPhamKhongDenNhanHandler TaoBoNhan(AppDbContext db)
    {
        var dongHo = new DocPhieuMuonTestSupport.DongHoCoDinh(BayGio);

        return new GhiViPhamKhongDenNhanHandler(db, dongHo, new AuditLogger(db, new TacNhanHeThong(), dongHo));
    }

    private sealed record Nen(Guid MaPhong, Guid MaLoai, string MaSv, string Hau);

    private static async Task<Nen> TaoNenAsync(AppDbContext db)
    {
        var hau = ViPhamDuLieuThu.MaHau();
        var maSv = $"KT17-SV-{hau}";
        var maPhong = await ViPhamDuLieuThu.TaoPhongAsync(db);
        var maLoai = await ViPhamDuLieuThu.TaoLoaiAsync(db, 50000);
        await ViPhamDuLieuThu.TaoSinhVienAsync(db, maSv);

        return new Nen(maPhong, maLoai, maSv, hau);
    }

    private static Task TaoDangKyHetHanAsync(AppDbContext db, string maDangKy, Nen nen) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO muon_tra.dang_ky_cho (ma_dang_ky, ma_sv, ma_phong, ma_loai, trang_thai)
            VALUES ({maDangKy}, {nen.MaSv}, {nen.MaPhong}, {nen.MaLoai}, 'HET_HAN')
            """);

    public sealed class DongViPham
    {
        public string LoaiViPham { get; set; } = string.Empty;

        public string HocKy { get; set; } = string.Empty;

        public string? MaYeuCau { get; set; }

        public string? MaDangKy { get; set; }

        public DateTimeOffset ThoiDiemGhiNhan { get; set; }
    }

    private static Task<List<DongViPham>> LayViPhamAsync(AppDbContext db, string maSv) =>
        db.Database.SqlQuery<DongViPham>($"""
            SELECT loai_vi_pham AS "LoaiViPham", hoc_ky AS "HocKy", ma_yeu_cau AS "MaYeuCau",
                   ma_dang_ky AS "MaDangKy", thoi_diem_ghi_nhan AS "ThoiDiemGhiNhan"
            FROM vi_pham.vi_pham
            WHERE ma_sv = {maSv}
            """).ToListAsync();

    private static Task<long> DemNhatKyAsync(AppDbContext db, string maSv) =>
        db.Database.SqlQuery<long>($"""
            SELECT count(*) AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE thao_tac = 'GHI_VI_PHAM_KHONG_DEN_NHAN' AND gia_tri_sau ->> 'MaSV' = {maSv}
            """).SingleAsync();

    private sealed class MoiTruong : IAsyncDisposable
    {
        private readonly ServiceProvider dichVu;
        private readonly AsyncServiceScope phamVi;
        private readonly IDbContextTransaction giaoDich;

        private MoiTruong(ServiceProvider dichVu, AsyncServiceScope phamVi, AppDbContext db, IDbContextTransaction giaoDich)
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

