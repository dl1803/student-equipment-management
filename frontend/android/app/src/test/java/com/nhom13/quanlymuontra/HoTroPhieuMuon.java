package com.nhom13.quanlymuontra;

import com.nhom13.quanlymuontra.generated.JSON;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonSV;
import com.nhom13.quanlymuontra.generated.model.PhieuMuonTomTatPage;
import retrofit2.Response;

/**
 * Dụng cụ kiểm thử cho phiếu mượn (D14-L): dựng {@link PhieuMuonSV} và trang danh sách từ JSON theo
 * đúng hợp đồng, không phụ thuộc hàm tạo hay setter của mã sinh. Dữ liệu là ví dụ, không phải giá
 * trị nghiệp vụ.
 */
public final class HoTroPhieuMuon {

    public static final String MA_PHIEU = "PM-261128-000001";
    public static final String MA_THIET_BI = "LT-001";
    private static final String UUID_CT = "00000000-0000-0000-0000-000000000011";
    private static final String UUID_LOAI = "00000000-0000-0000-0000-000000000012";

    private HoTroPhieuMuon() {}

    private static String chuoi(String giaTri) {
        return giaTri == null ? "null" : "\"" + giaTri + "\"";
    }

    private static String dsAnh(String... urls) {
        StringBuilder sb = new StringBuilder("[");
        for (int i = 0; i < urls.length; i++) {
            if (i > 0) {
                sb.append(',');
            }
            sb.append("{\"maAnh\":\"00000000-0000-0000-0000-0000000001")
                    .append(String.format("%02d", i))
                    .append("\",\"url\":\"")
                    .append(urls[i])
                    .append("\"}");
        }
        return sb.append(']').toString();
    }

    /**
     * Một phiếu mượn một thiết bị {@link #MA_THIET_BI}.
     *
     * @param trangThai trạng thái phiếu (DANG_MUON, QUA_HAN, DA_TRA hoặc mã lạ)
     * @param ketQuaKiemTra {@code null} nếu thiết bị chưa trả
     * @param ngayGioTraThucTe ISO-8601 UTC hoặc {@code null}
     * @param urlAnhGiao URL ảnh lúc giao, {@code null} nếu không có ảnh
     * @param urlAnhTra URL ảnh lúc trả, {@code null} nếu không có ảnh
     * @param trangThaiBienBan {@code null} nếu phiếu không có biên bản
     */
    public static PhieuMuonSV phieu(
            String trangThai,
            String ketQuaKiemTra,
            String ngayGioTraThucTe,
            String urlAnhGiao,
            String urlAnhTra,
            String trangThaiBienBan) {
        String anhGiao = urlAnhGiao == null ? "[]" : dsAnh(urlAnhGiao);
        String anhTra = urlAnhTra == null ? "[]" : dsAnh(urlAnhTra);
        String bienBan =
                trangThaiBienBan == null
                        ? "[]"
                        : "[{\"maBienBan\":\"BB-261128-000001\",\"maPhieuMuon\":\""
                                + MA_PHIEU
                                + "\","
                                + "\"maSV\":\"23520001\",\"ngayLap\":\"2026-11-28T09:00:00Z\",\"tongTien\":240000,"
                                + "\"trangThai\":\""
                                + trangThaiBienBan
                                + "\","
                                + "\"thoiDiemNop\":"
                                + chuoi(
                                        "DA_NOP".equals(trangThaiBienBan)
                                                ? "2026-11-29T03:00:00Z"
                                                : null)
                                + ",\"dsChiTiet\":[{\"maThietBi\":\""
                                + MA_THIET_BI
                                + "\",\"loaiViPham\":\"TRA_TRE\","
                                + "\"soNgayTre\":3,\"soTien\":60000},{\"maThietBi\":\""
                                + MA_THIET_BI
                                + "\","
                                + "\"loaiViPham\":\"HU_HONG\",\"soTien\":180000}]}]";
        String json =
                "{\"maPhieu\":\""
                        + MA_PHIEU
                        + "\",\"maSV\":\"23520001\",\"maYeuCau\":null,\"maDangKy\":null,"
                        + "\"ngayGioMuon\":\"2026-11-28T02:00:00Z\",\"ngayGioHenTra\":\"2026-11-28T10:00:00Z\","
                        + "\"soLanGiaHan\":0,\"trangThai\":\""
                        + trangThai
                        + "\",\"soThietBi\":1,"
                        + "\"dsChiTiet\":[{\"maChiTiet\":\""
                        + UUID_CT
                        + "\",\"maThietBi\":\""
                        + MA_THIET_BI
                        + "\","
                        + "\"tenThietBi\":\"Laptop Dell 5420\",\"maLoai\":\""
                        + UUID_LOAI
                        + "\",\"tenLoai\":\"Laptop\","
                        + "\"tinhTrangBanDau\":\"Máy tốt\",\"phiTreMoiNgay\":20000,"
                        + "\"tinhTrangKhiTra\":"
                        + chuoi(ketQuaKiemTra == null ? null : "Bản lề lỏng")
                        + ","
                        + "\"ketQuaKiemTra\":"
                        + chuoi(ketQuaKiemTra)
                        + ","
                        + "\"ngayGioTraThucTe\":"
                        + chuoi(ngayGioTraThucTe)
                        + ","
                        + "\"dsAnhBanDau\":"
                        + anhGiao
                        + ",\"dsAnhKhiTra\":"
                        + anhTra
                        + "}],"
                        + "\"dsBienBan\":"
                        + bienBan
                        + "}";
        return new JSON().getGson().fromJson(json, PhieuMuonSV.class);
    }

