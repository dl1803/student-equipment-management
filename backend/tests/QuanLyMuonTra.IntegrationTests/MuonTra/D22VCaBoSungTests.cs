using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Modules.BaoTri.Application;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.MuonTra.Domain;
using Xunit.Abstractions;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD22V;
using static QuanLyMuonTra.IntegrationTests.MuonTra.KiemD22V;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class D22VCaBoSungTests(ITestOutputHelper output)
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [CanKetNoiTestFact]
    public async Task UC12_NgungSuDungSongSongDuyetODonViCuoi_ChiMotThanhCong()
    {
        const string luotDuyet = "NV1 duyet YC-06";
        const string luotNgung = "QT ngung su dung 06A";
        await using var moi = MoiTruongDongThoiD22V.Tao(BayGio, Nv1, Qt);

        await moi.LapCaAsync(SoVong, async vong =>
        {
            Assert.Equal(1L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai06, BayGio)));

            var ketQua = await moi.ChayDongThoiAsync(
                (luotDuyet, 0, dichVu => DuyetAsync(dichVu, Nv1, Yc06)),
                (luotNgung, 1, dichVu => dichVu.GetRequiredService<NgungSuDungThietBiHandler>()
                    .XuLyAsync(Tb06A, Ct)));
            var chongLan = Ghi(output, "UC12_NgungSuDungVaDuyet", vong, ketQua);

            KiemMotThangMotThua(
                ketQua,
                (luotDuyet, MaLoi.SoLuongKhaDungThayDoi),
                (luotNgung, MaLoi.SoLuongKhaDungThayDoi));

            Assert.Equal("SAN_SANG", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb06A)));
            if (Luot(ketQua, luotDuyet).ThanhCong)
            {
                Assert.Equal("DA_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc06)));
                Assert.False(await moi.DocAsync(db => NgungSuDungAsync(db, Tb06A)));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv06A)));
            }
            else
            {
                Assert.Equal("CHO_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc06)));
                Assert.True(await moi.DocAsync(db => NgungSuDungAsync(db, Tb06A)));
                Assert.Equal(0, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv06A)));
            }

            Assert.Equal(0L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai06, BayGio)));
            await moi.KiemBatBienAsync();

            return chongLan;
        });
    }

    [CanKetNoiTestFact]
    public async Task UC15_ThanhLySongSongGiaoTrucTiepODonViCuoi_ChiMotThanhCong()
    {
        const string luotGiao = "NV1 giao 07A cho SV-07A";
        const string luotThanhLy = "QT lap quyet dinh thanh ly 07A";
        await using var moi = MoiTruongDongThoiD22V.Tao(BayGio, Nv1, Qt);

        await moi.LapCaAsync(SoVong, async vong =>
        {
            Assert.Equal(1L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai07, BayGio)));

            var ketQua = await moi.ChayDongThoiAsync(
                (luotGiao, 0, dichVu => GiaoTrucTiepAsync(dichVu, Nv1, Sv07A, Loai07, Tb07A)),
                (luotThanhLy, 1, dichVu => dichVu.GetRequiredService<LapQuyetDinhThanhLyHandler>()
                    .XuLyAsync(Qt, new LapQuyetDinhThanhLyRequest(new DateOnly(2026, 11, 30), [Tb07A]), Ct)));
            var chongLan = Ghi(output, "UC15_ThanhLyVaGiaoTrucTiep", vong, ketQua);

            KiemMotThangMotThua(
                ketQua,
                (luotGiao, MaLoi.SoLuongKhaDungThayDoi),
                (luotThanhLy, MaLoi.TrangThaiKhongHopLe));

            if (Luot(ketQua, luotGiao).ThanhCong)
            {
                Assert.Equal("DANG_DUOC_MUON", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb07A)));
                Assert.Equal(1, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, Sv07A)));
                Assert.Equal(0, await moi.DocAsync(db => DemChiTietThanhLyAsync(db, Tb07A)));
            }
            else
            {
                Assert.Equal("DA_THANH_LY", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb07A)));
                Assert.Equal(0, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, Sv07A)));
                Assert.Equal(1, await moi.DocAsync(db => DemChiTietThanhLyAsync(db, Tb07A)));
            }

            Assert.Equal(0L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai07, BayGio)));
            await moi.KiemBatBienAsync();

            return chongLan;
        });
    }

    [CanKetNoiTestFact]
    public async Task UC07_GiaoTheoPhieuSongSongGiaoTrucTiepCungSvVuotGioiHanTong_ChiMotThanhCong()
    {
        const string luotTheoPhieu = "NV1 giao 11A theo YC-11 cho SV-11A";
        const string luotTrucTiep = "NV2 giao truc tiep 12A cho SV-11A";
        await using var moi = MoiTruongDongThoiD22V.Tao(BayGio, Nv1, Nv2);

        await moi.LapCaAsync(SoVong, async vong =>
        {
            var ketQua = await moi.ChayDongThoiAsync(
                (luotTheoPhieu, 0, dichVu => dichVu.GetRequiredService<GiaoThietBiHandler>().GiaoTheoPhieuYeuCauAsync(
                    Nv1,
                    Yc11,
                    [new ThietBiGiaoYeuCau(Tb11A, "Tình trạng tốt", null)],
                    Ct)),
                (luotTrucTiep, 1, dichVu => GiaoTrucTiepAsync(dichVu, Nv2, Sv11A, Loai12, Tb12A)));
            var chongLan = Ghi(output, "UC07_GiaoTheoPhieuVaTrucTiepCungSv", vong, ketQua);

            KiemMotThangMotThua(
                ketQua,
                (luotTheoPhieu, MaLoi.VuotGioiHanThietBi),
                (luotTrucTiep, MaLoi.VuotGioiHanThietBi));

            Assert.Equal(1, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, Sv11A)));
            if (Luot(ketQua, luotTheoPhieu).ThanhCong)
            {
                Assert.Equal("DA_NHAN", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc11)));
                Assert.Equal("DANG_DUOC_MUON", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb11A)));
                Assert.Equal("SAN_SANG", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb12A)));
            }
            else
            {
                Assert.Equal("DA_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc11)));
                Assert.Equal("SAN_SANG", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb11A)));
                Assert.Equal("DANG_DUOC_MUON", await moi.DocAsync(db => TinhTrangThietBiAsync(db, Tb12A)));
            }

            await moi.KiemBatBienAsync();

            return chongLan;
        });
    }

    [CanKetNoiTestFact]
    public async Task UC06_HaiDuyetHaiLoaiThuTuDaoNguoc_KhongDeadlockCaHaiThanhCong()
    {
        const string luotA = "NV1 duyet YC-13A (loai 13, 14)";
        const string luotB = "NV2 duyet YC-13B (loai 14, 13)";
        await using var moi = MoiTruongDongThoiD22V.Tao(BayGio, Nv1, Nv2);

        await moi.LapCaAsync(SoVong, async vong =>
        {
            var ketQua = await moi.ChayDongThoiAsync(
                (luotA, 0, dichVu => DuyetAsync(dichVu, Nv1, Yc13A)),
                (luotB, 1, dichVu => DuyetAsync(dichVu, Nv2, Yc13B)));
            var chongLan = Ghi(output, "UC06_HaiDuyetHaiLoaiDaoThuTu", vong, ketQua);

            KiemKhongLoiNgoaiNghiepVu(ketQua);
            Assert.All(ketQua, luot => Assert.True(luot.ThanhCong, luot.MoTa));

            Assert.Equal("DA_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc13A)));
            Assert.Equal("DA_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, Yc13B)));
            Assert.Equal(2, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv13A)));
            Assert.Equal(2, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, Sv13B)));
            Assert.Equal(0L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai13, BayGio)));
            Assert.Equal(0L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, Loai14, BayGio)));
            await moi.KiemBatBienAsync();

            return chongLan;
        });
    }
}
