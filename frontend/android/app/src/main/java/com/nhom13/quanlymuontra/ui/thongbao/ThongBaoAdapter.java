package com.nhom13.quanlymuontra.ui.thongbao;

import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.recyclerview.widget.DiffUtil;
import androidx.recyclerview.widget.ListAdapter;
import androidx.recyclerview.widget.RecyclerView;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.common.format.FormatThoiGian;
import com.nhom13.quanlymuontra.common.nhan.HoTrangThai;
import com.nhom13.quanlymuontra.data.ngonngu.BoPhanTichTuyChonNgonNgu;
import com.nhom13.quanlymuontra.data.ngonngu.NgonNgu;
import com.nhom13.quanlymuontra.databinding.ItemTaiThemBinding;
import com.nhom13.quanlymuontra.databinding.ItemThongBaoBinding;
import com.nhom13.quanlymuontra.generated.model.ThongBao;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;
import java.util.Objects;
import java.util.function.Consumer;

/**
 * Danh sách của SCR-SV-13 (FC 6.6: {@code ListAdapter} và {@code DiffUtil}): một mục đầu (view dựng
 * sẵn của Fragment), các dòng thông báo theo đúng thứ tự máy chủ trả (mới nhất trước, không sắp xếp
 * lại, FA 3.10) và một dòng cuối khi đang tải thêm hoặc lỗi tải thêm. Dòng nhận diện theo {@code
 * maThongBao}. Chỉ đọc: dòng có đích ({@link DichThongBao#tuLoai}) bấm được và có chevron; dòng
 * không có đích không bấm được.
 */
public final class ThongBaoAdapter
        extends ListAdapter<ThongBaoAdapter.Muc, RecyclerView.ViewHolder> {

    private static final int LOAI_DAU = 0;
    private static final int LOAI_DONG = 1;
    private static final int LOAI_CHAN = 2;

    /** Một mục của danh sách: đầu, dòng thông báo hoặc dòng cuối. */
    static final class Muc {
        final int loai;
        @Nullable final ThongBao dong;
        @Nullable final TrangThaiTaiThem chan;

        private Muc(int loai, @Nullable ThongBao dong, @Nullable TrangThaiTaiThem chan) {
            this.loai = loai;
            this.dong = dong;
            this.chan = chan;
        }

        static Muc dau() {
            return new Muc(LOAI_DAU, null, null);
        }

        static Muc dong(@NonNull ThongBao dong) {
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
                                Objects.requireNonNull(a.dong).getMaThongBao(),
                                Objects.requireNonNull(b.dong).getMaThongBao());
                    }
                    return true;
                }

                @Override
                public boolean areContentsTheSame(@NonNull Muc a, @NonNull Muc b) {
                    if (a.loai == LOAI_DONG) {
                        ThongBao x = Objects.requireNonNull(a.dong);
                        ThongBao y = Objects.requireNonNull(b.dong);
                        return Objects.equals(x.getLoaiThongBao(), y.getLoaiThongBao())
                                && Objects.equals(x.getNoiDung(), y.getNoiDung())
                                && Objects.equals(x.getThoiDiemGui(), y.getThoiDiemGui())
                                && Objects.equals(x.getNgonNguNoiDung(), y.getNgonNguNoiDung());
                    }
                    if (a.loai == LOAI_CHAN) {
                        return Objects.equals(a.chan, b.chan);
                    }
                    return true;
                }
            };

    private final View dau;
    private final Runnable thuLaiTaiThem;
    private final Consumer<DichThongBao> khiChon;

    /**
     * @param dau view đầu danh sách, dựng sẵn bởi Fragment
     * @param thuLaiTaiThem xử lý nút Thử lại ở dòng cuối khi lỗi tải thêm
     * @param khiChon xử lý khi chạm một dòng có đích; chỉ được gọi với đích khác {@code null}
     */
    public ThongBaoAdapter(
            @NonNull View dau,
            @NonNull Runnable thuLaiTaiThem,
            @NonNull Consumer<DichThongBao> khiChon) {
        super(KHAC_BIET);
        this.dau = dau;
        this.thuLaiTaiThem = thuLaiTaiThem;
        this.khiChon = khiChon;
    }

    /**
     * Đặt dữ liệu: đầu, rồi các dòng, rồi dòng cuối nếu {@code chan} khác {@link
     * TrangThaiTaiThem#KHONG}.
     */
    public void capNhat(@Nullable List<ThongBao> dong, @NonNull TrangThaiTaiThem chan) {
        List<Muc> cacMuc = new ArrayList<>();
        cacMuc.add(Muc.dau());
        if (dong != null) {
            for (ThongBao d : dong) {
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
            return new DongViewHolder(ItemThongBaoBinding.inflate(inflater, cha, false), khiChon);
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

    /** Dòng thông báo (CMP-16 biến thể Điều hướng). */
    static final class DongViewHolder extends RecyclerView.ViewHolder {
        private final ItemThongBaoBinding binding;
        private final Consumer<DichThongBao> khiChon;

        DongViewHolder(
                @NonNull ItemThongBaoBinding binding, @NonNull Consumer<DichThongBao> khiChon) {
            super(binding.getRoot());
            this.binding = binding;
            this.khiChon = khiChon;
        }

        void gan(@NonNull ThongBao thongBao) {
            Locale locale =
                    binding.getRoot().getResources().getConfiguration().getLocales().get(0);
            binding.sbLoai.setTrangThai(HoTrangThai.LOAI_THONG_BAO, thongBao.getLoaiThongBao());
            binding.tvThoiDiem.setText(FormatThoiGian.ngayGio(thongBao.getThoiDiemGui(), locale));
            binding.tvNoiDung.setText(thongBao.getNoiDung());

            NgonNgu dangXem = NgonNgu.tuLocale(locale);
            NgonNgu ngonNguNoiDung =
                    BoPhanTichTuyChonNgonNgu.docNgonNguThongBao(thongBao.getNgonNguNoiDung());
            if (ngonNguNoiDung == null) {
                binding.tvNgonNguGoc.setText(R.string.ngon_ngu_chua_ro_noi_dung);
                binding.tvNgonNguGoc.setVisibility(View.VISIBLE);
            } else if (ngonNguNoiDung != dangXem) {
                binding.tvNgonNguGoc.setText(
                        ngonNguNoiDung == NgonNgu.VI
                                ? R.string.ngon_ngu_ban_goc_vi
                                : R.string.ngon_ngu_ban_goc_en);
                binding.tvNgonNguGoc.setVisibility(View.VISIBLE);
            } else {
                binding.tvNgonNguGoc.setVisibility(View.GONE);
            }

            // Đích chỉ theo loaiThongBao (UI-Screens 5.13); không có đích thì không bấm được, không
            // chevron.
            final DichThongBao dich = DichThongBao.tuLoai(thongBao.getLoaiThongBao());
            boolean noiDuoc = dich != null;
            binding.imgChevron.setVisibility(noiDuoc ? View.VISIBLE : View.GONE);
            View goc = binding.getRoot();
            // Gán listener trước vì setOnClickListener đặt clickable; sau đó đặt lại clickable theo
            // đích.
            if (noiDuoc) {
                goc.setOnClickListener(nut -> khiChon.accept(dich));
            } else {
                goc.setOnClickListener(null);
            }
            goc.setClickable(noiDuoc);
            goc.setFocusable(noiDuoc);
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
