# D32-L — UAT hết hàng, chờ FIFO, nhận lượt và hết hạn — phía Android

Cập nhật: 13/12/2026 · Người lập: Nguyễn Phi Long (FE Android) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D32-L; UF-E2E-02, UF-HT-01 (`User-Flows.md`); `UI-Screens.md` 5.3, 5.7, 5.8, 5.12, 5.13, 5.15; `demo-ui-android/man-hinh.js`; `BusinessRule.md` BR-33…37, 63, 64; `D30-L`, `D31-L`; bằng chứng thô tại `%TEMP%\d32l`.

Quy ước năm mức kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn · Chưa kết luận**. Mọi dòng **Đạt** là quan sát thật trên emulator/API; không dùng fixture hay mock thay thế. Bước S, T, U, V bằng API NV là *tiền điều kiện*, ghi riêng, không tính vào ca Đạt của app.

---

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh làm việc | `test/uf-e2e-02-android-uat-d32l` (tạo từ `HEAD` `d592f673eadb0edf49262f813391e1361163c8a6` trên `test/uf-e2e-01-android-uat-d31l`, có biên bản D31-L) |
| `HEAD` nền | `d592f673eadb0edf49262f813391e1361163c8a6` (`docs(android): biên bản UAT D31-L đặt trước, duyệt, giao và trả đúng hạn`) |
| Commit RC30 | `692773d2878101b8c0b63c2ed813d301f61c052f` |
| Kiểm tra G0 (`merge-base` / `diff`) | Working tree sạch; `git merge-base --is-ancestor 692773d2... HEAD` trả về `ancestor_exit=1` (commit RC30 nằm trên nhánh `chore/dong-ban-android-rc30`); `git diff --stat 692773d2... HEAD -- frontend/android/app/src frontend/android/app/build.gradle.kts frontend/android/app/openapi backend/src` trả về **rỗng** (0 thay đổi mã nguồn). Người dùng đã đồng ý tạo nhánh `test/uf-e2e-02-android-uat-d32l` |
| PowerShell / .NET / JDK | PowerShell `5.1.19041.6456` · .NET `9.0.320` · OpenJDK `17.0.20.1` |
| `adb` | `1.0.41` (Platform-Tools `37.0.0-14910828`) |
| Emulator & API level | `Android SDK built for x86_64` (`emulator-5554`), Android `10` (API `29`) |
| Giờ & múi giờ thiết bị | `Sun Dec 13 12:56:05 +07 2026`, `Asia/Bangkok` (khớp giờ host `2026-12-13 12:56:05 +07:00`, lệch `< 1s`) |
| Backend | Cục bộ `http://localhost:5283` (`dotnet run --project backend\src\QuanLyMuonTra.Api --launch-profile http`, `ASPNETCORE_ENVIRONMENT=Development`, `Scheduler__Bat=true`, `Logging__LogLevel__Microsoft.AspNetCore.Hosting.Diagnostics=Information`, `/health` HTTP `200`, ghi log `Request starting` hoạt động) |
| APK kiểm thử | `%TEMP%\d30l\app-debug-RC30.apk` (dùng lại bản RC30 D30-L), SHA256 `5B20A8760BC6CED84F12DB423465D09947658DFB3CBD4A45562ED1E77426B5E6` |
| SHA256 `openapi.yaml` | `CB5EA486A939519E89F515F38F52607A1CBED6C2B2BE948DCA4618845192094C` |
| Cách thao tác vai trò NV | **Cách A — qua API NV** (`nvthu01`, theo xác nhận của người dùng ở cổng G2) |
| Thư mục bằng chứng (ngoài repo) | `%TEMP%\d32l` (`155` tệp `.png`, `.xml`, `.json`, `.ps1`, `.log`, `U32-14_logcat.txt`; không chứa token/mật khẩu) |

---

## 2. Dữ liệu seed, tài khoản và chứng từ

