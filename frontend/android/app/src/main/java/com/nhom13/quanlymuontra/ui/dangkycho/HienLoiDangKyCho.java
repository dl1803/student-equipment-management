package com.nhom13.quanlymuontra.ui.dangkycho;

import android.content.Context;
import androidx.annotation.NonNull;
import androidx.annotation.StringRes;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.common.nhan.Tong;
import com.nhom13.quanlymuontra.common.widget.BannerView;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiTrinhBay;

/**
 * Hiển thị một {@link LoiDangKyCho} trong khối thông báo (CMP-24) của SCR-SV-03, SCR-SV-04 và
 * SCR-SV-08 (UI-Screens 3.2, FA 3.4). Các nhóm có hành động riêng (mở SCR-SV-14, mở SCR-SV-08) do
 * màn hình tự xử lý trước khi gọi hàm này.
 */
public final class HienLoiDangKyCho {

    private HienLoiDangKyCho() {}

    /**
     * @param noiDungChuaXacDinh chuỗi nội dung cho nhóm chưa xác định kết quả (khác nhau giữa đăng
     *     ký chờ và rời)
     */
    public static void hien(
            @NonNull Context ctx,
            @NonNull BannerView banner,
            @NonNull LoiDangKyCho loi,
            @StringRes int noiDungChuaXacDinh) {
        Tong tong;
        String tieuDe;
        String noiDung;
        switch (loi.getPhanLoai()) {
            case CON_HANG:
                tong = Tong.INFO;
                tieuDe = ctx.getString(R.string.dang_ky_cho_con_hang_tieu_de);
                noiDung = ctx.getString(R.string.dang_ky_cho_con_hang_noi_dung);
                break;
            case DA_DANG_KY_CHO:
                tong = Tong.WARNING;
                tieuDe = ctx.getString(R.string.dang_ky_cho_da_dang_ky_tieu_de);
                noiDung = ctx.getString(R.string.dang_ky_cho_da_dang_ky);
                break;
            case DA_THAY_DOI:
                tong = Tong.WARNING;
                tieuDe = ctx.getString(R.string.dang_ky_cho_da_thay_doi_tieu_de);
                noiDung = ctx.getString(R.string.dang_ky_cho_da_thay_doi_noi_dung);
                break;
            case CHUA_XAC_DINH:
                tong = Tong.WARNING;
                tieuDe = ctx.getString(R.string.gui_chua_xac_dinh_tieu_de);
                noiDung = ctx.getString(noiDungChuaXacDinh);
                break;
            default:
                // BI_KHOA_QUYEN_MUON, QUA_NHIEU_YEU_CAU, HE_THONG: thông điệp chung kèm mã theo dõi
                // nếu có.
                tong = Tong.DANGER;
                tieuDe = ctx.getString(R.string.dang_ky_cho_loi_tieu_de);
                String chung = ctx.getString(TrinhBayLoiDangKyCho.thongDiep(loi.getPhanLoai()));
                String maTheoDoi = ChiTietLoaiTrinhBay.maTheoDoi(loi.getLoi());
                noiDung =
                        maTheoDoi == null
                                ? chung
                                : chung
                                        + "\n"
                                        + ctx.getString(R.string.trang_thai_ma_theo_doi, maTheoDoi);
                break;
        }
        banner.hienThi(tong, tieuDe, noiDung, null);
        banner.datHanhDong(null, null);
    }
}
