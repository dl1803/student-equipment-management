package com.nhom13.quanlymuontra.ui.dangkycho;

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
import com.nhom13.quanlymuontra.common.format.FormatDemNguoc;
import com.nhom13.quanlymuontra.common.format.FormatThoiGian;
import com.nhom13.quanlymuontra.common.nhan.HoTrangThai;
import com.nhom13.quanlymuontra.databinding.ItemDangKyChoBinding;
import com.nhom13.quanlymuontra.databinding.ItemTaiThemBinding;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import com.nhom13.quanlymuontra.ui.dangkycho.DangKyChoTrinhBay.Khoi;
import com.nhom13.quanlymuontra.ui.tracuu.TraCuuThietBiViewModel.TrangThaiTaiThem;
import java.time.Instant;
import java.time.OffsetDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.function.Consumer;

/**
 * Danh sách của SCR-SV-08 (FC 6.6: {@code ListAdapter} và {@code DiffUtil}): một mục đầu (view dựng
 * sẵn của Fragment), các dòng đăng ký chờ theo đúng thứ tự máy chủ trả (không sắp xếp lại, FA 3.10)
 * và một dòng cuối khi đang tải thêm hoặc lỗi tải thêm. Dòng nhận diện theo mã đăng ký.
 *
 * <p>Bộ đếm ngược của các dòng Đã thông báo được Fragment cập nhật mỗi nhịp bằng {@link
 * DongViewHolder#capNhatDemNguoc}; adapter không tự chạy bộ hẹn giờ.
 */
