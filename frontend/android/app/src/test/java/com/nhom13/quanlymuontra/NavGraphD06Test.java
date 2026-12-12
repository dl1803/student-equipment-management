package com.nhom13.quanlymuontra;

import static com.nhom13.quanlymuontra.HoTroXml.cacPhanTu;
import static com.nhom13.quanlymuontra.HoTroXml.maId;
import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertTrue;

import java.util.Arrays;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import org.junit.Test;
import org.w3c.dom.Document;
import org.w3c.dom.Element;
import org.w3c.dom.Node;

/**
 * Bảo vệ cấu trúc nav graph của D06-L bằng cách đọc tài nguyên và mã nguồn (JVM): điểm bắt đầu, mã
 * điểm đến và hành động theo FC 3.3, quy tắc xóa ngăn xếp của FA 5.3. Không chứng minh hành vi điều
 * hướng trên thiết bị.
 */
public class NavGraphD06Test {

    private static final String RES = "src/main/res";
    static final List<String> TAB_GOC =
            Arrays.asList(
                    "trangChuFragment",
                    "traCuuThietBiFragment",
                    "thongBaoFragment",
                    "hoSoMuonFragment");

    private static String chuThuongDau(String ten) {
        return Character.toLowerCase(ten.charAt(0)) + ten.substring(1);
    }

    private static Document navGraph() {
        return TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
    }

    @Test
    public void FA53_NavGraph_DiemBatDauLaKhoiDongFragment() {
        Element goc = navGraph().getDocumentElement();

        assertEquals("@+id/nav_graph", goc.getAttribute("android:id"));
        assertEquals("@id/khoiDongFragment", goc.getAttribute("app:startDestination"));
    }

    @Test
    public void FC33_NavGraph_MaDiemDenTrungTenLopVaLopTonTai() {
        List<Element> diemDen = cacPhanTu(navGraph(), "fragment");

        // D09-L: thêm chiTietLoaiThietBiFragment (SCR-SV-03). D10-L: thêm soanPhieuYeuCauFragment
        // (SCR-SV-04). D11-L: thêm xemLaiPhieuYeuCauFragment (SCR-SV-05). D12-L: thêm
        // danhSachPhieuYeuCauFragment (SCR-SV-06) và chiTietPhieuYeuCauFragment (SCR-SV-07).
        // D13-L: thêm danhSachDangKyChoFragment (SCR-SV-08).
        // D14-L: thêm lichSuMuonTraFragment (SCR-SV-09) và chiTietPhieuMuonFragment (SCR-SV-10).
        // D15-L: thêm bienBanPhiPhatFragment (SCR-SV-11) và danhSachViPhamFragment (SCR-SV-12).
        assertEquals(16, diemDen.size());
        for (Element e : diemDen) {
            String ten = e.getAttribute("android:name");
            String tenLop = ten.substring(ten.lastIndexOf('.') + 1);
            assertEquals(chuThuongDau(tenLop), maId(e.getAttribute("android:id")));
            String tepNguon = "src/main/java/" + ten.replace('.', '/') + ".java";
            assertTrue(tepNguon, TaiNguyen.tep(tepNguon).isFile());
            String layout = e.getAttribute("tools:layout").replace("@layout/", "");
            assertTrue(layout, TaiNguyen.tep(RES + "/layout/" + layout + ".xml").isFile());
        }
    }

    @Test
    public void FC33_NavGraph_MaHanhDongTheoNguonVaDich() {
        Document tai = navGraph();
        for (Element hanhDong : cacPhanTu(tai, "action")) {
            String maHanhDong = maId(hanhDong.getAttribute("android:id"));
            Node cha = hanhDong.getParentNode();
            String nguon =
                    cha.getNodeName().equals("fragment")
                            ? maId(((Element) cha).getAttribute("android:id"))
                            : "global";
            String dich = maId(hanhDong.getAttribute("app:destination"));
            assertEquals("action_" + nguon + "_to_" + dich, maHanhDong);
        }
    }

