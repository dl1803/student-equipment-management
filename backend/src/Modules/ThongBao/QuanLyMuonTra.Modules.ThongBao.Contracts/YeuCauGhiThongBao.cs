namespace QuanLyMuonTra.Modules.ThongBao.Contracts;

public sealed record YeuCauGhiThongBao(
    string LoaiThongBao,
    string? MaSvNhan,
    Guid? MaNvNhan,
    DuLieuThongBao DuLieu,
    string? DoiTuongLoai = null,
    string? DoiTuongId = null,
    string? KhoaTrungLap = null);
