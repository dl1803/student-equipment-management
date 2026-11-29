namespace QuanLyMuonTra.SharedKernel;

public interface IXuLySuKien<TSuKien>
{
    Task XuLyAsync(TSuKien suKien, CancellationToken ct);
}

