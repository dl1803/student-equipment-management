package com.nhom13.quanlymuontra.ui.lichsu;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;
import com.nhom13.quanlymuontra.common.HangSo;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.data.repository.ApiCallback;
import com.nhom13.quanlymuontra.data.repository.PhieuMuonRepository;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonTomTat;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonTomTatPage;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import retrofit2.Call;

/**
 * SCR-SV-09 Lịch sử mượn/trả (UI-Screens 5.9, UF-SV-06, FA 5.1, 5.6; FC 6.2, 6.3).
 *
 * <ul>
 *   <li>Thứ tự dòng do máy chủ quyết định (mới nhất trước), client không sắp xếp lại (FA 3.10).
 *   <li>{@link #load()} chỉ tải khi {@code canTaiLai}: mở màn hình và quay lại từ ngăn xếp tải từ
 *       máy chủ, xoay màn hình không tải lại (ĐX-FC-22). {@link #refresh()} tải vô điều kiện từ
 *       trang 1, giữ dòng cũ cho tới khi có kết quả mới.
 *   <li>Tải thêm khi cuộn tới cuối cho đến đủ {@code tongSo}; lỗi tải thêm giữ các dòng đã có.
 *   <li>Chỉ có truy vấn đọc nên hủy im lặng được khi {@code onCleared} (FC 6.3). Không có hành động
 *       ghi.
 * </ul>
 */
public final class LichSuMuonTraViewModel extends ViewModel {

    private final PhieuMuonRepository phieuMuonRepository;

    private final MutableLiveData<UiState<List<PhieuMuonTomTat>>> danhSach =
            new MutableLiveData<>(UiState.<List<PhieuMuonTomTat>>dangTai(null));
    private final MutableLiveData<TrangThaiTaiThem> taiThem =
            new MutableLiveData<>(TrangThaiTaiThem.KHONG);

    private final List<PhieuMuonTomTat> daTai = new ArrayList<>();
    private boolean canTaiLai = true;
    private int lanTai = 0;
    private int trangDaTai = 0;
    private int tongSo = 0;
    private boolean hetTrang = false;
    @Nullable private Call<PhieuMuonTomTatPage> callDangChay;

    public LichSuMuonTraViewModel(@NonNull PhieuMuonRepository phieuMuonRepository) {
        this.phieuMuonRepository = phieuMuonRepository;
    }

    @NonNull
    public LiveData<UiState<List<PhieuMuonTomTat>>> getDanhSach() {
        return danhSach;
    }

    @NonNull
    public LiveData<TrangThaiTaiThem> getTaiThem() {
        return taiThem;
    }

    /** Tải nếu đang cần tải lại (mở màn hình hoặc quay lại từ ngăn xếp). */
    public void load() {
        if (!canTaiLai) {
            return;
        }
        canTaiLai = false;
        taiTrangDau();
    }

    /** Tải vô điều kiện từ trang 1: kéo để làm mới hoặc Thử lại. */
    public void refresh() {
        canTaiLai = false;
        taiTrangDau();
    }

    /** Fragment gọi ở {@code onDestroyView} khi không phải xoay màn hình. */
    public void danhDauCanTaiLai() {
        canTaiLai = true;
    }

    // ---------------------------------------------------------------- tải

    private void taiTrangDau() {
        huy();
        final int lan = ++lanTai;
        UiState<List<PhieuMuonTomTat>> hienTai = danhSach.getValue();
        final List<PhieuMuonTomTat> dongCu = hienTai == null ? null : hienTai.getDuLieu();
        taiThem.setValue(TrangThaiTaiThem.KHONG);
        danhSach.setValue(UiState.<List<PhieuMuonTomTat>>dangTai(dongCu));
        callDangChay =
                phieuMuonRepository.svDsPhieuMuon(
                        1,
                        HangSo.KICH_THUOC_TRANG,
                        new ApiCallback<PhieuMuonTomTatPage>() {
                            @Override
                            public void onSuccess(@Nullable PhieuMuonTomTatPage trang) {
                                if (lan != lanTai) {
                                    return;
                                }
                                daTai.clear();
                                int soDong = themDong(trang);
                                trangDaTai = 1;
                                capNhatTong(trang, soDong);
                                phatDanhSach();
                            }

                            @Override
                            public void onError(@NonNull ApiError loi) {
                                if (lan != lanTai || loi.getLoai() == ApiError.Loai.HUY) {
                                    return;
                                }
                                danhSach.setValue(UiState.<List<PhieuMuonTomTat>>loi(loi, dongCu));
                            }
                        });
    }

    /**
     * Tải trang kế khi cuộn tới cuối, nếu đang có kết quả, chưa đủ {@code tongSo} và chưa đang tải
     * thêm.
     */
    public void taiThemTrang() {
        UiState<List<PhieuMuonTomTat>> hienTai = danhSach.getValue();
        if (hienTai == null || hienTai.getTrangThai() != UiState.TrangThai.THANH_CONG) {
            return;
        }
        if (hetTrang || taiThem.getValue() != TrangThaiTaiThem.KHONG) {
            return;
        }
        taiTrangKe();
    }

    /** Thử lại trang kế sau lỗi tải thêm; các dòng đã có được giữ nguyên. */
    public void thuLaiTaiThem() {
        if (taiThem.getValue() == TrangThaiTaiThem.LOI) {
            taiTrangKe();
        }
    }

    private void taiTrangKe() {
        final int lan = lanTai;
        final int trang = trangDaTai + 1;
        taiThem.setValue(TrangThaiTaiThem.DANG_TAI);
        callDangChay =
                phieuMuonRepository.svDsPhieuMuon(
                        trang,
                        HangSo.KICH_THUOC_TRANG,
                        new ApiCallback<PhieuMuonTomTatPage>() {
                            @Override
                            public void onSuccess(@Nullable PhieuMuonTomTatPage ketQua) {
                                if (lan != lanTai) {
                                    return;
                                }
                                int soDong = themDong(ketQua);
                                trangDaTai = trang;
                                capNhatTong(ketQua, soDong);
                                phatDanhSach();
                                taiThem.setValue(TrangThaiTaiThem.KHONG);
                            }

                            @Override
                            public void onError(@NonNull ApiError loi) {
                                if (lan != lanTai || loi.getLoai() == ApiError.Loai.HUY) {
                                    return;
                                }
                                taiThem.setValue(TrangThaiTaiThem.LOI);
                            }
                        });
    }

    private int themDong(@Nullable PhieuMuonTomTatPage trang) {
        if (trang == null || trang.getDanhSach() == null) {
            return 0;
        }
        daTai.addAll(trang.getDanhSach());
        return trang.getDanhSach().size();
    }

    /** Dừng tải thêm khi đủ {@code tongSo} hoặc máy chủ trả trang rỗng (tránh lặp vô hạn). */
    private void capNhatTong(@Nullable PhieuMuonTomTatPage trang, int soDongVuaNhan) {
        Integer tong = trang == null ? null : trang.getTongSo();
        tongSo = tong == null ? daTai.size() : tong;
        hetTrang = soDongVuaNhan == 0 || daTai.size() >= tongSo;
    }

    private void phatDanhSach() {
        if (daTai.isEmpty()) {
            danhSach.setValue(UiState.<List<PhieuMuonTomTat>>rong());
        } else {
            danhSach.setValue(
                    UiState.thanhCong(Collections.unmodifiableList(new ArrayList<>(daTai))));
        }
    }

    private void huy() {
        if (callDangChay != null) {
            callDangChay.cancel();
            callDangChay = null;
        }
    }

    @Override
    protected void onCleared() {
        huy();
        super.onCleared();
    }
}