| Hạng mục | Giá trị |
|---|---|
| Tài khoản SV1 | MSSV `24520001` (`Sinh viên Kiểm thử`, `KTPM2024`, nhóm Đại học, quyền mượn `BINH_THUONG`, tối đa `2` thiết bị) |
| Tài khoản SV2 | MSSV `24520000` (`Sinh Viên 24520000`, `KTPM2024`, nhóm Đại học, quyền mượn `BINH_THUONG`, tối đa `2` thiết bị) |
| Tài khoản NV / QT | `nvthu01` (NV đối ứng qua API) · `admin-e2e-d04k` (đọc tham số G5) |
| Phòng & loại thiết bị | `Phòng Thiết bị A · Cơ sở 1` (`019c0000-0000-7000-8000-000000000001`); `Laptop` (`019c0000-0000-7000-8000-000000000011`, mốc `Còn: 1`); `Máy chiếu` (`019c0000-0000-7000-8000-000000000012`, mốc `Còn: 1`) |
| Mã thiết bị sử dụng | `TEST-LAP-002` (HTTP `200`) · `TEST-MC-001` (HTTP `200`) |
| Baseline cấu hình (G5) | `gioMoCua=07:00:00`, `gioDongCua=17:00:00`, `thoiGianGiuChoPhut=30`, `anHanPhut=15`, `soNgayKhoa=3`, `soGioGiaHanToiDa=2`, `nguongViPham=3`, `soLanDangNhapSaiToiDa=5`. Không thay đổi cấu hình trong phiên |
| Mốc SV1 trước / sau UAT | Trước (G6): `0/2`, `BINH_THUONG`, `dk=1` (`0` hoạt động), `vp=5`, `pm=4`, `tb=15` · Sau (Bước V): `0/2`, `BINH_THUONG`, `dk=2` (`+1`), `vp=5` (`+0`), `pm=5` (`+1`), `tb=16` (`+1`) |
| Mốc SV2 trước / sau UAT | Trước (G6): `0/2`, `BINH_THUONG`, `dk=2` (`0` hoạt động), `vp=2`, `pm=3`, `tb=5` · Sau (Bước V): `0/2`, `BINH_THUONG`, `dk=5` (`+3`), `vp=3` (`+1`), `pm=5` (`+2`), `tb=8` (`+3`) |
| Phiếu mượn dựng nền (Bước S) | `$PML = PM-261213-001487` (`TEST-LAP-002` giao SV2) · `$PMM = PM-261213-001488` (`TEST-MC-001` giao SV1) |
| Đăng ký chờ phát sinh | `$DK1 = DK-261213-000256` (SV1, Laptop) · `$DK2 = DK-261213-000257` (SV2, Laptop) · `$DK3 = DK-261213-000258` (SV2, Máy chiếu) · `$DK4 = DK-261213-000259` (SV2, Máy chiếu, ca U32-13) |
| Phiếu mượn từ danh sách chờ (Bước U) | `$PM2 = PM-261213-001489` (nguồn `$DK2`, `TEST-LAP-002` giao SV2) |
| Hồ sơ bảo trì (U32-13) | `maBaoTri = 01a26e22-6f2a-79db-a19c-298096c20fd3` (`TEST-MC-001`, `BAO_TRI_DINH_KY` → `DUA_VE_SAN_SANG`) |
| Thông báo `THIET_BI_CHO_SAN_SANG` | SV2 (`$DK3`): `01a26e05-a84c-7dd1-ba80-505a71b107e0` · SV1 (`$DK1`): `01a26e05-b68c-7bc1-833b-704b879b656d` · SV2 (`$DK2`): `01a26e0b-e861-7979-934f-21b26aba7a75` · SV2 (`$DK4`): `01a26e22-c919-7c9f-a34d-891b96b0dd8a` |

---

## 3. Dòng thời gian

