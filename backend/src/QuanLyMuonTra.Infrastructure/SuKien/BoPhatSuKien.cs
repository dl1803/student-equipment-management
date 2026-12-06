using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Infrastructure.SuKien;

public sealed class BoPhatSuKien(DbContext db, IServiceProvider dichVu) : IBoPhatSuKien
{
    public async Task PhatAsync<TSuKien>(TSuKien suKien, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(suKien);

        if (db.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException("Phát sự kiện phải nằm trong giao dịch của thao tác nghiệp vụ.");
        }

        foreach (var boXuLy in dichVu.GetServices<IXuLySuKien<TSuKien>>())
        {
            ct.ThrowIfCancellationRequested();
            await boXuLy.XuLyAsync(suKien, ct);
        }
    }
}

