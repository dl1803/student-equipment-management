// Thông điệp riêng của SCR-QT-05..08 (UI-Screens 7.5–7.8; DS 9.1; FC 5.5
// [ĐX-FC-11]).
// Sở hữu: Long.
export const THONG_DIEP_CAU_HINH = {
  /** UI-Screens 7.5 không quy định thông điệp rỗng; theo cùng mẫu "Chưa có …" của SCR-QT-02, QT-03. */
  NHOM_RONG: "Chưa có nhóm sinh viên",
  /** UI-Screens 7.6. */
  LOAI_RONG: "Chưa có loại thiết bị",
  /** DS 9.1: nêu ở mọi hộp xác nhận lưu cấu hình. */
  KHONG_HOI_TO:
    "Giá trị mới chỉ áp dụng cho giao dịch phát sinh sau. Phiếu và biên bản đã lập giữ nguyên.",
  /** DS 9.1, 9.2: riêng SCR-QT-05. */
  THAY_THE_NHOM:
    "Lưu sẽ thay thế toàn bộ quy định của nhóm này. Loại thiết bị không còn trong danh sách ngoại lệ sẽ mất ngoại lệ.",
  /** 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE (UF-QT-02 E1): không đọc detail, nêu ràng buộc đã biết. */
  KHONG_HOP_LE_QUY_DINH:
    "Giá trị không hợp lệ nên chưa được lưu. Số thiết bị tối đa và các số giờ phải là số nguyên lớn hơn 0.",
  /** UI-Screens 7.6: phí của phiếu đã giao được lưu tại thời điểm giao. */
  KHONG_HOI_TO_PHI_TRE:
    "Phí trả trễ của phiếu đã giao được lưu tại thời điểm giao và không đổi.",
  /** 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE của phí trả trễ: không đọc detail, nêu ràng buộc đã biết. */
  KHONG_HOP_LE_PHI_TRE:
    "Giá trị không hợp lệ nên chưa được lưu. Phí trả trễ phải là số nguyên không âm và không vượt giới hạn hệ thống cho phép.",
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
  /** UI-Screens 7.7. */
  KHUNG_RONG: "Chưa có khung phạt",
  NHAP_TEN_KHUNG: "Nhập tên khung",
  TY_LE_SAI_CU_PHAP: "Nhập tỷ lệ là số, ví dụ 15 hoặc 15,5",
  /** 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE của khung phạt: không đọc detail, nêu miền của KhungPhatRequest. */
  KHONG_HOP_LE_KHUNG_PHAT:
    "Giá trị không hợp lệ nên chưa được lưu. Tỷ lệ phần trăm phải lớn hơn 0 và không vượt quá 100.",
  KHONG_CON_TON_TAI_KHUNG:
    "Không tìm thấy. Khung phạt có thể đã bị thay đổi; dữ liệu đã được tải lại.",
  HE_QUA_XOA_KHUNG:
    "Khung phạt sẽ bị xóa khỏi danh sách. Chỉ xóa được khi khung chưa được dùng.",
  /** UI-Screens 7.7, Wireframes SCR-QT-07 (409 KHUNG_PHAT_DA_DUNG_KHONG_XOA). */
  CHI_DUOC_TAT_KHUNG: "Khung đã được dùng, chỉ được tắt.",
  DA_TAT_KHONG_XOA_KHUNG:
    "Khung phạt này đã được dùng và đã tắt nên không xóa được.",
  /** UI-Screens 7.7: khung tắt không còn trong danh sách chọn ở màn hình nhận trả của NV. */
  HE_QUA_TAT_KHUNG:
    "Khung phạt đã tắt không còn trong danh sách chọn ở màn hình nhận trả của nhân viên. Biên bản đã lập giữ nguyên. Màn hình này không có thao tác bật lại.",
  /** UI-Screens 7.8 (A2): giờ mở và giờ đóng cửa quầy chưa thiết lập. */
  CHUA_THIET_LAP: "Chưa thiết lập",
  CANH_BAO_GIO_QUAY_TIEU_DE: "Chưa thiết lập giờ quầy",
  CANH_BAO_GIO_QUAY:
    "Cho đến khi thiết lập giờ mở và giờ đóng cửa, nhân viên chưa lập được phiếu mượn.",
  /** Cú pháp số nguyên không âm của sáu tham số số nguyên (UI-Screens 7.8). */
  SO_NGUYEN_KHONG_AM: "Nhập số nguyên không âm",
  /** 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE của tham số: không đọc detail, nêu ràng buộc đã biết. */
  KHONG_HOP_LE_THAM_SO:
    "Giá trị không hợp lệ nên chưa được lưu. Số ngày quá hạn để khóa và ân hạn trả trễ phải là số nguyên không âm; các số nguyên còn lại phải lớn hơn 0; giờ mở và giờ đóng cửa cùng để trống hoặc cùng có giá trị, giờ mở nhỏ hơn giờ đóng.",
  DA_LUU_THAM_SO: "Đã lưu tham số hệ thống",
} as const;

export function daLuuQuyDinh(tenNhom: string): string {
  return `Đã lưu quy định mượn của nhóm ${tenNhom}`;
}

/** phiDaDinhDang: giá trị máy chủ trả về, đã qua formatTien. */
export function daLuuPhiTre(tenLoai: string, phiDaDinhDang: string): string {
  return `Đã lưu phí trả trễ của loại ${tenLoai}: ${phiDaDinhDang} mỗi ngày`;
}


/** tyLeDaDinhDang: giá trị máy chủ trả về, đã qua formatTyLePhanTram. */
export function daThemKhungPhat(
  tenKhung: string,
  tyLeDaDinhDang: string,
): string {
  return `Đã thêm khung phạt ${tenKhung}: ${tyLeDaDinhDang}`;
}

export function daLuuKhungPhat(
  tenKhung: string,
  tyLeDaDinhDang: string,
): string {
  return `Đã lưu khung phạt ${tenKhung}: ${tyLeDaDinhDang}`;
}

export function daTatKhungPhat(tenKhung: string): string {
  return `Đã tắt khung phạt ${tenKhung}`;
}

export function daXoaKhungPhat(tenKhung: string): string {
  return `Đã xóa khung phạt ${tenKhung}`;
}
