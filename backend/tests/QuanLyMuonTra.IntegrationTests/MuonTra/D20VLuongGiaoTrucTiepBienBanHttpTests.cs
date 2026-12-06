using System.Net;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD20V;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public class D20VLuongGiaoTrucTiepBienBanHttpTests
{
    [CanKetNoiTestFact]
    public async Task UC07_UC08_UC09_GiaoTrucTiepTraTreHuHongMatBienBanNopPhatMoKhoaQuaApiThat()
    {
        var dongHo = new DongHoD20V(BayGio);

        await MoiTruongHttpD20V.ChayAsync(dongHo, async mt =>
        {
            var tokenSv = MoiTruongHttpD20V.TokenSv(SvC);
            var tokenNv = MoiTruongHttpD20V.TokenNv(Nv);
            var dsLoai = new[]
            {
                new { maLoai = LoaiB, soLuong = 1 },
                new { maLoai = LoaiC, soLuong = 1 },
                new { maLoai = LoaiD, soLuong = 1 }
            };

            var kiemTraNguon = await mt.GuiAsync("/api/v1/quay/phieu-muon/kiem-tra-nguon", tokenNv, new
            {
                nguon = "TRUC_TIEP",
                maSV = SvC,
                maPhong = P1,
                dsLoaiVaSoLuong = dsLoai
            });
            Assert.Equal(HttpStatusCode.OK, kiemTraNguon.Ma);
            Assert.True(kiemTraNguon["hopLe"].GetBoolean());

            foreach (var (maThietBi, maLoai) in new[] { (B1, LoaiB), (C1, LoaiC), (D1, LoaiD) })
            {
                var kiemTraThietBi = await mt.GuiAsync("/api/v1/quay/phieu-muon/kiem-tra-thiet-bi", tokenNv, new
                {
                    maThietBi,
                    maPhong = P1,
                    maLoai
                });
                Assert.Equal(HttpStatusCode.OK, kiemTraThietBi.Ma);
            }

            var lapPhieu = await mt.GuiAsync("/api/v1/quay/phieu-muon", tokenNv, new
            {
                nguon = "TRUC_TIEP",
                maSV = SvC,
                maPhong = P1,
                dsLoaiVaSoLuong = dsLoai,
                dsThietBi = new[]
                {
                    new { maThietBi = B1, moTa = "Tình trạng tốt" },
                    new { maThietBi = C1, moTa = "Tình trạng tốt" },
                    new { maThietBi = D1, moTa = "Tình trạng tốt" }
                }
            });
            Assert.Equal(HttpStatusCode.Created, lapPhieu.Ma);
            var maPhieu = lapPhieu["maPhieu"].GetString()!;
            Assert.Equal("DANG_MUON", lapPhieu["trangThai"].GetString());
            Assert.True(lapPhieu.LaNull("maYeuCau"));
            Assert.True(lapPhieu.LaNull("maDangKy"));
            Assert.Equal(3, lapPhieu["soThietBi"].GetInt32());
            Assert.Equal(BayGio.AddHours(5), lapPhieu["ngayGioHenTra"].GetDateTimeOffset());
            Assert.Equal(50000L, lapPhieu.Tim("dsChiTiet", "maThietBi", B1).GetProperty("phiTreMoiNgay").GetInt64());

            var dsPhieuQuay = await mt.LayAsync($"/api/v1/quay/phieu-muon?maSV={SvC}", tokenNv);
            Assert.Equal(HttpStatusCode.OK, dsPhieuQuay.Ma);
            Assert.Equal("DANG_MUON", dsPhieuQuay.Tim("danhSach", "maPhieu", maPhieu).GetProperty("trangThai").GetString());

            dongHo.UtcNow = BayGio.AddDays(3);
            var tra = await mt.GuiAsync($"/api/v1/quay/phieu-muon/{maPhieu}/ket-qua-kiem-tra", tokenNv, new
            {
                dsKetQua = new object[]
                {
                    new { maThietBi = B1, ketQua = "NGUYEN_VEN" },
                    new { maThietBi = C1, ketQua = "HU_HONG", moTa = "Vỡ màn hình", maKhungPhat = KhungPhat },
                    new { maThietBi = D1, ketQua = "MAT" }
                }
            });
            Assert.Equal(HttpStatusCode.OK, tra.Ma);
            Assert.Equal("DA_TRA", tra["trangThai"].GetString());
            Assert.Equal("SAN_SANG", await MoiTruongHttpD20V.DocChuoiAsync(SqlTinhTrangThietBi, B1));
            Assert.Equal("DANG_BAO_TRI_SUA_CHUA", await MoiTruongHttpD20V.DocChuoiAsync(SqlTinhTrangThietBi, C1));
            Assert.Equal("DA_BAO_MAT", await MoiTruongHttpD20V.DocChuoiAsync(SqlTinhTrangThietBi, D1));
            Assert.True(tra.Tim("dsChiTiet", "maThietBi", D1).GetProperty("ngayGioTraThucTe").ValueKind == System.Text.Json.JsonValueKind.Null);

            var deXuat = await mt.LayAsync($"/api/v1/quay/phieu-muon/{maPhieu}/de-xuat-bien-ban", tokenNv);
            Assert.Equal(HttpStatusCode.OK, deXuat.Ma);
            Assert.Equal(1_490_000L, deXuat["tongTien"].GetInt64());
            var dsKhoanDeXuat = deXuat["dsKhoan"].EnumerateArray()
                .Select(k => (k.GetProperty("maThietBi").GetString()!, k.GetProperty("loaiViPham").GetString()!, k.GetProperty("soTien").GetInt64()))
                .ToArray();
            Assert.Equal(
                new[]
                {
                    (B1, "TRA_TRE", 150_000L),
                    (C1, "TRA_TRE", 90_000L),
                    (C1, "HU_HONG", 250_000L),
                    (D1, "MAT", 1_000_000L)
                },
                dsKhoanDeXuat);

            var lapBienBan = await mt.GuiAsync("/api/v1/quay/bien-ban-vi-pham", tokenNv, new
            {
                maPhieuMuon = maPhieu,
                dsKhoan = new object[]
                {
                    new { maThietBi = B1, loaiViPham = "TRA_TRE" },
                    new { maThietBi = C1, loaiViPham = "TRA_TRE" },
                    new { maThietBi = C1, loaiViPham = "HU_HONG", maKhungPhat = KhungPhat },
                    new { maThietBi = D1, loaiViPham = "MAT" }
                }
            });
            Assert.Equal(HttpStatusCode.Created, lapBienBan.Ma);
            var maBienBan = lapBienBan["maBienBan"].GetString()!;
            Assert.Equal(1_490_000L, lapBienBan["tongTien"].GetInt64());
            Assert.Equal("CHUA_NOP", lapBienBan["trangThai"].GetString());
            Assert.Equal(4, lapBienBan["dsChiTiet"].GetArrayLength());
            Assert.Equal(3L, await MoiTruongHttpD20V.DemAsync(SqlDemViPhamSv, SvC));
            Assert.True(await MoiTruongHttpD20V.DemAsync(SqlDemThongBaoTheoDuoiKhoa, maBienBan) >= 1);
            Assert.Equal("TAM_KHOA", await MoiTruongHttpD20V.DocChuoiAsync(SqlQuyenMuon, SvC));

            var hoSoKhoa = await mt.LayAsync("/api/v1/sv/toi", tokenSv);
            Assert.Equal(HttpStatusCode.OK, hoSoKhoa.Ma);
            Assert.Equal("TAM_KHOA", hoSoKhoa["trangThaiQuyenMuon"].GetString());
            Assert.Equal(1, hoSoKhoa["dsBienBanChuaNop"].GetArrayLength());

            var kiemTraKhiKhoa = await mt.GuiAsync("/api/v1/quay/phieu-muon/kiem-tra-nguon", tokenNv, new
            {
                nguon = "TRUC_TIEP",
                maSV = SvC,
                maPhong = P1,
                dsLoaiVaSoLuong = new[] { new { maLoai = LoaiB, soLuong = 1 } }
            });
            Assert.Equal(HttpStatusCode.OK, kiemTraKhiKhoa.Ma);
            Assert.False(kiemTraKhiKhoa["hopLe"].GetBoolean());
            Assert.Contains(
                kiemTraKhiKhoa["dsLyDo"].EnumerateArray(),
                lyDo => lyDo.GetProperty("maLoi").GetString() == "SV_BI_KHOA_QUYEN_MUON");

            var xacNhanTruocNop = await mt.GuiAsync($"/api/v1/quay/sinh-vien/{SvC}/xac-nhan-nhan-du-thiet-bi", tokenNv);
            Assert.Equal(HttpStatusCode.OK, xacNhanTruocNop.Ma);
            Assert.False(xacNhanTruocNop["daMoKhoa"].GetBoolean());
            Assert.Equal("TAM_KHOA", xacNhanTruocNop["trangThaiQuyenMuon"].GetString());
            Assert.Equal(1, xacNhanTruocNop["dsLyDoConKhoa"].GetArrayLength());

            dongHo.UtcNow = BayGio.AddDays(3).AddHours(1);
            var daNop = await mt.GuiAsync($"/api/v1/quay/bien-ban-vi-pham/{maBienBan}/da-nop", tokenNv);
            Assert.Equal(HttpStatusCode.OK, daNop.Ma);
            Assert.Equal("DA_NOP", daNop["trangThai"].GetString());
            Assert.Equal(dongHo.UtcNow, daNop["thoiDiemNop"].GetDateTimeOffset());
            Assert.Equal("BINH_THUONG", await MoiTruongHttpD20V.DocChuoiAsync(SqlQuyenMuon, SvC));

            var hoSoMo = await mt.LayAsync("/api/v1/sv/toi", tokenSv);
            Assert.Equal("BINH_THUONG", hoSoMo["trangThaiQuyenMuon"].GetString());
            Assert.Equal(0, hoSoMo["dsBienBanChuaNop"].GetArrayLength());

            var kiemTraSauMo = await mt.GuiAsync("/api/v1/quay/phieu-muon/kiem-tra-nguon", tokenNv, new
            {
                nguon = "TRUC_TIEP",
                maSV = SvC,
                maPhong = P1,
                dsLoaiVaSoLuong = new[] { new { maLoai = LoaiB, soLuong = 1 } }
            });
            Assert.True(kiemTraSauMo["hopLe"].GetBoolean());

            var xacNhanSauNop = await mt.GuiAsync($"/api/v1/quay/sinh-vien/{SvC}/xac-nhan-nhan-du-thiet-bi", tokenNv);
            Assert.Equal(HttpStatusCode.OK, xacNhanSauNop.Ma);
            Assert.False(xacNhanSauNop["daMoKhoa"].GetBoolean());
            Assert.Equal("BINH_THUONG", xacNhanSauNop["trangThaiQuyenMuon"].GetString());
            Assert.Equal(0, xacNhanSauNop["dsLyDoConKhoa"].GetArrayLength());

            Assert.Equal("DA_TRA", await MoiTruongHttpD20V.DocChuoiAsync(SqlTrangThaiPhieu, maPhieu));
        });
    }
}
