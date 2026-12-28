package com.nhom13.quanlymuontra.common.format;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import com.nhom13.quanlymuontra.common.HangSo;
import java.time.LocalDate;
import java.time.OffsetDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeFormatterBuilder;
import java.time.temporal.ChronoField;
import java.util.HashMap;
import java.util.Locale;
import java.util.Map;
import java.util.regex.Pattern;

/**
 * Định dạng thời gian để hiển thị (DS 9.7, ĐX-UI-12, FC 7.2). Chỉ định dạng giá trị máy chủ trả về,
 * không tính toán gì (FA-07).
 *
 * <p>Mẫu dùng {@link Locale#ROOT} và bảng tháng EN cố định (Jan..Dec) để không phụ thuộc vùng ngôn
 * ngữ của thiết bị. Giá trị thiếu hiển thị {@link HangSo#GIA_TRI_THIEU}.
 */
public final class FormatThoiGian {

    private static final Map<Long, String> TEN_THANG_EN = taoBangThangEn();

    private static final DateTimeFormatter NGAY_GIO_VI =
            DateTimeFormatter.ofPattern("dd/MM/yyyy HH:mm", Locale.ROOT);
    private static final DateTimeFormatter NGAY_VI =
            DateTimeFormatter.ofPattern("dd/MM/yyyy", Locale.ROOT);
    private static final DateTimeFormatter NGAY_GIO_EN =
            new DateTimeFormatterBuilder()
                    .appendPattern("dd ")
                    .appendText(ChronoField.MONTH_OF_YEAR, TEN_THANG_EN)
                    .appendPattern(" yyyy HH:mm")
                    .toFormatter(Locale.ROOT);
    private static final DateTimeFormatter NGAY_EN =
            new DateTimeFormatterBuilder()
                    .appendPattern("dd ")
                    .appendText(ChronoField.MONTH_OF_YEAR, TEN_THANG_EN)
                    .appendPattern(" yyyy")
                    .toFormatter(Locale.ROOT);
    // HH:mm hoặc HH:mm:ss (có thể kèm phần lẻ giây): giá trị giờ quầy đã là giờ Việt Nam.
    private static final Pattern GIO = Pattern.compile("^\\d{2}:\\d{2}(:.*)?$");

    private FormatThoiGian() {}

    /**
     * Thời điểm (UTC hoặc có độ lệch bất kỳ) thành {@code dd/MM/yyyy HH:mm} theo giờ Việt Nam, 24
     * giờ. 17:00 UTC là 00:00 ngày kế tiếp, không bao giờ là 24:00.
     */
    @NonNull
    public static String ngayGio(@Nullable OffsetDateTime thoiDiem) {
        return ngayGio(thoiDiem, Locale.forLanguageTag("vi"));
    }

    /**
     * Định dạng thời điểm theo giờ Việt Nam: {@code vi} là {@code dd/MM/yyyy HH:mm}, {@code en} là
     * {@code dd MMM yyyy HH:mm}.
     */
    @NonNull
    public static String ngayGio(@Nullable OffsetDateTime thoiDiem, @NonNull Locale locale) {
        if (thoiDiem == null) {
            return HangSo.GIA_TRI_THIEU;
        }
        DateTimeFormatter dinhDang = laTiengAnh(locale) ? NGAY_GIO_EN : NGAY_GIO_VI;
        return thoiDiem.atZoneSameInstant(HangSo.MUI_GIO_VN).format(dinhDang);
    }

    /** Ngày thuần thành {@code dd/MM/yyyy}; không đổi múi giờ vì giá trị không có giờ. */
    @NonNull
    public static String ngay(@Nullable LocalDate ngay) {
        return ngay(ngay, Locale.forLanguageTag("vi"));
    }

    /**
     * Định dạng ngày thuần: {@code vi} là {@code dd/MM/yyyy}, {@code en} là {@code dd MMM yyyy}.
     */
    @NonNull
    public static String ngay(@Nullable LocalDate ngay, @NonNull Locale locale) {
        if (ngay == null) {
            return HangSo.GIA_TRI_THIEU;
        }
        DateTimeFormatter dinhDang = laTiengAnh(locale) ? NGAY_EN : NGAY_VI;
        return ngay.format(dinhDang);
    }

    /**
     * Giờ quầy {@code HH:mm[:ss]} thành {@code HH:mm}, không đổi múi giờ. Chuỗi không đúng dạng
     * được trả nguyên văn thay vì gây lỗi (FA 2.2: giá trị lạ không làm vỡ giao diện).
     */
    @NonNull
    public static String gio(@Nullable String gio) {
        if (gio == null) {
            return HangSo.GIA_TRI_THIEU;
        }
        return GIO.matcher(gio).matches() ? gio.substring(0, 5) : gio;
    }

    private static boolean laTiengAnh(@NonNull Locale locale) {
        return "en".equals(locale.getLanguage());
    }

    private static Map<Long, String> taoBangThangEn() {
        String[] ten = {
            "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
        };
        Map<Long, String> map = new HashMap<>(12);
        for (int i = 0; i < ten.length; i++) {
            map.put((long) (i + 1), ten[i]);
        }
        return map;
    }
}
