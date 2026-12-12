package com.nhom13.quanlymuontra.ui.bienban;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.HoTroLiveData;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.HoTroViPham;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.data.repository.ViPhamRepository;
import com.nhom13.quanlymuontra.generated.model.BienBanViPham;
import com.nhom13.quanlymuontra.generated.model.BienBanViPhamPage;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.io.IOException;
import java.util.List;
import org.junit.After;
import org.junit.Before;
import org.junit.Test;

/**
 * Logic của SCR-SV-11 (UI-Screens 5.11, FA 5.6): tải, phân trang, làm mới, rỗng, lỗi và mở rộng các
 * khoản.
 */
public class BienBanPhiPhatViewModelTest {

    private static final String DS = "svDsBienBanViPham";

    @Before
    public void chuanBi() {
        HoTroLiveData.batDau();
    }

    @After
    public void don() {
        HoTroLiveData.ketThuc();
    }

    private static BienBanPhiPhatViewModel taoVm(HoTroTraCuuApi ho) {
        return new BienBanPhiPhatViewModel(new ViPhamRepository(ho.api()));
    }

    private static FakeCall<BienBanViPhamPage> trang(int tongSo, int trang, int soDong) {
        return FakeCall.traVe(HoTroViPham.trangBienBan(tongSo, trang, soDong));
    }

    @Test
    public void UI511_TrangDau_TaiTrang1KichThuoc20VaGiuThuTuMayChu() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(2, 1, 2));
        BienBanPhiPhatViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(Integer.valueOf(1), ho.goiTheoTen(DS).get(0).thamSo[0]);
        assertEquals(Integer.valueOf(20), ho.goiTheoTen(DS).get(0).thamSo[1]);
        UiState<List<BienBanViPham>> tt = vm.getDanhSach().getValue();
        assertEquals(UiState.TrangThai.THANH_CONG, tt.getTrangThai());
        assertEquals("BB-261128-001000", tt.getDuLieu().get(0).getMaBienBan());
        assertEquals("BB-261128-001001", tt.getDuLieu().get(1).getMaBienBan());
    }

    @Test
    public void UI511_Rong_TrangThaiRongKhongPhaiLoi() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(0, 1, 0));
        BienBanPhiPhatViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(UiState.TrangThai.RONG, vm.getDanhSach().getValue().getTrangThai());
    }

    @Test
    public void FA56_XoayManHinhKhongTaiLai_RoiManHinhThiTaiLai() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(1, 1, 1), trang(1, 1, 1));
        BienBanPhiPhatViewModel vm = taoVm(ho);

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
        BienBanPhiPhatViewModel vm = taoVm(ho);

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
                                FakeCall.<BienBanViPhamPage>nem(new IOException("mat mang")),
                                trang(25, 2, 5));
        BienBanPhiPhatViewModel vm = taoVm(ho);

        vm.load();
        vm.taiThemTrang();

        assertEquals(TrangThaiTaiThem.LOI, vm.getTaiThem().getValue());
        assertEquals(20, vm.getDanhSach().getValue().getDuLieu().size());

        vm.thuLaiTaiThem();

        assertEquals(25, vm.getDanhSach().getValue().getDuLieu().size());
        assertEquals(TrangThaiTaiThem.KHONG, vm.getTaiThem().getValue());
    }

    @Test
    public void FA56_LoiTrangDau_LaTrangThaiLoiVaThuLaiBangRefresh() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                DS,
                                FakeCall.<BienBanViPhamPage>nem(new IOException("mat mang")),
                                trang(1, 1, 1));
        BienBanPhiPhatViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(UiState.TrangThai.LOI, vm.getDanhSach().getValue().getTrangThai());

        vm.refresh();

        assertEquals(UiState.TrangThai.THANH_CONG, vm.getDanhSach().getValue().getTrangThai());
        assertEquals(1, vm.getDanhSach().getValue().getDuLieu().size());
    }

    @Test
    public void UI511_DoiMoRong_MoRoiAnTheoMaBienBan() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(1, 1, 1));
        BienBanPhiPhatViewModel vm = taoVm(ho);
        vm.load();

        assertTrue(vm.getDaMoRong().getValue().isEmpty());
        vm.doiMoRong("BB-261128-001000");
        assertTrue(vm.getDaMoRong().getValue().contains("BB-261128-001000"));
        vm.doiMoRong("BB-261128-001000");
        assertFalse(vm.getDaMoRong().getValue().contains("BB-261128-001000"));
    }

    @Test
    public void UI511_LamMoi_GiuTrangThaiMoRong() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(1, 1, 1), trang(1, 1, 1));
        BienBanPhiPhatViewModel vm = taoVm(ho);
        vm.load();
        vm.doiMoRong("BB-261128-001000");

        vm.refresh();

        assertTrue(vm.getDaMoRong().getValue().contains("BB-261128-001000"));
    }
}
