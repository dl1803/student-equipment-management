using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Infrastructure.LuuTru;
using QuanLyMuonTra.IntegrationTests.Anh;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using Xunit.Abstractions;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

internal sealed record KetQuaLuotD22V(
    string TenLuot,
    LoiNghiepVuException? Loi,
    Exception? LoiKhac,
    long BatDau,
    long KetThuc)
{
    public bool ThanhCong => Loi is null && LoiKhac is null;

    public string MoTa => ThanhCong
        ? $"{TenLuot}: THANH_CONG"
        : Loi is not null
            ? $"{TenLuot}: {Loi.MaHttp} {Loi.MaLoi}"
            : $"{TenLuot}: LOI_KHAC {LoiKhac!.GetType().Name}";
}

internal static class DuLieuD22V
{
    public const string TenTep = "D22-V-du-lieu-thu.sql";

    public const string Yc01 = "YC-261130-922001";
    public const string Yc02 = "YC-261130-922002";
    public const string Yc05 = "YC-261130-922005";
    public const string Yc06 = "YC-261130-922006";
    public const string Yc08 = "YC-261130-922008";
    public const string Yc10 = "YC-261130-922010";
    public const string Yc11 = "YC-261130-922011";
    public const string Yc13A = "YC-261130-922013";
    public const string Yc13B = "YC-261130-922014";

    public const string Dk03A = "DK-261130-922003";
    public const string Dk03B = "DK-261130-922004";
    public const string Dk04B = "DK-261130-922005";

    public const string Sv01A = "D22V-SV-01A";
    public const string Sv01B = "D22V-SV-01B";
    public const string Sv02A = "D22V-SV-02A";
    public const string Sv03B = "D22V-SV-03B";
    public const string Sv03C = "D22V-SV-03C";
    public const string Sv04B = "D22V-SV-04B";
    public const string Sv04C = "D22V-SV-04C";
    public const string Sv05A = "D22V-SV-05A";
    public const string Sv06A = "D22V-SV-06A";
    public const string Sv07A = "D22V-SV-07A";
    public const string Sv08A = "D22V-SV-08A";
    public const string Sv10A = "D22V-SV-10A";
    public const string Sv11A = "D22V-SV-11A";
    public const string Sv13A = "D22V-SV-13A";
    public const string Sv13B = "D22V-SV-13B";

    public const string Tb01A = "D22V-TB-01A";
    public const string Tb02A = "D22V-TB-02A";
    public const string Tb03A = "D22V-TB-03A";
    public const string Tb04A = "D22V-TB-04A";
    public const string Tb05A = "D22V-TB-05A";
    public const string Tb06A = "D22V-TB-06A";
    public const string Tb07A = "D22V-TB-07A";
    public const string Tb08A = "D22V-TB-08A";
    public const string Tb10A = "D22V-TB-10A";
    public const string Tb11A = "D22V-TB-11A";
    public const string Tb12A = "D22V-TB-12A";

    public static readonly Guid Nv1 = Guid.Parse("019c0000-0000-7000-8000-0d220a000001");
    public static readonly Guid Nv2 = Guid.Parse("019c0000-0000-7000-8000-0d220a000002");
    public static readonly Guid Qt = Guid.Parse("019c0000-0000-7000-8000-0d220a000003");
    public static readonly Guid P1 = Guid.Parse("019c0000-0000-7000-8000-0d220b000001");
    public static readonly Guid P2 = Guid.Parse("019c0000-0000-7000-8000-0d220b000002");
    public static readonly Guid AnhBanDau = Guid.Parse("019c0000-0000-7000-8000-0d220f000001");

    public static readonly Guid Loai01 = LoaiTheoSo(1);
    public static readonly Guid Loai02 = LoaiTheoSo(2);
    public static readonly Guid Loai03 = LoaiTheoSo(3);
    public static readonly Guid Loai04 = LoaiTheoSo(4);
    public static readonly Guid Loai05 = LoaiTheoSo(5);
    public static readonly Guid Loai06 = LoaiTheoSo(6);
    public static readonly Guid Loai07 = LoaiTheoSo(7);
    public static readonly Guid Loai08 = LoaiTheoSo(8);
    public static readonly Guid Loai09 = LoaiTheoSo(9);
    public static readonly Guid Loai10 = LoaiTheoSo(10);
    public static readonly Guid Loai11 = LoaiTheoSo(11);
    public static readonly Guid Loai12 = LoaiTheoSo(12);
    public static readonly Guid Loai13 = LoaiTheoSo(13);
    public static readonly Guid Loai14 = LoaiTheoSo(14);

