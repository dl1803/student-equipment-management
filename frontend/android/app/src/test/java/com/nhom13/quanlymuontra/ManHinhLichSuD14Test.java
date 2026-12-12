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
 * Bảo vệ cấu trúc của SCR-SV-09 và SCR-SV-10 (D14-L) bằng cách đọc tài nguyên và mã nguồn (JVM).
 * Không chứng minh hình thức thật, bố cục theo cỡ màn hình, ảnh thật tải bằng Glide, nút Back,
 * TalkBack: cần thiết bị (FC 9.4), chưa chạy.
 */
public class ManHinhLichSuD14Test {

    private static final String JAVA = "src/main/java/com/nhom13/quanlymuontra";
    private static final String MA = JAVA + "/ui/lichsu";
    private static final String RES = "src/main/res";

    private static void coTatCa(String noiDung, String... chuoi) {
        for (String c : chuoi) {
            assertTrue("Thiếu: " + c, noiDung.contains(c));
        }
    }

    private static Element diemDen(Document doc, String ma) {
        for (Element e : cacPhanTu(doc, "fragment")) {
            if (maId(e.getAttribute("android:id")).equals(ma)) {
                return e;
            }
        }
        throw new AssertionError("Không có điểm đến " + ma);
    }

    private static Map<String, String> hanhDong(Document doc, Element dd) {
        Map<String, String> ketQua = new HashMap<>();
        for (Element e : cacPhanTu(doc, "action")) {
            if (e.getParentNode() == dd) {
                ketQua.put(
                        maId(e.getAttribute("android:id")),
                        maId(e.getAttribute("app:destination")));
                assertEquals("", e.getAttribute("app:popUpTo"));
            }
        }
        return ketQua;
    }

    @Test
    public void FA53_NavGraph_HaiDiemDenMoiVaHanhDongMoChongKhongXoaNganXep() {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        Element ds = diemDen(doc, "lichSuMuonTraFragment");
        Element ct = diemDen(doc, "chiTietPhieuMuonFragment");

        assertEquals(
                "com.nhom13.quanlymuontra.ui.lichsu.LichSuMuonTraFragment",
                ds.getAttribute("android:name"));
        assertEquals("@string/lich_su_tieu_de", ds.getAttribute("android:label"));
        assertEquals(
                "com.nhom13.quanlymuontra.ui.lichsu.ChiTietPhieuMuonFragment",
                ct.getAttribute("android:name"));
        assertEquals("@string/chi_tiet_phieu_muon_tieu_de", ct.getAttribute("android:label"));
        Map<String, String> kyVongDs = new HashMap<>();
        kyVongDs.put(
                "action_lichSuMuonTraFragment_to_chiTietPhieuMuonFragment",
                "chiTietPhieuMuonFragment");
        assertEquals(kyVongDs, hanhDong(doc, ds));
        Map<String, String> kyVongCt = new HashMap<>();
        kyVongCt.put(
                "action_chiTietPhieuMuonFragment_to_lichSuMuonTraFragment",
                "lichSuMuonTraFragment");
        assertEquals(kyVongCt, hanhDong(doc, ct));
    }

    @Test
    public void FA53_ChiTiet_MotThamSoMaPhieuChuoiBatBuoc() {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        Element ct = diemDen(doc, "chiTietPhieuMuonFragment");
        int dem = 0;
        for (Element e : cacPhanTu(doc, "argument")) {
            if (e.getParentNode() == ct) {
                dem++;
                assertEquals("maPhieu", e.getAttribute("android:name"));
                assertEquals("string", e.getAttribute("app:argType"));
                assertEquals("", e.getAttribute("android:defaultValue"));
            }
        }
        assertEquals(1, dem);
    }

    @Test
    public void UI59_Layout_DanhSachCoKeoLamMoiVaDauDanhSach() {
        String xml = TaiNguyen.docChu(RES + "/layout/fragment_lich_su_muon_tra.xml");
        String dau = TaiNguyen.docChu(RES + "/layout/view_lich_su_dau.xml");
        String dong = TaiNguyen.docChu(RES + "/layout/item_phieu_muon.xml");

        coTatCa(xml, "SwipeRefreshLayout", "@+id/srl_lam_moi", "@+id/rv_phieu_muon");
        coTatCa(dau, "@+id/lv_tai", "@+id/ev_loi", "@+id/ev_rong");
        coTatCa(
                dong,
                "Widget.Ds.ListRow",
                "@+id/tv_ma_phieu",
                "StatusBadgeView",
                "@+id/sb_trang_thai",
                "@+id/tv_ngay_muon",
                "@+id/tv_hen_tra_so_thiet_bi");
        for (String x : new String[] {xml, dau, dong}) {
            assertFalse(x.contains("btn_tao"));
            assertFalse(x.toLowerCase().contains("gia_han"));
        }
    }

