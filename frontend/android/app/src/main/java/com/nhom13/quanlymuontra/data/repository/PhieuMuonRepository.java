package com.nhom13.quanlymuontra.data.repository;

import androidx.annotation.NonNull;
import com.nhom13.quanlymuontra.data.api.ApiErrorParser;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonSV;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonTomTatPage;
import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

/**
 * Nhóm API phiếu mượn của sinh viên (FA 5.2): {@code GET /sv/phieu-muon} ({@code svDsPhieuMuon}) và
 * {@code GET /sv/phieu-muon/{ma}} ({@code svChiTietPhieuMuon}), dùng cho SCR-SV-09 và SCR-SV-10
 * (UI-Screens 5.9, 5.10).
 *
 * <p>Cả hai là truy vấn đọc: không đệm, không tự lặp, hủy im lặng được (FC 6.3). Phản hồi 200 không
 * có thân là lỗi hệ thống chung. Chi tiết có thêm lỗi 403 {@code KHONG_DU_QUYEN} (phiếu của người
 * khác) và 404 {@code KHONG_TIM_THAY}. URL ảnh trong chi tiết là URL có chữ ký hết hạn sau 10 phút;
 * lớp này không lưu chúng.
 */
public final class PhieuMuonRepository {

    private final SinhVienApi api;

    public PhieuMuonRepository(@NonNull SinhVienApi api) {
        this.api = api;
    }

    /**
     * {@code GET /sv/phieu-muon}: phiếu mượn của chính sinh viên, mới nhất trước (thứ tự do máy chủ
     * quyết định, client không sắp xếp lại, FA 3.10).
     */
    @NonNull
    public Call<PhieuMuonTomTatPage> svDsPhieuMuon(
            int trang, int kichThuoc, @NonNull ApiCallback<PhieuMuonTomTatPage> callback) {
        return docDi(api.svDsPhieuMuon(null, trang, kichThuoc), callback);
    }

    /**
     * {@code GET /sv/phieu-muon/{ma}}: chi tiết một phiếu mượn của sinh viên, kèm biên bản của
     * phiếu.
     */
    @NonNull
    public Call<PhieuMuonSV> svChiTietPhieuMuon(
            @NonNull String ma, @NonNull ApiCallback<PhieuMuonSV> callback) {
        return docDi(api.svChiTietPhieuMuon(ma, null), callback);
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
