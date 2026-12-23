package com.nhom13.quanlymuontra.ui.trangchu;

import android.content.res.ColorStateList;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import androidx.annotation.ColorRes;
import androidx.annotation.DrawableRes;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.core.widget.ImageViewCompat;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModelProvider;
import androidx.navigation.NavController;
import androidx.navigation.NavDestination;
import androidx.navigation.fragment.NavHostFragment;
import com.nhom13.quanlymuontra.AppViewModelFactory;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.UngDung;
import com.nhom13.quanlymuontra.common.HangSo;
import com.nhom13.quanlymuontra.common.nhan.HoTrangThai;
import com.nhom13.quanlymuontra.common.nhan.NhanTrangThai;
import com.nhom13.quanlymuontra.common.nhan.QuyenMuon;
import com.nhom13.quanlymuontra.common.nhan.Tong;
import com.nhom13.quanlymuontra.common.widget.TheTong;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.Event;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.databinding.FragmentTrangChuBinding;
import com.nhom13.quanlymuontra.databinding.ItemLoiVaoBinding;
import com.nhom13.quanlymuontra.generated.model.SinhVienTheInfo;
import com.nhom13.quanlymuontra.ui.phieuyeucau.CongQuyenMuon;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiTrinhBay;
import java.util.Objects;

/**
 * SCR-SV-01 Trang chủ sinh viên, tab Trang chủ (UI-Screens 5.1, Wireframes SCR-SV-01, FA 5.3).
 *
 * <p>Lỗi hoặc đang tải hồ sơ chỉ ảnh hưởng thẻ quyền mượn; lời chào và tám lối vào luôn dùng được
 * (ĐX-UI-04). Quyền mượn lấy nguyên từ máy chủ qua {@code svToi}, không suy ra ở client. Mọi quyết
 * định tải nằm ở {@link TrangChuViewModel}; lớp này chỉ hiển thị và chuyển sự kiện (FC 6.2).
 *
 * <p>Cả tám lối vào đều có đích trong nav graph: Tra cứu thiết bị, Đặt trước thiết bị (kèm cổng
 * quyền mượn), Phiếu yêu cầu của tôi, Đăng ký chờ của tôi, Lịch sử mượn/trả, Biên bản và phí phạt,
 * Vi phạm, Hồ sơ mượn. Thông báo là tab của thanh điều hướng dưới (SCR-SV-13), không phải ô ở đây.
 * Chỉ đổi chú thích, không đổi hành vi.
 */
public class TrangChuFragment extends Fragment {

    private FragmentTrangChuBinding _binding;
    private TrangChuViewModel viewModel;

    @NonNull
    private FragmentTrangChuBinding binding() {
        return Objects.requireNonNull(_binding);
    }

