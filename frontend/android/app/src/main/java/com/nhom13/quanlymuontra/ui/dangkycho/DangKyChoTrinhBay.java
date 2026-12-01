package com.nhom13.quanlymuontra.ui.dangkycho;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.annotation.StringRes;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import java.time.Instant;
import java.util.List;

/**
 * Quy tắc trình bày một đăng ký chờ ở SCR-SV-08 (UI-Screens 5.8). Lớp thuần để kiểm thử trên JVM. Client chỉ chọn khối
 * hiển thị theo mã trạng thái do máy chủ trả; không tự đổi trạng thái (FA 3.10).
 */
public final class DangKyChoTrinhBay {

    /** Khối nội dung của một dòng theo trạng thái. */
    public enum Khoi {
        DANG_CHO,
        DA_THONG_BAO,
        DA_NHAN,
        DA_HUY,
        HET_HAN,
        /** Mã trạng thái lạ: chỉ hiện nhãn trạng thái. */
        KHAC
    }

    private DangKyChoTrinhBay() {}

    @NonNull
    public static Khoi khoi(@NonNull DangKyCho dangKyCho) {
        String trangThai = dangKyCho.getTrangThai();
        if (trangThai == null) {
            return Khoi.KHAC;
        }
        switch (trangThai) {
            case "DANG_CHO":
                return Khoi.DANG_CHO;
            case "DA_THONG_BAO":
                return Khoi.DA_THONG_BAO;
            case "DA_NHAN":
                return Khoi.DA_NHAN;
            case "DA_HUY":
                return Khoi.DA_HUY;
            case "HET_HAN":
                return Khoi.HET_HAN;
            default:
                return Khoi.KHAC;
        }
    }

    /** Chỉ Đang chờ (Rời danh sách) và Đã thông báo (Từ chối nhận) có nút hành động. */
    public static boolean coNutHanhDong(@NonNull Khoi khoi) {
        return khoi == Khoi.DANG_CHO || khoi == Khoi.DA_THONG_BAO;
    }

    /** Nhãn nút hành động; chỉ gọi khi {@link #coNutHanhDong(Khoi)} là {@code true}. */
    @StringRes
    public static int nhanHanhDong(@NonNull Khoi khoi) {
        switch (khoi) {
            case DANG_CHO:
                return R.string.dang_ky_cho_roi_danh_sach;
            case DA_THONG_BAO:
                return R.string.dang_ky_cho_tu_choi_nhan;
            default:
                throw new IllegalArgumentException("Khối không có nút hành động: " + khoi);
        }
    }

    /** Ghi chú một câu của ba trạng thái kết thúc (Đã nhận, Đã hủy, Hết hạn); 0 nếu trạng thái không có ghi chú. */
    @StringRes
    public static int ghiChu(@NonNull Khoi khoi) {
        switch (khoi) {
            case DA_NHAN:
                return R.string.dang_ky_cho_da_nhan_ghi_chu;
            case DA_HUY:
                return R.string.dang_ky_cho_da_huy_ghi_chu;
            case HET_HAN:
                return R.string.dang_ky_cho_het_han_ghi_chu;
            default:
                return 0;
        }
    }

    /**
     * Nhãn liên kết sang màn hình của ngày sau: Đã nhận xem lịch sử mượn/trả (SCR-SV-09, D14-L), Hết hạn xem vi phạm
     * (SCR-SV-12, D15-L); 0 nếu không có liên kết. Đã nhận mở SCR-SV-09 (D14-L); Hết hạn chưa bấm được vì SCR-SV-12 thuộc D15-L.
     */
    @StringRes
    public static int nhanLienKet(@NonNull Khoi khoi) {
        switch (khoi) {
            case DA_NHAN:
                return R.string.phieu_yeu_cau_xem_lich_su;
            case HET_HAN:
                return R.string.dang_ky_cho_xem_vi_pham;
            default:
                return 0;
        }
    }

    /** Bộ đếm ngược chỉ có ở Đã thông báo và khi máy chủ trả hạn giữ chỗ. */
    public static boolean coDemNguoc(@NonNull DangKyCho dangKyCho) {
        return khoi(dangKyCho) == Khoi.DA_THONG_BAO && dangKyCho.getHanGiuCho() != null;
    }

    /**
     * Đã qua hạn giữ chỗ nhưng máy chủ vẫn trả Đã thông báo: trạng thái ở máy còn cũ, cần tải lại (ĐX-FA-18). Hạn bằng
     * đúng lúc hiện tại cũng tính là đã qua.
     */
    public static boolean conTrangThaiCu(@NonNull DangKyCho dangKyCho, @NonNull Instant bayGio) {
        return coDemNguoc(dangKyCho)
                && !dangKyCho.getHanGiuCho().toInstant().isAfter(bayGio);
    }

    /** Có ít nhất một dòng còn trạng thái cũ. */
    public static boolean coDongTrangThaiCu(
            @Nullable List<DangKyCho> danhSach, @NonNull Instant bayGio) {
        if (danhSach == null) {
            return false;
        }
        for (DangKyCho dong : danhSach) {
            if (conTrangThaiCu(dong, bayGio)) {
                return true;
            }
        }
        return false;
    }
}
