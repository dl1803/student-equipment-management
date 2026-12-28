package com.nhom13.quanlymuontra.data.ngonngu;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;

/**
 * Nguồn sự thật duy nhất về ngôn ngữ công khai, bản xem hiện tại, tùy chọn đã lưu của tài khoản và
 * trạng thái đồng bộ. Mọi thao tác đọc/ghi kiểm tra thế hệ phiên, số thứ tự lựa chọn và mã lần đọc
 * để bỏ qua phản hồi đến muộn.
 */
public final class QuanLyNgonNgu {

    /** Bản chụp bất biến cho giao diện quan sát. */
    public static final class TrangThai {
        @NonNull public final NgonNgu ngonNguCongKhai;
        @NonNull public final NgonNgu dangXem;
        @Nullable public final NgonNgu daLuu;
        @NonNull public final TrangThaiDongBoNgonNgu trangThaiDongBo;
        @Nullable public final NgonNgu giaTriDaGuiChuaRo;
        @Nullable public final NgonNgu giaTriServerKhac;
        public final boolean coXungDotDoiChieu;
        public final long theHePhien;

        TrangThai(
                @NonNull NgonNgu ngonNguCongKhai,
                @NonNull NgonNgu dangXem,
                @Nullable NgonNgu daLuu,
                @NonNull TrangThaiDongBoNgonNgu trangThaiDongBo,
                @Nullable NgonNgu giaTriDaGuiChuaRo,
                @Nullable NgonNgu giaTriServerKhac,
                boolean coXungDotDoiChieu,
                long theHePhien) {
            this.ngonNguCongKhai = ngonNguCongKhai;
            this.dangXem = dangXem;
            this.daLuu = daLuu;
            this.trangThaiDongBo = trangThaiDongBo;
            this.giaTriDaGuiChuaRo = giaTriDaGuiChuaRo;
            this.giaTriServerKhac = giaTriServerKhac;
            this.coXungDotDoiChieu = coXungDotDoiChieu;
            this.theHePhien = theHePhien;
        }
    }

    /** Mã định danh của một lần đọc tùy chọn từ máy chủ. */
    public static final class YeuCauDoc {
        public final long theHePhien;
        public final long soThuTuLuaChon;
        public final long maLanDoc;

        YeuCauDoc(long theHePhien, long soThuTuLuaChon, long maLanDoc) {
            this.theHePhien = theHePhien;
            this.soThuTuLuaChon = soThuTuLuaChon;
            this.maLanDoc = maLanDoc;
        }
    }

    private final KhoNgonNgu khoNgonNgu;
    private final MutableLiveData<TrangThai> trangThaiLiveData = new MutableLiveData<>();

    private NgonNgu ngonNguCongKhai;
    private NgonNgu dangXem;
    @Nullable private NgonNgu daLuu;
    private TrangThaiDongBoNgonNgu trangThaiDongBo = TrangThaiDongBoNgonNgu.CHUA_DOC;
    private long theHePhien = 0;
    private long soThuTuLuaChon = 0;
    private long maLanDoc = 0;
    @Nullable private NgonNgu giaTriDangGui;
    @Nullable private NgonNgu giaTriDaGuiChuaRo;
    @Nullable private NgonNgu giaTriServerKhac;
    private boolean coXungDotDoiChieu = false;
    @Nullable private NgonNgu ngonNguTruocKhiMo;
    private boolean dangMoHopThoai = false;
    private boolean daPhatYeuCauDocBanDau = false;

    private volatile String headerSnapshot;

    public QuanLyNgonNgu(@NonNull KhoNgonNgu khoNgonNgu) {
        this.khoNgonNgu = khoNgonNgu;
        this.ngonNguCongKhai = khoNgonNgu.docCongKhai();
        this.dangXem = this.ngonNguCongKhai;
        this.headerSnapshot = this.dangXem.getMa();
        phatTrangThai();
    }

    @NonNull
    public LiveData<TrangThai> getTrangThai() {
        return trangThaiLiveData;
    }

    @NonNull
    public synchronized TrangThai getTrangThaiHienTai() {
        return taoBanChup();
    }

    @NonNull
    public String layHeader() {
        return headerSnapshot;
    }

    @NonNull
    public synchronized NgonNgu getDangXem() {
        return dangXem;
    }

