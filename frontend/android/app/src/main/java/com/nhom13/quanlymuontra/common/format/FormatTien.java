package com.nhom13.quanlymuontra.common.format;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import com.nhom13.quanlymuontra.common.HangSo;
import java.text.DecimalFormat;
import java.text.DecimalFormatSymbols;
import java.util.Locale;

/**
 * Định dạng tiền VNĐ (DS 9.7, ĐX-UI-12, FC 7.2): số nguyên, dấu chấm phân cách hàng nghìn, một
 * khoảng trắng không ngắt U+00A0 rồi {@code VNĐ}, không có phần thập phân. Chỉ định dạng số máy chủ
 * trả về, không tính toán (FA-07).
 */
public final class FormatTien {

    private static final char DAU_NHOM_VI = '.';
    private static final char DAU_NHOM_EN = ',';
    // U+00A0 để số và đơn vị không bị tách thành hai dòng.
    private static final String KHOANG_TRANG_KHONG_NGAT = "\u00A0";
    // U+0110 là chữ Đ hoa; viết bằng mã để không phụ thuộc cách chuẩn hóa chữ của tệp nguồn.
    private static final String DON_VI_VI = "VN\u0110";
    private static final String DON_VI_EN = "VND";

    private FormatTien() {}

    /** Ví dụ {@code 240000} thành {@code 240.000 VNĐ} và {@code 0} thành {@code 0 VNĐ}. */
    @NonNull
    public static String tien(long soTien) {
        return tien(soTien, Locale.forLanguageTag("vi"));
    }

    /**
     * Định dạng tiền theo ngôn ngữ: {@code vi} dùng dấu chấm và {@code VNĐ}, {@code en} dùng dấu
     * phẩy và {@code VND}; luôn có U+00A0 trước đơn vị.
     */
    @NonNull
    public static String tien(long soTien, @NonNull Locale locale) {
        boolean laEn = "en".equals(locale.getLanguage());
        DecimalFormatSymbols kyHieu = new DecimalFormatSymbols(Locale.ROOT);
        kyHieu.setGroupingSeparator(laEn ? DAU_NHOM_EN : DAU_NHOM_VI);
        DecimalFormat dinhDang = new DecimalFormat("#,##0", kyHieu);
        return dinhDang.format(soTien) + KHOANG_TRANG_KHONG_NGAT + (laEn ? DON_VI_EN : DON_VI_VI);
    }

    /** Như {@link #tien(long)}; {@code null} thành {@link HangSo#GIA_TRI_THIEU}. */
    @NonNull
    public static String tien(@Nullable Long soTien) {
        return soTien == null ? HangSo.GIA_TRI_THIEU : tien(soTien.longValue());
    }

    /** Như {@link #tien(long, Locale)}; {@code null} thành {@link HangSo#GIA_TRI_THIEU}. */
    @NonNull
    public static String tien(@Nullable Long soTien, @NonNull Locale locale) {
        return soTien == null ? HangSo.GIA_TRI_THIEU : tien(soTien.longValue(), locale);
    }
}
