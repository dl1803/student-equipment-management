// Thông điệp riêng của SCR-QT-09 (UI-Screens 7.9; DS 9.1, 9.4; FC 5.5 [ĐX-FC-11]).
// Sở hữu: Long.
export const THONG_DIEP_NHAN_VIEN = {
  /** UI-Screens 7.9. */
  RONG: "Chưa có tài khoản nhân viên",
  /** Nhân viên chưa được cấp phòng thì mọi danh sách của họ rỗng (User-Flows UF-NV, BR-05). */
  CHUA_CAP_PHONG: "Chưa cấp phòng",
  /** Giá trị thiếu (DS 9.7). */
  THIEU: "—",
  /** UI-Screens 7.9 E1, E2: đặt dưới đúng trường (DS 9.1). */
  TEN_DANG_NHAP_TRUNG: "Tên đăng nhập đã tồn tại",
  MA_NV_TRUNG: "Mã nhân viên đã tồn tại",
  NHAP_TEN_DANG_NHAP: "Nhập tên đăng nhập",
  NHAP_MAT_KHAU: "Nhập mật khẩu",
  /** NhanVienTaoMoiRequest.matKhau: minLength 8 (UI-Screens 7.9 E3). */
  MAT_KHAU_NGAN: "Mật khẩu tối thiểu 8 ký tự",
  NHAP_HO_TEN: "Nhập họ tên",
  NHAP_MA_NV: "Nhập mã nhân viên",
  /** UI-Screens 7.9, cột "Hệ quả" của thao tác Tạo tài khoản. */
  HE_QUA_TAO:
    "Tài khoản mới ở trạng thái Hoạt động và chưa có quyền phòng nào.",
  XUNG_DOT:
    "Dữ liệu vừa được người khác thay đổi. Biểu mẫu đã nạp giá trị mới nhất, vui lòng sửa lại rồi lưu.",
  XUNG_DOT_KHONG_NAP:
    "Dữ liệu vừa được người khác thay đổi. Dữ liệu đã được tải lại; kiểm tra giá trị hiện tại trước khi lưu lại.",
  CHUA_BIET_KET_QUA_TAO:
    "Chưa xác định được kết quả. Bấm Kiểm tra lại để tải danh sách mới nhất trước khi tạo lại. Mật khẩu đã được xóa, hãy nhập lại khi cần.",
  CHUA_BIET_KET_QUA_SUA:
    "Chưa xác định được kết quả. Bấm Kiểm tra lại để tải danh sách mới nhất trước khi lưu lại.",
  KHONG_CON_TON_TAI:
    "Không tìm thấy. Tài khoản nhân viên có thể đã bị thay đổi; dữ liệu đã được tải lại.",
} as const;

export function daTaoNhanVien(tenDangNhap: string): string {
  return `Đã tạo tài khoản nhân viên ${tenDangNhap}`;
}

export function daLuuNhanVien(tenDangNhap: string): string {
  return `Đã lưu thông tin nhân viên ${tenDangNhap}`;
}
