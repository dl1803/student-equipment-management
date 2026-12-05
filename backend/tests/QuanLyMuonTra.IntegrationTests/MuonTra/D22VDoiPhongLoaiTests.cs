using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.Modules.MuonTra.Domain;
using Xunit.Abstractions;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD22V;
using static QuanLyMuonTra.IntegrationTests.MuonTra.KiemD22V;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class D22VDoiPhongLoaiTests(ITestOutputHelper output)
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [CanKetNoiTestFact]
    public Task UC12_DoiLoaiThietBiSongSongDuyetODonViCuoi_KhaDungKhongAm() =>
        ChayAsync("UC12_DoiLoaiVaDuyet", Yc08, Sv08A, Tb08A, Loai08, Loai09, P1);

    [CanKetNoiTestFact]
    public Task UC12_DoiPhongThietBiSongSongDuyetODonViCuoi_KhaDungKhongAm() =>
        ChayAsync("UC12_DoiPhongVaDuyet", Yc10, Sv10A, Tb10A, Loai10, Loai10, P2);

    private async Task ChayAsync(
        string tenCa,
        string maYeuCau,
        string maSv,
        string maThietBi,
        Guid maLoaiGoc,
        Guid maLoaiMoi,
        Guid maPhongMoi)
    {
        const string luotDuyet = "NV1 duyet phieu yeu cau";
        const string luotSua = "QT sua thiet bi doi loai hoac phong";
        await using var moi = MoiTruongDongThoiD22V.Tao(BayGio, Nv1, Qt);

        await moi.LapCaAsync(SoVong, async vong =>
        {
            Assert.Equal(1L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, maLoaiGoc, BayGio)));
            var yeuCauSua = new ThietBiCapNhatRequest(
                MaLoai: maLoaiMoi,
                MaPhong: maPhongMoi,
                TenThietBi: $"TB {maThietBi}",
                MoTa: null,
                ThongSoKyThuat: null,
                NgayNhapKho: new DateOnly(2026, 1, 1),
                ThoiHanBaoHanh: null,
                ViTriKe: null,
                ViTriTu: null,
                DsMaNCC: null,
                DsMaAnh: null);

            var ketQua = await moi.ChayDongThoiAsync(
                (luotDuyet, 0, dichVu => DuyetAsync(dichVu, Nv1, maYeuCau)),
                (luotSua, 1, dichVu => dichVu.GetRequiredService<SuaThietBiHandler>()
                    .XuLyAsync(maThietBi, yeuCauSua, Ct)));
            var chongLan = Ghi(output, tenCa, vong, ketQua);

            KiemMotThangMotThua(
                ketQua,
                (luotDuyet, MaLoi.SoLuongKhaDungThayDoi),
                (luotSua, null));

            if (Luot(ketQua, luotDuyet).ThanhCong)
            {
                Assert.Equal("DA_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, maYeuCau)));
                Assert.Equal(maLoaiGoc, await moi.DocAsync(db => MaLoaiThietBiAsync(db, maThietBi)));
                Assert.Equal(P1, await moi.DocAsync(db => MaPhongThietBiAsync(db, maThietBi)));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, maSv)));
            }
            else
            {
                Assert.Equal("CHO_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, maYeuCau)));
                Assert.Equal(maLoaiMoi, await moi.DocAsync(db => MaLoaiThietBiAsync(db, maThietBi)));
                Assert.Equal(maPhongMoi, await moi.DocAsync(db => MaPhongThietBiAsync(db, maThietBi)));
                Assert.Equal(0, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, maSv)));
            }

            await moi.KiemBatBienAsync();

            return chongLan;
        });
    }
}