    @Test
    public void FA53_NavGraph_HanhDongKhoiDongVaDangNhapXoaChinhNoKhoiNganXep() {
        Document tai = navGraph();
        Set<String> daThay = new HashSet<>();
        for (Element hanhDong : cacPhanTu(tai, "action")) {
            String ma = maId(hanhDong.getAttribute("android:id"));
            // D07-L: hành động mở chồng của Trang chủ không xóa ngăn xếp; cấu trúc của chúng do
            // NavGraphD07Test kiểm.
            if (ma.startsWith("action_trangChuFragment_to_")) {
                continue;
            }
            // D09-L: hành động mở chồng của tra cứu và của chi tiết không xóa ngăn xếp; cấu trúc do
            // NavGraphD09Test kiểm.
            // D10-L: hành động mở hồ sơ bị chặn từ soạn phiếu cũng không xóa ngăn xếp; cấu trúc do
            // ManHinhSoanPhieuD10Test kiểm.
            // D11-L: hành động từ SCR-SV-05 sang hồ sơ bị chặn không xóa ngăn xếp; cấu trúc do
            // ManHinhXemLaiD11Test kiểm.
            // D12-L: hành động mở chồng của SCR-SV-06 và SCR-SV-07 không xóa ngăn xếp; cấu trúc do
            // ManHinhPhieuYeuCauD12Test kiểm.
            if (ma.startsWith("action_traCuuThietBiFragment_to_")
                    || ma.startsWith("action_chiTietLoaiThietBiFragment_to_")
                    || ma.startsWith("action_soanPhieuYeuCauFragment_to_")
                    || ma.startsWith("action_xemLaiPhieuYeuCauFragment_to_")
                    || ma.startsWith("action_danhSachPhieuYeuCauFragment_to_")
                    || ma.startsWith("action_chiTietPhieuYeuCauFragment_to_")
                    // D13-L: hành động mở chồng của SCR-SV-08 không xóa ngăn xếp; cấu trúc do
                    // ManHinhDangKyChoD13Test kiểm.
                    || ma.startsWith("action_danhSachDangKyChoFragment_to_")
                    // D14-L: hành động mở chồng của SCR-SV-09/10 không xóa ngăn xếp; cấu trúc do
                    // ManHinhLichSuD14Test kiểm.
                    || ma.startsWith("action_lichSuMuonTraFragment_to_")
                    || ma.startsWith("action_chiTietPhieuMuonFragment_to_")
                    // D15-L: hành động mở chồng của SCR-SV-11 không xóa ngăn xếp; cấu trúc do
                    // ManHinhBienBanD15Test kiểm.
                    || ma.startsWith("action_bienBanPhiPhatFragment_to_")
                    // D15-L: hành động mở chồng của SCR-SV-12 không xóa ngăn xếp; cấu trúc do
                    // ManHinhViPhamD15Test kiểm.
                    || ma.startsWith("action_danhSachViPhamFragment_to_")
                    // D15-L: hành động mở chồng của hoSoMuonFragment (Xem biên bản) không xóa ngăn
                    // xếp; cấu trúc do NoiLoiVaoD15Test kiểm.
                    || ma.startsWith("action_hoSoMuonFragment_to_")
                    // D16-L: hành động mở chồng của thongBaoFragment không xóa ngăn xếp; cấu trúc
                    // do ManHinhThongBaoD16Test kiểm.
                    || ma.startsWith("action_thongBaoFragment_to_")) {
                continue;
            }
            if (ma.equals("action_global_to_dangNhapSinhVienFragment")) {
                // Quy tắc 5: phiên kết thúc xóa toàn bộ ngăn xếp (kể cả graph gốc).
                assertEquals("@id/nav_graph", hanhDong.getAttribute("app:popUpTo"));
            } else {
                String nguon =
                        maId(((Element) hanhDong.getParentNode()).getAttribute("android:id"));
                assertEquals("@id/" + nguon, hanhDong.getAttribute("app:popUpTo"));
            }
            assertEquals("true", hanhDong.getAttribute("app:popUpToInclusive"));
            daThay.add(ma);
        }
        assertEquals(4, daThay.size());
    }

    @Test
    public void FA53_NavGraph_BonTabGocCoNhanLamTieuDeThanhTieuDe() {
        for (Element e : cacPhanTu(navGraph(), "fragment")) {
            String ma = maId(e.getAttribute("android:id"));
            // D09-L: màn hình mở chồng chiTietLoaiThietBiFragment có nhãn vì MainActivity lấy tiêu
            // đề từ nhãn. D10-L: soanPhieuYeuCauFragment cũng có nhãn. D11-L:
            // xemLaiPhieuYeuCauFragment cũng có nhãn. D12-L: danhSachPhieuYeuCauFragment và
            // chiTietPhieuYeuCauFragment cũng có nhãn.
            if (TAB_GOC.contains(ma)
                    || ma.equals("chiTietLoaiThietBiFragment")
                    || ma.equals("soanPhieuYeuCauFragment")
                    || ma.equals("xemLaiPhieuYeuCauFragment")
                    || ma.equals("danhSachPhieuYeuCauFragment")
                    || ma.equals("chiTietPhieuYeuCauFragment")
                    // D13-L: danhSachDangKyChoFragment cũng có nhãn.
                    || ma.equals("danhSachDangKyChoFragment")
                    // D14-L: lichSuMuonTraFragment cũng có nhãn.
                    || ma.equals("lichSuMuonTraFragment")
                    || ma.equals("chiTietPhieuMuonFragment")
                    // D15-L: bienBanPhiPhatFragment cũng có nhãn.
                    || ma.equals("bienBanPhiPhatFragment")
                    || ma.equals("danhSachViPhamFragment")) {
                assertTrue(ma, e.getAttribute("android:label").startsWith("@string/"));
            } else {
                assertEquals(
                        "Màn hình chung không có tiêu đề: " + ma,
                        "",
                        e.getAttribute("android:label"));
            }
        }
    }
}
