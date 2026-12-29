package com.nhom13.quanlymuontra.ui.dangkycho;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.HoTroDangKyCho;
import com.nhom13.quanlymuontra.HoTroLiveData;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.HoTroXacThuc;
import com.nhom13.quanlymuontra.data.model.Event;
import com.nhom13.quanlymuontra.data.repository.DangKyChoRepository;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import com.nhom13.quanlymuontra.generated.model.DangKyChoRequest;
import com.nhom13.quanlymuontra.ui.dangkycho.TrinhBayLoiDangKyCho.PhanLoai;
import java.io.IOException;
import java.util.UUID;
import org.junit.After;
import org.junit.Before;
import org.junit.Test;
import retrofit2.Response;

/**
 * Gửi một đăng ký chờ dùng chung cho SCR-SV-03 và SCR-SV-04: kết quả, chống gửi trùng, chưa xác
 * định (FA 3.11).
 */
public class GuiDangKyChoTest {

    private static final String GUI = "svDangKyCho";
    private static final UUID PHONG = UUID.fromString(HoTroDangKyCho.MA_PHONG);
    private static final UUID LOAI = UUID.fromString(HoTroDangKyCho.MA_LOAI);

    @Before
    public void chuanBi() {
        HoTroLiveData.batDau();
    }

    @After
    public void don() {
        HoTroLiveData.ketThuc();
    }

    private static GuiDangKyCho tao(HoTroTraCuuApi ho) {
        return new GuiDangKyCho(new DangKyChoRepository(ho.api()));
    }

    private static GuiDangKyCho.KetQua ketQua(GuiDangKyCho gui) {
        Event<GuiDangKyCho.KetQua> suKien = gui.getKetQua().getValue();
        assertNotNull(suKien);
        return suKien.getContentIfNotHandled();
    }

    @Test
    public void UI53_ThanhCong_GuiDungPhongVaLoaiRoiPhatDangKyCho() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(GUI, FakeCall.traVe(HoTroDangKyCho.phanHoi("DANG_CHO", 2, null)));
        GuiDangKyCho gui = tao(ho);

        assertTrue(gui.gui(PHONG, LOAI));

        DangKyChoRequest daGui = (DangKyChoRequest) ho.goiTheoTen(GUI).get(0).thamSo[0];
        assertEquals(PHONG, daGui.getMaPhong());
        assertEquals(LOAI, daGui.getMaLoai());
        GuiDangKyCho.KetQua kq = ketQua(gui);
        assertTrue(kq.laThanhCong());
        assertEquals(HoTroDangKyCho.MA, kq.getDangKyCho().getMaDangKy());
        assertNull(kq.getLoi());
        assertFalse(gui.getDangGui().getValue());
    }

    @Test
    public void FA311_DangGui_BamLanHaiBiBoQuaVaChiGoiMotLan() {
        FakeCall<DangKyCho> cho = FakeCall.cho();
        HoTroTraCuuApi ho = new HoTroTraCuuApi().chuanBi(GUI, cho);
        GuiDangKyCho gui = tao(ho);

        assertTrue(gui.gui(PHONG, LOAI));
        assertTrue(gui.getDangGui().getValue());
        assertFalse(gui.gui(PHONG, LOAI));
        assertEquals(1, ho.goiTheoTen(GUI).size());

        cho.hoanTat(HoTroDangKyCho.phanHoi("DANG_CHO", 1, null));

        assertFalse(gui.getDangGui().getValue());
        assertTrue(ketQua(gui).laThanhCong());
    }

    @Test
    public void UI53_Loi422ConHang_PhanLoaiConHangVaChoGuiLai() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                GUI,
                                FakeCall.traVe(
                                        HoTroXacThuc.<DangKyCho>phanHoiLoi(
                                                422, "loi/422-con-hang-khong-dang-ky-cho.json")),
                                FakeCall.traVe(HoTroDangKyCho.phanHoi("DANG_CHO", 1, null)));
        GuiDangKyCho gui = tao(ho);

        gui.gui(PHONG, LOAI);

        GuiDangKyCho.KetQua loi = ketQua(gui);
        assertFalse(loi.laThanhCong());
        assertEquals(PhanLoai.CON_HANG, loi.getLoi().getPhanLoai());
        // Lỗi nghiệp vụ không khóa gửi lại.
        assertTrue(gui.gui(PHONG, LOAI));
        assertEquals(2, ho.goiTheoTen(GUI).size());
    }

    @Test
    public void UI53_Loi422BiKhoa_PhanLoaiBiKhoaQuyenMuon() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                GUI,
                                FakeCall.traVe(
                                        HoTroXacThuc.<DangKyCho>phanHoiLoi(
                                                422, "loi/422-sv-bi-khoa-quyen-muon.json")));
        GuiDangKyCho gui = tao(ho);

        gui.gui(PHONG, LOAI);

        assertEquals(PhanLoai.BI_KHOA_QUYEN_MUON, ketQua(gui).getLoi().getPhanLoai());
    }

    @Test
    public void UI53_Loi409DaDangKyCho_PhanLoaiDaDangKyChoVaKhongKhoaGuiLai() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                GUI,
                                FakeCall.traVe(
                                        HoTroXacThuc.<DangKyCho>phanHoiLoi(
                                                409, "loi/409-da-dang-ky-cho.json")),
                                FakeCall.traVe(HoTroDangKyCho.phanHoi("DANG_CHO", 1, null)));
        GuiDangKyCho gui = tao(ho);

        gui.gui(PHONG, LOAI);

        GuiDangKyCho.KetQua loi = ketQua(gui);
        assertFalse(loi.laThanhCong());
        assertEquals(PhanLoai.DA_DANG_KY_CHO, loi.getLoi().getPhanLoai());
        assertFalse(gui.getDangGui().getValue());
        assertTrue(gui.gui(PHONG, LOAI));
        assertEquals(2, ho.goiTheoTen(GUI).size());
    }

    @Test
    public void FA311_MatMang_ChuaXacDinhVaKhongChoGuiLaiCuaDenKhiChoPhep() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                GUI,
                                FakeCall.nem(new IOException("mất mạng")),
                                FakeCall.traVe(HoTroDangKyCho.phanHoi("DANG_CHO", 1, null)));
        GuiDangKyCho gui = tao(ho);

        gui.gui(PHONG, LOAI);

        assertEquals(PhanLoai.CHUA_XAC_DINH, ketQua(gui).getLoi().getPhanLoai());
        assertFalse(gui.gui(PHONG, LOAI));
        assertEquals(1, ho.goiTheoTen(GUI).size());

        gui.choPhepGuiLai();

        assertTrue(gui.gui(PHONG, LOAI));
        assertEquals(2, ho.goiTheoTen(GUI).size());
        assertTrue(ketQua(gui).laThanhCong());
    }

    @Test
    public void FA311_Phan2xxKhongCoThan_LaChuaXacDinhVaKhoaGuiLai() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(GUI, FakeCall.traVe(Response.<DangKyCho>success(null)));
        GuiDangKyCho gui = tao(ho);

        gui.gui(PHONG, LOAI);

        GuiDangKyCho.KetQua kq = ketQua(gui);
        assertFalse(kq.laThanhCong());
        assertEquals(PhanLoai.CHUA_XAC_DINH, kq.getLoi().getPhanLoai());
        assertFalse(gui.gui(PHONG, LOAI));
    }
}
