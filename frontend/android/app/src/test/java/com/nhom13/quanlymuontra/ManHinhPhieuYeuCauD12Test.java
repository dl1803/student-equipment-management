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
 * Bảo vệ cấu trúc SCR-SV-06 và SCR-SV-07 bằng cách đọc tài nguyên và mã nguồn (JVM). Hình thức
 * thật, bố cục ở 320/360/412 dp, cỡ chữ 1,3 lần, vùng chạm 48 dp, TalkBack, nhịp đếm thật và điều
 * hướng thật cần thiết bị hoặc emulator: chưa chạy.
 */
public class ManHinhPhieuYeuCauD12Test {

    private static final String RES = "src/main/res";
    private static final String MA = "src/main/java/com/nhom13/quanlymuontra/ui/phieuyeucau";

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

    private static Map<String, Element> thamSo(Document doc, Element diemDen) {
        Map<String, Element> kq = new HashMap<>();
        for (Element e : cacPhanTu(doc, "argument")) {
            if (e.getParentNode() == diemDen) {
                kq.put(e.getAttribute("android:name"), e);
            }
        }
        return kq;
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
    public void FA53_SCRSV06_DiemDenCoNhanThamSoCoVaHanhDongMoChong() {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        Element dd = diemDen(doc, "danhSachPhieuYeuCauFragment");

        assertEquals(
                "com.nhom13.quanlymuontra.ui.phieuyeucau.DanhSachPhieuYeuCauFragment",
                dd.getAttribute("android:name"));
        assertEquals("@string/phieu_yeu_cau_ds_tieu_de", dd.getAttribute("android:label"));
        Map<String, Element> ts = thamSo(doc, dd);
        assertEquals(1, ts.size());
        assertEquals("boolean", ts.get("chuaXacDinhKetQua").getAttribute("app:argType"));
        assertEquals("false", ts.get("chuaXacDinhKetQua").getAttribute("android:defaultValue"));
        Map<String, String> kyVong = new HashMap<>();
        kyVong.put(
                "action_danhSachPhieuYeuCauFragment_to_chiTietPhieuYeuCauFragment",
                "chiTietPhieuYeuCauFragment");
        kyVong.put("action_danhSachPhieuYeuCauFragment_to_soanPhieuGraph", "soanPhieuGraph");
        kyVong.put("action_danhSachPhieuYeuCauFragment_to_hoSoMuonFragment", "hoSoMuonFragment");
        assertEquals(kyVong, hanhDong(doc, dd));
    }

    @Test
    public void FA53_SCRSV07_DiemDenCoNhanHaiThamSoVaHanhDongMoChong() {
        Document doc = TaiNguyen.docXml(RES + "/navigation/nav_graph.xml");
        Element dd = diemDen(doc, "chiTietPhieuYeuCauFragment");

        assertEquals("@string/phieu_yeu_cau_chi_tiet_tieu_de", dd.getAttribute("android:label"));
        Map<String, Element> ts = thamSo(doc, dd);
        assertEquals(2, ts.size());
        assertEquals("string", ts.get("maPhieu").getAttribute("app:argType"));
        assertEquals("", ts.get("maPhieu").getAttribute("android:defaultValue"));
        assertEquals("boolean", ts.get("cheDoVuaGui").getAttribute("app:argType"));
        assertEquals("false", ts.get("cheDoVuaGui").getAttribute("android:defaultValue"));
        Map<String, String> kyVong = new HashMap<>();
        kyVong.put(
                "action_chiTietPhieuYeuCauFragment_to_danhSachPhieuYeuCauFragment",
                "danhSachPhieuYeuCauFragment");
        kyVong.put("action_chiTietPhieuYeuCauFragment_to_soanPhieuGraph", "soanPhieuGraph");
        kyVong.put("action_chiTietPhieuYeuCauFragment_to_hoSoMuonFragment", "hoSoMuonFragment");
        // D14-L: liên kết "Xem lịch sử mượn/trả" (Đã nhận) mở SCR-SV-09.
        kyVong.put(
                "action_chiTietPhieuYeuCauFragment_to_lichSuMuonTraFragment",
                "lichSuMuonTraFragment");
        assertEquals(kyVong, hanhDong(doc, dd));
    }

    @Test
    public void UI56_Layout_DanhSachCoNutTaoMoiKhoiCanhBaoVaTrangThai() {
        coTatCa(
                TaiNguyen.docChu(RES + "/layout/view_phieu_yeu_cau_dau.xml"),
                "@+id/banner_chua_xac_dinh",
                "@+id/banner_loi_quyen",
                "@+id/btn_tao_moi",
                "@string/phieu_yeu_cau_tao_moi",
                "@+id/lv_tai",
                "@+id/ev_loi",
                "@+id/ev_rong");
        coTatCa(
                TaiNguyen.docChu(RES + "/layout/fragment_danh_sach_phieu_yeu_cau.xml"),
                "SwipeRefreshLayout",
                "@+id/rv_phieu");
        coTatCa(
                TaiNguyen.docChu(RES + "/layout/item_phieu_yeu_cau.xml"),
                "@+id/tv_ma_phong",
                "@+id/sb_trang_thai",
                "@+id/tv_thoi_gian_gui");
    }

    @Test
    public void UI57_Layout_ChiTietCoDuKhoiVaKhongCoNutHuyPhieu() {
        String xml = TaiNguyen.docChu(RES + "/layout/fragment_chi_tiet_phieu_yeu_cau.xml");

        coTatCa(
                xml,
                "@+id/banner_luu_y",
                "@+id/kvl_thong_tin",
                "@+id/card_cho_duyet",
                "@+id/ll_giu_cho",
                "common.widget.CountdownView",
                "@+id/cdv_dem_nguoc",
                "@+id/banner_theo_trang_thai",
                "@+id/tlv_lich_su",
                "@style/Widget.Ds.Link",
                "@+id/btn_tao_moi");
        assertFalse(xml.toLowerCase().contains("huy_phieu"));
        assertFalse(xml.contains("btn_huy"));
    }

    @Test
    public void UI57_Chu_DuSauLuuYTheoTaiLieu() {
        String chu = TaiNguyen.docChu(RES + "/values/strings.xml");

        coTatCa(
                chu,
                "name=\"phieu_yeu_cau_luu_y_1\"",
                "name=\"phieu_yeu_cau_luu_y_2\"",
                "name=\"phieu_yeu_cau_luu_y_3\"",
                "name=\"phieu_yeu_cau_luu_y_4\"",
                "name=\"phieu_yeu_cau_luu_y_5\"",
                "name=\"phieu_yeu_cau_luu_y_6\"",
                "name=\"phieu_yeu_cau_rong\">Bạn chưa gửi phiếu yêu cầu nào<",
                "name=\"phieu_yeu_cau_tao_moi\">Tạo phiếu mới<",
                "name=\"dem_nguoc_dang_cap_nhat\">Đang cập nhật<");
    }

    @Test
    public void FC62_FragmentMoi_KhongGoiApiVaDungDuongDiVongDoi() {
        String ds = TaiNguyen.docChu(MA + "/DanhSachPhieuYeuCauFragment.java");
        String ct = TaiNguyen.docChu(MA + "/ChiTietPhieuYeuCauFragment.java");

        assertFalse(ds.contains("retrofit2"));
        assertFalse(ds.contains("Repository"));
        assertFalse(ct.contains("retrofit2"));
        assertFalse(ct.contains("Repository"));
        coTatCa(
                ds,
                "getViewLifecycleOwner()",
                "R.id.danhSachPhieuYeuCauFragment",
                "danhDauCanTaiLai()");
        coTatCa(
                ct,
                "getViewLifecycleOwner()",
                "R.id.chiTietPhieuYeuCauFragment",
                "public void onStart()",
                "public void onStop()",
                "huyChuoiTaiLai()",
                "viewModel.veKhong()");
    }

    @Test
    public void FA53_TrangChu_NoiLoiVaoPhieuYeuCau() {
        String ma =
                TaiNguyen.docChu(
                        "src/main/java/com/nhom13/quanlymuontra/ui/trangchu/TrangChuFragment.java");

        coTatCa(
                ma,
                "LoiVaoTrangChu.PHIEU_YEU_CAU",
                "actionTrangChuFragmentToDanhSachPhieuYeuCauFragment");
    }

    @Test
    public void FA311_ViewModelSoanPhieu_PhatSuKienMoChiTietVuaGui() {
        String ma = TaiNguyen.docChu(MA + "/SoanPhieuViewModel.java");

        coTatCa(ma, "MO_CHI_TIET_VUA_GUI", "new Event<>(DieuHuongGui.MO_CHI_TIET_VUA_GUI)");
    }
}
