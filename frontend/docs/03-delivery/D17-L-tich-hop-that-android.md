# D17-L — Tích hợp thật Android tra cứu, đặt trước và chờ

Cập nhật: 04/12/2026 · Người lập: Long (FE Android) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D17-L; UF-E2E-01, UF-E2E-02; UI-Screens 5.2–5.8; OpenAPI nhóm Sinh viên.

## 1. Môi trường

| Thành phần | Giá trị |
|---|---|
| Mã nguồn | nhánh `feature/uf-e2e-android-tich-hop-that` @ `3f6866c` |
| API | `backend/src/QuanLyMuonTra.Api` chạy cục bộ `http://localhost:5283` (Development, `Scheduler:Bat` tắt, không cấu hình email/storage) |
| CSDL | Supabase môi trường thử (đã được người dùng xác nhận cho phép ghi dữ liệu thật ngày 04/12/2026). Chuỗi kết nối đặt bằng `dotnet user-secrets`, không nằm trong tài liệu |
| Android | emulator Pixel 4, API 29 (`emulator-5554`); bản debug, `API_BASE_URL = http://10.0.2.2:5283/` |
| Công cụ | .NET `9.0.320`, OpenJDK `17.0.20.1`, Gradle wrapper `8.13`, `adb 1.0.41` (`37.0.0-14910828`) |
| Hợp đồng | `app/openapi/openapi.yaml` SHA256 `C9EAE1AE9920E592F742CB7F5BDF07DE88CCC374FA04D4DCEEE70C2678895049`; `backend/docs/04-api/openapi.yaml` SHA256 `1504739AA52F11B62C7CB2C79E1E20BEDFA3D707AB73C156B4A018DEAEF0FF8F` (khác nhau đã biết: ba phản hồi 404 nhóm Quầy) |
| Mốc test Android trước | `tests=671 failures=0 errors=0 skipped=0` |
| Tài khoản thử | NV `nvthu01`; SV1 `24520001`; SV2 `24520000` |
| Dữ liệu ban đầu | Laptop · Phòng Thiết bị A (`019c0000-0000-7000-8000-000000000001`, loại `019c0000-0000-7000-8000-000000000011`): khả dụng `2`; mã thiết bị dùng `TEST-LAP-001` |

Không dùng mock thay kết quả: mọi dòng "Đạt" là phản hồi HTTP thật và/hoặc chữ quan sát trên emulator.

## 2. Kết quả

### 2.1 Hợp đồng phản hồi thô

| Thao tác | HTTP | Thiếu trường bắt buộc | Trường ngoài hợp đồng | Định dạng thời gian | Đánh giá |
|---|---|---|---|---|---|
| `POST /auth/sinh-vien/dang-nhap` (SV1, SV2) | 200 | Không | Không | — | Đạt |
| `POST /auth/nhan-vien/dang-nhap` (NV) | 200 | Không | Không | — | Đạt |
| `GET /sv/toi` (SV1, SV2) | 200 (không token: 401) | Không | Không | `hanThe=2028-12-31` | Đạt |
| `GET /sv/tra-cuu/thiet-bi?kichThuoc=100` | 200 (`trang=0` → 400; `kichThuoc=101` → 400) | Không | Không | — | Đạt |
| `GET /sv/tra-cuu/thiet-bi/{maLoai}?maPhong=...` | 200 | Không | Không | — | Đạt |
| `GET /sv/loai-thiet-bi?kichThuoc=100` | 200 | Không | Không | — | Đạt |
| `GET /sv/phong-thiet-bi?kichThuoc=100` | 200 | Không | Không | — | Đạt |
| `GET /sv/phieu-yeu-cau-muon` | 200 | Không | Không | RFC 3339 UTC `+00:00`, 6 chữ số phần giây (`2026-11-29T03:53:41.532184+00:00`) | Đạt |
| `GET /sv/dang-ky-cho` | 200 | Không | Không | RFC 3339 UTC `+00:00`, 6 chữ số phần giây (`2026-12-04T04:12:20.715753+00:00`) | Đạt |
| `GET /auth/toi` (NV) | 200 | Không | Không | — | Đạt |

