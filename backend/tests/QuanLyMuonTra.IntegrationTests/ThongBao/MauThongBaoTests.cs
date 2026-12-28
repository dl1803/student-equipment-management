using QuanLyMuonTra.Modules.ThongBao.Application;
using QuanLyMuonTra.Modules.ThongBao.Contracts;

namespace QuanLyMuonTra.IntegrationTests.ThongBao;

public sealed class MauThongBaoTests
{
    private static readonly DateTimeOffset Moc = new(2026, 11, 20, 7, 30, 0, TimeSpan.Zero);

    private static readonly (string Loai, DuLieuThongBao DuLieu, string[] KyVong)[] CacLoai =
    [
        (MaLoaiThongBao.NhacHanTra, new DuLieuNhacHanTra("PM-1", Moc), ["PM-1", "14:30 ngày 20/11/2026"]),
        (MaLoaiThongBao.QuaHan, new DuLieuQuaHan("PM-2", Moc), ["PM-2", "14:30 ngày 20/11/2026"]),
        (MaLoaiThongBao.ThietBiChoSanSang, new DuLieuThietBiChoSanSang("Laptop", Moc), ["Laptop", "14:30 ngày 20/11/2026"]),
        (MaLoaiThongBao.DuyetHoacTuChoi, new DuLieuDuyetYeuCau("YC-3", Moc), ["YC-3", "14:30 ngày 20/11/2026"]),
        (MaLoaiThongBao.DuyetHoacTuChoi, new DuLieuTuChoiYeuCau("YC-4", "Thiếu giấy xác nhận"), ["YC-4", "Thiếu giấy xác nhận"]),
        (MaLoaiThongBao.ViPhamPhiPhat, new DuLieuViPhamPhiPhat("BB-4", 240_000), ["BB-4", "240.000 đồng"]),
        (MaLoaiThongBao.NhacBaoTri, new DuLieuNhacBaoTri("TB-5", new DateOnly(2026, 11, 20)), ["TB-5", "20/11/2026"])
    ];

    [Fact]
    public void MoiLoaiThongBao_CoMauDayDu_KhongConDauNgoacNhon()
    {
        foreach (var (loai, duLieu, kyVong) in CacLoai)
        {
            var noiDung = MauThongBao.TaoNoiDungUngDung(loai, duLieu);

            Assert.False(string.IsNullOrWhiteSpace(MauThongBao.TieuDe(loai)));
            Assert.DoesNotContain("{", noiDung);
            Assert.DoesNotContain("}", noiDung);
            foreach (var giaTri in kyVong)
            {
                Assert.Contains(giaTri, noiDung);
            }
        }
    }

    [Fact]
    public void ThieuThamSoChuoi_NemArgumentExceptionNeuTenThamSo()
    {
        var loi = Assert.Throws<ArgumentException>(() =>
            MauThongBao.TaoNoiDungUngDung(MaLoaiThongBao.NhacHanTra, new DuLieuNhacHanTra("", Moc)));

        Assert.Contains("maPhieu", loi.Message);
    }

    [Fact]
    public void ThamSoRong_CoiNhuThieu()
    {
        Assert.Throws<ArgumentException>(() =>
            MauThongBao.TaoNoiDungUngDung(MaLoaiThongBao.NhacHanTra, new DuLieuNhacHanTra("  ", Moc)));
    }

    [Fact]
    public void LoaiKhongKhopDuLieu_NemArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            MauThongBao.TaoNoiDungUngDung(MaLoaiThongBao.NhacHanTra, new DuLieuQuaHan("PM-1", Moc)));
    }

    [Fact]
    public void LoaiKhongCoMau_NemArgumentException()
    {
        Assert.Throws<ArgumentException>(() => MauThongBao.TieuDe("NHAC_NHO_NV"));
        Assert.Throws<ArgumentException>(() =>
            MauThongBao.TaoNoiDungUngDung("NHAC_NHO_NV", new DuLieuNhacHanTra("PM-1", Moc)));
    }

    [Fact]
    public void EmailHtml_MaHoaKyTuDacBietCuaThamSo()
    {
        var html = MauThongBao.TaoNoiDungEmailHtml(
            MaLoaiThongBao.NhacHanTra,
            new DuLieuNhacHanTra("<b>PM-1</b>&", Moc));

        Assert.StartsWith("<p>", html);
        Assert.EndsWith("</p>", html);
        Assert.Contains("&lt;b&gt;PM-1&lt;/b&gt;&amp;", html);
        Assert.DoesNotContain("<b>", html);
    }

    [Fact]
    public void ThamSoChuaDauNgoacNhon_KhongBiThayLanHai()
    {
        var noiDung = MauThongBao.TaoNoiDungUngDung(
            MaLoaiThongBao.NhacHanTra,
            new DuLieuNhacHanTra("{hanTra}", Moc));

        Assert.Contains("Phiếu mượn {hanTra} sắp đến hạn", noiDung);
    }

    [Fact]
    public void EmailHtml_ThamSoCoXuongDong_ChuyenThanhTheBr()
    {
        var html = MauThongBao.TaoNoiDungEmailHtml(
            MaLoaiThongBao.DuyetHoacTuChoi,
            new DuLieuTuChoiYeuCau("YC-1", "Dong 1\nDong 2\r\nDong 3"));

        Assert.Contains("Dong 1<br/>Dong 2<br/>Dong 3", html);
        Assert.DoesNotContain("\n", html);
        Assert.DoesNotContain("\r", html);
    }
}
