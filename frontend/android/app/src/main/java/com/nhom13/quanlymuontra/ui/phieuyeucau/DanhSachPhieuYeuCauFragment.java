package com.nhom13.quanlymuontra.ui.phieuyeucau;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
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
import com.nhom13.quanlymuontra.common.nhan.Tong;
import com.nhom13.quanlymuontra.common.widget.NutDangXuLy;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.Event;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.databinding.FragmentDanhSachPhieuYeuCauBinding;
import com.nhom13.quanlymuontra.databinding.ViewPhieuYeuCauDauBinding;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuon;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiTrinhBay;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.util.List;
import java.util.Objects;

/**
 * SCR-SV-06 Danh sách phiếu yêu cầu của tôi (UI-Screens 5.6, Wireframes SCR-SV-06, demo-ui-android,
 * FA 5.3, 5.6). Chỉ hiển thị và chuyển sự kiện; mọi quyết định tải nằm ở {@link
 * DanhSachPhieuYeuCauViewModel} (FC 6.2).
 *
 * <p>Chọn một dòng mở SCR-SV-07. Tạo phiếu mới chạy cổng quyền mượn: Bình thường thì mở nhập phiếu
 * trống, khác Bình thường thì mở SCR-SV-14 ở chế độ bị chặn (FA 5.3 quy tắc 3). Cờ {@code
 * chuaXacDinhKetQua} (mở từ SCR-SV-05 sau khi gửi chưa xác định kết quả) hiện khối cảnh báo kiểm
 * tra danh sách trước khi gửi lại (UI-Screens 5.5, ĐX-UF-06).
 */
public class DanhSachPhieuYeuCauFragment extends Fragment {

    private FragmentDanhSachPhieuYeuCauBinding _binding;
    private ViewPhieuYeuCauDauBinding dau;
    private DanhSachPhieuYeuCauViewModel viewModel;
    private DanhSachPhieuYeuCauAdapter adapter;

    @NonNull
    private FragmentDanhSachPhieuYeuCauBinding binding() {
        return Objects.requireNonNull(_binding);
    }

    @Nullable
    @Override
    public View onCreateView(
            @NonNull LayoutInflater inflater,
            @Nullable ViewGroup container,
            @Nullable Bundle savedInstanceState) {
        _binding = FragmentDanhSachPhieuYeuCauBinding.inflate(inflater, container, false);
        binding().rvPhieu.setLayoutManager(new LinearLayoutManager(requireContext()));
        dau = ViewPhieuYeuCauDauBinding.inflate(inflater, binding().rvPhieu, false);
        return _binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        UngDung ungDung = (UngDung) requireActivity().getApplication();
        viewModel =
                new ViewModelProvider(this, new AppViewModelFactory(ungDung.getAppContainer()))
                        .get(DanhSachPhieuYeuCauViewModel.class);
        DanhSachPhieuYeuCauFragmentArgs thamSo =
                DanhSachPhieuYeuCauFragmentArgs.fromBundle(requireArguments());

        dau.evRong.datBieuTuong(R.drawable.ic_inbox);
        if (thamSo.getChuaXacDinhKetQua()) {
            dau.bannerChuaXacDinh.hienThi(
                    Tong.WARNING,
                    getString(R.string.gui_chua_xac_dinh_tieu_de),
                    getString(R.string.gui_chua_xac_dinh_noi_dung),
                    null);
        } else {
            dau.bannerChuaXacDinh.an();
        }

        caiDanhSach();
        caiLamMoi();
        dau.btnTaoMoi.setOnClickListener(nut -> viewModel.chonTaoPhieuMoi());

        viewModel.getDanhSach().observe(getViewLifecycleOwner(), this::hienDanhSach);
        viewModel.getTaiThem().observe(getViewLifecycleOwner(), chan -> capNhatAdapter());
        viewModel.getDangKiemTraQuyen().observe(getViewLifecycleOwner(), this::hienDangKiemTra);
        viewModel.getLoiKiemTraQuyen().observe(getViewLifecycleOwner(), this::hienLoiKiemTraQuyen);
        viewModel.getKetQuaCong().observe(getViewLifecycleOwner(), this::xuLyKetQuaCong);
        viewModel.load();
    }

    @Override
    public void onDestroyView() {
        // Xoay màn hình giữ dữ liệu; rời màn hình thì lần sau phải tải lại từ máy chủ (FA 5.6,
        // ĐX-FC-22).
        if (!requireActivity().isChangingConfigurations()) {
            viewModel.danhDauCanTaiLai();
        }
        binding().rvPhieu.setAdapter(null);
        adapter = null;
        dau = null;
        _binding = null;
        super.onDestroyView();
    }

    // ---------------------------------------------------------------- dựng điều khiển

