package com.nhom13.quanlymuontra;

import static com.nhom13.quanlymuontra.HoTroXml.cacPhanTu;
import static com.nhom13.quanlymuontra.HoTroXml.maId;
import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertTrue;

import java.util.Set;
import java.util.TreeSet;
import org.junit.Test;
import org.w3c.dom.Document;
import org.w3c.dom.Element;
import org.w3c.dom.Node;

/**
 * D28-L, bước 1 và 2 của kế hoạch: khóa từng cạnh điều hướng của sinh viên theo UI-Screens 2.2 và
 * CHECKLIST mục 5 (kể cả các cạnh chuyển sang SCR-SV-14 ở chế độ bị chặn). Đọc nav_graph.xml (JVM);
 * không chứng minh hành vi điều hướng hay nút Quay lại trên thiết bị. Các cạnh thực hiện bằng
 * popBackStack (SCR-SV-05 về SCR-SV-04, SCR-SV-03 về SCR-SV-02 khi 404) không có action nên không
 * nằm trong bảng. Thêm hoặc bớt một cạnh phải sửa bảng này có chủ đích kèm lý do trong biên bản.
 */
public class LuoiDieuHuongSinhVienD28Test {

    /**
     * {nguồn, đích} theo mã điểm đến trong nav_graph.xml; soanPhieuGraph là đích của nav graph con.
     */
    private static final String[][] CANH_THEO_TAI_LIEU = {
        // SCR-SV-01 Trang chủ: tám lối vào (UI 5.1).
        {"trangChuFragment", "traCuuThietBiFragment"},
        {"trangChuFragment", "soanPhieuGraph"},
        {"trangChuFragment", "danhSachPhieuYeuCauFragment"},
        {"trangChuFragment", "danhSachDangKyChoFragment"},
        {"trangChuFragment", "lichSuMuonTraFragment"},
        {"trangChuFragment", "bienBanPhiPhatFragment"},
        {"trangChuFragment", "danhSachViPhamFragment"},
        {"trangChuFragment", "hoSoMuonFragment"},
        // SCR-SV-02 → SCR-SV-03 → SV-04 / SV-14 / SV-08 (qua DLG-SV-01).
        {"traCuuThietBiFragment", "chiTietLoaiThietBiFragment"},
        {"chiTietLoaiThietBiFragment", "soanPhieuGraph"},
        {"chiTietLoaiThietBiFragment", "hoSoMuonFragment"},
        {"chiTietLoaiThietBiFragment", "danhSachDangKyChoFragment"},
        // SCR-SV-04 → SV-05 / SV-14 / SV-08 (qua DLG-SV-01); SCR-SV-05 → SV-07 / SV-06 / SV-14.
        {"soanPhieuYeuCauFragment", "xemLaiPhieuYeuCauFragment"},
        {"soanPhieuYeuCauFragment", "hoSoMuonFragment"},
        {"soanPhieuYeuCauFragment", "danhSachDangKyChoFragment"},
        {"xemLaiPhieuYeuCauFragment", "chiTietPhieuYeuCauFragment"},
        {"xemLaiPhieuYeuCauFragment", "danhSachPhieuYeuCauFragment"},
        {"xemLaiPhieuYeuCauFragment", "hoSoMuonFragment"},
        // SCR-SV-06, SCR-SV-07: chi tiết, Tạo phiếu mới, bị chặn, lịch sử.
        {"danhSachPhieuYeuCauFragment", "chiTietPhieuYeuCauFragment"},
        {"danhSachPhieuYeuCauFragment", "soanPhieuGraph"},
        {"danhSachPhieuYeuCauFragment", "hoSoMuonFragment"},
        {"chiTietPhieuYeuCauFragment", "danhSachPhieuYeuCauFragment"},
        {"chiTietPhieuYeuCauFragment", "soanPhieuGraph"},
        {"chiTietPhieuYeuCauFragment", "hoSoMuonFragment"},
        {"chiTietPhieuYeuCauFragment", "lichSuMuonTraFragment"},
        // SCR-SV-08: Tra cứu, lịch sử (Đã nhận), vi phạm (Hết hạn).
        {"danhSachDangKyChoFragment", "traCuuThietBiFragment"},
        {"danhSachDangKyChoFragment", "lichSuMuonTraFragment"},
        {"danhSachDangKyChoFragment", "danhSachViPhamFragment"},
        // SCR-SV-09 ↔ SV-10; SV-11 → SV-10; SV-12 → SV-11; SV-14 → SV-11.
        {"lichSuMuonTraFragment", "chiTietPhieuMuonFragment"},
        {"chiTietPhieuMuonFragment", "lichSuMuonTraFragment"},
        {"bienBanPhiPhatFragment", "chiTietPhieuMuonFragment"},
        {"danhSachViPhamFragment", "bienBanPhiPhatFragment"},
        {"hoSoMuonFragment", "bienBanPhiPhatFragment"},
        // SCR-SV-13: bốn loại thông báo có điều hướng (UI 5.13).
        {"thongBaoFragment", "danhSachPhieuYeuCauFragment"},
        {"thongBaoFragment", "danhSachDangKyChoFragment"},
        {"thongBaoFragment", "lichSuMuonTraFragment"},
        {"thongBaoFragment", "bienBanPhiPhatFragment"},
        // SCR-CM-03 / SCR-CM-01 (UI 4.4, 4.6).
        {"khoiDongFragment", "trangChuFragment"},
        {"khoiDongFragment", "dangNhapSinhVienFragment"},
        {"dangNhapSinhVienFragment", "trangChuFragment"},
    };

