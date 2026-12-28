package com.nhom13.quanlymuontra.data.repository;

import androidx.annotation.NonNull;
import com.nhom13.quanlymuontra.data.api.ApiErrorParser;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.model.BienBanViPhamPage;
import com.nhom13.quanlymuontra.generated.model.ViPhamPage;
import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

/**
 * Nhóm API biên bản và vi phạm của sinh viên (FA 5.2): {@code GET /sv/bien-ban-vi-pham} ({@code
 * svDsBienBanViPham}) cho SCR-SV-11 và {@code GET /sv/vi-pham} ({@code svDsViPham}) cho SCR-SV-12
 * (UI-Screens 5.11, 5.12).
 *
 * <p>Cả hai là truy vấn đọc: không đệm, không tự lặp, hủy im lặng được (FC 6.3). Phản hồi 200 không
 * có thân là lỗi hệ thống chung. Số tiền, loại khoản và số ngày trễ do máy chủ trả; lớp này không
 * tính gì (FA-07).
 */
public final class ViPhamRepository {

    private final SinhVienApi api;

    public ViPhamRepository(@NonNull SinhVienApi api) {
        this.api = api;
    }

    /**
     * {@code GET /sv/bien-ban-vi-pham}: biên bản của chính sinh viên, mới nhất trước (thứ tự do máy
     * chủ quyết định).
     */
    @NonNull
    public Call<BienBanViPhamPage> svDsBienBanViPham(
            int trang, int kichThuoc, @NonNull ApiCallback<BienBanViPhamPage> callback) {
        return docDi(api.svDsBienBanViPham(trang, kichThuoc, null), callback);
    }

    /**
     * {@code GET /sv/vi-pham}: vi phạm của chính sinh viên, gồm cả Không đến nhận, mới nhất trước.
     */
    @NonNull
    public Call<ViPhamPage> svDsViPham(
            int trang, int kichThuoc, @NonNull ApiCallback<ViPhamPage> callback) {
        return docDi(api.svDsViPham(trang, kichThuoc, null), callback);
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
