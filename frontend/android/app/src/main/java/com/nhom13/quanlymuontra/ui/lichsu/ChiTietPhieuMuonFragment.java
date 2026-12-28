package com.nhom13.quanlymuontra.ui.lichsu;

import android.os.Bundle;
import android.text.SpannableString;
import android.text.Spanned;
import android.text.style.BulletSpan;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModelProvider;
import androidx.navigation.NavController;
import androidx.navigation.fragment.NavHostFragment;
import com.google.android.material.textview.MaterialTextView;
import com.nhom13.quanlymuontra.AppViewModelFactory;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.UngDung;
import com.nhom13.quanlymuontra.common.HangSo;
import com.nhom13.quanlymuontra.common.format.FormatThoiGian;
import com.nhom13.quanlymuontra.common.format.FormatTien;
import com.nhom13.quanlymuontra.common.nhan.HoTrangThai;
import com.nhom13.quanlymuontra.common.nhan.NhanTrangThai;
import com.nhom13.quanlymuontra.common.nhan.Tong;
import com.nhom13.quanlymuontra.common.widget.AnhGalleryView;
import com.nhom13.quanlymuontra.common.widget.ImageViewerDialogFragment;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.model.UiState;
import com.nhom13.quanlymuontra.databinding.FragmentChiTietPhieuMuonBinding;
import com.nhom13.quanlymuontra.databinding.ItemChiTietPhieuMuonBienBanBinding;
import com.nhom13.quanlymuontra.databinding.ItemChiTietPhieuMuonThietBiBinding;
import com.nhom13.quanlymuontra.generated.model.AnhRef;
import com.nhom13.quanlymuontra.generated.model.BienBanViPham;
import com.nhom13.quanlymuontra.generated.model.ChiTietBienBan;
import com.nhom13.quanlymuontra.generated.model.ChiTietPhieuMuon;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonSV;
import com.nhom13.quanlymuontra.ui.lichsu.ChiTietPhieuMuonTrinhBay.TinhTrangTra;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiTrinhBay;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

/**
 * SCR-SV-10 Chi tiết phiếu mượn (UI-Screens 5.10, Wireframes SCR-SV-10, demo-ui-android, FA 5.3,
 * 5.6, 5.7). Nhận {@code maPhieu} qua Safe Args. Chỉ hiển thị và chuyển sự kiện; mọi quyết định tải
 * và tải lại vì ảnh hết hạn nằm ở {@link ChiTietPhieuMuonViewModel} (FC 6.2).
 *
 * <p>Dải ảnh ở chế độ riêng tư (không bộ nhớ đệm đĩa); khi một dải báo ảnh lỗi thì {@code
 * viewModel.baoLoiAnh()} tải lại chi tiết đúng một lần. Nội dung chỉ dựng lại khi ViewModel trao
 * đối tượng dữ liệu mới, nên các trạng thái "đang tải" giữ dữ liệu cũ không làm dải ảnh tải lại.
 * Màn hình chỉ đọc: không có Gia hạn, hủy hay thanh toán.
 */
public class ChiTietPhieuMuonFragment extends Fragment {

    private static final String TAG_XEM_ANH = "xemAnhTinhTrang";

    private FragmentChiTietPhieuMuonBinding _binding;
    private ChiTietPhieuMuonViewModel viewModel;

    /**
     * Dữ liệu đang dựng trên màn hình; so theo đối tượng để không dựng lại khi chỉ đổi trạng thái
     * tải.
     */
    @Nullable private PhieuMuonSV daHienThi;

    private final List<AnhGalleryView> dsGallery = new ArrayList<>();

    @NonNull
    private FragmentChiTietPhieuMuonBinding binding() {
        return Objects.requireNonNull(_binding);
    }

    @Nullable
    @Override
    public View onCreateView(
            @NonNull LayoutInflater inflater,
            @Nullable ViewGroup container,
            @Nullable Bundle savedInstanceState) {
        _binding = FragmentChiTietPhieuMuonBinding.inflate(inflater, container, false);
        return _binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        ChiTietPhieuMuonFragmentArgs thamSo =
                ChiTietPhieuMuonFragmentArgs.fromBundle(requireArguments());
        UngDung ungDung = (UngDung) requireActivity().getApplication();
        viewModel =
                new ViewModelProvider(this, new AppViewModelFactory(ungDung.getAppContainer()))
                        .get(ChiTietPhieuMuonViewModel.class);
        viewModel.khoiTao(thamSo.getMaPhieu());

        caiLamMoi();
        viewModel.getChiTiet().observe(getViewLifecycleOwner(), this::hienThi);
        viewModel.load();
    }

