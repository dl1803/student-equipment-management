using System.Text.Json.Serialization;

namespace QuanLyMuonTra.Modules.QuyDinh.Application;

public sealed record NgoaiLeTheoLoaiChiTietDto(Guid MaLoai, string TenLoai, int ThoiGianMuonToiDaGio);

public sealed record QuyDinhNhomChiTietDto(
    string MaNhom,
    string TenNhom,
    int SoThietBiToiDa,
    int ThoiGianMuonToiDaGio,
    IReadOnlyList<NgoaiLeTheoLoaiChiTietDto> DsNgoaiLeTheoLoai);

public sealed record QuyDinhMuonResponse(IReadOnlyList<QuyDinhNhomChiTietDto> DsNhom);

public sealed record NgoaiLeTheoLoaiRequest(
    [property: JsonRequired] Guid MaLoai,
    [property: JsonRequired] int ThoiGianMuonToiDaGio);

public sealed record CapNhatQuyDinhMuonRequest(
    [property: JsonRequired] string MaNhom,
    [property: JsonRequired] int SoThietBiToiDa,
    [property: JsonRequired] int ThoiGianMuonToiDaGio,
    [property: JsonRequired] IReadOnlyList<NgoaiLeTheoLoaiRequest> DsNgoaiLeTheoLoai);
