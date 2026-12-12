package com.nhom13.quanlymuontra.ui.dangkycho;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.Event;
import com.nhom13.quanlymuontra.data.repository.ApiCallback;
import com.nhom13.quanlymuontra.data.repository.DangKyChoRepository;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import com.nhom13.quanlymuontra.generated.model.DangKyChoRequest;
import com.nhom13.quanlymuontra.ui.dangkycho.TrinhBayLoiDangKyCho.PhanLoai;
import java.util.UUID;

/**
 * Gửi một đăng ký chờ, dùng chung cho SCR-SV-03 và SCR-SV-04 (UI-Screens 5.3, 5.4). Mỗi ViewModel
 * sở hữu một đối tượng; không phải ViewModel (cùng kiểu với {@code CongQuyenMuon}).
 *
 * <p>Chống gửi trùng (FA 3.11): trong lúc một yêu cầu đang chạy, {@link #gui} trả {@code false}
 * ngay. Sau lỗi "chưa xác định kết quả" thì cũng không gửi lại cho tới khi {@link #choPhepGuiLai()}
 * được gọi (ViewModel gọi khi màn hình tải lại, tức sinh viên đã được đưa tới SCR-SV-08 để kiểm tra
 * rồi quay về). Cuộc gọi ghi đã phát không bị hủy khi ViewModel bị dọn (FA 3.11).
 */
public final class GuiDangKyCho {

    /** Kết quả một lần gửi: thành công (có đăng ký chờ) hoặc lỗi đã phân loại. */
    public static final class KetQua {
        @Nullable private final DangKyCho dangKyCho;
        @Nullable private final LoiDangKyCho loi;

        private KetQua(@Nullable DangKyCho dangKyCho, @Nullable LoiDangKyCho loi) {
            this.dangKyCho = dangKyCho;
            this.loi = loi;
        }

        static KetQua thanhCong(@NonNull DangKyCho dangKyCho) {
            return new KetQua(dangKyCho, null);
        }

        static KetQua thatBai(@NonNull LoiDangKyCho loi) {
            return new KetQua(null, loi);
        }

        public boolean laThanhCong() {
            return dangKyCho != null;
        }

        /** Đăng ký chờ vừa tạo; {@code null} khi lỗi. */
        @Nullable
        public DangKyCho getDangKyCho() {
            return dangKyCho;
        }

        /** Lỗi đã phân loại; {@code null} khi thành công. */
        @Nullable
        public LoiDangKyCho getLoi() {
            return loi;
        }
    }

    private final DangKyChoRepository repository;
    private final MutableLiveData<Boolean> dangGui = new MutableLiveData<>(false);
    private final MutableLiveData<Event<KetQua>> ketQua = new MutableLiveData<>();
    private boolean dangChay = false;
    private boolean chuaXacDinh = false;

    public GuiDangKyCho(@NonNull DangKyChoRepository repository) {
        this.repository = repository;
    }

    /** {@code true} trong lúc yêu cầu đang chạy; giao diện dùng để vô hiệu nút. */
    @NonNull
    public LiveData<Boolean> getDangGui() {
        return dangGui;
    }

    /** Kết quả, phát một lần (đọc bằng {@code getContentIfNotHandled}). */
    @NonNull
    public LiveData<Event<KetQua>> getKetQua() {
        return ketQua;
    }

    /**
     * Gửi đăng ký chờ cho một loại ở một phòng.
     *
     * @return {@code false} nếu bị bỏ qua vì đang gửi hoặc đang chờ sinh viên kiểm tra danh sách
     */
    public boolean gui(@NonNull UUID maPhong, @NonNull UUID maLoai) {
        if (dangChay || chuaXacDinh) {
            return false;
        }
        dangChay = true;
        dangGui.setValue(true);
        DangKyChoRequest yeuCau = new DangKyChoRequest();
        yeuCau.setMaPhong(maPhong);
        yeuCau.setMaLoai(maLoai);
        repository.svDangKyCho(
                yeuCau,
                new ApiCallback<DangKyCho>() {
                    @Override
                    public void onSuccess(@Nullable DangKyCho dangKy) {
                        dangChay = false;
                        dangGui.setValue(false);
                        String ma = dangKy == null ? null : dangKy.getMaDangKy();
                        if (dangKy == null || ma == null || ma.isEmpty()) {
                            // 2xx nhưng không đọc được kết quả: không biết đã tạo hay chưa.
                            chuaXacDinh = true;
                            ketQua.setValue(
                                    new Event<>(
                                            KetQua.thatBai(
                                                    new LoiDangKyCho(
                                                            PhanLoai.CHUA_XAC_DINH,
                                                            ApiError.mang()))));
                            return;
                        }
                        ketQua.setValue(new Event<>(KetQua.thanhCong(dangKy)));
                    }

                    @Override
                    public void onError(@NonNull ApiError loi) {
                        dangChay = false;
                        dangGui.setValue(false);
                        PhanLoai phanLoai = TrinhBayLoiDangKyCho.phanLoaiGui(loi);
                        if (phanLoai == PhanLoai.CHUA_XAC_DINH) {
                            chuaXacDinh = true;
                        }
                        ketQua.setValue(
                                new Event<>(KetQua.thatBai(new LoiDangKyCho(phanLoai, loi))));
                    }
                });
        return true;
    }

    /** Sinh viên đã kiểm tra danh sách (màn hình tải lại): cho phép gửi lại. */
    public void choPhepGuiLai() {
        chuaXacDinh = false;
    }
}