    @Test
    public void UI510_Layout_ChiTietDuKhoiVaKhongCoHanhDongGhi() {
        String xml = TaiNguyen.docChu(RES + "/layout/fragment_chi_tiet_phieu_muon.xml");
        String tb = TaiNguyen.docChu(RES + "/layout/item_chi_tiet_phieu_muon_thiet_bi.xml");
        String bb = TaiNguyen.docChu(RES + "/layout/item_chi_tiet_phieu_muon_bien_ban.xml");

        coTatCa(
                xml,
                "@+id/banner_khong_du_quyen",
                "@+id/banner_khong_tim_thay",
                "@+id/kvl_thong_tin",
                "@+id/ll_thiet_bi",
                "@+id/ll_bien_ban");
        coTatCa(
                tb,
                "@+id/agv_anh_giao",
                "@+id/agv_anh_tra",
                "@+id/sb_ket_qua",
                "@+id/tv_ket_qua_chua_tra",
                "@+id/tv_tra_thuc_te");
        // Lúc giao đứng trước lúc trả trong thẻ thiết bị (Wireframes SCR-SV-10).
        assertTrue(tb.indexOf("@+id/agv_anh_giao") < tb.indexOf("@+id/agv_anh_tra"));
        coTatCa(bb, "@+id/ll_khoan", "@+id/tv_nhac_nop", "@+id/tv_da_nop", "@+id/tv_tong_tien");
        for (String x : new String[] {xml, tb, bb}) {
            String thuong = x.toLowerCase();
            assertFalse(thuong.contains("<button"));
            assertFalse(thuong.contains("materialbutton"));
            assertFalse(thuong.contains("btn_"));
        }
        // Số lần gia hạn chỉ là dòng thông tin ở Fragment, không có điều khiển Gia hạn.
        assertFalse(TaiNguyen.docChu(MA + "/ChiTietPhieuMuonFragment.java").contains("btnGiaHan"));
        assertFalse(TaiNguyen.docChu(RES + "/values/strings.xml").contains("hanh_dong_gia_han"));
    }

    @Test
    public void UI510_ChuoiTheoTaiLieuVaQuyTacHienThi() {
        String chu = TaiNguyen.docChu(RES + "/values/strings.xml");

        for (String khoa :
                new String[] {
                    "lich_su_tieu_de",
                    "lich_su_rong",
                    "lich_su_muon",
                    "lich_su_hen_tra_so_thiet_bi",
                    "chi_tiet_phieu_muon_tieu_de",
                    "pm_nhan_muon",
                    "pm_nhan_hen_tra",
                    "pm_nhan_so_lan_gia_han",
                    "pm_nhan_luc_giao",
                    "pm_nhan_ket_qua",
                    "pm_nhan_luc_tra",
                    "pm_tra_thuc_te",
                    "pm_chua_tra",
                    "pm_bien_ban_tieu_de",
                    "pm_bien_ban_nhac_nop",
                    "pm_khong_du_quyen_tieu_de"
                }) {
            assertTrue(khoa, chu.contains("name=\"" + khoa + "\""));
        }
        coTatCa(
                chu,
                ">Bạn chưa có phiếu mượn nào<",
                ">Chưa trả<",
                ">Bạn không có quyền thực hiện thao tác này<",
                ">Nộp tiền trực tiếp cho nhân viên tại quầy.<");
    }

    @Test
    public void FC62_FragmentMoi_KhongGoiApiVaDungDuongDiVongDoi() {
        String ds = TaiNguyen.docChu(MA + "/LichSuMuonTraFragment.java");
        String ct = TaiNguyen.docChu(MA + "/ChiTietPhieuMuonFragment.java");

        for (String ma : new String[] {ds, ct}) {
            assertFalse(ma.contains("retrofit2"));
            assertFalse(ma.contains("Repository"));
            coTatCa(
                    ma,
                    "getViewLifecycleOwner()",
                    "danhDauCanTaiLai()",
                    "isChangingConfigurations()");
        }
        coTatCa(ds, "R.id.lichSuMuonTraFragment", "LichSuMuonTraFragmentDirections");
        coTatCa(
                ct,
                "ChiTietPhieuMuonFragmentArgs.fromBundle",
                "datAnhRiengTu(true)",
                "datKhiAnhLoi",
                "viewModel.baoLoiAnh()",
                "ImageViewerDialogFragment.tao(url, viTri + 1, tenThietBi, true)",
                "popBackStack(R.id.lichSuMuonTraFragment, false)",
                "giaiPhong()");
    }

