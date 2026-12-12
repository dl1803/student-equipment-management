# D28-K — Bàn giao kiểm xác thực, đồng bộ trường và dữ liệu cá nhân

Ngày kiểm chứng 2026-12-10 (UTC+7). Phạm vi UC-19, UC-14, FR-35, NFR-01, NFR-05, NFR-07. K27 vẫn chờ gate phát hành; kiểm trên API cục bộ build từ `develop`, Supabase #1, scheduler tắt.

## 1. Manifest

| Hạng mục | Giá trị đã xác minh |
|---|---|
| Nhánh / commit | `chore/kiem-xac-thuc-dong-bo-truong`, `HEAD` `4da4269` |
| Môi trường | API `http://localhost:5283`, Supabase #1, `PostgreSQL 17.11 on x86_64-pc-linux-gnu, compiled by gcc (GCC) 15.2.0, 64-bit` |
| Dữ liệu thử | SV `D28K0001`, QT `d28k-qt`, NV `d28k-nv-261210175334`, phòng `D28K-A-261210175334` / `D28K-B-261210175334`, loại `D28K-Loai-261210175334`, thiết bị `D28K-TB-261210175334` |
| Test tự động (Phần 1) | Passed 63 / Failed 0 / Skipped 0, chạy lúc `2026-12-10 17:49:58 +07:00` (2 m 10 s) |

## 2. Kết quả kịch bản thủ công

| Ca | Nội dung | Kết quả | Ghi chú |
|---|---|---|---|
| 4.1 | Baseline nhóm `DAI_HOC`, 8h → 422, 2h → 201 | PASS | `/sv/toi` khớp `DAI_HOC`, `2028-12-31`, `DANG_HOC`, `BINH_THUONG`, tối đa 2; 8h → `422 VUOT_THOI_GIAN_MUON_TOI_DA`; 2h → `201` (P1 `YC-261210-000531`) |
| 4.2 | Chưa đồng bộ trước đăng nhập; làm mới token không đồng bộ | PASS | Sau đổi `CAO_HOC` ở `truong_gia_lap`, `/sv/toi` trước đăng nhập và sau `lam-moi` vẫn là `DAI_HOC` |
| 4.3 | Đăng nhập đồng bộ nhóm; giao dịch mới; P1 không đổi | PASS | Sau đăng nhập `/sv/toi` thành `CAO_HOC` (tối đa 3); 8h → `201` (P2); P1 qua API và md5 DB (`a75835656c16756deb6229000c3cd4a2\|5ec83c47bc14695427af3c25bb097660`) không đổi |
| 4.4 | Hạn thẻ hết hạn (quầy trước/sau đồng bộ; 422 `SV_THE_HET_HAN`; đọc lịch sử) | PASS | Quầy quét thẻ trước đồng bộ `hopLe=True`; sau SV đăng nhập `/sv/toi` và quầy đều `hopLe=False`; gửi yêu cầu → `422 SV_THE_HET_HAN`; `GET /api/v1/sv/phieu-yeu-cau-muon` → `200` (`tongSo=2`) |
| 4.5 | Trạng thái học (422 `SV_KHONG_CON_THEO_HOC`; khôi phục) | PASS | `THOI_HOC` → `422 SV_KHONG_CON_THEO_HOC`; khôi phục `DANG_HOC` và đăng nhập lại → `201` |
| 4.6 | Quyền mượn `TAM_KHOA`/`CAM_MUON_DAI_HAN` không bị ghi đè | PASS | Cả 2 trạng thái giữ nguyên sau đồng bộ dù `lop` cập nhật (`D28K-TAM_KHOA`, `D28K-CAM_MUON_DAI_HAN`); gửi yêu cầu → `422 SV_BI_KHOA_QUYEN_MUON`; đã trả `BINH_THUONG` |
| 4.7 | Làm mới/dùng lại token/đăng xuất SV | PASS | Làm mới lần 1 → `200`; dùng lại token cũ → `401 CHUA_XAC_THUC`; token mới bị thu hồi cả chuỗi → `401 CHUA_XAC_THUC`; đăng xuất → `204`; làm mới sau đăng xuất → `401 CHUA_XAC_THUC` |
| 4.8 | Thu hồi quyền phòng NV có hiệu lực ngay | PASS (theo `openapi.yaml`) | Trước thu hồi phòng A: `dsPhong=2`, danh sách quầy phòng A `tongSo=3`, `/kiem-tra` `200`. Ngay sau thu hồi phòng A: `/auth/toi` `dsPhong=1`, `GET /api/v1/quay/phieu-yeu-cau-muon?maPhong=...` trả `200` rỗng (`tongSo=0`, đúng `openapi.yaml` dòng 918: "`maPhong` ngoài quyền cho kết quả rỗng"), `GET /api/v1/quay/phieu-yeu-cau-muon/YC-261210-000531/kiem-tra` trả `403 PHONG_CHUA_CAP_QUYEN`. Thu hồi hết: phòng B trả `200` rỗng; đã cấp lại A+B |
| 4.9 | Khóa NV: JWT cũ, làm mới, đăng nhập, mở khóa | PASS | Khóa → `200`; JWT cũ `/auth/toi` → `403 TAI_KHOAN_BI_KHOA`; làm mới → `401 CHUA_XAC_THUC`; đăng nhập → `403 TAI_KHOAN_BI_KHOA`; khóa lần hai → `409 TRANG_THAI_KHONG_HOP_LE`; mở khóa → `200`; refresh token cũ vẫn `401`; đăng nhập lại → `200` |
| 4.10 | Nhóm mới chưa có quy định mượn chung (K-136) | Đã tái hiện lỗi (`HTTP 500`, OPEN) | Cả `GET /api/v1/sv/toi` và `POST /api/v1/sv/phieu-yeu-cau-muon` trả HTTP `500` (không có `maLoi`) khi SV thuộc `D28K_NHOM_MOI`, làm SV mất quyền truy cập 2 luồng chính; đã dọn nhóm thử và đưa SV về `DAI_HOC`. Ghi nhận OPEN theo K-136 |
| 4.11 | Lịch sử chứng từ không giảm; ảnh chứng từ | PASS (lịch sử) / BLOCKED một phần (ảnh) | `phieu_yeu_cau_muon=3`, `phieu_muon=0`, `dang_ky_cho=0`, `anh_chung_tu=0`; rà `backend/src/Modules/SinhVien` xác nhận chỉ ghi `sinh_vien.*`. Ảnh: chưa kiểm dữ liệu thật (thuộc luồng E2E D28-V) |

