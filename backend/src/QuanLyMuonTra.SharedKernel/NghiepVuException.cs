namespace QuanLyMuonTra.SharedKernel;

public class NghiepVuException : Exception
{
    public NghiepVuException(string maLoi, string message)
        : this(maLoi, message, khoaNoiBo: null, thamSo: null)
    {
    }

    public NghiepVuException(
        string maLoi,
        string message,
        string? khoaNoiBo,
        IReadOnlyDictionary<string, string>? thamSo = null)
        : base(message)
    {
        MaLoi = maLoi;
        KhoaNoiBo = khoaNoiBo;
        ThamSo = thamSo;
    }

    public string MaLoi { get; }

    public string? KhoaNoiBo { get; }

    public IReadOnlyDictionary<string, string>? ThamSo { get; }
}
