# D37-T — Buffer retest liên nền tảng và hoàn tất lỗi còn lại — web NV/QT và shared

Cập nhật: 18/12/2026 · Người lập: Thịnh (FE web)

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D37-T; `D35-T-gate-nghiem-thu-web.md` mục 5; `D36-T-sua-loi-gate35-web.md`; `Frontend-Conventions.md` 3.2, 9–10; `Frontend-Architecture.md` 3.4.

Phạm vi: chạy lại trên API thật các bản sửa D36-T và ca UAT bị ảnh hưởng, đồng bộ hợp đồng API mới của backend, sửa lỗi gate 35 xếp vào D37 còn trong hạn mức.

Quy ước kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn**.

---

## 1. Môi trường và bản dựng

| Mục | Giá trị |
|---|---|
| Ngày chạy | 18/12/2026, 12:15–12:45 (giờ Việt Nam) |
| Web | `next build` + `next start` cổng 3000, nhánh `fix/web-d36t-loi-gate35` (PR #215), Chrome 1366×900 và 1024×800 |
| Backend | .NET 9 cục bộ cổng 5283, CSDL Supabase thử nghiệm |
| Tài khoản | NV `nvthu01`, QT `admin-e2e-d04k`, SV thử `24520001` (không dùng tài khoản SV thật) |
| Giờ quầy | Đang cấu hình 07:00–23:59 cho buổi quay video demo 17/12 (sẽ trả về 17:00) |
| Dữ liệu tạo mới | Phiếu `PM-261218-001846` (`D20V-TB-A1`, `D20V-TB-B1`), biên bản `BB-261218-001238` (450.000 VNĐ, đã nộp); phiếu `PM-261218-001847` (`D20V-TB-D1`), biên bản `BB-261218-001239` (150.000 VNĐ, đã hủy). Không dùng `DEMO-MC-001` (thiết bị quay video) và `TEST-LAP-001` (của người khác) |

## 2. Retest bản sửa D36-T trên API thật

| Ca | Màn | Bước | Kết quả mong đợi | Kết quả |
|---|---|---|---|---|
| R37-01 (D-D36T-01) | SCR-NV-09 | Nhận trả `D20V-TB-A1` → thêm `D20V-TB-B1` vào lần ghi; đo ô Kết quả kiểm tra | Không tràn chữ ở 1366 và 1024 | **Đạt.** 1366: 4 ô rộng 111 px, cao 49 px, không tràn. 1024: ô 70 px, chữ xuống dòng, cao 69 px, không tràn |
| R37-02 | SCR-NV-09 → NV-10 | Ghi Hư hỏng hai thiết bị (khung Nhẹ) → Xem khoản phạt → Lập biên bản | Biên bản `CHUA_NOP`, SV Tạm khóa | **Đạt.** `BB-261218-001238`, 150.000 + 300.000 = 450.000 VNĐ do máy chủ tính; hồ sơ hiện Tạm khóa |
| R37-03 (D-D33T-01, U33T-05→07) | SCR-NV-11 | Xác nhận đã nhận đủ (còn khóa) → banner "vẫn bị khóa" → Ghi nhận đã nộp | Banner cũ biến mất, hồ sơ Bình thường | **Đạt.** Sau khi ghi nhận nộp chỉ còn banner thành công, hồ sơ Bình thường, không còn "Quyền mượn vẫn bị khóa" |
| R37-04 (D-D33T-02, U33T-11) | SCR-NV-11 | SV đã Bình thường → Xác nhận đã nhận đủ | "Quyền mượn đang bình thường", tông thông tin | **Đạt** |
| R37-05 | SCR-NV-11 | Bộ lọc MSSV, Trạng thái, Phòng | Ba nhãn và ô cùng hàng (PR #208) | **Đạt** |

## 3. Ca bị chặn ở gate 35 nay chạy được

| Ca | Màn | Bước | Kết quả |
|---|---|---|---|
| U33T-15 | SCR-QT-10 | Tạo `BB-261218-001239` `CHUA_NOP` (SV Tạm khóa) → QT chọn biên bản → Hủy biên bản → xác nhận | **Đạt.** Hộp xác nhận nêu mã, SV, số tiền và hệ quả; sau khi hủy, chi tiết hiện Đã hủy; máy chủ trả SV `BINH_THUONG`, `dsBienBanChuaNop` rỗng |

## 4. Đối chiếu thay đổi hợp đồng

`backend/docs/04-api/openapi.yaml` trên `develop` (commit `17ef5e2`, sửa O-D32T-02) thêm 409 `DA_DANG_KY_CHO` cho `sinhVienDangKyCho` và mã mới trong enum `MaLoi`. Web chưa chép nên lệch byte với backend.

- Đã chép `openapi.yaml`, chạy `npm run gen:api`; `schema.d.ts` sinh lại, không sửa tay.
- `typecheck` báo bảng `BANG_NHOM_LOI` (`Record<MaLoi, NhomLoi>`) thiếu mã mới, đúng cơ chế đã thiết kế. Đã thêm `DA_DANG_KY_CHO` vào nhóm Nghiệp vụ theo màn hình ở FA 3.4 trước, rồi vào `shared/api/nhomLoi.ts`.
- Endpoint chỉ dành cho sinh viên (Android); web không gọi, không đổi màn hình nào.

## 5. Lỗi sửa trong D37-T

| ID | Màn | Lỗi | Nguyên nhân | Sửa | Ca kiểm |
|---|---|---|---|---|---|
| O-D32T-01 | SCR-NV-13 | Banner "Danh sách đã tải lại" hiện khi bảng còn dữ liệu cũ khoảng 3 giây | `useChuyenLuotMutation` đánh dấu lỗi thời rồi gọi `onThanhCong` ngay, không chờ tải lại | `onSuccess` chờ truy vấn danh sách chờ tải lại xong mới gọi `onThanhCong`; hộp xác nhận vẫn "Đang xử lý" và thao tác vẫn khóa trong lúc chờ | Ca mới trong `DanhSachCho.test.tsx`: tải lại treo → chưa có banner; mở → banner và bảng mới. Mã cũ: Không đạt; sau sửa: Đạt |

## 6. Kết quả kiểm chứng

Chạy trong `frontend/web/` trên nhánh `feat/web-d37t-retest` (xếp chồng trên `fix/web-d36t-loi-gate35`):

| Bước | Kết quả |
|---|---|
| `npm run gen:api` | Đạt; `schema.d.ts` đổi đúng theo `openapi.yaml` mới, chạy lại không lệch |
| `openapi.yaml` web so với backend | Trùng byte |
| `npm run format:check` | Đạt |
| `npm run lint` | Đạt, 0 cảnh báo |
| `npm run typecheck` | Đạt |
| `npx vitest run` | Đạt, 71 tệp, 890 ca |
| `npm run build` | Lần 1 dừng vì `SecurityFatalError` (B-01); lần 2 đạt |

## 7. Danh sách còn mở cho nghiệm thu cuối

| ID | Nội dung | Trạng thái | Cần |
|---|---|---|---|
| B-01 | `next` 16.4.3: 7 advisory, `next build` lần đầu hay dừng vì `SecurityFatalError` | Mở | Nhóm chọn 16.4.6 hay 16.5.x (PR #202) |
| O-D31T-01 | Đo màn trắng sau "Lập phiếu mượn" trên `next build` | Chưa chạy | Một thiết bị Sẵn sàng không thuộc dữ liệu quay video; các thiết bị D20-V vừa dùng đã vào bảo trì. Ghi nhận phụ: trên `next build`, ghi kết quả, lập biên bản, ghi nhận nộp đều hiện "Đang xử lý" 4–9 giây trong hộp xác nhận rồi chuyển kết quả, không có màn trắng |
| O-D33T-01 | Bộ lập lịch cục bộ tắt nên chưa kiểm tự chuyển Quá hạn | Chưa chạy | Khôi hướng dẫn bật `Scheduler:Bat` bằng cấu hình cục bộ |
| O-D34T-01 | NV-14 ghi hoàn thành chưa có bước xác nhận riêng | Chờ quyết định | Long chọn (PR #202) |
| U34T-10 | QT lập quyết định thanh lý | Chưa chạy | Nhóm đồng ý bỏ một thiết bị thử |
| G3 | `GET /quay/bao-tri/dang-mo` | Hợp đồng đã đồng bộ (19/12) | BE thêm ở `bdf66d7`; web đã chép `openapi.yaml` (89 operationId) và sinh lại kiểu. Màn NV-14 chưa dùng endpoint này, làm ở gói riêng rồi chạy lại U34T-09 |
| Bản RC trên Vercel | Kiểm đăng nhập production | Chưa chạy | Địa chỉ backend production |
| Dọn dữ liệu | `D20V-TB-A1`, `-B1`, `-D1` đang bảo trì do ca R37-02 và U33T-15 | Mở | Hoàn thành bảo trì ở NV-14 khi chạy lại U34T |

## 8. Đề xuất cập nhật cột Theo dõi

- **Trạng thái:** Hoàn thành retest bản sửa D36 và U33T-15; đồng bộ hợp đồng; sửa O-D32T-01. Còn mở theo mục 7.
- **Giờ thực tế:** 3
- **PR/build/test evidence:** PR `feat/web-d37t-retest`; mục 2, 3, 5, 6.
