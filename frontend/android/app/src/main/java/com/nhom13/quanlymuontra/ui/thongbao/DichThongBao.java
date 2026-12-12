package com.nhom13.quanlymuontra.ui.thongbao;

import androidx.annotation.Nullable;

/**
 * Đích điều hướng khi chọn một thông báo của SCR-SV-13 (UI-Screens 5.13, FA 5.3 quy tắc 4). Chỉ dựa
 * vào {@code loaiThongBao}, không dựa vào {@code doiTuongLoai} vì API không liệt kê giá trị. Hàm
 * thuần, không phụ thuộc Android.
 */
public enum DichThongBao {
    /** SCR-SV-06. */
    DANH_SACH_PHIEU_YEU_CAU,
    /** SCR-SV-08. */
    DANH_SACH_DANG_KY_CHO,
    /** SCR-SV-09. */
    LICH_SU_MUON_TRA,
    /** SCR-SV-11. */
    BIEN_BAN_PHI_PHAT;

    /**
     * @return đích theo loại; {@code null} nghĩa là không có điều hướng (Nhắc nhở của NV, Nhắc bảo
     *     trì, loại lạ, thiếu loại). Phân biệt chữ hoa chữ thường như mọi mã API.
     */
    @Nullable
    public static DichThongBao tuLoai(@Nullable String loaiThongBao) {
        if (loaiThongBao == null) {
            return null;
        }
        switch (loaiThongBao) {
            case "NHAC_HAN_TRA":
            case "QUA_HAN":
                return LICH_SU_MUON_TRA;
            case "THIET_BI_CHO_SAN_SANG":
                return DANH_SACH_DANG_KY_CHO;
            case "DUYET_HOAC_TU_CHOI":
                return DANH_SACH_PHIEU_YEU_CAU;
            case "VI_PHAM_PHI_PHAT":
                return BIEN_BAN_PHI_PHAT;
            default:
                return null;
        }
    }
}
