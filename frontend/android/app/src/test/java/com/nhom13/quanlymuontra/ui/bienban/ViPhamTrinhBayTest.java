package com.nhom13.quanlymuontra.ui.bienban;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.HoTroViPham;
import com.nhom13.quanlymuontra.generated.model.ViPham;
import org.junit.Test;

/** Quy tắc trình bày của SCR-SV-11 và SCR-SV-12 (UI-Screens 5.11, 5.12; UF-SV-06 A1). */
public class ViPhamTrinhBayTest {

    @Test
    public void UI512_KhongDenNhan_KhongCoBienBanVaCoMaThamChieuYeuCau() {
        ViPham vp =
                HoTroViPham.viPham("KHONG_DEN_NHAN", null, "YC-261112-000109", null);

        assertFalse(ViPhamTrinhBay.coBienBan(vp));
        assertEquals("YC-261112-000109", ViPhamTrinhBay.maThamChieu(vp));
    }

    @Test
    public void UI512_KhongDenNhanDoDangKyCho_ThamChieuLaMaDangKy() {
        ViPham vp =
                HoTroViPham.viPham("KHONG_DEN_NHAN", null, null, "DK-261112-000045");

        assertEquals("DK-261112-000045", ViPhamTrinhBay.maThamChieu(vp));
    }

    @Test
    public void UI512_ViPhamCoBienBan_CoLienKetVaKhongCoThamChieu() {
        ViPham vp =
                HoTroViPham.viPham("TRA_TRE", "BB-261128-000001", null, null);

        assertTrue(ViPhamTrinhBay.coBienBan(vp));
        assertNull(ViPhamTrinhBay.maThamChieu(vp));
    }

    @Test
    public void UI512_MaTrongHoacChiCoKhoangTrang_KhongTinhLaCoMa() {
        ViPham vp =
                HoTroViPham.viPham("KHONG_DEN_NHAN", "", " ", "");

        assertFalse(ViPhamTrinhBay.coBienBan(vp));
        assertNull(ViPhamTrinhBay.maThamChieu(vp));
    }

    @Test
    public void UI512_CaHaiMaThamChieu_NoiBangDauPhay() {
        ViPham vp =
                HoTroViPham.viPham("KHONG_DEN_NHAN", null, "YC-1", "DK-2");

        assertEquals("YC-1, DK-2", ViPhamTrinhBay.maThamChieu(vp));
    }
}