    public static readonly Guid[] CacLoai =
    [
        Loai01, Loai02, Loai03, Loai04, Loai05, Loai06, Loai07,
        Loai08, Loai09, Loai10, Loai11, Loai12, Loai13, Loai14
    ];

    public static readonly Guid[] CacPhong = [P1, P2];

    public static readonly DateTimeOffset BayGio = new(2026, 11, 30, 3, 0, 0, TimeSpan.Zero);

    public const string XoaTatCa = """
        DELETE FROM thong_bao.thong_bao WHERE ma_sv_nhan LIKE 'D22V-SV-%';
        DELETE FROM vi_pham.vi_pham WHERE ma_sv LIKE 'D22V-SV-%';
        DELETE FROM luu_tru.anh_tai_len WHERE ma_anh = '019c0000-0000-7000-8000-0d220f000001';
        DELETE FROM muon_tra.chi_tiet_phieu_muon WHERE ma_thiet_bi LIKE 'D22V-TB-%';
        DELETE FROM muon_tra.phieu_muon WHERE ma_sv LIKE 'D22V-SV-%';
        DELETE FROM muon_tra.dang_ky_cho WHERE ma_sv LIKE 'D22V-SV-%';
        DELETE FROM muon_tra.chi_tiet_yeu_cau_muon WHERE ma_yeu_cau LIKE 'YC-261130-922%';
        DELETE FROM muon_tra.phieu_yeu_cau_muon WHERE ma_sv LIKE 'D22V-SV-%';
        DELETE FROM bao_tri.bao_tri_sua_chua WHERE ma_thiet_bi LIKE 'D22V-TB-%';
        DELETE FROM bao_tri.chi_tiet_thanh_ly WHERE ma_thiet_bi LIKE 'D22V-TB-%';
        DELETE FROM bao_tri.quyet_dinh_thanh_ly WHERE ma_qt_lap = '019c0000-0000-7000-8000-0d220a000003';
        DELETE FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi LIKE 'D22V-TB-%';
        DELETE FROM danh_muc.thiet_bi WHERE ma_thiet_bi LIKE 'D22V-TB-%';
        DELETE FROM sinh_vien.sinh_vien WHERE ma_sv LIKE 'D22V-SV-%';
        DELETE FROM quy_dinh.quy_dinh_muon WHERE ma_nhom IN ('D22V-NHOM', 'D22V-NHOM2');
        DELETE FROM sinh_vien.nhom_sinh_vien WHERE ma_nhom IN ('D22V-NHOM', 'D22V-NHOM2');
        """;

    private static Guid LoaiTheoSo(int so) =>
        Guid.Parse($"019c0000-0000-7000-8000-0d220c0000{so:00}");

    public static Task<long> KhaDungThoAsync(DbContext db, Guid maPhong, Guid maLoai, DateTimeOffset thoiDiem) =>
        db.Database.SqlQuery<long>($"""
            SELECT (
                (SELECT count(*)
                 FROM danh_muc.thiet_bi
                 WHERE ma_phong = {maPhong} AND ma_loai = {maLoai}
                   AND tinh_trang = 'SAN_SANG' AND ngung_su_dung = false)
              - COALESCE((SELECT sum(c.so_luong)
                 FROM muon_tra.phieu_yeu_cau_muon y
                 JOIN muon_tra.chi_tiet_yeu_cau_muon c ON c.ma_yeu_cau = y.ma_yeu_cau
                 WHERE y.ma_phong = {maPhong} AND c.ma_loai = {maLoai}
                   AND y.trang_thai = 'DA_DUYET' AND y.han_giu_cho > {thoiDiem}), 0)
              - (SELECT count(*)
                 FROM muon_tra.dang_ky_cho
                 WHERE ma_phong = {maPhong} AND ma_loai = {maLoai}
                   AND trang_thai = 'DA_THONG_BAO' AND han_giu_cho > {thoiDiem})
            )::bigint AS "Value"
            """).SingleAsync();

