using System.Net;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD20V;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public class D20VLuongSvNvHttpTests
{
    [CanKetNoiTestFact]
    public async Task UC02_UC03_UC06_UC07_UC08_UC10_YeuCauDuyetGiaoTraCapLuotFifoQuaApiThat()
    {
        var dongHo = new DongHoD20V(BayGio);

        await MoiTruongHttpD20V.ChayAsync(dongHo, async mt =>
        {
            var tokenA = MoiTruongHttpD20V.TokenSv(SvA);
            var tokenB = MoiTruongHttpD20V.TokenSv(SvB);
            var tokenNv = MoiTruongHttpD20V.TokenNv(Nv);

            var traCuu = await mt.LayAsync($"/api/v1/sv/tra-cuu/thiet-bi?maPhong={P1}&maLoai={LoaiA}", tokenA);
            Assert.Equal(HttpStatusCode.OK, traCuu.Ma);
            Assert.True(traCuu["danhSach"].GetArrayLength() >= 1);
            var traCuuChiTiet = await mt.LayAsync($"/api/v1/sv/tra-cuu/thiet-bi/{LoaiA}?maPhong={P1}", tokenA);
            Assert.Equal(HttpStatusCode.OK, traCuuChiTiet.Ma);
            Assert.Equal(HttpStatusCode.OK, (await mt.LayAsync("/api/v1/sv/phong-thiet-bi", tokenA)).Ma);
            Assert.Equal(HttpStatusCode.OK, (await mt.LayAsync("/api/v1/sv/loai-thiet-bi", tokenA)).Ma);
            Assert.Equal(HttpStatusCode.OK, (await mt.LayAsync("/api/v1/quay/loai-thiet-bi", tokenNv)).Ma);

            var guiYeuCau = await mt.GuiAsync("/api/v1/sv/phieu-yeu-cau-muon", tokenA, new
            {
                maPhong = P1,
                thoiGianMuonDuKienGio = 2,
                dsLoaiVaSoLuong = new[] { new { maLoai = LoaiA, soLuong = 1 } }
            });
            Assert.Equal(HttpStatusCode.Created, guiYeuCau.Ma);
            var maYeuCau = guiYeuCau["maYeuCau"].GetString()!;
            Assert.Equal("CHO_DUYET", guiYeuCau["trangThai"].GetString());
            Assert.True(guiYeuCau.LaNull("hanGiuCho"));
            Assert.Equal("SAN_SANG", await MoiTruongHttpD20V.DocChuoiAsync(SqlTinhTrangThietBi, A1));

            var dsYeuCauSv = await mt.LayAsync("/api/v1/sv/phieu-yeu-cau-muon", tokenA);
            Assert.Equal(HttpStatusCode.OK, dsYeuCauSv.Ma);
            Assert.Equal("CHO_DUYET", dsYeuCauSv.Tim("danhSach", "maYeuCau", maYeuCau).GetProperty("trangThai").GetString());
            Assert.Equal(HttpStatusCode.OK, (await mt.LayAsync($"/api/v1/sv/phieu-yeu-cau-muon/{maYeuCau}", tokenA)).Ma);
            Assert.Equal(HttpStatusCode.Forbidden, (await mt.LayAsync($"/api/v1/sv/phieu-yeu-cau-muon/{maYeuCau}", tokenB)).Ma);

            dongHo.UtcNow = BayGio.AddMinutes(5);
            var dsYeuCauQuay = await mt.LayAsync($"/api/v1/quay/phieu-yeu-cau-muon?maPhong={P1}", tokenNv);
            Assert.Equal(HttpStatusCode.OK, dsYeuCauQuay.Ma);
            var kiemTraYeuCau = await mt.LayAsync($"/api/v1/quay/phieu-yeu-cau-muon/{maYeuCau}/kiem-tra", tokenNv);
            Assert.Equal(HttpStatusCode.OK, kiemTraYeuCau.Ma);
            Assert.True(kiemTraYeuCau["duocDuyet"].GetBoolean());

            var duyet = await mt.GuiAsync($"/api/v1/quay/phieu-yeu-cau-muon/{maYeuCau}/duyet", tokenNv);
            Assert.Equal(HttpStatusCode.OK, duyet.Ma);
            Assert.Equal("DA_DUYET", duyet["trangThai"].GetString());
            Assert.Equal(BayGio.AddMinutes(35), duyet["hanGiuCho"].GetDateTimeOffset());
            Assert.Equal(2L, await MoiTruongHttpD20V.DemAsync(SqlDemThongBaoTheoKhoa, $"DUYET:{maYeuCau}"));

            dongHo.UtcNow = BayGio.AddMinutes(6);
            var dangKy = await mt.GuiAsync("/api/v1/sv/dang-ky-cho", tokenB, new { maPhong = P1, maLoai = LoaiA });
            Assert.Equal(HttpStatusCode.Created, dangKy.Ma);
            var maDangKy = dangKy["maDangKy"].GetString()!;
            Assert.Equal("DANG_CHO", dangKy["trangThai"].GetString());
            Assert.Equal(1, dangKy["soThuTuCho"].GetInt32());

            dongHo.UtcNow = BayGio.AddMinutes(10);
            var kiemTraNguon = await mt.GuiAsync("/api/v1/quay/phieu-muon/kiem-tra-nguon", tokenNv, new
            {
                nguon = "PHIEU_YEU_CAU",
                maYeuCau
            });
            Assert.Equal(HttpStatusCode.OK, kiemTraNguon.Ma);
            Assert.True(kiemTraNguon["hopLe"].GetBoolean());

            var kiemTraThietBi = await mt.GuiAsync("/api/v1/quay/phieu-muon/kiem-tra-thiet-bi", tokenNv, new
            {
                maThietBi = A1,
                maPhong = P1,
                maLoai = LoaiA
            });
            Assert.Equal(HttpStatusCode.OK, kiemTraThietBi.Ma);
            Assert.Equal(A1, kiemTraThietBi["maThietBi"].GetString());

            var lapPhieu1 = await mt.GuiAsync("/api/v1/quay/phieu-muon", tokenNv, new
            {
                nguon = "PHIEU_YEU_CAU",
                maYeuCau,
                dsThietBi = new[] { new { maThietBi = A1, moTa = "Tình trạng tốt" } }
            });
            Assert.Equal(HttpStatusCode.Created, lapPhieu1.Ma);
            var maPhieu1 = lapPhieu1["maPhieu"].GetString()!;
            Assert.Equal("DANG_MUON", lapPhieu1["trangThai"].GetString());
            Assert.Equal(maYeuCau, lapPhieu1["maYeuCau"].GetString());
            Assert.Equal(1, lapPhieu1["soThietBi"].GetInt32());
            Assert.Equal(BayGio.AddMinutes(10).AddHours(2), lapPhieu1["ngayGioHenTra"].GetDateTimeOffset());
            Assert.Equal(50000L, lapPhieu1["dsChiTiet"][0].GetProperty("phiTreMoiNgay").GetInt64());
            Assert.Equal("DA_NHAN", await MoiTruongHttpD20V.DocChuoiAsync(SqlTrangThaiYeuCau, maYeuCau));
            Assert.Equal("DANG_DUOC_MUON", await MoiTruongHttpD20V.DocChuoiAsync(SqlTinhTrangThietBi, A1));

            Assert.Equal(HttpStatusCode.OK, (await mt.LayAsync($"/api/v1/sv/phieu-muon/{maPhieu1}", tokenA)).Ma);
            Assert.Equal(HttpStatusCode.Forbidden, (await mt.LayAsync($"/api/v1/sv/phieu-muon/{maPhieu1}", tokenB)).Ma);
            Assert.Equal("DANG_MUON", (await mt.LayAsync("/api/v1/sv/phieu-muon", tokenA)).Tim("danhSach", "maPhieu", maPhieu1).GetProperty("trangThai").GetString());
            Assert.Equal(HttpStatusCode.OK, (await mt.LayAsync($"/api/v1/quay/phieu-muon/{maPhieu1}", tokenNv)).Ma);

            dongHo.UtcNow = BayGio.AddHours(1);
            var banGiao = await mt.LayAsync($"/api/v1/quay/thiet-bi/{A1}/ban-giao", tokenNv);
            Assert.Equal(HttpStatusCode.OK, banGiao.Ma);
            Assert.Equal(maPhieu1, banGiao["maPhieu"].GetString());

            var tra1 = await mt.GuiAsync($"/api/v1/quay/phieu-muon/{maPhieu1}/ket-qua-kiem-tra", tokenNv, new
            {
                dsKetQua = new[] { new { maThietBi = A1, ketQua = "NGUYEN_VEN" } }
            });
            Assert.Equal(HttpStatusCode.OK, tra1.Ma);
            Assert.Equal("DA_TRA", tra1["trangThai"].GetString());
            Assert.Equal("DA_TRA", await MoiTruongHttpD20V.DocChuoiAsync(SqlTrangThaiPhieu, maPhieu1));
            Assert.Equal("SAN_SANG", await MoiTruongHttpD20V.DocChuoiAsync(SqlTinhTrangThietBi, A1));

            Assert.Equal("DA_THONG_BAO", await MoiTruongHttpD20V.DocChuoiAsync(SqlTrangThaiDangKy, maDangKy));
            var dsDangKyB = await mt.LayAsync("/api/v1/sv/dang-ky-cho", tokenB);
            Assert.Equal(HttpStatusCode.OK, dsDangKyB.Ma);
            var dongDangKy = dsDangKyB.Tim("danhSach", "maDangKy", maDangKy);
            Assert.Equal("DA_THONG_BAO", dongDangKy.GetProperty("trangThai").GetString());
            Assert.Equal(BayGio.AddHours(1).AddMinutes(30), dongDangKy.GetProperty("hanGiuCho").GetDateTimeOffset());
            Assert.Equal(2L, await MoiTruongHttpD20V.DemAsync(SqlDemThongBaoTheoKhoa, $"GIU_CHO:{maDangKy}"));

            var dsChoQuay = await mt.LayAsync($"/api/v1/quay/danh-sach-cho?maPhong={P1}&maLoai={LoaiA}", tokenNv);
            Assert.Equal(HttpStatusCode.OK, dsChoQuay.Ma);
            Assert.Equal("DA_THONG_BAO", dsChoQuay.Tim("danhSach", "maDangKy", maDangKy).GetProperty("trangThai").GetString());

            dongHo.UtcNow = BayGio.AddHours(1).AddMinutes(10);
            var lapPhieu2 = await mt.GuiAsync("/api/v1/quay/phieu-muon", tokenNv, new
            {
                nguon = "DANG_KY_CHO",
                maDangKy,
                dsThietBi = new[] { new { maThietBi = A1, moTa = "Tình trạng tốt" } }
            });
            Assert.Equal(HttpStatusCode.Created, lapPhieu2.Ma);
            var maPhieu2 = lapPhieu2["maPhieu"].GetString()!;
            Assert.Equal("DANG_MUON", lapPhieu2["trangThai"].GetString());
            Assert.Equal(maDangKy, lapPhieu2["maDangKy"].GetString());
            Assert.Equal(BayGio.AddHours(1).AddMinutes(10).AddHours(5), lapPhieu2["ngayGioHenTra"].GetDateTimeOffset());
            Assert.Equal("DA_NHAN", await MoiTruongHttpD20V.DocChuoiAsync(SqlTrangThaiDangKy, maDangKy));

            dongHo.UtcNow = BayGio.AddHours(2);
            var tra2 = await mt.GuiAsync($"/api/v1/quay/phieu-muon/{maPhieu2}/ket-qua-kiem-tra", tokenNv, new
            {
                dsKetQua = new[] { new { maThietBi = A1, ketQua = "NGUYEN_VEN" } }
            });
            Assert.Equal(HttpStatusCode.OK, tra2.Ma);
            Assert.Equal("DA_TRA", tra2["trangThai"].GetString());

            Assert.Equal("SAN_SANG", await MoiTruongHttpD20V.DocChuoiAsync(SqlTinhTrangThietBi, A1));
            Assert.Equal(0L, await MoiTruongHttpD20V.DemAsync(SqlDemViPhamSv, SvA));
            Assert.Equal(0L, await MoiTruongHttpD20V.DemAsync(SqlDemViPhamSv, SvB));
            Assert.Equal(1L, await MoiTruongHttpD20V.DemAsync(SqlDemPhieuTheoSv, SvA));
            Assert.Equal(1L, await MoiTruongHttpD20V.DemAsync(SqlDemPhieuTheoSv, SvB));
        });
    }
}
