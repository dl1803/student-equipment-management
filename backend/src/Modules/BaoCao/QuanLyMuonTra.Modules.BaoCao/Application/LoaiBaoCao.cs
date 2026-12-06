namespace QuanLyMuonTra.Modules.BaoCao.Application;

public static class LoaiBaoCao
{
    public const string TinhTrangKho = "tinh-trang-kho";

    public const string QuaHan = "qua-han";

    public const string HuHongMat = "hu-hong-mat";

    public const string TanSuatMuon = "tan-suat-muon";

    public const string ViPhamSinhVien = "vi-pham-sinh-vien";

    public const string BaoTriThanhLy = "bao-tri-thanh-ly";

    public static IReadOnlyList<string> TatCa { get; } =
    [
        TinhTrangKho,
        QuaHan,
        HuHongMat,
        TanSuatMuon,
        ViPhamSinhVien,
        BaoTriThanhLy
    ];
}
