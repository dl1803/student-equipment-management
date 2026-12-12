package com.nhom13.quanlymuontra.ui.thongbao;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNull;

import org.junit.Test;

/** Bảng ánh xạ loại thông báo sang đích (UI-Screens 5.13, FA 5.3 quy tắc 4). */
public class DichThongBaoTest {

    @Test
    public void UI513_NamLoaiCoDichDungTheoBang() {
        assertEquals(DichThongBao.LICH_SU_MUON_TRA, DichThongBao.tuLoai("NHAC_HAN_TRA"));
        assertEquals(DichThongBao.LICH_SU_MUON_TRA, DichThongBao.tuLoai("QUA_HAN"));
        assertEquals(
                DichThongBao.DANH_SACH_DANG_KY_CHO, DichThongBao.tuLoai("THIET_BI_CHO_SAN_SANG"));
        assertEquals(
                DichThongBao.DANH_SACH_PHIEU_YEU_CAU, DichThongBao.tuLoai("DUYET_HOAC_TU_CHOI"));
        assertEquals(DichThongBao.BIEN_BAN_PHI_PHAT, DichThongBao.tuLoai("VI_PHAM_PHI_PHAT"));
    }

    @Test
    public void FA53_NhacNhoNvNhacBaoTriLoaiLaVaThieuLoai_KhongCoDich() {
        assertNull(DichThongBao.tuLoai("NHAC_NHO_NV"));
        assertNull(DichThongBao.tuLoai("NHAC_BAO_TRI"));
        assertNull(DichThongBao.tuLoai("LOAI_LA"));
        assertNull(DichThongBao.tuLoai(""));
        assertNull(DichThongBao.tuLoai(null));
    }

    @Test
    public void FA23_MaPhanBietChuHoaChuThuong() {
        assertNull(DichThongBao.tuLoai("nhac_han_tra"));
    }
}
