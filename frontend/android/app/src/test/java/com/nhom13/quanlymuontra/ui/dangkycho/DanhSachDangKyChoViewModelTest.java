package com.nhom13.quanlymuontra.ui.dangkycho;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.BoHenGioGia;
import com.nhom13.quanlymuontra.DongHoGia;
import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.HoTroDangKyCho;
import com.nhom13.quanlymuontra.HoTroLiveData;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.HoTroXacThuc;
import com.nhom13.quanlymuontra.data.model.Event;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.data.repository.DangKyChoRepository;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import com.nhom13.quanlymuontra.generated.model.DangKyChoPage;
import com.nhom13.quanlymuontra.ui.dangkycho.TrinhBayLoiDangKyCho.PhanLoai;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.io.IOException;
import java.time.Instant;
import java.util.List;
import org.junit.After;
import org.junit.Before;
import org.junit.Test;

/** Logic của SCR-SV-08 (UI-Screens 5.8, FA 5.6, ĐX-FA-18): tải, phân trang, rời danh sách, lỗi và chuỗi tải lại. */
public class DanhSachDangKyChoViewModelTest {

    private static final String DS = "svDsDangKyCho";
    private static final String ROI = "svRoiDangKyCho";
    private static final Instant BAY_GIO = Instant.parse("2026-11-30T03:00:00Z");
    private static final String HAN_DA_QUA = "2026-11-30T02:59:00Z";
    private static final String HAN_CON = "2026-11-30T03:30:00Z";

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

    private DanhSachDangKyChoViewModel taoVm(HoTroTraCuuApi ho) {
        return new DanhSachDangKyChoViewModel(new DangKyChoRepository(ho.api()), boHenGio, dongHo);
    }

    private static FakeCall<DangKyChoPage> trang(int tongSo, int trang, int soDong) {
        return FakeCall.traVe(HoTroDangKyCho.trang(tongSo, trang, soDong));
    }

    private static FakeCall<DangKyChoPage> motDong(String trangThai, String han) {
        return FakeCall.traVe(
                HoTroDangKyCho.trangCo(
                        1,
                        1,
                        HoTroDangKyCho.dong(HoTroDangKyCho.MA, trangThai, null, han)));
    }

    private static FakeCall<DangKyCho> roiThanhCong() {
        return FakeCall.traVe(HoTroDangKyCho.phanHoi("DA_HUY", null, null));
    }

    private static DangKyCho dongDau(DanhSachDangKyChoViewModel vm) {
        return vm.getDanhSach().getValue().getDuLieu().get(0);
    }

    // ---------------------------------------------------------------- tải

