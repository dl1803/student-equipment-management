package com.nhom13.quanlymuontra.data.ngonngu;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import java.util.Locale;

/** Ngôn ngữ hiển thị được hỗ trợ: tiếng Việt ({@code vi}) và tiếng Anh ({@code en}). */
public enum NgonNgu {
    VI("vi", "Tiếng Việt", Locale.forLanguageTag("vi")),
    EN("en", "English", Locale.forLanguageTag("en"));

    private final String ma;
    private final String tenTuGoi;
    private final Locale locale;

    NgonNgu(@NonNull String ma, @NonNull String tenTuGoi, @NonNull Locale locale) {
        this.ma = ma;
        this.tenTuGoi = tenTuGoi;
        this.locale = locale;
    }

    @NonNull
    public String getMa() {
        return ma;
    }

    @NonNull
    public String getTenTuGoi() {
        return tenTuGoi;
    }

    @NonNull
    public Locale getLocale() {
        return locale;
    }

    /** Phân tích nghiêm ngặt giá trị JSON: chỉ chấp nhận đúng {@code "vi"} hoặc {@code "en"}. */
    @Nullable
    public static NgonNgu tuMa(@Nullable String ma) {
        if ("vi".equals(ma)) {
            return VI;
        }
        if ("en".equals(ma)) {
            return EN;
        }
        return null;
    }

    /**
     * Phân tích header {@code Content-Language} / {@code X-App-Language}: bỏ khoảng trắng HTTP bao
     * ngoài, chỉ nhận đúng một giá trị chữ thường {@code vi} hoặc {@code en}.
     */
    @Nullable
    public static NgonNgu tuHeader(@Nullable String giaTri) {
        if (giaTri == null) {
            return null;
        }
        return tuMa(giaTri.trim());
    }

    @NonNull
    public static NgonNgu tuLocale(@Nullable Locale locale) {
        if (locale != null && "en".equals(locale.getLanguage())) {
            return EN;
        }
        return VI;
    }
}
