package com.nhom13.quanlymuontra.ui.phieuyeucau;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.HoTroPhieuYeuCau;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuon;
import com.nhom13.quanlymuontra.ui.phieuyeucau.ChiTietPhieuTrinhBay.Khoi;
import java.time.Instant;
import org.junit.Test;

public class ChiTietPhieuTrinhBayTest {

    private static final Instant BAY_GIO = Instant.parse("2026-11-28T10:00:00Z");

    private static PhieuYeuCauMuon phieu(String trangThai, String duyet, String han) {
        return HoTroPhieuYeuCau.docPhieu(HoTroPhieuYeuCau.MA_PHIEU, trangThai, duyet, han);
    }

    @Test
    public void UI57_Khoi_MoiTrangThaiDungKhoi() {
        assertEquals(Khoi.CHO_DUYET, ChiTietPhieuTrinhBay.khoi(phieu("CHO_DUYET", null, null)));
        assertEquals(
                Khoi.DA_DUYET,
                ChiTietPhieuTrinhBay.khoi(
                        phieu("DA_DUYET", "2026-11-28T09:30:00Z", "2026-11-28T10:00:00Z")));
        assertEquals(Khoi.TU_CHOI, ChiTietPhieuTrinhBay.khoi(phieu("TU_CHOI", null, null)));
        assertEquals(
                Khoi.DA_NHAN,
                ChiTietPhieuTrinhBay.khoi(phieu("DA_NHAN", "2026-11-28T09:30:00Z", null)));
        assertEquals(Khoi.KHONG_CO, ChiTietPhieuTrinhBay.khoi(phieu("DA_HUY", null, null)));
        assertEquals(Khoi.KHONG_CO, ChiTietPhieuTrinhBay.khoi(phieu("TRANG_THAI_LA", null, null)));
    }

    @Test
    public void UI57_HetHan_PhanBietTruocVaSauDuyetBangThoiDiemDuyet() {
        assertEquals(
                Khoi.HET_HAN_SAU_DUYET,
                ChiTietPhieuTrinhBay.khoi(
                        phieu("HET_HAN", "2026-11-28T09:30:00Z", "2026-11-28T09:59:00Z")));
        assertEquals(
                Khoi.HET_HAN_CHUA_DUYET, ChiTietPhieuTrinhBay.khoi(phieu("HET_HAN", null, null)));
    }

    @Test
    public void UI57_NutTaoPhieuMoi_ChiOTuChoiVaHetHan() {
        assertTrue(ChiTietPhieuTrinhBay.coNutTaoPhieuMoi(Khoi.TU_CHOI));
        assertTrue(ChiTietPhieuTrinhBay.coNutTaoPhieuMoi(Khoi.HET_HAN_SAU_DUYET));
        assertTrue(ChiTietPhieuTrinhBay.coNutTaoPhieuMoi(Khoi.HET_HAN_CHUA_DUYET));
        assertFalse(ChiTietPhieuTrinhBay.coNutTaoPhieuMoi(Khoi.CHO_DUYET));
        assertFalse(ChiTietPhieuTrinhBay.coNutTaoPhieuMoi(Khoi.DA_DUYET));
        assertFalse(ChiTietPhieuTrinhBay.coNutTaoPhieuMoi(Khoi.DA_NHAN));
        assertFalse(ChiTietPhieuTrinhBay.coNutTaoPhieuMoi(Khoi.KHONG_CO));
    }

    @Test
    public void FC75_TrangThaiCu_DaDuyetCoHanDaQua() {
        assertTrue(
                ChiTietPhieuTrinhBay.conTrangThaiCu(
                        phieu("DA_DUYET", "2026-11-28T09:30:00Z", "2026-11-28T10:00:00Z"),
                        BAY_GIO));
        assertTrue(
                ChiTietPhieuTrinhBay.conTrangThaiCu(
                        phieu("DA_DUYET", "2026-11-28T09:30:00Z", "2026-11-28T09:59:59Z"),
                        BAY_GIO));
        assertFalse(
                ChiTietPhieuTrinhBay.conTrangThaiCu(
                        phieu("DA_DUYET", "2026-11-28T09:30:00Z", "2026-11-28T10:30:00Z"),
                        BAY_GIO));
        assertFalse(
                ChiTietPhieuTrinhBay.conTrangThaiCu(
                        phieu("DA_DUYET", "2026-11-28T09:30:00Z", null), BAY_GIO));
        assertFalse(
                ChiTietPhieuTrinhBay.conTrangThaiCu(
                        phieu("HET_HAN", "2026-11-28T09:30:00Z", "2026-11-28T09:59:59Z"), BAY_GIO));
    }

    @Test
    public void UI57_LuuY_DuSauYTheoThuTu() {
        assertEquals(6, ChiTietPhieuTrinhBay.dsLuuY().length);
    }
}
