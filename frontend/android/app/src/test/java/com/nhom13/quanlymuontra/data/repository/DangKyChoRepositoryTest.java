package com.nhom13.quanlymuontra.data.repository;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.HoTroDangKyCho;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.HoTroXacThuc;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.generated.JSON;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import com.nhom13.quanlymuontra.generated.model.DangKyChoPage;
import com.nhom13.quanlymuontra.generated.model.DangKyChoRequest;
import java.io.IOException;
import java.util.UUID;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;
import okhttp3.OkHttpClient;
import okhttp3.mockwebserver.MockResponse;
import okhttp3.mockwebserver.MockWebServer;
import okhttp3.mockwebserver.RecordedRequest;
import org.junit.Test;
import retrofit2.Response;
import retrofit2.Retrofit;
import retrofit2.converter.gson.GsonConverterFactory;

/**
 * Kiểm thử {@link DangKyChoRepository} (UI-Screens 5.3, 5.8, D13-L): tham số, chuẩn hóa lỗi, phản
 * hồi không có thân, và đường dẫn thật qua Retrofit với MockWebServer. Chưa gọi máy chủ backend
 * thật.
 */
public class DangKyChoRepositoryTest {

    private static final String GUI = "svDangKyCho";
    private static final String DS = "svDsDangKyCho";
    private static final String ROI = "svRoiDangKyCho";

    private static final class KetQuaCho<T> implements ApiCallback<T> {
        private final CountDownLatch xong = new CountDownLatch(1);
        volatile T du;
        volatile ApiError loi;
        volatile boolean thanhCong;

        @Override
        public void onSuccess(T ketQua) {
            du = ketQua;
            thanhCong = true;
            xong.countDown();
        }

        @Override
        public void onError(ApiError loi) {
            this.loi = loi;
            xong.countDown();
        }

        void cho() throws InterruptedException {
            assertTrue("Hết thời gian chờ kết quả", xong.await(10, TimeUnit.SECONDS));
        }
    }

    private static Retrofit retrofit(MockWebServer maySu) {
        OkHttpClient client =
                new OkHttpClient.Builder()
                        .retryOnConnectionFailure(false)
                        .callTimeout(10, TimeUnit.SECONDS)
                        .build();
        return new Retrofit.Builder()
                .baseUrl(maySu.url("/"))
                .client(client)
                .addConverterFactory(GsonConverterFactory.create(new JSON().getGson()))
                .build();
    }

    private static DangKyChoRequest yeuCau() {
        DangKyChoRequest yeuCau = new DangKyChoRequest();
        yeuCau.setMaPhong(UUID.fromString(HoTroDangKyCho.MA_PHONG));
        yeuCau.setMaLoai(UUID.fromString(HoTroDangKyCho.MA_LOAI));
        return yeuCau;
    }

    @Test
    public void UI53_DangKyCho_GoiApiDungYeuCauVaTraDangKyCho() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(GUI, FakeCall.traVe(HoTroDangKyCho.phanHoi("DANG_CHO", 3, null)));
        DangKyChoRepository kho = new DangKyChoRepository(ho.api());
        KetQuaCho<DangKyCho> ketQua = new KetQuaCho<>();

        kho.svDangKyCho(yeuCau(), ketQua);

