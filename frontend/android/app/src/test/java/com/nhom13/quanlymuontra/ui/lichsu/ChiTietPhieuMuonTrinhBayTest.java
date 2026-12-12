package com.nhom13.quanlymuontra.ui.lichsu;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.HoTroPhieuMuon;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.generated.model.BienBanViPham;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonSV;
import com.nhom13.quanlymuontra.ui.lichsu.ChiTietPhieuMuonTrinhBay.TinhTrangTra;
import org.junit.Test;

/**
 * Quy tắc trình bày SCR-SV-10 (UI-Screens 5.10): chưa trả, trả một phần, Mất, không biên bản, 403.
 */
public class ChiTietPhieuMuonTrinhBayTest {

    @Test
    public void UI510_ChuaTra_KetQuaRong() {
        PhieuMuonSV phieu = HoTroPhieuMuon.phieuChuaTra();

        assertEquals(
                TinhTrangTra.CHUA_TRA,
                ChiTietPhieuMuonTrinhBay.tinhTrangTra(phieu.getDsChiTiet().get(0)));
    }

    @Test
    public void UI510_DaTra_CoKetQuaKiemTra() {
        PhieuMuonSV phieu =
                HoTroPhieuMuon.phieu(
                        "DA_TRA", "NGUYEN_VEN", "2026-11-28T08:00:00Z", null, null, null);

        assertEquals(
                TinhTrangTra.DA_TRA,
                ChiTietPhieuMuonTrinhBay.tinhTrangTra(phieu.getDsChiTiet().get(0)));
    }

    @Test
    public void UF_SV_06_Mat_KhongCoNgayTraVaTuongUngTinhTrangMat() {
        PhieuMuonSV phieu = HoTroPhieuMuon.phieu("QUA_HAN", "MAT", null, null, null, null);

        assertEquals(
                TinhTrangTra.MAT,
                ChiTietPhieuMuonTrinhBay.tinhTrangTra(phieu.getDsChiTiet().get(0)));
    }

    @Test
    public void FA23_KetQuaLa_VanLaDaTraVaGiuNguyenMa() {
        PhieuMuonSV phieu =
                HoTroPhieuMuon.phieu(
                        "DA_TRA", "KET_QUA_LA", "2026-11-28T08:00:00Z", null, null, null);

        assertEquals(
                TinhTrangTra.DA_TRA,
                ChiTietPhieuMuonTrinhBay.tinhTrangTra(phieu.getDsChiTiet().get(0)));
        assertEquals("KET_QUA_LA", phieu.getDsChiTiet().get(0).getKetQuaKiemTra());
    }

    @Test
    public void UI510_KhongCoBienBan_DanhSachRong() {
        assertTrue(HoTroPhieuMuon.phieuChuaTra().getDsBienBan().isEmpty());
    }

    @Test
    public void UI510_BienBan_NhacNopChiKhiChuaNopVaThoiDiemNopChiKhiDaNop() {
        BienBanViPham chuaNop =
                HoTroPhieuMuon.phieu(
                                "DA_TRA", "HU_HONG", "2026-11-28T08:00:00Z", null, null, "CHUA_NOP")
                        .getDsBienBan()
                        .get(0);
        BienBanViPham daNop =
                HoTroPhieuMuon.phieu(
                                "DA_TRA", "HU_HONG", "2026-11-28T08:00:00Z", null, null, "DA_NOP")
                        .getDsBienBan()
                        .get(0);
        BienBanViPham daHuy =
                HoTroPhieuMuon.phieu(
                                "DA_TRA", "HU_HONG", "2026-11-28T08:00:00Z", null, null, "DA_HUY")
                        .getDsBienBan()
                        .get(0);

        assertTrue(ChiTietPhieuMuonTrinhBay.coNhacNopTien(chuaNop));
        assertFalse(ChiTietPhieuMuonTrinhBay.coThoiDiemNop(chuaNop));
        assertFalse(ChiTietPhieuMuonTrinhBay.coNhacNopTien(daNop));
        assertTrue(ChiTietPhieuMuonTrinhBay.coThoiDiemNop(daNop));
        assertFalse(ChiTietPhieuMuonTrinhBay.coNhacNopTien(daHuy));
        assertFalse(ChiTietPhieuMuonTrinhBay.coThoiDiemNop(daHuy));
    }

    @Test
    public void UI510_TenThietBiTheoMaTrongPhieuVaDuPhongKhiThieu() {
        PhieuMuonSV phieu = HoTroPhieuMuon.phieuChuaTra();

        assertEquals(
                "Laptop Dell 5420",
                ChiTietPhieuMuonTrinhBay.tenThietBi(phieu, HoTroPhieuMuon.MA_THIET_BI));
        assertEquals("XX-999", ChiTietPhieuMuonTrinhBay.tenThietBi(phieu, "XX-999"));
    }

    @Test
    public void UI510_TraMotPhan_ThietBiDaTraVaChuaTraTachBietTrongCungPhieuDangMuon() {
        PhieuMuonSV phieu = HoTroPhieuMuon.phieuTraMotPhan();

        assertEquals("DANG_MUON", phieu.getTrangThai());
        assertEquals(2, phieu.getDsChiTiet().size());
        assertEquals(
                TinhTrangTra.DA_TRA,
                ChiTietPhieuMuonTrinhBay.tinhTrangTra(phieu.getDsChiTiet().get(0)));
        assertEquals(
                TinhTrangTra.CHUA_TRA,
                ChiTietPhieuMuonTrinhBay.tinhTrangTra(phieu.getDsChiTiet().get(1)));
        assertEquals("Laptop HP 840", ChiTietPhieuMuonTrinhBay.tenThietBi(phieu, "LT-002"));
    }

    @Test
    public void UI510_LaKhongDuQuyen_ChiKhi403VaMaLoiKhongDuQuyen() {
        assertTrue(
                ChiTietPhieuMuonTrinhBay.laKhongDuQuyen(
                        ApiError.http(403, "KHONG_DU_QUYEN", null, null, null)));
        assertFalse(
                ChiTietPhieuMuonTrinhBay.laKhongDuQuyen(
                        ApiError.http(403, "TAI_KHOAN_BI_KHOA", null, null, null)));
        assertFalse(
                ChiTietPhieuMuonTrinhBay.laKhongDuQuyen(
                        ApiError.http(404, "KHONG_TIM_THAY", null, null, null)));
        assertFalse(ChiTietPhieuMuonTrinhBay.laKhongDuQuyen(ApiError.mang()));
    }
}