    public static Task<long> DemSvVuotGioiHanAsync(DbContext db) =>
        db.Database.SqlQuery<long>($"""
            SELECT count(*)::bigint AS "Value" FROM (
                SELECT p.ma_sv
                FROM muon_tra.phieu_muon p
                JOIN muon_tra.chi_tiet_phieu_muon c ON c.ma_phieu = p.ma_phieu
                JOIN sinh_vien.sinh_vien s ON s.ma_sv = p.ma_sv
                JOIN quy_dinh.quy_dinh_muon q ON q.ma_nhom = s.ma_nhom AND q.ma_loai IS NULL
                WHERE p.ma_sv LIKE 'D22V-SV-%' AND p.trang_thai <> 'DA_TRA' AND c.ket_qua_kiem_tra IS NULL
                GROUP BY p.ma_sv, q.so_thiet_bi_toi_da
                HAVING count(*) > q.so_thiet_bi_toi_da) vuot
            """).SingleAsync();

    public static Task<long> DemThietBiCoNhieuPhieuHieuLucAsync(DbContext db) =>
        db.Database.SqlQuery<long>($"""
            SELECT count(*)::bigint AS "Value" FROM (
                SELECT c.ma_thiet_bi
                FROM muon_tra.chi_tiet_phieu_muon c
                WHERE c.ma_thiet_bi LIKE 'D22V-TB-%' AND c.ket_qua_kiem_tra IS NULL
                GROUP BY c.ma_thiet_bi
                HAVING count(*) > 1) trung
            """).SingleAsync();

    public static Task<long> DemLechTrangThaiThietBiVaPhieuAsync(DbContext db) =>
        db.Database.SqlQuery<long>($"""
            SELECT (
                (SELECT count(*) FROM danh_muc.thiet_bi
                 WHERE ma_thiet_bi LIKE 'D22V-TB-%' AND tinh_trang = 'DANG_DUOC_MUON')
              - (SELECT count(*) FROM muon_tra.chi_tiet_phieu_muon
                 WHERE ma_thiet_bi LIKE 'D22V-TB-%' AND ket_qua_kiem_tra IS NULL)
            )::bigint AS "Value"
            """).SingleAsync();

    public static Task<string> TinhTrangThietBiAsync(DbContext db, string maThietBi) =>
        db.Database.SqlQuery<string>($"""
            SELECT tinh_trang AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {maThietBi}
            """).SingleAsync();

    public static Task<bool> NgungSuDungAsync(DbContext db, string maThietBi) =>
        db.Database.SqlQuery<bool>($"""
            SELECT ngung_su_dung AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {maThietBi}
            """).SingleAsync();

    public static Task<Guid> MaLoaiThietBiAsync(DbContext db, string maThietBi) =>
        db.Database.SqlQuery<Guid>($"""
            SELECT ma_loai AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {maThietBi}
            """).SingleAsync();

    public static Task<Guid> MaPhongThietBiAsync(DbContext db, string maThietBi) =>
        db.Database.SqlQuery<Guid>($"""
            SELECT ma_phong AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {maThietBi}
            """).SingleAsync();

    public static Task<int> DemThietBiAsync(DbContext db, string maThietBi) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {maThietBi}
            """).SingleAsync();

    public static Task<string> TrangThaiYeuCauAsync(DbContext db, string maYeuCau) =>
        db.Database.SqlQuery<string>($"""
            SELECT trang_thai AS "Value" FROM muon_tra.phieu_yeu_cau_muon WHERE ma_yeu_cau = {maYeuCau}
            """).SingleAsync();

    public static Task<string> TrangThaiDangKyAsync(DbContext db, string maDangKy) =>
        db.Database.SqlQuery<string>($"""
            SELECT trang_thai AS "Value" FROM muon_tra.dang_ky_cho WHERE ma_dang_ky = {maDangKy}
            """).SingleAsync();

    public static Task<int> DemPhieuTheoSvAsync(DbContext db, string mauSv) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM muon_tra.phieu_muon WHERE ma_sv LIKE {mauSv}
            """).SingleAsync();

    public static Task<int> DemThongBaoTheoSvAsync(DbContext db, string mauSv) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao WHERE ma_sv_nhan LIKE {mauSv}
            """).SingleAsync();

    public static Task<int> DemBaoTriTheoThietBiAsync(DbContext db, string maThietBi) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM bao_tri.bao_tri_sua_chua WHERE ma_thiet_bi = {maThietBi}
            """).SingleAsync();

    public static Task<int> DemChiTietThanhLyAsync(DbContext db, string maThietBi) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM bao_tri.chi_tiet_thanh_ly WHERE ma_thiet_bi = {maThietBi}
            """).SingleAsync();

    public static Task<int> DemAnhDaGanAsync(DbContext db) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM luu_tru.anh_tai_len
            WHERE ma_anh = {AnhBanDau} AND doi_tuong_id IS NOT NULL
            """).SingleAsync();

    public static Task<long> DemNhatKyTheoNguoiAsync(DbContext db, Guid maNguoiDung) =>
        db.Database.SqlQuery<long>($"""
            SELECT count(*)::bigint AS "Value" FROM nhat_ky.nhat_ky_he_thong WHERE ma_nguoi_dung = {maNguoiDung}
            """).SingleAsync();
}

