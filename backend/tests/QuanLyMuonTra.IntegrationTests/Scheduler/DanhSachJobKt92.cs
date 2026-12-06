namespace QuanLyMuonTra.IntegrationTests.Scheduler;

public static class DanhSachJobKt92
{
    public static readonly (string MaJob, string TenJob, TimeSpan ChuKy)[] ChinJob =
    [
        ("J1", "NhacHanTra", TimeSpan.FromMinutes(1)),
        ("J2", "DanhDauQuaHan", TimeSpan.FromMinutes(1)),
        ("J3", "KhoaQuyenMuon", TimeSpan.FromMinutes(1)),
        ("J4", "HetHanGiuCho", TimeSpan.FromMinutes(1)),
        ("J5", "HetHieuLucPhieuChoDuyet", TimeSpan.FromMinutes(1)),
        ("J6", "NhacBaoTri", TimeSpan.FromHours(1)),
        ("J7", "GuiEmail", TimeSpan.FromMinutes(1)),
        ("J8", "DongBoSinhVien", TimeSpan.FromMinutes(30)),
        ("J9", "DonAnhMoCo", TimeSpan.FromDays(1))
    ];

    public static IEnumerable<object[]> MaJobTheoDoi() => ChinJob.Select(j => new object[] { j.MaJob });
}

