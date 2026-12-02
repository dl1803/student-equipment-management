using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD18V;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

public sealed class HetHanGiuChoDoiChieuViPhamTests
{
    private const int SoVong = 3;
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static async Task ChayJ4Async(IServiceProvider dichVu)
    {
        var db = dichVu.GetRequiredService<DbContext>();
        var job = dichVu.GetServices<IJob>().OfType<HetHanGiuChoJob>().Single();
        await using var giaoDich = await db.Database.BeginTransactionAsync(Ct);
        await job.ChayAsync(Ct);
        await giaoDich.CommitAsync(Ct);
    }

    private static Task<int> DemNguonSaiQuyTacAsync(DbContext db) =>
        db.Database.SqlQuery<int>($"""
            SELECT count(*)::integer AS "Value"
            FROM (
                SELECT y.ma_yeu_cau AS nguon, y.trang_thai
                FROM muon_tra.phieu_yeu_cau_muon y
                WHERE y.ma_sv LIKE 'D18V-SV-%'
                UNION ALL
                SELECT d.ma_dang_ky, d.trang_thai
                FROM muon_tra.dang_ky_cho d
                WHERE d.ma_sv LIKE 'D18V-SV-%'
            ) n
            CROSS JOIN LATERAL (
                SELECT count(*) AS so
                FROM vi_pham.vi_pham v
                WHERE v.loai_vi_pham = 'KHONG_DEN_NHAN'
                  AND (v.ma_yeu_cau = n.nguon OR v.ma_dang_ky = n.nguon)
            ) vp
            WHERE (n.trang_thai = 'HET_HAN' AND n.nguon <> {DkD5} AND vp.so <> 1)
               OR (n.trang_thai <> 'HET_HAN' AND vp.so <> 0)
            """).SingleAsync();

    [CanKetNoiTestFact]
    public async Task UC10_UC17_J4CungGiaoRoiChuyenLuotThuCong_MoiNguonDungMotViPhamHoacKhongCo()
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
                    (0, dichVu => dichVu.GetRequiredService<RoiDangKyChoHandler>().XuLyAsync(SvDkF1, DkF1, Ct)),
                    (0, dichVu => dichVu.GetRequiredService<ChuyenLuotDanhSachChoHandler>().XuLyAsync(Nv, DkG1, Ct)),
                    (1, dichVu => ChayJ4Async(dichVu)),
                    (1, dichVu => ChayJ4Async(dichVu)));

                Assert.All(ketQua, k => Assert.Null(k.LoiKhac));
                Assert.Null(ketQua[3].Loi);
                Assert.Null(ketQua[4].Loi);

                var trangThaiE1 = await moi.DocAsync(db => TrangThaiYeuCauAsync(db, YcE1));
                var dkF1 = await moi.DocAsync(db => DocDangKyAsync(db, DkF1));
                var dkG1 = await moi.DocAsync(db => DocDangKyAsync(db, DkG1));

                Assert.Contains(trangThaiE1, new[] { "DA_NHAN", "HET_HAN" });
                Assert.Contains(dkF1.TrangThai, new[] { "DA_HUY", "HET_HAN" });
                Assert.Contains(dkG1.TrangThai, new[] { "DA_HUY", "HET_HAN" });
                Assert.Equal(trangThaiE1 == "DA_NHAN", ketQua[0].Loi is null);
                Assert.Equal(dkF1.TrangThai == "DA_HUY", ketQua[1].Loi is null);
                Assert.Equal(dkG1.TrangThai == "DA_HUY", ketQua[2].Loi is null);

                Assert.Equal(
                    trangThaiE1 == "DA_NHAN" ? "DANG_DUOC_MUON" : "SAN_SANG",
                    await moi.DocAsync(db => TinhTrangThietBiAsync(db, ThietBiE1)));
                Assert.Equal(
                    trangThaiE1 == "DA_NHAN" ? 1 : 0,
                    await moi.DocAsync(db => DemPhieuMuonTheoYeuCauAsync(db, YcE1)));

                Assert.Equal(0, await moi.DocAsync(DemNguonSaiQuyTacAsync));

                Assert.Equal("DA_THONG_BAO", (await moi.DocAsync(db => DocDangKyAsync(db, DkF2))).TrangThai);
                Assert.Equal("DA_THONG_BAO", (await moi.DocAsync(db => DocDangKyAsync(db, DkG2))).TrangThai);
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoGiuChoAsync(db, DkF2)));
                Assert.Equal(2, await moi.DocAsync(db => DemThongBaoGiuChoAsync(db, DkG2)));
                Assert.Equal(0, await moi.KhaDungAsync(LoaiF));
                Assert.Equal(0, await moi.KhaDungAsync(LoaiG));
            }
            finally
            {
                await moi.DonDepAsync();
            }
        }
    }
}
