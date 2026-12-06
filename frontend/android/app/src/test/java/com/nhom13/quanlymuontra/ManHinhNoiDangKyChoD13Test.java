package com.nhom13.quanlymuontra;

import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

import org.junit.Test;

/**
 * Bảo vệ cấu trúc DLG-SV-01 và chỗ nối đăng ký chờ ở SCR-SV-03, SCR-SV-04 bằng cách đọc tài nguyên
 * và mã nguồn (JVM). Hình thức thật, bố cục ở 320/360/412 dp, cỡ chữ 1,3 lần, vùng chạm 48 dp, TalkBack, nhịp đếm thật,
 * hộp thoại thật và điều hướng thật cần thiết bị hoặc emulator: chưa chạy.
 */
public class ManHinhNoiDangKyChoD13Test {

    private static final String RES = "src/main/res";
    private static final String JAVA = "src/main/java/com/nhom13/quanlymuontra";
    private static final String MA = JAVA + "/ui/dangkycho";

    private static void coTatCa(String noiDung, String... mau) {
        for (String m : mau) {
            assertTrue(m, noiDung.contains(m));
        }
    }

    @Test
    public void UI_DLGSV01_Layout_CoThongTinGiaiThichVaHaiNutDongTruocXemDanhSach() {
        String hop = TaiNguyen.docChu(RES + "/layout/dialog_da_dang_ky_cho.xml");
        coTatCa(
                hop,
                "@string/dang_ky_cho_dlg_tieu_de",
                "@+id/tv_thong_tin",
                "@+id/sb_trang_thai",
                "@+id/tv_so_thu_tu",
                "@string/dang_ky_cho_dlg_giai_thich",
                "@+id/btn_dong",
                "Widget.Ds.Button.Secondary",
                "@string/hanh_dong_dong",
                "@+id/btn_xem_danh_sach",
                "Widget.Ds.Button.Primary",
                "@string/dang_ky_cho_dlg_xem_ds");
        assertTrue(hop.indexOf("@+id/btn_dong") < hop.indexOf("@+id/btn_xem_danh_sach"));
    }

    @Test
    public void UI53_UI54_HaiManHinhCoKhoiThongBaoLoiDangKyCho() {
        coTatCa(
                TaiNguyen.docChu(RES + "/layout/fragment_chi_tiet_loai_thiet_bi.xml"),
                "@+id/banner_loi_dang_ky_cho");
        coTatCa(
                TaiNguyen.docChu(RES + "/layout/view_soan_phieu_dau.xml"),
                "@+id/banner_loi_dang_ky_cho");
    }

    @Test
    public void UI_DLGSV01_KhongDongKhiChamLopNenVaTraKetQuaXemDanhSach() {
        String ma = TaiNguyen.docChu(MA + "/DaDangKyChoDialogFragment.java");

        coTatCa(
                ma,
                "setCanceledOnTouchOutside(false)",
                "setFragmentResult(KHOA_KET_QUA",
                "datKhiXemDanhSach",
                "btnDong.requestFocus()");
    }

    @Test
    public void UI53_UI54_HaiFragmentGoiViewModelGuiDangKyChoVaKhongGoiApiTrucTiep() {
        for (String tep :
                new String[] {
                    JAVA + "/ui/tracuu/ChiTietLoaiThietBiFragment.java",
                    JAVA + "/ui/phieuyeucau/SoanPhieuYeuCauFragment.java"
                }) {
            String ma = TaiNguyen.docChu(tep);
            coTatCa(
                    ma,
                    "viewModel.guiDangKyCho()",
                    "DaDangKyChoDialogFragment.hien",
                    "DaDangKyChoDialogFragment.datKhiXemDanhSach",
                    "HienLoiDangKyCho.hien",
                    "setChuaXacDinhKetQua");
            assertFalse(tep, ma.contains("svDangKyCho"));
            assertFalse(tep, ma.contains("DangKyChoRepository"));
        }
    }
}
