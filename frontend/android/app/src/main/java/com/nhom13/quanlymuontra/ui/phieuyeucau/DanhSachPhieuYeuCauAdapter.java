package com.nhom13.quanlymuontra.ui.phieuyeucau;

import android.content.Context;
import android.text.SpannableString;
import android.text.Spanned;
import android.text.style.TextAppearanceSpan;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.recyclerview.widget.DiffUtil;
import androidx.recyclerview.widget.ListAdapter;
import androidx.recyclerview.widget.RecyclerView;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.common.HangSo;
import com.nhom13.quanlymuontra.common.format.FormatThoiGian;
import com.nhom13.quanlymuontra.common.nhan.HoTrangThai;
import com.nhom13.quanlymuontra.databinding.ItemPhieuYeuCauBinding;
import com.nhom13.quanlymuontra.databinding.ItemTaiThemBinding;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuon;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.function.Consumer;

/**
 * Danh sách của SCR-SV-06 (FC 6.6: {@code ListAdapter} và {@code DiffUtil}): một mục đầu (view dựng
 * sẵn của Fragment), các dòng phiếu theo đúng thứ tự máy chủ trả (mới nhất trước, không sắp xếp
 * lại, FA 3.10) và một dòng cuối khi đang tải thêm hoặc lỗi tải thêm. Dòng nhận diện theo mã phiếu.
 */
