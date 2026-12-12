package com.nhom13.quanlymuontra.data.repository;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.Fixtures;
import com.nhom13.quanlymuontra.HoTroPhieuYeuCau;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.generated.JSON;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuon;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuonPage;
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
 * Kiểm thử hai truy vấn đọc D12-L của {@link PhieuYeuCauRepository} (UI-Screens 5.6, 5.7): tham số,
 * chuẩn hóa lỗi, phản hồi không có thân, và đường dẫn thật qua Retrofit với MockWebServer. Chưa gọi
 * máy chủ backend thật.
 */
public class PhieuYeuCauRepositoryDocD12Test {

    private static final class KetQuaCho<T> implements ApiCallback<T> {
        private final CountDownLatch xong = new CountDownLatch(1);
        volatile T du;
        volatile ApiError loi;

        @Override
        public void onSuccess(T ketQua) {
            du = ketQua;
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

    @Test
    public void UI56_DanhSach_GoiApiDungThamSoVaTraDungDuLieu() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                "svDsPhieuYeuCauMuon",
                                FakeCall.traVe(HoTroPhieuYeuCau.trang(2, 1, 2)));
        PhieuYeuCauRepository kho = new PhieuYeuCauRepository(ho.api());
        KetQuaCho<PhieuYeuCauMuonPage> ketQua = new KetQuaCho<>();

        kho.svDsPhieuYeuCauMuon(1, 20, ketQua);

        assertEquals(Integer.valueOf(1), ho.goiTheoTen("svDsPhieuYeuCauMuon").get(0).thamSo[0]);
        assertEquals(Integer.valueOf(20), ho.goiTheoTen("svDsPhieuYeuCauMuon").get(0).thamSo[1]);
        assertEquals(2, ketQua.du.getDanhSach().size());
    }

    @Test
    public void UI57_ChiTiet_GoiApiDungMaPhieu() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                "svChiTietPhieuYeuCauMuon",
                                FakeCall.traVe(HoTroPhieuYeuCau.phieu("CHO_DUYET", null, null)));
        PhieuYeuCauRepository kho = new PhieuYeuCauRepository(ho.api());
        KetQuaCho<PhieuYeuCauMuon> ketQua = new KetQuaCho<>();

        kho.svChiTietPhieuYeuCauMuon(HoTroPhieuYeuCau.MA_PHIEU, ketQua);

        assertEquals(
                HoTroPhieuYeuCau.MA_PHIEU,
                ho.goiTheoTen("svChiTietPhieuYeuCauMuon").get(0).thamSo[0]);
        assertEquals(HoTroPhieuYeuCau.MA_PHIEU, ketQua.du.getMaYeuCau());
    }

    @Test
    public void FA33_PhanHoi200KhongCoThan_LaLoiHeThongChung() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                "svChiTietPhieuYeuCauMuon",
                                FakeCall.traVe(Response.<PhieuYeuCauMuon>success(null)));
        PhieuYeuCauRepository kho = new PhieuYeuCauRepository(ho.api());
        KetQuaCho<PhieuYeuCauMuon> ketQua = new KetQuaCho<>();

        kho.svChiTietPhieuYeuCauMuon(HoTroPhieuYeuCau.MA_PHIEU, ketQua);

        assertNull(ketQua.du);
        assertNotNull(ketQua.loi);
        assertEquals(ApiError.Loai.HTTP, ketQua.loi.getLoai());
    }

    @Test
    public void UI57_MayChuTra404_LoiKhongTimThayGiuNguyenMaLoi() throws Exception {
        try (MockWebServer maySu = new MockWebServer()) {
            maySu.enqueue(
                    new MockResponse()
                            .setResponseCode(404)
                            .setHeader("Content-Type", "application/problem+json")
                            .setBody(Fixtures.doc("loi/404-khong-tim-thay.json")));
            maySu.start();
            PhieuYeuCauRepository kho =
                    new PhieuYeuCauRepository(retrofit(maySu).create(SinhVienApi.class));
            KetQuaCho<PhieuYeuCauMuon> ketQua = new KetQuaCho<>();

            kho.svChiTietPhieuYeuCauMuon(HoTroPhieuYeuCau.MA_PHIEU, ketQua);
            ketQua.cho();

            assertNotNull(ketQua.loi);
            assertEquals(Integer.valueOf(404), ketQua.loi.getStatus());
            assertEquals("KHONG_TIM_THAY", ketQua.loi.getMaLoi());
        }
    }

    @Test
    public void FA55_DuongDanThatQuaRetrofit_DanhSachVaChiTiet() throws Exception {
        try (MockWebServer maySu = new MockWebServer()) {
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
                            .setBody(Fixtures.doc("thanh-cong/sv-gui-phieu-yeu-cau.json")));
            maySu.start();
            PhieuYeuCauRepository kho =
                    new PhieuYeuCauRepository(retrofit(maySu).create(SinhVienApi.class));
            KetQuaCho<PhieuYeuCauMuonPage> ds = new KetQuaCho<>();
            KetQuaCho<PhieuYeuCauMuon> ct = new KetQuaCho<>();

            kho.svDsPhieuYeuCauMuon(1, 20, ds);
            ds.cho();
            RecordedRequest yeuCauDs = maySu.takeRequest(10, TimeUnit.SECONDS);
            kho.svChiTietPhieuYeuCauMuon("YC-261128-000001", ct);
            ct.cho();
            RecordedRequest yeuCauCt = maySu.takeRequest(10, TimeUnit.SECONDS);

            assertNotNull(yeuCauDs);
            assertEquals("GET", yeuCauDs.getMethod());
            assertEquals("/api/v1/sv/phieu-yeu-cau-muon?trang=1&kichThuoc=20", yeuCauDs.getPath());
            assertNotNull(yeuCauCt);
            assertEquals("GET", yeuCauCt.getMethod());
            assertEquals("/api/v1/sv/phieu-yeu-cau-muon/YC-261128-000001", yeuCauCt.getPath());
        }
    }
}