## 3. Phát hiện / lỗi

| Mã | Mô tả | Mức | Chủ | Trạng thái |
|---|---|---|---|---|
| K-136 | Nhóm `D28K_NHOM_MOI` do trường cấp chưa có quy định mượn chung (`quy_dinh.quy_dinh_muon`, `ma_loai IS NULL`) gây HTTP `500` ở `/api/v1/sv/toi` và `POST /api/v1/sv/phieu-yeu-cau-muon`, làm SV mất quyền truy cập hai luồng chính | P1 (Cao) | Nhóm / Khôi | OPEN (đã tái hiện ở ca 4.10; chờ nhóm chốt cách bảo đảm nhóm có quy định mượn trước khi áp dụng cho SV) |

## 4. Client (Android/web bản D27)

| Client | Build | Kết quả | Trạng thái |
|---|---|---|---|
| Android | Nhánh `test/anh-ky-mat-mang-write-da-phat-android`, commit `bc0d289` (SHA256 `app-debug.apk`: `D8989DE60A2E8FEB5871F6D6BC11F4A19C96BD309D9986DA9288F7ED627B665B`), emulator `Pixel_4` (API 29), Long thực hiện | Đạt 4/4 bước trên `D28K0001`: (1) Baseline `DAI_HOC` `0/2` thiết bị, hạn thẻ `31/12/2028`; (2) Đồng bộ `CAO_HOC` `0/3` thiết bị sau đăng nhập lại và gửi phiếu 8h thành công (`YC-261210-000535`); (3) Hạn thẻ `2026-12-09` hiển thị lý do `SV_THE_HET_HAN` và chặn gửi phiếu trên `SCR-SV-05`; (4) Khôi phục `31/12/2028` + `TAM_KHOA` hiển thị chế độ tạm khóa và chặn đặt trước kèm hướng dẫn mở khóa | Đã quan sát (PASS) |
| Web | `develop @ afce93b` (chạy cục bộ `http://localhost:3000` trỏ API `http://localhost:5283`, gói `D27-T` QT-12 chưa làm) | Đạt 3/3 ca: (1) Quét thẻ `D28K0001` ở `/nv/giao-thiet-bi/the` hiển thị `Hợp lệ` (`31/12/2028`), sau đồng bộ hết hạn hiển thị `Không hợp lệ — Thẻ sinh viên đã hết hạn.` (`09/12/2026`); (2) Thu hồi phòng A và bấm `Làm mới` mất ngay phiếu phòng A, thu hồi hết phòng hiển thị ngay `Bạn chưa được cấp quyền phòng thiết bị nào; liên hệ quản trị viên`; (3) Khóa NV: request kế tiếp trả `403 TAI_KHOAN_BI_KHOA`, web tự xóa phiên và đưa về `/dang-nhap` | Đã quan sát (PASS) |

## 5. OPEN / chưa kiểm

- J8 trong scheduler thật trên Render: chưa kiểm (K-134), làm sau cửa sổ k6 khi candidate K27 Live.
- Ảnh chứng từ bằng dữ liệu thật: chưa kiểm (thuộc E2E D28-V).
- Client D27: Android D27 (`bc0d289`) và Web (`develop @ afce93b`) đều đã quan sát PASS; riêng gói `D27-T` (QT-12 Báo cáo) chưa làm ở phía web.
- Nhóm mới chưa có quy định mượn chung: đã tái hiện lỗi HTTP `500` ở ca 4.10 (làm SV mất quyền truy cập `/sv/toi` và `POST /sv/phieu-yeu-cau-muon`), vẫn OPEN chờ nhóm chốt cách bảo đảm nhóm có quy định mượn trước khi áp dụng cho sinh viên (K-136).

