package com.nhom13.quanlymuontra.ui.phieuyeucau;

import androidx.annotation.NonNull;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuon;
import java.time.Instant;

/**
 * Quy tắc trình bày của SCR-SV-07 (UI-Screens 5.7). Hàm thuần, không giữ trạng thái, kiểm thử được
 * trên JVM. Chỉ chọn theo giá trị máy chủ trả về (mã trạng thái, {@code thoiDiemDuyet}, {@code
 * hanGiuCho}); client không tự đổi trạng thái theo đồng hồ (ĐX-UF-04, NT-01).
 */
public final class ChiTietPhieuTrinhBay {

    public static final String MA_CHO_DUYET = "CHO_DUYET";
    public static final String MA_DA_DUYET = "DA_DUYET";
    public static final String MA_TU_CHOI = "TU_CHOI";
    public static final String MA_HET_HAN = "HET_HAN";
    public static final String MA_DA_NHAN = "DA_NHAN";

    /**
     * Khối "theo trạng thái" của SCR-SV-07. Đã hủy và mã chưa biết chỉ có nhãn trạng thái ({@link
     * #KHONG_CO}).
     */
    public enum Khoi {
        CHO_DUYET,
        DA_DUYET,
        TU_CHOI,
        /** Hết hạn có thời điểm duyệt: quá thời gian giữ chỗ, đã ghi 1 vi phạm. */
        HET_HAN_SAU_DUYET,
        /** Hết hạn không có thời điểm duyệt: chưa được duyệt trong ngày, không tính vi phạm. */
        HET_HAN_CHUA_DUYET,
        DA_NHAN,
        KHONG_CO
    }

    private static final int[] LUU_Y = {
        R.string.phieu_yeu_cau_luu_y_1,
        R.string.phieu_yeu_cau_luu_y_2,
        R.string.phieu_yeu_cau_luu_y_3,
        R.string.phieu_yeu_cau_luu_y_4,
        R.string.phieu_yeu_cau_luu_y_5,
        R.string.phieu_yeu_cau_luu_y_6
    };

    private ChiTietPhieuTrinhBay() {}

    @NonNull
    public static Khoi khoi(@NonNull PhieuYeuCauMuon phieu) {
        String ma = phieu.getTrangThai();
        if (ma == null) {
            return Khoi.KHONG_CO;
        }
        switch (ma) {
            case MA_CHO_DUYET:
                return Khoi.CHO_DUYET;
            case MA_DA_DUYET:
                return Khoi.DA_DUYET;
            case MA_TU_CHOI:
                return Khoi.TU_CHOI;
            case MA_HET_HAN:
                return phieu.getThoiDiemDuyet() != null
                        ? Khoi.HET_HAN_SAU_DUYET
                        : Khoi.HET_HAN_CHUA_DUYET;
            case MA_DA_NHAN:
                return Khoi.DA_NHAN;
            default:
                return Khoi.KHONG_CO;
        }
    }

    /** {@code true} khi phiếu Đã duyệt có {@code hanGiuCho}: hiển thị bộ đếm ngược. */
    public static boolean coDemNguoc(@NonNull PhieuYeuCauMuon phieu) {
        return MA_DA_DUYET.equals(phieu.getTrangThai()) && phieu.getHanGiuCho() != null;
    }

    /**
     * "Trạng thái cũ" của ĐX-FA-18 / FC 7.5: phiếu vẫn ở trạng thái có đếm ngược và {@code
     * hanGiuCho} đã qua so với {@code bayGio}.
     */
    public static boolean conTrangThaiCu(@NonNull PhieuYeuCauMuon phieu, @NonNull Instant bayGio) {
        return coDemNguoc(phieu) && !phieu.getHanGiuCho().toInstant().isAfter(bayGio);
    }

    /** Có nút Tạo phiếu mới: Từ chối và Hết hạn (UI-Screens 5.7, bảng "Khối theo trạng thái"). */
    public static boolean coNutTaoPhieuMoi(@NonNull Khoi khoi) {
        return khoi == Khoi.TU_CHOI
                || khoi == Khoi.HET_HAN_SAU_DUYET
                || khoi == Khoi.HET_HAN_CHUA_DUYET;
    }

    /** Sáu lưu ý của chế độ "vừa gửi", đúng thứ tự UI-Screens 5.7. */
    @NonNull
    public static int[] dsLuuY() {
        return LUU_Y.clone();
    }
}
