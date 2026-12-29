package com.nhom13.quanlymuontra.data.ngonngu;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertTrue;

import org.junit.Test;

public class BoPhanTichTuyChonNgonNguTest {

    @Test
    public void docTuyChon_PhanBietNullVoiThieuTruongVaGiaTriSai() {
        BoPhanTichTuyChonNgonNgu.KetQuaDoc nullValue =
                BoPhanTichTuyChonNgonNgu.docTuyChon("{\"ngonNgu\":null}");
        assertTrue(nullValue.hopLe);
        assertNull(nullValue.ngonNgu);

        BoPhanTichTuyChonNgonNgu.KetQuaDoc en =
                BoPhanTichTuyChonNgonNgu.docTuyChon("{\"ngonNgu\":\"en\"}");
        assertTrue(en.hopLe);
        assertEquals(NgonNgu.EN, en.ngonNgu);

        BoPhanTichTuyChonNgonNgu.KetQuaDoc thieu = BoPhanTichTuyChonNgonNgu.docTuyChon("{}");
        assertFalse(thieu.hopLe);

        assertFalse(BoPhanTichTuyChonNgonNgu.docTuyChon("{\"ngonNgu\":\"en-US\"}").hopLe);
        assertFalse(BoPhanTichTuyChonNgonNgu.docTuyChon("{\"ngonNgu\":\" en \"}").hopLe);
        assertFalse(BoPhanTichTuyChonNgonNgu.docTuyChon("{\"ngonNgu\":1}").hopLe);
        assertFalse(BoPhanTichTuyChonNgonNgu.docTuyChon("not-json").hopLe);
    }

    @Test
    public void docDaLuu_TuChoiNullVaGiaTriSai() {
        assertEquals(NgonNgu.VI, BoPhanTichTuyChonNgonNgu.docDaLuu("{\"ngonNgu\":\"vi\"}"));
        assertEquals(NgonNgu.EN, BoPhanTichTuyChonNgonNgu.docDaLuu("{\"ngonNgu\":\"en\"}"));
        assertNull(BoPhanTichTuyChonNgonNgu.docDaLuu("{\"ngonNgu\":null}"));
        assertNull(BoPhanTichTuyChonNgonNgu.docDaLuu("{}"));
        assertNull(BoPhanTichTuyChonNgonNgu.docDaLuu("{\"ngonNgu\":\"EN\"}"));
    }

    @Test
    public void docNgonNguThongBao_ThieuLaVi_SaiLaNull() {
        assertEquals(NgonNgu.VI, BoPhanTichTuyChonNgonNgu.docNgonNguThongBao(null));
        assertEquals(NgonNgu.VI, BoPhanTichTuyChonNgonNgu.docNgonNguThongBao("vi"));
        assertEquals(NgonNgu.EN, BoPhanTichTuyChonNgonNgu.docNgonNguThongBao("en"));
        assertNull(BoPhanTichTuyChonNgonNgu.docNgonNguThongBao("fr"));
    }
}
