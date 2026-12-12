package com.nhom13.quanlymuontra.ui.dangkycho;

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
import com.nhom13.quanlymuontra.data.repository.DangKyChoRepository;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import com.nhom13.quanlymuontra.generated.model.DangKyChoPage;
import com.nhom13.quanlymuontra.ui.dangkycho.TrinhBayLoiDangKyCho.PhanLoai;
import com.nhom13.quanlymuontra.ui.tracuu.BoHenGio;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.time.Clock;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import retrofit2.Call;

/**
 * SCR-SV-08 Danh sách đăng ký chờ của tôi (UI-Screens 5.8, UF-SV-04, FA 5.1, 5.6; FC 6.2, 6.3).
 *
 * <ul>
 *   <li>Thứ tự dòng do máy chủ quyết định (mới nhất trước), client không sắp xếp lại (FA 3.10).
 *       Tải, tải thêm, làm mới và {@code canTaiLai} giống SCR-SV-06.
 *   <li>Rời danh sách / Từ chối nhận: {@link #yeuCauRoi} mở hộp xác nhận, {@link #xacNhanRoi()} mới
 *       gọi máy chủ. Thành công thì tải lại danh sách từ trang 1. 409 hoặc 404 thì báo và tải lại,
 *       không tự gọi lại (FA 3.4).
 *   <li>Lỗi mạng, quá thời gian hoặc bị hủy khi rời là "chưa xác định kết quả" (FA 3.11): tải lại
 *       danh sách để sinh viên thấy trạng thái thật và không cho rời lại cho tới khi tải lại thành
 *       công. Cuộc gọi rời không bị hủy khi {@code onCleared}.
 *   <li>Nhịp đếm ngược của các dòng Đã thông báo do Fragment điều khiển (một nhịp chung). Khi có
 *       dòng qua hạn giữ chỗ mà máy chủ vẫn trả Đã thông báo, {@link #veKhong()} tải lại từ trang 1
 *       tối đa {@link HangSo#SO_LAN_TAI_LAI_TOI_DA} lần, cách {@link
 *       HangSo#KHOANG_CACH_TAI_LAI_GIAY} giây kể từ lần thứ hai (ĐX-FA-18); chỉ gọi lại khi trạng
 *       thái ở máy còn cũ. Hết lượt thì dừng, không tự chuyển trạng thái.
 * </ul>
 */
public final class DanhSachDangKyChoViewModel extends ViewModel {

    private final DangKyChoRepository dangKyChoRepository;
    private final BoHenGio boHenGio;
    private final Clock dongHo;

    private final MutableLiveData<UiState<List<DangKyCho>>> danhSach =
            new MutableLiveData<>(UiState.<List<DangKyCho>>dangTai(null));
    private final MutableLiveData<TrangThaiTaiThem> taiThem =
            new MutableLiveData<>(TrangThaiTaiThem.KHONG);
    private final MutableLiveData<Boolean> dangCapNhatSauVeKhong = new MutableLiveData<>(false);
    private final MutableLiveData<Event<DangKyCho>> yeuCauXacNhanRoi = new MutableLiveData<>();
    private final MutableLiveData<Event<Boolean>> dongHopXacNhan = new MutableLiveData<>();
    private final MutableLiveData<LoiDangKyCho> thongBao = new MutableLiveData<>();

    private final List<DangKyCho> daTai = new ArrayList<>();
    private boolean canTaiLai = true;
    private int lanTai = 0;
    private int trangDaTai = 0;
    private int tongSo = 0;
    private boolean hetTrang = false;
    @Nullable private Call<DangKyChoPage> callDangChay;

    private boolean chuoiDangChay = false;
    private boolean daHetLuot = false;
    private int soLanDaTaiLai = 0;
    @Nullable private Runnable huyHenGio;

    @Nullable private DangKyCho dangXacNhan;
    private boolean dangRoi = false;
    private boolean chuaXacDinh = false;

    public DanhSachDangKyChoViewModel(
            @NonNull DangKyChoRepository dangKyChoRepository,
            @NonNull BoHenGio boHenGio,
            @NonNull Clock dongHo) {
        this.dangKyChoRepository = dangKyChoRepository;
        this.boHenGio = boHenGio;
        this.dongHo = dongHo;
    }

    @NonNull
    public LiveData<UiState<List<DangKyCho>>> getDanhSach() {
        return danhSach;
    }

    @NonNull
    public LiveData<TrangThaiTaiThem> getTaiThem() {
        return taiThem;
    }

    /**
     * {@code true} trong lúc chuỗi tải lại sau khi bộ đếm về 0 đang chạy (bộ đếm hiện chỉ báo cập
     * nhật).
     */
    @NonNull
    public LiveData<Boolean> getDangCapNhatSauVeKhong() {
        return dangCapNhatSauVeKhong;
    }

