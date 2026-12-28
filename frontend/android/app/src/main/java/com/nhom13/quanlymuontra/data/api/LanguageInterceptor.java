package com.nhom13.quanlymuontra.data.api;

import androidx.annotation.NonNull;
import com.nhom13.quanlymuontra.data.ngonngu.QuanLyNgonNgu;
import com.nhom13.quanlymuontra.data.session.SessionManager;
import java.io.IOException;
import okhttp3.HttpUrl;
import okhttp3.Interceptor;
import okhttp3.Request;
import okhttp3.Response;

/**
 * Gắn duy nhất một header {@code X-App-Language} (chụp tại lúc bắt đầu thao tác) và thẻ thế hệ
 * phiên cho yêu cầu gửi tới đúng origin của API. Không chuyển tiếp header sang origin ngoài.
 */
public final class LanguageInterceptor implements Interceptor {

    public static final String TIEU_DE_NGON_NGU = "X-App-Language";

    @NonNull private final QuanLyNgonNgu quanLyNgonNgu;
    @NonNull private final SessionManager sessionManager;
    @NonNull private final HttpUrl diaChiGoc;

    public LanguageInterceptor(
            @NonNull QuanLyNgonNgu quanLyNgonNgu,
            @NonNull SessionManager sessionManager,
            @NonNull HttpUrl diaChiGoc) {
        this.quanLyNgonNgu = quanLyNgonNgu;
        this.sessionManager = sessionManager;
        this.diaChiGoc = diaChiGoc;
    }

    @NonNull
    @Override
    public Response intercept(@NonNull Chain chain) throws IOException {
        Request yeuCau = chain.request();
        if (!cungOrigin(yeuCau.url(), diaChiGoc)) {
            return chain.proceed(yeuCau);
        }
        Request.Builder builder =
                yeuCau.newBuilder().header(TIEU_DE_NGON_NGU, quanLyNgonNgu.layHeader());
        if (yeuCau.tag(TheHePhienTag.class) == null) {
            builder.tag(TheHePhienTag.class, new TheHePhienTag(sessionManager.getTheHePhien()));
        }
        return chain.proceed(builder.build());
    }

    static boolean cungOrigin(@NonNull HttpUrl a, @NonNull HttpUrl b) {
        return a.scheme().equalsIgnoreCase(b.scheme())
                && a.host().equalsIgnoreCase(b.host())
                && a.port() == b.port();
    }
}
