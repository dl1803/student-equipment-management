package com.nhom13.quanlymuontra.common.format;

import static org.junit.Assert.assertEquals;

import java.time.LocalDate;
import java.time.OffsetDateTime;
import java.util.Locale;
import org.junit.Test;

public class FormatThoiGianEnTest {

    private static final Locale VI = Locale.forLanguageTag("vi");
    private static final Locale EN = Locale.forLanguageTag("en");

    @Test
    public void dinhDangNgayGioTheoChuanViVaEn() {
        OffsetDateTime thoiDiem = OffsetDateTime.parse("2026-12-15T17:05:00Z");

        assertEquals("16/12/2026 00:05", FormatThoiGian.ngayGio(thoiDiem, VI));
        assertEquals("16 Dec 2026 00:05", FormatThoiGian.ngayGio(thoiDiem, EN));
    }

    @Test
    public void dinhDangNgayThuanVaNull() {
        LocalDate ngay = LocalDate.of(2026, 1, 3);

        assertEquals("03/01/2026", FormatThoiGian.ngay(ngay, VI));
        assertEquals("03 Jan 2026", FormatThoiGian.ngay(ngay, EN));
        assertEquals("—", FormatThoiGian.ngay(null, EN));
        assertEquals("—", FormatThoiGian.ngayGio(null, EN));
    }
}
