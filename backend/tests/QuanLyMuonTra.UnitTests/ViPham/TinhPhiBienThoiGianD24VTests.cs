using System.Globalization;
using QuanLyMuonTra.Modules.ViPham.Domain;

namespace QuanLyMuonTra.UnitTests.ViPham;

public class TinhPhiBienThoiGianD24VTests
{
    private const int AnHanPhut = 15;
    private const int SoNgayKhoa = 3;
    private static readonly TimeSpan GioVn = TimeSpan.FromHours(7);

    private static DateTimeOffset Vn(int thang, int ngay, int gio, int phut, int giay)
    {
        return new DateTimeOffset(2026, thang, ngay, gio, phut, giay, GioVn);
    }

    [Theory]
    [InlineData(899, 0)]
    [InlineData(900, 0)]
    [InlineData(901, 1)]
    public void NFR09_BienAnHanMuoiLamPhutTheoGiay_ChiTinhTreKhiVuotDungMocQuaMotGiay(int giaySauHan, int soNgayMongDoi)
    {
        var hanTra = Vn(11, 16, 10, 0, 0);

        var soNgayTre = TinhPhi.SoNgayTre(hanTra, hanTra.AddSeconds(giaySauHan), AnHanPhut);

        Assert.Equal(soNgayMongDoi, soNgayTre);
    }

    [Theory]
    [InlineData(5, 0, 0)]
    [InlineData(5, 1, 1)]
    public void NFR09_AnHanQuaNuaDemVnTheoGiay_ChiTinhMotNgayKhiVuotMocQuaMotGiay(int phut, int giay, int soNgayMongDoi)
    {
        var hanTra = Vn(11, 16, 23, 50, 0);

        var soNgayTre = TinhPhi.SoNgayTre(hanTra, Vn(11, 17, 0, phut, giay), AnHanPhut);

        Assert.Equal(soNgayMongDoi, soNgayTre);
    }

    [Theory]
    [InlineData(13, 0, 0, 0, false)]
    [InlineData(13, 23, 59, 59, false)]
    [InlineData(14, 0, 0, 0, true)]
    public void BR66_NguongKhoaBaNgay_TinhTheoNgayLichVnQuaNuaDem(int ngay, int gio, int phut, int giay, bool khoaMongDoi)
    {
        var hanTra = Vn(11, 10, 23, 50, 0);

        var soNgayTre = TinhPhi.SoNgayTre(hanTra, Vn(11, ngay, gio, phut, giay), AnHanPhut);

        Assert.Equal(khoaMongDoi, soNgayTre > SoNgayKhoa);
    }

    [Fact]
    public void BR66_NguongKhoaBaNgay_HaiThoiDiemCungNgayUtcNhungKhacNgayVn_RaHaiKetQuaKhacNhau()
    {
        var hanTra = Vn(11, 10, 23, 50, 0);
        var truocNuaDemVn = Vn(11, 13, 23, 59, 59).ToUniversalTime();
        var dungNuaDemVn = Vn(11, 14, 0, 0, 0).ToUniversalTime();

        Assert.Equal(truocNuaDemVn.UtcDateTime.Date, dungNuaDemVn.UtcDateTime.Date);
        Assert.Equal(3, TinhPhi.SoNgayTre(hanTra, truocNuaDemVn, AnHanPhut));
        Assert.Equal(4, TinhPhi.SoNgayTre(hanTra, dungNuaDemVn, AnHanPhut));
    }

    [Theory]
    [InlineData("2026-10-31T23:59:59+07:00", false)]
    [InlineData("2026-11-01T00:00:00+07:00", true)]
    [InlineData("2026-10-31T16:59:59+00:00", false)]
    [InlineData("2026-10-31T17:00:00+00:00", true)]
    public void BR61_MocMatBaMuoiNgay_TinhTheoNgayLichVnTheoGiayCaHaiMuiGio(string thoiDiem, bool quaMocMongDoi)
    {
        var hanTra = Vn(10, 1, 17, 0, 0);

        var ketQua = TinhPhi.QuaMocBaoMat(hanTra, DateTimeOffset.Parse(thoiDiem, CultureInfo.InvariantCulture));

        Assert.Equal(quaMocMongDoi, ketQua);
    }

    [Theory]
    [InlineData(1000000, 50000)]
    [InlineData(30000, 30000)]
    public void BR57_BR58_TreVuotAnHanMotPhut_TinhDungMotNgayVaApTranGiaTriHienHanh(int giaTriHienHanh, int phiMongDoi)
    {
        var hanTra = Vn(11, 16, 10, 0, 0);

        var soNgayTre = TinhPhi.SoNgayTre(hanTra, hanTra.AddMinutes(16), AnHanPhut);

        Assert.Equal(1, soNgayTre);
        Assert.Equal(phiMongDoi, TinhPhi.PhiTre(soNgayTre, 50000m, giaTriHienHanh));
    }
}