    @NonNull
    public synchronized NgonNgu getNgonNguCongKhai() {
        return ngonNguCongKhai;
    }

    public synchronized long getTheHePhien() {
        return theHePhien;
    }

    public synchronized boolean isDangLuu() {
        return trangThaiDongBo == TrangThaiDongBoNgonNgu.DANG_LUU;
    }

    public synchronized boolean isDaPhatYeuCauDocBanDau() {
        return daPhatYeuCauDocBanDau;
    }

    /** Đổi lựa chọn ở màn hình công khai (chưa đăng nhập). Không gửi PUT. */
    public synchronized void chonCongKhai(@NonNull NgonNgu ngonNgu) {
        soThuTuLuaChon++;
        ngonNguCongKhai = ngonNgu;
        khoNgonNgu.luuCongKhai(ngonNgu);
        dangXem = ngonNgu;
        headerSnapshot = dangXem.getMa();
        phatTrangThai();
    }

    /** Bắt đầu phiên mới sau đăng nhập thành công. Không tự ghi từ thiết bị dùng chung. */
    public synchronized void batDauPhienMoi() {
        theHePhien++;
        resetTrangThaiTaiKhoan();
        phatTrangThai();
    }

    /**
     * Kết thúc phiên (đăng xuất / hết hạn): xóa trạng thái tài khoản, phục hồi lựa chọn công khai.
     */
    public synchronized void ketThucPhien() {
        theHePhien++;
        resetTrangThaiTaiKhoan();
        dangXem = ngonNguCongKhai;
        headerSnapshot = dangXem.getMa();
        ngonNguTruocKhiMo = null;
        dangMoHopThoai = false;
        phatTrangThai();
    }

    private void resetTrangThaiTaiKhoan() {
        daLuu = null;
        trangThaiDongBo = TrangThaiDongBoNgonNgu.CHUA_DOC;
        giaTriDangGui = null;
        giaTriDaGuiChuaRo = null;
        giaTriServerKhac = null;
        coXungDotDoiChieu = false;
        daPhatYeuCauDocBanDau = false;
        maLanDoc++;
    }

    /** Đánh dấu mở hộp thoại chọn ngôn ngữ khi đã đăng nhập, giữ lại ngôn ngữ trước đó để Hủy. */
    public synchronized void moHopThoai() {
        if (!dangMoHopThoai) {
            dangMoHopThoai = true;
            ngonNguTruocKhiMo = dangXem;
        }
    }

    @Nullable
    public synchronized NgonNgu getNgonNguTruocKhiMo() {
        return ngonNguTruocKhiMo;
    }

    /** Chọn xem trước trong hộp thoại khi đã đăng nhập; không gửi PUT. */
    public synchronized void xemTruoc(@NonNull NgonNgu ngonNgu) {
        if (trangThaiDongBo == TrangThaiDongBoNgonNgu.DANG_LUU) {
            return;
        }
        soThuTuLuaChon++;
        dangXem = ngonNgu;
        headerSnapshot = dangXem.getMa();
        if (trangThaiDongBo == TrangThaiDongBoNgonNgu.DA_DONG_BO
                && daLuu != null
                && daLuu != ngonNgu) {
            trangThaiDongBo = TrangThaiDongBoNgonNgu.TAM_THOI;
        }
        phatTrangThai();
    }

    /** Đóng hộp thoại bằng Hủy/Back: trở về ngôn ngữ trước khi mở nếu không đang gửi PUT. */
    @NonNull
    public synchronized NgonNgu huyXemTruoc() {
        NgonNgu dich = ngonNguTruocKhiMo != null ? ngonNguTruocKhiMo : dangXem;
        dangMoHopThoai = false;
        ngonNguTruocKhiMo = null;
        if (trangThaiDongBo != TrangThaiDongBoNgonNgu.DANG_LUU) {
            boolean thayDoi = dangXem != dich;
            dangXem = dich;
            headerSnapshot = dangXem.getMa();
            if (daLuu != null
                    && daLuu == dich
                    && trangThaiDongBo == TrangThaiDongBoNgonNgu.TAM_THOI) {
                trangThaiDongBo = TrangThaiDongBoNgonNgu.DA_DONG_BO;
                phatTrangThai();
            } else if (thayDoi) {
                phatTrangThai();
            }
        }
        return dich;
    }

