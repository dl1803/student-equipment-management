package com.nhom13.quanlymuontra.ui.ngonngu;

import android.app.Dialog;
import android.content.DialogInterface;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.appcompat.app.AppCompatDelegate;
import androidx.core.os.LocaleListCompat;
import androidx.fragment.app.DialogFragment;
import com.nhom13.quanlymuontra.AppContainer;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.UngDung;
import com.nhom13.quanlymuontra.common.nhan.Tong;
import com.nhom13.quanlymuontra.data.model.ApiError;
import com.nhom13.quanlymuontra.data.ngonngu.NgonNgu;
import com.nhom13.quanlymuontra.data.ngonngu.QuanLyNgonNgu;
import com.nhom13.quanlymuontra.data.ngonngu.TrangThaiDongBoNgonNgu;
import com.nhom13.quanlymuontra.data.repository.NgonNguRepository;
import com.nhom13.quanlymuontra.databinding.DialogChonNgonNguBinding;

/**
 * Hộp thoại chọn ngôn ngữ Việt – Anh.
 *
 * <ul>
 *   <li>Chưa đăng nhập: chọn xong áp dụng ngay và lưu lựa chọn công khai trên thiết bị, không gọi
 *       PUT.
 *   <li>Đã đăng nhập: chọn để xem trước, bấm "Lưu cho tài khoản" để PUT một lần, Hủy/Back quay lại
 *       ngôn ngữ trước khi mở nếu chưa gửi PUT.
 * </ul>
 */
public class ChonNgonNguDialogFragment extends DialogFragment {

    public static final String TAG = "ChonNgonNguDialog";
    private static final String ARG_DA_DANG_NHAP = "da_dang_nhap";
    private static final String STATE_DA_GUI_PUT = "da_gui_put";
    private static final String STATE_LOI_LUU = "loi_luu";

    private DialogChonNgonNguBinding binding;
    private boolean daDangNhap;
    private boolean daGuiPut;
    @Nullable private String loiLuuNganGon;
    private boolean dangCapNhatRadio;
    @Nullable private QuanLyNgonNgu quanLyNgonNgu;
    @Nullable private NgonNguRepository ngonNguRepository;

    @NonNull
    public static ChonNgonNguDialogFragment tao(boolean daDangNhap) {
        ChonNgonNguDialogFragment fragment = new ChonNgonNguDialogFragment();
        Bundle args = new Bundle();
        args.putBoolean(ARG_DA_DANG_NHAP, daDangNhap);
        fragment.setArguments(args);
        return fragment;
    }

    @Override
    public void onCreate(@Nullable Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        daDangNhap = getArguments() != null && getArguments().getBoolean(ARG_DA_DANG_NHAP, false);
        if (savedInstanceState != null) {
            daGuiPut = savedInstanceState.getBoolean(STATE_DA_GUI_PUT, false);
            loiLuuNganGon = savedInstanceState.getString(STATE_LOI_LUU);
        }
        AppContainer container = ((UngDung) requireActivity().getApplication()).getAppContainer();
        quanLyNgonNgu = container.getQuanLyNgonNgu();
        ngonNguRepository = container.getNgonNguRepository();
        if (daDangNhap && quanLyNgonNgu != null && savedInstanceState == null) {
            quanLyNgonNgu.moHopThoai();
        }
    }

    @Override
    public void onSaveInstanceState(@NonNull Bundle outState) {
        super.onSaveInstanceState(outState);
        outState.putBoolean(STATE_DA_GUI_PUT, daGuiPut);
        outState.putString(STATE_LOI_LUU, loiLuuNganGon);
    }