internal static class KiemD22V
{
    public const int SoVong = 10;

    public static bool Ghi(ITestOutputHelper output, string tenCa, int vong, KetQuaLuotD22V[] ketQua)
    {
        var chongLan = MoiTruongDongThoiD22V.ChongLan(ketQua);
        output.WriteLine(
            $"[{tenCa}] vong {vong}/{SoVong}: {string.Join(" | ", ketQua.Select(k => k.MoTa))} | chongLan={chongLan}");

        return chongLan;
    }

    public static KetQuaLuotD22V Luot(KetQuaLuotD22V[] ketQua, string tenLuot) =>
        ketQua.Single(k => k.TenLuot == tenLuot);

    public static void KiemKhongLoiNgoaiNghiepVu(KetQuaLuotD22V[] ketQua)
    {
        foreach (var luot in ketQua)
        {
            Assert.True(luot.LoiKhac is null, $"{luot.TenLuot} gặp ngoại lệ ngoài nghiệp vụ: {luot.LoiKhac}");
        }
    }

    public static void KiemMotThangMotThua(
        KetQuaLuotD22V[] ketQua,
        params (string TenLuot, string? MaLoiNeuThua)[] mongDoi)
    {
        KiemKhongLoiNgoaiNghiepVu(ketQua);

        Assert.Equal(1, ketQua.Count(k => k.ThanhCong));
        var thua = ketQua.Single(k => !k.ThanhCong);
        var mongDoiCuaNguoiThua = mongDoi.Single(m => m.TenLuot == thua.TenLuot);
        if (mongDoiCuaNguoiThua.MaLoiNeuThua is not null)
        {
            Assert.Equal(mongDoiCuaNguoiThua.MaLoiNeuThua, thua.Loi!.MaLoi);
        }
    }

    public static Task DuyetAsync(IServiceProvider dichVu, Guid maNv, string maYeuCau) =>
        dichVu.GetRequiredService<DuyetPhieuYeuCauMuonHandler>().XuLyAsync(maNv, maYeuCau, CancellationToken.None);

    public static Task GiaoTrucTiepAsync(
        IServiceProvider dichVu,
        Guid maNv,
        string maSv,
        Guid maLoai,
        string maThietBi,
        IReadOnlyList<Guid>? dsMaAnh = null) =>
        dichVu.GetRequiredService<GiaoThietBiHandler>().GiaoTrucTiepAsync(
            maNv,
            maSv,
            DuLieuD22V.P1,
            [new LoaiVaSoLuongYeuCau(maLoai, 1)],
            [new ThietBiGiaoYeuCau(maThietBi, "Tình trạng tốt", dsMaAnh)],
            CancellationToken.None);
}

internal sealed class MoiTruongDongThoiD22V : IAsyncDisposable
{
    private const string BiMatJwt = "chuoi-khoa-jwt-kiem-thu-it-nhat-32-ky-tu-tro-len";
    private readonly List<WebApplicationFactory<Program>> _cacHost = [];

    private MoiTruongDongThoiD22V()
    {
    }

