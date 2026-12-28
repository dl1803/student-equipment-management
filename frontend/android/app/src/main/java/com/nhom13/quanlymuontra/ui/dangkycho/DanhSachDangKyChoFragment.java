package com.nhom13.quanlymuontra.ui.dangkycho;

import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.DialogFragment;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModelProvider;
import androidx.navigation.NavController;
import androidx.navigation.NavDestination;
import androidx.navigation.fragment.NavHostFragment;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;
import com.nhom13.quanlymuontra.AppViewModelFactory;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.UngDung;
import com.nhom13.quanlymuontra.common.HangSo;
import com.nhom13.quanlymuontra.common.format.FormatThoiGian;
import com.nhom13.quanlymuontra.common.nhan.Tong;
import com.nhom13.quanlymuontra.common.widget.XacNhanDialogFragment;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.Event;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.databinding.FragmentDanhSachDangKyChoBinding;
import com.nhom13.quanlymuontra.databinding.ViewDangKyChoDauBinding;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.time.Instant;
import java.util.List;
import java.util.Objects;

/**
 * SCR-SV-08 Danh sách đăng ký chờ của tôi (UI-Screens 5.8, Wireframes SCR-SV-08, demo-ui-android,
 * FA 5.3, 5.6). Chỉ hiển thị và chuyển sự kiện; mọi quyết định tải và rời nằm ở {@link
 * DanhSachDangKyChoViewModel} (FC 6.2).
 *
 * <p>Một nhịp một giây chung cho mọi dòng Đã thông báo (chạy khi màn hình hiển thị, dừng ở {@code
 * onStop}); mỗi nhịp cập nhật các dòng đang hiện rồi báo ViewModel, ViewModel tự kiểm tra có dòng
 * qua hạn giữ chỗ hay không (ĐX-FA-18). Rời danh sách / Từ chối nhận luôn qua hộp xác nhận
 * (UI-Screens 3.5, DS CMP-26). Cờ {@code chuaXacDinhKetQua} (mở sau khi đăng ký chờ chưa xác định
 * kết quả) hiện khối cảnh báo kiểm tra danh sách trước khi đăng ký lại.
 */
public class DanhSachDangKyChoFragment extends Fragment {

    private static final long NHIP_MS = 1000L;
    private static final String KHOA_XAC_NHAN_ROI = "xacNhanRoiDangKyCho";
    private static final String TAG_XAC_NHAN_ROI = "xacNhanRoiDangKyCho";

    private FragmentDanhSachDangKyChoBinding _binding;
    private ViewDangKyChoDauBinding dau;
    private DanhSachDangKyChoViewModel viewModel;
    private DanhSachDangKyChoAdapter adapter;

    private final Handler nhip = new Handler(Looper.getMainLooper());
    private final Runnable viecNhip =
            new Runnable() {
                @Override
                public void run() {
                    capNhatNhip();
                    nhip.postDelayed(this, NHIP_MS);
                }
            };

    @NonNull
    private FragmentDanhSachDangKyChoBinding binding() {
        return Objects.requireNonNull(_binding);
    }