    @Nullable
    @Override
    public View onCreateView(
            @NonNull LayoutInflater inflater,
            @Nullable ViewGroup container,
            @Nullable Bundle savedInstanceState) {
        _binding = FragmentTrangChuBinding.inflate(inflater, container, false);
        return _binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        UngDung ungDung = (UngDung) requireActivity().getApplication();
        viewModel =
                new ViewModelProvider(this, new AppViewModelFactory(ungDung.getAppContainer()))
                        .get(TrangChuViewModel.class);

        caiLamMoi();
        dungLoiVao();
        binding()
                .btnXemLyDo
                .setOnClickListener(
                        nut ->
                                NavHostFragment.findNavController(this)
                                        .navigate(
                                                TrangChuFragmentDirections
                                                        .actionTrangChuFragmentToHoSoMuonFragment()
                                                        .setCoNutQuayLai(true)));

        viewModel.getUiState().observe(getViewLifecycleOwner(), this::hienThi);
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

    /** Dựng lưới hai cột gồm tám ô theo thứ tự của {@link LoiVaoTrangChu}. */
    private void dungLoiVao() {
        LayoutInflater inflater = getLayoutInflater();
        LinearLayout khung = binding().llLoiVao;
        int khoang = getResources().getDimensionPixelSize(R.dimen.ds_space_3);
        int nuaKhoang = khoang / 2;
        LoiVaoTrangChu[] dsLoiVao = LoiVaoTrangChu.values();
        for (int dau = 0; dau < dsLoiVao.length; dau += 2) {
            LinearLayout hang = new LinearLayout(requireContext());
            hang.setOrientation(LinearLayout.HORIZONTAL);
            LinearLayout.LayoutParams thamHang =
                    new LinearLayout.LayoutParams(
                            ViewGroup.LayoutParams.MATCH_PARENT,
                            ViewGroup.LayoutParams.WRAP_CONTENT);
            if (dau > 0) {
                thamHang.topMargin = khoang;
            }
            khung.addView(hang, thamHang);
            for (int i = dau; i < dau + 2 && i < dsLoiVao.length; i++) {
                LoiVaoTrangChu loiVao = dsLoiVao[i];
                ItemLoiVaoBinding o = ItemLoiVaoBinding.inflate(inflater, hang, false);
                o.tvNhan.setText(loiVao.getNhanResId());
                o.imgBieuTuong.setImageResource(loiVao.getBieuTuongResId());
                boolean coDich =
                        loiVao == LoiVaoTrangChu.TRA_CUU
                                || loiVao == LoiVaoTrangChu.DAT_TRUOC
                                || loiVao == LoiVaoTrangChu.PHIEU_YEU_CAU
                                || loiVao == LoiVaoTrangChu.LICH_SU
                                || loiVao == LoiVaoTrangChu.DANG_KY_CHO
                                || loiVao == LoiVaoTrangChu.BIEN_BAN
                                || loiVao == LoiVaoTrangChu.VI_PHAM
                                || loiVao == LoiVaoTrangChu.HO_SO;
                o.getRoot().setEnabled(coDich);
                o.getRoot().setClickable(coDich);
                o.getRoot().setFocusable(coDich);
                if (coDich) {
                    o.getRoot().setOnClickListener(nut -> moLoiVao(loiVao));
                }
                LinearLayout.LayoutParams tham =
                        (LinearLayout.LayoutParams) o.getRoot().getLayoutParams();
                if (i % 2 == 0) {
                    tham.setMarginEnd(nuaKhoang);
                } else {
                    tham.setMarginStart(nuaKhoang);
                }
                hang.addView(o.getRoot(), tham);
            }
        }
    }

    private void moLoiVao(@NonNull LoiVaoTrangChu loiVao) {
        NavController dieuHuong = NavHostFragment.findNavController(this);
        switch (loiVao) {
            case TRA_CUU:
                dieuHuong.navigate(
                        TrangChuFragmentDirections.actionTrangChuFragmentToTraCuuThietBiFragment());
                break;
            case HO_SO:
                dieuHuong.navigate(
                        TrangChuFragmentDirections.actionTrangChuFragmentToHoSoMuonFragment()
                                .setCoNutQuayLai(true));
                break;
            case DAT_TRUOC:
                // FA 5.3 quy tắc 3: kiểm tra quyền mượn bằng svToi mới; kết quả xử lý ở
                // xuLyKetQuaCong.
                viewModel.chonDatTruoc();
                break;
            case PHIEU_YEU_CAU:
                dieuHuong.navigate(
                        TrangChuFragmentDirections
                                .actionTrangChuFragmentToDanhSachPhieuYeuCauFragment());
                break;
            case DANG_KY_CHO:
                dieuHuong.navigate(
                        TrangChuFragmentDirections
                                .actionTrangChuFragmentToDanhSachDangKyChoFragment());
                break;
            case LICH_SU:
                dieuHuong.navigate(
                        TrangChuFragmentDirections.actionTrangChuFragmentToLichSuMuonTraFragment());
                break;
            case BIEN_BAN:
                dieuHuong.navigate(
                        TrangChuFragmentDirections
                                .actionTrangChuFragmentToBienBanPhiPhatFragment());
                break;
            case VI_PHAM:
                dieuHuong.navigate(
                        TrangChuFragmentDirections
                                .actionTrangChuFragmentToDanhSachViPhamFragment());
                break;
        }
    }

    private void hienThi(@NonNull UiState<SinhVienTheInfo> trangThai) {
        SinhVienTheInfo hoSo = trangThai.getDuLieu();
        boolean dangTai = trangThai.getTrangThai() == UiState.TrangThai.DANG_TAI;
        ApiError loi = trangThai.getLoi();
        boolean coLoi = trangThai.getTrangThai() == UiState.TrangThai.LOI && loi != null;

        binding().srlLamMoi.setRefreshing(dangTai && hoSo != null);

        if (hoSo == null) {
            binding().tvLoiChao.setVisibility(View.GONE);
        } else {
            binding().tvLoiChao.setText(getString(R.string.trang_chu_loi_chao, hoSo.getHoTen()));
            binding().tvLoiChao.setVisibility(View.VISIBLE);
        }

        binding().lvTheQuyenMuon.setVisibility(dangTai && hoSo == null ? View.VISIBLE : View.GONE);
        if (coLoi) {
            binding().evTheQuyenMuon.hienThi(loi, nut -> viewModel.refresh());
        } else {
            binding().evTheQuyenMuon.setVisibility(View.GONE);
        }
        if (!coLoi && hoSo != null) {
            hienThe(hoSo);
        } else {
            binding().cardQuyenMuon.setVisibility(View.GONE);
        }
    }

    private void hienThe(@NonNull SinhVienTheInfo hoSo) {
        FragmentTrangChuBinding b = binding();
        String quyenMuon = hoSo.getTrangThaiQuyenMuon();
        boolean binhThuong = QuyenMuon.laBinhThuong(quyenMuon);

        if (binhThuong) {
            TheTong.datMacDinh(b.cardQuyenMuon);
            b.sbQuyenMuon.setTrangThai(HoTrangThai.QUYEN_MUON, quyenMuon);
            String dangMuon =
                    hoSo.getSoThietBiDangMuon() == null
                            ? HangSo.GIA_TRI_THIEU
                            : String.valueOf(hoSo.getSoThietBiDangMuon());
            String toiDa =
                    hoSo.getSoThietBiToiDa() == null
                            ? HangSo.GIA_TRI_THIEU
                            : String.valueOf(hoSo.getSoThietBiToiDa());
            b.tvDangMuonSo.setText(dangMuon);
            b.tvDangMuonTren.setText(getString(R.string.trang_chu_dang_muon_tren, toiDa));
            b.llQuyenMuonBinhThuong.setVisibility(View.VISIBLE);
            b.llQuyenMuonKhoa.setVisibility(View.GONE);
        } else {
            // Tông của thẻ là tông của nhãn quyền mượn (DS 7.2), không tự suy ở client.
            Tong tong = NhanTrangThai.thongTin(HoTrangThai.QUYEN_MUON, quyenMuon).getTong();
            TheTong.apDung(b.cardQuyenMuon, tong);
            b.sbQuyenMuonKhoa.setTrangThai(HoTrangThai.QUYEN_MUON, quyenMuon);
            b.imgQuyenMuonBieuTuong.setImageResource(bieuTuongTheoTong(tong));
            ImageViewCompat.setImageTintList(
                    b.imgQuyenMuonBieuTuong,
                    ColorStateList.valueOf(
                            ContextCompat.getColor(requireContext(), mauTheoTong(tong))));
            b.llQuyenMuonBinhThuong.setVisibility(View.GONE);
            b.llQuyenMuonKhoa.setVisibility(View.VISIBLE);
        }
        b.cardQuyenMuon.setVisibility(View.VISIBLE);
    }

    @DrawableRes
    private static int bieuTuongTheoTong(@NonNull Tong tong) {
        switch (tong) {
            case DANGER:
                return R.drawable.ic_error;
            case WARNING:
                return R.drawable.ic_warning;
            default:
                return R.drawable.ic_info;
        }
    }

    @ColorRes
    private static int mauTheoTong(@NonNull Tong tong) {
        switch (tong) {
            case DANGER:
                return R.color.ds_color_tone_danger_icon;
            case WARNING:
                return R.color.ds_color_tone_warning_icon;
            default:
                return R.color.ds_color_tone_info_icon;
        }
    }

    /**
     * Lỗi kiểm tra quyền mượn khi chọn Đặt trước: khối thông báo ở đầu màn hình, không điều hướng.
     */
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

    /**
     * Bình thường thì mở SCR-SV-04; khác Bình thường thì mở SCR-SV-14 ở chế độ bị chặn (FA 5.3 quy
     * tắc 3).
     */
    private void xuLyKetQuaCong(@NonNull Event<CongQuyenMuon.KetQua> suKien) {
        CongQuyenMuon.KetQua ketQua = suKien.getContentIfNotHandled();
        if (ketQua == null) {
            return;
        }
        NavController dieuHuong = NavHostFragment.findNavController(this);
        NavDestination diemDen = dieuHuong.getCurrentDestination();
        if (diemDen == null || diemDen.getId() != R.id.trangChuFragment) {
            return;
        }
        if (ketQua.isDuocPhep()) {
            dieuHuong.navigate(TrangChuFragmentDirections.actionTrangChuFragmentToSoanPhieuGraph());
            return;
        }
        dieuHuong.navigate(
                TrangChuFragmentDirections.actionTrangChuFragmentToHoSoMuonFragment()
                        .setCheDoBiChan(true)
                        .setHanhDongDaChon(ketQua.getHanhDong().getMaThamSo()));
    }
}