    @Test
    public void UI58_TrangDau_TaiTrang1KichThuoc20VaGiuThuTuMayChu() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(2, 1, 2));
        DanhSachDangKyChoViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(Integer.valueOf(1), ho.goiTheoTen(DS).get(0).thamSo[0]);
        assertEquals(Integer.valueOf(20), ho.goiTheoTen(DS).get(0).thamSo[1]);
        UiState<List<DangKyCho>> tt = vm.getDanhSach().getValue();
        assertEquals(UiState.TrangThai.THANH_CONG, tt.getTrangThai());
        assertEquals("DK-261130-001000", tt.getDuLieu().get(0).getMaDangKy());
        assertEquals("DK-261130-001001", tt.getDuLieu().get(1).getMaDangKy());
    }

    @Test
    public void UI58_Rong_TrangThaiRongKhongPhaiLoi() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(0, 1, 0));
        DanhSachDangKyChoViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(UiState.TrangThai.RONG, vm.getDanhSach().getValue().getTrangThai());
    }

    @Test
    public void UI58_LoiMang_TrangThaiLoi() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi().chuanBi(DS, FakeCall.nem(new IOException("mất mạng")));
        DanhSachDangKyChoViewModel vm = taoVm(ho);

        vm.load();

        assertEquals(UiState.TrangThai.LOI, vm.getDanhSach().getValue().getTrangThai());
        assertNotNull(vm.getDanhSach().getValue().getLoi());
    }

    @Test
    public void FA56_XoayManHinhKhongTaiLai_RoiManHinhThiTaiLai() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, trang(1, 1, 1), trang(1, 1, 1));
        DanhSachDangKyChoViewModel vm = taoVm(ho);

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
        DanhSachDangKyChoViewModel vm = taoVm(ho);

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
                                FakeCall.nem(new IOException("mất mạng")),
                                trang(25, 2, 5));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();

        vm.taiThemTrang();
        assertEquals(TrangThaiTaiThem.LOI, vm.getTaiThem().getValue());
        assertEquals(20, vm.getDanhSach().getValue().getDuLieu().size());
        vm.thuLaiTaiThem();

        assertEquals(25, vm.getDanhSach().getValue().getDuLieu().size());
    }

    // ---------------------------------------------------------------- rời danh sách

    @Test
    public void UI58_YeuCauRoi_DangChoVaDaThongBaoPhatSuKienXacNhan_DongKhacBoQua() {
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(DS, motDong("DANG_CHO", null));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();

        vm.yeuCauRoi(dongDau(vm));

        Event<DangKyCho> suKien = vm.getYeuCauXacNhanRoi().getValue();
        assertNotNull(suKien);
        assertEquals(HoTroDangKyCho.MA, suKien.getContentIfNotHandled().getMaDangKy());
        assertTrue(ho.goiTheoTen(ROI).isEmpty());

        DangKyCho daNhan = HoTroDangKyCho.dong(HoTroDangKyCho.MA, "DA_NHAN", null, null);
        DanhSachDangKyChoViewModel vm2 = taoVm(new HoTroTraCuuApi());
        vm2.yeuCauRoi(daNhan);
        assertNull(vm2.getYeuCauXacNhanRoi().getValue());
    }

    @Test
    public void UI58_XacNhanRoi_ThanhCong_GoiApiDungMaTaiLaiVaDongHop() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(DS, motDong("DANG_CHO", null), trang(0, 1, 0))
                        .chuanBi(ROI, roiThanhCong());
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();
        vm.yeuCauRoi(dongDau(vm));

        assertTrue(vm.xacNhanRoi());

        assertEquals(HoTroDangKyCho.MA, ho.goiTheoTen(ROI).get(0).thamSo[0]);
        assertEquals(2, ho.goiTheoTen(DS).size());
        assertEquals(Integer.valueOf(1), ho.goiTheoTen(DS).get(1).thamSo[0]);
        assertEquals(UiState.TrangThai.RONG, vm.getDanhSach().getValue().getTrangThai());
        assertNotNull(vm.getDongHopXacNhan().getValue());
        assertNull(vm.getThongBao().getValue());
    }

    @Test
    public void FA311_BamXacNhanHaiLan_ChiGoiRoiMotLan() {
        FakeCall<DangKyCho> cho = FakeCall.cho();
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(DS, motDong("DANG_CHO", null), trang(0, 1, 0))
                        .chuanBi(ROI, cho);
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();
        vm.yeuCauRoi(dongDau(vm));

        assertTrue(vm.xacNhanRoi());
        assertFalse(vm.xacNhanRoi());
        assertEquals(1, ho.goiTheoTen(ROI).size());

        cho.hoanTat(HoTroDangKyCho.phanHoi("DA_HUY", null, null));
        assertEquals(2, ho.goiTheoTen(DS).size());
    }

    @Test
    public void UI58_XacNhanRoi_KhongCoYeuCauTruoc_TraFalse() {
        DanhSachDangKyChoViewModel vm = taoVm(new HoTroTraCuuApi());

        assertFalse(vm.xacNhanRoi());
    }

    @Test
    public void UI58_Roi409_BaoDaThayDoiVaTaiLaiKhongTuGoiLai() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(DS, motDong("DANG_CHO", null), motDong("DA_THONG_BAO", HAN_CON))
                        .chuanBi(
                                ROI,
                                FakeCall.traVe(
                                        HoTroXacThuc.<DangKyCho>phanHoiLoi(
                                                409, "loi/409-trang-thai-khong-hop-le.json")));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();
        vm.yeuCauRoi(dongDau(vm));

        vm.xacNhanRoi();

        assertEquals(PhanLoai.DA_THAY_DOI, vm.getThongBao().getValue().getPhanLoai());
        assertEquals(1, ho.goiTheoTen(ROI).size());
        assertEquals(2, ho.goiTheoTen(DS).size());
        assertEquals("DA_THONG_BAO", dongDau(vm).getTrangThai());
        assertNotNull(vm.getDongHopXacNhan().getValue());
    }

    @Test
    public void UI58_Roi429_BaoQuaNhieuKhongTaiLai() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(DS, motDong("DANG_CHO", null))
                        .chuanBi(
                                ROI,
                                FakeCall.traVe(
                                        HoTroXacThuc.<DangKyCho>phanHoiLoi(
                                                429, "loi/429-qua-nhieu-yeu-cau.json")));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();
        vm.yeuCauRoi(dongDau(vm));

        vm.xacNhanRoi();

        assertEquals(PhanLoai.QUA_NHIEU_YEU_CAU, vm.getThongBao().getValue().getPhanLoai());
        assertEquals(1, ho.goiTheoTen(DS).size());
    }

    @Test
    public void FA311_RoiMatMang_ChuaXacDinhTaiLaiVaChanRoiLaiChoDenKhiTaiXong() {
        FakeCall<DangKyChoPage> taiLai = FakeCall.cho();
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(DS, motDong("DANG_CHO", null), taiLai)
                        .chuanBi(ROI, FakeCall.nem(new IOException("mất mạng")));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();
        DangKyCho dong = dongDau(vm);
        vm.yeuCauRoi(dong);

        vm.xacNhanRoi();

        assertEquals(PhanLoai.CHUA_XAC_DINH, vm.getThongBao().getValue().getPhanLoai());
        assertEquals(2, ho.goiTheoTen(DS).size());
        // Đang chờ kết quả tải lại: chưa cho rời lại.
        vm.getYeuCauXacNhanRoi().getValue().getContentIfNotHandled();
        vm.yeuCauRoi(dong);
        assertNull(vm.getYeuCauXacNhanRoi().getValue().getContentIfNotHandled());
        assertFalse(vm.xacNhanRoi());
        assertEquals(1, ho.goiTheoTen(ROI).size());

        taiLai.hoanTat(HoTroDangKyCho.trangCo(1, 1, dong));
        vm.yeuCauRoi(dong);

        assertNotNull(vm.getYeuCauXacNhanRoi().getValue().getContentIfNotHandled());
    }

    @Test
    public void UI58_LamMoiThuCong_XoaThongBaoLoiCu() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(DS, motDong("DANG_CHO", null), motDong("DANG_CHO", null), trang(0, 1, 0))
                        .chuanBi(
                                ROI,
                                FakeCall.traVe(
                                        HoTroXacThuc.<DangKyCho>phanHoiLoi(
                                                409, "loi/409-trang-thai-khong-hop-le.json")));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();
        vm.yeuCauRoi(dongDau(vm));
        vm.xacNhanRoi();
        assertNotNull(vm.getThongBao().getValue());

        vm.refresh();

        assertNull(vm.getThongBao().getValue());
    }

    // ---------------------------------------------------------------- chuỗi tải lại khi bộ đếm về 0

    @Test
    public void DAFA18_VeKhongKhiChuaHetHan_KhongTaiLai() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi().chuanBi(DS, motDong("DA_THONG_BAO", HAN_CON));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();

        vm.veKhong();

        assertEquals(1, ho.goiTheoTen(DS).size());
        assertFalse(vm.getDangCapNhatSauVeKhong().getValue());
    }

    @Test
    public void DAFA18_VeKhong_LanDauChayNgayCacLanSauCach10GiayVaDungSauSauLan() {
        // 1 lần tải mở màn hình + đúng 6 lần tải lại; lần gọi thứ 8 sẽ ném AssertionError vì chưa chuẩn bị.
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                DS,
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();
        assertEquals(1, ho.goiTheoTen(DS).size());

        vm.veKhong();

        assertEquals(2, ho.goiTheoTen(DS).size());
        assertTrue(vm.getDangCapNhatSauVeKhong().getValue());
        for (int lan = 2; lan <= 6; lan++) {
            assertEquals(1, boHenGio.soViecConHieuLuc());
            assertEquals(10_000L, boHenGio.doTreCuoi());
            boHenGio.chayViecConHieuLuc();
            assertEquals(1 + lan, ho.goiTheoTen(DS).size());
        }
        assertEquals(7, ho.goiTheoTen(DS).size());
        assertEquals(0, boHenGio.soViecConHieuLuc());
        assertFalse(vm.getDangCapNhatSauVeKhong().getValue());
        // Fragment vẫn gọi veKhong mỗi nhịp: không bắt đầu chuỗi mới cho tới khi làm mới thủ công.
        vm.veKhong();
        vm.veKhong();
        assertEquals(7, ho.goiTheoTen(DS).size());
    }

    @Test
    public void DAFA18_VeKhongGoiLapKhiChuoiDangChay_ChiMotChuoi() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                DS,
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();

        vm.veKhong();
        vm.veKhong();
        vm.veKhong();

        assertEquals(2, ho.goiTheoTen(DS).size());
        assertEquals(1, boHenGio.soViecConHieuLuc());
    }

    @Test
    public void DAFA18_TrangThaiDoiSangDaNhan_ChuoiDungKhongHenThem() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                DS,
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_NHAN", null));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();

        vm.veKhong();

        assertEquals("DA_NHAN", dongDau(vm).getTrangThai());
        assertEquals(0, boHenGio.soViecConHieuLuc());
        assertFalse(vm.getDangCapNhatSauVeKhong().getValue());
    }

    @Test
    public void DAFA18_HuyChuoiTaiLai_BoLichHenVaTatChiBaoCapNhat() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                DS,
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();
        vm.veKhong();
        assertEquals(1, boHenGio.soViecConHieuLuc());

        vm.huyChuoiTaiLai();

        assertEquals(0, boHenGio.soViecConHieuLuc());
        assertFalse(vm.getDangCapNhatSauVeKhong().getValue());
    }

    @Test
    public void DAFA18_LamMoiThuCongSauHetLuot_ChoPhepChuoiMoi() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                DS,
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA),
                                motDong("DA_THONG_BAO", HAN_DA_QUA));
        DanhSachDangKyChoViewModel vm = taoVm(ho);
        vm.load();
        vm.veKhong();
        for (int lan = 2; lan <= 6; lan++) {
            boHenGio.chayViecConHieuLuc();
        }
        assertEquals(7, ho.goiTheoTen(DS).size());

        vm.refresh();
        assertEquals(8, ho.goiTheoTen(DS).size());
        vm.veKhong();

        assertEquals(9, ho.goiTheoTen(DS).size());
        assertTrue(vm.getDangCapNhatSauVeKhong().getValue());
    }
}
