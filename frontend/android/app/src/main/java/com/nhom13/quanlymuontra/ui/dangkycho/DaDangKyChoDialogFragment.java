package com.nhom13.quanlymuontra.ui.dangkycho;

import android.app.Dialog;
import android.graphics.Color;
import android.graphics.drawable.ColorDrawable;
import android.os.Bundle;
import android.text.SpannableString;
import android.text.Spanned;
import android.text.style.TextAppearanceSpan;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.view.WindowManager;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.DialogFragment;
import androidx.fragment.app.FragmentManager;
import androidx.lifecycle.LifecycleOwner;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.common.HangSo;
import com.nhom13.quanlymuontra.common.nhan.HoTrangThai;
import com.nhom13.quanlymuontra.databinding.DialogDaDangKyChoBinding;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import java.util.Objects;

/**
 * DLG-SV-01 Đã đăng ký chờ (UI-Screens, DS CMP-26 loại Kết quả). Hiển thị kết quả của một đăng ký
 * chờ vừa tạo ở SCR-SV-03 hoặc SCR-SV-04: mã đăng ký, loại, phòng, trạng thái Đang chờ, số thứ tự
 * chờ và lời giải thích. Hai nút: "Đóng" (nút phụ, tiêu điểm ban đầu) và "Xem danh sách chờ" (nút
 * chính, mở SCR-SV-08). Không đóng khi chạm lớp nền.
 *
 * <p>Dữ liệu hiển thị lấy từ phản hồi của lần đăng ký (không có API tra một đăng ký) nên truyền qua
 * {@code arguments}. Màn hình chủ hiển thị bằng {@link #hien} với {@code getChildFragmentManager()}
 * và nhận lựa chọn "Xem danh sách chờ" bằng {@link #datKhiXemDanhSach}.
 */
public class DaDangKyChoDialogFragment extends DialogFragment {

    private static final String KHOA_KET_QUA = "daDangKyCho";
    private static final String KEY_XEM_DANH_SACH = "xemDanhSach";
    private static final String TAG = "daDangKyCho";
    private static final String ARG_MA_DANG_KY = "maDangKy";
    private static final String ARG_TEN_LOAI = "tenLoai";
    private static final String ARG_TEN_PHONG = "tenPhong";
    private static final String ARG_TRANG_THAI = "trangThai";
    private static final String ARG_SO_THU_TU = "soThuTu";
    private static final int KHONG_CO_SO_THU_TU = -1;

    private DialogDaDangKyChoBinding _binding;

    /** Hiển thị hộp cho {@code dangKy}; bỏ qua nếu hộp đang hiện. */
    public static void hien(@NonNull FragmentManager quanLy, @NonNull DangKyCho dangKy) {
        if (quanLy.findFragmentByTag(TAG) != null) {
            return;
        }
        Bundle thamSo = new Bundle();
        thamSo.putString(ARG_MA_DANG_KY, dangKy.getMaDangKy());
        thamSo.putString(ARG_TEN_LOAI, dangKy.getTenLoai());
        thamSo.putString(ARG_TEN_PHONG, dangKy.getTenPhong());
        thamSo.putString(ARG_TRANG_THAI, dangKy.getTrangThai());
        Integer so = dangKy.getSoThuTuCho();
        thamSo.putInt(ARG_SO_THU_TU, so == null ? KHONG_CO_SO_THU_TU : so);
        DaDangKyChoDialogFragment hop = new DaDangKyChoDialogFragment();
        hop.setArguments(thamSo);
        hop.show(quanLy, TAG);
    }

    /**
     * Đăng ký xử lý khi sinh viên chọn "Xem danh sách chờ"; {@code quanLy} là nơi đã gọi {@link
     * #hien}.
     */
    public static void datKhiXemDanhSach(
            @NonNull FragmentManager quanLy, @NonNull LifecycleOwner chu, @NonNull Runnable viec) {
        quanLy.setFragmentResultListener(
                KHOA_KET_QUA,
                chu,
                (khoa, ketQua) -> {
                    if (ketQua.getBoolean(KEY_XEM_DANH_SACH)) {
                        viec.run();
                    }
                });
    }

