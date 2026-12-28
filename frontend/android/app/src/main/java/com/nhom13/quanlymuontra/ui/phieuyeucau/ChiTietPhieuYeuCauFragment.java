package com.nhom13.quanlymuontra.ui.phieuyeucau;

import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.text.TextUtils;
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
import com.nhom13.quanlymuontra.AppViewModelFactory;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.UngDung;
import com.nhom13.quanlymuontra.common.HangSo;
import com.nhom13.quanlymuontra.common.format.FormatDemNguoc;
import com.nhom13.quanlymuontra.common.format.FormatThoiGian;
import com.nhom13.quanlymuontra.common.nhan.HoTrangThai;
import com.nhom13.quanlymuontra.common.nhan.Tong;
import com.nhom13.quanlymuontra.common.widget.NutDangXuLy;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.Event;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.databinding.FragmentChiTietPhieuYeuCauBinding;
import com.nhom13.quanlymuontra.generated.model.LoaiVaSoLuong;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuon;
import com.nhom13.quanlymuontra.ui.phieuyeucau.ChiTietPhieuTrinhBay.Khoi;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiTrinhBay;
import java.time.Instant;
import java.time.OffsetDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

/**
 * SCR-SV-07 Chi tiết phiếu yêu cầu mượn (UI-Screens 5.7, Wireframes SCR-SV-07, demo-ui-android, DS
 * CMP-21, FA 3.8, 5.3, 5.6, FC 7.5). Nhận {@code maPhieu} và cờ {@code cheDoVuaGui} qua Safe Args.
 * Chỉ hiển thị và chuyển sự kiện; mọi quyết định tải và chuỗi tải lại khi đếm ngược về 0 nằm ở
 * {@link ChiTietPhieuYeuCauViewModel} (FC 6.2).
 *
 * <p>Nhịp đếm 1 giây cho cả màn hình: khởi động ở {@code onStart}, dừng ở {@code onStop} (FA 5.6);
 * chỉ tính từ {@code hanGiuCho} tuyệt đối trừ thời điểm hiện tại của thiết bị, không lưu số giây
 * còn lại. Khi còn 0 giây gọi {@code viewModel.veKhong()}; Fragment không tự tải lại, không tự đổi
 * trạng thái (ĐX-UF-04). Không có nút hủy phiếu.
 *
 * <p>Liên kết "Xem lịch sử mượn/trả" (Đã nhận) mở SCR-SV-09 (D14-L).
 */
public class ChiTietPhieuYeuCauFragment extends Fragment {

    private static final long NHIP_MS = 1000L;

    private FragmentChiTietPhieuYeuCauBinding _binding;
    private ChiTietPhieuYeuCauViewModel viewModel;
    private final Handler nhip = new Handler(Looper.getMainLooper());
    private final Runnable viecNhip =
            new Runnable() {
                @Override
                public void run() {
                    if (_binding == null) {
                        return;
                    }
                    capNhatDemNguoc();
                    nhip.postDelayed(this, NHIP_MS);
                }
            };

    /** Hạn giữ chỗ của dữ liệu đang hiển thị; {@code null} khi không có bộ đếm. */
    @Nullable private OffsetDateTime hanDemNguoc;

    @NonNull
    private FragmentChiTietPhieuYeuCauBinding binding() {
        return Objects.requireNonNull(_binding);
    }

