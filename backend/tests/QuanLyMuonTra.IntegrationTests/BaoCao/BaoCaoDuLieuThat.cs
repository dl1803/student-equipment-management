using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Infrastructure;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.Modules.BaoTri.Application;
using QuanLyMuonTra.Modules.BaoTri.Domain;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using KhoanLapBienBanYeuCau = QuanLyMuonTra.Modules.ViPham.Application.KhoanLapBienBanYeuCau;
using LapBienBanHandler = QuanLyMuonTra.Modules.ViPham.Application.LapBienBanHandler;
using LapBienBanLenh = QuanLyMuonTra.Modules.ViPham.Application.LapBienBanLenh;
using static QuanLyMuonTra.IntegrationTests.MuonTra.BanGiaoTestSupport;
using static QuanLyMuonTra.IntegrationTests.MuonTra.GhiKetQuaKiemTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

internal sealed class DongHoDoiBaoCao(DateTimeOffset batDau) : IClock
{
    public DateTimeOffset UtcNow { get; set; } = batDau;
}

internal sealed class KichBanBaoCaoThat : IAsyncDisposable
{
    public const string MaDuLieuThu = "D21-N-bao-cao-du-lieu-that";

    public static readonly DateTimeOffset SauHanMotNgay = new(2026, 11, 27, 3, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset QuaMoc30Ngay = new(2026, 12, 27, 3, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset NgayTiepNhan = new(2026, 12, 28, 3, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset NgayHoanThanh = new(2026, 12, 29, 3, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset NgayThanhLy = new(2026, 12, 30, 3, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset NgayBaoTriDinhKy = new(2026, 12, 31, 3, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset NgayXuat = new(2027, 1, 5, 3, 0, 0, TimeSpan.Zero);

    private static readonly Guid MaQuanTri = Guid.Parse("019c0000-0000-7000-8000-0000000d21a1");

    private const string SqlNen = """
        UPDATE muon_tra.phieu_muon SET trang_thai = 'QUA_HAN' WHERE ma_phieu = 'PM-261126-914001';
        INSERT INTO tai_khoan.nguoi_dung_he_thong (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten)
        VALUES ('019c0000-0000-7000-8000-0000000d21a1', 'd21-qt', 'khong-dung-de-dang-nhap', 'Quản trị D21');
        INSERT INTO tai_khoan.quan_tri_vien (ma_nguoi_dung, ma_qt)
        VALUES ('019c0000-0000-7000-8000-0000000d21a1', 'D21-QT');
        """;

    private KichBanBaoCaoThat(MoiTruongTichHopMuonTra moi, DongHoDoiBaoCao dongHo)
    {
        Moi = moi;
        DongHo = dongHo;
    }

    public MoiTruongTichHopMuonTra Moi { get; }

    public DongHoDoiBaoCao DongHo { get; }

    public static async Task<KichBanBaoCaoThat> TaoAsync()
    {
        var dongHo = new DongHoDoiBaoCao(BayGio);
        var moi = await MoiTruongTichHopMuonTra.TaoAsync(
            Nv1, BayGio, true, dichVu => dichVu
                .AddSingleton<IClock>(dongHo)
                .AddEfConfigurationsFromAssembly(typeof(BaoTriSuaChua).Assembly));
        try
        {
            await moi.NapDuLieuAsync(FileDuLieu, QuyenP1P2);
            await moi.ThucThiSqlAsync(SqlNen);
        }
        catch
        {
            await moi.DisposeAsync();
            throw;
        }

        return new KichBanBaoCaoThat(moi, dongHo);
    }

    public async Task ChayTraAsync()
    {
        var ghiKetQua = Moi.Lay<GhiKetQuaKiemTraHandler>();

        await ghiKetQua.XuLyAsync(Nv1, PmB, [HuHong(T5), NguyenVen(T6)], Ct);

        DongHo.UtcNow = SauHanMotNgay;
        await ghiKetQua.XuLyAsync(Nv1, PmA, [NguyenVen(T1), HuHong(T2), ThieuPhuKien(T3)], Ct);
    }

    public async Task ChayBienBanVaBaoTriAsync()
    {
        DongHo.UtcNow = QuaMoc30Ngay;
        var lapBienBan = Moi.Lay<LapBienBanHandler>();
        await lapBienBan.XuLyAsync(
            Nv1,
            Lenh(PmA, Khoan(T1, "TRA_TRE"), Khoan(T2, "HU_HONG", Khung), Khoan(T3, "HU_HONG", Khung), Khoan(T4, "MAT")),
            Ct);
        await lapBienBan.XuLyAsync(Nv1, Lenh(PmB, Khoan(T5, "HU_HONG", Khung)), Ct);

        DongHo.UtcNow = NgayTiepNhan;
        var lapBaoTri = Moi.Lay<LapBaoTriHandler>();
        var baoTriT2 = await lapBaoTri.XuLyAsync(Nv1, new LapBaoTriRequest(T2, "SUA_CHUA", PmA), Ct);
        var baoTriT3 = await lapBaoTri.XuLyAsync(Nv1, new LapBaoTriRequest(T3, "SUA_CHUA", PmA), Ct);
        await lapBaoTri.XuLyAsync(Nv1, new LapBaoTriRequest(T5, "SUA_CHUA", PmB), Ct);

        DongHo.UtcNow = NgayHoanThanh;
        var hoanThanh = Moi.Lay<HoanThanhBaoTriHandler>();
        await hoanThanh.XuLyAsync(
            Nv1,
            baoTriT3.MaBaoTri,
            new HoanThanhBaoTriRequest("Thay sạc mới", "DUA_VE_SAN_SANG", NgayHoanThanh),
            Ct);
        await hoanThanh.XuLyAsync(
            Nv1,
            baoTriT2.MaBaoTri,
            new HoanThanhBaoTriRequest("Hỏng bo mạch không sửa được", "DE_XUAT_THANH_LY", NgayHoanThanh),
            Ct);

        DongHo.UtcNow = NgayThanhLy;
        await Moi.Lay<LapQuyetDinhThanhLyHandler>().XuLyAsync(
            MaQuanTri,
            new LapQuyetDinhThanhLyRequest(new DateOnly(2026, 12, 30), [T2]),
            Ct);

        DongHo.UtcNow = NgayBaoTriDinhKy;
        await lapBaoTri.XuLyAsync(Nv1, new LapBaoTriRequest(T8, "BAO_TRI_DINH_KY"), Ct);
    }

    public void DatGioXuat() => DongHo.UtcNow = NgayXuat;

    public XuatBaoCaoHandler Xuat() =>
        new(
            new XemBaoCaoTinhTrangKhoHandler(Moi.Db, DongHo),
            new XemBaoCaoQuaHanHandler(Moi.Db, DongHo),
            new XemBaoCaoHuHongMatHandler(Moi.Db, DongHo),
            new XemBaoCaoTanSuatMuonHandler(Moi.Db, DongHo),
            new XemBaoCaoViPhamSinhVienHandler(Moi.Db, DongHo),
            new XemBaoCaoBaoTriThanhLyHandler(Moi.Db, DongHo));

    public ValueTask DisposeAsync() => Moi.DisposeAsync();

    private static LapBienBanLenh Lenh(string maPhieu, params KhoanLapBienBanYeuCau[] dsKhoan) =>
        new(maPhieu, dsKhoan);

    private static KhoanLapBienBanYeuCau Khoan(string maThietBi, string loaiViPham, Guid? maKhungPhat = null) =>
        new(maThietBi, loaiViPham, maKhungPhat);
}
