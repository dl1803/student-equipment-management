// Chuyển đổi giữa ThamSoHeThong (API) và giá trị biểu mẫu SCR-QT-08 (UI-Screens 7.8; FC 5.6).
// Sở hữu: Long. Hàm thuần, không gọi API, không tự đặt giá trị mặc định (ĐX-03).
// Chỉ kiểm tra cú pháp và quy tắc cặp giờ đã khai báo trong openapi.yaml (PUT tham-so); miền giá
// trị của sáu số nguyên do máy chủ kiểm tra (422 GIA_TRI_CAU_HINH_KHONG_HOP_LE).
import { docSoNguyen } from "@/shared/format/docSo";
import { formatGio } from "@/shared/format/formatThoiGian";
import type { ThamSoHeThong } from "./api";

/** Tên trường trùng thuộc tính JSON của ThamSoHeThong; mọi giá trị nhập là chuỗi (FC 5.6). */
export type GiaTriThamSo = {
  soNgayKhoa: string;
  thoiGianGiuChoPhut: string;
  anHanPhut: string;
  soGioGiaHanToiDa: string;
  nguongViPham: string;
  soLanDangNhapSaiToiDa: string;
  /** Rỗng = chưa thiết lập (gửi null). */
  gioMoCua: string;
  gioDongCua: string;
};

export type TenTruongSoNguyen =
  | "soNgayKhoa"
  | "thoiGianGiuChoPhut"
  | "anHanPhut"
  | "soGioGiaHanToiDa"
  | "nguongViPham"
  | "soLanDangNhapSaiToiDa";

/** Sáu trường số nguyên theo thứ tự và nhãn của UI-Screens 7.8. */
export const TRUONG_SO_NGUYEN: ReadonlyArray<{
  ten: TenTruongSoNguyen;
  nhan: string;
  hauTo: string;
}> = [
  {
    ten: "soNgayKhoa",
    nhan: "Số ngày quá hạn để khóa quyền mượn",
    hauTo: "ngày",
  },
  { ten: "thoiGianGiuChoPhut", nhan: "Thời gian giữ chỗ", hauTo: "phút" },
  { ten: "anHanPhut", nhan: "Ân hạn trả trễ", hauTo: "phút" },
  { ten: "soGioGiaHanToiDa", nhan: "Số giờ gia hạn tối đa", hauTo: "giờ" },
  { ten: "nguongViPham", nhan: "Ngưỡng vi phạm mỗi học kỳ", hauTo: "lần" },
  {
    ten: "soLanDangNhapSaiToiDa",
    nhan: "Số lần nhập sai mật khẩu tối đa (nhân viên, quản trị viên)",
    hauTo: "lần",
  },
];

export const THONG_DIEP_GIO_QUAY = {
  SAI_DINH_DANG: "Nhập giờ theo dạng HH:mm",
  THIEU_GIO_MO: "Nhập giờ mở cửa, hoặc để trống cả giờ đóng cửa",
  THIEU_GIO_DONG: "Nhập giờ đóng cửa, hoặc để trống cả giờ mở cửa",
  MO_KHONG_NHO_HON_DONG: "Giờ mở cửa phải nhỏ hơn giờ đóng cửa",
} as const;

const MAU_GIO_NHAP = /^([01]\d|2[0-3]):[0-5]\d$/;

function laTrongGio(gio: string | null | undefined): boolean {
  return gio === null || gio === undefined || gio === "";
}

/** Giờ quầy từ máy chủ → giá trị ô: `HH:mm[:ss]` thành `HH:mm`, null hoặc rỗng thành "". */
function gioChoO(gio: string | null): string {
  return laTrongGio(gio) ? "" : formatGio(gio);
}

export function giaTriBieuMau(thamSo: ThamSoHeThong): GiaTriThamSo {
  return {
    soNgayKhoa: String(thamSo.soNgayKhoa),
    thoiGianGiuChoPhut: String(thamSo.thoiGianGiuChoPhut),
    anHanPhut: String(thamSo.anHanPhut),
    soGioGiaHanToiDa: String(thamSo.soGioGiaHanToiDa),
    nguongViPham: String(thamSo.nguongViPham),
    soLanDangNhapSaiToiDa: String(thamSo.soLanDangNhapSaiToiDa),
    gioMoCua: gioChoO(thamSo.gioMoCua),
    gioDongCua: gioChoO(thamSo.gioDongCua),
  };
}

