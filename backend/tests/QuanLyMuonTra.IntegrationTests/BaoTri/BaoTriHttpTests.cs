using System.Net;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.IntegrationTests.TaiKhoan;

namespace QuanLyMuonTra.IntegrationTests.BaoTri;

public sealed class BaoTriHttpTests : NhanVienQuanTriTestBase
{
    private const string DuongDanBaoTri = "/api/v1/quay/bao-tri";
    private const string DuongDanDenHan = "/api/v1/quay/bao-tri/den-han";

    [CanKetNoiTestFact]
    public async Task UC11_Http_LapDinhKy_GoiLanHai_Tra409VaKhongTaoHoSoMoThuHai()
    {
        var nhanVien = await TaoNhanVienQuaApiAsync();
        var phong = await ThemPhongAsync();
        await CapQuyenPhongAsync(nhanVien.Ma, phong);
        var maLoai = await TaoLoaiAsync();
        var maThietBi = await TaoThietBiAsync(maLoai, phong, "SAN_SANG");
        try
        {
            var token = (await DangNhapNhanVienAsync(nhanVien.TenDangNhap, MatKhauNhanVien)).AccessToken;

            var lanMot = await LapDinhKyAsync(token, maThietBi);
            Assert.Equal(HttpStatusCode.Created, lanMot.StatusCode);
            var json = await DocJsonAsync(lanMot);
            Assert.NotEqual(Guid.Empty, json.GetProperty("maBaoTri").GetGuid());
            Assert.Equal(maThietBi, json.GetProperty("maThietBi").GetString());
            Assert.Equal("BAO_TRI_DINH_KY", json.GetProperty("loaiThucHien").GetString());
            Assert.Equal("DANG_BAO_TRI_SUA_CHUA", await TinhTrangAsync(maThietBi));
            Assert.Equal(1, await DemHoSoMoAsync(maThietBi));

            var lanHai = await LapDinhKyAsync(token, maThietBi);
            await KiemTraLoiAsync(lanHai, HttpStatusCode.Conflict, "TRANG_THAI_KHONG_HOP_LE");
            Assert.Equal(1, await DemHoSoMoAsync(maThietBi));
            Assert.Equal(1, await DemHoSoAsync(maThietBi));
        }
        finally
        {
            await DonDepAsync([maThietBi], maLoai);
        }
    }

    [CanKetNoiTestFact]
    public async Task UC11_Http_PhamViQuyen_NhanVienChuaCapPhong_BiChanVaDuLieuKhongDoi()
    {
        var nvCoQuyen = await TaoNhanVienQuaApiAsync();
        var nvKhongQuyen = await TaoNhanVienQuaApiAsync();
        var phong = await ThemPhongAsync();
        await CapQuyenPhongAsync(nvCoQuyen.Ma, phong);
        var maLoai = await TaoLoaiAsync();
        var thietBiSanSang = await TaoThietBiAsync(maLoai, phong, "SAN_SANG");
        var thietBiDangBaoTri = await TaoThietBiAsync(maLoai, phong, "DANG_BAO_TRI_SUA_CHUA");
        var maBaoTri = Guid.CreateVersion7();
        await ThemHoSoMoAsync(maBaoTri, thietBiDangBaoTri, nvCoQuyen.Ma);
        try
        {
            var tokenCoQuyen = (await DangNhapNhanVienAsync(nvCoQuyen.TenDangNhap, MatKhauNhanVien)).AccessToken;
            var tokenKhongQuyen = (await DangNhapNhanVienAsync(nvKhongQuyen.TenDangNhap, MatKhauNhanVien)).AccessToken;

            var lap = await LapDinhKyAsync(tokenKhongQuyen, thietBiSanSang);
            await KiemTraLoiAsync(lap, HttpStatusCode.Forbidden, "PHONG_CHUA_CAP_QUYEN");
            Assert.Equal("SAN_SANG", await TinhTrangAsync(thietBiSanSang));
            Assert.Equal(0, await DemHoSoAsync(thietBiSanSang));

            var hoanThanh = await HoanThanhAsync(tokenKhongQuyen, maBaoTri, "Thay linh kiện", DateTimeOffset.UtcNow);
            await KiemTraLoiAsync(hoanThanh, HttpStatusCode.Forbidden, "PHONG_CHUA_CAP_QUYEN");
            Assert.Equal(1, await DemHoSoMoAsync(thietBiDangBaoTri));
            Assert.Equal("DANG_BAO_TRI_SUA_CHUA", await TinhTrangAsync(thietBiDangBaoTri));

            var dsKhongQuyen = await GuiAsync(HttpMethod.Get, $"{DuongDanDenHan}?maPhong={phong}", tokenKhongQuyen);
            Assert.Equal(HttpStatusCode.OK, dsKhongQuyen.StatusCode);
            var jsonKhongQuyen = await DocJsonAsync(dsKhongQuyen);
            Assert.Equal(0, jsonKhongQuyen.GetProperty("tongSo").GetInt32());
            Assert.Equal(0, jsonKhongQuyen.GetProperty("danhSach").GetArrayLength());

            var dsCoQuyen = await GuiAsync(HttpMethod.Get, $"{DuongDanDenHan}?maPhong={phong}", tokenCoQuyen);
            Assert.Equal(HttpStatusCode.OK, dsCoQuyen.StatusCode);
            var dsMa = (await DocJsonAsync(dsCoQuyen)).GetProperty("danhSach")
                .EnumerateArray()
                .Select(d => d.GetProperty("maThietBi").GetString())
                .ToArray();
            Assert.Contains(thietBiSanSang, dsMa);
            Assert.DoesNotContain(thietBiDangBaoTri, dsMa);
        }
        finally
        {
            await DonDepAsync([thietBiSanSang, thietBiDangBaoTri], maLoai);
        }
    }

