// Đọc tỷ lệ phần trăm thập phân do người dùng nhập (FC 5.6; DS CMP-04 biến thể Số thập phân).
// Chỉ dùng cho KhungPhatRequest.tyLePhanTram ở SCR-QT-07. Sở hữu: Long.
// Chỉ kiểm tra cú pháp; miền 0 < tyLePhanTram ≤ 100 do máy chủ kiểm tra (422), không chặn ở đây.

/** Toàn chuỗi: chữ số, có thể có dấu trừ đầu, tối đa MỘT dấu thập phân (chấm hoặc phẩy). */
const MAU_TY_LE = /^-?\d+(?:[.,]\d+)?$/;

/**
 * Chuỗi nhập → số. `15,5` và `15.5` đều thành `15.5`. Không cắt khoảng trắng, không nhận dấu
 * phân nhóm (`1.234,5` bị từ chối), đuôi ký tự (`15.5abc`), `NaN`, `Infinity`, dấu trộn hoặc lặp.
 * Không `parseFloat`, không làm tròn. Sai cú pháp hoặc không hữu hạn → null.
 */
export function docTyLePhanTram(chuoi: string): number | null {
  if (!MAU_TY_LE.test(chuoi)) return null;
  const so = Number(chuoi.replace(",", "."));
  return Number.isFinite(so) ? so : null;
}
