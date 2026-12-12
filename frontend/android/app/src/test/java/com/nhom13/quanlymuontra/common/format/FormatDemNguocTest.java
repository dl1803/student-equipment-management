package com.nhom13.quanlymuontra.common.format;

import static org.junit.Assert.assertEquals;

import java.time.Instant;
import java.time.OffsetDateTime;
import org.junit.Test;

public class FormatDemNguocTest {

    private static final Instant BAY_GIO = Instant.parse("2026-11-28T10:00:00Z");

    @Test
    public void DS_CMP21_DinhDang_DuoiMotGioLaMmSsTuMotGioLaHhMmSs() {
        assertEquals("00:00", FormatDemNguoc.conLai(0));
        assertEquals("00:59", FormatDemNguoc.conLai(59));
        assertEquals("24:10", FormatDemNguoc.conLai(1450));
        assertEquals("59:59", FormatDemNguoc.conLai(3599));
        assertEquals("01:00:00", FormatDemNguoc.conLai(3600));
        assertEquals("25:01:01", FormatDemNguoc.conLai(90061));
    }

    @Test
    public void DS_CMP21_SoAmCoiLaKhong() {
        assertEquals("00:00", FormatDemNguoc.conLai(-5));
    }

    @Test
    public void FC75_GiayConLai_TruHanChoThoiDiemHienTaiLamTronLenVaKhongAm() {
        OffsetDateTime han = OffsetDateTime.parse("2026-11-28T10:00:02.500Z");

        assertEquals(3, FormatDemNguoc.giayConLai(han, BAY_GIO));
        assertEquals(
                0,
                FormatDemNguoc.giayConLai(OffsetDateTime.parse("2026-11-28T10:00:00Z"), BAY_GIO));
        assertEquals(
                0,
                FormatDemNguoc.giayConLai(OffsetDateTime.parse("2026-11-28T09:00:00Z"), BAY_GIO));
        assertEquals(
                1,
                FormatDemNguoc.giayConLai(
                        OffsetDateTime.parse("2026-11-28T10:00:00.001Z"), BAY_GIO));
    }
}
