package com.nhom13.quanlymuontra.ui.bienban;

import android.content.Context;
import java.util.Locale;
import android.text.SpannableString;
import android.text.Spanned;
import android.text.style.BulletSpan;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.recyclerview.widget.DiffUtil;
import androidx.recyclerview.widget.ListAdapter;
import androidx.recyclerview.widget.RecyclerView;
import com.google.android.material.textview.MaterialTextView;
import com.nhom13.quanlymuontra.R;
import com.nhom13.quanlymuontra.common.HangSo;
import com.nhom13.quanlymuontra.common.format.FormatThoiGian;
import com.nhom13.quanlymuontra.common.format.FormatTien;
import com.nhom13.quanlymuontra.common.nhan.HoTrangThai;
import com.nhom13.quanlymuontra.common.nhan.NhanTrangThai;
import com.nhom13.quanlymuontra.databinding.ItemBienBanBinding;
import com.nhom13.quanlymuontra.databinding.ItemTaiThemBinding;
import com.nhom13.quanlymuontra.generated.model.BienBanViPham;
import com.nhom13.quanlymuontra.generated.model.ChiTietBienBan;
import com.nhom13.quanlymuontra.ui.lichsu.ChiTietPhieuMuonTrinhBay;
import com.nhom13.quanlymuontra.ui.tracuu.ChiTietLoaiTrinhBay;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.Set;
import java.util.function.Consumer;

/**
 * Danh sách của SCR-SV-11 (FC 6.6: {@code ListAdapter} và {@code DiffUtil}): một mục đầu (view dựng
 * sẵn của Fragment), các thẻ biên bản theo đúng thứ tự máy chủ trả (mới nhất trước, không sắp xếp
 * lại, FA 3.10) và một dòng cuối khi đang tải thêm hoặc lỗi tải thêm. Thẻ nhận diện theo mã biên
 * bản; trạng thái mở rộng các khoản là một phần nội dung của thẻ.
 */
