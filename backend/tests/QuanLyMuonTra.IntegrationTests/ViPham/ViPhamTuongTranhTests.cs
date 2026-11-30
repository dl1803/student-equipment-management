using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.Infrastructure.Persistence;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.ViPham.Application;
using QuanLyMuonTra.SharedKernel;
using static QuanLyMuonTra.IntegrationTests.ViPham.ViPhamTichHopDuLieu;
using static QuanLyMuonTra.IntegrationTests.ViPham.ViPhamTichHopMoiTruong;

namespace QuanLyMuonTra.IntegrationTests.ViPham;

public sealed class ViPhamTuongTranhTests : IAsyncLifetime
{
    private const int SoVong = 5;
    private static readonly CancellationToken Ct = CancellationToken.None;

    private ViPhamTichHopMoiTruong? _mt;

    public Task InitializeAsync()
    {
        _mt = ViPhamTichHopMoiTruong.Tao();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        if (_mt is not null)
        {
            await _mt.DisposeAsync();
        }
    }

    private async Task ChayCacVongAsync(Func<ViPhamTichHopMoiTruong, string, Task> motVong)
    {
        var mt = _mt!;
        await mt.DonDepAsync();
        try
        {
            var goc = Random.Shared.Next(100000, 999000);
            for (var vong = 0; vong < SoVong; vong++)
            {
                await motVong(mt, (goc + vong).ToString());
            }
        }
        finally
        {
            await mt.DonDepAsync();
        }
    }

