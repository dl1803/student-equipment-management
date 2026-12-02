// Quy tắc lần ghi kết quả của SCR-NV-09 (UI-Screens 6.9 "Quy tắc theo kết quả", "Lỗi"). Sở hữu: Thịnh.
// Chỉ kiểm tra các ràng buộc khai báo trong openapi (KetQuaKiemTraThietBi); máy chủ kiểm tra lại.
import type { ApiError } from "@/shared/api/apiError";
import type {
  GhiKetQuaKiemTraRequest,
  KetQuaKiemTra,
} from "@/shared/api/types";
import {
  THONG_DIEP_LOI_CHUNG,
  thongBaoTheoLoi,
  type ThongBao,
} from "@/shared/labels/thongDiepLoi";

export type NhapLucTra = {
  ketQua: KetQuaKiemTra | null;
  moTa: string;
  maKhungPhat: string | null;
  dsMaAnh: string[];
  anhXong: boolean;
};

export const NHAP_TRONG: NhapLucTra = {
  ketQua: null,
  moTa: "",
  maKhungPhat: null,
  dsMaAnh: [],
  anhXong: true,
};

/** Hư hỏng và Thiếu phụ kiện (xử lý như hư hỏng): bắt buộc mô tả và khung phạt. */
export function canKhungPhat(ketQua: KetQuaKiemTra | null): boolean {
  return ketQua === "HU_HONG" || ketQua === "THIEU_PHU_KIEN";
}

export type LoiThietBi = {
  ketQua?: string;
  moTa?: string;
  maKhungPhat?: string;
  anh?: string;
};

export function loiCuaThietBi(n: NhapLucTra): LoiThietBi {
  const loi: LoiThietBi = {};
  if (n.ketQua === null) loi.ketQua = "Chọn kết quả kiểm tra";
  if (canKhungPhat(n.ketQua)) {
    if (n.moTa.trim() === "") loi.moTa = "Nhập mô tả tình trạng lúc trả";
    if (n.maKhungPhat === null) loi.maKhungPhat = "Chọn khung phạt";
  }
  // Mất không có ảnh nên không xét ảnh dở.
  if (n.ketQua !== "MAT" && !n.anhXong) {
    loi.anh = "Còn ảnh đang tải hoặc lỗi chưa gỡ";
  }
  return loi;
}

export function coLoi(loi: LoiThietBi): boolean {
  return Object.keys(loi).length > 0;
}

/** Thân yêu cầu: mỗi thiết bị một dòng; khung phạt chỉ với Hư hỏng/Thiếu phụ kiện; Mất không gửi ảnh. */
export function thanhYeuCauGhi(
  ds: ReadonlyArray<{ maThietBi: string; nhap: NhapLucTra }>,
): GhiKetQuaKiemTraRequest {
  return {
    dsKetQua: ds.map(({ maThietBi, nhap }) => {
      const ketQua = nhap.ketQua ?? "NGUYEN_VEN";
      const moTa = nhap.moTa.trim();
      return {
        maThietBi,
        ketQua,
        ...(moTa !== "" ? { moTa } : {}),
        ...(canKhungPhat(ketQua) && nhap.maKhungPhat !== null
          ? { maKhungPhat: nhap.maKhungPhat }
          : {}),
        ...(ketQua !== "MAT" && nhap.dsMaAnh.length > 0
          ? { dsMaAnh: nhap.dsMaAnh }
          : {}),
      };
    }),
  };
}

export type LoiGhi = ThongBao & {
  taiLaiPhieu?: boolean;
  danhDauTruong?: boolean;
};

/** Bảng lỗi khi ghi (UI-Screens 6.9); phân nhánh theo maLoi, không đọc detail. */
export function loiGhiKetQua(loi: ApiError): LoiGhi {
  switch (loi.maLoi) {
    case "THIET_BI_KHONG_THUOC_PHIEU":
      return {
        tong: "danger",
        noiDung:
          "Có thiết bị không thuộc phiếu mượn đang hiệu lực; bỏ thiết bị đó rồi ghi lại.",
      };
    case "THIEU_MO_TA_HOAC_KHUNG_PHAT":
    case "DU_LIEU_KHONG_HOP_LE":
      return {
        tong: "danger",
        noiDung:
          "Còn thiếu mô tả hoặc khung phạt. Bổ sung ở các trường được đánh dấu rồi ghi lại.",
        danhDauTruong: true,
      };
    case "TRANG_THAI_KHONG_HOP_LE":
      return {
        tong: "warning",
        noiDung:
          "Có thiết bị đã có kết quả. Phiếu đã được tải lại để hiển thị kết quả đã ghi.",
        taiLaiPhieu: true,
      };
    case "XUNG_DOT_CAP_NHAT":
      return {
        tong: "warning",
        noiDung: THONG_DIEP_LOI_CHUNG.CAN_TAI_LAI,
        taiLaiPhieu: true,
      };
    default:
      return thongBaoTheoLoi(loi);
  }
}
