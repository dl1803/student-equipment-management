package com.nhom13.quanlymuontra.ui.bienban;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import com.nhom13.quanlymuontra.generated.model.ViPham;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiTrinhBay;

/**
 * Quy tắc trình bày của SCR-SV-12 (UI-Screens 5.12): chỉ chọn cách hiển thị từ trường máy chủ trả.
 * Tách khỏi Fragment để kiểm thử trên JVM.
 */
public final class ViPhamTrinhBay {

    private ViPhamTrinhBay() {}

    /** Có mã biên bản thì hiện liên kết tới SCR-SV-11; không có thì ghi "Không có biên bản". */
    public static boolean coBienBan(@NonNull ViPham viPham) {
        return ChiTietLoaiTrinhBay.coChu(viPham.getMaBienBan());
    }

    /**
     * Mã tham chiếu của vi phạm Không đến nhận: mã phiếu yêu cầu và/hoặc mã đăng ký chờ (UI-Screens
     * 5.12 Ghi chú). Trả {@code null} khi cả hai đều trống; có cả hai thì nối bằng dấu phẩy.
     */
    @Nullable
    public static String maThamChieu(@NonNull ViPham viPham) {
        String yeuCau = viPham.getMaYeuCau();
        String dangKy = viPham.getMaDangKy();
        boolean coYeuCau = ChiTietLoaiTrinhBay.coChu(yeuCau);
        boolean coDangKy = ChiTietLoaiTrinhBay.coChu(dangKy);
        if (coYeuCau && coDangKy) {
            return yeuCau + ", " + dangKy;
        }
        if (coYeuCau) {
            return yeuCau;
        }
        return coDangKy ? dangKy : null;
    }
}
