package com.nhom13.quanlymuontra.ui.dangkycho;

import androidx.annotation.NonNull;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.ui.dangkycho.TrinhBayLoiDangKyCho.PhanLoai;

/**
 * Một lỗi của thao tác đăng ký chờ: nhóm lỗi để chọn cách phản ứng và lỗi gốc để lấy mã theo dõi.
 * Bất biến.
 */
public final class LoiDangKyCho {

    @NonNull private final PhanLoai phanLoai;
    @NonNull private final ApiError loi;

    public LoiDangKyCho(@NonNull PhanLoai phanLoai, @NonNull ApiError loi) {
        this.phanLoai = phanLoai;
        this.loi = loi;
    }

    @NonNull
    public PhanLoai getPhanLoai() {
        return phanLoai;
    }

    @NonNull
    public ApiError getLoi() {
        return loi;
    }
}
