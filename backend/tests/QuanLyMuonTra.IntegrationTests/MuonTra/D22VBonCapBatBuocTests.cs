using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Modules.BaoTri.Application;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.MuonTra.Contracts;
using QuanLyMuonTra.Modules.MuonTra.Domain;
using Xunit.Abstractions;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD22V;
using static QuanLyMuonTra.IntegrationTests.MuonTra.KiemD22V;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class D22VBonCapBatBuocTests(ITestOutputHelper output)
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static async Task CapLuotTrongGiaoDichAsync(IServiceProvider dichVu, Guid maPhong, Guid maLoai)
    {
        var db = dichVu.GetRequiredService<DbContext>();
        await using var giaoDich = await db.Database.BeginTransactionAsync(Ct);
        await dichVu.GetRequiredService<IFifoService>().CapLuotChoAsync(maPhong, maLoai, Ct);
        await giaoDich.CommitAsync(Ct);
    }

    [CanKetNoiTestFact]
    public async Task UC06_DuyetSongSongGiaoTrucTiepODonViCuoi_ChiMotThanhCong()
    {
        const string luotDuyet = "NV1 duyet YC-01";
        const string luotGiao = "NV2 giao 01A cho SV-01B";
        await using var moi = MoiTruongDongThoiD22V.Tao(BayGio, Nv1, Nv2);

        await moi.LapCaAsync(SoVong, async vong =>
        {
            Assert.Equal(1L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai01, BayGio)));
            var nhatKyNv1Truoc = await moi.NhatKyAsync(Nv1);
            var nhatKyNv2Truoc = await moi.NhatKyAsync(Nv2);

            var ketQua = await moi.ChayDongThoiAsync(
                (luotDuyet, 0, dichVu => DuyetAsync(dichVu, Nv1, Yc01)),
                (luotGiao, 1, dichVu => GiaoTrucTiepAsync(dichVu, Nv2, Sv01B, Loai01, Tb01A, [AnhBanDau])));
            var chongLan = Ghi(output, "UC06_DuyetVaGiaoTrucTiep", vong, ketQua);

            KiemMotThangMotThua(
                ketQua,
                (luotDuyet, MaLoi.SoLuongKhaDungThayDoi),
                (luotGiao, MaLoi.SoLuongKhaDungThayDoi));

            var nhatKyNv1Sau = await moi.NhatKyAsync(Nv1);
            var nhatKyNv2Sau = await moi.NhatKyAsync(Nv2);
            if (Luot(ketQua, luotDuyet).ThanhCong)
            {
                Assert.Equal("DA_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc01)));
                Assert.Equal("SAN_SANG", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb01A)));
                Assert.Equal(0, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, "D22V-SV-01%")));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv01A)));
                Assert.Equal(0, await moi.DocAsync(db => DemAnhDaGanAsync(db)));
                Assert.True(nhatKyNv1Sau > nhatKyNv1Truoc);
                Assert.Equal(nhatKyNv2Truoc, nhatKyNv2Sau);
            }
            else
            {
                Assert.Equal("CHO_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc01)));
                Assert.Equal("DANG_DUOC_MUON", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb01A)));
                Assert.Equal(1, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, "D22V-SV-01%")));
                Assert.Equal(0, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv01A)));
                Assert.Equal(1, await moi.DocAsync(db => DemAnhDaGanAsync(db)));
                Assert.Equal(nhatKyNv1Truoc, nhatKyNv1Sau);
                Assert.True(nhatKyNv2Sau > nhatKyNv2Truoc);
            }

            Assert.Equal(0L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai01, BayGio)));
            await moi.KiemBatBienAsync();

            return chongLan;
        });
    }

    [CanKetNoiTestFact]
    public async Task UC06_DuyetSongSongLapBaoTriODonViCuoi_ChiMotThanhCong()
    {
        const string luotDuyet = "NV1 duyet YC-02";
        const string luotBaoTri = "NV2 lap bao tri 02A";
        await using var moi = MoiTruongDongThoiD22V.Tao(BayGio, Nv1, Nv2);

        await moi.LapCaAsync(SoVong, async vong =>
        {
            Assert.Equal(1L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai02, BayGio)));
            var nhatKyNv1Truoc = await moi.NhatKyAsync(Nv1);
            var nhatKyNv2Truoc = await moi.NhatKyAsync(Nv2);

            var ketQua = await moi.ChayDongThoiAsync(
                (luotDuyet, 0, dichVu => DuyetAsync(dichVu, Nv1, Yc02)),
                (luotBaoTri, 1, dichVu => dichVu.GetRequiredService<LapBaoTriHandler>()
                    .XuLyAsync(Nv2, new LapBaoTriRequest(Tb02A, "BAO_TRI_DINH_KY"), Ct)));
            var chongLan = Ghi(output, "UC06_DuyetVaLapBaoTri", vong, ketQua);

            KiemMotThangMotThua(
                ketQua,
                (luotDuyet, MaLoi.SoLuongKhaDungThayDoi),
                (luotBaoTri, MaLoi.SoLuongKhaDungThayDoi));

            var nhatKyNv1Sau = await moi.NhatKyAsync(Nv1);
            var nhatKyNv2Sau = await moi.NhatKyAsync(Nv2);
            if (Luot(ketQua, luotDuyet).ThanhCong)
            {
                Assert.Equal("DA_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc02)));
                Assert.Equal("SAN_SANG", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb02A)));
                Assert.Equal(0, await moi.DocAsync(db => DemBaoTriTheoThietBiAsync(db, Tb02A)));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv02A)));
                Assert.True(nhatKyNv1Sau > nhatKyNv1Truoc);
                Assert.Equal(nhatKyNv2Truoc, nhatKyNv2Sau);
            }
            else
            {
                Assert.Equal("CHO_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc02)));
                Assert.Equal("DANG_BAO_TRI_SUA_CHUA", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb02A)));
                Assert.Equal(1, await moi.DocAsync(db => DemBaoTriTheoThietBiAsync(db, Tb02A)));
                Assert.Equal(0, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv02A)));
                Assert.Equal(nhatKyNv1Truoc, nhatKyNv1Sau);
            }

            Assert.Equal(0L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai02, BayGio)));
            await moi.KiemBatBienAsync();

            return chongLan;
        });
    }

    [CanKetNoiTestFact]
    public async Task UC10_ChuyenLuotSongSongGiaoTrucTiepODonViCuoi_KhongGiuChoVuotKhaDung()
    {
        const string luotChuyen = "NV1 chuyen luot DK-03A";
        const string luotGiao = "NV2 giao 03A cho SV-03C";
        await using var moi = MoiTruongDongThoiD22V.Tao(BayGio, Nv1, Nv2);

        await moi.LapCaAsync(SoVong, async vong =>
        {
            Assert.Equal(1L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai03, BayGio)));
            var nhatKyNv2Truoc = await moi.NhatKyAsync(Nv2);

            var ketQua = await moi.ChayDongThoiAsync(
                (luotChuyen, 0, dichVu => dichVu.GetRequiredService<ChuyenLuotDanhSachChoHandler>()
                    .XuLyAsync(Nv1, Dk03A, Ct)),
                (luotGiao, 1, dichVu => GiaoTrucTiepAsync(dichVu, Nv2, Sv03C, Loai03, Tb03A)));
            var chongLan = Ghi(output, "UC10_ChuyenLuotVaGiaoTrucTiep", vong, ketQua);

            KiemKhongLoiNgoaiNghiepVu(ketQua);
            Assert.True(Luot(ketQua, luotChuyen).ThanhCong, Luot(ketQua, luotChuyen).MoTa);
            Assert.Equal("DA_HUY", await moi.DocAsync(db => TrangThaiDangKyAsync(db, Dk03A)));

            var nhatKyNv2Sau = await moi.NhatKyAsync(Nv2);
            if (Luot(ketQua, luotGiao).ThanhCong)
            {
                Assert.Equal("DANG_CHO", await moi.DocAsync(db => TrangThaiDangKyAsync(db, Dk03B)));
                Assert.Equal("DANG_DUOC_MUON", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb03A)));
                Assert.Equal(1, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, "D22V-SV-03%")));
                Assert.Equal(0, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv03B)));
                Assert.True(nhatKyNv2Sau > nhatKyNv2Truoc);
            }
            else
            {
                Assert.Equal(MaLoi.SoLuongKhaDungThayDoi, Luot(ketQua, luotGiao).Loi!.MaLoi);
                Assert.Equal("DA_THONG_BAO", await moi.DocAsync(db => TrangThaiDangKyAsync(db, Dk03B)));
                Assert.Equal("SAN_SANG", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb03A)));
                Assert.Equal(0, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, "D22V-SV-03%")));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv03B)));
                Assert.Equal(nhatKyNv2Truoc, nhatKyNv2Sau);
            }

            Assert.Equal(0L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai03, BayGio)));
            await moi.KiemBatBienAsync();

            return chongLan;
        });
    }

    [CanKetNoiTestFact]
    public async Task UC10_CapLuotFifoSongSongGiaoTrucTiepODonViCuoi_KhongGiuChoVuotKhaDung()
    {
        const string luotCapLuot = "Cap luot FIFO cho DK-04B";
        const string luotGiao = "NV2 giao 04A cho SV-04C";
        await using var moi = MoiTruongDongThoiD22V.Tao(BayGio, Nv1, Nv2);

        await moi.LapCaAsync(SoVong, async vong =>
        {
            Assert.Equal(1L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai04, BayGio)));
            var nhatKyNv2Truoc = await moi.NhatKyAsync(Nv2);

            var ketQua = await moi.ChayDongThoiAsync(
                (luotCapLuot, 0, dichVu => CapLuotTrongGiaoDichAsync(dichVu, P1, Loai04)),
                (luotGiao, 1, dichVu => GiaoTrucTiepAsync(dichVu, Nv2, Sv04C, Loai04, Tb04A)));
            var chongLan = Ghi(output, "UC10_CapLuotFifoVaGiaoTrucTiep", vong, ketQua);

            KiemKhongLoiNgoaiNghiepVu(ketQua);
            Assert.True(Luot(ketQua, luotCapLuot).ThanhCong, Luot(ketQua, luotCapLuot).MoTa);

            var nhatKyNv2Sau = await moi.NhatKyAsync(Nv2);
            if (Luot(ketQua, luotGiao).ThanhCong)
            {
                Assert.Equal("DANG_CHO", await moi.DocAsync(db => TrangThaiDangKyAsync(db, Dk04B)));
                Assert.Equal("DANG_DUOC_MUON", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb04A)));
                Assert.Equal(1, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, "D22V-SV-04%")));
                Assert.Equal(0, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv04B)));
                Assert.True(nhatKyNv2Sau > nhatKyNv2Truoc);
            }
            else
            {
                Assert.Equal(MaLoi.SoLuongKhaDungThayDoi, Luot(ketQua, luotGiao).Loi!.MaLoi);
                Assert.Equal("DA_THONG_BAO", await moi.DocAsync(db => TrangThaiDangKyAsync(db, Dk04B)));
                Assert.Equal("SAN_SANG", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb04A)));
                Assert.Equal(0, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, "D22V-SV-04%")));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv04B)));
                Assert.Equal(nhatKyNv2Truoc, nhatKyNv2Sau);
            }

            Assert.Equal(0L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai04, BayGio)));
            await moi.KiemBatBienAsync();

            return chongLan;
        });
    }

    [CanKetNoiTestFact]
    public async Task UC06_DuyetSongSongXoaCungThietBiODonViCuoi_ChiMotThanhCong()
    {
        const string luotDuyet = "NV1 duyet YC-05";
        const string luotXoa = "QT xoa cung 05A";
        await using var moi = MoiTruongDongThoiD22V.Tao(BayGio, Nv1, Qt);

        await moi.LapCaAsync(SoVong, async vong =>
        {
            Assert.Equal(1L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai05, BayGio)));
            var nhatKyNv1Truoc = await moi.NhatKyAsync(Nv1);
            var nhatKyQtTruoc = await moi.NhatKyAsync(Qt);

            var ketQua = await moi.ChayDongThoiAsync(
                (luotDuyet, 0, dichVu => DuyetAsync(dichVu, Nv1, Yc05)),
                (luotXoa, 1, dichVu => dichVu.GetRequiredService<XoaThietBiHandler>().XuLyAsync(Tb05A, Ct)));
            var chongLan = Ghi(output, "UC06_DuyetVaXoaCung", vong, ketQua);

            KiemMotThangMotThua(
                ketQua,
                (luotDuyet, MaLoi.SoLuongKhaDungThayDoi),
                (luotXoa, MaLoi.SoLuongKhaDungThayDoi));

            var nhatKyNv1Sau = await moi.NhatKyAsync(Nv1);
            var nhatKyQtSau = await moi.NhatKyAsync(Qt);
            if (Luot(ketQua, luotDuyet).ThanhCong)
            {
                Assert.Equal("DA_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc05)));
                Assert.Equal(1, await moi.DocAsync(db => DemThietBiAsync(db, Tb05A)));
                Assert.Equal("SAN_SANG", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb05A)));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv05A)));
                Assert.True(nhatKyNv1Sau > nhatKyNv1Truoc);
                Assert.Equal(nhatKyQtTruoc, nhatKyQtSau);
            }
            else
            {
                Assert.Equal("CHO_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc05)));
                Assert.Equal(0, await moi.DocAsync(db => DemThietBiAsync(db, Tb05A)));
                Assert.Equal(0, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv05A)));
                Assert.Equal(nhatKyNv1Truoc, nhatKyNv1Sau);
            }

            Assert.Equal(0L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai05, BayGio)));
            await moi.KiemBatBienAsync();

            return chongLan;
        });
    }
}