    @Nullable
    @Override
    public View onCreateView(
            @NonNull LayoutInflater inflater,
            @Nullable ViewGroup container,
            @Nullable Bundle savedInstanceState) {
        _binding = FragmentDanhSachDangKyChoBinding.inflate(inflater, container, false);
        binding().rvDangKyCho.setLayoutManager(new LinearLayoutManager(requireContext()));
        dau = ViewDangKyChoDauBinding.inflate(inflater, binding().rvDangKyCho, false);
        return _binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        UngDung ungDung = (UngDung) requireActivity().getApplication();
        viewModel =
                new ViewModelProvider(this, new AppViewModelFactory(ungDung.getAppContainer()))
                        .get(DanhSachDangKyChoViewModel.class);
        DanhSachDangKyChoFragmentArgs thamSo =
                DanhSachDangKyChoFragmentArgs.fromBundle(requireArguments());

        dau.evRong.datBieuTuong(R.drawable.ic_inbox);
        if (thamSo.getChuaXacDinhKetQua()) {
            dau.bannerChuaXacDinh.hienThi(
                    Tong.WARNING,
                    getString(R.string.gui_chua_xac_dinh_tieu_de),
                    getString(R.string.dang_ky_cho_chua_xac_dinh_gui),
                    null);
        } else {
            dau.bannerChuaXacDinh.an();
        }

        caiDanhSach();
        caiLamMoi();
        caiHopXacNhan();

        viewModel.getDanhSach().observe(getViewLifecycleOwner(), this::hienDanhSach);
        viewModel.getTaiThem().observe(getViewLifecycleOwner(), chan -> capNhatAdapter());
        viewModel
                .getDangCapNhatSauVeKhong()
                .observe(getViewLifecycleOwner(), dang -> capNhatNhip());
        viewModel.getYeuCauXacNhanRoi().observe(getViewLifecycleOwner(), this::moXacNhanRoi);
        viewModel
                .getDongHopXacNhan()
                .observe(
                        getViewLifecycleOwner(),
                        suKien -> {
                            if (suKien.getContentIfNotHandled() != null) {
                                dongHopXacNhan();
                            }
                        });
        viewModel.getThongBao().observe(getViewLifecycleOwner(), this::hienThongBao);
        viewModel.load();
    }

    @Override
    public void onStart() {
        super.onStart();
        nhip.removeCallbacks(viecNhip);
        nhip.post(viecNhip);
    }

    @Override
    public void onStop() {
        nhip.removeCallbacks(viecNhip);
        viewModel.huyChuoiTaiLai();
        super.onStop();
    }

    @Override
    public void onDestroyView() {
        // Xoay màn hình giữ dữ liệu; rời màn hình thì lần sau phải tải lại từ máy chủ (FA 5.6,
        // ĐX-FC-22).
        if (!requireActivity().isChangingConfigurations()) {
            viewModel.danhDauCanTaiLai();
        }
        nhip.removeCallbacks(viecNhip);
        binding().rvDangKyCho.setAdapter(null);
        adapter = null;
        dau = null;
        _binding = null;
        super.onDestroyView();
    }

    // ---------------------------------------------------------------- dựng điều khiển

    private void caiDanhSach() {
        adapter =
                new DanhSachDangKyChoAdapter(
                        dau.getRoot(),
                        viewModel::thuLaiTaiThem,
                        viewModel::yeuCauRoi,
                        this::moLichSu,
                        this::moViPham);
        binding().rvDangKyCho.setAdapter(adapter);
        // Cuộn tới cuối thì tải trang kế cho đến khi đủ tongSo (ĐX-UI-13, FA 5.6).
        binding()
                .rvDangKyCho
                .addOnScrollListener(
                        new RecyclerView.OnScrollListener() {
                            @Override
                            public void onScrolled(@NonNull RecyclerView rv, int dx, int dy) {
                                if (dy > 0 && !rv.canScrollVertically(1)) {
                                    viewModel.taiThemTrang();
                                }
                            }
                        });
    }

    private void caiLamMoi() {
        binding()
                .srlLamMoi
                .setColorSchemeColors(
                        ContextCompat.getColor(
                                requireContext(), R.color.ds_color_progress_indicator));
        binding()
                .srlLamMoi
                .setProgressBackgroundColorSchemeColor(
                        ContextCompat.getColor(requireContext(), R.color.ds_color_surface_default));
        binding().srlLamMoi.setOnRefreshListener(() -> viewModel.refresh());
    }

    // ---------------------------------------------------------------- hiển thị

    private void hienDanhSach(@NonNull UiState<List<DangKyCho>> trangThai) {
        List<DangKyCho> dong = trangThai.getDuLieu();
        boolean dangTai = trangThai.getTrangThai() == UiState.TrangThai.DANG_TAI;
        ApiError loi = trangThai.getLoi();
        boolean coLoi = trangThai.getTrangThai() == UiState.TrangThai.LOI && loi != null;
        boolean rong = trangThai.getTrangThai() == UiState.TrangThai.RONG;

        binding().srlLamMoi.setRefreshing(dangTai && dong != null);
        dau.lvTai.setVisibility(dangTai && dong == null ? View.VISIBLE : View.GONE);
        if (coLoi) {
            dau.evLoi.hienThi(loi, nut -> viewModel.refresh());
        } else {
            dau.evLoi.setVisibility(View.GONE);
        }
        if (rong) {
            dau.evRong.hienThi(
                    getString(R.string.dang_ky_cho_rong),
                    getString(R.string.dang_ky_cho_tra_cuu_thiet_bi),
                    nut -> moTraCuu());
        } else {
            dau.evRong.setVisibility(View.GONE);
        }
        capNhatAdapter();
    }