### 2.2 Ca trên ứng dụng

| Ca | Màn hình | Thao tác | Kỳ vọng | Quan sát (API và màn hình) | Đánh giá |
|---|---|---|---|---|---|
| C01 | SCR-CM-01 → SCR-SV-01 | Đăng xuất phiên cũ (`24520000`), đăng nhập SV1 (`24520001`) | Vào Trang chủ; lời chào, quyền mượn, số đang mượn khớp `/sv/toi` | `Xin chào, Sinh Viên 24520001`; `Quyền mượn: Bình thường`; `Đang mượn: 0/2 thiết bị` (khớp `/sv/toi`) | Đạt |
| C02 | SCR-SV-02 | Mở tab Tra cứu; gõ `Lap`; đổi lọc `Hết hàng` và `Tất cả`; mở lọc Loại | Danh sách khớp `GET /sv/tra-cuu/thiet-bi`; nguồn lọc đủ như `/sv/loai-thiet-bi`, `/sv/phong-thiet-bi` | Hiện `Laptop · Phòng Thiết bị A · Cơ sở 1 · Còn: 2`, `Máy chiếu · Còn: 1`; gõ `Lap` chỉ còn `Laptop`; `Hết hàng` hiện `Không tìm thấy thiết bị phù hợp`; danh sách Loại khớp `/sv/loai-thiet-bi` (17 loại) | Đạt |
| C03 | SCR-SV-03 | Chạm `Laptop · Phòng Thiết bị A` | Tên loại, phòng·cơ sở, `Số lượng khả dụng`, nút `Đặt trước` khớp `GET /sv/tra-cuu/thiet-bi/{maLoai}?maPhong=` | `Laptop`, `Phòng Thiết bị A · Cơ sở 1`, `Số lượng khả dụng 2`, nút `Đặt trước` (khớp API 200) | Đạt |
| C04 | SCR-SV-14 | Mở tab Hồ sơ | Thông tin cá nhân, hạn thẻ, trạng thái học, quyền mượn, số đang mượn khớp `/sv/toi` | `24520001`, `Sinh Viên 24520001`, `KTPM2024`, `Công nghệ Phần mềm`, `Sinh viên đại học`, `31/12/2028`, `Đang học`, `Bình thường`, `0/2` | Đạt |
| C05 | SCR-SV-04 → SCR-SV-05 → SCR-SV-07 | SV1 gửi phiếu P1 (Laptop ×1, 2 giờ) | Tạo phiếu `CHO_DUYET`, `hanGiuCho` rỗng; SCR-SV-07 hiện `Chờ duyệt` | `P1 = YC-261204-000476`; SCR-SV-07: `Chờ duyệt`, `Chờ nhân viên duyệt trong ngày; chưa giữ chỗ.`, `04/12/2026 11:09`; API `/sv/phieu-yeu-cau-muon` có `YC-261204-000476 CHO_DUYET 2` | Đạt |
| C06 | SCR-SV-04 → SCR-SV-07 → SCR-SV-06 | SV1 gửi tiếp P2 (Laptop ×1, 2 giờ); mở SCR-SV-06 | Danh sách liệt kê P2, P1 mới nhất trước, nhãn `Chờ duyệt`, khớp API | `P2 = YC-261204-000477`; SCR-SV-06 liệt kê `YC-261204-000477` (`Chờ duyệt`) rồi `YC-261204-000476` (`Chờ duyệt`) | Đạt |
| C07 | SCR-SV-06 → SCR-SV-07 | NV duyệt P1 qua API; làm mới và mở P1 | Nhãn `Đã duyệt`, hạn giữ chỗ theo giờ VN (`+7h`), đếm ngược | `thoiDiemDuyet=04:10:32Z`, `hanGiuCho=04:40:32Z` (giữ chỗ 30 phút); app hiện `Đã duyệt`, `Đã giữ chỗ lúc 04/12/2026 11:10`, `Còn lại 29:35`, `Hạn giữ chỗ: 04/12/2026 11:40` | Đạt |
| C08 | SCR-SV-06 → SCR-SV-07 | NV từ chối P2 qua API; làm mới và mở P2 | Nhãn `Từ chối`, hiện `Lý do từ chối` đúng nội dung | App hiện `Từ chối`, `Lý do từ chối`: `Kiểm thử D17-L: từ chối để đối chiếu hiển thị` | Đạt |
| C09 | SCR-SV-02, SCR-SV-03 | Sau khi giao P1 và duyệt P3 (`soLuongKhaDung = 0`), SV1 tra cứu Laptop | Hiện `Hết hàng`, nút `Đăng ký chờ`, ngày dự kiến có sẵn | SCR-SV-02: `Laptop · Hết hàng`; SCR-SV-03: `Số lượng khả dụng 0`, `Hết hàng`, `Ngày dự kiến có sẵn 04/12/2026 13:11`, nút `Đăng ký chờ` | Đạt |
| C10 | DLG-SV-01 → SCR-SV-08 | SV1 chạm `Đăng ký chờ` → `Xem danh sách chờ` | `DK1` `Đang chờ`, `Số thứ tự chờ: 1`, khớp `/sv/dang-ky-cho` | `DK1 = DK-261204-000191`; app: `Đang chờ`, `Số thứ tự chờ: 1`; API: `DANG_CHO`, `soThuTuCho=1`, `hanGiuCho=null` | Đạt |
| C11 | SCR-SV-08 | SV2 đăng ký `DK2` (thứ tự 2), rồi chạm `Rời danh sách` → xác nhận; sau đó đăng ký lại `DK3` | `DK2` chuyển `Đã hủy`, `Đã hủy, không tính vi phạm.`, không thêm vi phạm | `DK2 = DK-261204-000192` (`DA_HUY`, `soThuTuCho=null`), `/sv/vi-pham` SV2 giữ `tongSo=0`; `DK3 = DK-261204-000193` (`Số thứ tự chờ: 2`) | Đạt |
| C12 | API NV + `/sv/*` | NV ghi kết quả `NGUYEN_VEN` cho `PM1` | `PM1` → `DA_TRA`; `DK1` → `DA_THONG_BAO` (+30 phút); `DK3` đánh lại `soThuTuCho=1`; có thông báo `THIET_BI_CHO_SAN_SANG` | `PM1` HTTP 200 `DA_TRA`; `DK1` `DA_THONG_BAO`, `hanGiuCho=04:44:42Z`; `DK3` `DANG_CHO`, `soThuTuCho=1`; SV1 `/sv/thong-bao` có `THIET_BI_CHO_SAN_SANG` (`04:14:43Z`) *(quan sát bổ sung)* | Đạt |
| C13 | SCR-SV-08 | SV1 mở `DK1` (`Đã thông báo`, `Hạn giữ chỗ: 04/12/2026 11:44`), chạm `Từ chối nhận` → xác nhận | `DK1` → `Đã hủy`, không vi phạm; ngay lập tức `DK3` (SV2) → `DA_THONG_BAO` + outbox | App: `DK1` `Đã hủy`, `Đã hủy, không tính vi phạm.`; SV1 `/sv/vi-pham` giữ `tongSo=2`; API: `DK3` `DA_THONG_BAO`, `hanGiuCho=04:46:05Z`, SV2 `/sv/thong-bao` có `THIET_BI_CHO_SAN_SANG` (`04:16:06Z`) *(quan sát bổ sung)* | Đạt |
| C14 | SCR-SV-08 | SV2 mở `DK3` (`Đã thông báo`); gọi API `POST /sv/dang-ky-cho/DK-261204-000193/roi` (200); trên app chạm `Từ chối nhận` → xác nhận | API trả 409; app hiện `Đăng ký đã thay đổi` và tải lại danh sách | App hiện `Đăng ký đã thay đổi` (`Đăng ký này vừa đổi trạng thái hoặc không còn tồn tại. Danh sách đã được tải lại để hiển thị trạng thái mới.`) và tải lại thấy `DK3` `Đã hủy, không tính vi phạm.` | Đạt |

