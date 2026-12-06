// Thông điệp riêng của SCR-QT-05, SCR-QT-06 (UI-Screens 7.5–7.6; DS 9.1; FC 5.5 [ĐX-FC-11]).
// Sở hữu: Long.
export const THONG_DIEP_CAU_HINH = {
  /** UI-Screens 7.5 không quy định thông điệp rỗng; theo cùng mẫu "Chưa có …" của SCR-QT-02, QT-03. */
  NHOM_RONG: "Chưa có nhóm sinh viên",
  /** DS 9.1: nêu ở mọi hộp xác nhận lưu cấu hình. */
  KHONG_HOI_TO:
    "Giá trị mới chỉ áp dụng cho giao dịch phát sinh sau. Phiếu và biên bản đã lập giữ nguyên.",
  /** DS 9.1, 9.2: riêng SCR-QT-05. */
  THAY_THE_NHOM:
    "Lưu sẽ thay thế toàn bộ quy định của nhóm này. Loại thiết bị không còn trong danh sách ngoại lệ sẽ mất ngoại lệ.",
  /** 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE (UF-QT-02 E1): không đọc detail, nêu ràng buộc đã biết. */
  KHONG_HOP_LE_QUY_DINH:
    "Giá trị không hợp lệ nên chưa được lưu. Số thiết bị tối đa và các số giờ phải là số nguyên lớn hơn 0.",
  XUNG_DOT:
    "Dữ liệu vừa được người khác thay đổi. Biểu mẫu đã nạp giá trị mới nhất, vui lòng sửa lại rồi lưu.",
  XUNG_DOT_KHONG_NAP:
    "Dữ liệu vừa được người khác thay đổi. Dữ liệu đã được tải lại; kiểm tra giá trị hiện tại trước khi lưu lại.",
  CHUA_BIET_KET_QUA:
    "Chưa xác định được kết quả. Bấm Kiểm tra lại để tải giá trị mới nhất trước khi lưu lại.",
  KHONG_CON_TON_TAI:
    "Không tìm thấy. Nhóm hoặc loại thiết bị có thể đã bị thay đổi; dữ liệu đã được tải lại.",
  /** Lý do vô hiệu nút Thêm dòng phải hiển thị cạnh nút (ĐX-DS-11). */
  DANG_TAI_LOAI: "Đang tải danh sách loại thiết bị.",
  LOI_TAI_LOAI: "Không tải được danh sách loại thiết bị.",
  HET_LOAI_CHON: "Đã dùng hết các loại thiết bị.",
} as const;

export function daLuuQuyDinh(tenNhom: string): string {
  return `Đã lưu quy định mượn của nhóm ${tenNhom}`;
}
