package com.nhom13.quanlymuontra.data.repository;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.Fixtures;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.HoTroViPham;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.generated.JSON;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.model.BienBanViPhamPage;
import com.nhom13.quanlymuontra.generated.model.ViPhamPage;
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
 * Kiểm thử hai truy vấn đọc D15-L của {@link ViPhamRepository} (UI-Screens 5.11, 5.12): tham số,
 * chuẩn hóa lỗi, phản hồi không có thân, giữ nguyên mã lạ và đường dẫn thật qua Retrofit với
 * MockWebServer. Chưa gọi backend thật.
 */
public class ViPhamRepositoryTest {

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
    public void UI511_BienBan_GoiApiDungThamSoVaTraDungDuLieu() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                "svDsBienBanViPham",
                                FakeCall.traVe(HoTroViPham.trangBienBan(2, 1, 2)));
        ViPhamRepository kho = new ViPhamRepository(ho.api());
        KetQuaCho<BienBanViPhamPage> ketQua = new KetQuaCho<>();

        kho.svDsBienBanViPham(1, 20, ketQua);

        assertEquals(Integer.valueOf(1), ho.goiTheoTen("svDsBienBanViPham").get(0).thamSo[0]);
        assertEquals(Integer.valueOf(20), ho.goiTheoTen("svDsBienBanViPham").get(0).thamSo[1]);
        assertEquals(2, ketQua.du.getDanhSach().size());
        assertEquals(2, ketQua.du.getDanhSach().get(0).getDsChiTiet().size());
    }

    @Test
    public void UI512_ViPham_GoiApiDungThamSoVaTraDungDuLieu() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi("svDsViPham", FakeCall.traVe(HoTroViPham.trangViPham(3, 2, 3)));
        ViPhamRepository kho = new ViPhamRepository(ho.api());
        KetQuaCho<ViPhamPage> ketQua = new KetQuaCho<>();

        kho.svDsViPham(2, 20, ketQua);

        assertEquals(Integer.valueOf(2), ho.goiTheoTen("svDsViPham").get(0).thamSo[0]);
        assertEquals(Integer.valueOf(20), ho.goiTheoTen("svDsViPham").get(0).thamSo[1]);
        assertEquals(3, ketQua.du.getDanhSach().size());
    }

    @Test
    public void FA23_MaLa_DocDuocVaGiuNguyenMa() {
        assertEquals(
                "TRANG_THAI_LA",
                HoTroViPham.bienBan("BB-261128-000001", "TRANG_THAI_LA").getTrangThai());
        assertEquals("LOAI_LA", HoTroViPham.viPham("LOAI_LA", null, null, null).getLoaiViPham());
    }

    @Test
    public void FA33_PhanHoi200KhongCoThan_LaLoiHeThongChung() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                "svDsBienBanViPham",
                                FakeCall.traVe(Response.<BienBanViPhamPage>success(null)))
                        .chuanBi("svDsViPham", FakeCall.traVe(Response.<ViPhamPage>success(null)));
        ViPhamRepository kho = new ViPhamRepository(ho.api());
        KetQuaCho<BienBanViPhamPage> a = new KetQuaCho<>();
        KetQuaCho<ViPhamPage> b = new KetQuaCho<>();

        kho.svDsBienBanViPham(1, 20, a);
        kho.svDsViPham(1, 20, b);

        assertNull(a.du);
        assertNotNull(a.loi);
        assertEquals(ApiError.Loai.HTTP, a.loi.getLoai());
        assertNull(b.du);
        assertNotNull(b.loi);
        assertEquals(ApiError.Loai.HTTP, b.loi.getLoai());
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
            ViPhamRepository kho = new ViPhamRepository(retrofit(maySu).create(SinhVienApi.class));
            KetQuaCho<BienBanViPhamPage> a = new KetQuaCho<>();

            kho.svDsBienBanViPham(1, 20, a);
            a.cho();

            assertEquals(Integer.valueOf(403), a.loi.getStatus());
            assertEquals("KHONG_DU_QUYEN", a.loi.getMaLoi());
        }
    }

    @Test
    public void FA55_DuongDanThatQuaRetrofit_BienBanVaViPham() throws Exception {
        String rong = "{\"tongSo\":0,\"trang\":1,\"kichThuoc\":20,\"danhSach\":[]}";
        try (MockWebServer maySu = new MockWebServer()) {
            for (int i = 0; i < 2; i++) {
                maySu.enqueue(
                        new MockResponse()
                                .setResponseCode(200)
                                .setHeader("Content-Type", "application/json")
                                .setBody(rong));
            }
            maySu.start();
            ViPhamRepository kho = new ViPhamRepository(retrofit(maySu).create(SinhVienApi.class));
            KetQuaCho<BienBanViPhamPage> bienBan = new KetQuaCho<>();
            KetQuaCho<ViPhamPage> viPham = new KetQuaCho<>();

            kho.svDsBienBanViPham(1, 20, bienBan);
            bienBan.cho();
            RecordedRequest yeuCauBienBan = maySu.takeRequest(10, TimeUnit.SECONDS);
            kho.svDsViPham(2, 20, viPham);
            viPham.cho();
            RecordedRequest yeuCauViPham = maySu.takeRequest(10, TimeUnit.SECONDS);

            assertNotNull(yeuCauBienBan);
            assertEquals("GET", yeuCauBienBan.getMethod());
            assertEquals(
                    "/api/v1/sv/bien-ban-vi-pham?trang=1&kichThuoc=20", yeuCauBienBan.getPath());
            assertEquals(0, bienBan.du.getDanhSach().size());
            assertNotNull(yeuCauViPham);
            assertEquals("GET", yeuCauViPham.getMethod());
            assertEquals("/api/v1/sv/vi-pham?trang=2&kichThuoc=20", yeuCauViPham.getPath());
            assertEquals(0, viPham.du.getDanhSach().size());
        }
    }
}
