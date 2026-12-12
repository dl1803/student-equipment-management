package com.nhom13.quanlymuontra;

import static com.nhom13.quanlymuontra.HoTroXml.cacPhanTu;
import static com.nhom13.quanlymuontra.HoTroXml.maId;
import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertTrue;

import java.util.HashMap;
import java.util.Map;
import org.junit.Test;
import org.w3c.dom.Document;
import org.w3c.dom.Element;

/**
 * Bảo vệ bốn chỗ nối vào SCR-SV-11 và SCR-SV-12 (D15-L) bằng cách đọc nav_graph.xml, layout và mã
 * nguồn (JVM): Trang chủ (hai lối vào), Hồ sơ mượn (liên kết Xem biên bản), Đăng ký chờ (liên kết
 * Xem vi phạm của dòng Hết hạn). Không chứng minh hành vi điều hướng trên thiết bị. Thông báo loại
 * Vi phạm, phí phạt thuộc D16-L, không nối ở đây.
 */
public class NoiLoiVaoD15Test {

    private static final String JAVA = "src/main/java/com/nhom13/quanlymuontra";
    private static final String RES = "src/main/res";

    private static void coTatCa(String noiDung, String... chuoi) {
        for (String c : chuoi) {
            assertTrue("Thiếu: " + c, noiDung.contains(c));
        }
    }

    private static Map<String, String> hanhDongCua(String maDiemDen) {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        Map<String, String> ketQua = new HashMap<>();
        for (Element dd : cacPhanTu(doc, "fragment")) {
            if (!maId(dd.getAttribute("android:id")).equals(maDiemDen)) {
                continue;
            }
            for (Element e : cacPhanTu(doc, "action")) {
                if (e.getParentNode() == dd) {
                    ketQua.put(
                            maId(e.getAttribute("android:id")),
                            maId(e.getAttribute("app:destination")));
                    assertEquals("", e.getAttribute("app:popUpTo"));
                }
            }
        }
        return ketQua;
    }

    @Test
    public void FA53_BonHanhDongNoiMoiKhongXoaNganXep() {
        assertEquals(
                "bienBanPhiPhatFragment",
                hanhDongCua("trangChuFragment")
                        .get("action_trangChuFragment_to_bienBanPhiPhatFragment"));
        assertEquals(
                "danhSachViPhamFragment",
                hanhDongCua("trangChuFragment")
                        .get("action_trangChuFragment_to_danhSachViPhamFragment"));
        assertEquals(
                "bienBanPhiPhatFragment",
                hanhDongCua("hoSoMuonFragment")
                        .get("action_hoSoMuonFragment_to_bienBanPhiPhatFragment"));
        assertEquals(
                "danhSachViPhamFragment",
                hanhDongCua("danhSachDangKyChoFragment")
                        .get("action_danhSachDangKyChoFragment_to_danhSachViPhamFragment"));
    }

    @Test
    public void UI51_TrangChuNoiHaiLoiVaoBienBanVaViPham() {
        String ma = TaiNguyen.docChu(JAVA + "/ui/trangchu/TrangChuFragment.java");

        coTatCa(
                ma,
                "|| loiVao == LoiVaoTrangChu.BIEN_BAN",
                "|| loiVao == LoiVaoTrangChu.VI_PHAM",
                "case BIEN_BAN:",
                "actionTrangChuFragmentToBienBanPhiPhatFragment",
                "case VI_PHAM:",
                "actionTrangChuFragmentToDanhSachViPhamFragment");
    }

    @Test
    public void UI514_HoSoCoLienKetXemBienBanMotLanOCuoiTheBienBan() {
        String xml = TaiNguyen.docChu(RES + "/layout/fragment_ho_so_muon.xml");
        String ma = TaiNguyen.docChu(JAVA + "/ui/hoso/HoSoMuonFragment.java");
        String chu = TaiNguyen.docChu(RES + "/values/strings.xml");

        coTatCa(xml, "@+id/tlv_xem_bien_ban", "@string/ho_so_xem_bien_ban", "Widget.Ds.Link");
        // Liên kết nằm sau danh sách biên bản và trước khối Lý do, trong cùng thẻ Biên bản chưa
        // nộp.
        assertTrue(xml.indexOf("@+id/ll_bien_ban") < xml.indexOf("@+id/tlv_xem_bien_ban"));
        assertTrue(xml.indexOf("@+id/tlv_xem_bien_ban") < xml.indexOf("@+id/card_ly_do"));
        coTatCa(
                ma,
                "tlvXemBienBan.setOnClickListener",
                "R.id.hoSoMuonFragment",
                "actionHoSoMuonFragmentToBienBanPhiPhatFragment");
        coTatCa(chu, "name=\"ho_so_xem_bien_ban\"", ">Xem biên bản<");
    }

    @Test
    public void UI58_DangKyChoNoiHetHanSangViPhamVaGiuDaNhanSangLichSu() {
        // Gộp khoảng trắng: định dạng mã có thể ngắt dòng giữa một biểu thức.
        String ad =
                TaiNguyen.docChu(JAVA + "/ui/dangkycho/DanhSachDangKyChoAdapter.java")
                        .replaceAll("\\s+", " ");
        String fr =
                TaiNguyen.docChu(JAVA + "/ui/dangkycho/DanhSachDangKyChoFragment.java")
                        .replaceAll("\\s+", " ");

        coTatCa(
                ad,
                "khoi == Khoi.DA_NHAN ? khiXemLichSu",
                "khoi == Khoi.HET_HAN ? khiXemViPham",
                "boolean noiDuoc = dich != null;",
                "tlvLienKet.setEnabled(noiDuoc)",
                "tlvLienKet.setClickable(noiDuoc)",
                "dich.run()");
        coTatCa(
                fr,
                "this::moLichSu, this::moViPham",
                "R.id.danhSachDangKyChoFragment",
                "actionDanhSachDangKyChoFragmentToDanhSachViPhamFragment");
    }
}