public final class DanhSachPhieuYeuCauAdapter
        extends ListAdapter<DanhSachPhieuYeuCauAdapter.Muc, RecyclerView.ViewHolder> {

    private static final int LOAI_DAU = 0;
    private static final int LOAI_DONG = 1;
    private static final int LOAI_CHAN = 2;

    /** Một mục của danh sách: đầu, dòng phiếu hoặc dòng cuối. */
    static final class Muc {
        final int loai;
        @Nullable final PhieuYeuCauMuon dong;
        @Nullable final TrangThaiTaiThem chan;

        private Muc(int loai, @Nullable PhieuYeuCauMuon dong, @Nullable TrangThaiTaiThem chan) {
            this.loai = loai;
            this.dong = dong;
            this.chan = chan;
        }

        static Muc dau() {
            return new Muc(LOAI_DAU, null, null);
        }

        static Muc dong(@NonNull PhieuYeuCauMuon dong) {
            return new Muc(LOAI_DONG, dong, null);
        }

        static Muc chan(@NonNull TrangThaiTaiThem trangThai) {
            return new Muc(LOAI_CHAN, null, trangThai);
        }
    }

    private static final DiffUtil.ItemCallback<Muc> KHAC_BIET =
            new DiffUtil.ItemCallback<Muc>() {
                @Override
                public boolean areItemsTheSame(@NonNull Muc a, @NonNull Muc b) {
                    if (a.loai != b.loai) {
                        return false;
                    }
                    if (a.loai == LOAI_DONG) {
                        return Objects.equals(
                                Objects.requireNonNull(a.dong).getMaYeuCau(),
                                Objects.requireNonNull(b.dong).getMaYeuCau());
                    }
                    return true;
                }

                @Override
                public boolean areContentsTheSame(@NonNull Muc a, @NonNull Muc b) {
                    if (a.loai == LOAI_DONG) {
                        PhieuYeuCauMuon x = Objects.requireNonNull(a.dong);
                        PhieuYeuCauMuon y = Objects.requireNonNull(b.dong);
                        return Objects.equals(x.getTenPhong(), y.getTenPhong())
                                && Objects.equals(x.getTrangThai(), y.getTrangThai())
                                && Objects.equals(x.getThoiGianGui(), y.getThoiGianGui());
                    }
                    if (a.loai == LOAI_CHAN) {
                        return Objects.equals(a.chan, b.chan);
                    }
                    return true;
                }
            };

    private final View dau;
    private final Runnable thuLaiTaiThem;
    private final Consumer<PhieuYeuCauMuon> khiChonDong;

    /**
     * @param dau view đầu danh sách, dựng sẵn bởi Fragment
     * @param thuLaiTaiThem xử lý nút Thử lại ở dòng cuối khi lỗi tải thêm
     * @param khiChonDong xử lý khi chạm một dòng: mở SCR-SV-07 với mã phiếu của dòng
     */
    public DanhSachPhieuYeuCauAdapter(
            @NonNull View dau,
            @NonNull Runnable thuLaiTaiThem,
            @NonNull Consumer<PhieuYeuCauMuon> khiChonDong) {
        super(KHAC_BIET);
        this.dau = dau;
        this.thuLaiTaiThem = thuLaiTaiThem;
        this.khiChonDong = khiChonDong;
    }

    /**
     * Đặt dữ liệu: đầu, rồi các dòng, rồi dòng cuối nếu {@code chan} khác {@link
     * TrangThaiTaiThem#KHONG}.
     */
    public void capNhat(@Nullable List<PhieuYeuCauMuon> dong, @NonNull TrangThaiTaiThem chan) {
        List<Muc> cacMuc = new ArrayList<>();
        cacMuc.add(Muc.dau());
        if (dong != null) {
            for (PhieuYeuCauMuon d : dong) {
                cacMuc.add(Muc.dong(d));
            }
        }
        if (chan != TrangThaiTaiThem.KHONG) {
            cacMuc.add(Muc.chan(chan));
        }
        submitList(cacMuc);
    }

    @Override
    public int getItemViewType(int viTri) {
        return getItem(viTri).loai;
    }

    @NonNull
    @Override
    public RecyclerView.ViewHolder onCreateViewHolder(@NonNull ViewGroup cha, int loai) {
        LayoutInflater inflater = LayoutInflater.from(cha.getContext());
        if (loai == LOAI_DAU) {
            ViewGroup chaCu = (ViewGroup) dau.getParent();
            if (chaCu != null) {
                chaCu.removeView(dau);
            }
            return new RecyclerView.ViewHolder(dau) {};
        }
        if (loai == LOAI_DONG) {
            return new DongViewHolder(
                    ItemPhieuYeuCauBinding.inflate(inflater, cha, false), khiChonDong);
        }
        return new ChanViewHolder(ItemTaiThemBinding.inflate(inflater, cha, false), thuLaiTaiThem);
    }

    @Override
    public void onBindViewHolder(@NonNull RecyclerView.ViewHolder vh, int viTri) {
        Muc muc = getItem(viTri);
        if (vh instanceof DongViewHolder) {
            ((DongViewHolder) vh).gan(Objects.requireNonNull(muc.dong));
        } else if (vh instanceof ChanViewHolder) {
            ((ChanViewHolder) vh).gan(Objects.requireNonNull(muc.chan));
        }
    }

    /** Dòng phiếu (CMP-16). */
    static final class DongViewHolder extends RecyclerView.ViewHolder {
        private final ItemPhieuYeuCauBinding binding;
        private final Consumer<PhieuYeuCauMuon> khiChon;

        DongViewHolder(
                @NonNull ItemPhieuYeuCauBinding binding,
                @NonNull Consumer<PhieuYeuCauMuon> khiChon) {
            super(binding.getRoot());
            this.binding = binding;
            this.khiChon = khiChon;
        }

        void gan(@NonNull PhieuYeuCauMuon phieu) {
            binding.getRoot().setOnClickListener(nut -> khiChon.accept(phieu));
            Context ctx = binding.getRoot().getContext();
            String ma = phieu.getMaYeuCau() == null ? HangSo.GIA_TRI_THIEU : phieu.getMaYeuCau();
            String phong = phieu.getTenPhong() == null ? HangSo.GIA_TRI_THIEU : phieu.getTenPhong();
            SpannableString tieuDe =
                    new SpannableString(ctx.getString(R.string.tra_cuu_ghep_hai, ma, phong));
            // Mã dùng kiểu chữ mã (DS 9.7); phần còn lại giữ kiểu tiêu đề thẻ của TextView.
            tieuDe.setSpan(
                    new TextAppearanceSpan(ctx, R.style.TextAppearance_Ds_Code),
                    0,
                    ma.length(),
                    Spanned.SPAN_EXCLUSIVE_EXCLUSIVE);
            binding.tvMaPhong.setText(tieuDe);
            binding.sbTrangThai.setTrangThai(HoTrangThai.PHIEU_YEU_CAU, phieu.getTrangThai());
            binding.tvThoiGianGui.setText(
                    ctx.getString(
                            R.string.phieu_yeu_cau_thoi_gian_gui,
                            FormatThoiGian.ngayGio(
                                    phieu.getThoiGianGui(),
                                    ctx.getResources().getConfiguration().getLocales().get(0))));
        }
    }

    /** Dòng cuối: đang tải thêm hoặc lỗi tải thêm kèm Thử lại. */
    static final class ChanViewHolder extends RecyclerView.ViewHolder {
        private final ItemTaiThemBinding binding;

        ChanViewHolder(@NonNull ItemTaiThemBinding binding, @NonNull Runnable thuLai) {
            super(binding.getRoot());
            this.binding = binding;
            binding.btnThuLaiTaiThem.setOnClickListener(nut -> thuLai.run());
        }

        void gan(@NonNull TrangThaiTaiThem trangThai) {
            binding.piTaiThem.setVisibility(
                    trangThai == TrangThaiTaiThem.DANG_TAI ? View.VISIBLE : View.GONE);
            binding.llLoiTaiThem.setVisibility(
                    trangThai == TrangThaiTaiThem.LOI ? View.VISIBLE : View.GONE);
        }
    }
}