public final class BienBanPhiPhatAdapter
        extends ListAdapter<BienBanPhiPhatAdapter.Muc, RecyclerView.ViewHolder> {

    private static final int LOAI_DAU = 0;
    private static final int LOAI_DONG = 1;
    private static final int LOAI_CHAN = 2;

    /** Một mục của danh sách: đầu, thẻ biên bản hoặc dòng cuối. */
    static final class Muc {
        final int loai;
        @Nullable final BienBanViPham dong;
        final boolean moRong;
        @Nullable final TrangThaiTaiThem chan;

        private Muc(
                int loai,
                @Nullable BienBanViPham dong,
                boolean moRong,
                @Nullable TrangThaiTaiThem chan) {
            this.loai = loai;
            this.dong = dong;
            this.moRong = moRong;
            this.chan = chan;
        }

        static Muc dau() {
            return new Muc(LOAI_DAU, null, false, null);
        }

        static Muc dong(@NonNull BienBanViPham dong, boolean moRong) {
            return new Muc(LOAI_DONG, dong, moRong, null);
        }

        static Muc chan(@NonNull TrangThaiTaiThem trangThai) {
            return new Muc(LOAI_CHAN, null, false, trangThai);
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
                                Objects.requireNonNull(a.dong).getMaBienBan(),
                                Objects.requireNonNull(b.dong).getMaBienBan());
                    }
                    return true;
                }

                @Override
                public boolean areContentsTheSame(@NonNull Muc a, @NonNull Muc b) {
                    if (a.loai == LOAI_DONG) {
                        BienBanViPham x = Objects.requireNonNull(a.dong);
                        BienBanViPham y = Objects.requireNonNull(b.dong);
                        return a.moRong == b.moRong
                                && Objects.equals(x.getMaPhieuMuon(), y.getMaPhieuMuon())
                                && Objects.equals(x.getTrangThai(), y.getTrangThai())
                                && Objects.equals(x.getNgayLap(), y.getNgayLap())
                                && Objects.equals(x.getTongTien(), y.getTongTien())
                                && Objects.equals(x.getThoiDiemNop(), y.getThoiDiemNop())
                                && Objects.equals(x.getDsChiTiet(), y.getDsChiTiet());
                    }
                    if (a.loai == LOAI_CHAN) {
                        return Objects.equals(a.chan, b.chan);
                    }
                    return true;
                }
            };

    private final View dau;
    private final Runnable thuLaiTaiThem;
    private final Consumer<String> khiChonPhieuMuon;
    private final Consumer<String> khiDoiMoRong;

    /**
     * @param dau view đầu danh sách, dựng sẵn bởi Fragment
     * @param thuLaiTaiThem xử lý nút Thử lại ở dòng cuối khi lỗi tải thêm
     * @param khiChonPhieuMuon xử lý khi chạm mã phiếu mượn của một thẻ: mở SCR-SV-10 với mã phiếu
     *     đó
     * @param khiDoiMoRong xử lý khi bấm Xem các khoản / Ẩn các khoản của một thẻ, nhận mã biên bản
     */
    public BienBanPhiPhatAdapter(
            @NonNull View dau,
            @NonNull Runnable thuLaiTaiThem,
            @NonNull Consumer<String> khiChonPhieuMuon,
            @NonNull Consumer<String> khiDoiMoRong) {
        super(KHAC_BIET);
        this.dau = dau;
        this.thuLaiTaiThem = thuLaiTaiThem;
        this.khiChonPhieuMuon = khiChonPhieuMuon;
        this.khiDoiMoRong = khiDoiMoRong;
    }

    /**
     * Đặt dữ liệu: đầu, rồi các thẻ, rồi dòng cuối nếu {@code chan} khác {@link
     * TrangThaiTaiThem#KHONG}.
     *
     * @param daMoRong tập mã biên bản đang mở rộng các khoản
     */
    public void capNhat(
            @Nullable List<BienBanViPham> dong,
            @NonNull Set<String> daMoRong,
            @NonNull TrangThaiTaiThem chan) {
        List<Muc> cacMuc = new ArrayList<>();
        cacMuc.add(Muc.dau());
        if (dong != null) {
            for (BienBanViPham d : dong) {
                String ma = d.getMaBienBan();
                cacMuc.add(Muc.dong(d, ma != null && daMoRong.contains(ma)));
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
                    ItemBienBanBinding.inflate(inflater, cha, false),
                    khiChonPhieuMuon,
                    khiDoiMoRong);
        }
        return new ChanViewHolder(ItemTaiThemBinding.inflate(inflater, cha, false), thuLaiTaiThem);
    }

    @Override
    public void onBindViewHolder(@NonNull RecyclerView.ViewHolder vh, int viTri) {
        Muc muc = getItem(viTri);
        if (vh instanceof DongViewHolder) {
            ((DongViewHolder) vh).gan(Objects.requireNonNull(muc.dong), muc.moRong);
        } else if (vh instanceof ChanViewHolder) {
            ((ChanViewHolder) vh).gan(Objects.requireNonNull(muc.chan));
        }
    }

    /** Thẻ một biên bản (CMP-16). */
    static final class DongViewHolder extends RecyclerView.ViewHolder {
        private final ItemBienBanBinding binding;
        private final Consumer<String> khiChonPhieuMuon;
        private final Consumer<String> khiDoiMoRong;

        DongViewHolder(
                @NonNull ItemBienBanBinding binding,
                @NonNull Consumer<String> khiChonPhieuMuon,
                @NonNull Consumer<String> khiDoiMoRong) {
            super(binding.getRoot());
            this.binding = binding;
            this.khiChonPhieuMuon = khiChonPhieuMuon;
            this.khiDoiMoRong = khiDoiMoRong;
        }

        void gan(@NonNull BienBanViPham bienBan, boolean moRong) {
            Context ctx = binding.getRoot().getContext();
            final String maBienBan = bienBan.getMaBienBan();
            final String maPhieu = bienBan.getMaPhieuMuon();

            binding.tvMaBienBan.setText(chuHoacGach(maBienBan));
            binding.sbTrangThai.setTrangThai(HoTrangThai.BIEN_BAN, bienBan.getTrangThai());

            // Mã phiếu mượn là liên kết tới SCR-SV-10; thiếu mã thì chỉ hiện dấu gạch dài, không
            // bấm được.
            boolean coPhieu = ChiTietLoaiTrinhBay.coChu(maPhieu);
            binding.tlvMaPhieu.setText(chuHoacGach(maPhieu));
            // Gán listener trước vì setOnClickListener đặt clickable; enabled và clickable đặt sau
            // cùng.
            if (coPhieu) {
                binding.tlvMaPhieu.setOnClickListener(nut -> khiChonPhieuMuon.accept(maPhieu));
            } else {
                binding.tlvMaPhieu.setOnClickListener(null);
            }
            binding.tlvMaPhieu.setEnabled(coPhieu);
            binding.tlvMaPhieu.setClickable(coPhieu);

            // Số tiền do máy chủ trả, app chỉ định dạng (FA-07); không tính tổng lại.
            Locale locale = ctx.getResources().getConfiguration().getLocales().get(0);
            binding.tvLap.setText(
                    ctx.getString(
                            R.string.bien_ban_lap,
                            FormatThoiGian.ngayGio(bienBan.getNgayLap(), locale),
                            FormatTien.tien(bienBan.getTongTien(), locale)));

            boolean daNop = ChiTietPhieuMuonTrinhBay.coThoiDiemNop(bienBan);
            binding.tvDaNop.setVisibility(daNop ? View.VISIBLE : View.GONE);
            if (daNop) {
                binding.tvDaNop.setText(
                        ctx.getString(
                                R.string.pm_bien_ban_da_nop,
                                FormatThoiGian.ngayGio(bienBan.getThoiDiemNop(), locale)));
            }
            // Chưa nộp: nhắc nộp trực tiếp tại quầy; không có thanh toán trực tuyến (UF-SV-06 A1).
            binding.tvNhacNop.setVisibility(
                    ChiTietPhieuMuonTrinhBay.coNhacNopTien(bienBan) ? View.VISIBLE : View.GONE);

            binding.btnKhoan.setText(
                    moRong ? R.string.bien_ban_an_khoan : R.string.bien_ban_xem_khoan);
            if (ChiTietLoaiTrinhBay.coChu(maBienBan)) {
                binding.btnKhoan.setOnClickListener(nut -> khiDoiMoRong.accept(maBienBan));
            } else {
                binding.btnKhoan.setOnClickListener(null);
            }

            binding.llKhoan.removeAllViews();
            binding.llKhoan.setVisibility(moRong ? View.VISIBLE : View.GONE);
            List<ChiTietBienBan> dsKhoan = bienBan.getDsChiTiet();
            if (moRong && dsKhoan != null) {
                for (ChiTietBienBan khoan : dsKhoan) {
                    binding.llKhoan.addView(taoDongKhoan(ctx, khoan));
                }
            }
        }

        /**
         * Một khoản: "mã thiết bị · loại vi phạm · [n ngày ·] số tiền", có dấu đầu dòng. Hợp đồng
         * chỉ trả mã thiết bị ({@code ChiTietBienBan.maThietBi}), không có tên; app không gọi thêm
         * API để tra tên.
         */
        @NonNull
        private static View taoDongKhoan(@NonNull Context ctx, @NonNull ChiTietBienBan khoan) {
            String thietBi = chuHoacGach(khoan.getMaThietBi());
            String loai =
                    NhanTrangThai.layNhan(ctx, HoTrangThai.LOAI_VI_PHAM, khoan.getLoaiViPham());
            Locale locale = ctx.getResources().getConfiguration().getLocales().get(0);
            String tien = FormatTien.tien(khoan.getSoTien(), locale);
            Integer soNgayTre = khoan.getSoNgayTre();
            String noiDung =
                    soNgayTre == null
                            ? ctx.getString(R.string.pm_bien_ban_khoan, thietBi, loai, tien)
                            : ctx.getString(
                                    R.string.pm_bien_ban_khoan_tre,
                                    thietBi,
                                    loai,
                                    String.valueOf(soNgayTre),
                                    tien);
            SpannableString dong = new SpannableString(noiDung);
            dong.setSpan(
                    new BulletSpan(ctx.getResources().getDimensionPixelSize(R.dimen.ds_space_2)),
                    0,
                    dong.length(),
                    Spanned.SPAN_INCLUSIVE_EXCLUSIVE);
            MaterialTextView tv = new MaterialTextView(ctx);
            tv.setTextAppearance(R.style.TextAppearance_Ds_Caption);
            tv.setText(dong);
            return tv;
        }

        @NonNull
        private static String chuHoacGach(@Nullable String chu) {
            return ChiTietLoaiTrinhBay.coChu(chu) ? chu : HangSo.GIA_TRI_THIEU;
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
