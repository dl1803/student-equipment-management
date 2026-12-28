package com.nhom13.quanlymuontra.data.repository;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import com.nhom13.quanlymuontra.data.api.ApiErrorParser;
import com.nhom13.quanlymuontra.data.api.DuongDanApi;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.ngonngu.BoPhanTichTuyChonNgonNgu;
import com.nhom13.quanlymuontra.data.ngonngu.NgonNgu;
import com.nhom13.quanlymuontra.data.ngonngu.QuanLyNgonNgu;
import java.io.IOException;
import java.util.function.Consumer;
import okhttp3.Call;
import okhttp3.Callback;
import okhttp3.HttpUrl;
import okhttp3.MediaType;
import okhttp3.OkHttpClient;
import okhttp3.Request;
import okhttp3.RequestBody;
import okhttp3.Response;
import okhttp3.ResponseBody;

/**
 * Đọc và lưu tùy chọn ngôn ngữ cá nhân qua {@code /api/v1/auth/ngon-ngu}. Đọc trực tiếp thân JSON
 * thô để phân biệt trường {@code ngonNgu} bị thiếu với {@code null} và kiểm tra đúng giá trị.
 */
public final class NgonNguRepository {

    public static final String DUONG_DAN = DuongDanApi.TIEN_TO + "/auth/ngon-ngu";
    private static final MediaType JSON_UTF8 = MediaType.get("application/json; charset=utf-8");

    public enum KetQuaLuu {
        THANH_CONG,
        KHONG_HO_TRO,
        THAT_BAI_RO_RANG,
        CHUA_RO
    }

    public static final class KetQuaTaiTuyChon {
        public final boolean thanhCong;
        public final boolean khongHoTro;
        @Nullable public final NgonNgu ngonNgu;
        @Nullable public final ApiError loi;

        private KetQuaTaiTuyChon(
                boolean thanhCong,
                boolean khongHoTro,
                @Nullable NgonNgu ngonNgu,
                @Nullable ApiError loi) {
            this.thanhCong = thanhCong;
            this.khongHoTro = khongHoTro;
            this.ngonNgu = ngonNgu;
            this.loi = loi;
        }

        static KetQuaTaiTuyChon thanhCong(@Nullable NgonNgu ngonNgu) {
            return new KetQuaTaiTuyChon(true, false, ngonNgu, null);
        }

        static KetQuaTaiTuyChon loi(boolean khongHoTro, @NonNull ApiError loi) {
            return new KetQuaTaiTuyChon(false, khongHoTro, null, loi);
        }
    }

    public static final class KetQuaLuuTuyChon {
        @NonNull public final KetQuaLuu ketQua;
        @Nullable public final NgonNgu ngonNgu;
        @Nullable public final ApiError loi;

        KetQuaLuuTuyChon(
                @NonNull KetQuaLuu ketQua, @Nullable NgonNgu ngonNgu, @Nullable ApiError loi) {
            this.ketQua = ketQua;
            this.ngonNgu = ngonNgu;
            this.loi = loi;
        }
    }

    private final OkHttpClient client;
    private final HttpUrl url;
    private final QuanLyNgonNgu quanLyNgonNgu;
    private final Consumer<Runnable> chayTrenLuongChinh;

    public NgonNguRepository(
            @NonNull OkHttpClient client,
            @NonNull HttpUrl diaChiGoc,
            @NonNull QuanLyNgonNgu quanLyNgonNgu,
            @NonNull Consumer<Runnable> chayTrenLuongChinh) {
        this.client = client;
        this.url = diaChiGoc.newBuilder().encodedPath(DUONG_DAN).build();
        this.quanLyNgonNgu = quanLyNgonNgu;
        this.chayTrenLuongChinh = chayTrenLuongChinh;
    }

    @NonNull
    public QuanLyNgonNgu getQuanLyNgonNgu() {
        return quanLyNgonNgu;
    }

    /** GET tùy chọn ngôn ngữ từ máy chủ. Không tự tạo hàng, không tự thử lại. */
    @NonNull
    public Call layNgonNguCuaToi(@NonNull Consumer<KetQuaTaiTuyChon> callback) {
        Request request =
                new Request.Builder().url(url).header("Accept", "application/json").get().build();
        Call call = client.newCall(request);
        call.enqueue(
                new Callback() {
                    @Override
                    public void onFailure(@NonNull Call c, @NonNull IOException e) {
                        ApiError loi = ApiErrorParser.tuNgoaiLe(c.isCanceled(), e);
                        chayTrenLuongChinh.accept(
                                () -> callback.accept(KetQuaTaiTuyChon.loi(false, loi)));
                    }

                    @Override
                    public void onResponse(@NonNull Call c, @NonNull Response response) {
                        try (Response r = response) {
                            KetQuaTaiTuyChon kq = xuLyPhanHoiDoc(r);
                            chayTrenLuongChinh.accept(() -> callback.accept(kq));
                        }
                    }
                });
        return call;
    }

