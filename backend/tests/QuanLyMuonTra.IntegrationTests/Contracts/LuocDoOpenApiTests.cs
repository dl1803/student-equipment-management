namespace QuanLyMuonTra.IntegrationTests.Contracts;

public class LuocDoOpenApiTests
{
    [Fact]
    public void Phang_PhieuMuon_GomTruongCuaPhieuMuonTomTatVaDsChiTiet()
    {
        var phang = LuocDoOpenApi.Hien.Phang("PhieuMuon");

        Assert.True(phang.Truong.ContainsKey("maPhieu"));
        Assert.True(phang.Truong.ContainsKey("dsChiTiet"));
        Assert.True(phang.Truong["maYeuCau"].ChoPhepNull);
        Assert.Equal("date-time", phang.Truong["ngayGioHenTra"].DinhDang);
        Assert.Contains("dsChiTiet", phang.BatBuoc);
        Assert.Contains("maPhieu", phang.BatBuoc);
        Assert.DoesNotContain("maYeuCau", phang.BatBuoc);
    }

    [Fact]
    public void Truong_KetQuaKiemTra_DocDuEnumVaBoGiaTriNull()
    {
        var truong = LuocDoOpenApi.Hien.Schema("ChiTietPhieuMuon").Truong["ketQuaKiemTra"];

        Assert.True(truong.ChoPhepNull);
        Assert.Equal("NGUYEN_VEN,HU_HONG,THIEU_PHU_KIEN,MAT", string.Join(',', truong.GiaTriEnum));
    }

    [Fact]
    public void OneOf_LapPhieuMuonRequest_DocDuBienTheVaDiscriminator()
    {
        var schema = LuocDoOpenApi.Hien.Schema("LapPhieuMuonRequest");

        Assert.Equal("GiaoTheoPhieuYeuCau,GiaoTheoDangKyCho,GiaoTrucTiep", string.Join(',', schema.OneOf));
        Assert.Equal("nguon", schema.TenPhanBiet);
        Assert.Equal("GiaoTheoPhieuYeuCau", schema.AnhXaPhanBiet["PHIEU_YEU_CAU"]);
        Assert.Equal("GiaoTrucTiep", schema.AnhXaPhanBiet["TRUC_TIEP"]);
    }

    [Fact]
    public void ThaoTac_Duyet_DocDuMaPhanHoiSchemaVaDanhSachMaLoi()
    {
        var luocDo = LuocDoOpenApi.Hien;
        const string khoa = "POST /api/v1/quay/phieu-yeu-cau-muon/{ma}/duyet";

        Assert.True(luocDo.TryLayPhanHoi(khoa, 200, out var thanhCong));
        Assert.Equal("PhieuYeuCauMuonQuay", thanhCong!.Schema);

        Assert.True(luocDo.TryLayPhanHoi(khoa, 409, out var xungDot));
        Assert.Contains("TRANG_THAI_KHONG_HOP_LE", xungDot!.DsMaLoi);

        Assert.True(luocDo.TryLayPhanHoi(khoa, 403, out var camTruyCap));
        Assert.Equal("KhongDuQuyenNhanVienTheoPhong", camTruyCap!.PhanHoiChung);
        Assert.Contains("PHONG_CHUA_CAP_QUYEN", luocDo.MaLoiPhanHoiChung("KhongDuQuyenNhanVienTheoPhong"));
    }

    [Fact]
    public void KiemTraJson_PhatHienThieuTruongNullKhongChoPhepVaTruongThua()
    {
        using var tai = System.Text.Json.JsonDocument.Parse(
            """{"maLoi":"KHONG_CO_TRONG_ENUM","thongDiep":null,"truongLa":1}""");

        var loi = LuocDoOpenApi.Hien.KiemTraJson("LyDo", tai.RootElement);

        Assert.Contains(loi, l => l.Contains("maLoi") && l.Contains("ngoài enum"));
        Assert.Contains(loi, l => l.Contains("thongDiep") && l.Contains("null"));
        Assert.Contains(loi, l => l.Contains("truongLa"));
    }
}