*(Quan sát bổ sung ngoài cổng chính: `GET /sv/phieu-muon` của SV1 sau F1 trả HTTP 200 có `PM-261204-000643`; tab Thông báo SCR-SV-13 của SV2 ở F6 hiển thị `Thiết bị chờ sẵn sàng` kèm hạn `11:46 ngày 04/12/2026`.)*

### 2.3 Phía nhân viên (API thật)

| Thao tác | Yêu cầu | Kết quả | Đánh giá |
|---|---|---|---|
| Danh sách chờ duyệt | `GET /quay/phieu-yeu-cau-muon?trangThai=CHO_DUYET&maPhong=019c0000-0000-7000-8000-000000000001&kichThuoc=100` | 200, thấy `YC-261204-000476` và `YC-261204-000477` | Đạt |
| Kiểm tra điều kiện | `GET /quay/phieu-yeu-cau-muon/YC-261204-000476/kiem-tra` | 200, `duocDuyet=true`, `soLuongKhaDung=2` | Đạt |
| Duyệt P1 | `POST /quay/phieu-yeu-cau-muon/YC-261204-000476/duyet` | 200, `DA_DUYET`, `hanGiuCho=2026-12-04T04:40:32.591032+00:00` | Đạt |
| Từ chối P2 | `POST /quay/phieu-yeu-cau-muon/YC-261204-000477/tu-choi` | 200, `TU_CHOI`, lưu đúng lý do | Đạt |
| Lập phiếu mượn PM1 | `POST /quay/phieu-muon` (`PHIEU_YEU_CAU`, `YC-261204-000476`, `TEST-LAP-001`) | 201, `PM-261204-000643`, `DANG_MUON` | Đạt |
| Duyệt P3 | `POST /quay/phieu-yeu-cau-muon/YC-261204-000478/duyet` | 200, `DA_DUYET`, làm `soLuongKhaDung` Laptop = 0 | Đạt |
| Ghi kết quả trả nguyên vẹn | `POST /quay/phieu-muon/PM-261204-000643/ket-qua-kiem-tra` (`NGUYEN_VEN`) | 200, `DA_TRA`, cấp giữ chỗ FIFO cho `DK1` | Đạt |
| Danh sách chờ tại quầy | `GET /quay/danh-sach-cho?maPhong=...&maLoai=...` | 200, sau F4 có `DK1` + `DK3`; sau F7 `tongSo=0` | Đạt |