        DangKyChoRequest daGui = (DangKyChoRequest) ho.goiTheoTen(GUI).get(0).thamSo[0];
        assertEquals(UUID.fromString(HoTroDangKyCho.MA_PHONG), daGui.getMaPhong());
        assertEquals(UUID.fromString(HoTroDangKyCho.MA_LOAI), daGui.getMaLoai());
        assertEquals(HoTroDangKyCho.MA, ketQua.du.getMaDangKy());
        assertEquals(Integer.valueOf(3), ketQua.du.getSoThuTuCho());
    }

    @Test
    public void UI53_DangKyCho_Loi422ConHang_GiuNguyenMaLoi() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                GUI,
                                FakeCall.traVe(
                                        HoTroXacThuc.<DangKyCho>phanHoiLoi(
                                                422, "loi/422-con-hang-khong-dang-ky-cho.json")));
        KetQuaCho<DangKyCho> ketQua = new KetQuaCho<>();

        new DangKyChoRepository(ho.api()).svDangKyCho(yeuCau(), ketQua);

        assertNull(ketQua.du);
        assertEquals(ApiError.Loai.HTTP, ketQua.loi.getLoai());
        assertEquals(Integer.valueOf(422), ketQua.loi.getStatus());
        assertEquals("CON_HANG_KHONG_DANG_KY_CHO", ketQua.loi.getMaLoi());
    }

    @Test
    public void FA311_DangKyCho_MatKetNoi_LaLoiMang() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi().chuanBi(GUI, FakeCall.nem(new IOException("mất mạng")));
        KetQuaCho<DangKyCho> ketQua = new KetQuaCho<>();

        new DangKyChoRepository(ho.api()).svDangKyCho(yeuCau(), ketQua);

        assertEquals(ApiError.Loai.MANG, ketQua.loi.getLoai());
    }

    @Test
    public void FA311_DangKyCho_Phan2xxKhongCoThan_GoiOnSuccessNull() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(GUI, FakeCall.traVe(Response.<DangKyCho>success(null)));
        KetQuaCho<DangKyCho> ketQua = new KetQuaCho<>();

        new DangKyChoRepository(ho.api()).svDangKyCho(yeuCau(), ketQua);

        assertTrue(ketQua.thanhCong);
        assertNull(ketQua.du);
    }

    @Test
    public void UI58_DanhSach_GoiApiDungThamSoVaTraDungDuLieu() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi().chuanBi(DS, FakeCall.traVe(HoTroDangKyCho.trang(2, 1, 2)));
        KetQuaCho<DangKyChoPage> ketQua = new KetQuaCho<>();

        new DangKyChoRepository(ho.api()).svDsDangKyCho(1, 20, ketQua);

        assertEquals(Integer.valueOf(1), ho.goiTheoTen(DS).get(0).thamSo[0]);
        assertEquals(Integer.valueOf(20), ho.goiTheoTen(DS).get(0).thamSo[1]);
        assertEquals(2, ketQua.du.getDanhSach().size());
    }

    @Test
    public void FA33_DanhSach_Phan200KhongCoThan_LaLoiHeThongChung() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(DS, FakeCall.traVe(Response.<DangKyChoPage>success(null)));
        KetQuaCho<DangKyChoPage> ketQua = new KetQuaCho<>();

        new DangKyChoRepository(ho.api()).svDsDangKyCho(1, 20, ketQua);

        assertNull(ketQua.du);
        assertNotNull(ketQua.loi);
        assertEquals(ApiError.Loai.HTTP, ketQua.loi.getLoai());
    }

    @Test
    public void UI58_Roi_GoiApiDungMaVaLoi409GiuMaLoi() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                ROI,
                                FakeCall.traVe(HoTroDangKyCho.phanHoi("DA_HUY", null, null)),
                                FakeCall.traVe(
                                        HoTroXacThuc.<DangKyCho>phanHoiLoi(
                                                409, "loi/409-trang-thai-khong-hop-le.json")));
        DangKyChoRepository kho = new DangKyChoRepository(ho.api());
        KetQuaCho<DangKyCho> thanhCong = new KetQuaCho<>();
        KetQuaCho<DangKyCho> thatBai = new KetQuaCho<>();

        kho.svRoiDangKyCho(HoTroDangKyCho.MA, thanhCong);
        kho.svRoiDangKyCho(HoTroDangKyCho.MA, thatBai);

        assertEquals(HoTroDangKyCho.MA, ho.goiTheoTen(ROI).get(0).thamSo[0]);
        assertEquals("DA_HUY", thanhCong.du.getTrangThai());
        assertEquals(Integer.valueOf(409), thatBai.loi.getStatus());
        assertEquals("TRANG_THAI_KHONG_HOP_LE", thatBai.loi.getMaLoi());
    }

    @Test
    public void FA55_DuongDanThatQuaRetrofit_DangKyChoDanhSachVaRoi() throws Exception {
        try (MockWebServer maySu = new MockWebServer()) {
            String dangKy = HoTroDangKyCho.json(HoTroDangKyCho.MA, "DANG_CHO", 1, null);
            maySu.enqueue(
                    new MockResponse()
                            .setResponseCode(201)
                            .setHeader("Content-Type", "application/json")
                            .setBody(dangKy));
            maySu.enqueue(
                    new MockResponse()
                            .setResponseCode(200)
                            .setHeader("Content-Type", "application/json")
                            .setBody(
                                    "{\"tongSo\":0,\"trang\":1,\"kichThuoc\":20,\"danhSach\":[]}"));
            maySu.enqueue(
                    new MockResponse()
                            .setResponseCode(200)
                            .setHeader("Content-Type", "application/json")
                            .setBody(HoTroDangKyCho.json(HoTroDangKyCho.MA, "DA_HUY", null, null)));
            maySu.start();
            DangKyChoRepository kho =
                    new DangKyChoRepository(retrofit(maySu).create(SinhVienApi.class));
            KetQuaCho<DangKyCho> gui = new KetQuaCho<>();
            KetQuaCho<DangKyChoPage> ds = new KetQuaCho<>();
            KetQuaCho<DangKyCho> roi = new KetQuaCho<>();

            kho.svDangKyCho(yeuCau(), gui);
            gui.cho();
            RecordedRequest yeuCauGui = maySu.takeRequest(10, TimeUnit.SECONDS);
            kho.svDsDangKyCho(1, 20, ds);
            ds.cho();
            RecordedRequest yeuCauDs = maySu.takeRequest(10, TimeUnit.SECONDS);
            kho.svRoiDangKyCho(HoTroDangKyCho.MA, roi);
            roi.cho();
            RecordedRequest yeuCauRoi = maySu.takeRequest(10, TimeUnit.SECONDS);

            assertNotNull(yeuCauGui);
            assertEquals("POST", yeuCauGui.getMethod());
            assertEquals("/api/v1/sv/dang-ky-cho", yeuCauGui.getPath());
            String thanGui = yeuCauGui.getBody().readUtf8();
            assertTrue(thanGui, thanGui.contains(HoTroDangKyCho.MA_PHONG));
            assertTrue(thanGui, thanGui.contains(HoTroDangKyCho.MA_LOAI));
            assertEquals(HoTroDangKyCho.MA, gui.du.getMaDangKy());
            assertNotNull(yeuCauDs);
            assertEquals("GET", yeuCauDs.getMethod());
            assertEquals("/api/v1/sv/dang-ky-cho?trang=1&kichThuoc=20", yeuCauDs.getPath());
            assertNotNull(yeuCauRoi);
            assertEquals("POST", yeuCauRoi.getMethod());
            assertEquals(
                    "/api/v1/sv/dang-ky-cho/" + HoTroDangKyCho.MA + "/roi", yeuCauRoi.getPath());
            assertEquals("DA_HUY", roi.du.getTrangThai());
        }
    }
}
