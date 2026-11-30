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
  // SCR-NV-06 (UI-Screens 6.6, A3)
  THIET_BI_DA_CO: "Thiết bị đã có trong danh sách giao",
  THIET_BI_KHONG_TIM_THAY: "Không tìm thấy thiết bị",
  THIET_BI_KHONG_SAN_SANG: "Thiết bị không ở tình trạng Sẵn sàng",
  THIET_BI_SAI_PHONG: "Thiết bị không thuộc phòng giao",
  THIET_BI_SAI_LOAI: "Thiết bị không đúng loại đang chọn",
  GHI_CHU_G2:
    "Số đã thêm hiển thị để đối chiếu với nguồn. Quy định giao thiếu hoặc thừa so với nguồn chưa được chốt.",
  CHUA_CO_THIET_BI:
    "Chưa có thiết bị nào. Quét hoặc nhập mã thiết bị của loại đang chọn.",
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
