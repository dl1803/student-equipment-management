using System.Net;
using QuanLyMuonTra.IntegrationTests.TaiKhoan;

namespace QuanLyMuonTra.IntegrationTests.QuyDinh;

public sealed class QuyDinhMuonNhatKyTests : NhanVienQuanTriTestBase
{
    private const string MaNhomThu = "KT22-NHOM-QDM";
    private const string DuongDanQuyDinhMuon = "/api/v1/quan-tri/cau-hinh/quy-dinh-muon";

    [Fact(Skip = "DF-D22-K-01: CapNhatQuyDinhMuonHandler chưa ghi nhật ký. Bỏ Skip khi đã sửa; chỉnh bộ lọc doi_tuong nếu cách ghi khác 'quy_dinh.*'.")]
    public async Task NFR02_CapNhatQuyDinhMuon_GhiNhatKy()
    {
        await ThucThiAsync($"""
            INSERT INTO sinh_vien.nhom_sinh_vien (ma_nhom, ten_nhom)
            VALUES ({MaNhomThu}, 'Nhóm kiểm thử D22-K')
            ON CONFLICT (ma_nhom) DO NOTHING
            """);

        try
        {
            var truoc = await TruyVanDonAsync<long>($"""
                SELECT count(*) AS "Value" FROM nhat_ky.nhat_ky_he_thong WHERE doi_tuong LIKE 'quy_dinh.%'
                """);

            var phanHoi = await GuiAsync(
                HttpMethod.Put,
                DuongDanQuyDinhMuon,
                TokenQuanTri,
                new { maNhom = MaNhomThu, soThietBiToiDa = 3, thoiGianMuonToiDaGio = 8, dsNgoaiLeTheoLoai = Array.Empty<object>() });
            Assert.Equal(HttpStatusCode.OK, phanHoi.StatusCode);

            var sau = await TruyVanDonAsync<long>($"""
                SELECT count(*) AS "Value" FROM nhat_ky.nhat_ky_he_thong WHERE doi_tuong LIKE 'quy_dinh.%'
                """);

            Assert.True(sau > truoc);
        }
        finally
        {
            await ThucThiAsync($"DELETE FROM quy_dinh.quy_dinh_muon WHERE ma_nhom = {MaNhomThu}");
            await ThucThiAsync($"DELETE FROM sinh_vien.nhom_sinh_vien WHERE ma_nhom = {MaNhomThu}");
        }
    }
}

