// Bản nháp thiết bị của SCR-NV-06 (UI-Screens 6.6; FA 4.7, 4.10). Sở hữu: Thịnh.
// Mỗi thiết bị đã qua kiểm tra của máy chủ kèm mô tả tình trạng ban đầu và ảnh BAN_DAU đã tải.
import type { ThietBiGiao, ThietBiKiemTra } from "@/shared/api/types";

export type ThietBiNhap = {
  thietBi: ThietBiKiemTra;
  moTa: string;
  /** maAnh đã tải xong, theo thứ tự hiển thị (AnhUploader). */
  dsMaAnh: string[];
  /** false khi còn ảnh đang tải hoặc lỗi chưa gỡ. */
  anhXong: boolean;
};

/** Mã thiết bị đã có trong bản nháp (so nguyên văn sau khi cắt khoảng trắng, như mã máy chủ trả). */
export function daCoTrongBanNhap(
  ds: ReadonlyArray<ThietBiNhap>,
  maThietBi: string,
): boolean {
  return ds.some((tb) => tb.thietBi.maThietBi === maThietBi);
}

export function soDaThemTheoLoai(
  ds: ReadonlyArray<ThietBiNhap>,
  maLoai: string,
): number {
  return ds.filter((tb) => tb.thietBi.maLoai === maLoai).length;
}

export type KetQuaKiemTraBanNhap = {
  coThietBi: boolean;
  /** Mã thiết bị chưa có mô tả (rỗng hoặc chỉ khoảng trắng; openapi `pattern: \\S`). */
  dsThieuMoTa: string[];
  /** Mã thiết bị còn ảnh đang tải hoặc lỗi chưa gỡ. */
  dsAnhChuaXong: string[];
};

/**
 * Điều kiện cấu trúc trước khi lập phiếu (D16-T dùng cho nút Lập phiếu mượn): ít nhất một thiết bị,
 * mọi thiết bị có mô tả, không còn ảnh dở. KHÔNG xét số lượng so với nguồn (G2 chưa chốt).
 */
export function kiemTraBanNhap(
  ds: ReadonlyArray<ThietBiNhap>,
): KetQuaKiemTraBanNhap {
  return {
    coThietBi: ds.length > 0,
    dsThieuMoTa: ds
      .filter((tb) => tb.moTa.trim() === "")
      .map((tb) => tb.thietBi.maThietBi),
    dsAnhChuaXong: ds
      .filter((tb) => !tb.anhXong)
      .map((tb) => tb.thietBi.maThietBi),
  };
}

/** Phần dsThietBi của yêu cầu lập phiếu. */
export function thanhThietBiGiao(tb: ThietBiNhap): ThietBiGiao {
  return {
    maThietBi: tb.thietBi.maThietBi,
    moTa: tb.moTa.trim(),
    ...(tb.dsMaAnh.length > 0 ? { dsMaAnh: tb.dsMaAnh } : {}),
  };
}
