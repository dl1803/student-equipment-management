package com.nhom13.quanlymuontra.ui.lichsu;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNotSame;
import static org.junit.Assert.assertSame;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.HoTroLiveData;
import com.nhom13.quanlymuontra.HoTroPhieuMuon;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.HoTroXacThuc;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.data.repository.PhieuMuonRepository;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonSV;
import java.io.IOException;
import org.junit.After;
import org.junit.Before;
import org.junit.Test;

/**
 * Logic của SCR-SV-10 (UI-Screens 5.10, FA 3.9, 5.6, 5.7): tải, lỗi 403/404, tải lại vì ảnh hết hạn
 * đúng một lần.
 */
public class ChiTietPhieuMuonViewModelTest {

    private static final String CT = "svChiTietPhieuMuon";

    @Before
    public void chuanBi() {
        HoTroLiveData.batDau();
    }

    @After
    public void don() {
        HoTroLiveData.ketThuc();
    }

    private static ChiTietPhieuMuonViewModel taoVm(HoTroTraCuuApi ho) {
        ChiTietPhieuMuonViewModel vm =
                new ChiTietPhieuMuonViewModel(new PhieuMuonRepository(ho.api()));
        vm.khoiTao(HoTroPhieuMuon.MA_PHIEU);
        return vm;
    }

    private static FakeCall<PhieuMuonSV> ok() {
        return FakeCall.traVe(HoTroPhieuMuon.phanHoiChiTiet(HoTroPhieuMuon.phieuChuaTra()));
    }

    @Test
    public void UI510_Tai_GoiDungMaPhieuVaCoDuLieu() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(CT, ok());
        ChiTietPhieuMuonViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(HoTroPhieuMuon.MA_PHIEU, ho.goiTheoTen(CT).get(0).thamSo[0]);
        UiState<PhieuMuonSV> tt = vm.getChiTiet().getValue();
        assertEquals(UiState.TrangThai.THANH_CONG, tt.getTrangThai());
        assertEquals(HoTroPhieuMuon.MA_PHIEU, tt.getDuLieu().getMaPhieu());
    }

    @Test
    public void FA56_XoayManHinhKhongTaiLai_RoiManHinhThiTaiLai() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(CT, ok(), ok());
        ChiTietPhieuMuonViewModel vm = taoVm(ho);

        vm.load();
        vm.load();
        assertEquals(1, ho.goiTheoTen(CT).size());
        vm.danhDauCanTaiLai();
        vm.load();

        assertEquals(2, ho.goiTheoTen(CT).size());
    }

    @Test
    public void UI510_Loi403Va404_GiuStatusVaMaLoi() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                CT,
                                FakeCall.traVe(
                                        HoTroXacThuc.<PhieuMuonSV>phanHoiLoi(
                                                403, "loi/403-khong-du-quyen.json")),
                                FakeCall.traVe(
                                        HoTroXacThuc.<PhieuMuonSV>phanHoiLoi(
                                                404, "loi/404-khong-tim-thay.json")));
        ChiTietPhieuMuonViewModel vm = taoVm(ho);

        vm.load();
        UiState<PhieuMuonSV> a = vm.getChiTiet().getValue();
        vm.refresh();
        UiState<PhieuMuonSV> b = vm.getChiTiet().getValue();

        assertEquals(UiState.TrangThai.LOI, a.getTrangThai());
        assertTrue(ChiTietPhieuMuonTrinhBay.laKhongDuQuyen(a.getLoi()));
        assertEquals(UiState.TrangThai.LOI, b.getTrangThai());
        assertEquals(Integer.valueOf(404), b.getLoi().getStatus());
        assertEquals("KHONG_TIM_THAY", b.getLoi().getMaLoi());
    }

    @Test
    public void FA57_BaoLoiAnh_TaiLaiDungMotLanRoiDung() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(CT, ok(), ok(), ok());
        ChiTietPhieuMuonViewModel vm = taoVm(ho);

        vm.load();
        PhieuMuonSV truoc = vm.getChiTiet().getValue().getDuLieu();
        vm.baoLoiAnh();
        PhieuMuonSV sau = vm.getChiTiet().getValue().getDuLieu();
        vm.baoLoiAnh();
        vm.baoLoiAnh();

        assertEquals(2, ho.goiTheoTen(CT).size());
        assertNotSame(truoc, sau);
        assertEquals(UiState.TrangThai.THANH_CONG, vm.getChiTiet().getValue().getTrangThai());
    }

    @Test
    public void FA57_BaoLoiAnh_BoQuaKhiDangTaiHoacChuaCoDuLieu() {
        FakeCall<PhieuMuonSV> dangCho = FakeCall.cho();
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(CT, dangCho, ok());
        ChiTietPhieuMuonViewModel vm = taoVm(ho);

        vm.baoLoiAnh();
        vm.load();
        vm.baoLoiAnh();

        assertEquals(1, ho.goiTheoTen(CT).size());
        dangCho.hoanTat(HoTroPhieuMuon.phanHoiChiTiet(HoTroPhieuMuon.phieuChuaTra()));
        vm.baoLoiAnh();
        assertEquals(2, ho.goiTheoTen(CT).size());
    }

    @Test
    public void FA57_LamMoiChuDongCapLaiLuotTaiLaiVIAnh() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(CT, ok(), ok(), ok(), ok());
        ChiTietPhieuMuonViewModel vm = taoVm(ho);

        vm.load();
        vm.baoLoiAnh();
        vm.baoLoiAnh();
        assertEquals(2, ho.goiTheoTen(CT).size());
        vm.refresh();
        vm.baoLoiAnh();

        assertEquals(4, ho.goiTheoTen(CT).size());
    }

    @Test
    public void FA57_TaiLaiVIAnhThatBai_LaLoiVaKhongTuLap() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                CT,
                                ok(),
                                FakeCall.<PhieuMuonSV>nem(new IOException("mat mang")),
                                ok());
        ChiTietPhieuMuonViewModel vm = taoVm(ho);

        vm.load();
        PhieuMuonSV truoc = vm.getChiTiet().getValue().getDuLieu();
        vm.baoLoiAnh();
        vm.baoLoiAnh();

        assertEquals(UiState.TrangThai.LOI, vm.getChiTiet().getValue().getTrangThai());
        assertSame(truoc, vm.getChiTiet().getValue().getDuLieu());
        assertEquals(2, ho.goiTheoTen(CT).size());
    }

    @Test
    public void FA56_PhanHoiMuonCuaLanTaiTruocBiBo() {
        FakeCall<PhieuMuonSV> cu = FakeCall.cho();
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(CT, cu, ok());
        ChiTietPhieuMuonViewModel vm = taoVm(ho);

        vm.load();
        vm.refresh();
        cu.hoanTat(
                HoTroPhieuMuon.phanHoiChiTiet(
                        HoTroPhieuMuon.phieu("QUA_HAN", null, null, null, null, null)));

        assertEquals("DANG_MUON", vm.getChiTiet().getValue().getDuLieu().getTrangThai());
    }
}
