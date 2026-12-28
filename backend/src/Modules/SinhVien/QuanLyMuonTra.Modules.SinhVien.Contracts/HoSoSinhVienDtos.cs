using System.Text.Json.Serialization;

namespace QuanLyMuonTra.Modules.SinhVien.Contracts;

public sealed record HoSoSinhVienDto(
    string MaSv,
    string HoTen,
    string? Lop,
    string? Khoa,
    string MaNhom,
    string TenNhom,
    DateOnly HanThe,
    string TrangThaiHoc,
    string TrangThaiQuyenMuon);

public sealed record LyDoKhongHopLeDto(
    string MaLoi,
    string ThongDiep,
    [property: JsonIgnore] string? KhoaNoiBo = null,
    [property: JsonIgnore] IReadOnlyDictionary<string, string>? ThamSo = null);

public interface IHoSoSinhVienReader
{
    Task<HoSoSinhVienDto?> LayTheoMaSvAsync(string maSv, CancellationToken ct);
}

