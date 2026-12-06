using System.Net;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD20V;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public class D20VQuanSatG2HttpTests
{
    [CanKetNoiTestFact]
    public async Task UC07_G2A_ChuaDuocNhomXacNhan_GiaoSaiLoaiVaTrungMaBiTuChoiVaKhongGhiGiaoDich()
    {
        var dongHo = new DongHoD20V(BayGio);

        await MoiTruongHttpD20V.ChayAsync(dongHo, async mt =>
        {
            var tokenSv = MoiTruongHttpD20V.TokenSv(SvA);
            var tokenNv = MoiTruongHttpD20V.TokenNv(Nv);

            var guiYeuCau = await mt.GuiAsync("/api/v1/sv/phieu-yeu-cau-muon", tokenSv, new
            {
                maPhong = P1,
                thoiGianMuonDuKienGio = 2,
                dsLoaiVaSoLuong = new[] { new { maLoai = LoaiB, soLuong = 1 } }
            });
            Assert.Equal(HttpStatusCode.Created, guiYeuCau.Ma);
            var maYeuCau = guiYeuCau["maYeuCau"].GetString()!;

            dongHo.UtcNow = BayGio.AddMinutes(5);
            var duyet = await mt.GuiAsync($"/api/v1/quay/phieu-yeu-cau-muon/{maYeuCau}/duyet", tokenNv);
            Assert.Equal(HttpStatusCode.OK, duyet.Ma);

            dongHo.UtcNow = BayGio.AddMinutes(10);
            var saiLoai = await mt.GuiAsync("/api/v1/quay/phieu-muon", tokenNv, new
            {
                nguon = "PHIEU_YEU_CAU",
                maYeuCau,
                dsThietBi = new[] { new { maThietBi = D1, moTa = "Tình trạng tốt" } }
            });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, saiLoai.Ma);
            Assert.Equal("THIET_BI_SAI_LOAI", saiLoai["maLoi"].GetString());

            var trungMa = await mt.GuiAsync("/api/v1/quay/phieu-muon", tokenNv, new
            {
                nguon = "PHIEU_YEU_CAU",
                maYeuCau,
                dsThietBi = new[]
                {
                    new { maThietBi = B1, moTa = "Tình trạng tốt" },
                    new { maThietBi = B1, moTa = "Tình trạng tốt" }
                }
            });
            Assert.Equal(HttpStatusCode.BadRequest, trungMa.Ma);
            Assert.Equal("DU_LIEU_KHONG_HOP_LE", trungMa["maLoi"].GetString());

            Assert.Equal("DA_DUYET", await MoiTruongHttpD20V.DocChuoiAsync(SqlTrangThaiYeuCau, maYeuCau));
            Assert.Equal(0L, await MoiTruongHttpD20V.DemAsync(SqlDemPhieuTheoSv, SvA));
            Assert.Equal("SAN_SANG", await MoiTruongHttpD20V.DocChuoiAsync(SqlTinhTrangThietBi, B1));
            Assert.Equal("SAN_SANG", await MoiTruongHttpD20V.DocChuoiAsync(SqlTinhTrangThietBi, D1));
        });
    }
}
