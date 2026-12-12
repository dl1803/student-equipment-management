package com.nhom13.quanlymuontra.ui.dangkycho;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertThrows;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.HoTroDangKyCho;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import com.nhom13.quanlymuontra.ui.dangkycho.DangKyChoTrinhBay.Khoi;
import java.time.Instant;
import java.util.Arrays;
import java.util.Collections;
import org.junit.Test;

/** Quy tắc trình bày một đăng ký chờ ở SCR-SV-08 (UI-Screens 5.8, ĐX-FA-18). */
public class DangKyChoTrinhBayTest {

    private static final Instant BAY_GIO = Instant.parse("2026-11-30T03:00:00Z");
    private static final String HAN_DA_QUA = "2026-11-30T02:59:00Z";
    private static final String HAN_CON = "2026-11-30T03:30:00Z";

    private static DangKyCho dk(String trangThai, String han) {
        return HoTroDangKyCho.dong(HoTroDangKyCho.MA, trangThai, null, han);
    }

    @Test
    public void UI58_Khoi_TheoMaTrangThai() {
        assertEquals(Khoi.DANG_CHO, DangKyChoTrinhBay.khoi(dk("DANG_CHO", null)));
        assertEquals(Khoi.DA_THONG_BAO, DangKyChoTrinhBay.khoi(dk("DA_THONG_BAO", HAN_CON)));
        assertEquals(Khoi.DA_NHAN, DangKyChoTrinhBay.khoi(dk("DA_NHAN", null)));
        assertEquals(Khoi.DA_HUY, DangKyChoTrinhBay.khoi(dk("DA_HUY", null)));
        assertEquals(Khoi.HET_HAN, DangKyChoTrinhBay.khoi(dk("HET_HAN", null)));
        assertEquals(Khoi.KHAC, DangKyChoTrinhBay.khoi(dk("MA_LA", null)));
    }

    @Test
    public void UI58_NutHanhDong_ChiDangChoVaDaThongBao() {
        assertTrue(DangKyChoTrinhBay.coNutHanhDong(Khoi.DANG_CHO));
        assertTrue(DangKyChoTrinhBay.coNutHanhDong(Khoi.DA_THONG_BAO));
        assertFalse(DangKyChoTrinhBay.coNutHanhDong(Khoi.DA_NHAN));
        assertFalse(DangKyChoTrinhBay.coNutHanhDong(Khoi.DA_HUY));
        assertFalse(DangKyChoTrinhBay.coNutHanhDong(Khoi.HET_HAN));
        assertFalse(DangKyChoTrinhBay.coNutHanhDong(Khoi.KHAC));
    }

    @Test
    public void UI58_NhanHanhDong_RoiVaTuChoiNhan() {
        assertEquals(
                R.string.dang_ky_cho_roi_danh_sach, DangKyChoTrinhBay.nhanHanhDong(Khoi.DANG_CHO));
        assertEquals(
                R.string.dang_ky_cho_tu_choi_nhan,
                DangKyChoTrinhBay.nhanHanhDong(Khoi.DA_THONG_BAO));
        assertThrows(
                IllegalArgumentException.class, () -> DangKyChoTrinhBay.nhanHanhDong(Khoi.DA_NHAN));
    }

    @Test
    public void UI58_GhiChu_BaTrangThaiKetThucCoGhiChuCacTrangThaiKhacKhong() {
        assertEquals(R.string.dang_ky_cho_da_nhan_ghi_chu, DangKyChoTrinhBay.ghiChu(Khoi.DA_NHAN));
        assertEquals(R.string.dang_ky_cho_da_huy_ghi_chu, DangKyChoTrinhBay.ghiChu(Khoi.DA_HUY));
        assertEquals(R.string.dang_ky_cho_het_han_ghi_chu, DangKyChoTrinhBay.ghiChu(Khoi.HET_HAN));
        assertEquals(0, DangKyChoTrinhBay.ghiChu(Khoi.DANG_CHO));
        assertEquals(0, DangKyChoTrinhBay.ghiChu(Khoi.DA_THONG_BAO));
        assertEquals(0, DangKyChoTrinhBay.ghiChu(Khoi.KHAC));
    }

    @Test
    public void UI58_LienKet_DaNhanXemLichSuHetHanXemViPhamCacTrangThaiKhacKhong() {
        assertEquals(
                R.string.phieu_yeu_cau_xem_lich_su, DangKyChoTrinhBay.nhanLienKet(Khoi.DA_NHAN));
        assertEquals(R.string.dang_ky_cho_xem_vi_pham, DangKyChoTrinhBay.nhanLienKet(Khoi.HET_HAN));
        assertEquals(0, DangKyChoTrinhBay.nhanLienKet(Khoi.DA_HUY));
        assertEquals(0, DangKyChoTrinhBay.nhanLienKet(Khoi.DANG_CHO));
        assertEquals(0, DangKyChoTrinhBay.nhanLienKet(Khoi.DA_THONG_BAO));
        assertEquals(0, DangKyChoTrinhBay.nhanLienKet(Khoi.KHAC));
    }

    @Test
    public void UI58_DemNguoc_ChiDaThongBaoCoHan() {
        assertTrue(DangKyChoTrinhBay.coDemNguoc(dk("DA_THONG_BAO", HAN_CON)));
        assertFalse(DangKyChoTrinhBay.coDemNguoc(dk("DA_THONG_BAO", null)));
        assertFalse(DangKyChoTrinhBay.coDemNguoc(dk("DANG_CHO", HAN_CON)));
    }

    @Test
    public void DAFA18_TrangThaiCu_HanBangHoacTruocBayGioLaCu() {
        assertTrue(DangKyChoTrinhBay.conTrangThaiCu(dk("DA_THONG_BAO", HAN_DA_QUA), BAY_GIO));
        assertTrue(
                DangKyChoTrinhBay.conTrangThaiCu(
                        dk("DA_THONG_BAO", "2026-11-30T03:00:00Z"), BAY_GIO));
        assertFalse(DangKyChoTrinhBay.conTrangThaiCu(dk("DA_THONG_BAO", HAN_CON), BAY_GIO));
        assertFalse(DangKyChoTrinhBay.conTrangThaiCu(dk("DA_NHAN", HAN_DA_QUA), BAY_GIO));
        assertFalse(DangKyChoTrinhBay.conTrangThaiCu(dk("DA_THONG_BAO", null), BAY_GIO));
    }

    @Test
    public void DAFA18_DongTrangThaiCu_DanhSachNullRongHoacCoMotDong() {
        assertFalse(DangKyChoTrinhBay.coDongTrangThaiCu(null, BAY_GIO));
        assertFalse(
                DangKyChoTrinhBay.coDongTrangThaiCu(Collections.<DangKyCho>emptyList(), BAY_GIO));
        assertFalse(
                DangKyChoTrinhBay.coDongTrangThaiCu(
                        Arrays.asList(dk("DANG_CHO", null), dk("DA_THONG_BAO", HAN_CON)), BAY_GIO));
        assertTrue(
                DangKyChoTrinhBay.coDongTrangThaiCu(
                        Arrays.asList(dk("DANG_CHO", null), dk("DA_THONG_BAO", HAN_DA_QUA)),
                        BAY_GIO));
    }
}
