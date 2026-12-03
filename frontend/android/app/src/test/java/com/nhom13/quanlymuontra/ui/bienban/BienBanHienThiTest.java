package com.nhom13.quanlymuontra.ui.bienban;

import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.HoTroViPham;
import com.nhom13.quanlymuontra.generated.model.BienBanViPham;
import com.nhom13.quanlymuontra.ui.lichsu.ChiTietPhieuMuonTrinhBay;
import org.junit.Test;

/**
 * Quy tắc trình bày thẻ biên bản của SCR-SV-11 (UI-Screens 5.11; UF-SV-06 A1): dùng lại quy tắc của SCR-SV-10, nên
 * kiểm riêng ba trạng thái biên bản (Chưa nộp, Đã nộp, Đã hủy) mà màn hình mới dựa vào.
 */
public class BienBanHienThiTest {

    @Test
    public void UI511_BienBanChuaNop_NhacNopTienVaKhongCoThoiDiemNop() {
        BienBanViPham bb =
                HoTroViPham.bienBan("BB-261128-000001", "CHUA_NOP");

        assertTrue(ChiTietPhieuMuonTrinhBay.coNhacNopTien(bb));
        assertFalse(ChiTietPhieuMuonTrinhBay.coThoiDiemNop(bb));
    }

    @Test
    public void UI511_BienBanDaNop_CoThoiDiemNopVaKhongNhacNopTien() {
        BienBanViPham bb =
                HoTroViPham.bienBan("BB-261128-000001", "DA_NOP");

        assertFalse(ChiTietPhieuMuonTrinhBay.coNhacNopTien(bb));
        assertTrue(ChiTietPhieuMuonTrinhBay.coThoiDiemNop(bb));
    }

    @Test
    public void UI511_BienBanDaHuy_KhongNhacNopTienVaKhongCoThoiDiemNop() {
        BienBanViPham bb =
                HoTroViPham.bienBan("BB-261128-000001", "DA_HUY");

        assertFalse(ChiTietPhieuMuonTrinhBay.coNhacNopTien(bb));
        assertFalse(ChiTietPhieuMuonTrinhBay.coThoiDiemNop(bb));
    }
}