    /** Sinh viên bấm Rời danh sách / Từ chối nhận: Fragment mở hộp xác nhận (phát một lần). */
    @NonNull
    public LiveData<Event<DangKyCho>> getYeuCauXacNhanRoi() {
        return yeuCauXacNhanRoi;
    }

    /**
     * Thao tác rời đã có kết quả (thành công hay lỗi): Fragment đóng hộp xác nhận (phát một lần).
     */
    @NonNull
    public LiveData<Event<Boolean>> getDongHopXacNhan() {
        return dongHopXacNhan;
    }

    /** Lỗi của thao tác rời gần nhất; {@code null} khi không có hoặc sau khi người dùng làm mới. */
    @NonNull
    public LiveData<LoiDangKyCho> getThongBao() {
        return thongBao;
    }

    /** Tải nếu đang cần tải lại (mở màn hình hoặc quay lại từ ngăn xếp). */
    public void load() {
        if (!canTaiLai) {
            return;
        }
        canTaiLai = false;
        taiThuCong();
    }

    /** Tải vô điều kiện từ trang 1: kéo để làm mới hoặc Thử lại. */
    public void refresh() {
        canTaiLai = false;
        taiThuCong();
    }

    /** Fragment gọi ở {@code onDestroyView} khi không phải xoay màn hình. */
    public void danhDauCanTaiLai() {
        canTaiLai = true;
    }

    // ---------------------------------------------------------------- rời danh sách

    /**
     * Sinh viên chọn Rời danh sách (Đang chờ) hoặc Từ chối nhận (Đã thông báo). Bỏ qua khi đang
     * rời, khi đang chờ kiểm tra sau lỗi chưa xác định, hoặc khi dòng không có hành động.
     */
    public void yeuCauRoi(@NonNull DangKyCho dong) {
        if (dangRoi || chuaXacDinh) {
            return;
        }
        if (!DangKyChoTrinhBay.coNutHanhDong(DangKyChoTrinhBay.khoi(dong))) {
            return;
        }
        dangXacNhan = dong;
        yeuCauXacNhanRoi.setValue(new Event<>(dong));
    }

    /**
     * Sinh viên bấm nút xác nhận trong hộp: gọi máy chủ.
     *
     * @return {@code false} nếu không gọi (không có đăng ký đang xác nhận, đang rời, hoặc đang chờ
     *     kiểm tra); Fragment phải đóng hộp vì sẽ không có kết quả
     */
    public boolean xacNhanRoi() {
        final DangKyCho dong = dangXacNhan;
        if (dong == null || dong.getMaDangKy() == null || dangRoi || chuaXacDinh) {
            return false;
        }
        ketThucChuoi();
        dangRoi = true;
        thongBao.setValue(null);
        dangKyChoRepository.svRoiDangKyCho(
                dong.getMaDangKy(),
                new ApiCallback<DangKyCho>() {
                    @Override
                    public void onSuccess(@Nullable DangKyCho ketQua) {
                        ketThucRoi();
                        taiTrangDau(false);
                    }

                    @Override
                    public void onError(@NonNull ApiError loi) {
                        khiRoiLoi(loi);
                    }
                });
        return true;
    }

    private void ketThucRoi() {
        dangRoi = false;
        dangXacNhan = null;
        dongHopXacNhan.setValue(new Event<>(Boolean.TRUE));
    }

    private void khiRoiLoi(@NonNull ApiError loi) {
        PhanLoai phanLoai = TrinhBayLoiDangKyCho.phanLoaiRoi(loi);
        ketThucRoi();
        thongBao.setValue(new LoiDangKyCho(phanLoai, loi));
        if (phanLoai == PhanLoai.CHUA_XAC_DINH) {
            chuaXacDinh = true;
            taiTrangDau(false);
        } else if (phanLoai == PhanLoai.DA_THAY_DOI) {
            taiTrangDau(false);
        }
    }

    // ---------------------------------------------------------------- chuỗi tải lại khi bộ đếm về
    // 0

    /**
     * Fragment gọi mỗi nhịp. Nếu có dòng đã qua hạn giữ chỗ mà trạng thái ở máy còn Đã thông báo
     * thì bắt đầu chuỗi tải lại. Không làm gì khi chuỗi đang chạy, đã hết lượt, chưa có dữ liệu
     * hoặc không có dòng cũ.
     */
    public void veKhong() {
        if (chuoiDangChay || daHetLuot) {
            return;
        }
        if (!DangKyChoTrinhBay.coDongTrangThaiCu(dongHienCo(), dongHo.instant())) {
            return;
        }
        chuoiDangChay = true;
        soLanDaTaiLai = 0;
        dangCapNhatSauVeKhong.setValue(true);
        taiLaiSauVeKhong();
    }

