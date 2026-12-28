package com.nhom13.quanlymuontra.common.format;

import static org.junit.Assert.assertEquals;

import java.util.Locale;
import org.junit.Test;

public class FormatTienEnTest {

    private static final Locale VI = Locale.forLanguageTag("vi");
    private static final Locale EN = Locale.forLanguageTag("en");

    @Test
    public void dinhDangTienTheoChuanViVaEnKemNbsp() {
        assertEquals("240.000\u00A0VN\u0110", FormatTien.tien(240000L, VI));
        assertEquals("240,000\u00A0VND", FormatTien.tien(240000L, EN));
        assertEquals("0\u00A0VND", FormatTien.tien(0L, EN));
        assertEquals("—", FormatTien.tien((Long) null, EN));
    }
}
