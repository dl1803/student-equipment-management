using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.MuonTra.BanGiaoTestSupport;
using static QuanLyMuonTra.IntegrationTests.MuonTra.D23VAnhSupport;
using static QuanLyMuonTra.IntegrationTests.MuonTra.GhiKetQuaKiemTraTestSupport;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class D23VAnhKhiTraTests
{
    private const string CtT2 = "019c0000-0000-7000-8000-0000000d14f2";
    private const string CtT3 = "019c0000-0000-7000-8000-0000000d14f3";

    private const string XoaAnhD14 = """
        DELETE FROM luu_tru.anh_tai_len
        WHERE nguoi_tai_len IN ('019c0000-0000-7000-8000-0000000d14a1', '019c0000-0000-7000-8000-0000000d14a2');
        """;

    private static readonly Guid Nv2 = Guid.Parse("019c0000-0000-7000-8000-0000000d14a2");

    private static Task<int> DemNhatKyKetQuaAsync(MoiTruongTichHopMuonTra moi) =>
        DemAsync(moi.Db, $"""
            SELECT count(*)::integer AS "Value" FROM nhat_ky.nhat_ky_he_thong
            WHERE thao_tac = 'GHI_KET_QUA_KIEM_TRA'
              AND doi_tuong_id IN ({CtT1.ToString()}, {CtT2}, {CtT3})
            """);

    private static async Task KiemTraKhongGhiGiAsync(MoiTruongTichHopMuonTra moi, int nhatKyTruoc)
    {
        foreach (var maThietBi in new[] { T1, T2, T3 })
        {
            Assert.Equal("DANG_DUOC_MUON", await DocTinhTrangThietBiAsync(moi.Db, maThietBi));
            Assert.Null((await DocChiTietAsync(moi.Db, maThietBi)).KetQua);
        }

        Assert.Equal("DANG_MUON", await DocTrangThaiPhieuAsync(moi.Db, PmA));
        Assert.Equal(nhatKyTruoc, await DemNhatKyKetQuaAsync(moi));
    }

    private static async Task KiemTraTraTuChoiAnhAsync(
        Func<MoiTruongTichHopMuonTra, Task<Guid>> taoAnh,
        string maThietBiNhanAnh,
        Action<DongAnhD23V> kiemAnhSauLoi)
    {
        await using var moi = await MoiTruongTichHopMuonTra.TaoAsync(Nv1, BayGio, false);

        try
        {
            await moi.ThucThiSqlAsync(XoaAnhD14);
            await moi.ThucThiSqlAsync(XoaD14);
            await moi.NapDuLieuAsync(FileDuLieu, QuyenP1P2);
            var maAnh = await taoAnh(moi);
            var nhatKyTruoc = await DemNhatKyKetQuaAsync(moi);
            IReadOnlyList<KetQuaKiemTraYeuCau> dsKetQua = [NguyenVen(T1), HuHong(maThietBiNhanAnh, [maAnh])];

            var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(
                () => moi.Lay<GhiKetQuaKiemTraHandler>().XuLyAsync(Nv1, PmA, dsKetQua, Ct));

            Assert.Equal("DU_LIEU_KHONG_HOP_LE", loi.MaLoi);
            await KiemTraKhongGhiGiAsync(moi, nhatKyTruoc);
            kiemAnhSauLoi(await DocAnhD23VAsync(moi.Db, maAnh));
        }
        finally
        {
            await moi.ThucThiSqlAsync(XoaAnhD14);
            await moi.ThucThiSqlAsync(XoaD14);
        }
    }

    private static void KiemAnhChuaGan(DongAnhD23V anh)
    {
        Assert.Null(anh.DoiTuongLoai);
        Assert.Null(anh.DoiTuongId);
        Assert.Null(anh.GiaiDoan);
    }

    private static async Task KiemTraAnhKhiTraAsync(MoiTruongTichHopMuonTra moi, Guid maAnh, string maChiTiet)
    {
        var anh = await DocAnhD23VAsync(moi.Db, maAnh);

        Assert.Equal(MaDoiTuongAnh.ChiTietPhieuMuon, anh.DoiTuongLoai);
        Assert.Equal(maChiTiet, anh.DoiTuongId);
        Assert.Equal(MaGiaiDoanAnh.KhiTra, anh.GiaiDoan);
        Assert.Equal("tinh-trang-anh", anh.Bucket);
        Assert.StartsWith("khi-tra/", anh.KhoaLuuTru);
    }

    [CanKetNoiTestFact]
    public Task NFR01_KhiTra_AnhDoNhanVienKhacTai_HoanTacCaLoVaAnhVanChuaGan() =>
        KiemTraTraTuChoiAnhAsync(
            async moi =>
            {
                var maAnh = await TaiAnhD23VAsync(moi, MaGiaiDoanAnh.KhiTra);
                await moi.ThucThiSqlAsync(
                    $"UPDATE luu_tru.anh_tai_len SET nguoi_tai_len = '{Nv2}' WHERE ma_anh = '{maAnh}'");

                return maAnh;
            },
            T2,
            KiemAnhChuaGan);

    [CanKetNoiTestFact]
    public Task NFR01_KhiTra_AnhGiaiDoanBanDau_HoanTacCaLoVaAnhVanChuaGan() =>
        KiemTraTraTuChoiAnhAsync(
            moi => TaiAnhD23VAsync(moi, MaGiaiDoanAnh.BanDau),
            T2,
            KiemAnhChuaGan);

    [CanKetNoiTestFact]
    public Task NFR07_KhiTra_AnhDaGanChoChiTietKhac_HoanTacCaLoVaGiuNguyenLienKetCu() =>
        KiemTraTraTuChoiAnhAsync(
            async moi =>
            {
                var maAnh = await TaiAnhD23VAsync(moi, MaGiaiDoanAnh.KhiTra);
                await moi.Lay<IAnhService>().GanAsync(
                    [maAnh],
                    MaDoiTuongAnh.ChiTietPhieuMuon,
                    CtT2,
                    MaGiaiDoanAnh.KhiTra,
                    Ct);

                return maAnh;
            },
            T3,
            anh =>
            {
                Assert.Equal(MaDoiTuongAnh.ChiTietPhieuMuon, anh.DoiTuongLoai);
                Assert.Equal(CtT2, anh.DoiTuongId);
                Assert.Equal(MaGiaiDoanAnh.KhiTra, anh.GiaiDoan);
            });

    [CanKetNoiTestFact]
    public async Task NFR07_KhiTra_NhieuThietBi_MoiAnhGanDungChiTietCuaMinhVaGiaiDoanKhiTra()
    {
        await using var moi = await TaoMoiTruongHoanTacAsync(QuyenP1P2);
        var anhT2 = await TaiAnhD23VAsync(moi, MaGiaiDoanAnh.KhiTra);
        var anhT3A = await TaiAnhD23VAsync(moi, MaGiaiDoanAnh.KhiTra);
        var anhT3B = await TaiAnhD23VAsync(moi, MaGiaiDoanAnh.KhiTra);

        var phieu = await moi.Lay<GhiKetQuaKiemTraHandler>()
            .XuLyAsync(Nv1, PmA, [HuHong(T2, [anhT2]), HuHong(T3, [anhT3A, anhT3B])], Ct);

        await KiemTraAnhKhiTraAsync(moi, anhT2, CtT2);
        await KiemTraAnhKhiTraAsync(moi, anhT3A, CtT3);
        await KiemTraAnhKhiTraAsync(moi, anhT3B, CtT3);
        Assert.Equal(0, await DemAsync(moi.Db, $"""
            SELECT count(*)::integer AS "Value" FROM luu_tru.anh_tai_len
            WHERE doi_tuong_id IN ({CtT2}, {CtT3}) AND giai_doan = 'BAN_DAU'
            """));

        var chiTietT2 = phieu.DsChiTiet.Single(c => c.MaThietBi == T2);
        var chiTietT3 = phieu.DsChiTiet.Single(c => c.MaThietBi == T3);
        Assert.Equal(anhT2, Assert.Single(chiTietT2.DsAnhKhiTra).MaAnh);
        Assert.Empty(chiTietT2.DsAnhBanDau);
        Assert.Equal(2, chiTietT3.DsAnhKhiTra.Count);
        Assert.Contains(chiTietT3.DsAnhKhiTra, a => a.MaAnh == anhT3A);
        Assert.Contains(chiTietT3.DsAnhKhiTra, a => a.MaAnh == anhT3B);
        Assert.Empty(chiTietT3.DsAnhBanDau);
    }
}