| Mốc sự kiện | Thời điểm API (UTC) | Giờ VN (`UTC+7`) | Ghi chú |
|---|---|---|---|
| SV1 đăng ký chờ Laptop (`$DK1`) | `2026-12-13T06:05:24.453817+00:00` | `13/12/2026 13:05:24` | `soThuTuCho=1` |
| SV2 đăng ký chờ Laptop (`$DK2`) | `2026-12-13T06:08:46.321073+00:00` | `13/12/2026 13:08:46` | `soThuTuCho=2` (FIFO sau `$DK1`) |
| SV2 đăng ký chờ Máy chiếu (`$DK3`) | `2026-12-13T06:09:23.152201+00:00` | `13/12/2026 13:09:23` | `soThuTuCho=1` (hàng chờ riêng) |
| NV trả Máy chiếu (`$PMM`, Bước T-a) | `2026-12-13T06:09:53+00:00` | `13/12/2026 13:09:53` | Bắt đầu giữ chỗ `$DK3`; thông báo gửi `13:09:54` |
| Hạn giữ chỗ `$DK3` (`$T_HET`) | `2026-12-13T06:39:53.686786+00:00` | `13/12/2026 13:39:53` | `+30 phút` |
| NV trả Laptop (`$PML`, Bước T-b) | `2026-12-13T06:09:57+00:00` | `13/12/2026 13:09:57` | Bắt đầu giữ chỗ `$DK1` (hạn `13:39:57`); `$DK2` lên `stt=1` |
| SV1 từ chối nhận `$DK1` (`U32-08`) | `2026-12-13T06:16:43+00:00` | `13/12/2026 13:16:43` | `$DK1=DA_HUY`; `$DK2=DA_THONG_BAO`, hạn mới `13:46:43` (`06:46:43.277813+00:00`) |
| NV giao Laptop theo `$DK2` (`$PM2`, Bước U) | `2026-12-13T06:17:01.936474+00:00` | `13/12/2026 13:17:01` | Giao trước hạn `13:46:43`; `$DK2=DA_NHAN` |
| Job J4 ghi nhận `$DK3` `HET_HAN` & vi phạm | `2026-12-13T06:40:08.100676+00:00` | `13/12/2026 13:40:08` | Độ trễ job J4 = **`~14.4 giây`** sau `$T_HET` (`13:39:53.69`); trên UI app thấy `HET_HAN` trước `13:40:31` |
| Hoàn thành bảo trì `TEST-MC-001` (`U32-13`) | `2026-12-13T07:11:42` (hạn) | `13/12/2026 13:41:42` | `$DK4` giữ chỗ đến `14:11:42`, sau đó SV2 từ chối nhận |

---

## 4. Tiền điều kiện (API NV) và bảng ca U32-01…U32-14

**Tiền điều kiện (API NV — không tính ca Đạt của app):**
- **Bước S:** `S1` giao `TEST-LAP-002` trực tiếp cho SV2 (`PM-261213-001487`, HTTP `201`, `DANG_MUON`); `S2` giao `TEST-MC-001` trực tiếp cho SV1 (`PM-261213-001488`, HTTP `201`, `DANG_MUON`). Cả `Laptop` và `Máy chiếu` về `soLuongKhaDung=0`.
- **Bước T:** Trả `NGUYEN_VEN` cho `$PMM` (trước) và `$PML` (sau), đều HTTP `200`, `DA_TRA`, kích hoạt giữ chỗ cho `$DK3` và `$DK1`.
- **Bước U:** `kiem-tra-nguon` (`DANG_KY_CHO`, `$DK2`) `hopLe=true`, `kiem-tra-thiet-bi` HTTP `200`, lập phiếu `$PM2` (`PM-261213-001489`, HTTP `201`, `DANG_MUON`).
- **Bước V (dọn cuối):** Trả `NGUYEN_VEN` `$PM2` (HTTP `200`, `DA_TRA`); `Laptop` & `Máy chiếu` về `1`; `quay/danh-sach-cho` phòng A `tongSo=0`; hai SV về `0/2`, `BINH_THUONG`.

