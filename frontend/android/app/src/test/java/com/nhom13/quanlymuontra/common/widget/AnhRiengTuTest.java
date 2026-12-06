package com.nhom13.quanlymuontra.common.widget;

import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.TaiNguyen;
import org.junit.Test;

/**
 * Chế độ ảnh riêng tư của D14-L (FA 5.7): đọc mã nguồn trên JVM, không chứng minh việc Glide thật không ghi đĩa
 * (cần thiết bị, FC 9.4).
 */
public class AnhRiengTuTest {

    private static final String WIDGET = "src/main/java/com/nhom13/quanlymuontra/common/widget";

    @Test
    public void FA57_GalleryCoCheDoRiengTuMacDinhTatVaTinHieuAnhLoi() {
        String ma = TaiNguyen.docChu(WIDGET + "/AnhGalleryView.java");

        assertTrue(ma.contains("private boolean anhRiengTu;"));
        assertTrue(ma.contains("public void datAnhRiengTu(boolean riengTu)"));
        assertTrue(ma.contains("public void datKhiAnhLoi(@Nullable Runnable khiLoi)"));
        assertTrue(ma.contains("if (anhRiengTu)"));
        assertTrue(ma.contains("diskCacheStrategy(DiskCacheStrategy.NONE)"));
        // Tín hiệu lỗi chỉ phát trong baoLoi (đã chặn lặp bằng dangLoi và phienBan).
        assertTrue(ma.contains("khiAnhLoi.run()"));
    }

    @Test
    public void FA57_ViewerCoThamSoRiengTuVaGiuChuKyBaThamSoCu() {
        String ma = TaiNguyen.docChu(WIDGET + "/ImageViewerDialogFragment.java");

        assertTrue(ma.contains("@NonNull String url, int soThuTu, @NonNull String tenThietBi) {"));
        assertTrue(ma.contains("return tao(url, soThuTu, tenThietBi, false);"));
        assertTrue(ma.contains("boolean anhRiengTu"));
        assertTrue(ma.contains("diskCacheStrategy(DiskCacheStrategy.NONE)"));
    }
}
