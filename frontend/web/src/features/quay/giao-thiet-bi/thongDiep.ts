// Thông điệp riêng của luồng Giao thiết bị (FC 5.5; UI-Screens 6.4; DS 11.1). Sở hữu: Thịnh.
export const THONG_DIEP_GIAO_THIET_BI = {
  KHONG_TIM_THAY_SV: "Không tìm thấy sinh viên",
  MA_THE_KHONG_HOP_LE: "Mã thẻ không hợp lệ",
  // SCR-NV-05 (UI-Screens 6.5)
  RONG_PHIEU: "Không có phiếu Đã duyệt của phòng",
  RONG_DANG_KY: "Không có đăng ký chờ",
  RONG_LOAI: "Phòng chưa có loại thiết bị nào",
  SV_NGUON_KHAC: "Sinh viên của nguồn khác với thẻ đã quét",
  CHAN_G1:
    "Chưa có quy định giao thiết bị khi sinh viên của nguồn khác với thẻ đã quét. Quét lại thẻ của đúng sinh viên hoặc chọn nguồn khác.",
  NGUON_KHONG_CON:
    "Nguồn này không còn tồn tại hoặc đã thay đổi. Danh sách đã được tải lại, vui lòng chọn lại.",
  GIU_CHO_HET_HAN:
    "Giữ chỗ của nguồn này đã hết hạn. Danh sách đã được tải lại; chọn nguồn khác.",
  CHUA_GHI_VI_TRI: "Chưa ghi vị trí",
  CHUA_CAP_PHONG:
    "Bạn chưa được cấp quyền phòng thiết bị nào; liên hệ quản trị viên",
} as const;

/** Nhãn bước của thanh tiến trình (DS 11.1, CMP-31). */
export const NHAN_BUOC = [
  "Thẻ SV",
  "Nguồn giao",
  "Thiết bị",
  "Phiếu mượn",
] as const;