| Ca | Màn hình | Cách thao tác | Expected | Actual (quan sát) | Đối chiếu API | Bằng chứng (`%TEMP%\d32l`) | Kết quả |
|---|---|---|---|---|---|---|---|
| `U32-01` | `SCR-SV-01`, `SCR-SV-08` | Android (SV1) | SV-01 hiện `1/2 thiết bị`, `Bình thường`; SV-08 rỗng + nút `Tra cứu thiết bị` | SV-01 hiện `Đang mượn: 1/2 thiết bị`, `Bình thường`. SV-08 hiển thị 1 bản ghi lịch sử cũ `DK-261204-000191` (`Đã hủy`, `Đã hủy, không tính vi phạm.`) do DB dùng chung có sẵn bản ghi `DA_HUY` | `sv/toi` (`1/2`, `BINH_THUONG`); `sv/dang-ky-cho` `tongSo=1` (`DA_HUY`, `0` hoạt động) | `U32-01_sv01.*`, `U32-01_sv08.*`, `U32-01_sv1_toi.json`, `U32-01_sv1_dk.json` | **Đạt** *(có dữ liệu lịch sử cũ)* |
| `U32-02` | `SCR-SV-02`, `SCR-SV-03` | Android (SV1) | SV-02 `Laptop` & `Máy chiếu` `Hết hàng`; SV-03 `0`, `Hết hàng`, ngày dự kiến, chỉ nút `Đăng ký chờ` | SV-02 `Laptop` và `Máy chiếu` đều `Hết hàng`; tìm `Laptop` → mở SV-03 hiện `Số lượng khả dụng: 0`, `Hết hàng`, `Ngày dự kiến có sẵn: 13/12/2026 17:00`, chỉ có nút `Đăng ký chờ` | `sv/tra-cuu/thiet-bi/{maLoaiLap}` HTTP `200`, `soLuongKhaDung=0`, `ngayDuKienCoSan=2026-12-13T10:00:00Z` | `U32-02_sv02.*`, `U32-02_sv02_laptop.*`, `U32-02_sv03.*`, `U32-02_api_sv03.json` | **Đạt** |
| `U32-03` | `DLG-SV-01`, `SCR-SV-08` | Android (SV1) | Bấm `Đăng ký chờ` → DLG-SV-01 `DK-…`, `Đang chờ`, `stt=1`, `30 phút`, `Đóng`/`Xem danh sách chờ`; SV-08 `stt=1`, `Rời danh sách` | DLG-SV-01 hiện `Đã đăng ký chờ`, `DK-261213-000256 · Laptop · Phòng Thiết bị A`, `Đang chờ`, `Số thứ tự chờ: 1`, đoạn giải thích 30 phút, `Đóng` và `Xem danh sách chờ`. SV-08 hiện `Đang chờ`, `Đăng ký: 13/12/2026 13:05`, `Số thứ tự chờ: 1`, `Rời danh sách` | `sv/dang-ky-cho` có `$DK1` (`DANG_CHO`, `soThuTuCho=1`) | `U32-03_dlg.*`, `U32-03_sv08.*`, `U32-03_sv1_dk.json` | **Đạt** |
| `U32-04` | `DLG-SV-01`, `SCR-SV-08` | Android (SV2) | SV2 đăng ký chờ Laptop: `Số thứ tự chờ: 2`; FIFO `$DK1` trước `$DK2` | DLG-SV-01 hiện `DK-261213-000257 · Laptop · Phòng Thiết bị A`, `Số thứ tự chờ: 2`; SV-08 hiện `Số thứ tự chờ: 2` | `quay/danh-sach-cho` phòng A loại Laptop trả `$DK1` (`stt=1`) trước `$DK2` (`stt=2`) | `U32-04_dlg.*`, `U32-04_sv08.*`, `U32-04_sv2_dk.json`, `U32-04_fifo_lap.json` | **Đạt** |
| `U32-05` | `DLG-SV-01`, `SCR-SV-08` | Android (SV2) | SV2 đăng ký chờ Máy chiếu: `stt=1` (hàng riêng); SV-08 liệt kê `$DK3` rồi `$DK2` | DLG-SV-01 hiện `DK-261213-000258 · Máy chiếu · Phòng Thiết bị A`, `Số thứ tự chờ: 1`; SV-08 hiện `$DK3` (`stt=1`) ở trên, `$DK2` (`stt=2`) ở dưới | `danh-sach-cho` Máy chiếu chỉ có `$DK3`; Laptop vẫn `$DK1`, `$DK2` | `U32-05_dlg.*`, `U32-05_sv08.*`, `U32-05_sv2_dk.json`, `U32-05_fifo_mc.json` | **Đạt** |
| `U32-06` | `SCR-SV-08`, `SCR-SV-13` | Android (SV2) | `$DK3` `Đã thông báo`, đếm ngược giảm sau ≥ 1p, `Từ chối nhận`; `$DK2` `stt=1`; SV-13 có thông báo `Thiết bị chờ sẵn sàng`, chạm mở SV-08, Back về SV-13 | SV-13 hiện `Thiết bị chờ sẵn sàng` (`13/12/2026 13:09`, giữ chỗ đến `13:39`); chạm mở SV-08 (Back về SV-13); SV-08 hiện `$DK3` `Đã thông báo`, `Thiết bị đã sẵn sàng`, `Còn lại 26:36` (`13:13:19`) giảm xuống `25:19` (`13:14:36`), `Hạn giữ chỗ: 13/12/2026 13:39`, `Từ chối nhận`; `$DK2` `Đang chờ`, `Số thứ tự chờ: 1` | `T_sv2_dk.json`, `T_sv2_tb.json` (`01a26e05-a84c-7dd1-ba80-505a71b107e0`) | `U32-06_sv13.*`, `U32-06_sv08_1.png`, `U32-06_sv08_2.png` | **Đạt** |
| `U32-07` | `SCR-SV-02`, `SCR-SV-03` | Android (SV2) | Laptop vẫn `Hết hàng` / `0` khi giữ chỗ `$DK1` còn hiệu lực | SV-02 và SV-03 đều hiện `Laptop` `Hết hàng`, `Số lượng khả dụng: 0`, nút `Đăng ký chờ` | `sv/tra-cuu/thiet-bi/{maLoaiLap}` `soLuongKhaDung=0` | `U32-07_sv02.*`, `U32-07_sv03.*`, `U32-07_api_sv03.json` | **Đạt** |
| `U32-08` | `SCR-SV-08`, dialog xác nhận | Android (SV1) | Bấm `Từ chối nhận` → hộp `Từ chối nhận thiết bị?` nêu rõ không tính vi phạm → xác nhận thành `Đã hủy`; SV1 không tăng vi phạm; `$DK2` chuyển `DA_THONG_BAO` | Hộp hiện đúng tiêu đề, tóm tắt `Laptop · Phòng Thiết bị A · Hạn giữ chỗ: 13/12/2026 13:39`, hệ quả không tính vi phạm; sau xác nhận `$DK1` thành `Đã hủy` + `Đã hủy, không tính vi phạm.`, không còn nút | `$DK1` `DA_HUY`; `sv1_vp_tongSo=5` (không đổi); `$DK2` `DA_THONG_BAO` (`hanGiuCho=13:46:43`); SV2 nhận thông báo `01a26e0b-e861-7979-934f-21b26aba7a75` | `U32-08_sv08_truoc.png`, `U32-08_dlg.png`, `U32-08_sv08_sau.*`, `U32-08_*.json` | **Đạt** |
| `U32-09` | `SCR-SV-08`, `SCR-SV-09`, `SCR-SV-10`, `SCR-SV-01` | Android (SV2) | `$DK2` `Đã nhận`, chạm link `Xem lịch sử mượn/trả` → SV-09 `$PM2` `Đang mượn` → SV-10 `TEST-LAP-002` đúng `Lúc giao`; SV-01 `1/2` | SV-08 hiện `$DK2` `Đã nhận`, `Đã nhận thiết bị.`, link `Xem lịch sử mượn/trả`. Chạm đúng `Xem lịch sử mượn/trả` mở thẳng `SCR-SV-09` (`Lịch sử mượn/trả`); trên SV-09 hiện `$PM2` (`Đang mượn`), SV-10 `TEST-LAP-002` đúng chữ có dấu `Kiểm thử D32-L: giao theo danh sách chờ`, SV-01 `1/2 thiết bị` *(lưu ý: ở lần chạy đầu bấm trượt tọa độ do chưa có `uiautomator` lúc đếm ngược; kiểm chứng lại chạm đúng nút trên chính RC30 chuyển sang SV-09 bình thường)* | `$DK2` `DA_NHAN`; `sv/phieu-muon/PM-261213-001489` `DANG_MUON` | `U32-09_sv01.*`, `U32-09_sv08.png`, `U32-09_recheck_sv08.*`, `U32-09_recheck_sau.*`, `U32-09_sv09.*`, `U32-09_sv10.*`, `U32-09_*.json` | **Đạt** |
| `U32-10` | `SCR-SV-08` | Android (SV2, đứng yên chờ) | Trước `$T_HET` không tự thăm dò; tại `$T_HET` hiện `Đang cập nhật` + spinner, tải lại tới `HET_HAN`, không còn nút/đếm ngược | Từ `13:19:55` đến `13:39:41` số dòng log `GET /sv/dang-ky-cho` giữ nguyên `N0=18` (`0` request thêm). Sau `$T_HET` (`13:39:53`), tại `13:39:57` UI hiện `Còn lại Đang cập nhật` + chỉ báo quay tròn; đến `13:40:31` UI chuyển `Hết hạn`, `Quá thời gian giữ chỗ mà chưa nhận; đã ghi 1 vi phạm "Không đến nhận".` + link `Xem vi phạm`. Log tăng từ `N0=18` lên `N1=26` (`+8` dòng = **4 lần** app gọi `GET /sv/dang-ky-cho`, gồm 1 lần `401` tự refresh token) | `$DK3` `HET_HAN`; J4 ghi nhận lúc `13:40:08` (trễ `~14.4s` so với `$T_HET`) | `U32-10_p1..p4.png`, `U32-10_final.*`, `U32-10_api_*.json`, `backend.out.log` | **Đạt** |
| `U32-11` | `SCR-SV-12` | Android (SV2) | Chạm `Xem vi phạm` → SV-12 có 1 dòng mới `Không đến nhận`, `Không có biên bản`, tham chiếu `$DK3`; SV2 `BINH_THUONG` | Chạm `Xem vi phạm` mở SV-12, dòng đầu `Không đến nhận` (`13/12/2026 13:40`, `Học kỳ: HK1-2026`, `Không có biên bản`, `Tham chiếu: DK-261213-000258`); các dòng cũ giữ nguyên | `sv/vi-pham` SV2 `tongSo=3` (G6 `2`, `+1`: `KHONG_DEN_NHAN`, `maDangKy=$DK3`, `maBienBan=null`); `sv/bien-ban-vi-pham` `1` (`+0`); `sv/toi` SV2 `BINH_THUONG`; `sv1` `vp=5` (`+0`) | `U32-11_sv12.*`, `U32-11_sv2_vp.json`, `U32-11_sv2_bb.json`, `U32-11_sv2_toi.json`, `U32-11_sv1_vp.json` | **Đạt** |
| `U32-12` | `SCR-SV-02` | Android (SV2) | Máy chiếu về `Còn: 1`; Laptop vẫn `Hết hàng` | SV-02 hiển thị `Máy chiếu` `Còn: 1`, `Laptop` `Hết hàng` | `sv/tra-cuu/thiet-bi` `Máy chiếu=1`, `Laptop=0` | `U32-12_sv02.*`, `U32-12_tra_cuu.json` | **Đạt** |
| `U32-13` | `SCR-SV-02`, `DLG-SV-01`, `SCR-SV-08` | Android (SV2) + API NV | Tạo bảo trì `TEST-MC-001` → Máy chiếu `0` → SV2 chờ `$DK4` (`stt=1`) → hoàn thành bảo trì `DUA_VE_SAN_SANG` → `$DK4` `DA_THONG_BAO` → SV2 `Từ chối nhận` → Máy chiếu `Còn: 1` | Bảo trì `201`, Máy chiếu về `0`; SV2 tạo `$DK4` (`stt=1`); hoàn thành bảo trì `200` → `$DK4` `DA_THONG_BAO` + thông báo `01a26e22-c919-7c9f-a34d-891b96b0dd8a`; SV2 từ chối nhận `$DK4` thành `DA_HUY` → Máy chiếu về `Còn: 1` | `U32-13_tao_bt.json`, `U32-13_hoan_thanh.json`, `U32-13_sv2_dk1..3.json`, `U32-13_sv2_tb.json`, `U32-13_tc_sau.json` | `U32-13_dlg.*`, `U32-13_sv08_cho.*`, `U32-13_sv08_giucho.png`, `U32-13_sv08_huy.*`, `U32-13_*.json` | **Đạt** |
| `U32-14` | Tổng hợp, `logcat` | Android + log | `logcat` và bằng chứng không rò rỉ token JWT, header xác thực, mật khẩu (`0`) | Kiểm tra `logcat`: tiền tố JWT `=0`, tiền tố header xác thực `=0`; trong bằng chứng `.json`/`.xml`/`.log`: tiền tố JWT `=0`; `MK_SV_NV_logcat=0`, `MK_QT_logcat=0`, `MK_SV_NV_ev=0`, `MK_QT_ev=0`; tổng `155` tệp bằng chứng | Kiểm bằng `Select-String` | `U32-14_logcat.txt` và toàn bộ `%TEMP%\d32l` | **Đạt** |

