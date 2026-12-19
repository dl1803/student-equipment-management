package com.nhom13.quanlymuontra;

import static com.nhom13.quanlymuontra.HoTroXml.cacPhanTu;
import static com.nhom13.quanlymuontra.HoTroXml.maId;
import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

import java.io.File;
import java.util.HashMap;
import java.util.Map;
import org.junit.Test;
import org.w3c.dom.Document;
import org.w3c.dom.Element;

/**
 * Bảo vệ cấu trúc SCR-SV-08, DLG-SV-01 và chỗ nối đăng ký chờ ở SCR-SV-03, SCR-SV-04, Trang chủ
 * bằng cách đọc tài nguyên và mã nguồn (JVM). Hình thức thật, bố cục ở 320/360/412 dp, cỡ chữ 1,3
 * lần, vùng chạm 48 dp, TalkBack, nhịp đếm thật, hộp thoại thật và điều hướng thật cần thiết bị
 * hoặc emulator: chưa chạy.
 */
public class ManHinhDangKyChoD13Test {

    private static final String RES = "src/main/res";
    private static final String JAVA = "src/main/java/com/nhom13/quanlymuontra";
    private static final String MA = JAVA + "/ui/dangkycho";

    private static void coTatCa(String noiDung, String... mau) {
        for (String m : mau) {
            assertTrue(m, noiDung.contains(m));
        }
    }

    private static Element diemDen(Document doc, String ma) {
        for (Element e : cacPhanTu(doc, "fragment")) {
            if (ma.equals(maId(e.getAttribute("android:id")))) {
                return e;
            }
        }
        throw new AssertionError("Không có điểm đến " + ma);
    }

    private static Map<String, String> hanhDong(Document doc, Element diemDen) {
        Map<String, String> kq = new HashMap<>();
        for (Element e : cacPhanTu(doc, "action")) {
            if (e.getParentNode() == diemDen) {
                kq.put(maId(e.getAttribute("android:id")), maId(e.getAttribute("app:destination")));
                assertEquals("", e.getAttribute("app:popUpTo"));
            }
        }
        return kq;
    }

    @Test
    public void FA53_SCRSV08_DiemDenCoNhanThamSoCoVaHanhDongMoChong() {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        Element dd = diemDen(doc, "danhSachDangKyChoFragment");

        assertEquals(
                "com.nhom13.quanlymuontra.ui.dangkycho.DanhSachDangKyChoFragment",
                dd.getAttribute("android:name"));
        assertEquals("@string/dang_ky_cho_ds_tieu_de", dd.getAttribute("android:label"));
        assertEquals("@layout/fragment_danh_sach_dang_ky_cho", dd.getAttribute("tools:layout"));
        Element thamSo = null;
        int soThamSo = 0;
        for (Element e : cacPhanTu(doc, "argument")) {
            if (e.getParentNode() == dd) {
                thamSo = e;
                soThamSo++;
            }
        }
        assertEquals(1, soThamSo);
        assertEquals("chuaXacDinhKetQua", thamSo.getAttribute("android:name"));
        assertEquals("boolean", thamSo.getAttribute("app:argType"));
        assertEquals("false", thamSo.getAttribute("android:defaultValue"));
        Map<String, String> kyVong = new HashMap<>();
        kyVong.put(
                "action_danhSachDangKyChoFragment_to_traCuuThietBiFragment",
                "traCuuThietBiFragment");
        // D14-L: dòng Đã nhận mở SCR-SV-09.
        kyVong.put(
                "action_danhSachDangKyChoFragment_to_lichSuMuonTraFragment",
                "lichSuMuonTraFragment");
        // D15-L: dòng Hết hạn mở SCR-SV-12.
        kyVong.put(
                "action_danhSachDangKyChoFragment_to_danhSachViPhamFragment",
                "danhSachViPhamFragment");
        assertEquals(kyVong, hanhDong(doc, dd));
    }

