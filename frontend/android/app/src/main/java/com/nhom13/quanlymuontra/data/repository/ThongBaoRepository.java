package com.nhom13.quanlymuontra.data.repository;

import androidx.annotation.NonNull;
import com.nhom13.quanlymuontra.data.api.ApiErrorParser;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.model.ThongBaoPage;
import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

/**
 * Nhóm API thông báo của sinh viên (FA 5.2): {@code GET /sv/thong-bao} ({@code svDsThongBao}) cho
 * SCR-SV-13 (UI-Screens 5.13, UF-SV-07).
 *
 * <p>Là truy vấn đọc: không đệm, không tự lặp, hủy im lặng được (FC 6.3). Phản hồi 200 không có
 * thân là lỗi hệ thống chung. Không có thao tác ghi: không đánh dấu đã đọc, không xóa (User-Flows
 * 3.8).
 */
public final class ThongBaoRepository {

    private final SinhVienApi api;

    public ThongBaoRepository(@NonNull SinhVienApi api) {
        this.api = api;
    }

    /**
     * {@code GET /sv/thong-bao}: thông báo của chính sinh viên, mới nhất trước (thứ tự do máy chủ
     * quyết định).
     */
    @NonNull
    public Call<ThongBaoPage> svDsThongBao(
            int trang, int kichThuoc, @NonNull ApiCallback<ThongBaoPage> callback) {
        return docDi(api.svDsThongBao(null, trang, kichThuoc), callback);
    }

    private static <T> Call<T> docDi(@NonNull Call<T> call, @NonNull ApiCallback<T> callback) {
        call.enqueue(
                new Callback<T>() {
                    @Override
                    public void onResponse(@NonNull Call<T> goi, @NonNull Response<T> phanHoi) {
                        if (!phanHoi.isSuccessful()) {
                            callback.onError(ApiErrorParser.tuPhanHoiLoi(phanHoi));
                            return;
                        }
                        T thanPhanHoi = phanHoi.body();
                        if (thanPhanHoi == null) {
                            callback.onError(ApiErrorParser.loiHeThongChung());
                            return;
                        }
                        callback.onSuccess(thanPhanHoi);
                    }

                    @Override
                    public void onFailure(@NonNull Call<T> goi, @NonNull Throwable loi) {
                        callback.onError(ApiErrorParser.tuNgoaiLe(goi, loi));
                    }
                });
        return call;
    }
}
