namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed record KetQuaBaoCao<TDong>(DateTimeOffset TaoLuc, IReadOnlyList<TDong> DsDong);

public sealed record DongBaoCaoTinhTrangKhoDto(
    Guid MaLoai,
    string TenLoai,
    Guid MaPhong,
    string TenPhong,
    int SoSanSang,
    int SoDangDuocMuon,
    int SoDangBaoTriSuaChua,
    int SoDaThanhLy,
    int SoDaBaoMat,
    int Tong);

public sealed record DongBaoCaoQuaHanDto(
    string MaPhieu,
    string MaSV,
    string HoTen,
    string? Lop,
    DateTimeOffset NgayGioMuon,
    DateTimeOffset NgayGioHenTra,
    int SoNgayTre,
    string MaThietBi,
    string TenThietBi,
    string TenPhong);

public sealed record DongBaoCaoHuHongMatDto(
    string MaThietBi,
    string TenThietBi,
    string TenLoai,
    string TenPhong,
    string KetQuaKiemTra,
    string? TinhTrangKhiTra,
    string MaPhieu,
    string MaSV,
    string HoTen,
    DateTimeOffset NgayGioMuon,
    DateTimeOffset? NgayGioTraThucTe,
    string? MaBienBan);

public sealed record DongBaoCaoTanSuatMuonDto(
    Guid MaLoai,
    string TenLoai,
    int SoLuotMuon,
    int SoPhieuMuon);

public sealed record DongBaoCaoViPhamSinhVienDto(
    string MaSV,
    string HoTen,
    string? Lop,
    int SoTraTre,
    int SoHuHong,
    int SoMat,
    int SoKhongDenNhan,
    int TongSoViPham);

public sealed record DongBaoCaoBaoTriThanhLyDto(
    string LoaiBanGhi,
    string MaThietBi,
    string TenThietBi,
    string TenPhong,
    string? LoaiThucHien,
    DateTimeOffset? NgayLap,
    DateTimeOffset? NgayHoanThanh,
    string? KetQuaBaoTri,
    string? NoiDungThucHien,
    string? MaQuyetDinh,
    DateOnly? NgayThanhLy);
