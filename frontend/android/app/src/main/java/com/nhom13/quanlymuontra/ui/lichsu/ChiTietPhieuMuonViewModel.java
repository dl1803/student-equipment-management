package com.nhom13.quanlymuontra.ui.lichsu;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.data.repository.ApiCallback;
import com.nhom13.quanlymuontra.data.repository.PhieuMuonRepository;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonSV;
import retrofit2.Call;

/**
 * SCR-SV-10 Chi tiết phiếu mượn (UI-Screens 5.10, UF-SV-06, FA 3.9, 5.1, 5.6, 5.7; FC 6.2, 6.3).
 *
 * <p>Tải chi tiết theo mã phiếu (Safe Args chỉ truyền mã). {@link #load()} chỉ tải khi {@code
 * canTaiLai}; {@link #refresh()} tải vô điều kiện. Dữ liệu cũ giữ nguyên khi tải lại hoặc lỗi để
 * không nhấp nháy. ViewModel chỉ giữ dữ liệu trong bộ nhớ: URL ảnh có chữ ký (hết hạn sau 10 phút)
 * không được ghi đâu khác (FA 5.7).
 *
 * <p>Ảnh hết hạn (FA 3.9, FA 5.7, UF-SV-06 E2): khi màn hình báo một dải ảnh không tải được ({@link
 * #baoLoiAnh()}), tải lại chi tiết để lấy URL mới <b>đúng một lần</b>, rồi dừng; nếu ảnh vẫn lỗi
 * thì dải ảnh hiển thị khối "Không tải được ảnh" và không tự tải lại nữa. Lượt tải lại này chỉ được
 * cấp lại khi mở màn hình ({@link #load()}) hoặc người dùng chủ động làm mới ({@link #refresh()}).
 */
public final class ChiTietPhieuMuonViewModel extends ViewModel {

    private final PhieuMuonRepository phieuMuonRepository;

    private final MutableLiveData<UiState<PhieuMuonSV>> chiTiet =
            new MutableLiveData<>(UiState.<PhieuMuonSV>dangTai(null));

    @Nullable private String maPhieu;
    private boolean canTaiLai = true;
    private boolean daTaiLaiViAnh = false;
    private boolean dangTai = false;
    private int lanTai = 0;
    @Nullable private Call<PhieuMuonSV> callDangChay;

    public ChiTietPhieuMuonViewModel(@NonNull PhieuMuonRepository phieuMuonRepository) {
        this.phieuMuonRepository = phieuMuonRepository;
    }

    @NonNull
    public LiveData<UiState<PhieuMuonSV>> getChiTiet() {
        return chiTiet;
    }

    /** Nhận mã phiếu từ Safe Args. Chỉ lần gọi đầu có tác dụng. */
    public void khoiTao(@NonNull String ma) {
        if (maPhieu == null) {
            maPhieu = ma;
        }
    }

    /**
     * Tải nếu đang cần tải lại (mở màn hình hoặc quay lại từ ngăn xếp); xoay màn hình không tải lại
     * (FA 5.6).
     */
    public void load() {
        if (!canTaiLai) {
            return;
        }
        canTaiLai = false;
        daTaiLaiViAnh = false;
        tai();
    }

    /**
     * Tải vô điều kiện: kéo để làm mới, Thử lại, nút Tải lại của khối lỗi ảnh. Cấp lại lượt tải lại
     * vì ảnh.
     */
    public void refresh() {
        canTaiLai = false;
        daTaiLaiViAnh = false;
        tai();
    }

    /** Fragment gọi ở {@code onDestroyView} khi không phải xoay màn hình. */
    public void danhDauCanTaiLai() {
        canTaiLai = true;
    }

    /**
     * Màn hình báo có ảnh không tải được (URL có thể đã hết hạn). Tải lại chi tiết đúng một lần; bỏ
     * qua nếu đã dùng lượt, đang có lần tải khác (kết quả của nó sẽ thay URL), hoặc chưa có dữ liệu
     * hiển thị thành công.
     */
    public void baoLoiAnh() {
        if (daTaiLaiViAnh || dangTai || maPhieu == null) {
            return;
        }
        UiState<PhieuMuonSV> hienTai = chiTiet.getValue();
        if (hienTai == null || hienTai.getTrangThai() != UiState.TrangThai.THANH_CONG) {
            return;
        }
        daTaiLaiViAnh = true;
        tai();
    }

    // ---------------------------------------------------------------- tải

    private void tai() {
        final String ma = maPhieu;
        if (ma == null) {
            return;
        }
        huyCall();
        final int lan = ++lanTai;
        dangTai = true;
        chiTiet.setValue(UiState.<PhieuMuonSV>dangTai(duLieuHienCo()));
        callDangChay =
                phieuMuonRepository.svChiTietPhieuMuon(
                        ma,
                        new ApiCallback<PhieuMuonSV>() {
                            @Override
                            public void onSuccess(@Nullable PhieuMuonSV ketQua) {
                                if (lan != lanTai) {
                                    return;
                                }
                                dangTai = false;
                                if (ketQua == null) {
                                    chiTiet.setValue(
                                            UiState.<PhieuMuonSV>loi(
                                                    ApiError.http(500, null, null, null, null),
                                                    duLieuHienCo()));
                                    return;
                                }
                                chiTiet.setValue(UiState.thanhCong(ketQua));
                            }

                            @Override
                            public void onError(@NonNull ApiError loi) {
                                if (lan != lanTai || loi.getLoai() == ApiError.Loai.HUY) {
                                    return;
                                }
                                dangTai = false;
                                chiTiet.setValue(UiState.<PhieuMuonSV>loi(loi, duLieuHienCo()));
                            }
                        });
    }

    @Nullable
    private PhieuMuonSV duLieuHienCo() {
        UiState<PhieuMuonSV> hienTai = chiTiet.getValue();
        return hienTai == null ? null : hienTai.getDuLieu();
    }

    private void huyCall() {
        if (callDangChay != null) {
            callDangChay.cancel();
            callDangChay = null;
        }
    }

    @Override
    protected void onCleared() {
        huyCall();
        super.onCleared();
    }
}
