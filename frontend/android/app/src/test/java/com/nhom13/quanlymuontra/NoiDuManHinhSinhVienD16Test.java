package com.nhom13.quanlymuontra;

import static com.nhom13.quanlymuontra.HoTroXml.cacPhanTu;
import static com.nhom13.quanlymuontra.HoTroXml.maId;
import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertTrue;

import java.util.ArrayDeque;
import java.util.Arrays;
import java.util.Deque;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import org.junit.Test;
import org.w3c.dom.Document;
import org.w3c.dom.Element;

/**
 * D16-L, kết quả "đủ 14 màn SV và DLG được điều hướng": từ bốn tab gốc, đi theo các action của
 * nav_graph.xml thì đến được đủ 14 điểm đến của SCR-SV-01…14; DLG-SV-01 được mở từ SCR-SV-03 và
 * SCR-SV-04. Đọc tài nguyên và mã nguồn (JVM), không chứng minh điều hướng thật trên thiết bị.
 */
public class NoiDuManHinhSinhVienD16Test {

    private static final String JAVA = "src/main/java/com/nhom13/quanlymuontra";
    private static final String RES = "src/main/res";

    private static final List<String> TAB_GOC =
            Arrays.asList(
                    "trangChuFragment",
                    "traCuuThietBiFragment",
                    "thongBaoFragment",
                    "hoSoMuonFragment");

    /** SCR-SV-01…14 theo FA 5.3. */
    private static final Set<String> MUOI_BON_MAN_HINH =
            new HashSet<>(
                    Arrays.asList(
                            "trangChuFragment", // SV-01
                            "traCuuThietBiFragment", // SV-02
                            "chiTietLoaiThietBiFragment", // SV-03
                            "soanPhieuYeuCauFragment", // SV-04
                            "xemLaiPhieuYeuCauFragment", // SV-05
                            "danhSachPhieuYeuCauFragment", // SV-06
                            "chiTietPhieuYeuCauFragment", // SV-07
                            "danhSachDangKyChoFragment", // SV-08
                            "lichSuMuonTraFragment", // SV-09
                            "chiTietPhieuMuonFragment", // SV-10
                            "bienBanPhiPhatFragment", // SV-11
                            "danhSachViPhamFragment", // SV-12
                            "thongBaoFragment", // SV-13
                            "hoSoMuonFragment")); // SV-14

    @Test
    public void FA53_BonTabGocDiDenDuMuoiBonManHinhSinhVien() {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        Map<String, Set<String>> canh = new HashMap<>();
        for (Element hanhDong : cacPhanTu(doc, "action")) {
            if (!"fragment".equals(hanhDong.getParentNode().getNodeName())) {
                continue; // bỏ hành động toàn cục
            }
            String nguon = maId(((Element) hanhDong.getParentNode()).getAttribute("android:id"));
            String dich = maId(hanhDong.getAttribute("app:destination"));
            // nav graph con soanPhieuGraph có điểm bắt đầu là soanPhieuYeuCauFragment.
            if (dich.equals("soanPhieuGraph")) {
                dich = "soanPhieuYeuCauFragment";
            }
            Set<String> ds = canh.get(nguon);
            if (ds == null) {
                ds = new HashSet<>();
                canh.put(nguon, ds);
            }
            ds.add(dich);
        }

        Set<String> daDen = new HashSet<>();
        Deque<String> hang = new ArrayDeque<>(TAB_GOC);
        while (!hang.isEmpty()) {
            String n = hang.poll();
            if (!daDen.add(n)) {
                continue;
            }
            Set<String> ke = canh.get(n);
            if (ke != null) {
                hang.addAll(ke);
            }
        }

        assertEquals(14, MUOI_BON_MAN_HINH.size());
        assertEquals(MUOI_BON_MAN_HINH, daDen);
    }

    @Test
    public void UI53_UI54_HopThoaiDaDangKyChoDuocMoTuChiTietLoaiVaSoanPhieu() {
        String chiTiet = TaiNguyen.docChu(JAVA + "/ui/tracuu/ChiTietLoaiThietBiFragment.java");
        String soan = TaiNguyen.docChu(JAVA + "/ui/phieuyeucau/SoanPhieuYeuCauFragment.java");

        assertTrue(chiTiet.contains("DaDangKyChoDialogFragment.hien("));
        assertTrue(soan.contains("DaDangKyChoDialogFragment.hien("));
    }
}
