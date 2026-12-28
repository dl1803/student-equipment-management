namespace QuanLyMuonTra.SharedKernel;

public sealed class LoiNghiepVuException : Exception
{
    public LoiNghiepVuException(string maLoi, string thongDiep)
        : this(maLoi, thongDiep, khoaNoiBo: null, thamSo: null)
    {
    }

    public LoiNghiepVuException(
        string maLoi,
        string thongDiep,
        string? khoaNoiBo,
        IReadOnlyDictionary<string, string>? thamSo = null)
        : base(thongDiep)
    {
        MaHttp = MaLoiNghiepVu.LayMaHttp(maLoi);
        MaLoi = maLoi;
        KhoaNoiBo = khoaNoiBo;
        ThamSo = thamSo;
    }

    public string MaLoi { get; }

    public int MaHttp { get; }

    public string? KhoaNoiBo { get; }

    public IReadOnlyDictionary<string, string>? ThamSo { get; }
}

