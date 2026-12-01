using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Infrastructure.LuuTru;
using QuanLyMuonTra.IntegrationTests.Anh;
using QuanLyMuonTra.IntegrationTests.Database;
using QuanLyMuonTra.SharedKernel;
using QuanLyMuonTra.SharedKernel.Contracts;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

internal sealed record KetQuaLuotD18V(LoiNghiepVuException? Loi, Exception? LoiKhac);

internal sealed class MoiTruongDongThoiD18V : IAsyncDisposable
{
    private const string BiMatJwt = "chuoi-khoa-jwt-kiem-thu-it-nhat-32-ky-tu-tro-len";
    private readonly List<WebApplicationFactory<Program>> _cacHost = [];

    private MoiTruongDongThoiD18V()
    {
    }

    public static MoiTruongDongThoiD18V Tao(params (DateTimeOffset Moc, Guid? MaNguoiDung)[] cacHost)
    {
        var moi = new MoiTruongDongThoiD18V();
        foreach (var (moc, maNguoiDung) in cacHost)
        {
            var dongHo = new DongHoCoDinh(moc);
            var nguoiDung = new NguoiDungGia(maNguoiDung);
            var nhaMay = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:Default", KetNoiKiemThu.LayChuoiKetNoi());
                builder.UseSetting("Jwt:Secret", BiMatJwt);
                builder.UseSetting("Jwt:Issuer", "quan-ly-muon-tra-d18v");
                builder.UseSetting("Jwt:Audience", "quan-ly-muon-tra-d18v");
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

    public AsyncServiceScope TaoPhamVi(int viTriHost) => _cacHost[viTriHost].Services.CreateAsyncScope();

    public async Task NapDuLieuAsync()
    {
        await DonDepAsync();
        var duongDan = Path.Combine(AppContext.BaseDirectory, "MuonTra", DuLieuD18V.TenTep);
        await ThucThiAsync(await File.ReadAllTextAsync(duongDan));
    }

    public Task DonDepAsync() => ThucThiAsync(DuLieuD18V.XoaTatCa);

    public async Task<T> DocAsync<T>(Func<DbContext, Task<T>> doc)
    {
        await using var phamVi = TaoPhamVi(0);

        return await doc(phamVi.ServiceProvider.GetRequiredService<DbContext>());
    }

    public async Task<int> KhaDungAsync(Guid maLoai)
    {
        await using var phamVi = TaoPhamVi(0);

        return await phamVi.ServiceProvider
            .GetRequiredService<IAvailabilityService>()
            .TinhKhaDungAsync(DuLieuD18V.P1, maLoai, CancellationToken.None);
    }

    public async Task<KetQuaLuotD18V[]> ChayDongThoiAsync(
        params (int ViTriHost, Func<IServiceProvider, Task> Viec)[] cacLuot)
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

                try
                {
                    await luot.Viec(phamVi.ServiceProvider);

                    return new KetQuaLuotD18V(null, null);
                }
                catch (LoiNghiepVuException loi)
                {
                    return new KetQuaLuotD18V(loi, null);
                }
                catch (Exception loi)
                {
                    return new KetQuaLuotD18V(null, loi);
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
