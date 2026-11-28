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
    string MaSv,
    string HoTen,
    string? Lop,
    DateTimeOffset NgayGioMuon,
    DateTimeOffset NgayGioHenTra,
    int SoNgayTre,
    string MaThietBi,
    string TenThietBi,
    string TenPhong);
