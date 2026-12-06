namespace QuanLyMuonTra.SharedKernel;

public interface IBoPhatSuKien
{
    Task PhatAsync<TSuKien>(TSuKien suKien, CancellationToken ct);
}