    [CanKetNoiTestFact]
    public async Task UC11_Http_PhienDangNhapMoi_HoanThanhHoSo_ThanhCongRoiLanHai409_MaLa404_NgaySom400()
    {
        var nhanVien = await TaoNhanVienQuaApiAsync();
        var phong = await ThemPhongAsync();
        await CapQuyenPhongAsync(nhanVien.Ma, phong);
        var maLoai = await TaoLoaiAsync();
        var maThietBi = await TaoThietBiAsync(maLoai, phong, "SAN_SANG");
        try
        {
            var phienMot = (await DangNhapNhanVienAsync(nhanVien.TenDangNhap, MatKhauNhanVien)).AccessToken;
            var lap = await LapDinhKyAsync(phienMot, maThietBi);
            Assert.Equal(HttpStatusCode.Created, lap.StatusCode);
            var jsonLap = await DocJsonAsync(lap);
            var maBaoTri = jsonLap.GetProperty("maBaoTri").GetGuid();
            var ngayLap = jsonLap.GetProperty("ngayLap").GetDateTimeOffset().ToOffset(TimeSpan.FromHours(7));

            var phienHai = (await DangNhapNhanVienAsync(nhanVien.TenDangNhap, MatKhauNhanVien)).AccessToken;

            var khongCo = await HoanThanhAsync(phienHai, Guid.NewGuid(), "Thay linh kiện", ngayLap.AddMinutes(1));
            await KiemTraLoiAsync(khongCo, HttpStatusCode.NotFound, "KHONG_TIM_THAY");

            var ngaySom = await HoanThanhAsync(phienHai, maBaoTri, "Thay linh kiện", ngayLap.AddMinutes(-1));
            Assert.Equal(HttpStatusCode.BadRequest, ngaySom.StatusCode);
            var jsonNgaySom = await DocJsonAsync(ngaySom);
            Assert.Equal("DU_LIEU_KHONG_HOP_LE", jsonNgaySom.GetProperty("maLoi").GetString());
            var loiNgayHoanThanh = jsonNgaySom.GetProperty("errors").GetProperty("ngayHoanThanh");
            Assert.Equal(1, loiNgayHoanThanh.GetArrayLength());

            var thieuNoiDung = await HoanThanhAsync(phienHai, maBaoTri, "   ", ngayLap.AddMinutes(1));
            await KiemTraLoiAsync(thieuNoiDung, HttpStatusCode.BadRequest, "DU_LIEU_KHONG_HOP_LE");
            Assert.Equal(1, await DemHoSoMoAsync(maThietBi));
            Assert.Equal("DANG_BAO_TRI_SUA_CHUA", await TinhTrangAsync(maThietBi));

            var thanhCong = await HoanThanhAsync(phienHai, maBaoTri, "Thay linh kiện", ngayLap.AddMinutes(1));
            Assert.Equal(HttpStatusCode.OK, thanhCong.StatusCode);
            var jsonXong = await DocJsonAsync(thanhCong);
            Assert.Equal(maBaoTri, jsonXong.GetProperty("maBaoTri").GetGuid());
            Assert.Equal("DUA_VE_SAN_SANG", jsonXong.GetProperty("ketQua").GetString());
            Assert.Equal("SAN_SANG", await TinhTrangAsync(maThietBi));
            Assert.Equal(0, await DemHoSoMoAsync(maThietBi));

            var lanHai = await HoanThanhAsync(phienHai, maBaoTri, "Nội dung khác", ngayLap.AddMinutes(2));
            await KiemTraLoiAsync(lanHai, HttpStatusCode.Conflict, "TRANG_THAI_KHONG_HOP_LE");
            Assert.Equal("SAN_SANG", await TinhTrangAsync(maThietBi));
            Assert.Equal(1, await DemHoSoAsync(maThietBi));
        }
        finally
        {
            await DonDepAsync([maThietBi], maLoai);
        }
    }

