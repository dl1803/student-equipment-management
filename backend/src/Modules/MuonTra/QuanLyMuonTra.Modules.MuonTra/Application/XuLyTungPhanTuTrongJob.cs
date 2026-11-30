using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace QuanLyMuonTra.Modules.MuonTra.Application;

internal static class XuLyTungPhanTuTrongJob
{
    private const string TenDiemLuu = "xu_ly_mot_phan_tu_job";

    public static async Task<int> ChayAsync<T>(
        DbContext db,
        IDbContextTransaction giaoDich,
        ILogger nhatKy,
        string tenJob,
        IReadOnlyList<T> dsPhanTu,
        Func<T, string> nhanDien,
        Func<T, CancellationToken, Task<bool>> xuLy,
        CancellationToken ct)
    {
        var soDaXuLy = 0;

        foreach (var phanTu in dsPhanTu)
        {
            ct.ThrowIfCancellationRequested();
            await giaoDich.CreateSavepointAsync(TenDiemLuu, ct);

            try
            {
                if (await xuLy(phanTu, ct))
                {
                    soDaXuLy++;
                }

                await giaoDich.ReleaseSavepointAsync(TenDiemLuu, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception loi)
            {
                await giaoDich.RollbackToSavepointAsync(TenDiemLuu, CancellationToken.None);
                await giaoDich.ReleaseSavepointAsync(TenDiemLuu, CancellationToken.None);

                nhatKy.LogWarning(
                    loi,
                    "Job {TenJob} lỗi ở phần tử {PhanTu}; hoàn tác phần tử này và tiếp tục.",
                    tenJob,
                    nhanDien(phanTu));
            }
            finally
            {
                db.ChangeTracker.Clear();
            }
        }

        return soDaXuLy;
    }
}
