package com.nhom13.quanlymuontra.data.repository;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.FakeCall;
import com.nhom13.quanlymuontra.Fixtures;
import com.nhom13.quanlymuontra.HoTroPhieuMuon;
import com.nhom13.quanlymuontra.HoTroTraCuuApi;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.generated.JSON;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonSV;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonTomTatPage;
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
 * Kiểm thử hai truy vấn đọc D14-L của {@link PhieuMuonRepository} (UI-Screens 5.9, 5.10): tham số,
 * chuẩn hóa lỗi, phản hồi không có thân, giữ nguyên mã lạ và đường dẫn thật qua Retrofit với
 * MockWebServer. Chưa gọi backend thật.
 */
public class PhieuMuonRepositoryTest {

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
    public void UI59_DanhSach_GoiApiDungThamSoVaTraDungDuLieu() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi("svDsPhieuMuon", FakeCall.traVe(HoTroPhieuMuon.trang(2, 1, 2)));
        PhieuMuonRepository kho = new PhieuMuonRepository(ho.api());
        KetQuaCho<PhieuMuonTomTatPage> ketQua = new KetQuaCho<>();

        kho.svDsPhieuMuon(1, 20, ketQua);

        assertEquals(Integer.valueOf(1), ho.goiTheoTen("svDsPhieuMuon").get(0).thamSo[0]);
        assertEquals(Integer.valueOf(20), ho.goiTheoTen("svDsPhieuMuon").get(0).thamSo[1]);
        assertEquals(2, ketQua.du.getDanhSach().size());
    }

    @Test
    public void UI510_ChiTiet_GoiApiDungMaPhieuVaDocDuBienBanVaAnh() {
        PhieuMuonSV phieu =
                HoTroPhieuMuon.phieu(
                        "QUA_HAN",
                        "HU_HONG",
                        "2026-11-29T02:00:00Z",
                        "https://anh.example/giao.jpg",
                        "https://anh.example/tra.jpg",
                        "CHUA_NOP");
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                "svChiTietPhieuMuon",
                                FakeCall.traVe(HoTroPhieuMuon.phanHoiChiTiet(phieu)));
        PhieuMuonRepository kho = new PhieuMuonRepository(ho.api());
        KetQuaCho<PhieuMuonSV> ketQua = new KetQuaCho<>();

        kho.svChiTietPhieuMuon(HoTroPhieuMuon.MA_PHIEU, ketQua);

        assertEquals(HoTroPhieuMuon.MA_PHIEU, ho.goiTheoTen("svChiTietPhieuMuon").get(0).thamSo[0]);
        assertEquals(HoTroPhieuMuon.MA_PHIEU, ketQua.du.getMaPhieu());
        assertEquals(1, ketQua.du.getDsChiTiet().size());
        assertEquals(1, ketQua.du.getDsChiTiet().get(0).getDsAnhBanDau().size());
        assertEquals(1, ketQua.du.getDsBienBan().size());
    }

    @Test
    public void FA23_MaTrangThaiLa_DocDuocVaGiuNguyenMa() {
        PhieuMuonSV phieu =
                HoTroPhieuMuon.phieu("TRANG_THAI_LA", "KET_QUA_LA", null, null, null, null);

        assertEquals("TRANG_THAI_LA", phieu.getTrangThai());
        assertEquals("KET_QUA_LA", phieu.getDsChiTiet().get(0).getKetQuaKiemTra());
    }

    @Test
    public void FA33_PhanHoi200KhongCoThan_LaLoiHeThongChung() {
        HoTroTraCuuApi ho =
                new HoTroTraCuuApi()
                        .chuanBi(
                                "svChiTietPhieuMuon",
                                FakeCall.traVe(Response.<PhieuMuonSV>success(null)));
        PhieuMuonRepository kho = new PhieuMuonRepository(ho.api());
        KetQuaCho<PhieuMuonSV> ketQua = new KetQuaCho<>();

        kho.svChiTietPhieuMuon(HoTroPhieuMuon.MA_PHIEU, ketQua);

        assertNull(ketQua.du);
        assertNotNull(ketQua.loi);
        assertEquals(ApiError.Loai.HTTP, ketQua.loi.getLoai());
    }

    @Test
    public void UI510_MayChuTra403Va404_GiuNguyenStatusVaMaLoi() throws Exception {
        try (MockWebServer maySu = new MockWebServer()) {
            maySu.enqueue(
                    new MockResponse()
                            .setResponseCode(403)
                            .setHeader("Content-Type", "application/problem+json")
                            .setBody(Fixtures.doc("loi/403-khong-du-quyen.json")));
            maySu.enqueue(
                    new MockResponse()
                            .setResponseCode(404)
                            .setHeader("Content-Type", "application/problem+json")
                            .setBody(Fixtures.doc("loi/404-khong-tim-thay.json")));
            maySu.start();
            PhieuMuonRepository kho =
                    new PhieuMuonRepository(retrofit(maySu).create(SinhVienApi.class));
            KetQuaCho<PhieuMuonSV> a = new KetQuaCho<>();
            KetQuaCho<PhieuMuonSV> b = new KetQuaCho<>();

            kho.svChiTietPhieuMuon(HoTroPhieuMuon.MA_PHIEU, a);
            a.cho();
            kho.svChiTietPhieuMuon(HoTroPhieuMuon.MA_PHIEU, b);
            b.cho();

            assertEquals(Integer.valueOf(403), a.loi.getStatus());
            assertEquals("KHONG_DU_QUYEN", a.loi.getMaLoi());
            assertEquals(Integer.valueOf(404), b.loi.getStatus());
            assertEquals("KHONG_TIM_THAY", b.loi.getMaLoi());
        }
    }

    @Test
    public void FA55_DuongDanThatQuaRetrofit_DanhSachVaChiTiet() throws Exception {
        try (MockWebServer maySu = new MockWebServer()) {
            maySu.enqueue(
                    new MockResponse()
                            .setResponseCode(200)
                            .setHeader("Content-Type", "application/json")
                            .setBody(Fixtures.doc("thanh-cong/sv-ds-phieu-muon.json")));
            maySu.enqueue(
                    new MockResponse()
                            .setResponseCode(200)
                            .setHeader("Content-Type", "application/json")
                            .setBody(
                                    "{\"maPhieu\":\"PM-261128-000001\",\"maSV\":\"23520001\","
                                            + "\"ngayGioMuon\":\"2026-11-28T02:00:00Z\","
                                            + "\"ngayGioHenTra\":\"2026-11-28T10:00:00Z\",\"soLanGiaHan\":0,"
                                            + "\"trangThai\":\"DANG_MUON\",\"soThietBi\":1,\"dsChiTiet\":[],"
                                            + "\"dsBienBan\":[]}"));
            maySu.start();
            PhieuMuonRepository kho =
                    new PhieuMuonRepository(retrofit(maySu).create(SinhVienApi.class));
            KetQuaCho<PhieuMuonTomTatPage> ds = new KetQuaCho<>();
            KetQuaCho<PhieuMuonSV> ct = new KetQuaCho<>();

            kho.svDsPhieuMuon(1, 20, ds);
            ds.cho();
            RecordedRequest yeuCauDs = maySu.takeRequest(10, TimeUnit.SECONDS);
            kho.svChiTietPhieuMuon("PM-261128-000001", ct);
            ct.cho();
            RecordedRequest yeuCauCt = maySu.takeRequest(10, TimeUnit.SECONDS);

            assertNotNull(yeuCauDs);
            assertEquals("GET", yeuCauDs.getMethod());
            assertEquals("/api/v1/sv/phieu-muon?trang=1&kichThuoc=20", yeuCauDs.getPath());
            assertEquals(2, ds.du.getDanhSach().size());
            assertNotNull(yeuCauCt);
            assertEquals("GET", yeuCauCt.getMethod());
            assertEquals("/api/v1/sv/phieu-muon/PM-261128-000001", yeuCauCt.getPath());
        }
    }
}