---

## 5. Đối chiếu với UI demo

| Màn hình | Thành phần demo (`demo-ui-android/man-hinh.js`) | Khớp / Không | Ghi chú |
|---|---|---|---|
| `SCR-SV-02` / `03` | Nhãn `Hết hàng`, `Số lượng khả dụng: 0`, nút `Đăng ký chờ` | Khớp | Dữ liệu thật khác ví dụ demo |
| `DLG-SV-01` | Tiêu đề `Đã đăng ký chờ`, `mã · loại · phòng`, `Đang chờ`, `Số thứ tự chờ`, giải thích 30 phút, `Đóng` / `Xem danh sách chờ` | Khớp | — |
| `SCR-SV-08` | `Đang chờ`, `Đã thông báo` + `Còn lại` + `Hạn giữ chỗ` + `Đến quầy nhận trước hạn.` + `Từ chối nhận`, `Đã nhận`, `Đã hủy`, `Hết hạn` + `Xem vi phạm` | Khớp | Chênh lệch đã biết: app dùng `mm:ss` khi `< 1 giờ` thay vì `HH:mm:ss` (ĐX-DS-13). Phát hiện nhẹ về vùng chạm: `@+id/tlv_lien_ket` trong `item_dang_ky_cho.xml` chưa gắn `style="@style/Widget.Ds.Link"` nên chiều cao vùng chạm chỉ `53px` (~`19dp`) thay vì tối thiểu `48dp` |
| `SCR-SV-12` | `Không đến nhận`, `Không có biên bản`, `Tham chiếu: DK-…` | Khớp | — |
| `SCR-SV-13` | `Thiết bị chờ sẵn sàng`, giờ gửi, nội dung hạn giữ chỗ, chạm mở SV-08 | Khớp | — |