    @Override
    public void onDestroyView() {
        // Xoay màn hình giữ dữ liệu; rời màn hình thì lần sau phải tải lại từ máy chủ (FA 5.6,
        // ĐX-FC-22).
        if (!requireActivity().isChangingConfigurations()) {
            viewModel.danhDauCanTaiLai();
        }
        giaiPhongAnh();
        daHienThi = null;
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

    private void hienThi(@NonNull UiState<PhieuMuonSV> trangThai) {
        FragmentChiTietPhieuMuonBinding b = binding();
        PhieuMuonSV phieu = trangThai.getDuLieu();
        boolean dangTai = trangThai.getTrangThai() == UiState.TrangThai.DANG_TAI;
        ApiError loi = trangThai.getLoi();
        boolean coLoi = trangThai.getTrangThai() == UiState.TrangThai.LOI && loi != null;

        b.srlLamMoi.setRefreshing(dangTai && phieu != null);
        b.lvTai.setVisibility(dangTai && phieu == null ? View.VISIBLE : View.GONE);

        boolean khongDuQuyen = coLoi && ChiTietPhieuMuonTrinhBay.laKhongDuQuyen(loi);
        boolean khongTimThay = coLoi && ChiTietLoaiTrinhBay.laKhongTimThay(loi);

        // UI-Screens 3.2, 5.10, UF-SV-06 E1: 403 và 404 báo lỗi rồi quay về SCR-SV-09.
        if (khongDuQuyen) {
            b.bannerKhongDuQuyen.hienThi(
                    Tong.WARNING, getString(R.string.pm_khong_du_quyen_tieu_de), null, null);
            b.bannerKhongDuQuyen.datHanhDong(
                    getString(R.string.chi_tiet_ve_danh_sach), nut -> veDanhSach());
        } else {
            b.bannerKhongDuQuyen.an();
        }
        if (khongTimThay) {
            b.bannerKhongTimThay.hienThi(
                    Tong.WARNING, getString(R.string.chi_tiet_khong_tim_thay_tieu_de), null, null);
            b.bannerKhongTimThay.datHanhDong(
                    getString(R.string.chi_tiet_ve_danh_sach), nut -> veDanhSach());
        } else {
            b.bannerKhongTimThay.an();
        }
        if (coLoi && !khongDuQuyen && !khongTimThay) {
            b.evLoi.hienThi(loi, nut -> viewModel.refresh());
        } else {
            b.evLoi.setVisibility(View.GONE);
        }

        boolean hienNoiDung = !coLoi && phieu != null;
        b.llNoiDung.setVisibility(hienNoiDung ? View.VISIBLE : View.GONE);
        if (hienNoiDung) {
            dungNoiDung(phieu);
        }
    }

    private void dungNoiDung(@NonNull PhieuMuonSV phieu) {
        if (phieu == daHienThi) {
            return;
        }
        daHienThi = phieu;
        giaiPhongAnh();
        FragmentChiTietPhieuMuonBinding b = binding();

        b.tvMa.setText(phieu.getMaPhieu() == null ? HangSo.GIA_TRI_THIEU : phieu.getMaPhieu());
        b.sbTrangThai.setTrangThai(HoTrangThai.PHIEU_MUON, phieu.getTrangThai());

        b.kvlThongTin.xoa();
        var locale = getResources().getConfiguration().getLocales().get(0);
        b.kvlThongTin.themDong(
                getString(R.string.pm_nhan_muon),
                FormatThoiGian.ngayGio(phieu.getNgayGioMuon(), locale));
        b.kvlThongTin.themDong(
                getString(R.string.pm_nhan_hen_tra),
                FormatThoiGian.ngayGio(phieu.getNgayGioHenTra(), locale));
        Integer soLanGiaHan = phieu.getSoLanGiaHan();
        b.kvlThongTin.themDong(
                getString(R.string.pm_nhan_so_lan_gia_han),
                soLanGiaHan == null ? null : String.valueOf(soLanGiaHan));

        dungThietBi(phieu);
        dungBienBan(phieu);
    }

    private void dungThietBi(@NonNull PhieuMuonSV phieu) {
        LinearLayout khung = binding().llThietBi;
        khung.removeAllViews();
        List<ChiTietPhieuMuon> ds = phieu.getDsChiTiet();
        if (ds == null) {
            return;
        }
        LayoutInflater inflater = getLayoutInflater();
        for (ChiTietPhieuMuon ct : ds) {
            ItemChiTietPhieuMuonThietBiBinding the =
                    ItemChiTietPhieuMuonThietBiBinding.inflate(inflater, khung, false);
            String ten = chuHoacGach(ct.getTenThietBi());
            the.tvTenThietBi.setText(ten);
            the.tvMaLoai.setText(
                    getString(
                            R.string.tra_cuu_ghep_hai,
                            chuHoacGach(ct.getMaThietBi()),
                            chuHoacGach(ct.getTenLoai())));

            // Lúc giao: mô tả và ảnh đứng trước lúc trả (Wireframes SCR-SV-10).
            the.tvMoTaLucGiao.setText(chuHoacGach(ct.getTinhTrangBanDau()));
            caiAnh(the.agvAnhGiao, ct.getDsAnhBanDau(), ten);

            TinhTrangTra tra = ChiTietPhieuMuonTrinhBay.tinhTrangTra(ct);
            boolean chuaTra = tra == TinhTrangTra.CHUA_TRA;
            the.sbKetQua.setVisibility(chuaTra ? View.GONE : View.VISIBLE);
            the.tvKetQuaChuaTra.setVisibility(chuaTra ? View.VISIBLE : View.GONE);
            if (!chuaTra) {
                the.sbKetQua.setTrangThai(HoTrangThai.KET_QUA_KIEM_TRA, ct.getKetQuaKiemTra());
            }
            the.tvMoTaLucTra.setText(
                    chuaTra
                            ? getString(R.string.pm_chua_tra)
                            : chuHoacGach(ct.getTinhTrangKhiTra()));
            caiAnh(the.agvAnhTra, chuaTra ? null : ct.getDsAnhKhiTra(), ten);

            // Mất: không có ngày giờ trả thực tế nên ẩn hẳn dòng này; chưa trả ghi "Chưa trả".
            the.tvTraThucTe.setVisibility(tra == TinhTrangTra.MAT ? View.GONE : View.VISIBLE);
            the.tvTraThucTe.setText(
                    getString(
                            R.string.pm_tra_thuc_te,
                            chuaTra
                                    ? getString(R.string.pm_chua_tra)
                                    : FormatThoiGian.ngayGio(
                                            ct.getNgayGioTraThucTe(),
                                            getResources()
                                                    .getConfiguration()
                                                    .getLocales()
                                                    .get(0))));

            khung.addView(the.getRoot());
        }
    }

    /**
     * Dải ảnh tình trạng ở chế độ riêng tư. {@code dsAnh == null} hoặc không có URL nào thì ẩn dải
     * (ảnh là tùy chọn). Ảnh lỗi báo ViewModel (tải lại chi tiết một lần); nút "Tải lại" của khối
     * lỗi là làm mới do người dùng chủ động.
     */
    private void caiAnh(
            @NonNull AnhGalleryView dai, @Nullable List<AnhRef> dsAnh, @NonNull String tenThietBi) {
        List<String> dsUrl = ChiTietLoaiTrinhBay.dsUrlAnh(dsAnh);
        if (dsUrl.isEmpty()) {
            dai.setVisibility(View.GONE);
            return;
        }
        dai.setVisibility(View.VISIBLE);
        dai.datAnhRiengTu(true);
        dai.datKhiChonAnh((viTri, url) -> moAnh(url, viTri, tenThietBi));
        dai.datKhiAnhLoi(() -> viewModel.baoLoiAnh());
        dai.datKhiTaiLai(nut -> viewModel.refresh());
        dai.datAnh(dsUrl, tenThietBi);
        dsGallery.add(dai);
    }

    private void moAnh(@NonNull String url, int viTri, @NonNull String tenThietBi) {
        if (getChildFragmentManager().findFragmentByTag(TAG_XEM_ANH) != null) {
            return;
        }
        ImageViewerDialogFragment.tao(url, viTri + 1, tenThietBi, true)
                .show(getChildFragmentManager(), TAG_XEM_ANH);
    }

    private void giaiPhongAnh() {
        for (AnhGalleryView dai : dsGallery) {
            dai.giaiPhong();
        }
        dsGallery.clear();
    }

    private void dungBienBan(@NonNull PhieuMuonSV phieu) {
        LinearLayout khung = binding().llBienBan;
        khung.removeAllViews();
        List<BienBanViPham> ds = phieu.getDsBienBan();
        if (ds == null || ds.isEmpty()) {
            // UI-Screens 5.10: phiếu không có biên bản thì ẩn khối biên bản.
            khung.setVisibility(View.GONE);
            return;
        }
        khung.setVisibility(View.VISIBLE);
        LayoutInflater inflater = getLayoutInflater();
        for (BienBanViPham bb : ds) {
            ItemChiTietPhieuMuonBienBanBinding the =
                    ItemChiTietPhieuMuonBienBanBinding.inflate(inflater, khung, false);
            the.sbTrangThai.setTrangThai(HoTrangThai.BIEN_BAN, bb.getTrangThai());
            var locale = getResources().getConfiguration().getLocales().get(0);
            the.tvMaNgay.setText(
                    getString(
                            R.string.pm_bien_ban_ma_ngay,
                            chuHoacGach(bb.getMaBienBan()),
                            FormatThoiGian.ngayGio(bb.getNgayLap(), locale)));
            // Số tiền do máy chủ trả, app chỉ định dạng (FA-07); không tính tổng lại.
            the.tvTongTien.setText(FormatTien.tien(bb.getTongTien(), locale));
            boolean daNop = ChiTietPhieuMuonTrinhBay.coThoiDiemNop(bb);
            the.tvDaNop.setVisibility(daNop ? View.VISIBLE : View.GONE);
            if (daNop) {
                the.tvDaNop.setText(
                        getString(
                                R.string.pm_bien_ban_da_nop,
                                FormatThoiGian.ngayGio(bb.getThoiDiemNop(), locale)));
            }
            the.tvNhacNop.setVisibility(
                    ChiTietPhieuMuonTrinhBay.coNhacNopTien(bb) ? View.VISIBLE : View.GONE);

            the.llKhoan.removeAllViews();
            List<ChiTietBienBan> dsKhoan = bb.getDsChiTiet();
            if (dsKhoan != null) {
                for (ChiTietBienBan khoan : dsKhoan) {
                    the.llKhoan.addView(taoDongKhoan(phieu, khoan));
                }
            }
            khung.addView(the.getRoot());
        }
    }

    /** Một khoản của biên bản: "thiết bị · loại vi phạm · [n ngày ·] số tiền", có dấu đầu dòng. */
    @NonNull
    private View taoDongKhoan(@NonNull PhieuMuonSV phieu, @NonNull ChiTietBienBan khoan) {
        String tenThietBi = ChiTietPhieuMuonTrinhBay.tenThietBi(phieu, khoan.getMaThietBi());
        String loai =
                NhanTrangThai.layNhan(
                        requireContext(), HoTrangThai.LOAI_VI_PHAM, khoan.getLoaiViPham());
        String tien =
                FormatTien.tien(
                        khoan.getSoTien(), getResources().getConfiguration().getLocales().get(0));
        Integer soNgayTre = khoan.getSoNgayTre();
        String noiDung =
                soNgayTre == null
                        ? getString(R.string.pm_bien_ban_khoan, tenThietBi, loai, tien)
                        : getString(
                                R.string.pm_bien_ban_khoan_tre,
                                tenThietBi,
                                loai,
                                String.valueOf(soNgayTre),
                                tien);
        SpannableString dong = new SpannableString(noiDung);
        dong.setSpan(
                new BulletSpan(getResources().getDimensionPixelSize(R.dimen.ds_space_2)),
                0,
                dong.length(),
                Spanned.SPAN_INCLUSIVE_EXCLUSIVE);
        MaterialTextView tv = new MaterialTextView(requireContext());
        tv.setTextAppearance(R.style.TextAppearance_Ds_Caption);
        tv.setText(dong);
        return tv;
    }

    @NonNull
    private static String chuHoacGach(@Nullable String chu) {
        return ChiTietLoaiTrinhBay.coChu(chu) ? chu : HangSo.GIA_TRI_THIEU;
    }

    // ---------------------------------------------------------------- điều hướng

    /** Về SCR-SV-09 (UI-Screens 5.10, UF-SV-06 E1); SCR-SV-09 tải lại khi mở lại. */
    private void veDanhSach() {
        NavController dieuHuong = NavHostFragment.findNavController(this);
        if (!dieuHuong.popBackStack(R.id.lichSuMuonTraFragment, false)) {
            dieuHuong.navigate(
                    ChiTietPhieuMuonFragmentDirections
                            .actionChiTietPhieuMuonFragmentToLichSuMuonTraFragment());
        }
    }
}