    [CanKetNoiTestFact]
    public async Task UC09_HaiNhanVienLapCungKhoan_ChiMotBienBanDuocLap()
    {
        await ChayCacVongAsync(async (mt, hau) =>
        {
            var maSv = MaSv(hau);
            PhieuHuHong phieu = null!;
            await mt.NapDuLieuAsync(async db =>
            {
                await TaoSinhVienAsync(db, maSv, "BINH_THUONG");
                phieu = await TaoPhieuHuHongAsync(db, maSv, hau, 1, PhongA);
            });
            var lenh = new LapBienBanLenh(
                phieu.MaPhieu,
                [new KhoanLapBienBanYeuCau(phieu.MaThietBi, "HU_HONG", KhungPhat)]);

            var ketQua = await mt.ChayDongThoiAsync(
                Luot(dv => dv.GetRequiredService<LapBienBanHandler>().XuLyAsync(NhanVienA1, lenh, Ct)),
                Luot(dv => dv.GetRequiredService<LapBienBanHandler>().XuLyAsync(NhanVienA2, lenh, Ct)));

            var thang = Assert.Single(ketQua, k => k.ThanhCong);
            var thua = Assert.Single(ketQua, k => !k.ThanhCong).Loi!;
            var bienBan = Assert.IsType<BienBanViPhamDto>(thang.GiaTri);
            Assert.Equal("TRANG_THAI_KHONG_HOP_LE", thua.MaLoi);
            Assert.Equal(409, thua.MaHttp);
            Assert.Equal(TongTienBienBan, bienBan.TongTien);

            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal(1L, await DemAsync(db, $"""
                    SELECT count(*) AS "Value" FROM vi_pham.bien_ban_vi_pham
                    WHERE ma_phieu_muon = {phieu.MaPhieu} AND trang_thai <> 'DA_HUY'
                    """));
                Assert.Equal(1L, await DemAsync(db, $"""
                    SELECT count(*) AS "Value" FROM vi_pham.chi_tiet_bien_ban
                    WHERE ma_phieu_muon = {phieu.MaPhieu} AND ma_thiet_bi = {phieu.MaThietBi}
                    """));
                Assert.Equal(1L, await DemAsync(db, $"""
                    SELECT count(*) AS "Value" FROM vi_pham.vi_pham WHERE ma_sv = {maSv}
                    """));
                Assert.Equal(1L, await DemAsync(db, $"""
                    SELECT count(*) AS "Value" FROM nhat_ky.nhat_ky_he_thong
                    WHERE thao_tac = 'LAP_BIEN_BAN_VI_PHAM'
                      AND doi_tuong_id IN (
                          SELECT ma_bien_ban FROM vi_pham.bien_ban_vi_pham WHERE ma_phieu_muon = {phieu.MaPhieu})
                    """));
                Assert.Equal("TAM_KHOA", await TrangThaiQuyenMuonAsync(db, maSv));
            });
        });
    }

    [CanKetNoiTestFact]
    public async Task UC09_HaiNhanVienGhiDaNopCungBienBan_ChiMotThanhCongVaNhatKyMotDong()
    {
        await ChayCacVongAsync(async (mt, hau) =>
        {
            var maSv = MaSv(hau);
            var maBienBan = string.Empty;
            await mt.NapDuLieuAsync(async db =>
            {
                await TaoSinhVienAsync(db, maSv, "TAM_KHOA");
                var phieu = await TaoPhieuHuHongAsync(db, maSv, hau, 1, PhongA);
                maBienBan = await TaoBienBanChuaNopAsync(db, maSv, phieu, hau, 1);
            });

            var ketQua = await mt.ChayDongThoiAsync(
                Luot(dv => dv.GetRequiredService<GhiNhanDaNopHandler>().XuLyAsync(NhanVienA1, maBienBan, Ct)),
                Luot(dv => dv.GetRequiredService<GhiNhanDaNopHandler>().XuLyAsync(NhanVienA2, maBienBan, Ct)));

            var thang = Assert.Single(ketQua, k => k.ThanhCong);
            var thua = Assert.Single(ketQua, k => !k.ThanhCong).Loi!;
            var bienBan = Assert.IsType<BienBanViPhamDto>(thang.GiaTri);
            Assert.Equal("DA_NOP", bienBan.TrangThai);
            Assert.NotNull(bienBan.ThoiDiemNop);
            Assert.Equal("TRANG_THAI_KHONG_HOP_LE", thua.MaLoi);
            Assert.Equal(409, thua.MaHttp);

            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal("DA_NOP", await TrangThaiBienBanAsync(db, maBienBan));
                Assert.Equal(1L, await DemNhatKyAsync(db, "GHI_NHAN_NOP_BIEN_BAN_VI_PHAM", maBienBan));
                Assert.Equal("CHUA_NOP", await DocChuoiAsync(db, $"""
                    SELECT gia_tri_truoc->>'TrangThai' AS "Value" FROM nhat_ky.nhat_ky_he_thong
                    WHERE thao_tac = 'GHI_NHAN_NOP_BIEN_BAN_VI_PHAM' AND doi_tuong_id = {maBienBan}
                    """));
                Assert.Equal("DA_NOP", await DocChuoiAsync(db, $"""
                    SELECT gia_tri_sau->>'TrangThai' AS "Value" FROM nhat_ky.nhat_ky_he_thong
                    WHERE thao_tac = 'GHI_NHAN_NOP_BIEN_BAN_VI_PHAM' AND doi_tuong_id = {maBienBan}
                    """));
                Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, maSv));
                Assert.Equal(1L, await DemNhatKySuaSvAsync(db, maSv));
            });
        });
    }

    [CanKetNoiTestFact]
    public async Task UC09_NopVaHuyCungBienBan_KetThucDaHuyVaNhatKyKhopBenThang()
    {
        await ChayCacVongAsync(async (mt, hau) =>
        {
            var maSv = MaSv(hau);
            var maBienBan = string.Empty;
            await mt.NapDuLieuAsync(async db =>
            {
                await TaoSinhVienAsync(db, maSv, "TAM_KHOA");
                var phieu = await TaoPhieuHuHongAsync(db, maSv, hau, 1, PhongA);
                maBienBan = await TaoBienBanChuaNopAsync(db, maSv, phieu, hau, 1);
            });

            var ketQua = await mt.ChayDongThoiAsync(
                Luot(dv => dv.GetRequiredService<GhiNhanDaNopHandler>().XuLyAsync(NhanVienA1, maBienBan, Ct)),
                Luot(dv => dv.GetRequiredService<HuyBienBanHandler>().XuLyAsync(maBienBan, Ct)));

            var daNop = ketQua[0];
            var huy = ketQua[1];
            Assert.True(huy.ThanhCong);
            if (!daNop.ThanhCong)
            {
                Assert.Equal("TRANG_THAI_KHONG_HOP_LE", daNop.Loi!.MaLoi);
                Assert.Equal(409, daNop.Loi.MaHttp);
            }

            var soNop = daNop.ThanhCong ? 1L : 0L;
            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal("DA_HUY", await TrangThaiBienBanAsync(db, maBienBan));
                Assert.Equal(soNop, await DemAsync(db, $"""
                    SELECT count(*) AS "Value" FROM vi_pham.bien_ban_vi_pham
                    WHERE ma_bien_ban = {maBienBan} AND thoi_diem_nop IS NOT NULL
                    """));
                Assert.Equal(soNop, await DemNhatKyAsync(db, "GHI_NHAN_NOP_BIEN_BAN_VI_PHAM", maBienBan));
                Assert.Equal(1L, await DemNhatKyAsync(db, "HUY_BIEN_BAN_VI_PHAM", maBienBan));
                Assert.Equal(daNop.ThanhCong ? "DA_NOP" : "CHUA_NOP", await DocChuoiAsync(db, $"""
                    SELECT gia_tri_truoc->>'TrangThai' AS "Value" FROM nhat_ky.nhat_ky_he_thong
                    WHERE thao_tac = 'HUY_BIEN_BAN_VI_PHAM' AND doi_tuong_id = {maBienBan}
                    """));
                Assert.Equal(1L, await DemAsync(db, $"""
                    SELECT count(*) AS "Value" FROM vi_pham.vi_pham WHERE ma_bien_ban = {maBienBan}
                    """));
                Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, maSv));
                Assert.Equal(1L, await DemNhatKySuaSvAsync(db, maSv));
            });
        });
    }

    [CanKetNoiTestFact]
    public async Task UC09_HaiLanHuyCungBienBan_ChiMotThanhCong()
    {
        await ChayCacVongAsync(async (mt, hau) =>
        {
            var maSv = MaSv(hau);
            var maBienBan = string.Empty;
            await mt.NapDuLieuAsync(async db =>
            {
                await TaoSinhVienAsync(db, maSv, "TAM_KHOA");
                var phieu = await TaoPhieuHuHongAsync(db, maSv, hau, 1, PhongA);
                maBienBan = await TaoBienBanChuaNopAsync(db, maSv, phieu, hau, 1);
            });

            var ketQua = await mt.ChayDongThoiAsync(
                Luot(dv => dv.GetRequiredService<HuyBienBanHandler>().XuLyAsync(maBienBan, Ct)),
                Luot(dv => dv.GetRequiredService<HuyBienBanHandler>().XuLyAsync(maBienBan, Ct)));

            Assert.Single(ketQua, k => k.ThanhCong);
            var thua = Assert.Single(ketQua, k => !k.ThanhCong).Loi!;
            Assert.Equal("TRANG_THAI_KHONG_HOP_LE", thua.MaLoi);
            Assert.Equal(409, thua.MaHttp);

            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal("DA_HUY", await TrangThaiBienBanAsync(db, maBienBan));
                Assert.Equal(1L, await DemNhatKyAsync(db, "HUY_BIEN_BAN_VI_PHAM", maBienBan));
                Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, maSv));
            });
        });
    }

    [CanKetNoiTestFact]
    public async Task UC09_DieuChinhVaGhiDaNopCungBienBan_TongTienLuonKhopChiTiet()
    {
        const long SoTienMoi = 300000;

        await ChayCacVongAsync(async (mt, hau) =>
        {
            var maSv = MaSv(hau);
            var maBienBan = string.Empty;
            PhieuHuHong phieu = null!;
            await mt.NapDuLieuAsync(async db =>
            {
                await TaoSinhVienAsync(db, maSv, "TAM_KHOA");
                phieu = await TaoPhieuHuHongAsync(db, maSv, hau, 1, PhongA);
                maBienBan = await TaoBienBanChuaNopAsync(db, maSv, phieu, hau, 1);
            });
            var lenh = new DieuChinhBienBanLenh(
                [new KhoanDieuChinhYeuCau(phieu.MaThietBi, "HU_HONG", SoTienMoi)]);

            var ketQua = await mt.ChayDongThoiAsync(
                Luot(dv => dv.GetRequiredService<DieuChinhBienBanHandler>().XuLyAsync(maBienBan, lenh, Ct)),
                Luot(dv => dv.GetRequiredService<GhiNhanDaNopHandler>().XuLyAsync(NhanVienA1, maBienBan, Ct)));

            var dieuChinh = ketQua[0];
            var daNop = ketQua[1];
            Assert.True(daNop.ThanhCong);
            if (!dieuChinh.ThanhCong)
            {
                Assert.Equal("TRANG_THAI_KHONG_HOP_LE", dieuChinh.Loi!.MaLoi);
                Assert.Equal(409, dieuChinh.Loi.MaHttp);
            }

            var tongMongDoi = dieuChinh.ThanhCong ? SoTienMoi : TongTienBienBan;
            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal("DA_NOP", await TrangThaiBienBanAsync(db, maBienBan));
                Assert.Equal(tongMongDoi, await TongTienBienBanDbAsync(db, maBienBan));
                Assert.Equal(tongMongDoi, await TongChiTietBienBanAsync(db, maBienBan));
                Assert.Equal(dieuChinh.ThanhCong ? 1L : 0L, await DemNhatKyAsync(db, "DIEU_CHINH_BIEN_BAN_VI_PHAM", maBienBan));
                Assert.Equal(1L, await DemNhatKyAsync(db, "GHI_NHAN_NOP_BIEN_BAN_VI_PHAM", maBienBan));
                Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, maSv));
            });

            await using var phamVi = mt.TaoPhamVi();
            var sauKhiNop = await Assert.ThrowsAsync<QuanLyMuonTra.SharedKernel.LoiNghiepVuException>(
                () => phamVi.ServiceProvider.GetRequiredService<DieuChinhBienBanHandler>()
                    .XuLyAsync(maBienBan, lenh, Ct));
            Assert.Equal("TRANG_THAI_KHONG_HOP_LE", sauKhiNop.MaLoi);
            Assert.Equal(tongMongDoi, await mt.DocAsync(db => TongTienBienBanDbAsync(db, maBienBan)));
        });
    }

    [CanKetNoiTestFact]
    public async Task UC09_LapBienBanMoiVaGhiDaNopBienBanCu_CungSv_BatBienKhoaDungKhiCuoi()
    {
        await ChayCacVongAsync(async (mt, hau) =>
        {
            var maSv = MaSv(hau);
            var maBienBanCu = string.Empty;
            PhieuHuHong phieuMoi = null!;
            await mt.NapDuLieuAsync(async db =>
            {
                await TaoSinhVienAsync(db, maSv, "TAM_KHOA");
                var phieuCu = await TaoPhieuHuHongAsync(db, maSv, hau, 1, PhongA);
                maBienBanCu = await TaoBienBanChuaNopAsync(db, maSv, phieuCu, hau, 1);
                phieuMoi = await TaoPhieuHuHongAsync(db, maSv, hau, 2, PhongA);
            });
            var lenh = new LapBienBanLenh(
                phieuMoi.MaPhieu,
                [new KhoanLapBienBanYeuCau(phieuMoi.MaThietBi, "HU_HONG", KhungPhat)]);

            var ketQua = await mt.ChayDongThoiAsync(
                Luot(dv => dv.GetRequiredService<LapBienBanHandler>().XuLyAsync(NhanVienA1, lenh, Ct)),
                Luot(dv => dv.GetRequiredService<GhiNhanDaNopHandler>().XuLyAsync(NhanVienA2, maBienBanCu, Ct)));

            Assert.All(ketQua, k => Assert.True(k.ThanhCong));

            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal("DA_NOP", await TrangThaiBienBanAsync(db, maBienBanCu));
                Assert.Equal(1L, await DemBienBanChuaNopAsync(db, maSv));
                Assert.Equal("TAM_KHOA", await TrangThaiQuyenMuonAsync(db, maSv));
                var soSua = await DemNhatKySuaSvAsync(db, maSv);
                Assert.Contains(soSua, new[] { 0L, 2L });
            });
        });
    }

    [CanKetNoiTestFact]
    public async Task UC17_J3VaGhiDaNopCungSv_KhongKhoaSaiVaKhongMoSai()
    {
        await ChayCacVongAsync(async (mt, hau) =>
        {
            var maSv = MaSv(hau);
            var maBienBan = string.Empty;
            await mt.NapDuLieuAsync(async db =>
            {
                await TaoSinhVienAsync(db, maSv, "BINH_THUONG");
                var phieu = await TaoPhieuHuHongAsync(db, maSv, hau, 1, PhongA);
                maBienBan = await TaoBienBanChuaNopAsync(db, maSv, phieu, hau, 1);
            });

            var soUngVienKhac = await mt.DocAsync(db => DemAsync(db, $"""
                SELECT count(*) AS "Value" FROM (
                    SELECT s.ma_sv FROM sinh_vien.sinh_vien s
                    JOIN vi_pham.vi_pham vp ON vp.ma_sv = s.ma_sv
                    JOIN vi_pham.bien_ban_vi_pham bb ON bb.ma_bien_ban = vp.ma_bien_ban
                    WHERE s.trang_thai_quyen_muon = 'BINH_THUONG' AND bb.trang_thai = 'CHUA_NOP'
                    UNION
                    SELECT p.ma_sv FROM muon_tra.phieu_muon p
                    JOIN sinh_vien.sinh_vien s ON s.ma_sv = p.ma_sv
                    WHERE s.trang_thai_quyen_muon = 'BINH_THUONG' AND p.trang_thai = 'QUA_HAN'
                ) ung_vien
                WHERE ma_sv NOT LIKE 'KT18-SV-%'
                """));
            Assert.True(
                soUngVienKhac == 0,
                $"Có {soUngVienKhac} sinh viên ngoài bộ thử thuộc diện J3 sẽ khóa; dừng để không đổi dữ liệu chung.");

            var ketQua = await mt.ChayDongThoiAsync(
                Luot(async dv =>
                {
                    var job = dv.GetServices<IJob>().OfType<KhoaQuyenMuonJob>().Single();
                    var db = dv.GetRequiredService<AppDbContext>();
                    await using var giaoDich = await db.Database.BeginTransactionAsync(Ct);
                    var soDaKhoa = await job.ChayAsync(Ct);
                    await giaoDich.CommitAsync(Ct);

                    return soDaKhoa;
                }),
                Luot(dv => dv.GetRequiredService<GhiNhanDaNopHandler>().XuLyAsync(NhanVienA1, maBienBan, Ct)));

            Assert.All(ketQua, k => Assert.True(k.ThanhCong));

            await mt.KiemTraAsync(async db =>
            {
                Assert.Equal("DA_NOP", await TrangThaiBienBanAsync(db, maBienBan));
                Assert.Equal("BINH_THUONG", await TrangThaiQuyenMuonAsync(db, maSv));
                var soSua = await DemNhatKySuaSvAsync(db, maSv);
                Assert.Contains(soSua, new[] { 0L, 2L });
                Assert.Equal((int)(soSua / 2), Assert.IsType<int>(ketQua[0].GiaTri));
            });
        });
    }
}

