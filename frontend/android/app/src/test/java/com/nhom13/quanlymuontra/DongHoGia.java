package com.nhom13.quanlymuontra;

import java.time.Clock;
import java.time.Duration;
import java.time.Instant;
import java.time.ZoneId;
import java.time.ZoneOffset;

/**
 * Đồng hồ giả cho test (D12-L): thời điểm hiện tại do test đặt và dịch, không dùng đồng hồ thật.
 */
public final class DongHoGia extends Clock {

    private Instant bayGio;

    public DongHoGia(Instant batDau) {
        this.bayGio = batDau;
    }

    public void tien(Duration khoang) {
        bayGio = bayGio.plus(khoang);
    }

    @Override
    public ZoneId getZone() {
        return ZoneOffset.UTC;
    }

    @Override
    public Clock withZone(ZoneId zone) {
        return this;
    }

    @Override
    public Instant instant() {
        return bayGio;
    }
}
