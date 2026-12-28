package com.nhom13.quanlymuontra.data.api;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNull;

import com.nhom13.quanlymuontra.HoTroLiveData;
import com.nhom13.quanlymuontra.data.ngonngu.KhoNgonNgu;
import com.nhom13.quanlymuontra.data.ngonngu.NgonNgu;
import com.nhom13.quanlymuontra.data.ngonngu.QuanLyNgonNgu;
import com.nhom13.quanlymuontra.data.session.FakeSharedPreferences;
import com.nhom13.quanlymuontra.data.session.FakeTokenCipher;
import com.nhom13.quanlymuontra.data.session.SessionManager;
import com.nhom13.quanlymuontra.data.session.TokenStore;
import java.io.IOException;
import okhttp3.OkHttpClient;
import okhttp3.Request;
import okhttp3.mockwebserver.MockResponse;
import okhttp3.mockwebserver.MockWebServer;
import okhttp3.mockwebserver.RecordedRequest;
import org.junit.After;
import org.junit.Before;
import org.junit.Test;

public class LanguageInterceptorTest {

    private MockWebServer apiServer;
    private MockWebServer ngoaiServer;
    private QuanLyNgonNgu quanLyNgonNgu;
    private OkHttpClient client;

    @Before
    public void chuanBi() throws IOException {
        HoTroLiveData.batDau();
        apiServer = new MockWebServer();
        ngoaiServer = new MockWebServer();
        apiServer.start();
        ngoaiServer.start();
        quanLyNgonNgu =
                new QuanLyNgonNgu(
                        new KhoNgonNgu() {
                            private NgonNgu val = NgonNgu.VI;

                            @Override
                            public NgonNgu docCongKhai() {
                                return val;
                            }

                            @Override
                            public void luuCongKhai(NgonNgu ngonNgu) {
                                val = ngonNgu;
                            }
                        });
        SessionManager sessionManager =
                new SessionManager(
                        new TokenStore(new FakeSharedPreferences(), new FakeTokenCipher()));
        client =
                new OkHttpClient.Builder()
                        .addInterceptor(
                                new LanguageInterceptor(
                                        quanLyNgonNgu, sessionManager, apiServer.url("/")))
                        .build();
    }

    @After
    public void don() throws IOException {
        apiServer.shutdown();
        ngoaiServer.shutdown();
        HoTroLiveData.ketThuc();
    }

    @Test
    public void ganMotHeaderDuyNhatTheoSnapshot() throws Exception {
        apiServer.enqueue(new MockResponse().setResponseCode(200).setBody("{}"));
        quanLyNgonNgu.chonCongKhai(NgonNgu.EN);

        client.newCall(
                        new Request.Builder()
                                .url(apiServer.url("/api/v1/sv/toi"))
                                .header("X-App-Language", "vi")
                                .build())
                .execute()
                .close();

        RecordedRequest req = apiServer.takeRequest();
        assertEquals(1, req.getHeaders().values("X-App-Language").size());
        assertEquals("en", req.getHeader("X-App-Language"));
    }

    @Test
    public void khongChuyenHeaderSangOriginNgoai() throws Exception {
        ngoaiServer.enqueue(new MockResponse().setResponseCode(200).setBody("ok"));
        quanLyNgonNgu.chonCongKhai(NgonNgu.EN);

        client.newCall(new Request.Builder().url(ngoaiServer.url("/signed-image.png")).build())
                .execute()
                .close();

        RecordedRequest req = ngoaiServer.takeRequest();
        assertNull(req.getHeader("X-App-Language"));
    }
}