    /**
     * Lỗi trang đầu không giữ dòng cũ (D08-L: dòng cũ không còn chắc đúng); lỗi khi làm mới cũng
     * hiện ErrorView.
     */
    private void capNhatAdapter() {
        if (adapter == null) {
            return;
        }
        UiState<List<DangKyCho>> trangThai = viewModel.getDanhSach().getValue();
        TrangThaiTaiThem chan = viewModel.getTaiThem().getValue();
        List<DangKyCho> dong = null;
        if (trangThai != null && trangThai.getTrangThai() != UiState.TrangThai.LOI) {
            dong = trangThai.getDuLieu();
        }
        adapter.capNhat(dong, chan == null ? TrangThaiTaiThem.KHONG : chan);
    }

    /**
     * Lỗi của thao tác rời: khối thông báo ở đầu danh sách; danh sách đã được ViewModel tải lại khi
     * cần.
     */
    private void hienThongBao(@Nullable LoiDangKyCho loi) {
        if (loi == null) {
            dau.bannerThongBao.an();
            return;
        }
        HienLoiDangKyCho.hien(
                requireContext(), dau.bannerThongBao, loi, R.string.dang_ky_cho_chua_xac_dinh_roi);
        binding().rvDangKyCho.scrollToPosition(0);
    }

    // ---------------------------------------------------------------- nhịp đếm ngược

    /**
     * Chạy mỗi giây khi màn hình hiển thị và khi cờ "đang cập nhật" đổi: cập nhật bộ đếm của các
     * dòng đang hiện, rồi báo ViewModel. ViewModel tự kiểm tra có dòng quá hạn mà trạng thái còn cũ
     * hay không (kể cả dòng ngoài màn hình).
     */
    private void capNhatNhip() {
        if (_binding == null || adapter == null) {
            return;
        }
        Instant bayGio = Instant.now();
        boolean dang = Boolean.TRUE.equals(viewModel.getDangCapNhatSauVeKhong().getValue());
        adapter.datDangCapNhatSauVeKhong(dang);
        RecyclerView rv = binding().rvDangKyCho;
        for (int i = 0; i < rv.getChildCount(); i++) {
            RecyclerView.ViewHolder vh = rv.getChildViewHolder(rv.getChildAt(i));
            if (vh instanceof DanhSachDangKyChoAdapter.DongViewHolder) {
                ((DanhSachDangKyChoAdapter.DongViewHolder) vh).capNhatDemNguoc(bayGio, dang);
            }
        }
        viewModel.veKhong();
    }

    // ---------------------------------------------------------------- rời danh sách

    private void caiHopXacNhan() {
        getChildFragmentManager()
                .setFragmentResultListener(
                        KHOA_XAC_NHAN_ROI,
                        getViewLifecycleOwner(),
                        (khoa, ketQua) -> {
                            // Hộp đã tự chuyển sang "Đang xử lý". Không gọi được máy chủ thì phải
                            // đóng hộp.
                            if (ketQua.getBoolean(XacNhanDialogFragment.KEY_XAC_NHAN)
                                    && !viewModel.xacNhanRoi()) {
                                dongHopXacNhan();
                            }
                        });
    }

