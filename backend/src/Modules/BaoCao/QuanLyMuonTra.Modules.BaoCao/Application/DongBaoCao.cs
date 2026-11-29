namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed class DongTinhTrangKho
{
    public Guid MaLoai { get; set; }

    public string TenLoai { get; set; } = string.Empty;

    public Guid MaPhong { get; set; }

    public string TenPhong { get; set; } = string.Empty;

    public int SoSanSang { get; set; }

    public int SoDangDuocMuon { get; set; }

    public int SoDangBaoTriSuaChua { get; set; }

    public int SoDaThanhLy { get; set; }

    public int SoDaBaoMat { get; set; }

    public int Tong { get; set; }
}

public sealed class DongQuaHan
{
    public string MaPhieu { get; set; } = string.Empty;

    public string MaSv { get; set; } = string.Empty;

    public string HoTen { get; set; } = string.Empty;

    public string? Lop { get; set; }

    public DateTimeOffset NgayGioMuon { get; set; }

    public DateTimeOffset NgayGioHenTra { get; set; }

    public int SoNgayTre { get; set; }

    public string MaThietBi { get; set; } = string.Empty;

    public string TenThietBi { get; set; } = string.Empty;

    public string TenPhong { get; set; } = string.Empty;
}
