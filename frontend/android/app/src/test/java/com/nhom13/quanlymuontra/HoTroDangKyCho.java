package com.nhom13.quanlymuontra;

import com.nhom13.quanlymuontra.generated.JSON;
import com.nhom13.quanlymuontra.generated.model.DangKyCho;
import com.nhom13.quanlymuontra.generated.model.DangKyChoPage;
import retrofit2.Response;

/**
 * Dụng cụ kiểm thử cho đăng ký chờ (D13-L): dựng {@link DangKyCho} và trang danh sách từ JSON theo
 * đúng hợp đồng, không phụ thuộc hàm tạo hay setter của mã sinh. Dữ liệu là ví dụ, không phải giá
 * trị nghiệp vụ.
 */
public final class HoTroDangKyCho {

    public static final String MA = "DK-261130-000001";
    public static final String MA_PHONG = "00000000-0000-0000-0000-000000001500";
    public static final String MA_LOAI = "00000000-0000-0000-0000-000000000001";

    private HoTroDangKyCho() {}

    private static String chuoiJson(String giaTri) {
        return giaTri == null ? "null" : "\"" + giaTri + "\"";
    }

    /**
     * JSON một đăng ký chờ với trạng thái, số thứ tự và hạn giữ chỗ cho trước (hạn ISO-8601 UTC
     * hoặc {@code null}).
     */
    public static String json(String ma, String trangThai, Integer soThuTu, String hanGiuCho) {
        return "{\"maDangKy\":\""
                + ma
                + "\",\"maPhong\":\""
                + MA_PHONG
                + "\",\"tenPhong\":\"Phòng 1000\","
                + "\"maLoai\":\""
                + MA_LOAI
                + "\",\"tenLoai\":\"Loại 1\","
                + "\"thoiDiemDangKy\":\"2026-11-30T01:00:00Z\","
                + "\"soThuTuCho\":"
                + (soThuTu == null ? "null" : String.valueOf(soThuTu))
                + ","
                + "\"trangThai\":\""
                + trangThai
                + "\",\"hanGiuCho\":"
                + chuoiJson(hanGiuCho)
                + "}";
    }

    public static DangKyCho dong(String ma, String trangThai, Integer soThuTu, String hanGiuCho) {
        return new JSON()
                .getGson()
                .fromJson(json(ma, trangThai, soThuTu, hanGiuCho), DangKyCho.class);
    }

    /** Phản hồi 2xx của một đăng ký chờ mã {@link #MA}. */
    public static Response<DangKyCho> phanHoi(String trangThai, Integer soThuTu, String hanGiuCho) {
        return Response.success(dong(MA, trangThai, soThuTu, hanGiuCho));
    }

    /**
     * Trang có {@code soDong} đăng ký Đang chờ; mã duy nhất theo {@code trang}: {@code
     * DK-261130-00x00y}.
     */
    public static Response<DangKyChoPage> trang(int tongSo, int trang, int soDong) {
        StringBuilder sb = new StringBuilder();
        sb.append("{\"tongSo\":").append(tongSo).append(",\"trang\":").append(trang);
        sb.append(",\"kichThuoc\":20,\"danhSach\":[");
        for (int i = 0; i < soDong; i++) {
            if (i > 0) {
                sb.append(',');
            }
            sb.append(
                    json(
                            String.format("DK-261130-%06d", trang * 1000 + i),
                            "DANG_CHO",
                            i + 1,
                            null));
        }
        sb.append("]}");
        return Response.success(new JSON().getGson().fromJson(sb.toString(), DangKyChoPage.class));
    }

    /** Trang chứa đúng các đăng ký cho trước. */
    public static Response<DangKyChoPage> trangCo(int tongSo, int trang, DangKyCho... dong) {
        StringBuilder sb = new StringBuilder();
        sb.append("{\"tongSo\":").append(tongSo).append(",\"trang\":").append(trang);
        sb.append(",\"kichThuoc\":20,\"danhSach\":[");
        JSON json = new JSON();
        for (int i = 0; i < dong.length; i++) {
            if (i > 0) {
                sb.append(',');
            }
            sb.append(json.getGson().toJson(dong[i]));
        }
        sb.append("]}");
        return Response.success(json.getGson().fromJson(sb.toString(), DangKyChoPage.class));
    }
}