    private void caiDanhSach() {
        adapter =
                new DanhSachPhieuYeuCauAdapter(
                        dau.getRoot(), viewModel::thuLaiTaiThem, this::moChiTiet);
        binding().rvPhieu.setAdapter(adapter);
        // Cuộn tới cuối thì tải trang kế cho đến khi đủ tongSo (ĐX-UI-13, FA 5.6).
        binding()
                .rvPhieu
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

    /**
     * Mở SCR-SV-07 cho dòng được chạm. Bỏ qua khi không còn đứng ở danh sách (bấm hai lần liên
     * tiếp).
     */
    private void moChiTiet(@NonNull PhieuYeuCauMuon phieu) {
        if (phieu.getMaYeuCau() == null || phieu.getMaYeuCau().isEmpty()) {
            return;
        }
        NavController dieuHuong = NavHostFragment.findNavController(this);
        NavDestination diemDen = dieuHuong.getCurrentDestination();
        if (diemDen == null || diemDen.getId() != R.id.danhSachPhieuYeuCauFragment) {
            return;
        }
        dieuHuong.navigate(
                DanhSachPhieuYeuCauFragmentDirections
                        .actionDanhSachPhieuYeuCauFragmentToChiTietPhieuYeuCauFragment(
                                phieu.getMaYeuCau()));
    }

    // ---------------------------------------------------------------- hiển thị

    private void hienDanhSach(@NonNull UiState<List<PhieuYeuCauMuon>> trangThai) {
        List<PhieuYeuCauMuon> dong = trangThai.getDuLieu();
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
            dau.evRong.hienThi(getString(R.string.phieu_yeu_cau_rong), null, null);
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
        UiState<List<PhieuYeuCauMuon>> trangThai = viewModel.getDanhSach().getValue();
        TrangThaiTaiThem chan = viewModel.getTaiThem().getValue();
        List<PhieuYeuCauMuon> dong = null;
        if (trangThai != null && trangThai.getTrangThai() != UiState.TrangThai.LOI) {
            dong = trangThai.getDuLieu();
        }
        adapter.capNhat(dong, chan == null ? TrangThaiTaiThem.KHONG : chan);
    }

    // ---------------------------------------------------------------- cổng quyền mượn

    private void hienDangKiemTra(@Nullable Boolean dang) {
        if (Boolean.TRUE.equals(dang)) {
            NutDangXuLy.batDau(dau.btnTaoMoi);
            return;
        }
        NutDangXuLy.ketThuc(dau.btnTaoMoi, R.string.phieu_yeu_cau_tao_moi);
        dau.btnTaoMoi.setIcon(ContextCompat.getDrawable(requireContext(), R.drawable.ic_add));
        dau.btnTaoMoi.setEnabled(true);
    }

    /** Lỗi kiểm tra quyền mượn: khối thông báo ở đầu danh sách, không điều hướng. */
    private void hienLoiKiemTraQuyen(@Nullable ApiError loi) {
        if (loi == null) {
            dau.bannerLoiQuyen.an();
            return;
        }
        String noiDung = getString(ChiTietLoaiTrinhBay.thongDiepLoiQuyenMuon(loi));
        String maTheoDoi = ChiTietLoaiTrinhBay.maTheoDoi(loi);
        if (maTheoDoi != null) {
            noiDung = noiDung + "\n" + getString(R.string.trang_thai_ma_theo_doi, maTheoDoi);
        }
        dau.bannerLoiQuyen.hienThi(
                Tong.DANGER, getString(R.string.chi_tiet_loi_quyen_muon_tieu_de), noiDung, null);
    }

    /**
     * Bình thường thì mở nhập phiếu trống; khác Bình thường thì mở SCR-SV-14 ở chế độ bị chặn (FA
     * 5.3 quy tắc 3).
     */
    private void xuLyKetQuaCong(@NonNull Event<CongQuyenMuon.KetQua> suKien) {
        CongQuyenMuon.KetQua ketQua = suKien.getContentIfNotHandled();
        if (ketQua == null) {
            return;
        }
        NavController dieuHuong = NavHostFragment.findNavController(this);
        NavDestination diemDen = dieuHuong.getCurrentDestination();
        if (diemDen == null || diemDen.getId() != R.id.danhSachPhieuYeuCauFragment) {
            return;
        }
        if (ketQua.isDuocPhep()) {
            dieuHuong.navigate(
                    DanhSachPhieuYeuCauFragmentDirections
                            .actionDanhSachPhieuYeuCauFragmentToSoanPhieuGraph());
            return;
        }
        dieuHuong.navigate(
                DanhSachPhieuYeuCauFragmentDirections
                        .actionDanhSachPhieuYeuCauFragmentToHoSoMuonFragment()
                        .setCheDoBiChan(true)
                        .setHanhDongDaChon(ketQua.getHanhDong().getMaThamSo()));
    }
}
