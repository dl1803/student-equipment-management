using System.Globalization;
using System.Net;
using QuanLyMuonTra.Modules.ThongBao.Application;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.ThongBao;

public sealed class MauThongBaoTests
{
    private static readonly DateTimeOffset Moc = new(2026, 12, 15, 17, 5, 0, TimeSpan.Zero); // 16/12/2026 00:05 UTC+7

    private static readonly (string Loai, DuLieuThongBao DuLieu, string TieuDeVi, string[] KyVongVi, string TieuDeEn, string[] KyVongEn)[] CacLoai =
    [
        (
            MaLoaiThongBao.NhacHanTra,
            new DuLieuNhacHanTra("PM-1", Moc),
            "Nhắc hạn trả thiết bị",
            ["PM-1", "00:05 ngày 16/12/2026"],
            "Equipment return reminder",
            ["Loan PM-1 is due at 16 Dec 2026 00:05."]),
        (
            MaLoaiThongBao.QuaHan,
            new DuLieuQuaHan("PM-2", Moc),
            "Phiếu mượn đã quá hạn",
            ["PM-2", "00:05 ngày 16/12/2026"],
            "Overdue loan",
            ["Loan PM-2 was due at 16 Dec 2026 00:05."]),
        (
            MaLoaiThongBao.ThietBiChoSanSang,
            new DuLieuThietBiChoSanSang("Laptop", Moc),
            "Thiết bị bạn đăng ký chờ đã sẵn sàng",
            ["Laptop", "00:05 ngày 16/12/2026"],
            "Your equipment is ready",
            ["Laptop is ready.", "before 16 Dec 2026 00:05."]),
        (
            MaLoaiThongBao.DuyetHoacTuChoi,
            new DuLieuDuyetYeuCau("YC-3", Moc),
            "Kết quả xử lý yêu cầu mượn",
            ["YC-3", "đã được duyệt", "00:05 ngày 16/12/2026"],
            "Loan request decision",
            ["Loan request YC-3 was approved.", "before 16 Dec 2026 00:05."]),
        (
            MaLoaiThongBao.DuyetHoacTuChoi,
            new DuLieuTuChoiYeuCau("YC-4", "Thiếu giấy xác nhận"),
            "Kết quả xử lý yêu cầu mượn",
            ["YC-4", "đã bị từ chối", "Lý do: Thiếu giấy xác nhận"],
            "Loan request decision",
            ["Loan request YC-4 was rejected. Reason: Thiếu giấy xác nhận"]),
        (
            MaLoaiThongBao.ViPhamPhiPhat,
            new DuLieuViPhamPhiPhat("BB-4", 240_000),
            "Biên bản vi phạm mới",
            ["BB-4", "240.000 đồng"],
            "New violation record",
            ["violation record BB-4 is 240,000\u00A0VND."]),
        (
            MaLoaiThongBao.NhacBaoTri,
            new DuLieuNhacBaoTri("TB-5", new DateOnly(2026, 1, 3)),
            "Thiết bị đến hạn bảo trì",
            ["TB-5", "03/01/2026"],
            "Maintenance reminder",
            ["Equipment TB-5 is due for scheduled maintenance on 03 Jan 2026."])
    ];

    [Fact]
    public void B13_MoiLoaiThongBao_CoMauSongNguDayDu_KhongConDauNgoacNhon()
    {
        foreach (var (loai, duLieu, tieuDeVi, kyVongVi, tieuDeEn, kyVongEn) in CacLoai)
        {
            var noiDungVi = MauThongBao.TaoNoiDungUngDung(loai, duLieu, NgonNguUngDung.Vi);
            var noiDungEn = MauThongBao.TaoNoiDungUngDung(loai, duLieu, NgonNguUngDung.En);

            Assert.Equal(tieuDeVi, MauThongBao.TieuDe(loai, NgonNguUngDung.Vi));
            Assert.Equal(tieuDeEn, MauThongBao.TieuDe(loai, NgonNguUngDung.En));
            Assert.DoesNotContain("{", noiDungVi);
            Assert.DoesNotContain("}", noiDungVi);
            Assert.DoesNotContain("{", noiDungEn);
            Assert.DoesNotContain("}", noiDungEn);
            foreach (var giaTri in kyVongVi)
            {
                Assert.Contains(giaTri, noiDungVi);
            }

            foreach (var giaTri in kyVongEn)
            {
                Assert.Contains(giaTri, noiDungEn);
            }
        }
    }