    private static Set<String> canhThucTe() {
        Document doc = TaiNguyen.docXml("src/main/res/navigation/nav_graph.xml");
        Set<String> ketQua = new TreeSet<>();
        for (Element hanhDong : cacPhanTu(doc, "action")) {
            Node cha = hanhDong.getParentNode();
            if (!"fragment".equals(cha.getNodeName())) {
                continue; // bỏ hành động toàn cục (về đăng nhập khi hết phiên)
            }
            String nguon = maId(((Element) cha).getAttribute("android:id"));
            ketQua.add(nguon + " -> " + maId(hanhDong.getAttribute("app:destination")));
        }
        return ketQua;
    }

    private static Set<String> canhKyVong() {
        Set<String> ketQua = new TreeSet<>();
        for (String[] canh : CANH_THEO_TAI_LIEU) {
            ketQua.add(canh[0] + " -> " + canh[1]);
        }
        return ketQua;
    }

    @Test
    public void UI22_LuoiDieuHuongSinhVien_KhopTaiLieuVaKhongCoTuyenNgoaiGiaiDoan1() {
        assertEquals(40, CANH_THEO_TAI_LIEU.length);
        assertEquals(canhKyVong(), canhThucTe());
    }

    @Test
    public void UFSV03_MoiLoiVaoSoanPhieuVaDangKyChoDeoCongQuyenMuonDuaSangHoSoBiChan() {
        Set<String> thucTe = canhThucTe();
        for (String nguon :
                new String[] {
                    "trangChuFragment",
                    "chiTietLoaiThietBiFragment",
                    "danhSachPhieuYeuCauFragment",
                    "chiTietPhieuYeuCauFragment"
                }) {
            // Lối vào SCR-SV-04 (UI 5.4): có đích soanPhieuGraph thì phải có đường sang SCR-SV-14.
            assertTrue(nguon, thucTe.contains(nguon + " -> soanPhieuGraph"));
            assertTrue(nguon, thucTe.contains(nguon + " -> hoSoMuonFragment"));
        }
        for (String nguon :
                new String[] {"chiTietLoaiThietBiFragment", "soanPhieuYeuCauFragment"}) {
            // Đăng ký chờ (UI 5.3, 5.4): chặn thì sang SCR-SV-14; thành công thì DLG-SV-01 →
            // SCR-SV-08.
            assertTrue(nguon, thucTe.contains(nguon + " -> hoSoMuonFragment"));
            assertTrue(nguon, thucTe.contains(nguon + " -> danhSachDangKyChoFragment"));
        }
        assertTrue(thucTe.contains("xemLaiPhieuYeuCauFragment -> hoSoMuonFragment"));
    }
}
