namespace QuanLyMuonTra.Modules.MuonTra.Contracts;

public record GiuChoHetHanEvent(
    string MaSv,
    string? MaYeuCau,
    string? MaDangKy,
    DateTimeOffset ThoiDiemHetHan
);