    public static MoiTruongDongThoiD22V Tao(DateTimeOffset moc, params Guid?[] cacNguoiDung)
    {
        var moi = new MoiTruongDongThoiD22V();
        var dongHo = new DongHoCoDinh(moc);
        foreach (var maNguoiDung in cacNguoiDung)
        {
            var nguoiDung = new NguoiDungGia(maNguoiDung);
            var nhaMay = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:Default", KetNoiKiemThu.LayChuoiKetNoi());
                builder.UseSetting("Jwt:Secret", BiMatJwt);
                builder.UseSetting("Jwt:Issuer", "quan-ly-muon-tra-d22v");
                builder.UseSetting("Jwt:Audience", "quan-ly-muon-tra-d22v");
                builder.ConfigureTestServices(dichVu =>
                {
                    dichVu.AddSingleton<IClock>(dongHo);
                    dichVu.AddSingleton<ICurrentUser>(nguoiDung);
                    dichVu.AddSingleton<IAnhStorage>(new AnhStorageGia());
                });
            });
            _ = nhaMay.Services;
            moi._cacHost.Add(nhaMay);
        }

        return moi;
    }

    public static bool ChongLan(KetQuaLuotD22V[] cacLuot) =>
        cacLuot[0].BatDau < cacLuot[1].KetThuc && cacLuot[1].BatDau < cacLuot[0].KetThuc;

    public AsyncServiceScope TaoPhamVi(int viTriHost) => _cacHost[viTriHost].Services.CreateAsyncScope();

    public async Task LapCaAsync(int soVong, Func<int, Task<bool>> motVong)
    {
        var cacVongChongLan = new List<bool>();
        for (var vong = 1; vong <= soVong; vong++)
        {
            await NapDuLieuAsync();
            try
            {
                cacVongChongLan.Add(await motVong(vong));
            }
            finally
            {
                await DonDepAsync();
            }
        }

        Assert.True(cacVongChongLan.Contains(true), "Không vòng nào có hai lượt chạy chồng thời gian.");
    }

    public async Task NapDuLieuAsync()
    {
        await DonDepAsync();
        var duongDan = Path.Combine(AppContext.BaseDirectory, "MuonTra", DuLieuD22V.TenTep);
        await ThucThiAsync(await File.ReadAllTextAsync(duongDan));
    }

    public Task DonDepAsync() => ThucThiAsync(DuLieuD22V.XoaTatCa);

    public async Task<T> DocAsync<T>(Func<DbContext, Task<T>> doc)
    {
        await using var phamVi = TaoPhamVi(0);

        return await doc(phamVi.ServiceProvider.GetRequiredService<DbContext>());
    }

    public Task<long> NhatKyAsync(Guid maNguoiDung) =>
        DocAsync(db => DuLieuD22V.DemNhatKyTheoNguoiAsync(db, maNguoiDung));

    public async Task KiemBatBienAsync()
    {
        await using var phamVi = TaoPhamVi(0);
        var db = phamVi.ServiceProvider.GetRequiredService<DbContext>();

        foreach (var maPhong in DuLieuD22V.CacPhong)
        {
            foreach (var maLoai in DuLieuD22V.CacLoai)
            {
                var khaDung = await DuLieuD22V.KhaDungThoAsync(db, maPhong, maLoai, DuLieuD22V.BayGio);
                Assert.True(khaDung >= 0, $"Khả dụng âm ({khaDung}) ở phòng {maPhong}, loại {maLoai}.");
            }
        }

        Assert.Equal(0L, await DuLieuD22V.DemSvVuotGioiHanAsync(db));
        Assert.Equal(0L, await DuLieuD22V.DemThietBiCoNhieuPhieuHieuLucAsync(db));
        Assert.Equal(0L, await DuLieuD22V.DemLechTrangThaiThietBiVaPhieuAsync(db));
    }

    public async Task<KetQuaLuotD22V[]> ChayDongThoiAsync(
        params (string Ten, int ViTriHost, Func<IServiceProvider, Task> Viec)[] cacLuot)
    {
        using var raoChan = new Barrier(cacLuot.Length);
        var cacTacVu = cacLuot
            .Select(luot => Task.Run(async () =>
            {
                await using var phamVi = TaoPhamVi(luot.ViTriHost);
                var db = phamVi.ServiceProvider.GetRequiredService<DbContext>();
                await db.Database.OpenConnectionAsync();
                if (!raoChan.SignalAndWait(TimeSpan.FromSeconds(30)))
                {
                    throw new TimeoutException("Một bên không tới được rào chắn đồng bộ trong 30 giây.");
                }

                var batDau = Stopwatch.GetTimestamp();
                try
                {
                    await luot.Viec(phamVi.ServiceProvider);

                    return new KetQuaLuotD22V(luot.Ten, null, null, batDau, Stopwatch.GetTimestamp());
                }
                catch (LoiNghiepVuException loi)
                {
                    return new KetQuaLuotD22V(luot.Ten, loi, null, batDau, Stopwatch.GetTimestamp());
                }
                catch (Exception loi)
                {
                    return new KetQuaLuotD22V(luot.Ten, null, loi, batDau, Stopwatch.GetTimestamp());
                }
            }))
            .ToArray();

        return await Task.WhenAll(cacTacVu);
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var nhaMay in _cacHost)
        {
            await nhaMay.DisposeAsync();
        }
    }

    private async Task ThucThiAsync(string sql)
    {
        await using var phamVi = TaoPhamVi(0);
        var db = phamVi.ServiceProvider.GetRequiredService<DbContext>();
        await db.Database.ExecuteSqlRawAsync(sql);
    }
}