## 3. Sai lệch phát hiện

Không phát hiện sai lệch loại (a)–(e) trong phạm vi D17-L; không cần sửa mã Android.

## 4. Dữ liệu thử còn lại

Dữ liệu thử được giữ nguyên (không xóa) trong CSDL thử:
- `P1 = YC-261204-000476` (SV1): đã giao thành `PM1`
- `P2 = YC-261204-000477` (SV1): `TU_CHOI`
- `P3 = YC-261204-000478` (SV2): `DA_DUYET` (giữ chỗ 1 Laptop đến `04/12/2026 11:41` giờ VN; sau đó hết hạn giữ chỗ do Scheduler đang tắt hoặc khi có thao tác quét)
- `PM1 = PM-261204-000643` (SV1, `TEST-LAP-001`): `DA_TRA` (`NGUYEN_VEN`)
- `DK1 = DK-261204-000191` (SV1): `DA_HUY`
- `DK2 = DK-261204-000192` (SV2): `DA_HUY`
- `DK3 = DK-261204-000193` (SV2): `DA_HUY`
- Trạng thái cuối: `Laptop · Phòng Thiết bị A` có `soLuongKhaDung = 1`; `GET /quay/danh-sach-cho` có `tongSo = 0`.

## 5. Việc còn OPEN

| Việc | Cần ai |
|---|---|
| E2E hai giao diện trên RC30 | D30-L (Long, Thịnh) |
| Ca `SV_BI_KHOA_QUYEN_MUON` thật (chưa chạy do thiếu tài khoản SV `TAM_KHOA`) | Tài khoản SV `TAM_KHOA` (Lợi/Khôi) |
| Hình thức thật, bố cục 320/360/412 dp, cỡ chữ 1,3, TalkBack, Android Keystore trên thiết bị | D18-L, D19-L, D29-L |