    @Test
    public void FA53_BaNoiMoSCRSV08_TrangChuChiTietLoaiVaSoanPhieu() {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        String[][] noi = {
            {"trangChuFragment", "action_trangChuFragment_to_danhSachDangKyChoFragment"},
            {
                "chiTietLoaiThietBiFragment",
                "action_chiTietLoaiThietBiFragment_to_danhSachDangKyChoFragment"
            },
            {
                "soanPhieuYeuCauFragment",
                "action_soanPhieuYeuCauFragment_to_danhSachDangKyChoFragment"
            }
        };
        for (String[] n : noi) {
            Map<String, String> hd = hanhDong(doc, diemDen(doc, n[0]));
            assertEquals(n[1], "danhSachDangKyChoFragment", hd.get(n[1]));
        }
    }

    @Test
    public void UI58_Layout_DauDanhSachVaItemCoDuThanhPhan() {
        coTatCa(
                TaiNguyen.docChu(RES + "/layout/view_dang_ky_cho_dau.xml"),
                "@+id/banner_chua_xac_dinh",
                "@+id/banner_thong_bao",
                "@+id/lv_tai",
                "@+id/ev_loi",
                "@+id/ev_rong");
        coTatCa(
                TaiNguyen.docChu(RES + "/layout/fragment_danh_sach_dang_ky_cho.xml"),
                "SwipeRefreshLayout",
                "@+id/srl_lam_moi",
                "@+id/rv_dang_ky_cho");
        String item = TaiNguyen.docChu(RES + "/layout/item_dang_ky_cho.xml");
        coTatCa(
                item,
                "@+id/tv_loai_phong",
                "@+id/sb_trang_thai",
                "@+id/tv_thoi_diem_dang_ky",
                "@+id/ll_hang_cuoi",
                "@+id/tv_so_thu_tu",
                "@+id/tv_san_sang",
                "common.widget.CountdownView",
                "@+id/cdv_dem_nguoc",
                "@+id/tv_nhac_quay",
                "@+id/tv_ghi_chu",
                "@+id/tlv_lien_ket",
                "@style/Widget.Ds.Link",
                "@+id/btn_hanh_dong",
                "Widget.Ds.Button.Tertiary");
        assertFalse(item.contains("android:onClick"));
    }

    @Test
    public void UI58_Fragment_ChiHienThiVaDungNhipMotGiayDungDungVongDoi() {
        String ma = TaiNguyen.docChu(MA + "/DanhSachDangKyChoFragment.java");

        coTatCa(
                ma,
                "DanhSachDangKyChoFragmentArgs.fromBundle",
                "XacNhanDialogFragment.tao",
                "viewModel.veKhong()",
                "viewModel.huyChuoiTaiLai()",
                "viewModel.danhDauCanTaiLai()",
                "isChangingConfigurations()",
                "removeCallbacks(viecNhip)",
                "viewModel::yeuCauRoi",
                "viewModel.xacNhanRoi()");
        for (String cam :
                new String[] {
                    "retrofit2",
                    "Repository",
                    "svRoiDangKyCho",
                    "svDsDangKyCho",
                    "Snackbar",
                    "Toast",
                    "Log."
                }) {
            assertFalse(cam, ma.contains(cam));
        }
    }

    @Test
    public void FC62_ViewModelVaGuiDangKyCho_KhongImportLopGiaoDienHayDieuHuong() {
        for (String tep : new String[] {"DanhSachDangKyChoViewModel.java", "GuiDangKyCho.java"}) {
            String ma = TaiNguyen.docChu(MA + "/" + tep);
            for (String cam :
                    new String[] {
                        "android.content",
                        "android.view",
                        "android.widget",
                        "androidx.fragment",
                        "androidx.navigation"
                    }) {
                assertFalse(tep + " import " + cam, ma.contains("import " + cam));
            }
        }
        assertTrue(
                TaiNguyen.docChu(MA + "/DanhSachDangKyChoViewModel.java").contains("onCleared()"));
    }

    @Test
    public void FA311_CuocGoiGhiKhongBiHuyKhiOnCleared() {
        String vm = TaiNguyen.docChu(MA + "/DanhSachDangKyChoViewModel.java");
        String gui = TaiNguyen.docChu(MA + "/GuiDangKyCho.java");

        // Chỉ truy vấn đọc (callDangChay) bị hủy: một chỗ hủy duy nhất; cuộc gọi rời và đăng ký chờ
        // không bị hủy.
        assertEquals(1, vm.split("\\.cancel\\(\\)", -1).length - 1);
        assertTrue(vm.contains("callDangChay.cancel()"));
        assertFalse(gui.contains(".cancel()"));
    }

