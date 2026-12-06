package com.nhom13.quanlymuontra.ui.phieuyeucau;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.BoHenGioGia;
import com.nhom13.quanlymuontra.DongHoGia;
import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.HoTroLiveData;
import com.nhom13.quanlymuontra.HoTroPhieuYeuCau;
import com.nhom13.quanlymuontra.HoTroSinhVienApi;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.HoTroXacThuc;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.data.repository.HoSoMuonRepository;
import com.nhom13.quanlymuontra.data.repository.PhieuYeuCauRepository;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuon;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiTrinhBay;
import java.time.Instant;
import org.junit.After;
import org.junit.Before;
import org.junit.Test;

/**
 * Logic của SCR-SV-07 (UI-Screens 5.7, FA 3.8, FA 5.6, FC 7.5, ĐX-FA-18) với đồng hồ giả và bộ hẹn giờ giả:
 * không dùng đồng hồ thật, không {@code Thread.sleep}.
 */
public class ChiTietPhieuYeuCauViewModelTest {

    private static final String CHI_TIET = "svChiTietPhieuYeuCauMuon";
    private static final String SV_TOI = "svToi";
    private static final Instant BAY_GIO = Instant.parse("2026-11-28T10:00:00Z");
    private static final String DUYET = "2026-11-28T09:30:00Z";
    private static final String HAN_DA_QUA = "2026-11-28T09:59:59Z";
    private static final String HAN_CON = "2026-11-28T10:30:00Z";

    private BoHenGioGia boHenGio;
    private DongHoGia dongHo;

    @Before
    public void chuanBi() {
        HoTroLiveData.batDau();
        boHenGio = new BoHenGioGia();
        dongHo = new DongHoGia(BAY_GIO);
    }

    @After
    public void don() {
        HoTroLiveData.ketThuc();
    }

    private ChiTietPhieuYeuCauViewModel taoVm(HoTroTraCuuApi ho) {
        SinhVienApi api = ho.api();
        ChiTietPhieuYeuCauViewModel vm =
                new ChiTietPhieuYeuCauViewModel(
                        new PhieuYeuCauRepository(api),
                        new HoSoMuonRepository(api),
                        boHenGio,
                        dongHo);
        vm.khoiTao(HoTroPhieuYeuCau.MA_PHIEU);
        return vm;
    }

    private static FakeCall<PhieuYeuCauMuon> daDuyet(String han) {
        return FakeCall.traVe(HoTroPhieuYeuCau.phieu("DA_DUYET", DUYET, han));
    }