    /**
     * Mở hộp xác nhận: Đang chờ thì rời danh sách, Đã thông báo thì từ chối nhận; cả hai nêu rõ
     * không tính vi phạm.
     */
    private void moXacNhanRoi(@NonNull Event<DangKyCho> suKien) {
        DangKyCho dangKy = suKien.getContentIfNotHandled();
        if (dangKy == null
                || getChildFragmentManager().findFragmentByTag(TAG_XAC_NHAN_ROI) != null) {
            return;
        }
        String loai = dangKy.getTenLoai() == null ? HangSo.GIA_TRI_THIEU : dangKy.getTenLoai();
        String phong = dangKy.getTenPhong() == null ? HangSo.GIA_TRI_THIEU : dangKy.getTenPhong();
        String doiTuong = getString(R.string.tra_cuu_ghep_hai, loai, phong);
        boolean daThongBao = DangKyChoTrinhBay.khoi(dangKy) == DangKyChoTrinhBay.Khoi.DA_THONG_BAO;
        String tomTat;
        if (daThongBao) {
            tomTat =
                    getString(
                            R.string.tra_cuu_ghep_hai,
                            doiTuong,
                            getString(
                                    R.string.dem_nguoc_han_giu_cho,
                                    FormatThoiGian.ngayGio(
                                            dangKy.getHanGiuCho(),
                                            getResources()
                                                    .getConfiguration()
                                                    .getLocales()
                                                    .get(0))));
        } else {
            Integer so = dangKy.getSoThuTuCho();
            tomTat =
                    getString(
                            R.string.dang_ky_cho_xn_tom_tat_so_thu_tu,
                            doiTuong,
                            so == null ? HangSo.GIA_TRI_THIEU : String.valueOf(so));
        }
        XacNhanDialogFragment.tao(
                        KHOA_XAC_NHAN_ROI,
                        getString(
                                daThongBao
                                        ? R.string.dang_ky_cho_xn_tu_choi_tieu_de
                                        : R.string.dang_ky_cho_xn_roi_tieu_de),
                        tomTat,
                        getString(
                                daThongBao
                                        ? R.string.dang_ky_cho_xn_tu_choi_he_qua
                                        : R.string.dang_ky_cho_xn_roi_he_qua),
                        getString(
                                daThongBao
                                        ? R.string.dang_ky_cho_tu_choi_nhan
                                        : R.string.dang_ky_cho_roi_danh_sach),
                        true,
                        null)
                .show(getChildFragmentManager(), TAG_XAC_NHAN_ROI);
    }

    private void dongHopXacNhan() {
        Fragment hop = getChildFragmentManager().findFragmentByTag(TAG_XAC_NHAN_ROI);
        if (hop instanceof DialogFragment) {
            ((DialogFragment) hop).dismiss();
        }
    }

    // ---------------------------------------------------------------- điều hướng

    /** Trạng thái rỗng: hành động phụ dẫn sang Tra cứu thiết bị (Wireframes SCR-SV-08). */
    private void moTraCuu() {
        NavController dieuHuong = NavHostFragment.findNavController(this);
        NavDestination diemDen = dieuHuong.getCurrentDestination();
        if (diemDen == null || diemDen.getId() != R.id.danhSachDangKyChoFragment) {
            return;
        }
        dieuHuong.navigate(
                DanhSachDangKyChoFragmentDirections
                        .actionDanhSachDangKyChoFragmentToTraCuuThietBiFragment());
    }

    /** Dòng Đã nhận: mở SCR-SV-09 (UI-Screens 5.9, 5.8). Bỏ qua khi không còn đứng ở danh sách. */
    private void moLichSu() {
        NavController dieuHuong = NavHostFragment.findNavController(this);
        NavDestination diemDen = dieuHuong.getCurrentDestination();
        if (diemDen == null || diemDen.getId() != R.id.danhSachDangKyChoFragment) {
            return;
        }
        dieuHuong.navigate(
                DanhSachDangKyChoFragmentDirections
                        .actionDanhSachDangKyChoFragmentToLichSuMuonTraFragment());
    }

    /** Dòng Hết hạn: mở SCR-SV-12 (UI-Screens 5.8, 5.12). Bỏ qua khi không còn đứng ở danh sách. */
    private void moViPham() {
        NavController dieuHuong = NavHostFragment.findNavController(this);
        NavDestination diemDen = dieuHuong.getCurrentDestination();
        if (diemDen == null || diemDen.getId() != R.id.danhSachDangKyChoFragment) {
            return;
        }
        dieuHuong.navigate(
                DanhSachDangKyChoFragmentDirections
                        .actionDanhSachDangKyChoFragmentToDanhSachViPhamFragment());
    }
}