    @Test
    public void UI58_Adapter_LienKetDaNhanNoiSCRSV09VaHetHanNoiSCRSV12() {
        // Gộp khoảng trắng: định dạng mã có thể ngắt dòng giữa một biểu thức.
        String ma = TaiNguyen.docChu(MA + "/DanhSachDangKyChoAdapter.java").replaceAll("\\s+", " ");

        coTatCa(
                ma,
                "DangKyChoTrinhBay.ghiChu",
                "DangKyChoTrinhBay.nhanLienKet",
                "khoi == Khoi.DA_NHAN ? khiXemLichSu",
                "khoi == Khoi.HET_HAN ? khiXemViPham : null",
                "boolean noiDuoc = dich != null;",
                "tlvLienKet.setEnabled(noiDuoc)",
                "tlvLienKet.setClickable(noiDuoc)",
                "dich.run()",
                "DangKyChoTrinhBay.coNutHanhDong",
                "cdvDemNguoc.datHan",
                "capNhatDemNguoc");
        assertFalse(ma.contains("Handler"));
    }

    @Test
    public void FA53_TrangChuNoiLoiVaoDangKyCho() {
        String ma = TaiNguyen.docChu(JAVA + "/ui/trangchu/TrangChuFragment.java");

        coTatCa(
                ma,
                "LoiVaoTrangChu.DANG_KY_CHO",
                "case DANG_KY_CHO:",
                "actionTrangChuFragmentToDanhSachDangKyChoFragment");
        assertFalse(ma.contains("Đăng ký chờ D13-L"));
    }

    @Test
    public void FC66_MaMoiD13_KhongSnackbarToastLogHayTuSapXep() {
        for (File tep : TaiNguyen.cacTepDuoi(MA, ".java")) {
            String noiDung = TaiNguyen.docChu(tep);
            for (String cam :
                    new String[] {
                        "Snackbar",
                        "Toast",
                        "System.out",
                        "Log.",
                        "getDetail(",
                        "Collections.sort",
                        ".sort(",
                        "parseColor"
                    }) {
                assertFalse(tep.getName() + " dùng " + cam, noiDung.contains(cam));
            }
        }
    }

    @Test
    public void UI_ChuoiD13_DuCacKhoaMaNguonDung() {
        String strings = TaiNguyen.docChu(RES + "/values/strings.xml");
        for (String khoa :
                new String[] {
                    "dang_ky_cho_ds_tieu_de",
                    "dang_ky_cho_rong",
                    "dang_ky_cho_tra_cuu_thiet_bi",
                    "dang_ky_cho_thoi_diem_dang_ky",
                    "dang_ky_cho_so_thu_tu",
                    "dang_ky_cho_san_sang",
                    "dang_ky_cho_nhac_quay",
                    "dang_ky_cho_da_nhan_ghi_chu",
                    "dang_ky_cho_da_huy_ghi_chu",
                    "dang_ky_cho_het_han_ghi_chu",
                    "dang_ky_cho_xem_vi_pham",
                    "dang_ky_cho_roi_danh_sach",
                    "dang_ky_cho_tu_choi_nhan",
                    "dang_ky_cho_xn_roi_tieu_de",
                    "dang_ky_cho_xn_roi_he_qua",
                    "dang_ky_cho_xn_tu_choi_tieu_de",
                    "dang_ky_cho_xn_tu_choi_he_qua",
                    "dang_ky_cho_xn_tom_tat_so_thu_tu",
                    "dang_ky_cho_da_thay_doi_tieu_de",
                    "dang_ky_cho_da_thay_doi_noi_dung",
                    "dang_ky_cho_chua_xac_dinh_gui",
                    "dang_ky_cho_chua_xac_dinh_roi",
                    "dang_ky_cho_loi_tieu_de",
                    "dang_ky_cho_con_hang_tieu_de",
                    "dang_ky_cho_con_hang_noi_dung",
                    "dang_ky_cho_dlg_tieu_de",
                    "dang_ky_cho_dlg_thong_tin",
                    "dang_ky_cho_dlg_giai_thich",
                    "dang_ky_cho_dlg_xem_ds"
                }) {
            assertTrue(khoa, strings.contains("name=\"" + khoa + "\""));
        }
    }
}
