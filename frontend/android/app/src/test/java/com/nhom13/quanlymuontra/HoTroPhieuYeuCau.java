package com.nhom13.quanlymuontra;

import com.nhom13.quanlymuontra.generated.JSON;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuon;
import com.nhom13.quanlymuontra.generated.model.PhieuYeuCauMuonPage;
import retrofit2.Response;

/**
 * Dụng cụ kiểm thử cho phiếu yêu cầu (D12-L): dựng {@link PhieuYeuCauMuon} và trang danh sách từ
 * JSON theo đúng hợp đồng, không phụ thuộc hàm tạo hay setter của mã sinh. Dữ liệu là ví dụ, không
 * phải giá trị nghiệp vụ.
 */
public final class HoTroPhieuYeuCau {

    public static final String MA_PHIEU = "YC-261128-000001";

    private HoTroPhieuYeuCau() {}

    private static String chuoiJson(String giaTri) {
        return giaTri == null ? "null" : "\"" + giaTri + "\"";
    }

    /**
     * Một phiếu với trạng thái, thời điểm duyệt và hạn giữ chỗ cho trước (ISO-8601 UTC hoặc {@code
     * null}).
     */
    public static PhieuYeuCauMuon docPhieu(
            String ma, String trangThai, String thoiDiemDuyet, String hanGiuCho) {
        String json =
                "{\"maYeuCau\":\""
                        + ma
                        + "\",\"maSV\":\"23520001\","
                        + "\"maPhong\":\"00000000-0000-0000-0000-000000001500\",\"tenPhong\":\"Phòng 1000\","
                        + "\"thoiGianGui\":\"2026-11-28T03:00:00Z\",\"thoiGianMuonDuKienGio\":2,"
                        + "\"trangThai\":\""
                        + trangThai
                        + "\",\"lyDoTuChoi\":null,"
                        + "\"thoiDiemDuyet\":"
                        + chuoiJson(thoiDiemDuyet)
                        + ",\"hanGiuCho\":"
                        + chuoiJson(hanGiuCho)
                        + ","
                        + "\"dsLoaiVaSoLuong\":[{\"maLoai\":\"00000000-0000-0000-0000-000000000001\","
                        + "\"tenLoai\":\"Loại 1\",\"soLuong\":2}]}";
        return new JSON().getGson().fromJson(json, PhieuYeuCauMuon.class);
    }

    /** Phản hồi 200 của chi tiết một phiếu mã {@link #MA_PHIEU}. */
    public static Response<PhieuYeuCauMuon> phieu(
            String trangThai, String thoiDiemDuyet, String hanGiuCho) {
        return Response.success(docPhieu(MA_PHIEU, trangThai, thoiDiemDuyet, hanGiuCho));
    }

    /**
     * Trang danh sách có {@code soDong} phiếu Chờ duyệt; mã duy nhất theo {@code trang}: {@code
     * YC-261128-00x00y}.
     */
    public static Response<PhieuYeuCauMuonPage> trang(int tongSo, int trang, int soDong) {
        StringBuilder sb = new StringBuilder();
        sb.append("{\"tongSo\":").append(tongSo).append(",\"trang\":").append(trang);
        sb.append(",\"kichThuoc\":20,\"danhSach\":[");
        for (int i = 0; i < soDong; i++) {
            if (i > 0) {
                sb.append(',');
            }
            String ma = String.format("YC-261128-%06d", trang * 1000 + i);
            sb.append("{\"maYeuCau\":\"").append(ma).append("\",\"maSV\":\"23520001\",");
            sb.append(
                    "\"maPhong\":\"00000000-0000-0000-0000-000000001500\",\"tenPhong\":\"Phòng 1000\",");
            sb.append("\"thoiGianGui\":\"2026-11-28T03:00:00Z\",\"thoiGianMuonDuKienGio\":2,");
            sb.append("\"trangThai\":\"CHO_DUYET\",\"dsLoaiVaSoLuong\":[]}");
        }
        sb.append("]}");
        return Response.success(
                new JSON().getGson().fromJson(sb.toString(), PhieuYeuCauMuonPage.class));
    }
}
