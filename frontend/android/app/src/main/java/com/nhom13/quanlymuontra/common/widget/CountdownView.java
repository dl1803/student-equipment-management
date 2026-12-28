package com.nhom13.quanlymuontra.common.widget;

import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.drawable.GradientDrawable;
import android.util.AttributeSet;
import android.view.LayoutInflater;
import android.view.View;
import android.widget.LinearLayout;
import androidx.annotation.ColorRes;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.core.widget.ImageViewCompat;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.common.format.FormatDemNguoc;
import com.nhom13.quanlymuontra.common.format.FormatThoiGian;
import com.nhom13.quanlymuontra.common.nhan.Tong;
import com.nhom13.quanlymuontra.databinding.ViewCountdownBinding;
import java.time.OffsetDateTime;

/**
 * CMP-21 Bộ đếm ngược giữ chỗ (DS CMP-21, ĐX-DS-13): khối tông cảnh báo gồm biểu tượng, dòng "Còn
 * lại", giá trị {@code mm:ss} hoặc {@code HH:mm:ss}, và hạn tuyệt đối "Hạn giữ chỗ: dd/MM/yyyy
 * HH:mm". Khi về 0 giá trị đổi thành "Đang cập nhật" kèm chỉ báo quay trong lúc tải lại.
 *
 * <p>Lớp này chỉ hiển thị. Nhịp đếm, tính số giây còn lại ({@link FormatDemNguoc}) và quyết định
 * tải lại (ĐX-FA-18) do Fragment và {@code ViewModel} của màn hình làm. Không có vùng thông báo
 * trực tiếp theo từng giây (DS CMP-21).
 */
public class CountdownView extends LinearLayout {

    private final ViewCountdownBinding binding;

    public CountdownView(@NonNull Context context) {
        this(context, null);
    }

    public CountdownView(@NonNull Context context, @Nullable AttributeSet attrs) {
        this(context, attrs, 0);
    }

    public CountdownView(@NonNull Context context, @Nullable AttributeSet attrs, int defStyleAttr) {
        super(context, attrs, defStyleAttr);
        setOrientation(HORIZONTAL);
        int dem = getResources().getDimensionPixelSize(R.dimen.ds_space_3);
        setPadding(dem, dem, dem, dem);
        binding = ViewCountdownBinding.inflate(LayoutInflater.from(context), this);

        GradientDrawable nen = new GradientDrawable();
        nen.setShape(GradientDrawable.RECTANGLE);
        nen.setCornerRadius(getResources().getDimension(R.dimen.ds_radius_md));
        nen.setColor(mau(GiaoDienTong.nen(Tong.WARNING)));
        nen.setStroke(
                getResources().getDimensionPixelSize(R.dimen.ds_border_width_default),
                mau(GiaoDienTong.vien(Tong.WARNING)));
        setBackground(nen);

        ImageViewCompat.setImageTintList(
                binding.imgBieuTuong,
                ColorStateList.valueOf(mau(GiaoDienTong.bieuTuong(Tong.WARNING))));
        binding.tvGiaTri.setTextColor(mau(GiaoDienTong.chu(Tong.WARNING)));
    }

    /**
     * Đặt hạn giữ chỗ tuyệt đối để hiển thị theo giờ Việt Nam; {@code null} hiển thị dấu gạch dài.
     */
    public void datHan(@Nullable OffsetDateTime han) {
        binding.tvHan.setText(
                getContext()
                        .getString(
                                R.string.dem_nguoc_han_giu_cho,
                                FormatThoiGian.ngayGio(
                                        han,
                                        getResources().getConfiguration().getLocales().get(0))));
    }

    /**
     * Cập nhật giá trị hiển thị.
     *
     * @param conLaiGiay số giây còn lại (không âm)
     * @param dangCapNhat {@code true} khi đã về 0 và đang tải lại: hiện "Đang cập nhật" kèm chỉ báo
     *     quay
     */
    public void capNhat(long conLaiGiay, boolean dangCapNhat) {
        if (dangCapNhat) {
            binding.tvGiaTri.setText(R.string.dem_nguoc_dang_cap_nhat);
            binding.piDangCapNhat.setVisibility(View.VISIBLE);
        } else {
            binding.tvGiaTri.setText(FormatDemNguoc.conLai(conLaiGiay));
            binding.piDangCapNhat.setVisibility(View.GONE);
        }
    }

    private int mau(@ColorRes int mauResId) {
        return ContextCompat.getColor(getContext(), mauResId);
    }
}
