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

public sealed class DongHuHongMat
{
    public string MaThietBi { get; set; } = string.Empty;

    public string TenThietBi { get; set; } = string.Empty;

    public string TenLoai { get; set; } = string.Empty;

    public string TenPhong { get; set; } = string.Empty;

    public string KetQuaKiemTra { get; set; } = string.Empty;

    public string? TinhTrangKhiTra { get; set; }

    public string MaPhieu { get; set; } = string.Empty;

    public string MaSv { get; set; } = string.Empty;

    public string HoTen { get; set; } = string.Empty;

    public DateTimeOffset NgayGioMuon { get; set; }

    public DateTimeOffset? NgayGioTraThucTe { get; set; }

    public string? MaBienBan { get; set; }
}

public sealed class DongTanSuatMuon
{
    public Guid MaLoai { get; set; }

    public string TenLoai { get; set; } = string.Empty;

    public int SoLuotMuon { get; set; }

    public int SoPhieuMuon { get; set; }
}

public sealed class DongViPhamSinhVien
{
    public string MaSv { get; set; } = string.Empty;

    public string HoTen { get; set; } = string.Empty;

    public string? Lop { get; set; }

    public int SoTraTre { get; set; }

    public int SoHuHong { get; set; }

    public int SoMat { get; set; }

    public int SoKhongDenNhan { get; set; }

    public int TongSoViPham { get; set; }
}

public sealed class DongBaoTriThanhLy
{
    public string LoaiBanGhi { get; set; } = string.Empty;

    public string MaThietBi { get; set; } = string.Empty;

    public string TenThietBi { get; set; } = string.Empty;

    public string TenPhong { get; set; } = string.Empty;

    public string? LoaiThucHien { get; set; }

    public DateTimeOffset? NgayLap { get; set; }

    public DateTimeOffset? NgayHoanThanh { get; set; }

    public string? KetQuaBaoTri { get; set; }

    public string? NoiDungThucHien { get; set; }

    public string? MaQuyetDinh { get; set; }

    public DateOnly? NgayThanhLy { get; set; }
}
