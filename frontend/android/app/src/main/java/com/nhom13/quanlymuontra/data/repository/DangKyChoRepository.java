package com.nhom13.quanlymuontra.data.repository;

import androidx.annotation.NonNull;
import com.nhom13.quanlymuontra.data.api.ApiErrorParser;
import com.nhom13.quanlymuontra.generated.api.SinhVienApi;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import com.nhom13.quanlymuontra.generated.model.DangKyChoPage;
import com.nhom13.quanlymuontra.generated.model.DangKyChoRequest;
import java.io.IOException;
import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

/**
 * Nguồn dữ liệu đăng ký chờ của sinh viên (FA 5.2, D13-L): đăng ký chờ ({@code svDangKyCho}), danh
 * sách của tôi ({@code svDsDangKyCho}) và rời danh sách / từ chối nhận ({@code svRoiDangKyCho}).
 * Mọi lỗi được chuẩn hóa thành {@code ApiError} (FA 3.2).
 *
 * <p>Hai thao tác ghi ({@code svDangKyCho}, {@code svRoiDangKyCho}) khác thao tác đọc ở chỗ lỗi
 * mạng, quá thời gian hoặc bị hủy sau khi gửi đi vẫn được báo là lỗi nhưng kết quả trên máy chủ là
 * chưa biết; phân loại "chưa xác định kết quả" do lớp giao diện làm (FA 3.11), kho chỉ trả lỗi đã
 * chuẩn hóa. Các hàm trả {@code Call} để ViewModel hủy khi cần; ViewModel không hủy cuộc gọi ghi
 * khi rời màn hình (FA 3.11).
 */
public final class DangKyChoRepository {

    private final SinhVienApi api;

    public DangKyChoRepository(@NonNull SinhVienApi api) {
        this.api = api;
    }

    /**
     * {@code POST /api/v1/sv/dang-ky-cho}: đăng ký chờ một loại thiết bị ở một phòng; thành công
     * trả 201.
     */
    @NonNull
    public Call<DangKyCho> svDangKyCho(
            @NonNull DangKyChoRequest yeuCau, @NonNull ApiCallback<DangKyCho> callback) {
        return enqueue(api.svDangKyCho(yeuCau, null), callback, false);
    }

    /** {@code GET /api/v1/sv/dang-ky-cho}: đăng ký chờ của tôi, mới nhất trước, phân trang từ 1. */
    @NonNull
    public Call<DangKyChoPage> svDsDangKyCho(
            int trang, int kichThuoc, @NonNull ApiCallback<DangKyChoPage> callback) {
        return enqueue(api.svDsDangKyCho(trang, kichThuoc, null), callback, true);
    }

    /**
     * {@code POST /api/v1/sv/dang-ky-cho/{ma}/roi}: rời danh sách (Đang chờ) hoặc từ chối nhận (Đã
     * thông báo).
     */
    @NonNull
    public Call<DangKyCho> svRoiDangKyCho(
            @NonNull String maDangKy, @NonNull ApiCallback<DangKyCho> callback) {
        return enqueue(api.svRoiDangKyCho(maDangKy, null), callback, false);
    }

    /**
     * @param thanBatBuoc {@code true} với thao tác đọc: phản hồi 2xx không có thân là lỗi hệ thống
     *     chung. {@code false} với thao tác ghi: phản hồi 2xx không có thân vẫn gọi {@code
     *     onSuccess(null)} vì yêu cầu đã được xử lý.
     */
    private static <T> Call<T> enqueue(
            @NonNull Call<T> call, @NonNull ApiCallback<T> callback, boolean thanBatBuoc) {
        call.enqueue(
                new Callback<T>() {
                    @Override
                    public void onResponse(@NonNull Call<T> goi, @NonNull Response<T> phanHoi) {
                        if (!phanHoi.isSuccessful()) {
                            callback.onError(ApiErrorParser.tuPhanHoiLoi(phanHoi));
                            return;
                        }
                        T thanPhanHoi = phanHoi.body();
                        if (thanBatBuoc && thanPhanHoi == null) {
                            callback.onError(ApiErrorParser.loiHeThongChung());
                            return;
                        }
                        callback.onSuccess(thanPhanHoi);
                    }

                    @Override
                    public void onFailure(@NonNull Call<T> goi, @NonNull Throwable loi) {
                        Throwable nguyenNhan =
                                loi instanceof IOException ? loi : new IOException(loi);
                        callback.onError(ApiErrorParser.tuNgoaiLe(goi, nguyenNhan));
                    }
                });
        return call;
    }
}
