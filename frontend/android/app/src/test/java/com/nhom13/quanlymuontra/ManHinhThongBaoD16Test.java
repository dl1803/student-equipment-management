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
 * Bảo vệ cấu trúc của SCR-SV-13 (D16-L) bằng cách đọc tài nguyên và mã nguồn (JVM). Không chứng
 * minh hình thức thật, bố cục theo cỡ màn hình, TalkBack, vùng chạm 48 dp, điều hướng thật trên
 * thiết bị: cần thiết bị (FC 9.4), chưa chạy.
 */
public class ManHinhThongBaoD16Test {

    private static final String JAVA = "src/main/java/com/nhom13/quanlymuontra";
    private static final String MA = JAVA + "/ui/thongbao";
    private static final String RES = "src/main/res";

    private static void coTatCa(String noiDung, String... chuoi) {
        for (String c : chuoi) {
            assertTrue("Thiếu: " + c, noiDung.contains(c));
        }
    }

    private static int dem(String noiDung, String mau) {
        int so = 0;
        for (int i = noiDung.indexOf(mau); i >= 0; i = noiDung.indexOf(mau, i + mau.length())) {
            so++;
        }
        return so;
    }

    @Test
    public void FA53_NavGraph_ThongBaoCoDungBonHanhDongMoChongKhongXoaNganXep() {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        Element dd = null;
        for (Element e : cacPhanTu(doc, "fragment")) {
            if (maId(e.getAttribute("android:id")).equals("thongBaoFragment")) {
                dd = e;
            }
        }
        assertTrue("Không có thongBaoFragment", dd != null);

        assertEquals(
                "com.nhom13.quanlymuontra.ui.thongbao.ThongBaoFragment",
                dd.getAttribute("android:name"));
        assertEquals("@string/thong_bao_tieu_de", dd.getAttribute("android:label"));
        assertEquals("@layout/fragment_thong_bao", dd.getAttribute("tools:layout"));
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
                "action_thongBaoFragment_to_danhSachPhieuYeuCauFragment",
                "danhSachPhieuYeuCauFragment");
        kyVong.put(
                "action_thongBaoFragment_to_danhSachDangKyChoFragment",
                "danhSachDangKyChoFragment");
        kyVong.put("action_thongBaoFragment_to_lichSuMuonTraFragment", "lichSuMuonTraFragment");
        kyVong.put("action_thongBaoFragment_to_bienBanPhiPhatFragment", "bienBanPhiPhatFragment");
        assertEquals(kyVong, hanhDong);
    }

    @Test
    public void UI513_Layout_DanhSachCoKeoLamMoiVaDauDanhSach() {
        String xml = TaiNguyen.docChu(RES + "/layout/fragment_thong_bao.xml");
        String dau = TaiNguyen.docChu(RES + "/layout/view_thong_bao_dau.xml");
        String dong = TaiNguyen.docChu(RES + "/layout/item_thong_bao.xml");

        coTatCa(xml, "SwipeRefreshLayout", "@+id/srl_lam_moi", "@+id/rv_thong_bao");
        coTatCa(dau, "@+id/lv_tai", "@+id/ev_loi", "@+id/ev_rong");
        coTatCa(
                dong,
                "Widget.Ds.ListRow",
                "StatusBadgeView",
                "@+id/sb_loai",
                "@+id/tv_thoi_diem",
                "@+id/img_chevron",
                "@drawable/ic_chevron_right",
                "@+id/tv_noi_dung");
        for (String x : new String[] {xml, dau, dong}) {
            assertFalse(x.toLowerCase().contains("btn_"));
            assertFalse(x.contains("BadgeDrawable"));
        }
    }

    @Test
    public void UI513_ChuoiTheoTaiLieuVaWireframes() {
        String chu = TaiNguyen.docChu(RES + "/values/strings.xml");

        assertTrue(chu.contains("name=\"thong_bao_tieu_de\""));
        assertTrue(chu.contains("name=\"thong_bao_rong\""));
        coTatCa(chu, ">Thông báo<", ">Bạn chưa có thông báo nào<");
    }

    @Test
    public void FA10_ChiDoc_KhongDanhDauDaDocXoaHuyHieuHayPush() {
        String fr = TaiNguyen.docChu(MA + "/ThongBaoFragment.java");
        String vm = TaiNguyen.docChu(MA + "/ThongBaoViewModel.java");
        String ad = TaiNguyen.docChu(MA + "/ThongBaoAdapter.java");
        String kho = TaiNguyen.docChu(JAVA + "/data/repository/ThongBaoRepository.java");
        String manifest = TaiNguyen.docChu("src/main/AndroidManifest.xml");

        for (String ma : new String[] {fr, vm, ad, kho}) {
            for (String cam :
                    new String[] {
                        "NotificationManager",
                        "firebase",
                        "Firebase",
                        "BadgeDrawable",
                        "daDoc",
                        "chuaDoc",
                        "huyHieu",
                        "doiTuongLoai",
                        "doiTuongId",
                        "getDoiTuongLoai",
                        "getDoiTuongId"
                    }) {
                assertFalse("Có " + cam, ma.contains(cam));
            }
        }
        assertFalse(manifest.contains("POST_NOTIFICATIONS"));
        assertFalse(manifest.toLowerCase().contains("firebase"));
        // Repository chỉ có đúng một truy vấn đọc, không có thao tác ghi.
        assertEquals(1, dem(kho, "public Call<"));
        coTatCa(kho, "svDsThongBao");
    }

    @Test
    public void FC62_ViewModelKhongImportLopGiaoDienHayDieuHuongVaChiHuyTruyVanDoc() {
        String ma = TaiNguyen.docChu(MA + "/ThongBaoViewModel.java");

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
        String ma = TaiNguyen.docChu(MA + "/ThongBaoFragment.java");

        assertFalse(ma.contains("retrofit2"));
        assertFalse(ma.contains("Repository"));
        coTatCa(
                ma,
                "getViewLifecycleOwner()",
                "danhDauCanTaiLai()",
                "isChangingConfigurations()",
                "R.id.thongBaoFragment",
                "ThongBaoFragmentDirections",
                "actionThongBaoFragmentToDanhSachPhieuYeuCauFragment",
                "actionThongBaoFragmentToDanhSachDangKyChoFragment",
                "actionThongBaoFragmentToLichSuMuonTraFragment",
                "actionThongBaoFragmentToBienBanPhiPhatFragment");
    }

    @Test
    public void FA53_AdapterDatClickableTheoDichVaChevronChiKhiCoDich() {
        String ma = TaiNguyen.docChu(MA + "/ThongBaoAdapter.java");

        coTatCa(
                ma,
                "DichThongBao.tuLoai(thongBao.getLoaiThongBao())",
                "boolean noiDuoc = dich != null;",
                "imgChevron.setVisibility(noiDuoc",
                "goc.setClickable(noiDuoc)",
                "goc.setFocusable(noiDuoc)");
    }
}
