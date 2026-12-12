package com.nhom13.quanlymuontra.ui.phieuyeucau;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.HoTroLiveData;
import com.nhom13.quanlymuontra.HoTroPhieuYeuCau;
import com.nhom13.quanlymuontra.HoTroSinhVienApi;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.HoTroXacThuc;
import com.nhom13.quanlymuontra.data.model.Event;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.data.repository.HoSoMuonRepository;
import com.nhom13.quanlymuontra.data.repository.PhieuYeuCauRepository;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuon;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuonPage;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.io.IOException;
import java.util.List;
import org.junit.After;
import org.junit.Before;
import org.junit.Test;

/**
 * Logic của SCR-SV-06 (UI-Screens 5.6, FA 5.6): tải, phân trang, làm mới, lỗi và cổng quyền mượn.
 */
public class DanhSachPhieuYeuCauViewModelTest {

    private static final String DS = "svDsPhieuYeuCauMuon";
    private static final String SV_TOI = "svToi";

    @Before
    public void chuanBi() {
        HoTroLiveData.batDau();
    }

    @After
    public void don() {
        HoTroLiveData.ketThuc();
    }

    private static DanhSachPhieuYeuCauViewModel taoVm(HoTroTraCuuApi ho) {
        SinhVienApi api = ho.api();
        return new DanhSachPhieuYeuCauViewModel(
                new PhieuYeuCauRepository(api), new HoSoMuonRepository(api));
    }

    private static FakeCall<PhieuYeuCauMuonPage> trang(int tongSo, int trang, int soDong) {
        return FakeCall.traVe(HoTroPhieuYeuCau.trang(tongSo, trang, soDong));
    }

    @Test
    public void UI56_TrangDau_TaiTrang1KichThuoc20VaGiuThuTuMayChu() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(2, 1, 2));
        DanhSachPhieuYeuCauViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(Integer.valueOf(1), ho.goiTheoTen(DS).get(0).thamSo[0]);
        assertEquals(Integer.valueOf(20), ho.goiTheoTen(DS).get(0).thamSo[1]);
        UiState<List<PhieuYeuCauMuon>> tt = vm.getDanhSach().getValue();
        assertEquals(UiState.TrangThai.THANH_CONG, tt.getTrangThai());
        assertEquals("YC-261128-001000", tt.getDuLieu().get(0).getMaYeuCau());
        assertEquals("YC-261128-001001", tt.getDuLieu().get(1).getMaYeuCau());
    }

    @Test
    public void UI56_Rong_TrangThaiRongKhongPhaiLoi() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(0, 1, 0));
        DanhSachPhieuYeuCauViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(UiState.TrangThai.RONG, vm.getDanhSach().getValue().getTrangThai());
    }

    @Test
    public void FA56_XoayManHinhKhongTaiLai_RoiManHinhThiTaiLai() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(1, 1, 1), trang(1, 1, 1));
        DanhSachPhieuYeuCauViewModel vm = taoVm(ho);

        vm.load();
        vm.load();
        assertEquals(1, ho.goiTheoTen(DS).size());
        vm.danhDauCanTaiLai();
        vm.load();

        assertEquals(2, ho.goiTheoTen(DS).size());
    }

    @Test
    public void FA56_TaiThem_ChoDenDuTongSoRoiKhongGoiThem() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(25, 1, 20), trang(25, 2, 5));
        DanhSachPhieuYeuCauViewModel vm = taoVm(ho);

        vm.load();
        vm.taiThemTrang();
        vm.taiThemTrang();

        assertEquals(2, ho.goiTheoTen(DS).size());
        assertEquals(Integer.valueOf(2), ho.goiTheoTen(DS).get(1).thamSo[0]);
        assertEquals(25, vm.getDanhSach().getValue().getDuLieu().size());
        assertEquals(TrangThaiTaiThem.KHONG, vm.getTaiThem().getValue());
    }

    @Test
    public void FA56_LoiTaiThem_GiuDongCuVaThuLaiDuoc() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                DS,
                                trang(25, 1, 20),
                                FakeCall.<PhieuYeuCauMuonPage>nem(new IOException("mất mạng")),
                                trang(25, 2, 5));
        DanhSachPhieuYeuCauViewModel vm = taoVm(ho);

        vm.load();
        vm.taiThemTrang();

        assertEquals(TrangThaiTaiThem.LOI, vm.getTaiThem().getValue());
        assertEquals(20, vm.getDanhSach().getValue().getDuLieu().size());

        vm.thuLaiTaiThem();

        assertEquals(TrangThaiTaiThem.KHONG, vm.getTaiThem().getValue());
        assertEquals(25, vm.getDanhSach().getValue().getDuLieu().size());
    }

    @Test
    public void FA56_LamMoi_GiuDongCuTrongLucTaiVaVeTrang1() {
        FakeCall<PhieuYeuCauMuonPage> cho = FakeCall.cho();
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(2, 1, 2), cho);
        DanhSachPhieuYeuCauViewModel vm = taoVm(ho);
        vm.load();

        vm.refresh();

        UiState<List<PhieuYeuCauMuon>> tt = vm.getDanhSach().getValue();
        assertEquals(UiState.TrangThai.DANG_TAI, tt.getTrangThai());
        assertNotNull(tt.getDuLieu());
        assertEquals(2, tt.getDuLieu().size());
        assertEquals(Integer.valueOf(1), ho.goiTheoTen(DS).get(1).thamSo[0]);
    }

    @Test
    public void UI32_LoiTrangDau_TrangThaiLoiKemLoi() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                DS,
                                FakeCall.traVe(
                                        HoTroXacThuc.<PhieuYeuCauMuonPage>phanHoiLoi(
                                                500, "loi/500-loi-he-thong.json")));
        DanhSachPhieuYeuCauViewModel vm = taoVm(ho);

        vm.load();

        UiState<List<PhieuYeuCauMuon>> tt = vm.getDanhSach().getValue();
        assertEquals(UiState.TrangThai.LOI, tt.getTrangThai());
        assertNotNull(tt.getLoi());
        assertNull(tt.getDuLieu());
    }

    @Test
    public void FA53_TaoPhieuMoi_MoiLanGoiSvToiMoiVaQuyenBinhThuongDuocPhep() {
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
        DanhSachPhieuYeuCauViewModel vm = taoVm(ho);

        vm.chonTaoPhieuMoi();
        Event<CongQuyenMuon.KetQua> lan1 = vm.getKetQuaCong().getValue();
        vm.chonTaoPhieuMoi();
        Event<CongQuyenMuon.KetQua> lan2 = vm.getKetQuaCong().getValue();

        assertEquals(2, ho.goiTheoTen(SV_TOI).size());
        assertTrue(lan1.getContentIfNotHandled().isDuocPhep());
        assertFalse(lan2.getContentIfNotHandled().isDuocPhep());
    }
}