    /** PUT lưu tùy chọn ngôn ngữ. Không tự thử lại khi mất phản hồi hoặc lỗi máy chủ. */
    @NonNull
    public Call luuNgonNguCuaToi(
            @NonNull NgonNgu ngonNgu, @NonNull Consumer<KetQuaLuuTuyChon> callback) {
        String bodyJson = "{\"ngonNgu\":\"" + ngonNgu.getMa() + "\"}";
        Request request =
                new Request.Builder()
                        .url(url)
                        .header("Accept", "application/json")
                        .put(RequestBody.create(bodyJson, JSON_UTF8))
                        .build();
        Call call = client.newCall(request);
        call.enqueue(
                new Callback() {
                    @Override
                    public void onFailure(@NonNull Call c, @NonNull IOException e) {
                        ApiError loi = ApiErrorParser.tuNgoaiLe(c.isCanceled(), e);
                        chayTrenLuongChinh.accept(
                                () ->
                                        callback.accept(
                                                new KetQuaLuuTuyChon(
                                                        KetQuaLuu.CHUA_RO, null, loi)));
                    }

                    @Override
                    public void onResponse(@NonNull Call c, @NonNull Response response) {
                        try (Response r = response) {
                            KetQuaLuuTuyChon kq = xuLyPhanHoiLuu(r, ngonNgu);
                            chayTrenLuongChinh.accept(() -> callback.accept(kq));
                        }
                    }
                });
        return call;
    }

    private static KetQuaTaiTuyChon xuLyPhanHoiDoc(@NonNull Response r) {
        int code = r.code();
        if (code == 404 || code == 405) {
            return KetQuaTaiTuyChon.loi(true, docLoi(r));
        }
        if (code != 200) {
            return KetQuaTaiTuyChon.loi(false, docLoi(r));
        }
        ResponseBody body = r.body();
        if (body == null || !laJson(body.contentType())) {
            return KetQuaTaiTuyChon.loi(false, ApiErrorParser.loiHeThongChung());
        }
        try {
            BoPhanTichTuyChonNgonNgu.KetQuaDoc ketQua =
                    BoPhanTichTuyChonNgonNgu.docTuyChon(body.string());
            if (!ketQua.hopLe) {
                return KetQuaTaiTuyChon.loi(false, ApiErrorParser.loiHeThongChung());
            }
            return KetQuaTaiTuyChon.thanhCong(ketQua.ngonNgu);
        } catch (IOException e) {
            return KetQuaTaiTuyChon.loi(false, ApiErrorParser.tuNgoaiLe(false, e));
        }
    }

    private static KetQuaLuuTuyChon xuLyPhanHoiLuu(
            @NonNull Response r, @NonNull NgonNgu giaTriDaGui) {
        int code = r.code();
        if (code == 404 || code == 405) {
            return new KetQuaLuuTuyChon(KetQuaLuu.KHONG_HO_TRO, null, docLoi(r));
        }
        if (code == 400
                || code == 401
                || code == 403
                || code == 413
                || code == 415
                || code == 429) {
            return new KetQuaLuuTuyChon(KetQuaLuu.THAT_BAI_RO_RANG, null, docLoi(r));
        }
        if (code != 200) {
            return new KetQuaLuuTuyChon(KetQuaLuu.CHUA_RO, null, docLoi(r));
        }
        ResponseBody body = r.body();
        if (body == null || !laJson(body.contentType())) {
            return new KetQuaLuuTuyChon(KetQuaLuu.CHUA_RO, null, ApiErrorParser.loiHeThongChung());
        }
        try {
            NgonNgu daLuu = BoPhanTichTuyChonNgonNgu.docDaLuu(body.string());
            if (daLuu == null || daLuu != giaTriDaGui) {
                return new KetQuaLuuTuyChon(
                        KetQuaLuu.CHUA_RO, null, ApiErrorParser.loiHeThongChung());
            }
            return new KetQuaLuuTuyChon(KetQuaLuu.THANH_CONG, daLuu, null);
        } catch (IOException e) {
            return new KetQuaLuuTuyChon(
                    KetQuaLuu.CHUA_RO, null, ApiErrorParser.tuNgoaiLe(false, e));
        }
    }

    private static ApiError docLoi(@NonNull Response r) {
        ResponseBody body = r.body();
        String ngonNguPhanHoi = ApiErrorParser.layNgonNguPhanHoi(r.headers());
        try {
            return ApiErrorParser.tuPhanHoiLoi(
                    r.code(),
                    body == null ? null : body.contentType(),
                    body == null ? null : body.string(),
                    ngonNguPhanHoi);
        } catch (IOException e) {
            return ApiErrorParser.tuNgoaiLe(false, e);
        }
    }

    private static boolean laJson(@Nullable MediaType mediaType) {
        return mediaType != null
                && "application".equalsIgnoreCase(mediaType.type())
                && "json".equalsIgnoreCase(mediaType.subtype());
    }
}
