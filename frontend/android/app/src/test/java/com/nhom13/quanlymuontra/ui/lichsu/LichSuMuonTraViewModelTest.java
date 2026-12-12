package com.nhom13.quanlymuontra.ui.lichsu;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.HoTroLiveData;
import com.nhom13.quanlymuontra.HoTroPhieuMuon;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.data.repository.PhieuMuonRepository;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonTomTat;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonTomTatPage;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.io.IOException;
import java.util.List;
import org.junit.After;
import org.junit.Before;
import org.junit.Test;

/** Logic của SCR-SV-09 (UI-Screens 5.9, FA 5.6): tải, phân trang, làm mới, rỗng và lỗi. */
public class LichSuMuonTraViewModelTest {

    private static final String DS = "svDsPhieuMuon";

    @Before
    public void chuanBi() {
        HoTroLiveData.batDau();
    }

    @After
    public void don() {
        HoTroLiveData.ketThuc();
    }

    private static LichSuMuonTraViewModel taoVm(HoTroTraCuuApi ho) {
        return new LichSuMuonTraViewModel(new PhieuMuonRepository(ho.api()));
    }

    private static FakeCall<PhieuMuonTomTatPage> trang(int tongSo, int trang, int soDong) {
        return FakeCall.traVe(HoTroPhieuMuon.trang(tongSo, trang, soDong));
    }

    @Test
    public void UI59_TrangDau_TaiTrang1KichThuoc20VaGiuThuTuMayChu() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(2, 1, 2));
        LichSuMuonTraViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(Integer.valueOf(1), ho.goiTheoTen(DS).get(0).thamSo[0]);
        assertEquals(Integer.valueOf(20), ho.goiTheoTen(DS).get(0).thamSo[1]);
        UiState<List<PhieuMuonTomTat>> tt = vm.getDanhSach().getValue();
        assertEquals(UiState.TrangThai.THANH_CONG, tt.getTrangThai());
        assertEquals("PM-261128-001000", tt.getDuLieu().get(0).getMaPhieu());
        assertEquals("PM-261128-001001", tt.getDuLieu().get(1).getMaPhieu());
    }

    @Test
    public void UI59_Rong_TrangThaiRongKhongPhaiLoi() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(0, 1, 0));
        LichSuMuonTraViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(UiState.TrangThai.RONG, vm.getDanhSach().getValue().getTrangThai());
    }

    @Test
    public void FA56_XoayManHinhKhongTaiLai_RoiManHinhThiTaiLai() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(1, 1, 1), trang(1, 1, 1));
        LichSuMuonTraViewModel vm = taoVm(ho);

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
        LichSuMuonTraViewModel vm = taoVm(ho);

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
                                FakeCall.<PhieuMuonTomTatPage>nem(new IOException("mat mang")),
                                trang(25, 2, 5));
        LichSuMuonTraViewModel vm = taoVm(ho);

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
                                FakeCall.<PhieuMuonTomTatPage>nem(new IOException("mat mang")),
                                trang(1, 1, 1));
        LichSuMuonTraViewModel vm = taoVm(ho);

        vm.load();

        UiState<List<PhieuMuonTomTat>> tt = vm.getDanhSach().getValue();
        assertEquals(UiState.TrangThai.LOI, tt.getTrangThai());
        assertEquals(ApiError.Loai.MANG, tt.getLoi().getLoai());

        vm.refresh();

        assertEquals(UiState.TrangThai.THANH_CONG, vm.getDanhSach().getValue().getTrangThai());
    }

    @Test
    public void FA56_PhanHoiMuonCuaLanTaiTruocBiBo() {
        FakeCall<PhieuMuonTomTatPage> cu = FakeCall.cho();
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, cu, trang(1, 1, 1));
        LichSuMuonTraViewModel vm = taoVm(ho);

        vm.load();
        vm.refresh();
        cu.hoanTat(HoTroPhieuMuon.trang(5, 1, 5));

        assertEquals(1, vm.getDanhSach().getValue().getDuLieu().size());
        assertTrue(cu.daGoi());
    }
}