    /**
     * Đồng bộ khi người dùng đổi ngôn ngữ ứng dụng từ Cài đặt hệ thống (Android 13+). Không tự gửi
     * PUT.
     */
    public synchronized void dongBoTuHeThong(
            @NonNull NgonNgu ngonNguHeThong, boolean daDangNhap) {
        if (ngonNguHeThong == dangXem) {
            return;
        }
        if (daDangNhap) {
            xemTruoc(ngonNguHeThong);
        } else {
            chonCongKhai(ngonNguHeThong);
        }
    }

    /** Đóng hộp thoại sau khi đã gửi PUT (không hoàn tác yêu cầu đã gửi). */
    public synchronized void dongHopThoai() {
        dangMoHopThoai = false;
        ngonNguTruocKhiMo = null;
    }

    /** Tạo mã cho một lần GET tùy chọn ban đầu khi thiết lập hoặc khôi phục phiên. */
    public synchronized YeuCauDoc batDauDocBanDau() {
        daPhatYeuCauDocBanDau = true;
        maLanDoc++;
        if (trangThaiDongBo == TrangThaiDongBoNgonNgu.CHUA_DOC) {
            trangThaiDongBo = TrangThaiDongBoNgonNgu.DANG_DOC;
            phatTrangThai();
        }
        return new YeuCauDoc(theHePhien, soThuTuLuaChon, maLanDoc);
    }

    /** Tạo mã cho một lần GET đối chiếu / tải lại thủ công. */
    public synchronized YeuCauDoc batDauDocThuCong() {
        maLanDoc++;
        return new YeuCauDoc(theHePhien, soThuTuLuaChon, maLanDoc);
    }

    /**
     * Xử lý kết quả GET ban đầu: chỉ áp dụng khi thế hệ phiên, số thứ tự lựa chọn và mã lần đọc còn
     * khớp. Giá trị tài khoản đã lưu thắng lựa chọn công khai; {@code null} giữ nguyên ngôn ngữ
     * công khai.
     *
     * @return ngôn ngữ mới nếu cần áp dụng lên giao diện, hoặc {@code null} nếu không đổi
     */
    @Nullable
    public synchronized NgonNgu ghiNhanDocBanDau(
            @NonNull YeuCauDoc yeuCau, @Nullable NgonNgu giaTriServer) {
        if (yeuCau.theHePhien != theHePhien
                || yeuCau.soThuTuLuaChon != soThuTuLuaChon
                || yeuCau.maLanDoc != maLanDoc) {
            return null;
        }
        daLuu = giaTriServer;
        coXungDotDoiChieu = false;
        giaTriServerKhac = null;
        if (giaTriServer != null) {
            trangThaiDongBo = TrangThaiDongBoNgonNgu.DA_DONG_BO;
            if (dangXem != giaTriServer) {
                dangXem = giaTriServer;
                headerSnapshot = dangXem.getMa();
                phatTrangThai();
                return giaTriServer;
            }
            phatTrangThai();
            return null;
        }
        trangThaiDongBo = TrangThaiDongBoNgonNgu.CHUA_DAT;
        phatTrangThai();
        return null;
    }

    public synchronized void ghiNhanDocBanDauLoi(@NonNull YeuCauDoc yeuCau, boolean khongHoTro) {
        if (yeuCau.theHePhien != theHePhien
                || yeuCau.soThuTuLuaChon != soThuTuLuaChon
                || yeuCau.maLanDoc != maLanDoc) {
            return;
        }
        trangThaiDongBo =
                khongHoTro ? TrangThaiDongBoNgonNgu.KHONG_HO_TRO : TrangThaiDongBoNgonNgu.TAM_THOI;
        phatTrangThai();
    }