    private async Task CapQuyenPhongAsync(Guid maNv, Guid maPhong)
    {
        var phanHoi = await GuiAsync(
            HttpMethod.Put,
            $"{DuongDan}/{maNv}/quyen-phong",
            TokenQuanTri,
            new { dsMaPhong = new[] { maPhong } });
        Assert.Equal(HttpStatusCode.OK, phanHoi.StatusCode);
    }

    private Task<HttpResponseMessage> LapDinhKyAsync(string token, string maThietBi) =>
        GuiAsync(HttpMethod.Post, DuongDanBaoTri, token, new { maThietBi, loaiThucHien = "BAO_TRI_DINH_KY" });

    private Task<HttpResponseMessage> HoanThanhAsync(string token, Guid maBaoTri, string noiDung, DateTimeOffset ngay) =>
        GuiAsync(
            HttpMethod.Post,
            $"{DuongDanBaoTri}/{maBaoTri}/hoan-thanh",
            token,
            new { noiDungThucHien = noiDung, ketQua = "DUA_VE_SAN_SANG", ngayHoanThanh = ngay });

    private async Task KiemTraLoiAsync(HttpResponseMessage phanHoi, HttpStatusCode trangThai, string maLoi)
    {
        Assert.Equal(trangThai, phanHoi.StatusCode);
        Assert.Equal(maLoi, (await DocJsonAsync(phanHoi)).GetProperty("maLoi").GetString());
    }

    private async Task<Guid> TaoLoaiAsync()
    {
        var maLoai = Guid.CreateVersion7();
        var tenLoai = $"D24N Loai {maLoai:N}";
        await ThucThiAsync($"""
            INSERT INTO danh_muc.loai_thiet_bi (ma_loai, ten_loai, chu_ky_bao_tri, phi_tre_moi_ngay, ngung_su_dung)
            VALUES ({maLoai}, {tenLoai}, 30, 50000, false)
            """);

        return maLoai;
    }

    private async Task<string> TaoThietBiAsync(Guid maLoai, Guid maPhong, string tinhTrang)
    {
        var hau = Guid.NewGuid().ToString("N")[..12];
        var maThietBi = $"D24N-TB-{hau}";
        var tenThietBi = $"D24N Thiet bi {hau}";
        await ThucThiAsync($"""
            INSERT INTO danh_muc.thiet_bi (ma_thiet_bi, ma_loai, ma_phong, ten_thiet_bi, ngay_nhap_kho, tinh_trang, ngung_su_dung)
            VALUES ({maThietBi}, {maLoai}, {maPhong}, {tenThietBi}, DATE '2026-01-01', {tinhTrang}, false);
            INSERT INTO danh_muc.lich_su_gia_tri (ma_lich_su, ma_thiet_bi, gia_tri)
            VALUES ({Guid.CreateVersion7()}, {maThietBi}, 10000000);
            """);

        return maThietBi;
    }

    private Task ThemHoSoMoAsync(Guid maBaoTri, string maThietBi, Guid maNv) =>
        ThucThiAsync($"""
            INSERT INTO bao_tri.bao_tri_sua_chua (ma_bao_tri, ma_thiet_bi, ma_nv_thuc_hien, ma_phieu_muon, loai_thuc_hien, ngay_lap)
            VALUES ({maBaoTri}, {maThietBi}, {maNv}, NULL, 'BAO_TRI_DINH_KY', now() - interval '1 hour')
            """);

    private Task<string> TinhTrangAsync(string maThietBi) =>
        TruyVanDonAsync<string>($"""
            SELECT tinh_trang AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {maThietBi}
            """);

    private Task<int> DemHoSoAsync(string maThietBi) =>
        TruyVanDonAsync<int>($"""
            SELECT count(*)::int AS "Value" FROM bao_tri.bao_tri_sua_chua WHERE ma_thiet_bi = {maThietBi}
            """);

    private Task<int> DemHoSoMoAsync(string maThietBi) =>
        TruyVanDonAsync<int>($"""
            SELECT count(*)::int AS "Value" FROM bao_tri.bao_tri_sua_chua
            WHERE ma_thiet_bi = {maThietBi} AND ket_qua IS NULL
            """);

    private async Task DonDepAsync(string[] dsMaThietBi, Guid maLoai)
    {
        foreach (var maThietBi in dsMaThietBi)
        {
            await ThucThiAsync($"""
                DELETE FROM bao_tri.bao_tri_sua_chua WHERE ma_thiet_bi = {maThietBi};
                DELETE FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = {maThietBi};
                DELETE FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {maThietBi};
                """);
        }

        await ThucThiAsync($"DELETE FROM danh_muc.loai_thiet_bi WHERE ma_loai = {maLoai}");
    }
}
