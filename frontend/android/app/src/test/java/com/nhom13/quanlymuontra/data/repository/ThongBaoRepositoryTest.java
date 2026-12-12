package com.nhom13.quanlymuontra.data.repository;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.Fixtures;
import com.nhom13.quanlymuontra.HoTroThongBao;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.generated.JSON;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.model.ThongBaoPage;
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
 * Kiểm thử truy vấn đọc D16-L của {@link ThongBaoRepository} (UI-Screens 5.13): tham số, chuẩn hóa
 * lỗi, phản hồi không có thân, giữ nguyên mã lạ và đường dẫn thật qua Retrofit với MockWebServer.
 * Chưa gọi backend thật.
 */
public class ThongBaoRepositoryTest {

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
    public void UI513_GoiApiDungThamSoVaTraDungDuLieu() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi("svDsThongBao", FakeCall.traVe(HoTroThongBao.trang(3, 2, 3)));
        ThongBaoRepository kho = new ThongBaoRepository(ho.api());
        KetQuaCho<ThongBaoPage> ketQua = new KetQuaCho<>();

        kho.svDsThongBao(2, 20, ketQua);

        assertEquals(Integer.valueOf(2), ho.goiTheoTen("svDsThongBao").get(0).thamSo[0]);
        assertEquals(Integer.valueOf(20), ho.goiTheoTen("svDsThongBao").get(0).thamSo[1]);
        assertEquals(3, ketQua.du.getDanhSach().size());
    }

    @Test
    public void FA23_MaLa_DocDuocVaGiuNguyenMa() {
        assertEquals("LOAI_LA", HoTroThongBao.thongBao("LOAI_LA").getLoaiThongBao());
    }

    @Test
    public void FA33_PhanHoi200KhongCoThan_LaLoiHeThongChung() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                "svDsThongBao",
                                FakeCall.traVe(Response.<ThongBaoPage>success(null)));
        ThongBaoRepository kho = new ThongBaoRepository(ho.api());
        KetQuaCho<ThongBaoPage> ketQua = new KetQuaCho<>();

        kho.svDsThongBao(1, 20, ketQua);

        assertNull(ketQua.du);
        assertNotNull(ketQua.loi);
        assertEquals(ApiError.Loai.HTTP, ketQua.loi.getLoai());
    }

    @Test
    public void FA33_MayChuTra403_GiuNguyenStatusVaMaLoi() throws Exception {
        try (MockWebServer maySu = new MockWebServer()) {
            maySu.enqueue(
                    new MockResponse()
                            .setResponseCode(403)
                            .setHeader("Content-Type", "application/problem+json")
                            .setBody(Fixtures.doc("loi/403-khong-du-quyen.json")));
            maySu.start();
            ThongBaoRepository kho =
                    new ThongBaoRepository(retrofit(maySu).create(SinhVienApi.class));
            KetQuaCho<ThongBaoPage> ketQua = new KetQuaCho<>();

            kho.svDsThongBao(1, 20, ketQua);
            ketQua.cho();

            assertEquals(Integer.valueOf(403), ketQua.loi.getStatus());
            assertEquals("KHONG_DU_QUYEN", ketQua.loi.getMaLoi());
        }
    }

    @Test
    public void FA55_DuongDanThatQuaRetrofit() throws Exception {
        String rong = "{\"tongSo\":0,\"trang\":1,\"kichThuoc\":20,\"danhSach\":[]}";
        try (MockWebServer maySu = new MockWebServer()) {
            maySu.enqueue(
                    new MockResponse()
                            .setResponseCode(200)
                            .setHeader("Content-Type", "application/json")
                            .setBody(rong));
            maySu.start();
            ThongBaoRepository kho =
                    new ThongBaoRepository(retrofit(maySu).create(SinhVienApi.class));
            KetQuaCho<ThongBaoPage> ketQua = new KetQuaCho<>();

            kho.svDsThongBao(2, 20, ketQua);
            ketQua.cho();
            RecordedRequest yeuCau = maySu.takeRequest(10, TimeUnit.SECONDS);

            assertNotNull(yeuCau);
            assertEquals("GET", yeuCau.getMethod());
            assertEquals("/api/v1/sv/thong-bao?trang=2&kichThuoc=20", yeuCau.getPath());
            assertEquals(0, ketQua.du.getDanhSach().size());
        }
    }
}
