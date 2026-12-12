package com.nhom13.quanlymuontra.ui.phieuyeucau;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;
import com.nhom13.quanlymuontra.common.HangSo;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.Event;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.data.repository.ApiCallback;
import com.nhom13.quanlymuontra.data.repository.HoSoMuonRepository;
import com.nhom13.quanlymuontra.data.repository.PhieuYeuCauRepository;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuon;
import com.nhom13.quanlymuontra.ui.tracuu.BoHenGio;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiThietBiViewModel.HanhDong;
import java.time.Clock;
import retrofit2.Call;

/**
 * SCR-SV-07 Chi tiết phiếu yêu cầu mượn (UI-Screens 5.7, UF-SV-05, FA 3.8, 5.6; FC 6.2, 6.3, 7.5;
 * ĐX-FA-18).
 *
 * <p>Tải chi tiết theo mã phiếu (Safe Args chỉ truyền mã và cờ chế độ). {@link #load()} chỉ tải khi
 * {@code canTaiLai}; {@link #refresh()} tải vô điều kiện. Dữ liệu cũ giữ nguyên khi tải lại hoặc
 * lỗi để không nhấp nháy.
 *
 * <p>Chuỗi tải lại khi đếm ngược về 0 (ĐX-FA-18, FC 7.5), nằm ở đây theo FA 5.6:
 *
 * <ul>
 *   <li>Fragment đếm mỗi giây khi đang hiển thị và gọi {@link #veKhong()} khi còn 0 giây. Chuỗi chỉ
 *       bắt đầu khi phiếu còn ở trạng thái "cũ" ({@link ChiTietPhieuTrinhBay#conTrangThaiCu}) và
 *       không có lần tải thủ công đang chạy.
 *   <li>Lần tải lại 1 chạy ngay; các lần 2 đến {@link HangSo#SO_LAN_TAI_LAI_TOI_DA} chạy cách
 *       {@link HangSo#KHOANG_CACH_TAI_LAI_GIAY} giây sau khi lần trước có phản hồi. Máy chủ vẫn trả
 *       trạng thái cũ sau lần thứ 6 thì dừng và để người dùng làm mới thủ công.
 *   <li>Chuỗi bị hủy khi: rời màn hình ({@link #huyChuoiTaiLai()}), dữ liệu trả về đã đổi trạng
 *       thái hoặc hạn, lỗi, hoặc người dùng làm mới thủ công. Không bao giờ tự đổi trạng thái theo
 *       đồng hồ (ĐX-UF-04).
 * </ul>
 *
 * <p>Nút Tạo phiếu mới (Từ chối, Hết hạn) chạy cổng quyền mượn {@link CongQuyenMuon} (FA 5.3 quy
 * tắc 3).
 */
public final class ChiTietPhieuYeuCauViewModel extends ViewModel {

    private final PhieuYeuCauRepository phieuYeuCauRepository;
    private final CongQuyenMuon cong;
    private final BoHenGio boHenGio;
    private final Clock dongHo;

    private final MutableLiveData<UiState<PhieuYeuCauMuon>> chiTiet =
            new MutableLiveData<>(UiState.<PhieuYeuCauMuon>dangTai(null));
    private final MutableLiveData<Boolean> dangCapNhatSauVeKhong = new MutableLiveData<>(false);

    @Nullable private String maPhieu;
    private boolean canTaiLai = true;
    private int lanTai = 0;
    @Nullable private Call<PhieuYeuCauMuon> callDangChay;

    private boolean chuoiDangChay = false;
    private boolean daHetLuot = false;
    private int soLanDaTaiLai = 0;
    @Nullable private Runnable huyHenGio;

    public ChiTietPhieuYeuCauViewModel(
            @NonNull PhieuYeuCauRepository phieuYeuCauRepository,
            @NonNull HoSoMuonRepository hoSoMuonRepository,
            @NonNull BoHenGio boHenGio,
            @NonNull Clock dongHo) {
        this.phieuYeuCauRepository = phieuYeuCauRepository;
        this.cong = new CongQuyenMuon(hoSoMuonRepository);
        this.boHenGio = boHenGio;
        this.dongHo = dongHo;
    }

    @NonNull
    public LiveData<UiState<PhieuYeuCauMuon>> getChiTiet() {
        return chiTiet;
    }

    /** {@code true} từ lúc về 0 tới khi chuỗi tải lại kết thúc: bộ đếm hiện "Đang cập nhật". */
    @NonNull
    public LiveData<Boolean> getDangCapNhatSauVeKhong() {
        return dangCapNhatSauVeKhong;
    }

    @NonNull
    public LiveData<Boolean> getDangKiemTraQuyen() {
        return cong.getDangKiemTra();
    }

    @NonNull
    public LiveData<ApiError> getLoiKiemTraQuyen() {
        return cong.getLoi();
    }

    @NonNull
    public LiveData<Event<CongQuyenMuon.KetQua>> getKetQuaCong() {
        return cong.getKetQua();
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
        taiThuCong();
    }

    /**
     * Tải vô điều kiện: kéo để làm mới, Thử lại. Hủy chuỗi tải lại đang chạy và cho phép chuỗi mới.
     */
    public void refresh() {
        canTaiLai = false;
        taiThuCong();
    }

