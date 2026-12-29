package com.nhom13.quanlymuontra.ui.dangkycho;

import androidx.annotation.NonNull;
import androidx.annotation.StringRes;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.data.model.ApiError;

/**
 * Phân loại lỗi của ba thao tác đăng ký chờ cho giao diện (UI-Screens 5.3, 5.8; FA 3.4, 3.11). Lớp
 * thuần, không phụ thuộc Android View nên kiểm thử được trên JVM.
 *
 * <p>Lỗi mạng, quá thời gian và bị hủy ở thao tác ghi là {@link PhanLoai#CHUA_XAC_DINH}: yêu cầu có
 * thể đã tới máy chủ nên không được báo "thất bại" cũng không được gửi lại ngay (FA 3.11). Mã lỗi
 * nghiệp vụ lấy từ {@code ApiError.getMaLoi()}; mã không có trong bảng rơi vào {@link
 * PhanLoai#HE_THONG} (FA 3.4).
 */
public final class TrinhBayLoiDangKyCho {

    /** Nhóm lỗi quyết định cách giao diện phản ứng. */
    public enum PhanLoai {
        /** 422 {@code CON_HANG_KHONG_DANG_KY_CHO}: thiết bị đang còn hàng nên không đăng ký chờ. */
        CON_HANG,
        /**
         * 409 {@code DA_DANG_KY_CHO}: sinh viên đã có đăng ký chờ đang hoạt động cho loại thiết bị
         * này tại phòng này.
         */
        DA_DANG_KY_CHO,
        /** 422 {@code SV_BI_KHOA_QUYEN_MUON}: quyền mượn bị khóa, mở SCR-SV-14 ở chế độ bị chặn. */
        BI_KHOA_QUYEN_MUON,
        /** 409 hoặc 404 khi rời: đăng ký vừa đổi trạng thái hoặc không còn, tải lại danh sách. */
        DA_THAY_DOI,
        /** 429. */
        QUA_NHIEU_YEU_CAU,
        /** Lỗi mạng, quá thời gian, bị hủy sau khi gửi ghi: chưa biết kết quả. */
        CHUA_XAC_DINH,
        /** Mọi lỗi còn lại: thông báo chung kèm mã theo dõi. */
        HE_THONG
    }

    private static final String MA_CON_HANG = "CON_HANG_KHONG_DANG_KY_CHO";
    private static final String MA_DA_DANG_KY_CHO = "DA_DANG_KY_CHO";
    private static final String MA_BI_KHOA_QUYEN_MUON = "SV_BI_KHOA_QUYEN_MUON";
    private static final String MA_TRANG_THAI_KHONG_HOP_LE = "TRANG_THAI_KHONG_HOP_LE";
    private static final String MA_XUNG_DOT_CAP_NHAT = "XUNG_DOT_CAP_NHAT";
    private static final String MA_KHONG_TIM_THAY = "KHONG_TIM_THAY";
    private static final String MA_QUA_NHIEU_YEU_CAU = "QUA_NHIEU_YEU_CAU";
    private static final int HTTP_KHONG_TIM_THAY = 404;
    private static final int HTTP_XUNG_DOT = 409;
    private static final int HTTP_QUA_NHIEU_YEU_CAU = 429;

    private TrinhBayLoiDangKyCho() {}

    /** Lỗi của {@code svDangKyCho}. */
    @NonNull
    public static PhanLoai phanLoaiGui(@NonNull ApiError loi) {
        if (loi.getLoai() != ApiError.Loai.HTTP) {
            return PhanLoai.CHUA_XAC_DINH;
        }
        String maLoi = loi.getMaLoi();
        Integer status = loi.getStatus();
        boolean thieuMaLoi = maLoi == null || maLoi.trim().isEmpty();
        if (MA_CON_HANG.equals(maLoi)) {
            return PhanLoai.CON_HANG;
        }
        if (MA_DA_DANG_KY_CHO.equals(maLoi)
                || (thieuMaLoi && status != null && status == HTTP_XUNG_DOT)) {
            return PhanLoai.DA_DANG_KY_CHO;
        }
        if (MA_BI_KHOA_QUYEN_MUON.equals(maLoi)) {
            return PhanLoai.BI_KHOA_QUYEN_MUON;
        }
        if (laQuaNhieuYeuCau(loi)) {
            return PhanLoai.QUA_NHIEU_YEU_CAU;
        }
        return PhanLoai.HE_THONG;
    }

    /** Lỗi của {@code svRoiDangKyCho} (rời danh sách hoặc từ chối nhận). */
    @NonNull
    public static PhanLoai phanLoaiRoi(@NonNull ApiError loi) {
        if (loi.getLoai() != ApiError.Loai.HTTP) {
            return PhanLoai.CHUA_XAC_DINH;
        }
        String maLoi = loi.getMaLoi();
        Integer status = loi.getStatus();
        if (MA_TRANG_THAI_KHONG_HOP_LE.equals(maLoi)
                || MA_XUNG_DOT_CAP_NHAT.equals(maLoi)
                || MA_KHONG_TIM_THAY.equals(maLoi)
                || (status != null && (status == HTTP_XUNG_DOT || status == HTTP_KHONG_TIM_THAY))) {
            return PhanLoai.DA_THAY_DOI;
        }
        if (laQuaNhieuYeuCau(loi)) {
            return PhanLoai.QUA_NHIEU_YEU_CAU;
        }
        return PhanLoai.HE_THONG;
    }

    private static boolean laQuaNhieuYeuCau(@NonNull ApiError loi) {
        Integer status = loi.getStatus();
        return MA_QUA_NHIEU_YEU_CAU.equals(loi.getMaLoi())
                || (status != null && status == HTTP_QUA_NHIEU_YEU_CAU);
    }

    /** Thông điệp (chuỗi tài nguyên) cho mỗi nhóm lỗi khi hiển thị trong khối thông báo. */
    @StringRes
    public static int thongDiep(@NonNull PhanLoai phanLoai) {
        switch (phanLoai) {
            case CON_HANG:
                return R.string.dang_ky_cho_con_hang_noi_dung;
            case DA_DANG_KY_CHO:
                return R.string.dang_ky_cho_da_dang_ky;
            case BI_KHOA_QUYEN_MUON:
                return R.string.gui_bi_khoa;
            case DA_THAY_DOI:
                return R.string.dang_ky_cho_da_thay_doi_noi_dung;
            case QUA_NHIEU_YEU_CAU:
                return R.string.qua_nhieu_yeu_cau;
            case CHUA_XAC_DINH:
                return R.string.dang_ky_cho_chua_xac_dinh_gui;
            case HE_THONG:
            default:
                return R.string.loi_he_thong;
        }
    }
}
