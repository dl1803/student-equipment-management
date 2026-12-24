package com.nhom13.quanlymuontra.ui.trangchu;

import androidx.annotation.DrawableRes;
import androidx.annotation.StringRes;
import com.nhom13.quanlymuontra.R;

/**
 * Tám lối vào chức năng của SCR-SV-01 theo đúng thứ tự Wireframes (lưới hai cột): Tra cứu thiết bị,
 * Đặt trước thiết bị, Phiếu yêu cầu của tôi, Đăng ký chờ của tôi, Lịch sử mượn/trả, Biên bản và phí
 * phạt, Vi phạm, Hồ sơ mượn (UI-Screens 5.1). Gồm tên hiển thị và biểu tượng theo giao diện mẫu;
 * đích điều hướng do {@link TrangChuFragment} quyết định.
 */
enum LoiVaoTrangChu {
    TRA_CUU(R.string.trang_chu_loi_vao_tra_cuu, R.drawable.ic_search),
    DAT_TRUOC(R.string.trang_chu_loi_vao_dat_truoc, R.drawable.ic_event),
    PHIEU_YEU_CAU(R.string.trang_chu_loi_vao_phieu_yeu_cau, R.drawable.ic_receipt),
    DANG_KY_CHO(R.string.trang_chu_loi_vao_dang_ky_cho, R.drawable.ic_hourglass),
    LICH_SU(R.string.trang_chu_loi_vao_lich_su, R.drawable.ic_history),
    BIEN_BAN(R.string.trang_chu_loi_vao_bien_ban, R.drawable.ic_gavel),
    VI_PHAM(R.string.trang_chu_loi_vao_vi_pham, R.drawable.ic_flag),
    HO_SO(R.string.trang_chu_loi_vao_ho_so, R.drawable.ic_person);

    @StringRes private final int nhanResId;
    @DrawableRes private final int bieuTuongResId;

    LoiVaoTrangChu(@StringRes int nhanResId, @DrawableRes int bieuTuongResId) {
        this.nhanResId = nhanResId;
        this.bieuTuongResId = bieuTuongResId;
    }

    @StringRes
    int getNhanResId() {
        return nhanResId;
    }

    @DrawableRes
    int getBieuTuongResId() {
        return bieuTuongResId;
    }
}