    /** Fragment gọi ở {@code onDestroyView} khi không phải xoay màn hình. */
    public void danhDauCanTaiLai() {
        canTaiLai = true;
    }

    /** Sinh viên chọn Tạo phiếu mới: chạy cổng quyền mượn (FA 5.3 quy tắc 3). */
    public void chonTaoPhieuMoi() {
        cong.kiemTra(HanhDong.DAT_TRUOC);
    }

    // ---------------------------------------------------------------- đếm ngược về 0 (ĐX-FA-18)

    /**
     * Fragment gọi khi bộ đếm đã về 0. Bỏ qua khi: chuỗi đang chạy, đã dùng hết lượt (tới khi người
     * dùng làm mới), đang có lần tải thủ công, hoặc phiếu không còn ở trạng thái "cũ".
     */
    public void veKhong() {
        if (chuoiDangChay || daHetLuot) {
            return;
        }
        UiState<PhieuYeuCauMuon> hienTai = chiTiet.getValue();
        if (hienTai == null || hienTai.getTrangThai() == UiState.TrangThai.DANG_TAI) {
            return;
        }
        PhieuYeuCauMuon phieu = hienTai.getDuLieu();
        if (phieu == null || !ChiTietPhieuTrinhBay.conTrangThaiCu(phieu, dongHo.instant())) {
            return;
        }
        chuoiDangChay = true;
        soLanDaTaiLai = 0;
        dangCapNhatSauVeKhong.setValue(true);
        taiLaiSauVeKhong();
    }

    /** Fragment gọi ở {@code onStop} (rời màn hình): hủy lịch hẹn và kết thúc chuỗi. */
    public void huyChuoiTaiLai() {
        ketThucChuoi();
    }

    private void taiLaiSauVeKhong() {
        soLanDaTaiLai++;
        tai(true);
    }

    private void tiepTucChuoi(@NonNull PhieuYeuCauMuon phieu) {
        if (!ChiTietPhieuTrinhBay.conTrangThaiCu(phieu, dongHo.instant())) {
            ketThucChuoi();
            return;
        }
        if (soLanDaTaiLai >= HangSo.SO_LAN_TAI_LAI_TOI_DA) {
            daHetLuot = true;
            ketThucChuoi();
            return;
        }
        huyHenGio =
                boHenGio.datLich(
                        new Runnable() {
                            @Override
                            public void run() {
                                huyHenGio = null;
                                if (chuoiDangChay) {
                                    taiLaiSauVeKhong();
                                }
                            }
                        },
                        HangSo.KHOANG_CACH_TAI_LAI_GIAY * 1000L);
    }

    private void ketThucChuoi() {
        if (huyHenGio != null) {
            huyHenGio.run();
            huyHenGio = null;
        }
        chuoiDangChay = false;
        if (!Boolean.FALSE.equals(dangCapNhatSauVeKhong.getValue())) {
            dangCapNhatSauVeKhong.setValue(false);
        }
    }

    // ---------------------------------------------------------------- tải

    private void taiThuCong() {
        ketThucChuoi();
        daHetLuot = false;
        tai(false);
    }

    private void tai(final boolean tuChuoi) {
        final String ma = maPhieu;
        if (ma == null) {
            return;
        }
        huyCall();
        final int lan = ++lanTai;
        UiState<PhieuYeuCauMuon> hienTai = chiTiet.getValue();
        chiTiet.setValue(
                UiState.<PhieuYeuCauMuon>dangTai(hienTai == null ? null : hienTai.getDuLieu()));
        callDangChay =
                phieuYeuCauRepository.svChiTietPhieuYeuCauMuon(
                        ma,
                        new ApiCallback<PhieuYeuCauMuon>() {
                            @Override
                            public void onSuccess(@Nullable PhieuYeuCauMuon ketQua) {
                                if (lan != lanTai) {
                                    return;
                                }
                                if (ketQua == null) {
                                    chiTiet.setValue(
                                            UiState.<PhieuYeuCauMuon>loi(
                                                    ApiError.http(500, null, null, null, null),
                                                    duLieuHienCo()));
                                    if (tuChuoi) {
                                        ketThucChuoi();
                                    }
                                    return;
                                }
                                chiTiet.setValue(UiState.thanhCong(ketQua));
                                if (tuChuoi && chuoiDangChay) {
                                    tiepTucChuoi(ketQua);
                                }
                            }

                            @Override
                            public void onError(@NonNull ApiError loi) {
                                if (lan != lanTai || loi.getLoai() == ApiError.Loai.HUY) {
                                    return;
                                }
                                chiTiet.setValue(UiState.<PhieuYeuCauMuon>loi(loi, duLieuHienCo()));
                                if (tuChuoi) {
                                    ketThucChuoi();
                                }
                            }
                        });
    }

    @Nullable
    private PhieuYeuCauMuon duLieuHienCo() {
        UiState<PhieuYeuCauMuon> hienTai = chiTiet.getValue();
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
        ketThucChuoi();
        cong.huy();
        super.onCleared();
    }
}
