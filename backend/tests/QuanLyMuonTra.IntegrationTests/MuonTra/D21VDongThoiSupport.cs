using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Infrastructure.LuuTru;
using QuanLyMuonTra.IntegrationTests.Anh;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

internal sealed record KetQuaLuotD21V(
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

internal static class DuLieuD21V
{
    public const string TenTep = "D21-V-du-lieu-thu.sql";
    public const string YcB1 = "YC-261130-921001";
    public const string YcB2 = "YC-261130-921002";
    public const string SvA1 = "D21V-SV-A1";
    public const string SvA2 = "D21V-SV-A2";
    public const string SvC1 = "D21V-SV-C1";
    public const string SvC2 = "D21V-SV-C2";
    public const string SvD1 = "D21V-SV-D1";
    public const string TbA1 = "D21V-TB-A1";
    public const string TbA2 = "D21V-TB-A2";
    public const string TbC1 = "D21V-TB-C1";
    public const string TbC2 = "D21V-TB-C2";
    public const string TbG1 = "D21V-TB-G1";
    public const string TbH1 = "D21V-TB-H1";

    public static readonly Guid Nv1 = Guid.Parse("019c0000-0000-7000-8000-0d210a000001");
    public static readonly Guid Nv2 = Guid.Parse("019c0000-0000-7000-8000-0d210a000002");
    public static readonly Guid P1 = Guid.Parse("019c0000-0000-7000-8000-0d210b000001");
    public static readonly Guid LoaiA = Guid.Parse("019c0000-0000-7000-8000-0d210c000001");
    public static readonly Guid LoaiB = Guid.Parse("019c0000-0000-7000-8000-0d210c000002");
    public static readonly Guid LoaiC = Guid.Parse("019c0000-0000-7000-8000-0d210c000003");
    public static readonly Guid LoaiG = Guid.Parse("019c0000-0000-7000-8000-0d210c000004");
    public static readonly Guid LoaiH = Guid.Parse("019c0000-0000-7000-8000-0d210c000005");

    public static readonly Guid[] CacLoai = [LoaiA, LoaiB, LoaiC, LoaiG, LoaiH];

    public static readonly DateTimeOffset BayGio = new(2026, 11, 30, 3, 0, 0, TimeSpan.Zero);

    public const string XoaTatCa = """
        DELETE FROM thong_bao.thong_bao WHERE ma_sv_nhan LIKE 'D21V-SV-%';
        DELETE FROM vi_pham.vi_pham WHERE ma_sv LIKE 'D21V-SV-%';
        DELETE FROM muon_tra.chi_tiet_phieu_muon WHERE ma_thiet_bi LIKE 'D21V-TB-%';
        DELETE FROM muon_tra.phieu_muon WHERE ma_sv LIKE 'D21V-SV-%';
        DELETE FROM muon_tra.dang_ky_cho WHERE ma_sv LIKE 'D21V-SV-%';
        DELETE FROM muon_tra.chi_tiet_yeu_cau_muon WHERE ma_yeu_cau LIKE 'YC-261130-921%';
        DELETE FROM muon_tra.phieu_yeu_cau_muon WHERE ma_sv LIKE 'D21V-SV-%';
        DELETE FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi LIKE 'D21V-TB-%';
        DELETE FROM danh_muc.thiet_bi WHERE ma_thiet_bi LIKE 'D21V-TB-%';
        DELETE FROM sinh_vien.sinh_vien WHERE ma_sv LIKE 'D21V-SV-%';
        DELETE FROM quy_dinh.quy_dinh_muon WHERE ma_nhom = 'D21V-NHOM';
        DELETE FROM sinh_vien.nhom_sinh_vien WHERE ma_nhom = 'D21V-NHOM';
        """;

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
                WHERE p.ma_sv LIKE 'D21V-SV-%' AND p.trang_thai <> 'DA_TRA' AND c.ket_qua_kiem_tra IS NULL
                GROUP BY p.ma_sv, q.so_thiet_bi_toi_da
                HAVING count(*) > q.so_thiet_bi_toi_da) vuot
            """).SingleAsync();

    public static Task<long> DemThietBiCoNhieuPhieuHieuLucAsync(DbContext db) =>
        db.Database.SqlQuery<long>($"""
            SELECT count(*)::bigint AS "Value" FROM (
                SELECT c.ma_thiet_bi
                FROM muon_tra.chi_tiet_phieu_muon c
                WHERE c.ma_thiet_bi LIKE 'D21V-TB-%' AND c.ket_qua_kiem_tra IS NULL
                GROUP BY c.ma_thiet_bi
                HAVING count(*) > 1) trung
            """).SingleAsync();

    public static Task<long> DemLechTrangThaiThietBiVaPhieuAsync(DbContext db) =>
        db.Database.SqlQuery<long>($"""
            SELECT (
                (SELECT count(*) FROM danh_muc.thiet_bi
                 WHERE ma_thiet_bi LIKE 'D21V-TB-%' AND tinh_trang = 'DANG_DUOC_MUON')
              - (SELECT count(*) FROM muon_tra.chi_tiet_phieu_muon
                 WHERE ma_thiet_bi LIKE 'D21V-TB-%' AND ket_qua_kiem_tra IS NULL)
            )::bigint AS "Value"
            """).SingleAsync();

    public static Task<string> TinhTrangThietBiAsync(DbContext db, string maThietBi) =>
        db.Database.SqlQuery<string>($"""
            SELECT tinh_trang AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {maThietBi}
            """).SingleAsync();

    public static Task<string> TrangThaiYeuCauAsync(DbContext db, string maYeuCau) =>
        db.Database.SqlQuery<string>($"""
            SELECT trang_thai AS "Value" FROM muon_tra.phieu_yeu_cau_muon WHERE ma_yeu_cau = {maYeuCau}
            """).SingleAsync();

    public static Task<int> DemTheoTinhTrangAsync(DbContext db, string mauThietBi, string tinhTrang) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi
            WHERE ma_thiet_bi LIKE {mauThietBi} AND tinh_trang = {tinhTrang}
            """).SingleAsync();

    public static Task<int> DemChiTietHieuLucAsync(DbContext db, string maThietBi) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM muon_tra.chi_tiet_phieu_muon
            WHERE ma_thiet_bi = {maThietBi} AND ket_qua_kiem_tra IS NULL
            """).SingleAsync();

    public static Task<int> DemPhieuTheoSvAsync(DbContext db, string mauSv) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM muon_tra.phieu_muon WHERE ma_sv LIKE {mauSv}
            """).SingleAsync();

    public static Task<int> DemThongBaoTheoSvAsync(DbContext db, string mauSv) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM thong_bao.thong_bao WHERE ma_sv_nhan LIKE {mauSv}
            """).SingleAsync();

    public static Task<int> DemYeuCauDaDuyetCoHanAsync(DbContext db, string maYeuCauA, string maYeuCauB) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value" FROM muon_tra.phieu_yeu_cau_muon
            WHERE ma_yeu_cau IN ({maYeuCauA}, {maYeuCauB})
              AND trang_thai = 'DA_DUYET' AND han_giu_cho IS NOT NULL
            """).SingleAsync();
}