---

## 6. Lỗi và tồn đọng

Không phát hiện lỗi chức năng trên luồng `UF-E2E-02` và `U32-13` (RC30). Chỉ ghi nhận 1 phát hiện tiếp cận/vùng chạm nhẹ để cân nhắc sau đóng băng:

| ID | Ca | Expected vs Actual | Mức | Owner đề xuất | Tiêu đề ticket | Bằng chứng |
|---|---|---|---|---|---|---|
| `T-D32-01` | `U32-09` / `U32-11` | **Expected:** Liên kết `TextLinkView` có vùng chạm tối thiểu `48dp` (`Widget.Ds.Link`). **Actual:** `@+id/tlv_lien_ket` trong `item_dang_ky_cho.xml` chưa gắn `style="@style/Widget.Ds.Link"` nên chiều cao vùng chạm thực tế là `53px` (~`19dp`, `[88,1049][464,1102]`); chạm đúng vào chữ vẫn điều hướng bình thường. | Nhẹ (tồn đọng UI) | Long (FE Android) | `[Android] Bổ sung style Widget.Ds.Link (48dp) cho tlv_lien_ket trên SCR-SV-08` | `U32-10_final.xml`, `item_dang_ky_cho.xml` |

---

## 7. Kết luận

- **Tổng kết 14 ca (`U32-01…U32-14`):** **14 Đạt · 0 Không đạt · 0 Chưa chạy · 0 Bị chặn · 0 Chưa kết luận**.
- **Gate web NV:** **OPEN** (phiên này thao tác NV bằng API NV theo Cách A).
- **Đối chiếu SQL trực tiếp:** **Chưa chạy** (không có quyền truy cập trực tiếp CSDL từ môi trường UAT; đối chiếu qua API).