    [Fact]
    public void B13_DinhDangKhongPhuThuocCultureMay()
    {
        var cu = CultureInfo.CurrentCulture;
        try
        {
            foreach (var tenCulture in new[] { "vi-VN", "en-US", "fr-FR" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(tenCulture);
                Assert.Equal(
                    "Biên bản vi phạm BB-1 đã được lập với tổng số tiền 1.250.000 đồng. Vui lòng nộp tiền trực tiếp tại quầy.",
                    MauThongBao.TaoNoiDungUngDung(MaLoaiThongBao.ViPhamPhiPhat, new DuLieuViPhamPhiPhat("BB-1", 1_250_000), NgonNguUngDung.Vi));
                Assert.Equal(
                    "The total due for violation record BB-1 is 1,250,000\u00A0VND. Please pay at the service counter.",
                    MauThongBao.TaoNoiDungUngDung(MaLoaiThongBao.ViPhamPhiPhat, new DuLieuViPhamPhiPhat("BB-1", 1_250_000), NgonNguUngDung.En));
                Assert.Equal(
                    "Equipment TB-1 is due for scheduled maintenance on 03 Jan 2026.",
                    MauThongBao.TaoNoiDungUngDung(MaLoaiThongBao.NhacBaoTri, new DuLieuNhacBaoTri("TB-1", new DateOnly(2026, 1, 3)), NgonNguUngDung.En));
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = cu;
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
    public void LoaiKhongCoMau_NemArgumentException_VaDuPhongTieuDeCu()
    {
        Assert.Throws<ArgumentException>(() => MauThongBao.TieuDe("NHAC_NHO_NV"));
        Assert.Throws<ArgumentException>(() => MauThongBao.TieuDe("NHAC_NHO_NV", NgonNguUngDung.En));
        Assert.Throws<ArgumentException>(() =>
            MauThongBao.TaoNoiDungUngDung("NHAC_NHO_NV", new DuLieuNhacHanTra("PM-1", Moc)));
        Assert.Equal("Thông báo từ EquiLend", MauThongBao.TieuDeHoacDuPhongVi("NHAC_NHO_NV"));
        Assert.Equal("Nhắc hạn trả thiết bị", MauThongBao.TieuDeHoacDuPhongVi(MaLoaiThongBao.NhacHanTra));
    }

    [Fact]
    public void B16_EmailHtml_MaHoaKyTuDacBietCuaThamSo_ChongChenHtmlVaPlaceholderGia()
    {
        const string lyDo = "<script>alert('x')</script> & \"quote\" {maYeuCau}\r\nDòng 2\nDòng 3";
        var vanBanVi = MauThongBao.TaoNoiDungUngDung(
            MaLoaiThongBao.DuyetHoacTuChoi,
            new DuLieuTuChoiYeuCau("YC-1", lyDo),
            NgonNguUngDung.Vi);
        var vanBanEn = MauThongBao.TaoNoiDungUngDung(
            MaLoaiThongBao.DuyetHoacTuChoi,
            new DuLieuTuChoiYeuCau("YC-1", lyDo),
            NgonNguUngDung.En);
        var htmlEn = MauThongBao.TaoNoiDungEmailHtml(
            MaLoaiThongBao.DuyetHoacTuChoi,
            new DuLieuTuChoiYeuCau("YC-1", lyDo),
            NgonNguUngDung.En);

        Assert.Contains(lyDo, vanBanVi);
        Assert.Contains(lyDo, vanBanEn);
        Assert.StartsWith("<p>", htmlEn);
        Assert.EndsWith("</p>", htmlEn);
        Assert.DoesNotContain("<script>", htmlEn);
        Assert.Contains("&lt;script&gt;alert(&#39;x&#39;)&lt;/script&gt; &amp; &quot;quote&quot; {maYeuCau}<br/>", htmlEn);
        Assert.Contains($"<br/>{WebUtility.HtmlEncode("Dòng 2")}<br/>{WebUtility.HtmlEncode("Dòng 3")}</p>", htmlEn);
        Assert.DoesNotContain("\n", htmlEn);
        Assert.DoesNotContain("\r", htmlEn);
    }

    [Fact]
    public void B16_ThamSoChuaDauNgoacNhon_KhongBiThayLanHai_VaTieuDeKhongXuongDong()
    {
        var noiDungVi = MauThongBao.TaoNoiDungUngDung(
            MaLoaiThongBao.NhacHanTra,
            new DuLieuNhacHanTra("{hanTra}", Moc),
            NgonNguUngDung.Vi);
        var noiDungEn = MauThongBao.TaoNoiDungUngDung(
            MaLoaiThongBao.ThietBiChoSanSang,
            new DuLieuThietBiChoSanSang("{hanGiuCho}", Moc),
            NgonNguUngDung.En);

        Assert.Contains("Phiếu mượn {hanTra} sắp đến hạn", noiDungVi);
        Assert.Contains("{hanGiuCho} is ready.", noiDungEn);
        Assert.DoesNotContain("\r", MauThongBao.TieuDe(MaLoaiThongBao.DuyetHoacTuChoi, NgonNguUngDung.En));
        Assert.DoesNotContain("\n", MauThongBao.TieuDe(MaLoaiThongBao.DuyetHoacTuChoi, NgonNguUngDung.En));
    }
}
