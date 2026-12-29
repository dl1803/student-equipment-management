# D36-T — Buffer sửa lỗi UAT đã được gate 35 ưu tiên — web NV/QT và shared

Cập nhật: 18/12/2026 · Người lập: Thịnh (FE web)

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D36-T; `D35-T-gate-nghiem-thu-web.md` mục 5; `D33-T-uat-tra-tre-hu-hong-nop-phat-mo-khoa-web.md`; `Design-System.md` 8.3 (CMP-08); `Frontend-Conventions.md` 9–11.

Phạm vi: các lỗi web thuộc phần của Thịnh mà gate 35 xếp vào D36, cộng một lỗi giao diện mới phát hiện khi quay video demo tối 17/12. Không đổi hợp đồng API, không thêm chức năng.

Quy ước kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn**.

---

## 1. Lỗi đã sửa

| # | ID | Màn | Lỗi | Nguyên nhân đã xác minh | Sửa |
|---|---|---|---|---|---|
| 1 | D-D33T-01 | SCR-NV-11 | Sau "Xác nhận đã nhận đủ thiết bị" (còn khóa), ghi nhận nộp biên bản xong thì banner "Quyền mượn vẫn bị khóa" của lần xác nhận trước vẫn hiện dù hồ sơ đã Bình thường | Kết quả xác nhận lưu trong trạng thái của khối hồ sơ và không có gì xóa nó khi ghi nhận nộp (hai khối là hai thành phần riêng) | Màn đếm số lần ghi nhận nộp thành công; kết quả xác nhận gắn với số lần nộp lúc nhận, có lần nộp mới thì không hiện nữa |
| 2 | D-D33T-02 | SCR-NV-11 | Máy chủ trả `trangThaiQuyenMuon=BINH_THUONG`, `daMoKhoa=false`, `dsLyDoConKhoa=[]` → web hiện "Quyền mượn vẫn bị khóa — Trạng thái: Bình thường" | Banner chỉ phân hai nhánh theo `daMoKhoa` | Thêm nhánh thứ ba: `daMoKhoa=false` và trạng thái máy chủ trả `BINH_THUONG` → tông thông tin, tiêu đề "Quyền mượn đang bình thường". Client chỉ đọc giá trị máy chủ, không tự xét |
| 3 | D-D36T-01 (mới) | SCR-NV-09 (và mọi chỗ dùng CMP-08) | Ô Kết quả kiểm tra "Nguyên vẹn / Hư hỏng / Thiếu phụ kiện / Mất" tràn chữ ra ngoài ô khi cột hẹp | `SegmentedControl` khóa chữ một dòng (`whitespace-nowrap`) và cao cố định `h-control-md` trong lưới cột bằng nhau | Bỏ `whitespace-nowrap`; ô dùng `min-h-control-md`, `min-w-0`, `py-1`, chữ căn giữa. Chữ dài xuống dòng trong ô; ô không thấp hơn trước |

Lỗi #3 do Thịnh thấy khi quay video demo trên bản `next build` + `next start` (Chrome, chia đôi màn hình với cửa sổ chiếu Android), tại bước Nhận trả của luồng mẫu.

## 2. Repro trước/sau

Mỗi lỗi có ca kiểm tự động. Hai ca của NV-11 đã chạy trên mã cũ (`origin/develop` trước PR) và **thất bại**, sau khi sửa thì **đạt**.

| Ca | Tệp | Trước sửa | Sau sửa |
|---|---|---|---|
| D-D33T-01: xác nhận (TAM_KHOA, còn lý do) → ghi nhận nộp BB-000001 → không còn "Quyền mượn vẫn bị khóa" và lý do cũ | `features/quay/bien-ban/ThuPhat.test.tsx` | Không đạt | Đạt |
| D-D33T-02: `BINH_THUONG`/`daMoKhoa=false`/`dsLyDoConKhoa=[]` → "Quyền mượn đang bình thường", không có "vẫn bị khóa" | `features/quay/bien-ban/ThuPhat.test.tsx` | Không đạt | Đạt |
| D-D36T-01: mọi ô của CMP-08 không có `whitespace-nowrap`, có `min-h-control-md` và `min-w-0` | `shared/components/SegmentedControl.test.tsx` | — (ca mới theo lớp CSS) | Đạt |

## 3. Hồi quy

| Kiểm | Kết quả |
|---|---|
| `npm run gen:api` (không lệch `schema.d.ts`) | Đạt |
| `format:check` → `lint` → `typecheck` → `test` → `build` | Đạt (mục 5) |
| Ca cũ của NV-11 (lọc, Làm mới, Ghi nhận đã nộp, E4 409, xác nhận nhận đủ, E2 cấm dài hạn) | Đạt (29/29 trong thư mục `bien-ban`) |
| Ca cũ của NV-09 Kiểm tra nhận trả | Đạt |

## 4. Việc còn lại (không sửa trong D36-T)

| ID | Lý do | Ngày |
|---|---|---|
| B-01 (`next` 16.4.3) | Chưa có quyết định của nhóm giữa 16.4.6 và 16.5.x (câu hỏi đã nêu ở PR #202). Không tự đổi phiên bản | Khi nhóm chốt |
| Chạy lại trên API thật U33T-05 → U33T-07, U33T-11 (NV-11) và bước Nhận trả có cột hẹp (NV-09) | Cần tạo biên bản `CHUA_NOP` và phiếu mượn mới trong giờ quầy; gộp vào retest liên nền tảng | D37 |
| O-D32T-01, O-D31T-01, O-D34T-01, O-D33T-01 | Gate 35 xếp D37 hoặc chờ quyết định | D37 |
| G3, O-D34T-02, O-D32T-02, O-D33T-02 | Phụ thuộc BE/BA | Theo BE/BA |

## 5. Kết quả kiểm chứng

Chạy trong `frontend/web/` ngày 18/12/2026 trên nhánh `fix/web-d36t-loi-gate35` (tách từ `origin/develop` 6638abe):

| Bước | Kết quả |
|---|---|
| `npm run gen:api` | Đạt, `schema.d.ts` không lệch |
| `npm run format:check` | Đạt |
| `npm run lint` | Đạt, 0 cảnh báo |
| `npm run typecheck` | Đạt |
| `npx vitest run` | Đạt, 71 tệp, 889 ca |
| `npm run build` | Lần 1 dừng vì `SecurityFatalError` (B-01, như D35-T ghi); lần 2 đạt. Lỗi này không do thay đổi của D36-T |

## 6. Đề xuất cập nhật cột Theo dõi

- **Trạng thái:** Hoàn thành phần web (3 lỗi); retest API thật chuyển D37.
- **Giờ thực tế:** 3
- **PR/build/test evidence:** PR `fix/web-d36t-loi-gate35`; ca kiểm mục 2.
