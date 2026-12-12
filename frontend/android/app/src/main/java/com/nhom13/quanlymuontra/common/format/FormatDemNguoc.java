package com.nhom13.quanlymuontra.common.format;

import androidx.annotation.NonNull;
import java.time.Instant;
import java.time.OffsetDateTime;
import java.util.Locale;

/**
 * Định dạng và tính số giây còn lại của bộ đếm ngược giữ chỗ (DS CMP-21, ĐX-DS-13, FC 7.5). Hàm
 * thuần nhận thời điểm hiện tại làm tham số để kiểm thử không phụ thuộc đồng hồ thật. Còn lại =
 * {@code hanGiuCho} (tuyệt đối, do máy chủ trả) trừ thời điểm hiện tại, không nhỏ hơn 0; không lưu
 * "số giây còn lại" làm trạng thái gốc.
 */
public final class FormatDemNguoc {

    private FormatDemNguoc() {}

    /**
     * Số giây còn lại, làm tròn lên; bằng 0 khi đã đến hoặc quá hạn. Làm tròn lên để giá trị 00:00
     * chỉ hiện khi thật sự không còn thời gian.
     */
    public static long giayConLai(@NonNull OffsetDateTime han, @NonNull Instant bayGio) {
        long mili = han.toInstant().toEpochMilli() - bayGio.toEpochMilli();
        return mili <= 0 ? 0 : (mili + 999) / 1000;
    }

    /**
     * {@code mm:ss} khi dưới 1 giờ, {@code HH:mm:ss} từ 1 giờ trở lên (ĐX-DS-13); số âm coi là 0.
     */
    @NonNull
    public static String conLai(long giay) {
        long g = Math.max(0, giay);
        long gio = g / 3600;
        long phut = (g % 3600) / 60;
        long giayLe = g % 60;
        if (gio > 0) {
            return String.format(Locale.ROOT, "%02d:%02d:%02d", gio, phut, giayLe);
        }
        return String.format(Locale.ROOT, "%02d:%02d", phut, giayLe);
    }
}