    @Test
    public void UI57_Load_GoiChiTietMotLanDungMaVaXoayManHinhKhongTaiLai() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                CHI_TIET,
                                FakeCall.traVe(HoTroPhieuYeuCau.phieu("CHO_DUYET", null, null)),
                                FakeCall.traVe(HoTroPhieuYeuCau.phieu("CHO_DUYET", null, null)));
        ChiTietPhieuYeuCauViewModel vm = taoVm(ho);

        vm.load();
        vm.load();

        assertEquals(1, ho.goiTheoTen(CHI_TIET).size());
        assertEquals(HoTroPhieuYeuCau.MA_PHIEU, ho.goiTheoTen(CHI_TIET).get(0).thamSo[0]);
        assertEquals(UiState.TrangThai.THANH_CONG, vm.getChiTiet().getValue().getTrangThai());

        vm.danhDauCanTaiLai();
        vm.load();

        assertEquals(2, ho.goiTheoTen(CHI_TIET).size());
    }

    @Test
    public void UI32_MaKhongTonTai404_LoiKhongTimThayVaKhongCoDuLieu() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                CHI_TIET,
                                FakeCall.traVe(
                                        HoTroXacThuc.<PhieuYeuCauMuon>phanHoiLoi(
                                                404, "loi/404-khong-tim-thay.json")));
        ChiTietPhieuYeuCauViewModel vm = taoVm(ho);

        vm.load();

        UiState<PhieuYeuCauMuon> tt = vm.getChiTiet().getValue();
        assertEquals(UiState.TrangThai.LOI, tt.getTrangThai());
        assertTrue(ChiTietLoaiTrinhBay.laKhongTimThay(tt.getLoi()));
        assertNull(tt.getDuLieu());
    }

    @Test
    public void FC75_VeKhongKhiChuaHetHan_KhongTaiLai() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(CHI_TIET, daDuyet(HAN_CON));
        ChiTietPhieuYeuCauViewModel vm = taoVm(ho);
        vm.load();

        vm.veKhong();

        assertEquals(1, ho.goiTheoTen(CHI_TIET).size());
        assertFalse(vm.getDangCapNhatSauVeKhong().getValue());
    }

    @Test
    public void DAFA18_VeKhong_SauLanTaiLaiDauTienChayNgayVaDungSauDungSauLan() {
        // 1 lần tải mở màn hình + đúng 6 lần tải lại; lần gọi thứ 8 sẽ ném AssertionError vì chưa chuẩn bị.
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                CHI_TIET,
                                daDuyet(HAN_DA_QUA),
                                daDuyet(HAN_DA_QUA),
                                daDuyet(HAN_DA_QUA),
                                daDuyet(HAN_DA_QUA),
                                daDuyet(HAN_DA_QUA),
                                daDuyet(HAN_DA_QUA),
                                daDuyet(HAN_DA_QUA));
        ChiTietPhieuYeuCauViewModel vm = taoVm(ho);
        vm.load();
        assertEquals(1, ho.goiTheoTen(CHI_TIET).size());

        vm.veKhong();

        // Lần tải lại 1 chạy ngay, không chờ.
        assertEquals(2, ho.goiTheoTen(CHI_TIET).size());
        assertTrue(vm.getDangCapNhatSauVeKhong().getValue());
        // Các lần 2 đến 6 cách nhau 10 giây.
        for (int lan = 2; lan <= 6; lan++) {
            assertEquals(1, boHenGio.soViecConHieuLuc());
            assertEquals(10_000L, boHenGio.doTreCuoi());
            boHenGio.chayViecConHieuLuc();
            assertEquals(1 + lan, ho.goiTheoTen(CHI_TIET).size());
        }
        // Sau lần thứ 6 dừng: không hẹn thêm, không còn "Đang cập nhật".
        assertEquals(7, ho.goiTheoTen(CHI_TIET).size());
        assertEquals(0, boHenGio.soViecConHieuLuc());
        assertFalse(vm.getDangCapNhatSauVeKhong().getValue());
        // Bộ đếm vẫn gọi veKhong mỗi giây: không được bắt đầu chuỗi mới cho tới khi làm mới thủ công.
        vm.veKhong();
        vm.veKhong();
        assertEquals(7, ho.goiTheoTen(CHI_TIET).size());
    }

    @Test
    public void DAFA18_VeKhongGoiLapKhiChuoiDangChay_ChiMotChuoi() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(CHI_TIET, daDuyet(HAN_DA_QUA), daDuyet(HAN_DA_QUA));
        ChiTietPhieuYeuCauViewModel vm = taoVm(ho);
        vm.load();

        vm.veKhong();
        vm.veKhong();
        vm.veKhong();

        assertEquals(2, ho.goiTheoTen(CHI_TIET).size());
        assertEquals(1, boHenGio.soViecConHieuLuc());
    }

    @Test
    public void DAFA18_Dung_KhiMayChuTraTrangThaiMoi() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                CHI_TIET,
                                daDuyet(HAN_DA_QUA),
                                daDuyet(HAN_DA_QUA),
                                FakeCall.traVe(
                                        HoTroPhieuYeuCau.phieu("HET_HAN", DUYET, HAN_DA_QUA)));
        ChiTietPhieuYeuCauViewModel vm = taoVm(ho);
        vm.load();
        vm.veKhong();
        boHenGio.chayViecConHieuLuc();

        assertEquals(3, ho.goiTheoTen(CHI_TIET).size());
        assertEquals(0, boHenGio.soViecConHieuLuc());
        assertFalse(vm.getDangCapNhatSauVeKhong().getValue());
        assertEquals("HET_HAN", vm.getChiTiet().getValue().getDuLieu().getTrangThai());
    }

    @Test
    public void DAFA18_Dung_KhiRoiManHinh() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(CHI_TIET, daDuyet(HAN_DA_QUA), daDuyet(HAN_DA_QUA));
        ChiTietPhieuYeuCauViewModel vm = taoVm(ho);
        vm.load();
        vm.veKhong();
        assertEquals(1, boHenGio.soViecConHieuLuc());

        vm.huyChuoiTaiLai();

        assertEquals(0, boHenGio.soViecConHieuLuc());
        assertFalse(vm.getDangCapNhatSauVeKhong().getValue());
        boHenGio.chayViecConHieuLuc();
        assertEquals(2, ho.goiTheoTen(CHI_TIET).size());
    }

    @Test
    public void DAFA18_Dung_KhiNguoiDungLamMoiThuCong() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                CHI_TIET,
                                daDuyet(HAN_DA_QUA),
                                daDuyet(HAN_DA_QUA),
                                daDuyet(HAN_CON));
        ChiTietPhieuYeuCauViewModel vm = taoVm(ho);
        vm.load();
        vm.veKhong();
        assertEquals(1, boHenGio.soViecConHieuLuc());

        vm.refresh();

        assertEquals(0, boHenGio.soViecConHieuLuc());
        assertFalse(vm.getDangCapNhatSauVeKhong().getValue());
        assertEquals(3, ho.goiTheoTen(CHI_TIET).size());
    }

    @Test
    public void DAFA18_LoiTrongChuoi_DungChuoiVaGiuDuLieuCu() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                CHI_TIET,
                                daDuyet(HAN_DA_QUA),
                                FakeCall.traVe(
                                        HoTroXacThuc.<PhieuYeuCauMuon>phanHoiLoi(
                                                500, "loi/500-loi-he-thong.json")));
        ChiTietPhieuYeuCauViewModel vm = taoVm(ho);
        vm.load();

        vm.veKhong();

        UiState<PhieuYeuCauMuon> tt = vm.getChiTiet().getValue();
        assertEquals(UiState.TrangThai.LOI, tt.getTrangThai());
        assertNotNull(tt.getDuLieu());
        assertEquals(0, boHenGio.soViecConHieuLuc());
        assertFalse(vm.getDangCapNhatSauVeKhong().getValue());
    }

    @Test
    public void FA53_TaoPhieuMoi_MoiLanGoiSvToiMoi() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                SV_TOI,
                                FakeCall.traVe(
                                        HoTroSinhVienApi.hoSoThanhCong(
                                                "thanh-cong/sv-toi-binh-thuong.json")),
                                FakeCall.traVe(
                                        HoTroSinhVienApi.hoSoThanhCong(
                                                "thanh-cong/sv-toi-bi-chan.json")));
        ChiTietPhieuYeuCauViewModel vm = taoVm(ho);

        vm.chonTaoPhieuMoi();
        boolean phepLan1 = vm.getKetQuaCong().getValue().getContentIfNotHandled().isDuocPhep();
        vm.chonTaoPhieuMoi();
        boolean phepLan2 = vm.getKetQuaCong().getValue().getContentIfNotHandled().isDuocPhep();

        assertEquals(2, ho.goiTheoTen(SV_TOI).size());
        assertTrue(phepLan1);
        assertFalse(phepLan2);
    }
}