    @Test
    public void FC62_ViewModelKhongImportLopGiaoDienHayDieuHuongVaChiHuyTruyVanDoc() {
        for (String tep :
                new String[] {"LichSuMuonTraViewModel.java", "ChiTietPhieuMuonViewModel.java"}) {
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
            assertTrue(tep, ma.contains("onCleared()"));
            assertTrue(tep, ma.contains("callDangChay.cancel()"));
        }
    }

    @Test
    public void FA57_AnhTinhTrangKhongLuuUrlVaKhongGhiDia() {
        for (File tep : TaiNguyen.cacTepDuoi(MA, ".java")) {
            String noiDung = TaiNguyen.docChu(tep);
            for (String cam :
                    new String[] {
                        "SharedPreferences",
                        "FileOutputStream",
                        "openFileOutput",
                        "putString(",
                        "getCacheDir"
                    }) {
                assertFalse(tep.getName() + " dùng " + cam, noiDung.contains(cam));
            }
        }
        // ViewModel không đọc hay giữ URL ảnh: chỉ giữ đối tượng PhieuMuonSV trong bộ nhớ.
        assertFalse(TaiNguyen.docChu(MA + "/ChiTietPhieuMuonViewModel.java").contains("getUrl"));
    }

    @Test
    public void FC66_MaMoiD14_KhongSnackbarToastLogDetailHayTuSapXep() {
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
    public void FA07_MaMoiD14_KhongTuTinhPhiSoNgayTreHayTrangThai() {
        String ct = TaiNguyen.docChu(MA + "/ChiTietPhieuMuonFragment.java");
        String tb = TaiNguyen.docChu(MA + "/ChiTietPhieuMuonTrinhBay.java");

        for (String ma : new String[] {ct, tb}) {
            assertFalse(ma.contains("getPhiTreMoiNgay"));
            assertFalse(ma.contains("Duration"));
            assertFalse(ma.contains("ChronoUnit"));
            assertFalse(ma.contains("Instant.now"));
            assertFalse(ma.contains("OffsetDateTime.now"));
        }
    }

    @Test
    public void FA53_BaNoiMoSCRSV09_TrangChuChiTietPhieuYeuCauVaDangKyCho() {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        String[][] noi = {
            {"trangChuFragment", "action_trangChuFragment_to_lichSuMuonTraFragment"},
            {
                "chiTietPhieuYeuCauFragment",
                "action_chiTietPhieuYeuCauFragment_to_lichSuMuonTraFragment"
            },
            {
                "danhSachDangKyChoFragment",
                "action_danhSachDangKyChoFragment_to_lichSuMuonTraFragment"
            }
        };
        for (String[] n : noi) {
            Map<String, String> hd = hanhDong(doc, diemDen(doc, n[0]));
            assertEquals(n[1], "lichSuMuonTraFragment", hd.get(n[1]));
        }
    }

    @Test
    public void FA53_TrangChuNoiLoiVaoLichSu() {
        String ma = TaiNguyen.docChu(JAVA + "/ui/trangchu/TrangChuFragment.java");

        coTatCa(
                ma,
                "LoiVaoTrangChu.LICH_SU",
                "case LICH_SU:",
                "actionTrangChuFragmentToLichSuMuonTraFragment");
        // Biên bản và Vi phạm đã nối ở D15-L: xem NoiLoiVaoD15Test.
    }

    @Test
    public void UI59_ChiTietPhieuYeuCauNoiLienKetLichSuNhungKhongNoiXemViPham() {
        String ma = TaiNguyen.docChu(JAVA + "/ui/phieuyeucau/ChiTietPhieuYeuCauFragment.java");

        coTatCa(
                ma,
                "tlvLichSu.setOnClickListener",
                "actionChiTietPhieuYeuCauFragmentToLichSuMuonTraFragment",
                "R.id.chiTietPhieuYeuCauFragment");
        assertFalse(ma.contains("tlvLichSu.setEnabled(false)"));
    }

    @Test
    public void UI59_DangKyChoNoiDaNhanSangLichSuVaHetHanSangViPham() {
        // Gộp khoảng trắng: định dạng mã có thể ngắt dòng giữa một biểu thức.
        String ma =
                TaiNguyen.docChu(JAVA + "/ui/dangkycho/DanhSachDangKyChoAdapter.java")
                        .replaceAll("\\s+", " ");
        String fr = TaiNguyen.docChu(JAVA + "/ui/dangkycho/DanhSachDangKyChoFragment.java");

        coTatCa(ma, "khoi == Khoi.DA_NHAN ? khiXemLichSu", "dich.run()");
        coTatCa(fr, "this::moLichSu", "actionDanhSachDangKyChoFragmentToLichSuMuonTraFragment");
        // Hết hạn sang SCR-SV-12 đã nối ở D15-L: xem NoiLoiVaoD15Test.
    }
}
