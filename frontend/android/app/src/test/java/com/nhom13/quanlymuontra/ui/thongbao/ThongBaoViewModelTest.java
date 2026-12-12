package com.nhom13.quanlymuontra.ui.thongbao;

import static org.junit.Assert.assertEquals;

import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.HoTroLiveData;
import com.nhom13.quanlymuontra.HoTroThongBao;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.data.repository.ThongBaoRepository;
import com.nhom13.quanlymuontra.generated.model.ThongBao;
import com.nhom13.quanlymuontra.generated.model.ThongBaoPage;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.io.IOException;
import java.util.List;
import org.junit.After;
import org.junit.Before;
import org.junit.Test;

/** Logic của SCR-SV-13 (UI-Screens 5.13, FA 5.6): tải, phân trang, làm mới, rỗng và lỗi. */
public class ThongBaoViewModelTest {

    private static final String DS = "svDsThongBao";

    @Before
    public void chuanBi() {
        HoTroLiveData.batDau();
    }

    @After
    public void don() {
        HoTroLiveData.ketThuc();
    }

    private static ThongBaoViewModel taoVm(HoTroTraCuuApi ho) {
        return new ThongBaoViewModel(new ThongBaoRepository(ho.api()));
    }

    private static FakeCall<ThongBaoPage> trang(int tongSo, int trang, int soDong) {
        return FakeCall.traVe(HoTroThongBao.trang(tongSo, trang, soDong));
    }

    @Test
    public void UI513_TrangDau_TaiTrang1KichThuoc20VaGiuThuTuMayChu() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(2, 1, 2));
        ThongBaoViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(Integer.valueOf(1), ho.goiTheoTen(DS).get(0).thamSo[0]);
        assertEquals(Integer.valueOf(20), ho.goiTheoTen(DS).get(0).thamSo[1]);
        UiState<List<ThongBao>> tt = vm.getDanhSach().getValue();
        assertEquals(UiState.TrangThai.THANH_CONG, tt.getTrangThai());
        assertEquals(
                "00000000-0000-0000-0000-000000001000",
                tt.getDuLieu().get(0).getMaThongBao().toString());
        assertEquals(
                "00000000-0000-0000-0000-000000001001",
                tt.getDuLieu().get(1).getMaThongBao().toString());
    }

    @Test
    public void UI513_Rong_TrangThaiRongKhongPhaiLoi() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(0, 1, 0));
        ThongBaoViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(UiState.TrangThai.RONG, vm.getDanhSach().getValue().getTrangThai());
    }

    @Test
    public void FA56_XoayManHinhKhongTaiLai_RoiManHinhThiTaiLai() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(1, 1, 1), trang(1, 1, 1));
        ThongBaoViewModel vm = taoVm(ho);

        vm.load();
        vm.load();
        assertEquals(1, ho.goiTheoTen(DS).size());
        vm.danhDauCanTaiLai();
        vm.load();

        assertEquals(2, ho.goiTheoTen(DS).size());
    }

    @Test
    public void FA56_LamMoi_TaiLaiTuTrang1() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(25, 1, 20), trang(25, 1, 20));
        ThongBaoViewModel vm = taoVm(ho);

        vm.load();
        vm.refresh();

        assertEquals(2, ho.goiTheoTen(DS).size());
        assertEquals(Integer.valueOf(1), ho.goiTheoTen(DS).get(1).thamSo[0]);
        assertEquals(20, vm.getDanhSach().getValue().getDuLieu().size());
    }

    @Test
    public void FA56_TaiThem_ChoDenDuTongSoRoiKhongGoiThem() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(25, 1, 20), trang(25, 2, 5));
        ThongBaoViewModel vm = taoVm(ho);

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
                                FakeCall.<ThongBaoPage>nem(new IOException("mat mang")),
                                trang(25, 2, 5));
        ThongBaoViewModel vm = taoVm(ho);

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
                                FakeCall.<ThongBaoPage>nem(new IOException("mat mang")),
                                trang(1, 1, 1));
        ThongBaoViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(UiState.TrangThai.LOI, vm.getDanhSach().getValue().getTrangThai());

        vm.refresh();

        assertEquals(UiState.TrangThai.THANH_CONG, vm.getDanhSach().getValue().getTrangThai());
        assertEquals(1, vm.getDanhSach().getValue().getDuLieu().size());
    }
}
