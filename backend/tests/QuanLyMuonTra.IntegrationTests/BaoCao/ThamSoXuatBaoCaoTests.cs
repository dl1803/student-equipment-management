using QuanLyMuonTra.Modules.BaoCao.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

public sealed class ThamSoXuatBaoCaoTests
{
    [Theory]
    [InlineData("khong-co")]
    [InlineData("")]
    [InlineData("TINH-TRANG-KHO")]
    [InlineData(null)]
    public void UC16_LoaiKhongThuocSauLoai_Tra404KhongTimThay(string? loai)
    {
        var loi = Assert.Throws<LoiNghiepVuException>(() => ThamSoXuatBaoCao.Phan(loai, null, null, null));

        Assert.Equal("KHONG_TIM_THAY", loi.MaLoi);
        Assert.Equal(404, loi.MaHttp);
    }

    [Theory]
    [InlineData("pdf")]
    [InlineData("JSON")]
    [InlineData("xls")]
    [InlineData("json ")]
    public void UC16_DinhDangKhongThuocEnum_Tra400(string dinhDang)
    {
        var loi = Assert.Throws<LoiNghiepVuException>(() => ThamSoXuatBaoCao.Phan(LoaiBaoCao.QuaHan, dinhDang, null, null));

        Assert.Equal("DU_LIEU_KHONG_HOP_LE", loi.MaLoi);
        Assert.Equal(400, loi.MaHttp);
    }

    [Theory]
    [InlineData("abc", null)]
    [InlineData("2026-13-01", null)]
    [InlineData("2026-02-30", null)]
    [InlineData("01/11/2026", null)]
    [InlineData("2026-11-1", null)]
    [InlineData(null, "2026-1-01")]
    [InlineData(null, "xyz")]
    [InlineData("2026-11-10", "2026-11-09")]
    public void UC16_NgaySaiHoacDaoNguoc_Tra400(string? tuNgay, string? denNgay)
    {
        var loi = Assert.Throws<LoiNghiepVuException>(() => ThamSoXuatBaoCao.Phan(LoaiBaoCao.HuHongMat, "csv", tuNgay, denNgay));

        Assert.Equal("DU_LIEU_KHONG_HOP_LE", loi.MaLoi);
        Assert.Equal(400, loi.MaHttp);
    }

    [Fact]
    public void UC16_TinhTrangKho_NgayDaoNguoc_VanTra400()
    {
        var loi = Assert.Throws<LoiNghiepVuException>(
            () => ThamSoXuatBaoCao.Phan(LoaiBaoCao.TinhTrangKho, "json", "2026-11-10", "2026-11-01"));

        Assert.Equal("DU_LIEU_KHONG_HOP_LE", loi.MaLoi);
    }

    [Fact]
    public void UC16_LoaiLaVaThamSoSai_UuTienLoi404TruocLoi400()
    {
        var loi = Assert.Throws<LoiNghiepVuException>(() => ThamSoXuatBaoCao.Phan("khong-co", "pdf", "abc", "xyz"));

        Assert.Equal("KHONG_TIM_THAY", loi.MaLoi);
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData("", "", " ")]
    public void UC16_ThamSoBoTrong_MacDinhJsonVaKhongGioiHanNgay(string? dinhDang, string? tuNgay, string? denNgay)
    {
        var thamSo = ThamSoXuatBaoCao.Phan(LoaiBaoCao.QuaHan, dinhDang, tuNgay, denNgay);

        Assert.Equal(LoaiBaoCao.QuaHan, thamSo.Loai);
        Assert.Equal(DinhDangBaoCao.Json, thamSo.DinhDang);
        Assert.Null(thamSo.TuNgay);
        Assert.Null(thamSo.DenNgay);
    }

    [Theory]
    [InlineData("json", DinhDangBaoCao.Json)]
    [InlineData("xlsx", DinhDangBaoCao.Xlsx)]
    [InlineData("csv", DinhDangBaoCao.Csv)]
    public void UC16_DinhDangHopLe_PhanDungEnum(string dinhDang, DinhDangBaoCao kyVong)
    {
        var thamSo = ThamSoXuatBaoCao.Phan(LoaiBaoCao.BaoTriThanhLy, dinhDang, null, null);

        Assert.Equal(kyVong, thamSo.DinhDang);
    }

    [Theory]
    [InlineData("2026-11-14", null)]
    [InlineData(null, "2026-11-14")]
    [InlineData("2026-11-14", "2026-11-14")]
    [InlineData("2026-11-14", "2026-11-15")]
    public void UC16_KhoangNgayMotDauHaiDauBangNhau_HopLe(string? tuNgay, string? denNgay)
    {
        var thamSo = ThamSoXuatBaoCao.Phan(LoaiBaoCao.ViPhamSinhVien, "xlsx", tuNgay, denNgay);

        DateOnly? kyVongTu = tuNgay is null ? null : DateOnly.Parse(tuNgay);
        DateOnly? kyVongDen = denNgay is null ? null : DateOnly.Parse(denNgay);

        Assert.Equal(kyVongTu, thamSo.TuNgay);
        Assert.Equal(kyVongDen, thamSo.DenNgay);
    }
}
