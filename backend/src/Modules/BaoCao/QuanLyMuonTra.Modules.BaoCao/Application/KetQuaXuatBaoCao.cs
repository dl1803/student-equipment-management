using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed record KetQuaXuatBaoCao(
    string KieuNoiDung,
    byte[] NoiDung,
    NgonNguUngDung NgonNguThucTe = NgonNguUngDung.Vi);

public static class KieuNoiDungBaoCao
{
    public const string Json = "application/json";

    public const string Xlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    public const string Csv = "text/csv";
}
