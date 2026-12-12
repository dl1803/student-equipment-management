package com.nhom13.quanlymuontra.ui.lichsu;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import com.nhom13.quanlymuontra.common.HangSo;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.generated.model.BienBanViPham;
import com.nhom13.quanlymuontra.generated.model.ChiTietPhieuMuon;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonSV;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiTrinhBay;
import java.util.List;

/**
 * Quy tắc trình bày của SCR-SV-10 (UI-Screens 5.10): chỉ chọn cách hiển thị từ trường máy chủ trả,
 * không tính số ngày trễ, số tiền hay trạng thái (FA-07). Tách khỏi Fragment để kiểm thử trên JVM.
 */
public final class ChiTietPhieuMuonTrinhBay {

    /** Tình trạng trả của một thiết bị, chỉ suy từ {@code ketQuaKiemTra} máy chủ trả. */
    public enum TinhTrangTra {
        /** {@code ketQuaKiemTra} rỗng: thiết bị chưa trả, các mục lúc trả ghi "Chưa trả". */
        CHUA_TRA,
        /** Kết quả Mất: không có ngày giờ trả thực tế (UF-SV-06 bước 3). */
        MAT,
        /** Có kết quả kiểm tra khác (kể cả mã chưa biết): hiển thị đủ các mục lúc trả. */
        DA_TRA
    }

    private ChiTietPhieuMuonTrinhBay() {}

    @NonNull
    public static TinhTrangTra tinhTrangTra(@NonNull ChiTietPhieuMuon chiTiet) {
        String ketQua = chiTiet.getKetQuaKiemTra();
        if (!ChiTietLoaiTrinhBay.coChu(ketQua)) {
            return TinhTrangTra.CHUA_TRA;
        }
        return "MAT".equals(ketQua) ? TinhTrangTra.MAT : TinhTrangTra.DA_TRA;
    }

    /**
     * 403 {@code KHONG_DU_QUYEN}: dữ liệu của người khác (BR-06). Phân nhánh theo status và {@code
     * maLoi}, không theo detail.
     */
    public static boolean laKhongDuQuyen(@NonNull ApiError loi) {
        return loi.getLoai() == ApiError.Loai.HTTP
                && loi.getStatus() != null
                && loi.getStatus() == 403
                && "KHONG_DU_QUYEN".equals(loi.getMaLoi());
    }

    /**
     * Tên thiết bị theo mã trong chính phiếu; không có thì trả mã, không có mã thì dấu gạch dài.
     */
    @NonNull
    public static String tenThietBi(@NonNull PhieuMuonSV phieu, @Nullable String maThietBi) {
        List<ChiTietPhieuMuon> ds = phieu.getDsChiTiet();
        if (ds != null && maThietBi != null) {
            for (ChiTietPhieuMuon ct : ds) {
                if (maThietBi.equals(ct.getMaThietBi())
                        && ChiTietLoaiTrinhBay.coChu(ct.getTenThietBi())) {
                    return ct.getTenThietBi();
                }
            }
        }
        return ChiTietLoaiTrinhBay.coChu(maThietBi) ? maThietBi : HangSo.GIA_TRI_THIEU;
    }

    /** Biên bản Chưa nộp: nhắc nộp tiền trực tiếp tại quầy (UF-SV-06 A1, BR-02, BR-65). */
    public static boolean coNhacNopTien(@NonNull BienBanViPham bienBan) {
        return "CHUA_NOP".equals(bienBan.getTrangThai());
    }

    /** Biên bản Đã nộp và có thời điểm nộp: hiển thị "Nộp: …". */
    public static boolean coThoiDiemNop(@NonNull BienBanViPham bienBan) {
        return "DA_NOP".equals(bienBan.getTrangThai()) && bienBan.getThoiDiemNop() != null;
    }
}
