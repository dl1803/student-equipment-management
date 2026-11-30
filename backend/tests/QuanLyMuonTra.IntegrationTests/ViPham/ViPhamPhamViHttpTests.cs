using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using static QuanLyMuonTra.IntegrationTests.ViPham.ViPhamTichHopDuLieu;
using static QuanLyMuonTra.IntegrationTests.ViPham.ViPhamTichHopMoiTruong;

namespace QuanLyMuonTra.IntegrationTests.ViPham;

public sealed class ViPhamPhamViHttpTests : IAsyncLifetime
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private ViPhamTichHopMoiTruong? _mt;

    public Task InitializeAsync()
    {
        _mt = ViPhamTichHopMoiTruong.Tao();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        if (_mt is not null)
        {
            await _mt.DisposeAsync();
        }
    }

    private sealed record BoDuLieuHttp(string MaSv, string MaBienBanA, string MaBienBanB, PhieuHuHong PhieuChuaLap);

    private async Task ChayAsync(Func<ViPhamTichHopMoiTruong, BoDuLieuHttp, Task> kichBan)
    {
        var mt = _mt!;
        await mt.DonDepAsync();
        try
        {
            var hau = ViPhamDuLieuThu.MaHau();
            var maSv = MaSv(hau);
            BoDuLieuHttp? bo = null;
            await mt.NapDuLieuAsync(async db =>
            {
                await TaoSinhVienAsync(db, maSv, "TAM_KHOA");
                var phieuA = await TaoPhieuHuHongAsync(db, maSv, hau, 1, PhongA);
                var phieuB = await TaoPhieuHuHongAsync(db, maSv, hau, 2, PhongB);
                var phieuChuaLap = await TaoPhieuHuHongAsync(db, maSv, hau, 3, PhongB);
                var bienBanA = await TaoBienBanChuaNopAsync(db, maSv, phieuA, hau, 1);
                var bienBanB = await TaoBienBanChuaNopAsync(db, maSv, phieuB, hau, 2);
                bo = new BoDuLieuHttp(maSv, bienBanA, bienBanB, phieuChuaLap);
            });

            await kichBan(mt, bo!);
        }
        finally
        {
            await mt.DonDepAsync();
        }
    }

    private static Task<HttpResponseMessage> GoiAsync(
        ViPhamTichHopMoiTruong mt,
        HttpMethod phuongThuc,
        string duongDan,
        string token,
        string? json = null)
    {
        var yeuCau = new HttpRequestMessage(phuongThuc, duongDan);
        yeuCau.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (json is not null)
        {
            yeuCau.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        return mt.Client.SendAsync(yeuCau);
    }

    private static async Task<JsonElement> DocJsonAsync(HttpResponseMessage phanHoi)
    {
        var noiDung = await phanHoi.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<JsonElement>(noiDung, JsonOptions);
    }

    private static string[] TenTruong(JsonElement phanTu) =>
        phanTu.EnumerateObject().Select(t => t.Name).Order(StringComparer.Ordinal).ToArray();

    [CanKetNoiTestFact]
    public Task UC09_NhanVienPhongAGhiNopBienBanPhongB_Tra403VaKhongDoiDuLieu() =>
        ChayAsync(async (mt, bo) =>
        {
            using var phanHoi = await GoiAsync(
                mt,
                HttpMethod.Post,
                $"/api/v1/quay/bien-ban-vi-pham/{bo.MaBienBanB}/da-nop",
                mt.TaoToken(NhanVienA1, "NHAN_VIEN"));

            Assert.Equal(HttpStatusCode.Forbidden, phanHoi.StatusCode);
            Assert.Equal("application/problem+json", phanHoi.Content.Headers.ContentType?.MediaType);
            Assert.Equal("PHONG_CHUA_CAP_QUYEN", (await DocJsonAsync(phanHoi)).GetProperty("maLoi").GetString());
            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal("CHUA_NOP", await TrangThaiBienBanAsync(db, bo.MaBienBanB));
                Assert.Equal(0L, await DemNhatKyAsync(db, "GHI_NHAN_NOP_BIEN_BAN_VI_PHAM", bo.MaBienBanB));
                Assert.Equal("TAM_KHOA", await TrangThaiQuyenMuonAsync(db, bo.MaSv));
            });
        });

    [CanKetNoiTestFact]
    public Task UC09_NhanVienPhongALapBienBanChoPhieuPhongB_Tra403_NhanVienPhongBLapDuoc() =>
        ChayAsync(async (mt, bo) =>
        {
            var json = JsonSerializer.Serialize(new
            {
                maPhieuMuon = bo.PhieuChuaLap.MaPhieu,
                dsKhoan = new[]
                {
                    new { maThietBi = bo.PhieuChuaLap.MaThietBi, loaiViPham = "HU_HONG", maKhungPhat = KhungPhat }
                }
            });

            using var biTuChoi = await GoiAsync(
                mt, HttpMethod.Post, "/api/v1/quay/bien-ban-vi-pham", mt.TaoToken(NhanVienA1, "NHAN_VIEN"), json);
            Assert.Equal(HttpStatusCode.Forbidden, biTuChoi.StatusCode);
            Assert.Equal("PHONG_CHUA_CAP_QUYEN", (await DocJsonAsync(biTuChoi)).GetProperty("maLoi").GetString());
            await mt.KiemTraAsync(async db =>
                Assert.Equal(0L, await DemAsync(db, $"""
                    SELECT count(*) AS "Value" FROM vi_pham.bien_ban_vi_pham
                    WHERE ma_phieu_muon = {bo.PhieuChuaLap.MaPhieu}
                    """)));

            using var duocPhep = await GoiAsync(
                mt, HttpMethod.Post, "/api/v1/quay/bien-ban-vi-pham", mt.TaoToken(NhanVienB, "NHAN_VIEN"), json);
            Assert.Equal(HttpStatusCode.Created, duocPhep.StatusCode);
            var bienBan = await DocJsonAsync(duocPhep);
            Assert.Equal(TongTienBienBan, bienBan.GetProperty("tongTien").GetInt64());
            var maMoi = bienBan.GetProperty("maBienBan").GetString()!;
            await mt.KiemTraAsync(async db =>
                Assert.Equal(1L, await DemAsync(db, $"""
                    SELECT count(*) AS "Value" FROM nhat_ky.nhat_ky_he_thong
                    WHERE thao_tac = 'LAP_BIEN_BAN_VI_PHAM' AND doi_tuong_id = {maMoi}
                      AND ma_nguoi_dung = {NhanVienB}
                    """)));
        });

    [CanKetNoiTestFact]
    public Task UC09_NhanVienPhongADeXuatChoPhieuPhongB_Tra403() =>
        ChayAsync(async (mt, bo) =>
        {
            var maPhieuB = await mt.DocAsync(db => DocChuoiAsync(db, $"""
                SELECT ma_phieu_muon AS "Value" FROM vi_pham.bien_ban_vi_pham WHERE ma_bien_ban = {bo.MaBienBanB}
                """));

            using var phanHoi = await GoiAsync(
                mt,
                HttpMethod.Get,
                $"/api/v1/quay/phieu-muon/{maPhieuB}/de-xuat-bien-ban",
                mt.TaoToken(NhanVienA1, "NHAN_VIEN"));

            Assert.Equal(HttpStatusCode.Forbidden, phanHoi.StatusCode);
            Assert.Equal("PHONG_CHUA_CAP_QUYEN", (await DocJsonAsync(phanHoi)).GetProperty("maLoi").GetString());
        });

    [CanKetNoiTestFact]
    public Task UC09_DanhSachBienBan_NhanVienChiThayPhongMinhConQuanTriThayToanHeThong() =>
        ChayAsync(async (mt, bo) =>
        {
            using var phanHoiA = await GoiAsync(
                mt, HttpMethod.Get, $"/api/v1/quay/bien-ban-vi-pham?maSV={bo.MaSv}", mt.TaoToken(NhanVienA1, "NHAN_VIEN"));
            Assert.Equal(HttpStatusCode.OK, phanHoiA.StatusCode);
            var jsonA = await DocJsonAsync(phanHoiA);
            Assert.Equal(1, jsonA.GetProperty("tongSo").GetInt32());
            Assert.Equal(bo.MaBienBanA, jsonA.GetProperty("danhSach")[0].GetProperty("maBienBan").GetString());

            using var phanHoiB = await GoiAsync(
                mt, HttpMethod.Get, $"/api/v1/quay/bien-ban-vi-pham?maSV={bo.MaSv}", mt.TaoToken(NhanVienB, "NHAN_VIEN"));
            var jsonB = await DocJsonAsync(phanHoiB);
            Assert.Equal(1, jsonB.GetProperty("tongSo").GetInt32());
            Assert.Equal(bo.MaBienBanB, jsonB.GetProperty("danhSach")[0].GetProperty("maBienBan").GetString());

            using var phanHoiQt = await GoiAsync(
                mt, HttpMethod.Get, $"/api/v1/quan-tri/bien-ban-vi-pham?maSV={bo.MaSv}", mt.TaoToken(QuanTri, "QUAN_TRI"));
            Assert.Equal(HttpStatusCode.OK, phanHoiQt.StatusCode);
            Assert.Equal(2, (await DocJsonAsync(phanHoiQt)).GetProperty("tongSo").GetInt32());
        });

    [CanKetNoiTestFact]
    public Task UC09_TongNoToanHeThong_NopPhongAVanKhoaChoDenKhiNopPhongB_VaHopDongXacNhanDung() =>
        ChayAsync(async (mt, bo) =>
        {
            var tokenA = mt.TaoToken(NhanVienA1, "NHAN_VIEN");
            var tokenB = mt.TaoToken(NhanVienB, "NHAN_VIEN");
            var duongDanXacNhan = $"/api/v1/quay/sinh-vien/{bo.MaSv}/xac-nhan-nhan-du-thiet-bi";

            using var nopA = await GoiAsync(
                mt, HttpMethod.Post, $"/api/v1/quay/bien-ban-vi-pham/{bo.MaBienBanA}/da-nop", tokenA);
            Assert.Equal(HttpStatusCode.OK, nopA.StatusCode);
            Assert.Equal("DA_NOP", (await DocJsonAsync(nopA)).GetProperty("trangThai").GetString());
            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal("TAM_KHOA", await TrangThaiQuyenMuonAsync(db, bo.MaSv));
                Assert.Equal(1L, await DemAsync(db, $"""
                    SELECT count(*) AS "Value" FROM nhat_ky.nhat_ky_he_thong
                    WHERE thao_tac = 'GHI_NHAN_NOP_BIEN_BAN_VI_PHAM' AND doi_tuong_id = {bo.MaBienBanA}
                      AND ma_nguoi_dung = {NhanVienA1}
                    """));
                Assert.Equal(0L, await DemNhatKySuaSvAsync(db, bo.MaSv));
            });

            using var xacNhanConNo = await GoiAsync(mt, HttpMethod.Post, duongDanXacNhan, tokenA);
            Assert.Equal(HttpStatusCode.OK, xacNhanConNo.StatusCode);
            var jsonConNo = await DocJsonAsync(xacNhanConNo);
            Assert.Equal(new[] { "daMoKhoa", "dsLyDoConKhoa", "maSV", "trangThaiQuyenMuon" }, TenTruong(jsonConNo));
            Assert.Equal(bo.MaSv, jsonConNo.GetProperty("maSV").GetString());
            Assert.Equal("TAM_KHOA", jsonConNo.GetProperty("trangThaiQuyenMuon").GetString());
            Assert.False(jsonConNo.GetProperty("daMoKhoa").GetBoolean());
            var dsLyDo = jsonConNo.GetProperty("dsLyDoConKhoa");
            Assert.Equal(1, dsLyDo.GetArrayLength());
            Assert.Equal(new[] { "maLoi", "thongDiep" }, TenTruong(dsLyDo[0]));
            Assert.Equal("SV_BI_KHOA_QUYEN_MUON", dsLyDo[0].GetProperty("maLoi").GetString());
            Assert.Equal("Còn 1 biên bản vi phạm chưa nộp.", dsLyDo[0].GetProperty("thongDiep").GetString());
            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal("TAM_KHOA", await TrangThaiQuyenMuonAsync(db, bo.MaSv));
                Assert.Equal(0L, await DemNhatKySuaSvAsync(db, bo.MaSv));
            });

            using var nopB = await GoiAsync(
                mt, HttpMethod.Post, $"/api/v1/quay/bien-ban-vi-pham/{bo.MaBienBanB}/da-nop", tokenB);
            Assert.Equal(HttpStatusCode.OK, nopB.StatusCode);
            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, bo.MaSv));
                Assert.Equal(1L, await DemNhatKySuaSvAsync(db, bo.MaSv));
                Assert.Equal("TAM_KHOA", await DocChuoiAsync(db, $"""
                    SELECT gia_tri_truoc->>'TrangThaiQuyenMuon' AS "Value" FROM nhat_ky.nhat_ky_he_thong
                    WHERE thao_tac = 'SUA' AND doi_tuong = 'sinh_vien.sinh_vien' AND doi_tuong_id = {bo.MaSv}
                    """));
                Assert.Equal("BINH_THUONG", await DocChuoiAsync(db, $"""
                    SELECT gia_tri_sau->>'TrangThaiQuyenMuon' AS "Value" FROM nhat_ky.nhat_ky_he_thong
                    WHERE thao_tac = 'SUA' AND doi_tuong = 'sinh_vien.sinh_vien' AND doi_tuong_id = {bo.MaSv}
                    """));
            });

            using var xacNhanDaMo = await GoiAsync(mt, HttpMethod.Post, duongDanXacNhan, tokenA);
            Assert.Equal(HttpStatusCode.OK, xacNhanDaMo.StatusCode);
            var jsonDaMo = await DocJsonAsync(xacNhanDaMo);
            Assert.Equal("BINH_THUONG", jsonDaMo.GetProperty("trangThaiQuyenMuon").GetString());
            Assert.False(jsonDaMo.GetProperty("daMoKhoa").GetBoolean());
            Assert.Equal(0, jsonDaMo.GetProperty("dsLyDoConKhoa").GetArrayLength());
        });

    [CanKetNoiTestFact]
    public Task UC09_QuanTriDieuChinhBienBanDaNop_Tra409VaKhongDoiSoTien() =>
        ChayAsync(async (mt, bo) =>
        {
            using var nop = await GoiAsync(
                mt,
                HttpMethod.Post,
                $"/api/v1/quay/bien-ban-vi-pham/{bo.MaBienBanA}/da-nop",
                mt.TaoToken(NhanVienA1, "NHAN_VIEN"));
            Assert.Equal(HttpStatusCode.OK, nop.StatusCode);

            var maThietBi = await mt.DocAsync(db => DocChuoiAsync(db, $"""
                SELECT ma_thiet_bi AS "Value" FROM vi_pham.chi_tiet_bien_ban WHERE ma_bien_ban = {bo.MaBienBanA}
                """));
            var json = JsonSerializer.Serialize(new
            {
                dsKhoan = new[] { new { maThietBi, loaiViPham = "HU_HONG", soTien = 300000L } }
            });

            using var phanHoi = await GoiAsync(
                mt,
                HttpMethod.Put,
                $"/api/v1/quan-tri/bien-ban-vi-pham/{bo.MaBienBanA}/dieu-chinh",
                mt.TaoToken(QuanTri, "QUAN_TRI"),
                json);

            Assert.Equal(HttpStatusCode.Conflict, phanHoi.StatusCode);
            Assert.Equal("application/problem+json", phanHoi.Content.Headers.ContentType?.MediaType);
            var loi = await DocJsonAsync(phanHoi);
            Assert.Equal("TRANG_THAI_KHONG_HOP_LE", loi.GetProperty("maLoi").GetString());
            Assert.Equal(409, loi.GetProperty("status").GetInt32());
            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal(TongTienBienBan, await TongTienBienBanDbAsync(db, bo.MaBienBanA));
                Assert.Equal(0L, await DemNhatKyAsync(db, "DIEU_CHINH_BIEN_BAN_VI_PHAM", bo.MaBienBanA));
            });
        });
}