    @NonNull
    @Override
    public Dialog onCreateDialog(@Nullable Bundle savedInstanceState) {
        Dialog hop = super.onCreateDialog(savedInstanceState);
        hop.setCanceledOnTouchOutside(false);
        return hop;
    }

    @NonNull
    private DialogDaDangKyChoBinding binding() {
        return Objects.requireNonNull(_binding);
    }

    @Nullable
    @Override
    public View onCreateView(
            @NonNull LayoutInflater inflater,
            @Nullable ViewGroup container,
            @Nullable Bundle savedInstanceState) {
        _binding = DialogDaDangKyChoBinding.inflate(inflater, container, false);
        return _binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);
        Bundle thamSo = requireArguments();
        String ma = chuoiHoacThieu(thamSo.getString(ARG_MA_DANG_KY));
        String loai = chuoiHoacThieu(thamSo.getString(ARG_TEN_LOAI));
        String phong = chuoiHoacThieu(thamSo.getString(ARG_TEN_PHONG));

        SpannableString thongTin =
                new SpannableString(getString(R.string.dang_ky_cho_dlg_thong_tin, ma, loai, phong));
        // Mã dùng kiểu chữ mã (DS 9.7); phần còn lại giữ kiểu thân bài của TextView.
        thongTin.setSpan(
                new TextAppearanceSpan(requireContext(), R.style.TextAppearance_Ds_Code),
                0,
                ma.length(),
                Spanned.SPAN_EXCLUSIVE_EXCLUSIVE);
        binding().tvThongTin.setText(thongTin);

        binding()
                .sbTrangThai
                .setTrangThai(HoTrangThai.DANG_KY_CHO, thamSo.getString(ARG_TRANG_THAI));
        int soThuTu = thamSo.getInt(ARG_SO_THU_TU, KHONG_CO_SO_THU_TU);
        if (soThuTu == KHONG_CO_SO_THU_TU) {
            binding().tvSoThuTu.setVisibility(View.GONE);
        } else {
            binding()
                    .tvSoThuTu
                    .setText(getString(R.string.dang_ky_cho_so_thu_tu, String.valueOf(soThuTu)));
            binding().tvSoThuTu.setVisibility(View.VISIBLE);
        }

        // Rộng bằng màn hình trừ lề ds_space_6 mỗi bên (đã là padding của lớp nền), tối đa
        // ds_size_dialog_max.
        int toiDa = getResources().getDimensionPixelSize(R.dimen.ds_size_dialog_max);
        int le = getResources().getDimensionPixelSize(R.dimen.ds_space_6);
        int rongKhaDung = getResources().getDisplayMetrics().widthPixels - 2 * le;
        ViewGroup.LayoutParams thongSoHop = binding().llHop.getLayoutParams();
        thongSoHop.width = Math.min(rongKhaDung, toiDa);
        binding().llHop.setLayoutParams(thongSoHop);

        binding().btnDong.setOnClickListener(nut -> dismiss());
        binding()
                .btnXemDanhSach
                .setOnClickListener(
                        nut -> {
                            Bundle ketQua = new Bundle();
                            ketQua.putBoolean(KEY_XEM_DANH_SACH, true);
                            getParentFragmentManager().setFragmentResult(KHOA_KET_QUA, ketQua);
                            dismiss();
                        });
        // Tiêu điểm ban đầu ở nút Đóng (DS CMP-26 loại Kết quả).
        binding().btnDong.requestFocus();
    }

    @Override
    public void onStart() {
        super.onStart();
        Dialog hop = getDialog();
        if (hop == null || hop.getWindow() == null) {
            return;
        }
        // Lớp nền phủ do dialog_da_dang_ky_cho.xml vẽ bằng color.overlay.scrim nên bỏ nền và độ mờ
        // mặc định.
        Window cuaSo = hop.getWindow();
        cuaSo.setBackgroundDrawable(new ColorDrawable(Color.TRANSPARENT));
        cuaSo.clearFlags(WindowManager.LayoutParams.FLAG_DIM_BEHIND);
        cuaSo.setLayout(ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.MATCH_PARENT);
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        _binding = null;
    }

    @NonNull
    private static String chuoiHoacThieu(@Nullable String chuoi) {
        return chuoi == null || chuoi.isEmpty() ? HangSo.GIA_TRI_THIEU : chuoi;
    }
}