---

## 8. Tác động lên dữ liệu (CSDL dùng chung)

- **Vi phạm:** SV2 (`24520000`) tăng **+1** vi phạm `KHONG_DEN_NHAN` (`01a26e21-55a4-7b5a-8b6f-4bac9b8eaafb`, tham chiếu `DK-261213-000258`, không biên bản, quyền mượn vẫn `BINH_THUONG`). SV1 không đổi.
- **Đăng ký chờ mới:** `DK-261213-000256` (`DA_HUY`), `DK-261213-000257` (`DA_NHAN`), `DK-261213-000258` (`HET_HAN`), `DK-261213-000259` (`DA_HUY`). Hiện không còn đăng ký chờ nào hoạt động.
- **Phiếu mượn mới:** `PM-261213-001487`, `PM-261213-001488`, `PM-261213-001489` — cả 3 đã trả (`DA_TRA`).
- **Bảo trì mới:** `01a26e22-6f2a-79db-a19c-298096c20fd3` (`TEST-MC-001`, đã hoàn thành `DUA_VE_SAN_SANG`).
- **Cấu hình `tham-so`:** Không thay đổi.

---

## 9. Giới hạn kiểm chứng

- Chạy trên emulator Android API `29` với backend cục bộ (`localhost:5283`), không kiểm trên thiết bị thật hoặc bản release.
- Không kiểm tra nội dung email thật (thuộc D32-K) và chưa kiểm hết hạn giữ chỗ khi dịch vụ Render ngủ.
- Không kiểm tra luồng web NV trên giao diện web (thuộc D32-T / dùng Cách A).

---

## 10. Đề xuất cập nhật cột Theo dõi (`BANG_THEO_DOI_40_NGAY.md`)

*(Đề xuất cho người dùng cập nhật; không sửa `BANG_THEO_DOI_40_NGAY.md` trong PR này)*:
- **Trạng thái D32-L:** `Hoàn thành UAT (14/14 Đạt)`
- **Bằng chứng:** `frontend/docs/03-delivery/D32-L-uat-het-hang-cho-fifo-nhan-luot-het-han-android.md` + `%TEMP%\d32l` (`155` tệp)
