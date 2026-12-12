package com.nhom13.quanlymuontra;

import static com.nhom13.quanlymuontra.HoTroXml.cacPhanTu;
import static com.nhom13.quanlymuontra.HoTroXml.maId;
import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

import java.util.HashMap;
import java.util.Map;
import org.junit.Test;
import org.w3c.dom.Document;
import org.w3c.dom.Element;

/**
 * Bảo vệ cấu trúc của SCR-SV-12 (D15-L) bằng cách đọc tài nguyên và mã nguồn (JVM). Không chứng
 * minh hình thức thật, bố cục theo cỡ màn hình, TalkBack, vùng chạm 48 dp: cần thiết bị (FC 9.4),
 * chưa chạy.
 */
public class ManHinhViPhamD15Test {

    private static final String JAVA = "src/main/java/com/nhom13/quanlymuontra";
    private static final String MA = JAVA + "/ui/bienban";
    private static final String RES = "src/main/res";

    private static void coTatCa(String noiDung, String... chuoi) {
        for (String c : chuoi) {
            assertTrue("Thiếu: " + c, noiDung.contains(c));
        }
    }

    @Test
    public void FA53_NavGraph_DiemDenMoiVaHanhDongMoSCRSV11KhongXoaNganXep() {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        Element dd = null;
        for (Element e : cacPhanTu(doc, "fragment")) {
            if (maId(e.getAttribute("android:id")).equals("danhSachViPhamFragment")) {
                dd = e;
            }
        }
        assertTrue("Không có danhSachViPhamFragment", dd != null);

        assertEquals(
                "com.nhom13.quanlymuontra.ui.bienban.DanhSachViPhamFragment",
                dd.getAttribute("android:name"));
        assertEquals("@string/vi_pham_ds_tieu_de", dd.getAttribute("android:label"));
        assertEquals("@layout/fragment_danh_sach_vi_pham", dd.getAttribute("tools:layout"));
        Map<String, String> hanhDong = new HashMap<>();
        for (Element e : cacPhanTu(doc, "action")) {
            if (e.getParentNode() == dd) {
                hanhDong.put(
                        maId(e.getAttribute("android:id")),
                        maId(e.getAttribute("app:destination")));
                assertEquals("", e.getAttribute("app:popUpTo"));
            }
        }
        Map<String, String> kyVong = new HashMap<>();
        kyVong.put(
                "action_danhSachViPhamFragment_to_bienBanPhiPhatFragment",
                "bienBanPhiPhatFragment");
        assertEquals(kyVong, hanhDong);
    }

    @Test
    public void UI512_Layout_DanhSachCoKeoLamMoiVaDauDanhSach() {
        String xml = TaiNguyen.docChu(RES + "/layout/fragment_danh_sach_vi_pham.xml");
        String dau = TaiNguyen.docChu(RES + "/layout/view_vi_pham_dau.xml");
        String dong = TaiNguyen.docChu(RES + "/layout/item_vi_pham.xml");

        coTatCa(xml, "SwipeRefreshLayout", "@+id/srl_lam_moi", "@+id/rv_vi_pham");
        coTatCa(dau, "@+id/lv_tai", "@+id/ev_loi", "@+id/ev_rong");
        coTatCa(
                dong,
                "Widget.Ds.ListRow",
                "StatusBadgeView",
                "@+id/sb_loai",
                "@+id/tv_thoi_diem",
                "@+id/tv_hoc_ky",
                "@+id/tlv_ma_bien_ban",
                "Widget.Ds.Link",
                "@+id/tv_khong_co_bien_ban",
                "@string/vi_pham_khong_co_bien_ban",
                "@+id/tv_tham_chieu");
        for (String x : new String[] {xml, dau, dong}) {
            assertFalse(x.toLowerCase().contains("btn_"));
        }
    }

    @Test
    public void UI512_ChuoiTheoTaiLieuVaWireframes() {
        String chu = TaiNguyen.docChu(RES + "/values/strings.xml");

        for (String khoa :
                new String[] {
                    "vi_pham_ds_tieu_de",
                    "vi_pham_rong",
                    "vi_pham_hoc_ky",
                    "vi_pham_khong_co_bien_ban",
                    "vi_pham_tham_chieu"
                }) {
            assertTrue(khoa, chu.contains("name=\"" + khoa + "\""));
        }
        coTatCa(
                chu,
                ">Vi phạm<",
                ">Bạn chưa có vi phạm nào<",
                ">Không có biên bản<",
                ">Học kỳ: %1$s<");
    }

    @Test
    public void FC62_ViewModelKhongImportLopGiaoDienHayDieuHuongVaChiHuyTruyVanDoc() {
        String ma = TaiNguyen.docChu(MA + "/DanhSachViPhamViewModel.java");

        for (String cam :
                new String[] {
                    "android.content",
                    "android.view",
                    "android.widget",
                    "androidx.fragment",
                    "androidx.navigation"
                }) {
            assertFalse("import " + cam, ma.contains("import " + cam));
        }
        assertTrue(ma.contains("onCleared()"));
        assertTrue(ma.contains("callDangChay.cancel()"));
    }

    @Test
    public void FC62_FragmentKhongGoiApiVaDungDuongDiVongDoi() {
        String ma = TaiNguyen.docChu(MA + "/DanhSachViPhamFragment.java");

        assertFalse(ma.contains("retrofit2"));
        assertFalse(ma.contains("Repository"));
        coTatCa(
                ma,
                "getViewLifecycleOwner()",
                "danhDauCanTaiLai()",
                "isChangingConfigurations()",
                "R.id.danhSachViPhamFragment",
                "DanhSachViPhamFragmentDirections");
    }
}
