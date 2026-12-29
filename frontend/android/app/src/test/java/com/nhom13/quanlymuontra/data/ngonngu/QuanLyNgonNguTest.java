package com.nhom13.quanlymuontra.data.ngonngu;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import com.nhom13.quanlymuontra.HoTroLiveData;
import org.junit.After;
import org.junit.Before;
import org.junit.Test;

public class QuanLyNgonNguTest {

    private static final class KhoGia implements KhoNgonNgu {
        NgonNgu daLuu;

        KhoGia(NgonNgu banDau) {
            this.daLuu = banDau;
        }

        @Override
        public NgonNgu docCongKhai() {
            return daLuu == null ? NgonNgu.VI : daLuu;
        }

        @Override
        public void luuCongKhai(NgonNgu ngonNgu) {
            this.daLuu = ngonNgu;
        }
    }

    private KhoGia kho;
    private QuanLyNgonNgu quanLy;

    @Before
    public void chuanBi() {
        HoTroLiveData.batDau();
        kho = new KhoGia(NgonNgu.VI);
        quanLy = new QuanLyNgonNgu(kho);
    }

    @After
    public void don() {
        HoTroLiveData.ketThuc();
    }

    @Test
    public void macDinhTiengVietVaDoiCongKhaiKhongTaoTrangThaiDaLuu() {
        assertEquals(NgonNgu.VI, quanLy.getDangXem());
        assertEquals("vi", quanLy.layHeader());

        quanLy.chonCongKhai(NgonNgu.EN);

        assertEquals(NgonNgu.EN, quanLy.getNgonNguCongKhai());
        assertEquals(NgonNgu.EN, quanLy.getDangXem());
        assertEquals("en", quanLy.layHeader());
        assertEquals(NgonNgu.EN, kho.daLuu);
        assertNull(quanLy.getTrangThaiHienTai().daLuu);
    }

    @Test
    public void docBanDau_NullGiuNguyenCongKhai_GiaTriTaiKhoanThangCongKhai() {
        quanLy.chonCongKhai(NgonNgu.EN);
        quanLy.batDauPhienMoi();

        QuanLyNgonNgu.YeuCauDoc yeuCau1 = quanLy.batDauDocBanDau();
        assertNull(quanLy.ghiNhanDocBanDau(yeuCau1, null));
        assertEquals(NgonNgu.EN, quanLy.getDangXem());
        assertEquals(TrangThaiDongBoNgonNgu.CHUA_DAT, quanLy.getTrangThaiHienTai().trangThaiDongBo);

        quanLy.batDauPhienMoi();
        QuanLyNgonNgu.YeuCauDoc yeuCau2 = quanLy.batDauDocBanDau();
        assertEquals(NgonNgu.VI, quanLy.ghiNhanDocBanDau(yeuCau2, NgonNgu.VI));
        assertEquals(NgonNgu.VI, quanLy.getDangXem());
        assertEquals(
                TrangThaiDongBoNgonNgu.DA_DONG_BO, quanLy.getTrangThaiHienTai().trangThaiDongBo);
    }

    @Test
    public void docBanDauDenTre_SauKhiChonHoacDangXuat_BiBoQua() {
        quanLy.batDauPhienMoi();
        QuanLyNgonNgu.YeuCauDoc docCu = quanLy.batDauDocBanDau();

        quanLy.moHopThoai();
        quanLy.xemTruoc(NgonNgu.EN);

        assertNull(quanLy.ghiNhanDocBanDau(docCu, NgonNgu.VI));
        assertEquals(NgonNgu.EN, quanLy.getDangXem());

        quanLy.ketThucPhien();
        assertEquals(NgonNgu.VI, quanLy.getDangXem());
        assertNull(quanLy.ghiNhanDocBanDau(docCu, NgonNgu.EN));
        assertEquals(NgonNgu.VI, quanLy.getDangXem());
    }

    @Test
    public void xemTruocRoiHuy_QuayLaiTruocKhiMo_VaKhongChoPutTrung() {
        quanLy.batDauPhienMoi();
        quanLy.moHopThoai();
        quanLy.xemTruoc(NgonNgu.EN);
        assertEquals(NgonNgu.EN, quanLy.getDangXem());

        NgonNgu phucHoi = quanLy.huyXemTruoc();
        assertEquals(NgonNgu.VI, phucHoi);
        assertEquals(NgonNgu.VI, quanLy.getDangXem());

        assertTrue(quanLy.batDauLuu(NgonNgu.EN));
        assertFalse(quanLy.batDauLuu(NgonNgu.VI));
        quanLy.luuThanhCong(quanLy.getTheHePhien(), NgonNgu.EN);
        assertEquals(NgonNgu.EN, quanLy.getDangXem());
        assertEquals(
                TrangThaiDongBoNgonNgu.DA_DONG_BO, quanLy.getTrangThaiHienTai().trangThaiDongBo);
    }