    /** Fragment gọi ở {@code onStop}: dừng chuỗi và bỏ lịch hẹn. */
    public void huyChuoiTaiLai() {
        ketThucChuoi();
    }

    private void taiLaiSauVeKhong() {
        soLanDaTaiLai++;
        taiTrangDau(true);
    }

    private void tiepTucChuoi() {
        if (!DangKyChoTrinhBay.coDongTrangThaiCu(dongHienCo(), dongHo.instant())) {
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
                        () -> {
                            huyHenGio = null;
                            if (chuoiDangChay) {
                                taiLaiSauVeKhong();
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

    @Nullable
    private List<DangKyCho> dongHienCo() {
        UiState<List<DangKyCho>> hienTai = danhSach.getValue();
        if (hienTai == null || hienTai.getTrangThai() != UiState.TrangThai.THANH_CONG) {
            return null;
        }
        return hienTai.getDuLieu();
    }

    // ---------------------------------------------------------------- tải

    /**
     * Tải do người dùng hoặc do mở màn hình: dừng chuỗi cũ, cho phép chuỗi mới và xóa thông báo lỗi
     * cũ.
     */
    private void taiThuCong() {
        ketThucChuoi();
        daHetLuot = false;
        thongBao.setValue(null);
        taiTrangDau(false);
    }

    private void taiTrangDau(final boolean tuChuoi) {
        huy();
        final int lan = ++lanTai;
        UiState<List<DangKyCho>> hienTai = danhSach.getValue();
        final List<DangKyCho> dongCu = hienTai == null ? null : hienTai.getDuLieu();
        taiThem.setValue(TrangThaiTaiThem.KHONG);
        danhSach.setValue(UiState.<List<DangKyCho>>dangTai(dongCu));
        callDangChay =
                dangKyChoRepository.svDsDangKyCho(
                        1,
                        HangSo.KICH_THUOC_TRANG,
                        new ApiCallback<DangKyChoPage>() {
                            @Override
                            public void onSuccess(@Nullable DangKyChoPage trang) {
                                if (lan != lanTai) {
                                    return;
                                }
                                daTai.clear();
                                int soDong = themDong(trang);
                                trangDaTai = 1;
                                capNhatTong(trang, soDong);
                                // Danh sách đã tải lại từ máy chủ: sinh viên đã thấy trạng thái
                                // thật.
                                chuaXacDinh = false;
                                phatDanhSach();
                                if (tuChuoi && chuoiDangChay) {
                                    tiepTucChuoi();
                                }
                            }

                            @Override
                            public void onError(@NonNull ApiError loi) {
                                if (lan != lanTai || loi.getLoai() == ApiError.Loai.HUY) {
                                    return;
                                }
                                danhSach.setValue(UiState.<List<DangKyCho>>loi(loi, dongCu));
                                if (tuChuoi) {
                                    ketThucChuoi();
                                }
                            }
                        });
    }

    /**
     * Tải trang kế khi cuộn tới cuối, nếu đang có kết quả, chưa đủ {@code tongSo} và chưa đang tải
     * thêm.
     */
    public void taiThemTrang() {
        UiState<List<DangKyCho>> hienTai = danhSach.getValue();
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
                dangKyChoRepository.svDsDangKyCho(
                        trang,
                        HangSo.KICH_THUOC_TRANG,
                        new ApiCallback<DangKyChoPage>() {
                            @Override
                            public void onSuccess(@Nullable DangKyChoPage ketQua) {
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

    private int themDong(@Nullable DangKyChoPage trang) {
        if (trang == null || trang.getDanhSach() == null) {
            return 0;
        }
        daTai.addAll(trang.getDanhSach());
        return trang.getDanhSach().size();
    }

    /** Dừng tải thêm khi đủ {@code tongSo} hoặc máy chủ trả trang rỗng (tránh lặp vô hạn). */
    private void capNhatTong(@Nullable DangKyChoPage trang, int soDongVuaNhan) {
        Integer tong = trang == null ? null : trang.getTongSo();
        tongSo = tong == null ? daTai.size() : tong;
        hetTrang = soDongVuaNhan == 0 || daTai.size() >= tongSo;
    }

    private void phatDanhSach() {
        if (daTai.isEmpty()) {
            danhSach.setValue(UiState.<List<DangKyCho>>rong());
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

    /** Hủy các truy vấn đọc và lịch hẹn; cuộc gọi rời đã phát không bị hủy (FA 3.11). */
    @Override
    protected void onCleared() {
        huy();
        ketThucChuoi();
        super.onCleared();
    }
}
