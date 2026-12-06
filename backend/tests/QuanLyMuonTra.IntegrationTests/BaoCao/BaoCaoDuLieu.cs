namespace QuanLyMuonTra.IntegrationTests.BaoCao;

internal static class BaoCaoDuLieu
{
    public const string TenBoSuuTap = "D17-N-bao-cao-kho-va-qua-han";
    public const string TepKho = "D17-N-du-lieu-thu-kho.sql";
    public const string TepQuaHan = "D17-N-du-lieu-thu-qua-han.sql";
    public const string TepHuHongMatVaTanSuat = "D18-N-du-lieu-thu.sql";
    public const string TepViPham = "D19-N-du-lieu-thu-vi-pham.sql";
    public const string TepBaoTriThanhLy = "D19-N-du-lieu-thu-bao-tri.sql";

    public static readonly string[] TatCaTep =
    [
        TepKho,
        TepQuaHan,
        TepHuHongMatVaTanSuat,
        TepViPham,
        TepBaoTriThanhLy
    ];

    public static readonly DateTimeOffset BayGio = new(2026, 11, 28, 5, 0, 0, TimeSpan.Zero);

    public static readonly Guid P1 = Guid.Parse("019c0000-0000-7000-8000-0000000c1701");
    public static readonly Guid P2 = Guid.Parse("019c0000-0000-7000-8000-0000000c1702");
    public static readonly Guid LoaiA = Guid.Parse("019c0000-0000-7000-8000-0000000c1711");
    public static readonly Guid LoaiB = Guid.Parse("019c0000-0000-7000-8000-0000000c1712");
    public static readonly Guid LoaiD18A = Guid.Parse("019c0000-0000-7000-8000-0000000c1811");
    public static readonly Guid LoaiD18B = Guid.Parse("019c0000-0000-7000-8000-0000000c1812");
    public static readonly Guid LoaiD18C = Guid.Parse("019c0000-0000-7000-8000-0000000c1813");
}