internal sealed class MoiTruongDongThoiD21V : IAsyncDisposable
{
    private const string BiMatJwt = "chuoi-khoa-jwt-kiem-thu-it-nhat-32-ky-tu-tro-len";
    private readonly List<WebApplicationFactory<Program>> _cacHost = [];

    private MoiTruongDongThoiD21V()
    {
    }

    public static MoiTruongDongThoiD21V Tao(DateTimeOffset moc, params Guid?[] cacNguoiDung)
    {
        var moi = new MoiTruongDongThoiD21V();
        var dongHo = new DongHoCoDinh(moc);
        foreach (var maNguoiDung in cacNguoiDung)
        {
            var nguoiDung = new NguoiDungGia(maNguoiDung);
            var nhaMay = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:Default", KetNoiKiemThu.LayChuoiKetNoi());
                builder.UseSetting("Jwt:Secret", BiMatJwt);
                builder.UseSetting("Jwt:Issuer", "quan-ly-muon-tra-d21v");
                builder.UseSetting("Jwt:Audience", "quan-ly-muon-tra-d21v");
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

    public static bool ChongLan(KetQuaLuotD21V[] cacLuot) =>
        cacLuot[0].BatDau < cacLuot[1].KetThuc && cacLuot[1].BatDau < cacLuot[0].KetThuc;

    public AsyncServiceScope TaoPhamVi(int viTriHost) => _cacHost[viTriHost].Services.CreateAsyncScope();

    public async Task NapDuLieuAsync()
    {
        await DonDepAsync();
        var duongDan = Path.Combine(AppContext.BaseDirectory, "MuonTra", DuLieuD21V.TenTep);
        await ThucThiAsync(await File.ReadAllTextAsync(duongDan));
    }

    public Task DonDepAsync() => ThucThiAsync(DuLieuD21V.XoaTatCa);

    public async Task<T> DocAsync<T>(Func<DbContext, Task<T>> doc)
    {
        await using var phamVi = TaoPhamVi(0);

        return await doc(phamVi.ServiceProvider.GetRequiredService<DbContext>());
    }

    public async Task KiemBatBienAsync()
    {
        await using var phamVi = TaoPhamVi(0);
        var db = phamVi.ServiceProvider.GetRequiredService<DbContext>();

        foreach (var maLoai in DuLieuD21V.CacLoai)
        {
            var khaDung = await DuLieuD21V.KhaDungThoAsync(db, DuLieuD21V.P1, maLoai, DuLieuD21V.BayGio);
            Assert.True(khaDung >= 0, $"Khả dụng âm ({khaDung}) ở loại {maLoai}.");
        }

        Assert.Equal(0L, await DuLieuD21V.DemSvVuotGioiHanAsync(db));
        Assert.Equal(0L, await DuLieuD21V.DemThietBiCoNhieuPhieuHieuLucAsync(db));
        Assert.Equal(0L, await DuLieuD21V.DemLechTrangThaiThietBiVaPhieuAsync(db));
    }

    public async Task<KetQuaLuotD21V[]> ChayDongThoiAsync(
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

                    return new KetQuaLuotD21V(luot.Ten, null, null, batDau, Stopwatch.GetTimestamp());
                }
                catch (LoiNghiepVuException loi)
                {
                    return new KetQuaLuotD21V(luot.Ten, loi, null, batDau, Stopwatch.GetTimestamp());
                }
                catch (Exception loi)
                {
                    return new KetQuaLuotD21V(luot.Ten, null, loi, batDau, Stopwatch.GetTimestamp());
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
