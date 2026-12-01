using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD18V;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class HetHanGiuChoDongThoiTests
{
    private const int SoVong = 5;
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static async Task ChayJ4Async(IServiceProvider dichVu)
    {
        var db = dichVu.GetRequiredService<DbContext>();
        var job = dichVu.GetServices<IJob>().OfType<HetHanGiuChoJob>().Single();
        await using var giaoDich = await db.Database.BeginTransactionAsync(Ct);
        await job.ChayAsync(Ct);
        await giaoDich.CommitAsync(Ct);
    }

    [CanKetNoiTestFact]
    public async Task UC10_J4DongThoiVoiGiaoTheoPhieuYeuCau_ChiMotBenThangVaKhongVuaGiaoVuaBiPhat()
    {
        await using var moi = MoiTruongDongThoiD18V.Tao((TruocHan, Nv), (SauHan, null));

        for (var vong = 0; vong < SoVong; vong++)
        {
            await moi.NapDuLieuAsync();
            try
            {
                var ketQua = await moi.ChayDongThoiAsync(
                    (0, dichVu => dichVu.GetRequiredService<GiaoThietBiHandler>().GiaoTheoPhieuYeuCauAsync(
                        Nv,
                        YcE1,
                        [new ThietBiGiaoYeuCau(ThietBiE1, "Tình trạng tốt", null)],
                        Ct)),
                    (1, dichVu => ChayJ4Async(dichVu)));

                var giao = ketQua[0];
                Assert.Null(giao.LoiKhac);
                Assert.Null(ketQua[1].LoiKhac);
                Assert.Null(ketQua[1].Loi);

                var trangThai = await moi.DocAsync(db => TrangThaiYeuCauAsync(db, YcE1));
                var soPhieu = await moi.DocAsync(db => DemPhieuMuonTheoYeuCauAsync(db, YcE1));
                var soViPham = await moi.DocAsync(db => DemViPhamNguonAsync(db, YcE1));
                var tinhTrang = await moi.DocAsync(db => TinhTrangThietBiAsync(db, ThietBiE1));

                if (giao.Loi is null)
                {
                    Assert.Equal("DA_NHAN", trangThai);
                    Assert.Equal(1, soPhieu);
                    Assert.Equal(0, soViPham);
                    Assert.Equal("DANG_DUOC_MUON", tinhTrang);
                }
                else
                {
                    Assert.Contains(giao.Loi.MaLoi, new[] { "TRANG_THAI_KHONG_HOP_LE", "GIU_CHO_HET_HAN" });
                    Assert.Equal("HET_HAN", trangThai);
                    Assert.Equal(0, soPhieu);
                    Assert.Equal(1, soViPham);
                    Assert.Equal("SAN_SANG", tinhTrang);
                }
            }
            finally
            {
                await moi.DonDepAsync();
            }
        }
    }

    [CanKetNoiTestFact]
    public async Task UC10_J4DongThoiVoiRoiDangKyCho_ChiMotBenThangVaNguoiKeDuocCapLuotMotLan()
    {
        await using var moi = MoiTruongDongThoiD18V.Tao((TruocHan, Nv), (SauHan, null));

        for (var vong = 0; vong < SoVong; vong++)
        {
            await moi.NapDuLieuAsync();
            try
            {
                var ketQua = await moi.ChayDongThoiAsync(
                    (0, dichVu => dichVu.GetRequiredService<RoiDangKyChoHandler>().XuLyAsync(SvDkF1, DkF1, Ct)),
                    (1, dichVu => ChayJ4Async(dichVu)));

                var roi = ketQua[0];
                Assert.Null(roi.LoiKhac);
                Assert.Null(ketQua[1].LoiKhac);
                Assert.Null(ketQua[1].Loi);

                var dkF1 = await moi.DocAsync(db => DocDangKyAsync(db, DkF1));
                var dkF2 = await moi.DocAsync(db => DocDangKyAsync(db, DkF2));
                var soViPham = await moi.DocAsync(db => DemViPhamNguonAsync(db, DkF1));

                if (roi.Loi is null)
                {
                    Assert.Equal("DA_HUY", dkF1.TrangThai);
                    Assert.Equal(0, soViPham);
                }
                else
                {
                    Assert.Equal("TRANG_THAI_KHONG_HOP_LE", roi.Loi.MaLoi);
                    Assert.Equal("HET_HAN", dkF1.TrangThai);
                    Assert.Equal(1, soViPham);
                }

                Assert.Equal("DA_THONG_BAO", dkF2.TrangThai);
                Assert.Equal(0, await moi.KhaDungAsync(LoaiF));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoGiuChoAsync(db, DkF2)));
            }
            finally
            {
                await moi.DonDepAsync();
            }
        }
    }

    [CanKetNoiTestFact]
    public async Task UC10_J4DongThoiVoiChuyenLuotThuCong_ChiMotBenThangVaNguoiKeDuocCapLuotMotLan()
    {
        await using var moi = MoiTruongDongThoiD18V.Tao((TruocHan, Nv), (SauHan, null));

        for (var vong = 0; vong < SoVong; vong++)
        {
            await moi.NapDuLieuAsync();
            try
            {
                var ketQua = await moi.ChayDongThoiAsync(
                    (0, dichVu => dichVu.GetRequiredService<ChuyenLuotDanhSachChoHandler>().XuLyAsync(Nv, DkG1, Ct)),
                    (1, dichVu => ChayJ4Async(dichVu)));

                var chuyen = ketQua[0];
                Assert.Null(chuyen.LoiKhac);
                Assert.Null(ketQua[1].LoiKhac);
                Assert.Null(ketQua[1].Loi);

                var dkG1 = await moi.DocAsync(db => DocDangKyAsync(db, DkG1));
                var dkG2 = await moi.DocAsync(db => DocDangKyAsync(db, DkG2));
                var soViPham = await moi.DocAsync(db => DemViPhamNguonAsync(db, DkG1));

                if (chuyen.Loi is null)
                {
                    Assert.Equal("DA_HUY", dkG1.TrangThai);
                    Assert.Equal(0, soViPham);
                }
                else
                {
                    Assert.Equal("TRANG_THAI_KHONG_HOP_LE", chuyen.Loi.MaLoi);
                    Assert.Equal("HET_HAN", dkG1.TrangThai);
                    Assert.Equal(1, soViPham);
                }

                Assert.Equal("DA_THONG_BAO", dkG2.TrangThai);
                Assert.Equal(0, await moi.KhaDungAsync(LoaiG));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoGiuChoAsync(db, DkG2)));
            }
            finally
            {
                await moi.DonDepAsync();
            }
        }
    }

    [CanKetNoiTestFact]
    public async Task UC17_J4HaiInstanceChayCungLuc_MoiNguonHetHanDungMotLanMotViPham()
    {
        await using var moi = MoiTruongDongThoiD18V.Tao((SauHan, null), (SauHan, null));

        for (var vong = 0; vong < SoVong; vong++)
        {
            await moi.NapDuLieuAsync();
            try
            {
                var ketQua = await moi.ChayDongThoiAsync(
                    (0, dichVu => ChayJ4Async(dichVu)),
                    (1, dichVu => ChayJ4Async(dichVu)));

                Assert.All(ketQua, k =>
                {
                    Assert.Null(k.LoiKhac);
                    Assert.Null(k.Loi);
                });

                Assert.Equal("HET_HAN", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, YcI1)));
                Assert.Equal("HET_HAN", (await moi.DocAsync(db => DocDangKyAsync(db, DkH1))).TrangThai);
                Assert.Equal("DA_THONG_BAO", (await moi.DocAsync(db => DocDangKyAsync(db, DkH2))).TrangThai);
                Assert.Equal("DA_THONG_BAO", (await moi.DocAsync(db => DocDangKyAsync(db, DkI1))).TrangThai);
                Assert.Equal(1, await moi.DocAsync(db => DemViPhamNguonAsync(db, YcI1)));
                Assert.Equal(1, await moi.DocAsync(db => DemViPhamNguonAsync(db, DkH1)));
                Assert.Equal(8, await moi.DocAsync(db => DemViPhamSvAsync(db)));
                Assert.Equal(1, await moi.DocAsync(db => DemNhatKyViPhamHeThongAsync(db, YcI1)));
                Assert.Equal(1, await moi.DocAsync(db => DemNhatKyViPhamHeThongAsync(db, DkH1)));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoGiuChoAsync(db, DkH2)));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoGiuChoAsync(db, DkI1)));
            }
            finally
            {
                await moi.DonDepAsync();
            }
        }
    }
}
