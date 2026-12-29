package com.nhom13.quanlymuontra.ui.dangkycho;

import static org.junit.Assert.assertEquals;

import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.ui.dangkycho.TrinhBayLoiDangKyCho.PhanLoai;
import org.junit.Test;

/** Phân loại lỗi đăng ký chờ (UI-Screens 5.3, 5.8; FA 3.4, 3.11). */
public class TrinhBayLoiDangKyChoTest {

    private static ApiError http(int status, String maLoi) {
        return ApiError.http(status, maLoi, null, null, null);
    }

    @Test
    public void UI53_Gui_MaLoaiNghiepVuDuocPhanLoaiDung() {
        assertEquals(
                PhanLoai.CON_HANG,
                TrinhBayLoiDangKyCho.phanLoaiGui(http(422, "CON_HANG_KHONG_DANG_KY_CHO")));
        assertEquals(
                PhanLoai.DA_DANG_KY_CHO,
                TrinhBayLoiDangKyCho.phanLoaiGui(http(409, "DA_DANG_KY_CHO")));
        assertEquals(PhanLoai.DA_DANG_KY_CHO, TrinhBayLoiDangKyCho.phanLoaiGui(http(409, null)));
        assertEquals(
                PhanLoai.BI_KHOA_QUYEN_MUON,
                TrinhBayLoiDangKyCho.phanLoaiGui(http(422, "SV_BI_KHOA_QUYEN_MUON")));
        assertEquals(
                PhanLoai.QUA_NHIEU_YEU_CAU,
                TrinhBayLoiDangKyCho.phanLoaiGui(http(429, "QUA_NHIEU_YEU_CAU")));
        assertEquals(PhanLoai.QUA_NHIEU_YEU_CAU, TrinhBayLoiDangKyCho.phanLoaiGui(http(429, null)));
    }

    @Test
    public void FA34_Gui_MaLoaiLaHoacKhongCoMa_LaLoiHeThong() {
        assertEquals(PhanLoai.HE_THONG, TrinhBayLoiDangKyCho.phanLoaiGui(http(422, "MA_LA")));
        assertEquals(
                PhanLoai.HE_THONG,
                TrinhBayLoiDangKyCho.phanLoaiGui(http(409, "XUNG_DOT_CAP_NHAT")));
        assertEquals(PhanLoai.HE_THONG, TrinhBayLoiDangKyCho.phanLoaiGui(http(500, null)));
        assertEquals(PhanLoai.HE_THONG, TrinhBayLoiDangKyCho.phanLoaiGui(http(400, null)));
    }

    @Test
    public void FA311_Gui_MangQuaThoiGianVaHuy_LaChuaXacDinh() {
        assertEquals(PhanLoai.CHUA_XAC_DINH, TrinhBayLoiDangKyCho.phanLoaiGui(ApiError.mang()));
        assertEquals(
                PhanLoai.CHUA_XAC_DINH, TrinhBayLoiDangKyCho.phanLoaiGui(ApiError.quaThoiGian()));
        assertEquals(PhanLoai.CHUA_XAC_DINH, TrinhBayLoiDangKyCho.phanLoaiGui(ApiError.huy()));
    }

    @Test
    public void UI58_Roi_409Va404_LaDaThayDoi() {
        assertEquals(
                PhanLoai.DA_THAY_DOI,
                TrinhBayLoiDangKyCho.phanLoaiRoi(http(409, "TRANG_THAI_KHONG_HOP_LE")));
        assertEquals(
                PhanLoai.DA_THAY_DOI,
                TrinhBayLoiDangKyCho.phanLoaiRoi(http(409, "XUNG_DOT_CAP_NHAT")));
        assertEquals(
                PhanLoai.DA_THAY_DOI,
                TrinhBayLoiDangKyCho.phanLoaiRoi(http(404, "KHONG_TIM_THAY")));
        assertEquals(PhanLoai.DA_THAY_DOI, TrinhBayLoiDangKyCho.phanLoaiRoi(http(409, null)));
        assertEquals(PhanLoai.DA_THAY_DOI, TrinhBayLoiDangKyCho.phanLoaiRoi(http(404, null)));
    }

    @Test
    public void UI58_Roi_LoiKhac_LaQuaNhieuHoacHeThongHoacChuaXacDinh() {
        assertEquals(PhanLoai.QUA_NHIEU_YEU_CAU, TrinhBayLoiDangKyCho.phanLoaiRoi(http(429, null)));
        assertEquals(
                PhanLoai.HE_THONG, TrinhBayLoiDangKyCho.phanLoaiRoi(http(403, "KHONG_DU_QUYEN")));
        assertEquals(PhanLoai.HE_THONG, TrinhBayLoiDangKyCho.phanLoaiRoi(http(500, null)));
        assertEquals(PhanLoai.CHUA_XAC_DINH, TrinhBayLoiDangKyCho.phanLoaiRoi(ApiError.mang()));
        assertEquals(PhanLoai.CHUA_XAC_DINH, TrinhBayLoiDangKyCho.phanLoaiRoi(ApiError.huy()));
    }

    @Test
    public void UI53_ThongDiep_MoiNhomCoChuoiRieng() {
        assertEquals(
                R.string.dang_ky_cho_con_hang_noi_dung,
                TrinhBayLoiDangKyCho.thongDiep(PhanLoai.CON_HANG));
        assertEquals(
                R.string.dang_ky_cho_da_dang_ky,
                TrinhBayLoiDangKyCho.thongDiep(PhanLoai.DA_DANG_KY_CHO));
        assertEquals(
                R.string.gui_bi_khoa, TrinhBayLoiDangKyCho.thongDiep(PhanLoai.BI_KHOA_QUYEN_MUON));
        assertEquals(
                R.string.dang_ky_cho_da_thay_doi_noi_dung,
                TrinhBayLoiDangKyCho.thongDiep(PhanLoai.DA_THAY_DOI));
        assertEquals(
                R.string.qua_nhieu_yeu_cau,
                TrinhBayLoiDangKyCho.thongDiep(PhanLoai.QUA_NHIEU_YEU_CAU));
        assertEquals(
                R.string.dang_ky_cho_chua_xac_dinh_gui,
                TrinhBayLoiDangKyCho.thongDiep(PhanLoai.CHUA_XAC_DINH));
        assertEquals(R.string.loi_he_thong, TrinhBayLoiDangKyCho.thongDiep(PhanLoai.HE_THONG));
    }
}
