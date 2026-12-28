package com.nhom13.quanlymuontra.ui.bienban;

import android.content.Context;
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
import com.nhom13.quanlymuontra.databinding.ItemTaiThemBinding;
import com.nhom13.quanlymuontra.databinding.ItemViPhamBinding;
import com.nhom13.quanlymuontra.generated.model.ViPham;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiTrinhBay;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

/**
 * Danh sách của SCR-SV-12 (FC 6.6: {@code ListAdapter} và {@code DiffUtil}): một mục đầu (view dựng
 * sẵn của Fragment), các dòng vi phạm theo đúng thứ tự máy chủ trả (mới nhất trước, không sắp xếp
 * lại, FA 3.10) và một dòng cuối khi đang tải thêm hoặc lỗi tải thêm. Dòng nhận diện theo {@code
 * maViPham}.
 */
public final class DanhSachViPhamAdapter
        extends ListAdapter<DanhSachViPhamAdapter.Muc, RecyclerView.ViewHolder> {

    private static final int LOAI_DAU = 0;
    private static final int LOAI_DONG = 1;
    private static final int LOAI_CHAN = 2;

    /** Một mục của danh sách: đầu, dòng vi phạm hoặc dòng cuối. */
    static final class Muc {
        final int loai;
        @Nullable final ViPham dong;
        @Nullable final TrangThaiTaiThem chan;

        private Muc(int loai, @Nullable ViPham dong, @Nullable TrangThaiTaiThem chan) {
            this.loai = loai;
            this.dong = dong;
            this.chan = chan;
        }

        static Muc dau() {
            return new Muc(LOAI_DAU, null, null);
        }

        static Muc dong(@NonNull ViPham dong) {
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
                                Objects.requireNonNull(a.dong).getMaViPham(),
                                Objects.requireNonNull(b.dong).getMaViPham());
                    }
                    return true;
                }

                @Override
                public boolean areContentsTheSame(@NonNull Muc a, @NonNull Muc b) {
                    if (a.loai == LOAI_DONG) {
                        ViPham x = Objects.requireNonNull(a.dong);
                        ViPham y = Objects.requireNonNull(b.dong);
                        return Objects.equals(x.getLoaiViPham(), y.getLoaiViPham())
                                && Objects.equals(x.getThoiDiemGhiNhan(), y.getThoiDiemGhiNhan())
                                && Objects.equals(x.getHocKy(), y.getHocKy())
                                && Objects.equals(x.getMaBienBan(), y.getMaBienBan())
                                && Objects.equals(x.getMaYeuCau(), y.getMaYeuCau())
                                && Objects.equals(x.getMaDangKy(), y.getMaDangKy());
                    }
                    if (a.loai == LOAI_CHAN) {
                        return Objects.equals(a.chan, b.chan);
                    }
                    return true;
                }
            };

    private final View dau;
    private final Runnable thuLaiTaiThem;
    private final Runnable khiXemBienBan;

    /**
     * @param dau view đầu danh sách, dựng sẵn bởi Fragment
     * @param thuLaiTaiThem xử lý nút Thử lại ở dòng cuối khi lỗi tải thêm
     * @param khiXemBienBan xử lý khi chạm mã biên bản của một dòng: mở SCR-SV-11 (danh sách, không
     *     tham số)
     */
    public DanhSachViPhamAdapter(
            @NonNull View dau, @NonNull Runnable thuLaiTaiThem, @NonNull Runnable khiXemBienBan) {
        super(KHAC_BIET);
        this.dau = dau;
        this.thuLaiTaiThem = thuLaiTaiThem;
        this.khiXemBienBan = khiXemBienBan;
    }

    /**
     * Đặt dữ liệu: đầu, rồi các dòng, rồi dòng cuối nếu {@code chan} khác {@link
     * TrangThaiTaiThem#KHONG}.
     */
    public void capNhat(@Nullable List<ViPham> dong, @NonNull TrangThaiTaiThem chan) {
        List<Muc> cacMuc = new ArrayList<>();
        cacMuc.add(Muc.dau());
        if (dong != null) {
            for (ViPham d : dong) {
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
                    ItemViPhamBinding.inflate(inflater, cha, false), khiXemBienBan);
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

    /** Dòng vi phạm (CMP-16). */
    static final class DongViewHolder extends RecyclerView.ViewHolder {
        private final ItemViPhamBinding binding;
        private final Runnable khiXemBienBan;

        DongViewHolder(@NonNull ItemViPhamBinding binding, @NonNull Runnable khiXemBienBan) {
            super(binding.getRoot());
            this.binding = binding;
            this.khiXemBienBan = khiXemBienBan;
        }

        void gan(@NonNull ViPham viPham) {
            Context ctx = binding.getRoot().getContext();
            binding.sbLoai.setTrangThai(HoTrangThai.LOAI_VI_PHAM, viPham.getLoaiViPham());
            binding.tvThoiDiem.setText(
                    FormatThoiGian.ngayGio(
                            viPham.getThoiDiemGhiNhan(),
                            ctx.getResources().getConfiguration().getLocales().get(0)));
            binding.tvHocKy.setText(
                    ctx.getString(
                            R.string.vi_pham_hoc_ky,
                            ChiTietLoaiTrinhBay.coChu(viPham.getHocKy())
                                    ? viPham.getHocKy()
                                    : HangSo.GIA_TRI_THIEU));

            // Có mã biên bản: liên kết tới SCR-SV-11. Không có: ghi "Không có biên bản" (UI-Screens
            // 5.12).
            boolean coBienBan = ViPhamTrinhBay.coBienBan(viPham);
            binding.tlvMaBienBan.setVisibility(coBienBan ? View.VISIBLE : View.GONE);
            binding.tvKhongCoBienBan.setVisibility(coBienBan ? View.GONE : View.VISIBLE);
            if (coBienBan) {
                binding.tlvMaBienBan.setText(viPham.getMaBienBan());
                // Gán listener trước vì setOnClickListener đặt clickable.
                binding.tlvMaBienBan.setOnClickListener(nut -> khiXemBienBan.run());
            } else {
                binding.tlvMaBienBan.setOnClickListener(null);
            }

            // Mã tham chiếu (phiếu yêu cầu hoặc đăng ký chờ) của Không đến nhận; ẩn khi không có.
            String thamChieu = ViPhamTrinhBay.maThamChieu(viPham);
            binding.tvThamChieu.setVisibility(thamChieu == null ? View.GONE : View.VISIBLE);
            if (thamChieu != null) {
                binding.tvThamChieu.setText(ctx.getString(R.string.vi_pham_tham_chieu, thamChieu));
            }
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
