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
 * Bảo vệ cấu trúc của SCR-SV-11 (D15-L) bằng cách đọc tài nguyên và mã nguồn (JVM). Không chứng
 * minh hình thức thật, bố cục theo cỡ màn hình, TalkBack, vùng chạm 48 dp: cần thiết bị (FC 9.4),
 * chưa chạy.
 */
public class ManHinhBienBanD15Test {

    private static final String JAVA = "src/main/java/com/nhom13/quanlymuontra";
    private static final String MA = JAVA + "/ui/bienban";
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
    public void FA53_NavGraph_DiemDenMoiVaHanhDongMoSCRSV10KhongXoaNganXep() {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        Element dd = diemDen(doc, "bienBanPhiPhatFragment");

        assertEquals(
                "com.nhom13.quanlymuontra.ui.bienban.BienBanPhiPhatFragment",
                dd.getAttribute("android:name"));
        assertEquals("@string/bien_ban_ds_tieu_de", dd.getAttribute("android:label"));
        assertEquals("@layout/fragment_bien_ban_phi_phat", dd.getAttribute("tools:layout"));
        Map<String, String> kyVong = new HashMap<>();
        kyVong.put(
                "action_bienBanPhiPhatFragment_to_chiTietPhieuMuonFragment",
                "chiTietPhieuMuonFragment");
        assertEquals(kyVong, hanhDong(doc, dd));
        int soThamSo = 0;
        for (Element e : cacPhanTu(doc, "argument")) {
            if (e.getParentNode() == dd) {
                soThamSo++;
            }
        }
        assertEquals(0, soThamSo);
    }

    @Test
    public void UI511_Layout_DanhSachCoKeoLamMoiVaDauDanhSach() {
        String xml = TaiNguyen.docChu(RES + "/layout/fragment_bien_ban_phi_phat.xml");
        String dau = TaiNguyen.docChu(RES + "/layout/view_bien_ban_dau.xml");
        String the = TaiNguyen.docChu(RES + "/layout/item_bien_ban.xml");

        coTatCa(xml, "SwipeRefreshLayout", "@+id/srl_lam_moi", "@+id/rv_bien_ban");
        coTatCa(dau, "@+id/lv_tai", "@+id/ev_loi", "@+id/ev_rong");
        coTatCa(
                the,
                "Widget.Ds.ListRow",
                "@+id/tv_ma_bien_ban",
                "StatusBadgeView",
                "@+id/sb_trang_thai",
                "@+id/tlv_ma_phieu",
                "Widget.Ds.Link",
                "@+id/tv_lap",
                "@+id/tv_da_nop",
                "@+id/tv_nhac_nop",
                "@string/pm_bien_ban_nhac_nop",
                "@+id/btn_khoan",
                "Widget.Ds.Button.Tertiary",
                "@+id/ll_khoan");
        // Không có thanh toán trực tuyến và không có hành động ghi (BR-02, BR-65).
        for (String x : new String[] {xml, dau, the}) {
            String thuong = x.toLowerCase();
            assertFalse(thuong.contains("thanh_toan"));
            assertFalse(thuong.contains("btn_nop"));
            assertFalse(thuong.contains("btn_tao"));
        }
    }

    @Test
    public void UI511_ChuoiTheoTaiLieuVaDemo() {
        String chu = TaiNguyen.docChu(RES + "/values/strings.xml");

        for (String khoa :
                new String[] {
                    "bien_ban_ds_tieu_de",
                    "bien_ban_rong",
                    "bien_ban_phieu_muon",
                    "bien_ban_lap",
                    "bien_ban_xem_khoan",
                    "bien_ban_an_khoan"
                }) {
            assertTrue(khoa, chu.contains("name=\"" + khoa + "\""));
        }
        coTatCa(
                chu,
                ">Biên bản và phí phạt<",
                ">Bạn chưa có biên bản vi phạm nào<",
                ">Xem các khoản<",
                ">Ẩn các khoản<");
    }

    @Test
    public void FC62_FragmentKhongGoiApiVaDungDuongDiVongDoi() {
        String ma = TaiNguyen.docChu(MA + "/BienBanPhiPhatFragment.java");

        assertFalse(ma.contains("retrofit2"));
        assertFalse(ma.contains("Repository"));
        coTatCa(
                ma,
                "getViewLifecycleOwner()",
                "danhDauCanTaiLai()",
                "isChangingConfigurations()",
                "R.id.bienBanPhiPhatFragment",
                "BienBanPhiPhatFragmentDirections");
    }

    @Test
    public void FC62_ViewModelKhongImportLopGiaoDienHayDieuHuongVaChiHuyTruyVanDoc() {
        for (String tep : new String[] {"BienBanPhiPhatViewModel.java"}) {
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
    public void FA07_MaMoiD15_KhongTuTinhPhiSoNgayTreHayTrangThai() {
        for (File tep : TaiNguyen.cacTepDuoi(MA, ".java")) {
            String noiDung = TaiNguyen.docChu(tep);
            for (String cam :
                    new String[] {
                        "getPhiTreMoiNgay",
                        "Duration",
                        "ChronoUnit",
                        "Instant.now",
                        "OffsetDateTime.now",
                        "getSoTien() *"
                    }) {
                assertFalse(tep.getName() + " dùng " + cam, noiDung.contains(cam));
            }
        }
    }

    @Test
    public void FC66_MaMoiD15_KhongSnackbarToastLogDetailHayTuSapXep() {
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
}
