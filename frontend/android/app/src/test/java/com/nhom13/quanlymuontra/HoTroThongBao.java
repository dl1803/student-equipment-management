package com.nhom13.quanlymuontra;

import com.nhom13.quanlymuontra.generated.JSON;
import com.nhom13.quanlymuontra.generated.model.ThongBao;
import com.nhom13.quanlymuontra.generated.model.ThongBaoPage;
import retrofit2.Response;

/**
 * Dụng cụ kiểm thử cho thông báo (D16-L): dựng {@link ThongBao} và {@link ThongBaoPage} từ JSON
 * theo đúng hợp đồng (đủ trường bắt buộc), không phụ thuộc hàm tạo hay setter của mã sinh. Dữ liệu
 * là ví dụ.
 */
public final class HoTroThongBao {

    private HoTroThongBao() {}

    private static String thongBaoJson(int so, String loai) {
        return "{\"maThongBao\":\""
                + String.format("00000000-0000-0000-0000-%012d", so)
                + "\","
                + "\"loaiThongBao\":\""
                + loai
                + "\",\"noiDung\":\"Nội dung thử "
                + so
                + "\","
                + "\"thoiDiemGui\":\"2026-11-28T09:00:00Z\",\"doiTuongLoai\":null,\"doiTuongId\":null}";
    }

    /** Một thông báo; {@code loai} là mã API hoặc mã lạ. */
    public static ThongBao thongBao(String loai) {
        return new JSON().getGson().fromJson(thongBaoJson(1, loai), ThongBao.class);
    }

    /**
     * Trang có {@code soDong} thông báo NHAC_HAN_TRA; mã duy nhất theo {@code trang}: {@code
     * ...-00000000x00y}.
     */
    public static Response<ThongBaoPage> trang(int tongSo, int trang, int soDong) {
        StringBuilder sb = new StringBuilder();
        sb.append("{\"tongSo\":").append(tongSo).append(",\"trang\":").append(trang);
        sb.append(",\"kichThuoc\":20,\"danhSach\":[");
        for (int i = 0; i < soDong; i++) {
            if (i > 0) {
                sb.append(',');
            }
            sb.append(thongBaoJson(trang * 1000 + i, "NHAC_HAN_TRA"));
        }
        sb.append("]}");
        return Response.success(new JSON().getGson().fromJson(sb.toString(), ThongBaoPage.class));
    }
}
