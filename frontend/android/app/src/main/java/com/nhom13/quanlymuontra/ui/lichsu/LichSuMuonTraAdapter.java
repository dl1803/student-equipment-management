package com.nhom13.quanlymuontra.ui.lichsu;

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
import com.nhom13.quanlymuontra.databinding.ItemPhieuMuonBinding;
import com.nhom13.quanlymuontra.databinding.ItemTaiThemBinding;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonTomTat;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.function.Consumer;

/**
 * Danh sách của SCR-SV-09 (FC 6.6: {@code ListAdapter} và {@code DiffUtil}): một mục đầu (view dựng
 * sẵn của Fragment), các dòng phiếu theo đúng thứ tự máy chủ trả (mới nhất trước, không sắp xếp
 * lại, FA 3.10) và một dòng cuối khi đang tải thêm hoặc lỗi tải thêm. Dòng nhận diện theo mã phiếu.
 */
public final class LichSuMuonTraAdapter
        extends ListAdapter<LichSuMuonTraAdapter.Muc, RecyclerView.ViewHolder> {

    private static final int LOAI_DAU = 0;
    private static final int LOAI_DONG = 1;
    private static final int LOAI_CHAN = 2;

    /** Một mục của danh sách: đầu, dòng phiếu hoặc dòng cuối. */
    static final class Muc {
        final int loai;
        @Nullable final PhieuMuonTomTat dong;
        @Nullable final TrangThaiTaiThem chan;

        private Muc(int loai, @Nullable PhieuMuonTomTat dong, @Nullable TrangThaiTaiThem chan) {
            this.loai = loai;
            this.dong = dong;
            this.chan = chan;
        }

        static Muc dau() {
            return new Muc(LOAI_DAU, null, null);
        }

        static Muc dong(@NonNull PhieuMuonTomTat dong) {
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
                                Objects.requireNonNull(a.dong).getMaPhieu(),
                                Objects.requireNonNull(b.dong).getMaPhieu());
                    }
                    return true;
                }

                @Override
                public boolean areContentsTheSame(@NonNull Muc a, @NonNull Muc b) {
                    if (a.loai == LOAI_DONG) {
                        PhieuMuonTomTat x = Objects.requireNonNull(a.dong);
                        PhieuMuonTomTat y = Objects.requireNonNull(b.dong);
                        return Objects.equals(x.getTrangThai(), y.getTrangThai())
                                && Objects.equals(x.getNgayGioMuon(), y.getNgayGioMuon())
                                && Objects.equals(x.getNgayGioHenTra(), y.getNgayGioHenTra())
                                && Objects.equals(x.getSoThietBi(), y.getSoThietBi());
                    }
                    if (a.loai == LOAI_CHAN) {
                        return Objects.equals(a.chan, b.chan);
                    }
                    return true;
                }
            };

    private final View dau;
    private final Runnable thuLaiTaiThem;
    private final Consumer<PhieuMuonTomTat> khiChonDong;

    /**
     * @param dau view đầu danh sách, dựng sẵn bởi Fragment
     * @param thuLaiTaiThem xử lý nút Thử lại ở dòng cuối khi lỗi tải thêm
     * @param khiChonDong xử lý khi chạm một dòng: mở SCR-SV-10 với mã phiếu của dòng
     */
    public LichSuMuonTraAdapter(
            @NonNull View dau,
            @NonNull Runnable thuLaiTaiThem,
            @NonNull Consumer<PhieuMuonTomTat> khiChonDong) {
        super(KHAC_BIET);
        this.dau = dau;
        this.thuLaiTaiThem = thuLaiTaiThem;
        this.khiChonDong = khiChonDong;
    }

    /**
     * Đặt dữ liệu: đầu, rồi các dòng, rồi dòng cuối nếu {@code chan} khác {@link
     * TrangThaiTaiThem#KHONG}.
     */
    public void capNhat(@Nullable List<PhieuMuonTomTat> dong, @NonNull TrangThaiTaiThem chan) {
        List<Muc> cacMuc = new ArrayList<>();
        cacMuc.add(Muc.dau());
        if (dong != null) {
            for (PhieuMuonTomTat d : dong) {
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
                    ItemPhieuMuonBinding.inflate(inflater, cha, false), khiChonDong);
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

    /** Dòng phiếu mượn (CMP-16). */
    static final class DongViewHolder extends RecyclerView.ViewHolder {
        private final ItemPhieuMuonBinding binding;
        private final Consumer<PhieuMuonTomTat> khiChon;

        DongViewHolder(
                @NonNull ItemPhieuMuonBinding binding, @NonNull Consumer<PhieuMuonTomTat> khiChon) {
            super(binding.getRoot());
            this.binding = binding;
            this.khiChon = khiChon;
        }

        void gan(@NonNull PhieuMuonTomTat phieu) {
            binding.getRoot().setOnClickListener(nut -> khiChon.accept(phieu));
            Context ctx = binding.getRoot().getContext();
            binding.tvMaPhieu.setText(
                    phieu.getMaPhieu() == null ? HangSo.GIA_TRI_THIEU : phieu.getMaPhieu());
            binding.sbTrangThai.setTrangThai(HoTrangThai.PHIEU_MUON, phieu.getTrangThai());
            var locale = ctx.getResources().getConfiguration().getLocales().get(0);
            binding.tvNgayMuon.setText(
                    ctx.getString(
                            R.string.lich_su_muon,
                            FormatThoiGian.ngayGio(phieu.getNgayGioMuon(), locale)));
            Integer soThietBi = phieu.getSoThietBi();
            binding.tvHenTraSoThietBi.setText(
                    ctx.getString(
                            R.string.lich_su_hen_tra_so_thiet_bi,
                            FormatThoiGian.ngayGio(phieu.getNgayGioHenTra(), locale),
                            soThietBi == null ? HangSo.GIA_TRI_THIEU : String.valueOf(soThietBi)));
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