/** UI-Screens 7.8 (A2): giờ mở và giờ đóng đều trống. */
export function chuaThietLapGioQuay(thamSo: ThamSoHeThong): boolean {
  return laTrongGio(thamSo.gioMoCua) && laTrongGio(thamSo.gioDongCua);
}

/**
 * Quy tắc cặp giờ của PUT tham-so: cùng trống hoặc cùng có giá trị; giờ mở nhỏ hơn giờ đóng.
 * Trả thông báo lỗi theo trường; không có khóa nào nghĩa là hợp lệ. Dạng `HH:mm` 24 giờ có số 0
 * đứng đầu nên so sánh chuỗi đúng thứ tự thời gian.
 */
export function kiemTraGioQuay(
  gioMoCua: string,
  gioDongCua: string,
): { gioMoCua?: string; gioDongCua?: string } {
  const loi: { gioMoCua?: string; gioDongCua?: string } = {};
  if (gioMoCua !== "" && !MAU_GIO_NHAP.test(gioMoCua)) {
    loi.gioMoCua = THONG_DIEP_GIO_QUAY.SAI_DINH_DANG;
  }
  if (gioDongCua !== "" && !MAU_GIO_NHAP.test(gioDongCua)) {
    loi.gioDongCua = THONG_DIEP_GIO_QUAY.SAI_DINH_DANG;
  }
  if (loi.gioMoCua !== undefined || loi.gioDongCua !== undefined) return loi;

  if (gioMoCua === "" && gioDongCua !== "") {
    loi.gioMoCua = THONG_DIEP_GIO_QUAY.THIEU_GIO_MO;
  } else if (gioMoCua !== "" && gioDongCua === "") {
    loi.gioDongCua = THONG_DIEP_GIO_QUAY.THIEU_GIO_DONG;
  } else if (gioMoCua !== "" && gioMoCua >= gioDongCua) {
    loi.gioDongCua = THONG_DIEP_GIO_QUAY.MO_KHONG_NHO_HON_DONG;
  }
  return loi;
}

/**
 * Giá trị biểu mẫu → thân PUT. Trả null khi còn trường sai cú pháp hoặc cặp giờ sai (biểu mẫu đã
 * chặn trước đó). Giờ để trống gửi null, không thay bằng giá trị tự nghĩ ra.
 */
export function yeuCauTuBieuMau(giaTri: GiaTriThamSo): ThamSoHeThong | null {
  const soNgayKhoa = docSoNguyen(giaTri.soNgayKhoa);
  const thoiGianGiuChoPhut = docSoNguyen(giaTri.thoiGianGiuChoPhut);
  const anHanPhut = docSoNguyen(giaTri.anHanPhut);
  const soGioGiaHanToiDa = docSoNguyen(giaTri.soGioGiaHanToiDa);
  const nguongViPham = docSoNguyen(giaTri.nguongViPham);
  const soLanDangNhapSaiToiDa = docSoNguyen(giaTri.soLanDangNhapSaiToiDa);
  if (
    soNgayKhoa === null ||
    thoiGianGiuChoPhut === null ||
    anHanPhut === null ||
    soGioGiaHanToiDa === null ||
    nguongViPham === null ||
    soLanDangNhapSaiToiDa === null
  ) {
    return null;
  }
  const loiGio = kiemTraGioQuay(giaTri.gioMoCua, giaTri.gioDongCua);
  if (loiGio.gioMoCua !== undefined || loiGio.gioDongCua !== undefined) {
    return null;
  }
  return {
    soNgayKhoa,
    thoiGianGiuChoPhut,
    anHanPhut,
    soGioGiaHanToiDa,
    nguongViPham,
    soLanDangNhapSaiToiDa,
    gioMoCua: giaTri.gioMoCua === "" ? null : giaTri.gioMoCua,
    gioDongCua: giaTri.gioDongCua === "" ? null : giaTri.gioDongCua,
  };
}