    @Nullable
    @Override
    public View onCreateView(
            @NonNull LayoutInflater inflater,
            @Nullable ViewGroup container,
            @Nullable Bundle savedInstanceState) {
        binding = DialogChonNgonNguBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onStart() {
        super.onStart();
        Dialog dialog = getDialog();
        if (dialog != null && dialog.getWindow() != null) {
            dialog.getWindow().setBackgroundDrawableResource(android.R.color.transparent);
            dialog.getWindow()
                    .setLayout(
                            ViewGroup.LayoutParams.MATCH_PARENT,
                            ViewGroup.LayoutParams.WRAP_CONTENT);
        }
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        if (quanLyNgonNgu == null) {
            dismissAllowingStateLoss();
            return;
        }
        binding.tvAnhHuong.setVisibility(daDangNhap ? View.VISIBLE : View.GONE);
        binding.rgNgonNgu.setOnCheckedChangeListener(
                (group, checkedId) -> {
                    if (dangCapNhatRadio) {
                        return;
                    }
                    NgonNgu chon = checkedId == R.id.rb_tieng_anh ? NgonNgu.EN : NgonNgu.VI;
                    if (daDangNhap) {
                        TrangThaiDongBoNgonNgu tt =
                                quanLyNgonNgu.getTrangThaiHienTai().trangThaiDongBo;
                        if (tt != TrangThaiDongBoNgonNgu.DANG_LUU
                                && tt != TrangThaiDongBoNgonNgu.CHUA_RO) {
                            daGuiPut = false;
                        }
                        quanLyNgonNgu.xemTruoc(chon);
                        apDungLocale(chon);
                    } else {
                        quanLyNgonNgu.chonCongKhai(chon);
                        apDungLocale(chon);
                        dismissAllowingStateLoss();
                    }
                });

        binding.btnHuyHoacDong.setOnClickListener(
                v -> {
                    if (daDangNhap && !daGuiPut) {
                        NgonNgu truoc = quanLyNgonNgu.huyXemTruoc();
                        apDungLocale(truoc);
                    } else if (daDangNhap) {
                        quanLyNgonNgu.dongHopThoai();
                    }
                    dismissAllowingStateLoss();
                });

        binding.btnLuu.setOnClickListener(v -> luuChoTaiKhoan());
        binding.btnKiemTra.setOnClickListener(v -> kiemTraLai());
        binding.btnDungBanDaLuu.setOnClickListener(
                v -> {
                    NgonNgu dich = quanLyNgonNgu.dungBanDaLuu();
                    loiLuuNganGon = null;
                    apDungLocale(dich);
                    capNhatGiaoDien(quanLyNgonNgu.getTrangThaiHienTai());
                });

        quanLyNgonNgu.getTrangThai().observe(getViewLifecycleOwner(), this::capNhatGiaoDien);
        capNhatGiaoDien(quanLyNgonNgu.getTrangThaiHienTai());
    }

    @Override
    public void onCancel(@NonNull DialogInterface dialog) {
        if (daDangNhap && quanLyNgonNgu != null) {
            if (!daGuiPut) {
                NgonNgu truoc = quanLyNgonNgu.huyXemTruoc();
                apDungLocale(truoc);
            } else {
                quanLyNgonNgu.dongHopThoai();
            }
        }
        super.onCancel(dialog);
    }

    @Override
    public void onDestroyView() {
        binding = null;
        super.onDestroyView();
    }

    private void capNhatGiaoDien(@NonNull QuanLyNgonNgu.TrangThai tt) {
        if (binding == null) {
            return;
        }
        dangCapNhatRadio = true;
        binding.rgNgonNgu.check(tt.dangXem == NgonNgu.EN ? R.id.rb_tieng_anh : R.id.rb_tieng_viet);
        dangCapNhatRadio = false;

        if (!daDangNhap) {
            binding.btnLuu.setVisibility(View.GONE);
            binding.bannerTrangThai.an();
            binding.llHanhDongDoiChieu.setVisibility(View.GONE);
            binding.btnHuyHoacDong.setText(R.string.hanh_dong_dong);
            return;
        }

        boolean dangLuu = tt.trangThaiDongBo == TrangThaiDongBoNgonNgu.DANG_LUU;
        boolean khongHoTro = tt.trangThaiDongBo == TrangThaiDongBoNgonNgu.KHONG_HO_TRO;
        boolean chuaRo = tt.trangThaiDongBo == TrangThaiDongBoNgonNgu.CHUA_RO;

        binding.rbTiengViet.setEnabled(!dangLuu);
        binding.rbTiengAnh.setEnabled(!dangLuu);
        binding.btnLuu.setVisibility(khongHoTro ? View.GONE : View.VISIBLE);
        binding.btnLuu.setEnabled(!dangLuu && !chuaRo);
        if (tt.coXungDotDoiChieu) {
            binding.btnLuu.setText(R.string.ngon_ngu_luu_lua_chon_nay);
        } else {
            binding.btnLuu.setText(R.string.ngon_ngu_luu);
        }
        binding.btnHuyHoacDong.setText(
                daGuiPut || dangLuu ? R.string.hanh_dong_dong : R.string.hanh_dong_huy);

        hienBannerTrangThai(tt);

        boolean hienKiemTra = chuaRo;
        boolean hienDungBanLuu = tt.coXungDotDoiChieu;
        binding.btnKiemTra.setVisibility(hienKiemTra ? View.VISIBLE : View.GONE);
        binding.btnDungBanDaLuu.setVisibility(hienDungBanLuu ? View.VISIBLE : View.GONE);
        binding.llHanhDongDoiChieu.setVisibility(
                hienKiemTra || hienDungBanLuu ? View.VISIBLE : View.GONE);
    }

    private void hienBannerTrangThai(@NonNull QuanLyNgonNgu.TrangThai tt) {
        if (loiLuuNganGon != null) {
            binding.bannerTrangThai.hienThi(Tong.DANGER, null, loiLuuNganGon, null);
            return;
        }
        if (tt.coXungDotDoiChieu) {
            String tenServer =
                    tt.giaTriServerKhac != null
                            ? tt.giaTriServerKhac.getTenTuGoi()
                            : getString(R.string.ngon_ngu_tai_khoan_chua_chon);
            binding.bannerTrangThai.hienThi(
                    Tong.WARNING, null, getString(R.string.ngon_ngu_xung_dot, tenServer), null);
            return;
        }
        switch (tt.trangThaiDongBo) {
            case DA_DONG_BO:
                binding.bannerTrangThai.hienThi(
                        Tong.SUCCESS, null, getString(R.string.ngon_ngu_da_luu), null);
                break;
            case CHUA_DAT:
                binding.bannerTrangThai.hienThi(
                        Tong.INFO, null, getString(R.string.ngon_ngu_chua_dat), null);
                break;
            case TAM_THOI:
                binding.bannerTrangThai.hienThi(
                        Tong.WARNING, null, getString(R.string.ngon_ngu_tam), null);
                break;
            case KHONG_HO_TRO:
                binding.bannerTrangThai.hienThi(
                        Tong.WARNING, null, getString(R.string.ngon_ngu_khong_ho_tro), null);
                break;
            case CHUA_RO:
                binding.bannerTrangThai.hienThi(
                        Tong.WARNING, null, getString(R.string.ngon_ngu_chua_ro), null);
                break;
            case DANG_LUU:
                binding.bannerTrangThai.hienThi(
                        Tong.INFO, null, getString(R.string.hanh_dong_dang_xu_ly), null);
                break;
            default:
                binding.bannerTrangThai.an();
                break;
        }
    }

    private void luuChoTaiKhoan() {
        if (quanLyNgonNgu == null || ngonNguRepository == null) {
            return;
        }
        QuanLyNgonNgu.TrangThai hienTai = quanLyNgonNgu.getTrangThaiHienTai();
        NgonNgu canLuu = hienTai.dangXem;
        if (!quanLyNgonNgu.batDauLuu(canLuu)) {
            return;
        }
        daGuiPut = true;
        loiLuuNganGon = null;
        final long theHe = hienTai.theHePhien;
        ngonNguRepository.luuNgonNguCuaToi(
                canLuu,
                ketQua -> {
                    switch (ketQua.ketQua) {
                        case THANH_CONG:
                            if (ketQua.ngonNgu != null) {
                                quanLyNgonNgu.luuThanhCong(theHe, ketQua.ngonNgu);
                            }
                            break;
                        case KHONG_HO_TRO:
                            quanLyNgonNgu.luuKhongHoTro(theHe);
                            break;
                        case THAT_BAI_RO_RANG:
                            quanLyNgonNgu.luuThatBaiRoRang(theHe);
                            if (isAdded() && ketQua.loi != null) {
                                loiLuuNganGon = chuLoiLuu(ketQua.loi);
                                capNhatGiaoDien(quanLyNgonNgu.getTrangThaiHienTai());
                            }
                            break;
                        case CHUA_RO:
                        default:
                            quanLyNgonNgu.luuChuaRo(theHe, canLuu);
                            break;
                    }
                });
    }

    private void kiemTraLai() {
        if (quanLyNgonNgu == null || ngonNguRepository == null) {
            return;
        }
        loiLuuNganGon = null;
        QuanLyNgonNgu.YeuCauDoc yeuCau = quanLyNgonNgu.batDauDocThuCong();
        ngonNguRepository.layNgonNguCuaToi(
                ketQua -> {
                    if (ketQua.thanhCong) {
                        quanLyNgonNgu.ghiNhanDocDoiChieu(yeuCau, ketQua.ngonNgu);
                    }
                });
    }

    @NonNull
    private String chuLoiLuu(@NonNull ApiError loi) {
        Integer status = loi.getStatus();
        if (status != null && status == 400) {
            return getString(R.string.ngon_ngu_loi_dinh_dang);
        }
        if (status != null && status == 429) {
            return getString(R.string.ngon_ngu_qua_nhieu_yeu_cau);
        }
        return getString(R.string.ngon_ngu_loi_luu);
    }

    /** Chỉ gọi {@link AppCompatDelegate#setApplicationLocales} khi giá trị thực sự thay đổi. */
    public static void apDungLocale(@NonNull NgonNgu ngonNgu) {
        LocaleListCompat hienTai = AppCompatDelegate.getApplicationLocales();
        String maHienTai = hienTai.isEmpty() ? null : hienTai.get(0).getLanguage();
        if (ngonNgu.getMa().equals(maHienTai)) {
            return;
        }
        AppCompatDelegate.setApplicationLocales(LocaleListCompat.forLanguageTags(ngonNgu.getMa()));
    }
}
