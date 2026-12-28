namespace QuanLyMuonTra.Modules.ThongBao.Domain;

public sealed class TuyChonNgonNgu
{
    private TuyChonNgonNgu()
    {
    }

    public TuyChonNgonNgu(Guid id, string? maSv, Guid? maNguoiDung, string ngonNgu)
    {
        Id = id;
        MaSv = maSv;
        MaNguoiDung = maNguoiDung;
        NgonNgu = ngonNgu;
    }

    public Guid Id { get; private set; }

    public string? MaSv { get; private set; }

    public Guid? MaNguoiDung { get; private set; }

    public string NgonNgu { get; private set; } = string.Empty;
}
