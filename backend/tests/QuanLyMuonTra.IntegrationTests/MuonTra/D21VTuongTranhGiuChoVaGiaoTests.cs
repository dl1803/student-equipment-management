using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.MuonTra.Domain;
using Xunit.Abstractions;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD21V;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class D21VTuongTranhGiuChoVaGiaoTests(ITestOutputHelper output)
{
    private const int SoVong = 10;
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static Task GiaoTrucTiepAsync(IServiceProvider dichVu, Guid maNv, string maSv, Guid maLoai, string maThietBi) =>
        dichVu.GetRequiredService<GiaoThietBiHandler>().GiaoTrucTiepAsync(
            maNv,
            maSv,
            P1,
            [new LoaiVaSoLuongYeuCau(maLoai, 1)],
            [new ThietBiGiaoYeuCau(maThietBi, "Tình trạng tốt", null)],
            Ct);

    private bool Ghi(string tenCa, int vong, KetQuaLuotD21V[] ketQua)
    {
        var chongLan = MoiTruongDongThoiD21V.ChongLan(ketQua);
        output.WriteLine(
            $"[{tenCa}] vong {vong}/{SoVong}: {string.Join(" | ", ketQua.Select(k => k.MoTa))} | chongLan={chongLan}");

        return chongLan;
    }

    private static void KiemMotThangMotThua(KetQuaLuotD21V[] ketQua, string maLoiNguoiThua)
    {
        foreach (var luot in ketQua)
        {
            Assert.True(luot.LoiKhac is null, $"{luot.TenLuot} gặp ngoại lệ ngoài nghiệp vụ: {luot.LoiKhac}");
        }

        Assert.Equal(1, ketQua.Count(k => k.ThanhCong));
        var thua = ketQua.Single(k => !k.ThanhCong);
        Assert.Equal(maLoiNguoiThua, thua.Loi!.MaLoi);
    }

    [CanKetNoiTestFact]
    public async Task UC07_HaiNvGiaoCungThietBiChoHaiSvKhacNhau_ChiMotThanhCong()
    {
        await using var moi = MoiTruongDongThoiD21V.Tao(BayGio, Nv1, Nv2);
        var cacVongChongLan = new List<bool>();

        for (var vong = 1; vong <= SoVong; vong++)
        {
            await moi.NapDuLieuAsync();
            try
            {
                var ketQua = await moi.ChayDongThoiAsync(
                    ("NV1 giao A1 cho SV-A1", 0, dichVu => GiaoTrucTiepAsync(dichVu, Nv1, SvA1, LoaiA, TbA1)),
                    ("NV2 giao A1 cho SV-A2", 1, dichVu => GiaoTrucTiepAsync(dichVu, Nv2, SvA2, LoaiA, TbA1)));
                cacVongChongLan.Add(Ghi("UC07_CungThietBi", vong, ketQua));

                KiemMotThangMotThua(ketQua, MaLoi.ThietBiKhongSanSang);

                Assert.Equal("DANG_DUOC_MUON", await moi.DocAsync(db => TinhTrangThietBiAsync(db, TbA1)));
                Assert.Equal("SAN_SANG", await moi.DocAsync(db => TinhTrangThietBiAsync(db, TbA2)));
                Assert.Equal(1, await moi.DocAsync(db => DemChiTietHieuLucAsync(db, TbA1)));
                Assert.Equal(1, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, "D21V-SV-A%")));
                await moi.KiemBatBienAsync();
            }
            finally
            {
                await moi.DonDepAsync();
            }
        }

        Assert.True(cacVongChongLan.Contains(true), "Không vòng nào có hai lượt chạy chồng thời gian.");
    }

    [CanKetNoiTestFact]
    public async Task UC06_HaiNvDuyetHaiPhieuChoSuatCuoi_ChiMotDuocDuyetNguoiConLaiNhan409()
    {
        await using var moi = MoiTruongDongThoiD21V.Tao(BayGio, Nv1, Nv2);
        var cacVongChongLan = new List<bool>();

        for (var vong = 1; vong <= SoVong; vong++)
        {
            await moi.NapDuLieuAsync();
            try
            {
                Assert.Equal(1L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, LoaiB, BayGio)));

                var ketQua = await moi.ChayDongThoiAsync(
                    ("NV1 duyet YC-B1", 0, dichVu => dichVu.GetRequiredService<DuyetPhieuYeuCauMuonHandler>().XuLyAsync(Nv1, YcB1, Ct)),
                    ("NV2 duyet YC-B2", 1, dichVu => dichVu.GetRequiredService<DuyetPhieuYeuCauMuonHandler>().XuLyAsync(Nv2, YcB2, Ct)));
                cacVongChongLan.Add(Ghi("UC06_DuyetSuatCuoi", vong, ketQua));

                KiemMotThangMotThua(ketQua, MaLoi.SoLuongKhaDungThayDoi);
                Assert.Equal(409, ketQua.Single(k => !k.ThanhCong).Loi!.MaHttp);

                var trangThai = new[]
                {
                    await moi.DocAsync(db => TrangThaiYeuCauAsync(db, YcB1)),
                    await moi.DocAsync(db => TrangThaiYeuCauAsync(db, YcB2))
                };
                Assert.Equal(new[] { "CHO_DUYET", "DA_DUYET" }, trangThai.Order().ToArray());
                Assert.Equal(1, await moi.DocAsync(db => DemYeuCauDaDuyetCoHanAsync(db, YcB1, YcB2)));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoTheoSvAsync(db, "D21V-SV-B%")));
                Assert.Equal(0L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, LoaiB, BayGio)));
                await moi.KiemBatBienAsync();
            }
            finally
            {
                await moi.DonDepAsync();
            }
        }

        Assert.True(cacVongChongLan.Contains(true), "Không vòng nào có hai lượt chạy chồng thời gian.");
    }

    [CanKetNoiTestFact]
    public async Task UC07_HaiGiaoTrucTiepHaiThietBiKhacNhauTranhMotSuatKhaDung_ChiMotThanhCong()
    {
        await using var moi = MoiTruongDongThoiD21V.Tao(BayGio, Nv1, Nv2);
        var cacVongChongLan = new List<bool>();

        for (var vong = 1; vong <= SoVong; vong++)
        {
            await moi.NapDuLieuAsync();
            try
            {
                Assert.Equal(1L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, LoaiC, BayGio)));

                var ketQua = await moi.ChayDongThoiAsync(
                    ("NV1 giao C1 cho SV-C1", 0, dichVu => GiaoTrucTiepAsync(dichVu, Nv1, SvC1, LoaiC, TbC1)),
                    ("NV2 giao C2 cho SV-C2", 1, dichVu => GiaoTrucTiepAsync(dichVu, Nv2, SvC2, LoaiC, TbC2)));
                cacVongChongLan.Add(Ghi("UC07_TranhSuatCuoi", vong, ketQua));

                KiemMotThangMotThua(ketQua, MaLoi.SoLuongKhaDungThayDoi);
                Assert.Equal(409, ketQua.Single(k => !k.ThanhCong).Loi!.MaHttp);

                Assert.Equal(1, await moi.DocAsync(db => DemTheoTinhTrangAsync(db, "D21V-TB-C%", "DANG_DUOC_MUON")));
                Assert.Equal(1, await moi.DocAsync(db => DemTheoTinhTrangAsync(db, "D21V-TB-C%", "SAN_SANG")));
                Assert.Equal(1, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, "D21V-SV-C%")));
                Assert.Equal("DA_DUYET", await moi.DocAsync(db => TrangThaiYeuCauAsync(db, "YC-261130-921003")));
                Assert.Equal(0L, await moi.DocAsync(db => KhaDungThoAsync(db, P1, LoaiC, BayGio)));
                await moi.KiemBatBienAsync();
            }
            finally
            {
                await moi.DonDepAsync();
            }
        }

        Assert.True(cacVongChongLan.Contains(true), "Không vòng nào có hai lượt chạy chồng thời gian.");
    }

    [CanKetNoiTestFact]
    public async Task UC07_HaiNvGiaoHaiLoaiChoCungSvVuotGioiHanTong_ChiMotThanhCong()
    {
        await using var moi = MoiTruongDongThoiD21V.Tao(BayGio, Nv1, Nv2);
        var cacVongChongLan = new List<bool>();

        for (var vong = 1; vong <= SoVong; vong++)
        {
            await moi.NapDuLieuAsync();
            try
            {
                var ketQua = await moi.ChayDongThoiAsync(
                    ("NV1 giao G1 cho SV-D1", 0, dichVu => GiaoTrucTiepAsync(dichVu, Nv1, SvD1, LoaiG, TbG1)),
                    ("NV2 giao H1 cho SV-D1", 1, dichVu => GiaoTrucTiepAsync(dichVu, Nv2, SvD1, LoaiH, TbH1)));
                cacVongChongLan.Add(Ghi("UC07_CungSvVuotGioiHan", vong, ketQua));

                KiemMotThangMotThua(ketQua, MaLoi.VuotGioiHanThietBi);
                Assert.Equal(422, ketQua.Single(k => !k.ThanhCong).Loi!.MaHttp);

                Assert.Equal(1, await moi.DocAsync(db => DemPhieuTheoSvAsync(db, SvD1)));
                Assert.Equal(1, await moi.DocAsync(db => DemTheoTinhTrangAsync(db, "D21V-TB-%", "DANG_DUOC_MUON")));
                await moi.KiemBatBienAsync();
            }
            finally
            {
                await moi.DonDepAsync();
            }
        }

        Assert.True(cacVongChongLan.Contains(true), "Không vòng nào có hai lượt chạy chồng thời gian.");
    }
}