    private static String thietBiJson(
            String uuidCt, String ma, String ten, String ketQua, String ngayTra) {
        return "{\"maChiTiet\":\""
                + uuidCt
                + "\",\"maThietBi\":\""
                + ma
                + "\",\"tenThietBi\":\""
                + ten
                + "\","
                + "\"maLoai\":\""
                + UUID_LOAI
                + "\",\"tenLoai\":\"Laptop\",\"tinhTrangBanDau\":\"Máy tốt\","
                + "\"phiTreMoiNgay\":20000,\"tinhTrangKhiTra\":"
                + chuoi(ketQua == null ? null : "Không có vấn đề")
                + ","
                + "\"ketQuaKiemTra\":"
                + chuoi(ketQua)
                + ",\"ngayGioTraThucTe\":"
                + chuoi(ngayTra)
                + ","
                + "\"dsAnhBanDau\":[],\"dsAnhKhiTra\":[]}";
    }

    /**
     * Trả một phần: phiếu Đang mượn có hai thiết bị, {@code LT-001} đã trả nguyên vẹn, {@code
     * LT-002} chưa trả. Trạng thái phiếu do máy chủ trả vẫn là Đang mượn.
     */
    public static PhieuMuonSV phieuTraMotPhan() {
        String json =
                "{\"maPhieu\":\""
                        + MA_PHIEU
                        + "\",\"maSV\":\"23520001\",\"maYeuCau\":null,\"maDangKy\":null,"
                        + "\"ngayGioMuon\":\"2026-11-28T02:00:00Z\",\"ngayGioHenTra\":\"2026-11-28T10:00:00Z\","
                        + "\"soLanGiaHan\":0,\"trangThai\":\"DANG_MUON\",\"soThietBi\":2,\"dsChiTiet\":["
                        + thietBiJson(
                                UUID_CT,
                                MA_THIET_BI,
                                "Laptop Dell 5420",
                                "NGUYEN_VEN",
                                "2026-11-28T08:00:00Z")
                        + ","
                        + thietBiJson(
                                "00000000-0000-0000-0000-000000000013",
                                "LT-002",
                                "Laptop HP 840",
                                null,
                                null)
                        + "],\"dsBienBan\":[]}";
        return new JSON().getGson().fromJson(json, PhieuMuonSV.class);
    }

    /** Phiếu Đang mượn, thiết bị chưa trả, không ảnh, không biên bản. */
    public static PhieuMuonSV phieuChuaTra() {
        return phieu("DANG_MUON", null, null, null, null, null);
    }

    public static Response<PhieuMuonSV> phanHoiChiTiet(PhieuMuonSV phieu) {
        return Response.success(phieu);
    }

    /**
     * Trang danh sách có {@code soDong} phiếu Đang mượn; mã duy nhất theo {@code trang}: {@code
     * PM-261128-00x00y}.
     */
    public static Response<PhieuMuonTomTatPage> trang(int tongSo, int trang, int soDong) {
        StringBuilder sb = new StringBuilder();
        sb.append("{\"tongSo\":").append(tongSo).append(",\"trang\":").append(trang);
        sb.append(",\"kichThuoc\":20,\"danhSach\":[");
        for (int i = 0; i < soDong; i++) {
            if (i > 0) {
                sb.append(',');
            }
            String ma = String.format("PM-261128-%06d", trang * 1000 + i);
            sb.append("{\"maPhieu\":\"")
                    .append(ma)
                    .append("\",\"maSV\":\"23520001\",\"maYeuCau\":null,\"maDangKy\":null,");
            sb.append(
                    "\"ngayGioMuon\":\"2026-11-28T02:00:00Z\",\"ngayGioHenTra\":\"2026-11-28T10:00:00Z\",");
            sb.append("\"soLanGiaHan\":0,\"trangThai\":\"DANG_MUON\",\"soThietBi\":2}");
        }
        sb.append("]}");
        return Response.success(
                new JSON().getGson().fromJson(sb.toString(), PhieuMuonTomTatPage.class));
    }
}
