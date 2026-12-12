using System.Net;
using QuanLyMuonTra.IntegrationTests.TaiKhoan;

namespace QuanLyMuonTra.IntegrationTests.QuyDinh;

public sealed class QuyDinhMuonNhatKyTests : NhanVienQuanTriTestBase
{
    private const string MaNhomThu = "KT22-NHOM-QDM";
    private const string DuongDanQuyDinhMuon = "/api/v1/quan-tri/cau-hinh/quy-dinh-muon";

    [Fact]
    public async Task NFR02_CapNhatQuyDinhMuon_GhiNhatKyGiaTriTruocVaSau()
    {
        await ThucThiAsync($"""
            INSERT INTO sinh_vien.nhom_sinh_vien (ma_nhom, ten_nhom)
            VALUES ({MaNhomThu}, 'Nhóm kiểm thử D22-K')
            ON CONFLICT (ma_nhom) DO NOTHING
            """);

        try
        {
            var themTruoc = await DemNhatKyAsync("THEM");
            var xoaTruoc = await DemNhatKyAsync("XOA");

            await CapNhatAsync(3);
            await CapNhatAsync(4);

            Assert.Equal(themTruoc + 2, await DemNhatKyAsync("THEM"));
            Assert.Equal(xoaTruoc + 1, await DemNhatKyAsync("XOA"));

            var giaTriTruoc = await TruyVanDonAsync<string>($"""
                SELECT gia_tri_truoc ->> 'SoThietBiToiDa' AS "Value" FROM nhat_ky.nhat_ky_he_thong
                WHERE doi_tuong = 'quy_dinh.quy_dinh_muon' AND thao_tac = 'XOA' AND gia_tri_truoc ->> 'MaNhom' = {MaNhomThu}
                ORDER BY thoi_diem DESC, ma_nhat_ky DESC LIMIT 1
                """);
            var giaTriSau = await TruyVanDonAsync<string>($"""
                SELECT gia_tri_sau ->> 'SoThietBiToiDa' AS "Value" FROM nhat_ky.nhat_ky_he_thong
                WHERE doi_tuong = 'quy_dinh.quy_dinh_muon' AND thao_tac = 'THEM' AND gia_tri_sau ->> 'MaNhom' = {MaNhomThu}
                ORDER BY thoi_diem DESC, ma_nhat_ky DESC LIMIT 1
                """);

            Assert.Equal("3", giaTriTruoc);
            Assert.Equal("4", giaTriSau);
        }
        finally
        {
            await ThucThiAsync($"DELETE FROM quy_dinh.quy_dinh_muon WHERE ma_nhom = {MaNhomThu}");
            await ThucThiAsync($"DELETE FROM sinh_vien.nhom_sinh_vien WHERE ma_nhom = {MaNhomThu}");
        }
    }

    private async Task CapNhatAsync(int soThietBiToiDa)
    {
        var phanHoi = await GuiAsync(
            HttpMethod.Put,
            DuongDanQuyDinhMuon,
            TokenQuanTri,
            new { maNhom = MaNhomThu, soThietBiToiDa, thoiGianMuonToiDaGio = 8, dsNgoaiLeTheoLoai = Array.Empty<object>() });
        Assert.Equal(HttpStatusCode.OK, phanHoi.StatusCode);
    }

    private Task<long> DemNhatKyAsync(string thaoTac)
    {
        return TruyVanDonAsync<long>($"""
            SELECT count(*) AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE doi_tuong = 'quy_dinh.quy_dinh_muon' AND thao_tac = {thaoTac}
              AND coalesce(gia_tri_sau ->> 'MaNhom', gia_tri_truoc ->> 'MaNhom') = {MaNhomThu}
            """);
    }
}