    /**
     * Xử lý kết quả GET đối chiếu sau khi PUT chưa rõ kết quả. So sánh với giá trị đã gửi (không
     * phải locale màn hình vừa đổi).
     */
    public synchronized boolean ghiNhanDocDoiChieu(
            @NonNull YeuCauDoc yeuCau, @Nullable NgonNgu giaTriServer) {
        if (yeuCau.theHePhien != theHePhien || yeuCau.maLanDoc != maLanDoc) {
            return false;
        }
        daLuu = giaTriServer;
        if (giaTriDaGuiChuaRo != null && giaTriDaGuiChuaRo == giaTriServer) {
            giaTriDaGuiChuaRo = null;
            giaTriServerKhac = null;
            coXungDotDoiChieu = false;
            trangThaiDongBo = TrangThaiDongBoNgonNgu.DA_DONG_BO;
            phatTrangThai();
            return true;
        }
        giaTriServerKhac = giaTriServer;
        coXungDotDoiChieu = true;
        trangThaiDongBo =
                giaTriServer == null
                        ? TrangThaiDongBoNgonNgu.CHUA_DAT
                        : TrangThaiDongBoNgonNgu.TAM_THOI;
        phatTrangThai();
        return true;
    }

    /** Người dùng chọn áp dụng giá trị máy chủ sau khi đối chiếu phát hiện khác biệt. */
    @NonNull
    public synchronized NgonNgu dungBanDaLuu() {
        NgonNgu dich = giaTriServerKhac != null ? giaTriServerKhac : ngonNguCongKhai;
        dangXem = dich;
        headerSnapshot = dangXem.getMa();
        daLuu = giaTriServerKhac;
        giaTriDaGuiChuaRo = null;
        coXungDotDoiChieu = false;
        trangThaiDongBo =
                giaTriServerKhac != null
                        ? TrangThaiDongBoNgonNgu.DA_DONG_BO
                        : TrangThaiDongBoNgonNgu.CHUA_DAT;
        giaTriServerKhac = null;
        phatTrangThai();
        return dich;
    }

    /** Bắt đầu một PUT duy nhất. Trả {@code false} nếu đang có PUT khác hoặc không hỗ trợ. */
    public synchronized boolean batDauLuu(@NonNull NgonNgu ngonNgu) {
        if (trangThaiDongBo == TrangThaiDongBoNgonNgu.DANG_LUU
                || trangThaiDongBo == TrangThaiDongBoNgonNgu.KHONG_HO_TRO
                || trangThaiDongBo == TrangThaiDongBoNgonNgu.CHUA_RO) {
            return false;
        }
        soThuTuLuaChon++;
        maLanDoc++;
        giaTriDangGui = ngonNgu;
        trangThaiDongBo = TrangThaiDongBoNgonNgu.DANG_LUU;
        coXungDotDoiChieu = false;
        giaTriServerKhac = null;
        phatTrangThai();
        return true;
    }

    public synchronized void luuThanhCong(long theHe, @NonNull NgonNgu giaTriDaLuu) {
        if (theHe != theHePhien) {
            return;
        }
        giaTriDangGui = null;
        giaTriDaGuiChuaRo = null;
        giaTriServerKhac = null;
        coXungDotDoiChieu = false;
        daLuu = giaTriDaLuu;
        dangXem = giaTriDaLuu;
        headerSnapshot = dangXem.getMa();
        ngonNguTruocKhiMo = giaTriDaLuu;
        trangThaiDongBo = TrangThaiDongBoNgonNgu.DA_DONG_BO;
        phatTrangThai();
    }

    public synchronized void luuKhongHoTro(long theHe) {
        if (theHe != theHePhien) {
            return;
        }
        giaTriDangGui = null;
        trangThaiDongBo = TrangThaiDongBoNgonNgu.KHONG_HO_TRO;
        phatTrangThai();
    }

    public synchronized void luuThatBaiRoRang(long theHe) {
        if (theHe != theHePhien) {
            return;
        }
        giaTriDangGui = null;
        trangThaiDongBo = TrangThaiDongBoNgonNgu.TAM_THOI;
        phatTrangThai();
    }

    public synchronized void luuChuaRo(long theHe, @NonNull NgonNgu giaTriDaGui) {
        if (theHe != theHePhien) {
            return;
        }
        giaTriDangGui = null;
        giaTriDaGuiChuaRo = giaTriDaGui;
        trangThaiDongBo = TrangThaiDongBoNgonNgu.CHUA_RO;
        phatTrangThai();
    }

    private TrangThai taoBanChup() {
        return new TrangThai(
                ngonNguCongKhai,
                dangXem,
                daLuu,
                trangThaiDongBo,
                giaTriDaGuiChuaRo,
                giaTriServerKhac,
                coXungDotDoiChieu,
                theHePhien);
    }

    private void phatTrangThai() {
        trangThaiLiveData.postValue(taoBanChup());
    }
}
