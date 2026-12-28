package com.nhom13.quanlymuontra.data.repository;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.HoTroLiveData;
import com.nhom13.quanlymuontra.data.ngonngu.KhoNgonNgu;
import com.nhom13.quanlymuontra.data.ngonngu.NgonNgu;
import com.nhom13.quanlymuontra.data.ngonngu.QuanLyNgonNgu;
import java.io.IOException;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicReference;
import okhttp3.OkHttpClient;
import okhttp3.mockwebserver.MockResponse;
import okhttp3.mockwebserver.MockWebServer;
import org.junit.After;
import org.junit.Before;
import org.junit.Test;

public class NgonNguRepositoryTest {

    private MockWebServer mayChu;
    private NgonNguRepository repo;

    @Before
    public void chuanBi() throws IOException {
        HoTroLiveData.batDau();
        mayChu = new MockWebServer();
        mayChu.start();
        QuanLyNgonNgu quanLy =
                new QuanLyNgonNgu(
                        new KhoNgonNgu() {
                            @Override
                            public NgonNgu docCongKhai() {
                                return NgonNgu.VI;
                            }

                            @Override
                            public void luuCongKhai(NgonNgu ngonNgu) {}
                        });
        repo =
                new NgonNguRepository(
                        new OkHttpClient(), mayChu.url("/"), quanLy, Runnable::run);
    }

    @After
    public void don() throws IOException {
        mayChu.shutdown();
        HoTroLiveData.ketThuc();
    }

    @Test
    public void getNullVaThieuTruongPhanBietDuoc() throws Exception {
        mayChu.enqueue(
                new MockResponse()
                        .setResponseCode(200)
                        .addHeader("Content-Type", "application/json")
                        .setBody("{\"ngonNgu\":null}"));
        NgonNguRepository.KetQuaTaiTuyChon kq1 = goiGet();
        assertTrue(kq1.thanhCong);
        assertNull(kq1.ngonNgu);

        mayChu.enqueue(
                new MockResponse()
                        .setResponseCode(200)
                        .addHeader("Content-Type", "application/json")
                        .setBody("{}"));
        NgonNguRepository.KetQuaTaiTuyChon kq2 = goiGet();
        assertFalse(kq2.thanhCong);
    }

    @Test
    public void putThanhCongVaCacMaLoi() throws Exception {
        mayChu.enqueue(
                new MockResponse()
                        .setResponseCode(200)
                        .addHeader("Content-Type", "application/json")
                        .setBody("{\"ngonNgu\":\"en\"}"));
        NgonNguRepository.KetQuaLuuTuyChon ok = goiPut(NgonNgu.EN);
        assertEquals(NgonNguRepository.KetQuaLuu.THANH_CONG, ok.ketQua);
        assertEquals(NgonNgu.EN, ok.ngonNgu);

        mayChu.enqueue(
                new MockResponse()
                        .setResponseCode(400)
                        .addHeader("Content-Type", "application/problem+json")
                        .setBody(
                                "{\"status\":400,\"maLoi\":\"DU_LIEU_KHONG_HOP_LE\",\"traceId\":\"t1\"}"));
        assertEquals(NgonNguRepository.KetQuaLuu.THAT_BAI_RO_RANG, goiPut(NgonNgu.EN).ketQua);

        mayChu.enqueue(new MockResponse().setResponseCode(404));
        assertEquals(NgonNguRepository.KetQuaLuu.KHONG_HO_TRO, goiPut(NgonNgu.EN).ketQua);

        mayChu.enqueue(new MockResponse().setResponseCode(500));
        assertEquals(NgonNguRepository.KetQuaLuu.CHUA_RO, goiPut(NgonNgu.EN).ketQua);

        mayChu.enqueue(
                new MockResponse()
                        .setResponseCode(200)
                        .addHeader("Content-Type", "application/json")
                        .setBody("{\"ngonNgu\":\"vi\"}"));
        assertEquals(NgonNguRepository.KetQuaLuu.CHUA_RO, goiPut(NgonNgu.EN).ketQua);
    }

    private NgonNguRepository.KetQuaTaiTuyChon goiGet() throws InterruptedException {
        CountDownLatch latch = new CountDownLatch(1);
        AtomicReference<NgonNguRepository.KetQuaTaiTuyChon> ref = new AtomicReference<>();
        repo.layNgonNguCuaToi(
                kq -> {
                    ref.set(kq);
                    latch.countDown();
                });
        assertTrue(latch.await(5, TimeUnit.SECONDS));
        return ref.get();
    }

    private NgonNguRepository.KetQuaLuuTuyChon goiPut(NgonNgu ngonNgu)
            throws InterruptedException {
        CountDownLatch latch = new CountDownLatch(1);
        AtomicReference<NgonNguRepository.KetQuaLuuTuyChon> ref = new AtomicReference<>();
        repo.luuNgonNguCuaToi(
                ngonNgu,
                kq -> {
                    ref.set(kq);
                    latch.countDown();
                });
        assertTrue(latch.await(5, TimeUnit.SECONDS));
        return ref.get();
    }
}
