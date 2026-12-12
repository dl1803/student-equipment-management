package com.nhom13.quanlymuontra.ui.bienban;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;
import com.nhom13.quanlymuontra.common.HangSo;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.data.repository.ApiCallback;
import com.nhom13.quanlymuontra.data.repository.ViPhamRepository;
import com.nhom13.quanlymuontra.generated.model.BienBanViPham;
import com.nhom13.quanlymuontra.generated.model.BienBanViPhamPage;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import retrofit2.Call;

/**
 * SCR-SV-11 Biên bản và phí phạt (UI-Screens 5.11, UF-SV-06, FA 5.1, 5.6; FC 6.2, 6.3).
 *
 * <ul>
 *   <li>Thứ tự dòng do máy chủ quyết định (mới nhất trước), client không sắp xếp lại (FA 3.10).
 *   <li>{@link #load()} chỉ tải khi {@code canTaiLai}: mở màn hình và quay lại từ ngăn xếp tải từ
 *       máy chủ, xoay màn hình không tải lại (ĐX-FC-22). {@link #refresh()} tải vô điều kiện từ
 *       trang 1, giữ dòng cũ cho tới khi có kết quả mới.
 *   <li>Tải thêm khi cuộn tới cuối cho đến đủ {@code tongSo}; lỗi tải thêm giữ các dòng đã có.
 *   <li>Tập mã biên bản đang mở rộng "Xem các khoản" nằm ở đây để sống qua xoay màn hình; chỉ là
 *       trạng thái hiển thị.
 *   <li>Chỉ có truy vấn đọc nên hủy im lặng được khi {@code onCleared} (FC 6.3). Không có hành động
 *       ghi.
 * </ul>
 */
public final class BienBanPhiPhatViewModel extends ViewModel {

    private final ViPhamRepository viPhamRepository;

    private final MutableLiveData<UiState<List<BienBanViPham>>> danhSach =
            new MutableLiveData<>(UiState.<List<BienBanViPham>>dangTai(null));
    private final MutableLiveData<TrangThaiTaiThem> taiThem =
            new MutableLiveData<>(TrangThaiTaiThem.KHONG);
    private final MutableLiveData<Set<String>> daMoRong =
            new MutableLiveData<>(Collections.<String>emptySet());

    private final List<BienBanViPham> daTai = new ArrayList<>();
    private boolean canTaiLai = true;
    private int lanTai = 0;
    private int trangDaTai = 0;
    private int tongSo = 0;
    private boolean hetTrang = false;
    @Nullable private Call<BienBanViPhamPage> callDangChay;

    public BienBanPhiPhatViewModel(@NonNull ViPhamRepository viPhamRepository) {
        this.viPhamRepository = viPhamRepository;
    }

    @NonNull
    public LiveData<UiState<List<BienBanViPham>>> getDanhSach() {
        return danhSach;
    }

    @NonNull
    public LiveData<TrangThaiTaiThem> getTaiThem() {
        return taiThem;
    }

    /** Tập mã biên bản đang mở rộng các khoản. */
    @NonNull
    public LiveData<Set<String>> getDaMoRong() {
        return daMoRong;
    }

    /** Bấm "Xem các khoản" / "Ẩn các khoản": đảo trạng thái mở rộng của một biên bản. */
    public void doiMoRong(@NonNull String maBienBan) {
        Set<String> hienTai = daMoRong.getValue();
        Set<String> moi = new HashSet<>(hienTai == null ? Collections.<String>emptySet() : hienTai);
        if (!moi.remove(maBienBan)) {
            moi.add(maBienBan);
        }
        daMoRong.setValue(Collections.unmodifiableSet(moi));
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
        UiState<List<BienBanViPham>> hienTai = danhSach.getValue();
        final List<BienBanViPham> dongCu = hienTai == null ? null : hienTai.getDuLieu();
        taiThem.setValue(TrangThaiTaiThem.KHONG);
        danhSach.setValue(UiState.<List<BienBanViPham>>dangTai(dongCu));
        callDangChay =
                viPhamRepository.svDsBienBanViPham(
                        1,
                        HangSo.KICH_THUOC_TRANG,
                        new ApiCallback<BienBanViPhamPage>() {
                            @Override
                            public void onSuccess(@Nullable BienBanViPhamPage trang) {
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
                                danhSach.setValue(UiState.<List<BienBanViPham>>loi(loi, dongCu));
                            }
                        });
    }

    /**
     * Tải trang kế khi cuộn tới cuối, nếu đang có kết quả, chưa đủ {@code tongSo} và chưa đang tải
     * thêm.
     */
    public void taiThemTrang() {
        UiState<List<BienBanViPham>> hienTai = danhSach.getValue();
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
                viPhamRepository.svDsBienBanViPham(
                        trang,
                        HangSo.KICH_THUOC_TRANG,
                        new ApiCallback<BienBanViPhamPage>() {
                            @Override
                            public void onSuccess(@Nullable BienBanViPhamPage ketQua) {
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

    private int themDong(@Nullable BienBanViPhamPage trang) {
        if (trang == null || trang.getDanhSach() == null) {
            return 0;
        }
        daTai.addAll(trang.getDanhSach());
        return trang.getDanhSach().size();
    }

    /** Dừng tải thêm khi đủ {@code tongSo} hoặc máy chủ trả trang rỗng (tránh lặp vô hạn). */
    private void capNhatTong(@Nullable BienBanViPhamPage trang, int soDongVuaNhan) {
        Integer tong = trang == null ? null : trang.getTongSo();
        tongSo = tong == null ? daTai.size() : tong;
        hetTrang = soDongVuaNhan == 0 || daTai.size() >= tongSo;
    }

    private void phatDanhSach() {
        if (daTai.isEmpty()) {
            danhSach.setValue(UiState.<List<BienBanViPham>>rong());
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
