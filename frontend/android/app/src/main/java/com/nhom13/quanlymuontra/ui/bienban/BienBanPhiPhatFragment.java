package com.nhom13.quanlymuontra.ui.bienban;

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
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.databinding.FragmentBienBanPhiPhatBinding;
import com.nhom13.quanlymuontra.databinding.ViewBienBanDauBinding;
import com.nhom13.quanlymuontra.generated.model.BienBanViPham;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiTrinhBay;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.util.Collections;
import java.util.List;
import java.util.Objects;
import java.util.Set;

/**
 * SCR-SV-11 Biên bản và phí phạt (UI-Screens 5.11, Wireframes SCR-SV-11, demo-ui-android, FA 5.3,
 * 5.6). Chỉ hiển thị và chuyển sự kiện; mọi quyết định tải nằm ở {@link BienBanPhiPhatViewModel}
 * (FC 6.2). Chạm mã phiếu mượn mở SCR-SV-10. Không có thanh toán trực tuyến: biên bản Chưa nộp chỉ
 * nhắc nộp tiền tại quầy (UF-SV-06 A1).
 */
public class BienBanPhiPhatFragment extends Fragment {

    private FragmentBienBanPhiPhatBinding _binding;
    private ViewBienBanDauBinding dau;
    private BienBanPhiPhatViewModel viewModel;
    private BienBanPhiPhatAdapter adapter;

    @NonNull
    private FragmentBienBanPhiPhatBinding binding() {
        return Objects.requireNonNull(_binding);
    }

    @Nullable
    @Override
    public View onCreateView(
            @NonNull LayoutInflater inflater,
            @Nullable ViewGroup container,
            @Nullable Bundle savedInstanceState) {
        _binding = FragmentBienBanPhiPhatBinding.inflate(inflater, container, false);
        binding().rvBienBan.setLayoutManager(new LinearLayoutManager(requireContext()));
        dau = ViewBienBanDauBinding.inflate(inflater, binding().rvBienBan, false);
        return _binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        UngDung ungDung = (UngDung) requireActivity().getApplication();
        viewModel =
                new ViewModelProvider(this, new AppViewModelFactory(ungDung.getAppContainer()))
                        .get(BienBanPhiPhatViewModel.class);

        dau.evRong.datBieuTuong(R.drawable.ic_inbox);
        caiDanhSach();
        caiLamMoi();

        viewModel.getDanhSach().observe(getViewLifecycleOwner(), this::hienDanhSach);
        viewModel.getTaiThem().observe(getViewLifecycleOwner(), chan -> capNhatAdapter());
        viewModel.getDaMoRong().observe(getViewLifecycleOwner(), daMo -> capNhatAdapter());
        viewModel.load();
    }

    @Override
    public void onDestroyView() {
        // Xoay màn hình giữ dữ liệu; rời màn hình thì lần sau phải tải lại từ máy chủ (FA 5.6,
        // ĐX-FC-22).
        if (!requireActivity().isChangingConfigurations()) {
            viewModel.danhDauCanTaiLai();
        }
        binding().rvBienBan.setAdapter(null);
        adapter = null;
        dau = null;
        _binding = null;
        super.onDestroyView();
    }

    // ---------------------------------------------------------------- dựng điều khiển

    private void caiDanhSach() {
        adapter =
                new BienBanPhiPhatAdapter(
                        dau.getRoot(),
                        viewModel::thuLaiTaiThem,
                        this::moChiTietPhieuMuon,
                        viewModel::doiMoRong);
        binding().rvBienBan.setAdapter(adapter);
        // Cuộn tới cuối thì tải trang kế cho đến khi đủ tongSo (ĐX-UI-13, FA 5.6).
        binding()
                .rvBienBan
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
     * Mở SCR-SV-10 cho mã phiếu được chạm. Bỏ qua khi không còn đứng ở danh sách (bấm hai lần liên
     * tiếp).
     */
    private void moChiTietPhieuMuon(@NonNull String maPhieu) {
        if (!ChiTietLoaiTrinhBay.coChu(maPhieu)) {
            return;
        }
        NavController dieuHuong = NavHostFragment.findNavController(this);
        NavDestination diemDen = dieuHuong.getCurrentDestination();
        if (diemDen == null || diemDen.getId() != R.id.bienBanPhiPhatFragment) {
            return;
        }
        dieuHuong.navigate(
                BienBanPhiPhatFragmentDirections
                        .actionBienBanPhiPhatFragmentToChiTietPhieuMuonFragment(maPhieu));
    }

    // ---------------------------------------------------------------- hiển thị

    private void hienDanhSach(@NonNull UiState<List<BienBanViPham>> trangThai) {
        List<BienBanViPham> dong = trangThai.getDuLieu();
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
            dau.evRong.hienThi(getString(R.string.bien_ban_rong), null, null);
        } else {
            dau.evRong.setVisibility(View.GONE);
        }
        capNhatAdapter();
    }

    /** Lỗi trang đầu không giữ dòng cũ (như SCR-SV-09); lỗi khi làm mới cũng hiện ErrorView. */
    private void capNhatAdapter() {
        if (adapter == null) {
            return;
        }
        UiState<List<BienBanViPham>> trangThai = viewModel.getDanhSach().getValue();
        TrangThaiTaiThem chan = viewModel.getTaiThem().getValue();
        Set<String> daMo = viewModel.getDaMoRong().getValue();
        List<BienBanViPham> dong = null;
        if (trangThai != null && trangThai.getTrangThai() != UiState.TrangThai.LOI) {
            dong = trangThai.getDuLieu();
        }
        adapter.capNhat(
                dong,
                daMo == null ? Collections.<String>emptySet() : daMo,
                chan == null ? TrangThaiTaiThem.KHONG : chan);
    }
}
