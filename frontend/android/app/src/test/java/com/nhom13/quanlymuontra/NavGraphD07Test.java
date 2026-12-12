package com.nhom13.quanlymuontra;

import static com.nhom13.quanlymuontra.HoTroXml.cacPhanTu;
import static com.nhom13.quanlymuontra.HoTroXml.maId;
import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNotNull;

import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;
import org.junit.Test;
import org.w3c.dom.Document;
import org.w3c.dom.Element;

/**
 * Bảo vệ cấu trúc điều hướng D07-L bằng cách đọc nav_graph.xml (JVM): ba tham số của SCR-SV-14 và
 * hai hành động mở chồng của Trang chủ. Không chứng minh hành vi điều hướng hay nút Quay lại trên
 * thiết bị.
 */
public class NavGraphD07Test {

    private static Document navGraph() {
        return TaiNguyen.docXml("src/main/res/navigation/nav_graph.xml");
    }

    private static Element diemDen(Document doc, String ma) {
        for (Element e : cacPhanTu(doc, "fragment")) {
            if (ma.equals(maId(e.getAttribute("android:id")))) {
                return e;
            }
        }
        throw new AssertionError("Không có điểm đến " + ma);
    }

    @Test
    public void FA53_HoSoMuon_BaThamSoCheDoCoMacDinh() {
        Document doc = navGraph();
        Element hoSo = diemDen(doc, "hoSoMuonFragment");
        Map<String, Element> thamSo = new HashMap<>();
        for (Element e : cacPhanTu(doc, "argument")) {
            if (e.getParentNode() == hoSo) {
                thamSo.put(e.getAttribute("android:name"), e);
            }
        }

        assertEquals(
                new HashSet<>(
                        java.util.Arrays.asList("cheDoBiChan", "hanhDongDaChon", "coNutQuayLai")),
                thamSo.keySet());
        assertEquals("boolean", thamSo.get("cheDoBiChan").getAttribute("app:argType"));
        assertEquals("false", thamSo.get("cheDoBiChan").getAttribute("android:defaultValue"));
        assertEquals("string", thamSo.get("hanhDongDaChon").getAttribute("app:argType"));
        assertEquals("true", thamSo.get("hanhDongDaChon").getAttribute("app:nullable"));
        assertEquals("@null", thamSo.get("hanhDongDaChon").getAttribute("android:defaultValue"));
        assertEquals("boolean", thamSo.get("coNutQuayLai").getAttribute("app:argType"));
        assertEquals("false", thamSo.get("coNutQuayLai").getAttribute("android:defaultValue"));
    }

    @Test
    public void FA53_TrangChu_ChiNoiDichDaCoVaKhongXoaNganXep() {
        Document doc = navGraph();
        Element trangChu = diemDen(doc, "trangChuFragment");
        Map<String, String> hanhDong = new HashMap<>();
        for (Element e : cacPhanTu(doc, "action")) {
            if (e.getParentNode() == trangChu) {
                hanhDong.put(
                        maId(e.getAttribute("android:id")),
                        maId(e.getAttribute("app:destination")));
                assertEquals("", e.getAttribute("app:popUpTo"));
            }
        }

        Map<String, String> kyVong = new HashMap<>();
        kyVong.put("action_trangChuFragment_to_traCuuThietBiFragment", "traCuuThietBiFragment");
        kyVong.put("action_trangChuFragment_to_hoSoMuonFragment", "hoSoMuonFragment");
        // D10-L: lối vào Đặt trước thiết bị mở nav graph con soanPhieuGraph (màn đầu SCR-SV-04).
        kyVong.put("action_trangChuFragment_to_soanPhieuGraph", "soanPhieuGraph");
        // D12-L: lối vào Phiếu yêu cầu của tôi mở SCR-SV-06.
        kyVong.put(
                "action_trangChuFragment_to_danhSachPhieuYeuCauFragment",
                "danhSachPhieuYeuCauFragment");
        // D13-L: lối vào Đăng ký chờ của tôi mở SCR-SV-08.
        kyVong.put(
                "action_trangChuFragment_to_danhSachDangKyChoFragment",
                "danhSachDangKyChoFragment");
        // D14-L: lối vào Lịch sử mượn/trả mở SCR-SV-09.
        kyVong.put("action_trangChuFragment_to_lichSuMuonTraFragment", "lichSuMuonTraFragment");
        // D15-L: lối vào Biên bản và phí phạt mở SCR-SV-11; Vi phạm mở SCR-SV-12.
        kyVong.put("action_trangChuFragment_to_bienBanPhiPhatFragment", "bienBanPhiPhatFragment");
        kyVong.put("action_trangChuFragment_to_danhSachViPhamFragment", "danhSachViPhamFragment");
        assertEquals(kyVong, hanhDong);
    }

    @Test
    public void FA53_TabGoc_VanLaSauDiemDenVaChiThemMotDiemDenChiTiet() {
        Document doc = navGraph();
        Set<String> ma = new HashSet<>();
        for (Element e : cacPhanTu(doc, "fragment")) {
            assertNotNull(e.getAttribute("android:id"));
            ma.add(maId(e.getAttribute("android:id")));
        }

        // D09-L: sáu điểm đến cũ cộng chiTietLoaiThietBiFragment (SCR-SV-03).
        // D10-L: thêm soanPhieuYeuCauFragment (SCR-SV-04).
        // D11-L: thêm xemLaiPhieuYeuCauFragment (SCR-SV-05).
        // D12-L: thêm danhSachPhieuYeuCauFragment (SCR-SV-06) và chiTietPhieuYeuCauFragment
        // (SCR-SV-07).
        // D13-L: thêm danhSachDangKyChoFragment (SCR-SV-08).
        // D14-L: thêm lichSuMuonTraFragment (SCR-SV-09) và chiTietPhieuMuonFragment (SCR-SV-10).
        // D15-L: thêm bienBanPhiPhatFragment (SCR-SV-11) và danhSachViPhamFragment (SCR-SV-12).
        assertEquals(16, ma.size());
    }
}
