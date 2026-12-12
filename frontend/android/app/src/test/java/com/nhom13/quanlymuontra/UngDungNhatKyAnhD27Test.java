package com.nhom13.quanlymuontra;

import static org.junit.Assert.assertTrue;

import org.junit.Test;

/**
 * D27-L (FA 5.7, FC 9.4): Glide mặc định ghi {@code Log.w("Glide", "Load failed for [<URL>]")}
 * khi tải ảnh lỗi, mà URL ảnh tình trạng là URL ký có {@code token}. Đọc mã nguồn trên JVM; việc
 * không còn dòng nhật ký được kiểm trên thiết bị (biên bản D27-L, ca L01).
 */
public class UngDungNhatKyAnhD27Test {

    private static final String UNG_DUNG = "src/main/java/com/nhom13/quanlymuontra/UngDung.java";

    @Test
    public void FA57_UngDungDatNhatKyGlideMucErrorTruocKhiTaoAppContainer() {
        String ma = TaiNguyen.docChu(UNG_DUNG);

        int viTriGlide = ma.indexOf("Glide.init(this, new GlideBuilder().setLogLevel(Log.ERROR));");
        int viTriContainer = ma.indexOf("AppContainer.taoChoUngDung(this)");

        assertTrue(viTriGlide >= 0);
        assertTrue(viTriContainer > viTriGlide);
    }
}