    @Test
    public void putChuaRo_DoiChieuTrungXacNhan_KhacThiBaoXungDot() {
        quanLy.batDauPhienMoi();
        long theHe = quanLy.getTheHePhien();
        assertTrue(quanLy.batDauLuu(NgonNgu.EN));
        quanLy.luuChuaRo(theHe, NgonNgu.EN);
        assertEquals(TrangThaiDongBoNgonNgu.CHUA_RO, quanLy.getTrangThaiHienTai().trangThaiDongBo);
        assertFalse(quanLy.batDauLuu(NgonNgu.VI));

        QuanLyNgonNgu.YeuCauDoc doiChieu1 = quanLy.batDauDocThuCong();
        assertTrue(quanLy.ghiNhanDocDoiChieu(doiChieu1, NgonNgu.EN));
        assertEquals(
                TrangThaiDongBoNgonNgu.DA_DONG_BO, quanLy.getTrangThaiHienTai().trangThaiDongBo);
        assertFalse(quanLy.getTrangThaiHienTai().coXungDotDoiChieu);

        assertTrue(quanLy.batDauLuu(NgonNgu.EN));
        quanLy.luuChuaRo(theHe, NgonNgu.EN);
        QuanLyNgonNgu.YeuCauDoc doiChieu2 = quanLy.batDauDocThuCong();
        assertTrue(quanLy.ghiNhanDocDoiChieu(doiChieu2, NgonNgu.VI));
        assertTrue(quanLy.getTrangThaiHienTai().coXungDotDoiChieu);
        assertEquals(NgonNgu.VI, quanLy.getTrangThaiHienTai().giaTriServerKhac);

        assertEquals(NgonNgu.VI, quanLy.dungBanDaLuu());
        assertEquals(NgonNgu.VI, quanLy.getDangXem());
        assertEquals(
                TrangThaiDongBoNgonNgu.DA_DONG_BO, quanLy.getTrangThaiHienTai().trangThaiDongBo);
    }

    @Test
    public void dangXuat_KhoiPhucLuaChonCongKhaiVaBoKetQuaPhienCu() {
        quanLy.chonCongKhai(NgonNgu.VI);
        quanLy.batDauPhienMoi();
        long theHeCu = quanLy.getTheHePhien();
        assertTrue(quanLy.batDauLuu(NgonNgu.EN));

        quanLy.ketThucPhien();
        assertEquals(NgonNgu.VI, quanLy.getDangXem());

        quanLy.luuThanhCong(theHeCu, NgonNgu.EN);
        assertEquals(NgonNgu.VI, quanLy.getDangXem());
        assertNull(quanLy.getTrangThaiHienTai().daLuu);
    }

    @Test
    public void moHopThoaiRoiHuyNgay_KhongBoKetQuaDocBanDau() {
        quanLy.chonCongKhai(NgonNgu.VI);
        quanLy.batDauPhienMoi();
        QuanLyNgonNgu.YeuCauDoc yeuCau = quanLy.batDauDocBanDau();

        quanLy.moHopThoai();
        quanLy.huyXemTruoc();

        assertEquals(NgonNgu.EN, quanLy.ghiNhanDocBanDau(yeuCau, NgonNgu.EN));
        assertEquals(NgonNgu.EN, quanLy.getDangXem());
    }

    @Test
    public void huyXemTruocKhiChuaRo_DongBoHeaderVaGiuTrangThaiChuaRo() {
        quanLy.batDauPhienMoi();
        long theHe = quanLy.getTheHePhien();
        assertTrue(quanLy.batDauLuu(NgonNgu.EN));
        quanLy.luuChuaRo(theHe, NgonNgu.EN);

        quanLy.moHopThoai();
        quanLy.xemTruoc(NgonNgu.EN);
        assertEquals("en", quanLy.layHeader());

        NgonNgu phucHoi = quanLy.huyXemTruoc();
        assertEquals(NgonNgu.VI, phucHoi);
        assertEquals(NgonNgu.VI, quanLy.getDangXem());
        assertEquals("vi", quanLy.layHeader());
        assertEquals(TrangThaiDongBoNgonNgu.CHUA_RO, quanLy.getTrangThaiHienTai().trangThaiDongBo);
    }

    @Test
    public void dongBoTuHeThong_CapNhatCongKhaiHoacXemTruocKhongTuLuu() {
        quanLy.dongBoTuHeThong(NgonNgu.EN, false);
        assertEquals(NgonNgu.EN, quanLy.getNgonNguCongKhai());
        assertEquals("en", quanLy.layHeader());
        assertNull(quanLy.getTrangThaiHienTai().daLuu);

        quanLy.batDauPhienMoi();
        long theHe = quanLy.getTheHePhien();
        assertTrue(quanLy.batDauLuu(NgonNgu.EN));
        quanLy.luuThanhCong(theHe, NgonNgu.EN);

        quanLy.dongBoTuHeThong(NgonNgu.VI, true);
        assertEquals(NgonNgu.VI, quanLy.getDangXem());
        assertEquals("vi", quanLy.layHeader());
        assertEquals(TrangThaiDongBoNgonNgu.TAM_THOI, quanLy.getTrangThaiHienTai().trangThaiDongBo);
        assertEquals(NgonNgu.EN, quanLy.getTrangThaiHienTai().daLuu);
    }
}
