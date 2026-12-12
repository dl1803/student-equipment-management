package com.nhom13.quanlymuontra.ui.thongbao;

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
import com.nhom13.quanlymuontra.databinding.FragmentThongBaoBinding;
import com.nhom13.quanlymuontra.databinding.ViewThongBaoDauBinding;
import com.nhom13.quanlymuontra.generated.model.ThongBao;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.util.List;
import java.util.Objects;

/**
 * SCR-SV-13 Thông báo, tab Thông báo (UI-Screens 5.13, Wireframes SCR-SV-13, demo-ui-android, FA
 * 5.3 quy tắc 4, FA 5.6). Chỉ hiển thị và chuyển sự kiện; mọi quyết định tải nằm ở {@link
 * ThongBaoViewModel} (FC 6.2). Chọn một dòng mở màn hình theo {@code loaiThongBao} qua {@link
 * DichThongBao}; loại không có đích thì dòng không bấm được. Chỉ đọc: không đánh dấu đã đọc, không
 * xóa, không huy hiệu, không push.
 */
public class ThongBaoFragment extends Fragment {

    private FragmentThongBaoBinding _binding;
    private ViewThongBaoDauBinding dau;
    private ThongBaoViewModel viewModel;
    private ThongBaoAdapter adapter;

    @NonNull
    private FragmentThongBaoBinding binding() {
        return Objects.requireNonNull(_binding);
    }

    @Nullable
    @Override
    public View onCreateView(
            @NonNull LayoutInflater inflater,
            @Nullable ViewGroup container,
            @Nullable Bundle savedInstanceState) {
        _binding = FragmentThongBaoBinding.inflate(inflater, container, false);
        binding().rvThongBao.setLayoutManager(new LinearLayoutManager(requireContext()));
        dau = ViewThongBaoDauBinding.inflate(inflater, binding().rvThongBao, false);
        return _binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        UngDung ungDung = (UngDung) requireActivity().getApplication();
        viewModel =
                new ViewModelProvider(this, new AppViewModelFactory(ungDung.getAppContainer()))
                        .get(ThongBaoViewModel.class);

        dau.evRong.datBieuTuong(R.drawable.ic_notifications);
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
        binding().rvThongBao.setAdapter(null);
        adapter = null;
        dau = null;
        _binding = null;
        super.onDestroyView();
    }

    // ---------------------------------------------------------------- dựng điều khiển

    private void caiDanhSach() {
        adapter = new ThongBaoAdapter(dau.getRoot(), viewModel::thuLaiTaiThem, this::moDich);
        binding().rvThongBao.setAdapter(adapter);
        // Cuộn tới cuối thì tải trang kế cho đến khi đủ tongSo (FA 5.6).
        binding()
                .rvThongBao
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
     * Mở màn hình đích (UI-Screens 5.13). Bỏ qua khi không còn đứng ở thông báo (bấm hai lần liên
     * tiếp).
     */
    private void moDich(@NonNull DichThongBao dich) {
        NavController dieuHuong = NavHostFragment.findNavController(this);
        NavDestination diemDen = dieuHuong.getCurrentDestination();
        if (diemDen == null || diemDen.getId() != R.id.thongBaoFragment) {
            return;
        }
        switch (dich) {
            case DANH_SACH_PHIEU_YEU_CAU:
                dieuHuong.navigate(
                        ThongBaoFragmentDirections
                                .actionThongBaoFragmentToDanhSachPhieuYeuCauFragment());
                break;
            case DANH_SACH_DANG_KY_CHO:
                dieuHuong.navigate(
                        ThongBaoFragmentDirections
                                .actionThongBaoFragmentToDanhSachDangKyChoFragment());
                break;
            case LICH_SU_MUON_TRA:
                dieuHuong.navigate(
                        ThongBaoFragmentDirections.actionThongBaoFragmentToLichSuMuonTraFragment());
                break;
            case BIEN_BAN_PHI_PHAT:
                dieuHuong.navigate(
                        ThongBaoFragmentDirections
                                .actionThongBaoFragmentToBienBanPhiPhatFragment());
                break;
        }
    }

    // ---------------------------------------------------------------- hiển thị

    private void hienDanhSach(@NonNull UiState<List<ThongBao>> trangThai) {
        List<ThongBao> dong = trangThai.getDuLieu();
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
            dau.evRong.hienThi(getString(R.string.thong_bao_rong), null, null);
        } else {
            dau.evRong.setVisibility(View.GONE);
        }
        capNhatAdapter();
    }

    /**
     * Lỗi trang đầu không giữ dòng cũ (như SCR-SV-09, SCR-SV-12); lỗi khi làm mới cũng hiện
     * ErrorView.
     */
    private void capNhatAdapter() {
        if (adapter == null) {
            return;
        }
        UiState<List<ThongBao>> trangThai = viewModel.getDanhSach().getValue();
        TrangThaiTaiThem chan = viewModel.getTaiThem().getValue();
        List<ThongBao> dong = null;
        if (trangThai != null && trangThai.getTrangThai() != UiState.TrangThai.LOI) {
            dong = trangThai.getDuLieu();
        }
        adapter.capNhat(dong, chan == null ? TrangThaiTaiThem.KHONG : chan);
    }
}