public final class DanhSachDangKyChoAdapter
        extends ListAdapter<DanhSachDangKyChoAdapter.Muc, RecyclerView.ViewHolder> {

    private static final int LOAI_DAU = 0;
    private static final int LOAI_DONG = 1;
    private static final int LOAI_CHAN = 2;

    /** Một mục của danh sách: đầu, dòng đăng ký chờ hoặc dòng cuối. */
    static final class Muc {
        final int loai;
        @Nullable final DangKyCho dong;
        @Nullable final TrangThaiTaiThem chan;

        private Muc(int loai, @Nullable DangKyCho dong, @Nullable TrangThaiTaiThem chan) {
            this.loai = loai;
            this.dong = dong;
            this.chan = chan;
        }

        static Muc dau() {
            return new Muc(LOAI_DAU, null, null);
        }

        static Muc dong(@NonNull DangKyCho dong) {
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
                                Objects.requireNonNull(a.dong).getMaDangKy(),
                                Objects.requireNonNull(b.dong).getMaDangKy());
                    }
                    return true;
                }

                @Override
                public boolean areContentsTheSame(@NonNull Muc a, @NonNull Muc b) {
                    if (a.loai == LOAI_DONG) {
                        DangKyCho x = Objects.requireNonNull(a.dong);
                        DangKyCho y = Objects.requireNonNull(b.dong);
                        return Objects.equals(x.getTenLoai(), y.getTenLoai())
                                && Objects.equals(x.getTenPhong(), y.getTenPhong())
                                && Objects.equals(x.getTrangThai(), y.getTrangThai())
                                && Objects.equals(x.getSoThuTuCho(), y.getSoThuTuCho())
                                && Objects.equals(x.getThoiDiemDangKy(), y.getThoiDiemDangKy())
                                && Objects.equals(x.getHanGiuCho(), y.getHanGiuCho());
                    }
                    if (a.loai == LOAI_CHAN) {
                        return Objects.equals(a.chan, b.chan);
                    }
                    return true;
                }
            };

    private final View dau;
    private final Runnable thuLaiTaiThem;
    private final Consumer<DangKyCho> khiChonRoi;
    private final Runnable khiXemLichSu;
    private final Runnable khiXemViPham;
    private boolean dangCapNhatSauVeKhong = false;

    /**
     * @param dau view đầu danh sách, dựng sẵn bởi Fragment
     * @param thuLaiTaiThem xử lý nút Thử lại ở dòng cuối khi lỗi tải thêm
     * @param khiChonRoi xử lý khi bấm Rời danh sách / Từ chối nhận của một dòng
     * @param khiXemLichSu xử lý khi bấm "Xem lịch sử mượn/trả" của dòng Đã nhận: mở SCR-SV-09
     *     (D14-L)
     * @param khiXemViPham xử lý khi bấm "Xem vi phạm" của dòng Hết hạn: mở SCR-SV-12 (D15-L)
     */
    public DanhSachDangKyChoAdapter(
            @NonNull View dau,
            @NonNull Runnable thuLaiTaiThem,
            @NonNull Consumer<DangKyCho> khiChonRoi,
            @NonNull Runnable khiXemLichSu,
            @NonNull Runnable khiXemViPham) {
        super(KHAC_BIET);
        this.dau = dau;
        this.thuLaiTaiThem = thuLaiTaiThem;
        this.khiChonRoi = khiChonRoi;
        this.khiXemLichSu = khiXemLichSu;
        this.khiXemViPham = khiXemViPham;
    }

    /**
     * Đặt dữ liệu: đầu, rồi các dòng, rồi dòng cuối nếu {@code chan} khác {@link
     * TrangThaiTaiThem#KHONG}.
     */
    public void capNhat(@Nullable List<DangKyCho> dong, @NonNull TrangThaiTaiThem chan) {
        List<Muc> cacMuc = new ArrayList<>();
        cacMuc.add(Muc.dau());
        if (dong != null) {
            for (DangKyCho d : dong) {
                cacMuc.add(Muc.dong(d));
            }
        }
        if (chan != TrangThaiTaiThem.KHONG) {
            cacMuc.add(Muc.chan(chan));
        }
        submitList(cacMuc);
    }

    /**
     * Cờ "đang cập nhật" cho các dòng được gắn sau này; các dòng đang hiện do Fragment cập nhật mỗi
     * nhịp.
     */
    public void datDangCapNhatSauVeKhong(boolean dang) {
        dangCapNhatSauVeKhong = dang;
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
                    ItemDangKyChoBinding.inflate(inflater, cha, false),
                    khiChonRoi,
                    khiXemLichSu,
                    khiXemViPham);
        }
        return new ChanViewHolder(ItemTaiThemBinding.inflate(inflater, cha, false), thuLaiTaiThem);
    }

    @Override
    public void onBindViewHolder(@NonNull RecyclerView.ViewHolder vh, int viTri) {
        Muc muc = getItem(viTri);
        if (vh instanceof DongViewHolder) {
            ((DongViewHolder) vh)
                    .gan(Objects.requireNonNull(muc.dong), Instant.now(), dangCapNhatSauVeKhong);
        } else if (vh instanceof ChanViewHolder) {
            ((ChanViewHolder) vh).gan(Objects.requireNonNull(muc.chan));
        }
    }

    /** Dòng đăng ký chờ (CMP-16 và, khi Đã thông báo, CMP-21). */
    static final class DongViewHolder extends RecyclerView.ViewHolder {
        private final ItemDangKyChoBinding binding;
        private final Consumer<DangKyCho> khiChonRoi;
        private final Runnable khiXemLichSu;
        private final Runnable khiXemViPham;
        @Nullable private OffsetDateTime hanDemNguoc;

        DongViewHolder(
                @NonNull ItemDangKyChoBinding binding,
                @NonNull Consumer<DangKyCho> khiChonRoi,
                @NonNull Runnable khiXemLichSu,
                @NonNull Runnable khiXemViPham) {
            super(binding.getRoot());
            this.binding = binding;
            this.khiChonRoi = khiChonRoi;
            this.khiXemLichSu = khiXemLichSu;
            this.khiXemViPham = khiXemViPham;
        }

        void gan(@NonNull DangKyCho dangKy, @NonNull Instant bayGio, boolean dangCapNhat) {
            Context ctx = binding.getRoot().getContext();
            String loai = dangKy.getTenLoai() == null ? HangSo.GIA_TRI_THIEU : dangKy.getTenLoai();
            String phong =
                    dangKy.getTenPhong() == null ? HangSo.GIA_TRI_THIEU : dangKy.getTenPhong();
            binding.tvLoaiPhong.setText(ctx.getString(R.string.tra_cuu_ghep_hai, loai, phong));
            binding.sbTrangThai.setTrangThai(HoTrangThai.DANG_KY_CHO, dangKy.getTrangThai());
            binding.tvThoiDiemDangKy.setText(
                    ctx.getString(
                            R.string.dang_ky_cho_thoi_diem_dang_ky,
                            FormatThoiGian.ngayGio(
                                    dangKy.getThoiDiemDangKy(),
                                    ctx.getResources().getConfiguration().getLocales().get(0))));

            Khoi khoi = DangKyChoTrinhBay.khoi(dangKy);
            boolean dangCho = khoi == Khoi.DANG_CHO;
            boolean daThongBao = khoi == Khoi.DA_THONG_BAO;

            // Đang chờ: số thứ tự do máy chủ tính, client chỉ hiển thị (BR-33).
            binding.tvSoThuTu.setVisibility(dangCho ? View.VISIBLE : View.GONE);
            if (dangCho) {
                Integer so = dangKy.getSoThuTuCho();
                binding.tvSoThuTu.setText(
                        ctx.getString(
                                R.string.dang_ky_cho_so_thu_tu,
                                so == null ? HangSo.GIA_TRI_THIEU : String.valueOf(so)));
            }

            // Đã thông báo: thiết bị sẵn sàng, hạn giữ chỗ và bộ đếm ngược.
            binding.tvSanSang.setVisibility(daThongBao ? View.VISIBLE : View.GONE);
            binding.tvNhacQuay.setVisibility(daThongBao ? View.VISIBLE : View.GONE);
            boolean coDem = DangKyChoTrinhBay.coDemNguoc(dangKy);
            hanDemNguoc = coDem ? dangKy.getHanGiuCho() : null;
            binding.cdvDemNguoc.setVisibility(coDem ? View.VISIBLE : View.GONE);
            if (coDem) {
                binding.cdvDemNguoc.datHan(hanDemNguoc);
                capNhatDemNguoc(bayGio, dangCapNhat);
            }

            // Ba trạng thái kết thúc: ghi chú một câu; Đã nhận nối SCR-SV-09, Hết hạn nối
            // SCR-SV-12, Đã hủy không có liên kết.
            int ghiChu = DangKyChoTrinhBay.ghiChu(khoi);
            binding.tvGhiChu.setVisibility(ghiChu == 0 ? View.GONE : View.VISIBLE);
            if (ghiChu != 0) {
                binding.tvGhiChu.setText(ghiChu);
            }
            int nhanLienKet = DangKyChoTrinhBay.nhanLienKet(khoi);
            binding.tlvLienKet.setVisibility(nhanLienKet == 0 ? View.GONE : View.VISIBLE);
            if (nhanLienKet != 0) {
                binding.tlvLienKet.setText(nhanLienKet);
                // Đã nhận nối SCR-SV-09 (D14-L); Hết hạn nối SCR-SV-12 (D15-L).
                final Runnable dich =
                        khoi == Khoi.DA_NHAN
                                ? khiXemLichSu
                                : khoi == Khoi.HET_HAN ? khiXemViPham : null;
                boolean noiDuoc = dich != null;
                // Gán listener trước vì setOnClickListener đặt clickable; enabled và clickable đặt
                // sau cùng.
                if (noiDuoc) {
                    binding.tlvLienKet.setOnClickListener(nut -> dich.run());
                } else {
                    binding.tlvLienKet.setOnClickListener(null);
                }
                binding.tlvLienKet.setEnabled(noiDuoc);
                binding.tlvLienKet.setClickable(noiDuoc);
            }

            // Hàng cuối chỉ có ở Đang chờ (số thứ tự và Rời danh sách) và Đã thông báo (Từ chối
            // nhận), theo demo.
            boolean coNut = DangKyChoTrinhBay.coNutHanhDong(khoi);
            binding.llHangCuoi.setVisibility(coNut ? View.VISIBLE : View.GONE);
            if (coNut) {
                binding.btnHanhDong.setText(DangKyChoTrinhBay.nhanHanhDong(khoi));
                binding.btnHanhDong.setOnClickListener(nut -> khiChonRoi.accept(dangKy));
            } else {
                binding.btnHanhDong.setOnClickListener(null);
            }
        }

        /** Cập nhật bộ đếm ngược của dòng; không làm gì nếu dòng không có bộ đếm. */
        void capNhatDemNguoc(@NonNull Instant bayGio, boolean dangCapNhat) {
            if (hanDemNguoc == null) {
                return;
            }
            binding.cdvDemNguoc.capNhat(
                    FormatDemNguoc.giayConLai(hanDemNguoc, bayGio), dangCapNhat);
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