    @Nullable
    @Override
    public View onCreateView(
            @NonNull LayoutInflater inflater,
            @Nullable ViewGroup container,
            @Nullable Bundle savedInstanceState) {
        _binding = FragmentChiTietPhieuYeuCauBinding.inflate(inflater, container, false);
        return _binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        ChiTietPhieuYeuCauFragmentArgs thamSo =
                ChiTietPhieuYeuCauFragmentArgs.fromBundle(requireArguments());
        UngDung ungDung = (UngDung) requireActivity().getApplication();
        viewModel =
                new ViewModelProvider(this, new AppViewModelFactory(ungDung.getAppContainer()))
                        .get(ChiTietPhieuYeuCauViewModel.class);
        viewModel.khoiTao(thamSo.getMaPhieu());

        caiLamMoi();
        // Chế độ "vừa gửi": khối Lưu ý ở đầu màn hình; mở lại từ danh sách thì không có (UI-Screens
        // 5.7).
        if (thamSo.getCheDoVuaGui()) {
            List<String> dsLuuY = new ArrayList<>();
            for (int id : ChiTietPhieuTrinhBay.dsLuuY()) {
                dsLuuY.add(getString(id));
            }
            binding()
                    .bannerLuuY
                    .hienThi(
                            Tong.INFO,
                            getString(R.string.phieu_yeu_cau_luu_y_tieu_de),
                            null,
                            dsLuuY);
        } else {
            binding().bannerLuuY.an();
        }
        binding().btnTaoMoi.setOnClickListener(nut -> viewModel.chonTaoPhieuMoi());

        viewModel.getChiTiet().observe(getViewLifecycleOwner(), this::hienThi);
        viewModel
                .getDangCapNhatSauVeKhong()
                .observe(getViewLifecycleOwner(), dang -> capNhatDemNguoc());
        viewModel.getDangKiemTraQuyen().observe(getViewLifecycleOwner(), this::hienDangKiemTra);
        viewModel.getLoiKiemTraQuyen().observe(getViewLifecycleOwner(), this::hienLoiKiemTraQuyen);
        viewModel.getKetQuaCong().observe(getViewLifecycleOwner(), this::xuLyKetQuaCong);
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
        if (viewModel != null) {
            viewModel.huyChuoiTaiLai();
        }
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
        _binding = null;
        super.onDestroyView();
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

    private void hienThi(@NonNull UiState<PhieuYeuCauMuon> trangThai) {
        FragmentChiTietPhieuYeuCauBinding b = binding();
        PhieuYeuCauMuon phieu = trangThai.getDuLieu();
        boolean dangTai = trangThai.getTrangThai() == UiState.TrangThai.DANG_TAI;
        ApiError loi = trangThai.getLoi();
        boolean coLoi = trangThai.getTrangThai() == UiState.TrangThai.LOI && loi != null;

        b.srlLamMoi.setRefreshing(dangTai && phieu != null);
        b.lvTai.setVisibility(dangTai && phieu == null ? View.VISIBLE : View.GONE);

        if (coLoi && ChiTietLoaiTrinhBay.laKhongTimThay(loi)) {
            // UI-Screens 5.7, 3.2: 404 KHONG_TIM_THAY, báo không tìm thấy rồi quay về SCR-SV-06 (tự
            // tải lại khi mở).
            b.evLoi.setVisibility(View.GONE);
            b.bannerKhongTimThay.hienThi(
                    Tong.WARNING, getString(R.string.chi_tiet_khong_tim_thay_tieu_de), null, null);
            b.bannerKhongTimThay.datHanhDong(
                    getString(R.string.chi_tiet_ve_danh_sach), nut -> veDanhSach());
        } else {
            b.bannerKhongTimThay.an();
            if (coLoi) {
                b.evLoi.hienThi(loi, nut -> viewModel.refresh());
            } else {
                b.evLoi.setVisibility(View.GONE);
            }
        }

        boolean hienNoiDung = !coLoi && phieu != null;
        b.llNoiDung.setVisibility(hienNoiDung ? View.VISIBLE : View.GONE);
        if (hienNoiDung) {
            dungNoiDung(phieu);
        } else {
            hanDemNguoc = null;
        }
    }

    private void dungNoiDung(@NonNull PhieuYeuCauMuon phieu) {
        FragmentChiTietPhieuYeuCauBinding b = binding();
        b.tvMa.setText(phieu.getMaYeuCau() == null ? HangSo.GIA_TRI_THIEU : phieu.getMaYeuCau());
        b.sbTrangThai.setTrangThai(HoTrangThai.PHIEU_YEU_CAU, phieu.getTrangThai());

        b.kvlThongTin.xoa();
        b.kvlThongTin.themDong(getString(R.string.phieu_yeu_cau_nhan_phong), phieu.getTenPhong());
        b.kvlThongTin.themDong(getString(R.string.phieu_yeu_cau_nhan_loai), noiDungLoai(phieu));
        Integer gio = phieu.getThoiGianMuonDuKienGio();
        b.kvlThongTin.themDong(
                getString(R.string.phieu_yeu_cau_nhan_thoi_gian_du_kien),
                gio == null ? null : getString(R.string.xem_lai_thoi_gian_gio, gio));
        b.kvlThongTin.themDong(
                getString(R.string.phieu_yeu_cau_nhan_thoi_gian_gui),
                FormatThoiGian.ngayGio(
                        phieu.getThoiGianGui(),
                        getResources().getConfiguration().getLocales().get(0)));

        dungKhoiTheoTrangThai(phieu);
    }

    @NonNull
    private String noiDungLoai(@NonNull PhieuYeuCauMuon phieu) {
        List<String> dong = new ArrayList<>();
        if (phieu.getDsLoaiVaSoLuong() != null) {
            for (LoaiVaSoLuong loai : phieu.getDsLoaiVaSoLuong()) {
                String ten = loai.getTenLoai() == null ? HangSo.GIA_TRI_THIEU : loai.getTenLoai();
                String soLuong =
                        loai.getSoLuong() == null
                                ? HangSo.GIA_TRI_THIEU
                                : String.valueOf(loai.getSoLuong());
                dong.add(getString(R.string.phieu_yeu_cau_dong_loai, ten, soLuong));
            }
        }
        return TextUtils.join("\n", dong);
    }

    /**
     * Khối "Theo trạng thái" ở cuối nội dung (UI-Screens 5.7). Đã hủy và mã lạ không có khối riêng.
     */
    private void dungKhoiTheoTrangThai(@NonNull PhieuYeuCauMuon phieu) {
        FragmentChiTietPhieuYeuCauBinding b = binding();
        Khoi khoi = ChiTietPhieuTrinhBay.khoi(phieu);

        b.cardChoDuyet.setVisibility(khoi == Khoi.CHO_DUYET ? View.VISIBLE : View.GONE);
        b.llGiuCho.setVisibility(khoi == Khoi.DA_DUYET ? View.VISIBLE : View.GONE);
        b.tlvLichSu.setVisibility(khoi == Khoi.DA_NHAN ? View.VISIBLE : View.GONE);
        b.tlvLichSu.setOnClickListener(nut -> moLichSu());
        b.tlvLichSu.setEnabled(true);
        b.tlvLichSu.setClickable(true);
        b.btnTaoMoi.setVisibility(
                ChiTietPhieuTrinhBay.coNutTaoPhieuMoi(khoi) ? View.VISIBLE : View.GONE);
        b.bannerTheoTrangThai.an();

        hanDemNguoc = null;
        switch (khoi) {
            case DA_DUYET:
                b.tvGiuChoLuc.setText(
                        getString(
                                R.string.phieu_yeu_cau_giu_cho_luc,
                                FormatThoiGian.ngayGio(
                                        phieu.getThoiDiemDuyet(),
                                        getResources().getConfiguration().getLocales().get(0))));
                if (ChiTietPhieuTrinhBay.coDemNguoc(phieu)) {
                    hanDemNguoc = phieu.getHanGiuCho();
                    b.cdvDemNguoc.datHan(hanDemNguoc);
                    b.cdvDemNguoc.setVisibility(View.VISIBLE);
                    capNhatDemNguoc();
                } else {
                    b.cdvDemNguoc.setVisibility(View.GONE);
                }
                break;
            case TU_CHOI:
                String lyDo = phieu.getLyDoTuChoi();
                b.bannerTheoTrangThai.hienThi(
                        Tong.DANGER,
                        getString(R.string.phieu_yeu_cau_tu_choi_tieu_de),
                        ChiTietLoaiTrinhBay.coChu(lyDo) ? lyDo : HangSo.GIA_TRI_THIEU,
                        null);
                break;
            case HET_HAN_SAU_DUYET:
                b.bannerTheoTrangThai.hienThi(
                        Tong.WARNING,
                        getString(R.string.phieu_yeu_cau_het_han_sau_duyet_tieu_de),
                        getString(R.string.phieu_yeu_cau_het_han_sau_duyet_noi_dung),
                        null);
                break;
            case HET_HAN_CHUA_DUYET:
                b.bannerTheoTrangThai.hienThi(
                        Tong.INFO,
                        getString(R.string.phieu_yeu_cau_het_han_chua_duyet_tieu_de),
                        getString(R.string.phieu_yeu_cau_het_han_chua_duyet_noi_dung),
                        null);
                break;
            case DA_NHAN:
                b.bannerTheoTrangThai.hienThi(
                        Tong.SUCCESS,
                        null,
                        getString(R.string.phieu_yeu_cau_da_nhan_noi_dung),
                        null);
                break;
            case CHO_DUYET:
            case KHONG_CO:
            default:
                break;
        }
    }

    // ---------------------------------------------------------------- đếm ngược

    /**
     * Chạy mỗi giây khi màn hình hiển thị và khi cờ "đang cập nhật" đổi. Không tự tải lại: chỉ báo
     * cho ViewModel.
     */
    private void capNhatDemNguoc() {
        if (_binding == null || hanDemNguoc == null) {
            return;
        }
        long giay = FormatDemNguoc.giayConLai(hanDemNguoc, Instant.now());
        boolean dang = Boolean.TRUE.equals(viewModel.getDangCapNhatSauVeKhong().getValue());
        binding().cdvDemNguoc.capNhat(giay, dang);
        if (giay == 0) {
            viewModel.veKhong();
        }
    }

    // ---------------------------------------------------------------- điều hướng, cổng quyền mượn

    /** Về SCR-SV-06 và tải lại (UI-Screens 5.7: lỗi KHONG_TIM_THAY). */
    private void veDanhSach() {
        NavController dieuHuong = NavHostFragment.findNavController(this);
        if (!dieuHuong.popBackStack(R.id.danhSachPhieuYeuCauFragment, false)) {
            dieuHuong.navigate(
                    ChiTietPhieuYeuCauFragmentDirections
                            .actionChiTietPhieuYeuCauFragmentToDanhSachPhieuYeuCauFragment());
        }
    }

    /**
     * Mở SCR-SV-09 từ liên kết "Xem lịch sử mượn/trả" (UI-Screens 5.9). Bỏ qua khi không còn đứng ở
     * màn hình này.
     */
    private void moLichSu() {
        NavController dieuHuong = NavHostFragment.findNavController(this);
        NavDestination diemDen = dieuHuong.getCurrentDestination();
        if (diemDen == null || diemDen.getId() != R.id.chiTietPhieuYeuCauFragment) {
            return;
        }
        dieuHuong.navigate(
                ChiTietPhieuYeuCauFragmentDirections
                        .actionChiTietPhieuYeuCauFragmentToLichSuMuonTraFragment());
    }

    private void hienDangKiemTra(@Nullable Boolean dang) {
        if (Boolean.TRUE.equals(dang)) {
            NutDangXuLy.batDau(binding().btnTaoMoi);
            return;
        }
        NutDangXuLy.ketThuc(binding().btnTaoMoi, R.string.phieu_yeu_cau_tao_moi);
        binding().btnTaoMoi.setEnabled(true);
    }

    private void hienLoiKiemTraQuyen(@Nullable ApiError loi) {
        if (loi == null) {
            binding().bannerLoiQuyen.an();
            return;
        }
        String noiDung = getString(ChiTietLoaiTrinhBay.thongDiepLoiQuyenMuon(loi));
        String maTheoDoi = ChiTietLoaiTrinhBay.maTheoDoi(loi);
        if (maTheoDoi != null) {
            noiDung = noiDung + "\n" + getString(R.string.trang_thai_ma_theo_doi, maTheoDoi);
        }
        binding()
                .bannerLoiQuyen
                .hienThi(
                        Tong.DANGER,
                        getString(R.string.chi_tiet_loi_quyen_muon_tieu_de),
                        noiDung,
                        null);
    }

    private void xuLyKetQuaCong(@NonNull Event<CongQuyenMuon.KetQua> suKien) {
        CongQuyenMuon.KetQua ketQua = suKien.getContentIfNotHandled();
        if (ketQua == null) {
            return;
        }
        NavController dieuHuong = NavHostFragment.findNavController(this);
        NavDestination diemDen = dieuHuong.getCurrentDestination();
        if (diemDen == null || diemDen.getId() != R.id.chiTietPhieuYeuCauFragment) {
            return;
        }
        if (ketQua.isDuocPhep()) {
            dieuHuong.navigate(
                    ChiTietPhieuYeuCauFragmentDirections
                            .actionChiTietPhieuYeuCauFragmentToSoanPhieuGraph());
            return;
        }
        dieuHuong.navigate(
                ChiTietPhieuYeuCauFragmentDirections
                        .actionChiTietPhieuYeuCauFragmentToHoSoMuonFragment()
                        .setCheDoBiChan(true)
                        .setHanhDongDaChon(ketQua.getHanhDong().getMaThamSo()));
    }
}
