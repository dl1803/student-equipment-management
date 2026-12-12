package com.nhom13.quanlymuontra.ui.lichsu;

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
import com.nhom13.quanlymuontra.databinding.FragmentLichSuMuonTraBinding;
import com.nhom13.quanlymuontra.databinding.ViewLichSuDauBinding;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonTomTat;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.util.List;
import java.util.Objects;

/**
 * SCR-SV-09 Lịch sử mượn/trả (UI-Screens 5.9, Wireframes SCR-SV-09, demo-ui-android, FA 5.3, 5.6).
 * Chỉ hiển thị và chuyển sự kiện; mọi quyết định tải nằm ở {@link LichSuMuonTraViewModel} (FC 6.2).
 * Chọn một dòng mở SCR-SV-10.
 */
public class LichSuMuonTraFragment extends Fragment {

    private FragmentLichSuMuonTraBinding _binding;
    private ViewLichSuDauBinding dau;
    private LichSuMuonTraViewModel viewModel;
    private LichSuMuonTraAdapter adapter;

    @NonNull
    private FragmentLichSuMuonTraBinding binding() {
        return Objects.requireNonNull(_binding);
    }

    @Nullable
    @Override
    public View onCreateView(
            @NonNull LayoutInflater inflater,
            @Nullable ViewGroup container,
            @Nullable Bundle savedInstanceState) {
        _binding = FragmentLichSuMuonTraBinding.inflate(inflater, container, false);
        binding().rvPhieuMuon.setLayoutManager(new LinearLayoutManager(requireContext()));
        dau = ViewLichSuDauBinding.inflate(inflater, binding().rvPhieuMuon, false);
        return _binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        UngDung ungDung = (UngDung) requireActivity().getApplication();
        viewModel =
                new ViewModelProvider(this, new AppViewModelFactory(ungDung.getAppContainer()))
                        .get(LichSuMuonTraViewModel.class);

        dau.evRong.datBieuTuong(R.drawable.ic_inbox);
        caiDanhSach();
        caiLamMoi();

        viewModel.getDanhSach().observe(getViewLifecycleOwner(), this::hienDanhSach);
        viewModel.getTaiThem().observe(getViewLifecycleOwner(), chan -> capNhatAdapter());
        viewModel.load();
    }

    @Override
    public void onDestroyView() {
        // Xoay màn hình giữ dữ liệu; rời màn hình thì lần sau phải tải lại từ máy chủ (FA 5.6,
        // ĐX-FC-22).
        if (!requireActivity().isChangingConfigurations()) {
            viewModel.danhDauCanTaiLai();
        }
        binding().rvPhieuMuon.setAdapter(null);
        adapter = null;
        dau = null;
        _binding = null;
        super.onDestroyView();
    }

    // ---------------------------------------------------------------- dựng điều khiển

    private void caiDanhSach() {
        adapter =
                new LichSuMuonTraAdapter(dau.getRoot(), viewModel::thuLaiTaiThem, this::moChiTiet);
        binding().rvPhieuMuon.setAdapter(adapter);
        // Cuộn tới cuối thì tải trang kế cho đến khi đủ tongSo (ĐX-UI-13, FA 5.6).
        binding()
                .rvPhieuMuon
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
     * Mở SCR-SV-10 cho dòng được chạm. Bỏ qua khi không còn đứng ở danh sách (bấm hai lần liên
     * tiếp).
     */
    private void moChiTiet(@NonNull PhieuMuonTomTat phieu) {
        String ma = phieu.getMaPhieu();
        if (ma == null || ma.isEmpty()) {
            return;
        }
        NavController dieuHuong = NavHostFragment.findNavController(this);
        NavDestination diemDen = dieuHuong.getCurrentDestination();
        if (diemDen == null || diemDen.getId() != R.id.lichSuMuonTraFragment) {
            return;
        }
        dieuHuong.navigate(
                LichSuMuonTraFragmentDirections
                        .actionLichSuMuonTraFragmentToChiTietPhieuMuonFragment(ma));
    }

    // ---------------------------------------------------------------- hiển thị

    private void hienDanhSach(@NonNull UiState<List<PhieuMuonTomTat>> trangThai) {
        List<PhieuMuonTomTat> dong = trangThai.getDuLieu();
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
            dau.evRong.hienThi(getString(R.string.lich_su_rong), null, null);
        } else {
            dau.evRong.setVisibility(View.GONE);
        }
        capNhatAdapter();
    }

    /** Lỗi trang đầu không giữ dòng cũ (như SCR-SV-06); lỗi khi làm mới cũng hiện ErrorView. */
    private void capNhatAdapter() {
        if (adapter == null) {
            return;
        }
        UiState<List<PhieuMuonTomTat>> trangThai = viewModel.getDanhSach().getValue();
        TrangThaiTaiThem chan = viewModel.getTaiThem().getValue();
        List<PhieuMuonTomTat> dong = null;
        if (trangThai != null && trangThai.getTrangThai() != UiState.TrangThai.LOI) {
            dong = trangThai.getDuLieu();
        }
        adapter.capNhat(dong, chan == null ? TrangThaiTaiThem.KHONG : chan);
    }
}
