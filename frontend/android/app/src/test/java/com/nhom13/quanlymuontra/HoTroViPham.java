package com.nhom13.quanlymuontra;

import com.nhom13.quanlymuontra.generated.JSON;
import com.nhom13.quanlymuontra.generated.model.BienBanViPham;
import com.nhom13.quanlymuontra.generated.model.BienBanViPhamPage;
import com.nhom13.quanlymuontra.generated.model.ViPham;
import com.nhom13.quanlymuontra.generated.model.ViPhamPage;
import retrofit2.Response;

/**
 * Dụng cụ kiểm thử cho biên bản và vi phạm (D15-L): dựng {@link BienBanViPham}, {@link ViPham} và
 * các trang danh sách từ JSON theo đúng hợp đồng (đủ mọi trường bắt buộc), không phụ thuộc hàm tạo
 * hay setter của mã sinh. Dữ liệu là ví dụ, không phải giá trị nghiệp vụ.
 */
public final class HoTroViPham {

    public static final String MA_PHIEU = "PM-261128-000001";
    public static final String MA_THIET_BI = "LT-001";

    private HoTroViPham() {}

    private static String chuoi(String giaTri) {
        return giaTri == null ? "null" : "\"" + giaTri + "\"";
    }

    private static String bienBanJson(String ma, String trangThai) {
        boolean daNop = "DA_NOP".equals(trangThai);
        return "{\"maBienBan\":\""
                + ma
                + "\",\"maPhieuMuon\":\""
                + MA_PHIEU
                + "\",\"maSV\":\"23520001\","
                + "\"ngayLap\":\"2026-11-28T09:00:00Z\",\"tongTien\":240000,\"trangThai\":\""
                + trangThai
                + "\","
                + "\"thoiDiemNop\":"
                + chuoi(daNop ? "2026-11-29T03:00:00Z" : null)
                + ","
                + "\"dsChiTiet\":[{\"maThietBi\":\""
                + MA_THIET_BI
                + "\",\"loaiViPham\":\"TRA_TRE\","
                + "\"soNgayTre\":3,\"soTien\":60000},{\"maThietBi\":\""
                + MA_THIET_BI
                + "\","
                + "\"loaiViPham\":\"HU_HONG\",\"soTien\":180000}]}";
    }

    /**
     * Một biên bản có hai khoản (Trả trễ 3 ngày, Hư hỏng); {@code trangThai} là CHUA_NOP, DA_NOP,
     * DA_HUY hoặc mã lạ.
     */
    public static BienBanViPham bienBan(String ma, String trangThai) {
        return new JSON().getGson().fromJson(bienBanJson(ma, trangThai), BienBanViPham.class);
    }

    /**
     * Trang biên bản có {@code soDong} biên bản Chưa nộp; mã duy nhất theo {@code trang}: {@code
     * BB-261128-00x00y}.
     */
    public static Response<BienBanViPhamPage> trangBienBan(int tongSo, int trang, int soDong) {
        StringBuilder sb = new StringBuilder();
        sb.append("{\"tongSo\":").append(tongSo).append(",\"trang\":").append(trang);
        sb.append(",\"kichThuoc\":20,\"danhSach\":[");
        for (int i = 0; i < soDong; i++) {
            if (i > 0) {
                sb.append(',');
            }
            sb.append(bienBanJson(String.format("BB-261128-%06d", trang * 1000 + i), "CHUA_NOP"));
        }
        sb.append("]}");
        return Response.success(
                new JSON().getGson().fromJson(sb.toString(), BienBanViPhamPage.class));
    }

    private static String viPhamJson(
            int so, String loai, String maBienBan, String maYeuCau, String maDangKy) {
        return "{\"maViPham\":\""
                + String.format("00000000-0000-0000-0000-%012d", so)
                + "\","
                + "\"loaiViPham\":\""
                + loai
                + "\",\"thoiDiemGhiNhan\":\"2026-11-28T09:00:00Z\","
                + "\"hocKy\":\"HK1-2026-2027\",\"maBienBan\":"
                + chuoi(maBienBan)
                + ","
                + "\"maYeuCau\":"
                + chuoi(maYeuCau)
                + ",\"maDangKy\":"
                + chuoi(maDangKy)
                + "}";
    }

    /** Một vi phạm; các mã {@code null} là không có. */
    public static ViPham viPham(String loai, String maBienBan, String maYeuCau, String maDangKy) {
        return new JSON()
                .getGson()
                .fromJson(viPhamJson(1, loai, maBienBan, maYeuCau, maDangKy), ViPham.class);
    }

    /**
     * Trang vi phạm có {@code soDong} vi phạm Trả trễ kèm mã biên bản; mã duy nhất theo {@code
     * trang}.
     */
    public static Response<ViPhamPage> trangViPham(int tongSo, int trang, int soDong) {
        StringBuilder sb = new StringBuilder();
        sb.append("{\"tongSo\":").append(tongSo).append(",\"trang\":").append(trang);
        sb.append(",\"kichThuoc\":20,\"danhSach\":[");
        for (int i = 0; i < soDong; i++) {
            if (i > 0) {
                sb.append(',');
            }
            int so = trang * 1000 + i;
            sb.append(viPhamJson(so, "TRA_TRE", String.format("BB-261128-%06d", so), null, null));
        }
        sb.append("]}");
        return Response.success(new JSON().getGson().fromJson(sb.toString(), ViPhamPage.class));
    }
}
