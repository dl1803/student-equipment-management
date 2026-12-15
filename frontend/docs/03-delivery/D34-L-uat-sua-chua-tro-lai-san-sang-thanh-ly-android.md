# D34-L — UAT sửa chữa, trở lại sẵn sàng và thanh lý — phía Android

Cập nhật: 15/12/2026 · Người lập: Nguyễn Phi Long (FE Android) · Thực thi: Antigravity

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D34-L; UF-E2E-04 (`User-Flows.md` mục 9); `UI-Screens.md` 5.2–5.3, 5.8–5.10, 5.12–5.14, 7.5–7.9; `demo-ui-android/man-hinh.js`; `backend/docs/01-requirements/BusinessRule.md` BR-18, BR-71–73; `D30-L`, `D31-L`, `D32-L`, `D33-L`, `D34-T`; bằng chứng thô tại `%TEMP%\d34l`.

Quy ước năm mức kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn · Chưa kết luận**. Mọi dòng **Đạt** là quan sát thật trên emulator/API/lệnh kiểm chứng; không dùng fixture hay mock. Các bước bằng API NV/QT là *tiền điều kiện*, ghi riêng, không tính vào ca Đạt của Android.

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh làm việc | `test/uf-e2e-04-android-uat-d34l` (tạo từ `HEAD` `36b42c9e382e5e90a809051d3114314ee07a275b` trên `test/uf-e2e-03-android-uat-d33l`, theo đồng ý người dùng) |
| Kiểm tra P1 (`merge-base`/`diff`) | `merge-base --is-ancestor`: `ancestor_exit=1` (như D32-L/D33-L); `git diff --stat 692773d2... HEAD -- frontend/android/app/src frontend/android/app/build.gradle.kts frontend/android/app/openapi backend/src`: **rỗng** |
| Commit RC30 | `692773d2878101b8c0b63c2ed813d301f61c052f` (ghi nhận từ D30-L: cổng RC30 Android đang **KHÔNG ĐẠT**, tồn đọng ngoài phạm vi D34-L) |
| APK kiểm thử | `%TEMP%\d30l\app-debug-RC30.apk`, SHA-256 `5B20A8760BC6CED84F12DB423465D09947658DFB3CBD4A45562ED1E77426B5E6` (khớp D30-L) |
| Backend | `http://localhost:5283`, `ASPNETCORE_ENVIRONMENT=Development`, `Scheduler__Bat=true`, `/health` `200 Healthy`, CSDL Supabase test dùng chung |
| Supabase Storage (`AnhOK`) | `AnhOK = false` (`dotnet user-secrets list` chưa có `Supabase:Url` và `Supabase:ServiceRoleKey`; các bước/phần kiểm ảnh ghi **Bị chặn**) |
| Emulator | `Android SDK built for x86_64` (`emulator-5554`), API level `29`, múi giờ `Asia/Bangkok` (UTC+7, khớp giờ máy chủ) |
| Công cụ | PowerShell `5.1.19041.6456`, `adb` `Android Debug Bridge version 1.0.41`, `dotnet` `9.0.320`, `node` `v24.14.0`, `npm` `11.9.0`, `git` `2.51.0.windows.1`, script `d34l-helpers.ps1` |
| Thao tác NV/QT | **Cách A**: qua API (`nvthu01`, `admin-e2e-d04k`); gate thao tác NV/QT qua giao diện web: **OPEN** |
| Phương án P9 (thanh lý) | **B1**: tạo loại riêng `D34L Loại thử` và thiết bị riêng `D34L-TB-001` tại Phòng Thiết bị A; sau thanh lý ngưng sử dụng loại |
| Phối hợp CSDL (P6) | Đồng đội không chạy UAT cùng lúc |
| Khung giờ chạy thật | `16:54:57`–`17:44:20` giờ VN (`15/12/2026`) |

## 2. Dữ liệu seed, tài khoản và chứng từ

- **Tài khoản:**
  - `SV1` (`24520001`, người chờ Phần A & người mượn Phần B trên Android): đầu `BINH_THUONG`, `0/2`, `hopLe = True`; cuối `BINH_THUONG`, `0/2`. Mốc đếm đầu `pm=12, bb=6, vp=10, tb=26, dk=5`; cuối `pm=13, bb=6, vp=10, tb=27, dk=6`.
  - `SV2` (`24520000`, người mượn Phần A chỉ qua API): đầu `BINH_THUONG`, `0/2`, `hopLe = True`; cuối `BINH_THUONG`, `0/2`. Mốc đếm đầu `pm=8, bb=2, vp=4, tb=13, dk=5`; cuối `pm=9, bb=2, vp=4, tb=13, dk=5`.
  - Nhân viên quầy: `nvthu01`; Quản trị: `admin-e2e-d04k`.
- **Phòng & loại/thiết bị:**
  - Phòng Thiết bị A (`019c0000-0000-7000-8000-000000000001`, `Cơ sở 1`).
  - `Laptop` (`019c0000-0000-7000-8000-000000000011`): đầu `soLuongKhaDung = 1`, cuối `1`. Thiết bị `TEST-LAP-002`: đầu `SAN_SANG`, cuối `SAN_SANG`. (`TEST-LAP-001` đang ở `cho-tiep-nhan-sua-chua` từ `PM-261209-001269` không thuộc phiên này, giữ nguyên.)
  - `Máy chiếu` (`019c0000-0000-7000-8000-000000000012`, đối chứng): đầu `1`, cuối `1`.
  - Loại riêng Phần B: `D34L Loại thử` (`01a27940-91c5-7e19-884a-763719fa7830`, hãng `UAT`, cuối `ngungSuDung = True`); thiết bị riêng `D34L-TB-001` (`Thiết bị thử D34L`, giá trị `1.000.000`, cuối `DA_THANH_LY`).
- **Khung phạt & tham số hệ thống:**
  - Khung phạt `Nhẹ`: `d51ca9ed-9aef-4d34-b5ff-e98d2f50f259` (`15.00%`, `dangSuDung = True`).
  - Tham số gốc: `gioMoCua = 07:00:00`, `gioDongCua = 17:00:00`, `thoiGianGiuChoPhut = 30`, `anHanPhut = 15`, `soNgayKhoa = 3`. (Do chạy sát/ngoài giờ đóng cửa lúc `16:55`–`17:17`, được người dùng đồng ý tạm đặt `00:00:00`–`23:59:00` và đã khôi phục nguyên trạng ở `Z1`.)
- **Chứng từ phát sinh:**
  - `$pmA`: `PM-261215-001592` (SV2, `TEST-LAP-002`, `DA_TRA`, `HU_HONG`, giao `17:20:26`, hẹn trả `22:20:26`).
  - `$dk`: `DK-261215-000270` (SV1, `Laptop` Phòng A, đăng ký `17:21`, chuyển `DA_THONG_BAO` lúc `17:23:42`, cuối `DA_HUY` do từ chối nhận).
  - `$maBaoTri` (Phần A): `01a27939-d35b-7074-933e-1289cff6e51a` (`SUA_CHUA`, hoàn thành `DUA_VE_SAN_SANG`).
  - `$pmB`: `PM-261215-001593` (SV1, `D34L-TB-001`, `DA_TRA`, `HU_HONG`, giao `17:31:01`, hẹn trả `22:31:01`, trả thực tế `17:32:11`).
  - `$maBaoTriB` (Phần B): `01a27943-06ac-79ad-98fa-d44510037408` (`SUA_CHUA`, hoàn thành `DE_XUAT_THANH_LY`).
  - `maQuyetDinh`: `QD-261215-000474` (`D34L-TB-001` → `DA_THANH_LY`).

## 3. Dòng thời gian

| Giờ VN | Bước | Sự kiện / kết quả |
|---|---|---|
| `16:54:57` | `S0` | Hoàn tất đọc baseline; kiểm tra cổng `G-A`, `G-B` đạt |
| `17:17:58` | `S0` (giờ quầy) | Sau xác nhận người dùng, đặt tạm `gioMoCua=00:00:00`, `gioDongCua=23:59:00` |
| `17:19:40` | `A0` (`U34-01`) | Đăng nhập SV1 trên emulator, chụp mốc gốc SV-01, SV-14, SV-02 |
| `17:20:26` | `A1`–`A2` | Giao `PM-261215-001592` (`TEST-LAP-002`) cho SV2; quan sát `U34-02` (`Hết hàng`, hạn `15/12/2026 22:20`) |
| `17:21:15` | `A3`–`A5` | SV1 đăng ký chờ `DK-261215-000270` (`U34-03`); NV trả `HU_HONG` (`A4`); quan sát `U34-04` |
| `17:22:30` | `A6` | NV tiếp nhận sửa chữa `01a27939-...`; quan sát `U34-05` |
| `17:23:43` | `A7` | NV hoàn thành `DUA_VE_SAN_SANG`; `DK-261215-000270` sang `DA_THONG_BAO` (hạn giữ chỗ `17:53:42`) |
| `17:24:00`–`17:26:50` | `A8` | Chụp `U34-06` (`29:48` → `28:33`), `U34-07` (`SV-13` → `SV-08` → Back) |
| `17:29:00` | `A9`–`A10` | SV1 từ chối nhận `DK-261215-000270` (`U34-08`, hoàn tất trong ~5 phút 17 giây < 20 phút); quan sát `U34-09` |
| `17:30:10` | `B1a`–`B3` | Tạo `D34L Loại thử` & `D34L-TB-001` (`U34-10`); giao `PM-261215-001593` cho SV1 (`U34-11`) |
| `17:32:11` | `B4`–`B7` | Trả `HU_HONG` (`U34-12`); tiếp nhận & hoàn thành `DE_XUAT_THANH_LY` (`U34-13`) |
| `17:33:50` | `B8`–`B10` | Lập `QD-261215-000474`; quan sát `U34-14..16` (kể cả `force-stop` mở lại); ngưng loại D34L (`U34-17`) |
| `17:36:30`–`17:44:20` | `C1`–`C2`, `Z1`–`Z4` | Chạy hồi quy QT05–09; khôi phục tham số gốc (`True`); kiểm tra `Z2`, `Z3` (`Test-Leak` sạch) |

## 4. Tiền điều kiện (API NV/QT), bảng ca U34-01…18 và hồi quy R34-01…09

### 4.1 Tiền điều kiện (API NV/QT)

| Mã | Bước | Kết quả thật | Bằng chứng (`%TEMP%\d34l`) |
|---|---|---|---|
| `S0` | Đặt tạm `gioMoCua=00:00:00`, `gioDongCua=23:59:00` | HTTP 200 | `S0_put_tham_so_tam.json` |
| `A1` | Giao `TEST-LAP-002` cho SV2 (`PM-261215-001592`) | HTTP 201, `DANG_MUON`, hạn `15/12/2026 22:20` VN | `A1_kiem_tra_nguon.json`, `A1_ktb.json`, `A1_lap_phieu.json` |
| `A4` | Đọc lại phiếu & trả `TEST-LAP-002` kết quả `HU_HONG` (`Nhẹ`) | HTTP 200, `DA_TRA`; SV2 không tăng `bb`/`vp` (`2`/`4`) | `A4_pm_truoc.json`, `A4_tra_hu_hong.json`, `A4_sv2_bb.json`, `A4_sv2_vp.json` |
| `A6` | Tiếp nhận sửa chữa `TEST-LAP-002` (`SUA_CHUA`) | HTTP 201, `maBaoTri=01a27939-d35b-7074-933e-1289cff6e51a` | `A6_cho_tiep_nhan.json`, `A6_lap_bao_tri.json` |
| `A7` | Hoàn thành bảo trì `DUA_VE_SAN_SANG` | HTTP 200; `$dk` → `DA_THONG_BAO` (hạn `17:53:42`); thông báo mới `THIET_BI_CHO_SAN_SANG`; khả dụng Laptop `0` | `A7_hoan_thanh.json`, `A7_sv1_dk.json`, `A7_sv1_tb.json`, `A7_ct_laptop.json` |
| `B1a` | QT tạo `D34L Loại thử` & `D34L-TB-001` tại Phòng A | HTTP 201 loại `01a27940-...`; HTTP 201 thiết bị `SAN_SANG` | `B1_tao_loai.json`, `B1_tao_thiet_bi.json` |
| `B2` | Giao `D34L-TB-001` cho SV1 (`PM-261215-001593`) | HTTP 201, `DANG_MUON`, hạn `15/12/2026 22:31` VN | `B2_kiem_tra_nguon.json`, `B2_ktb.json`, `B2_lap_phieu.json` |
| `B4` | Đọc lại phiếu & trả `D34L-TB-001` kết quả `HU_HONG` | HTTP 200, `DA_TRA`, trả thực tế `17:32:11` VN | `B4_pm_truoc.json`, `B4_tra_hu_hong.json` |
| `B6` | Tiếp nhận & hoàn thành `DE_XUAT_THANH_LY` | HTTP 201 `01a27943-...`; HTTP 200; `cho-quyet-dinh` có `D34L-TB-001` (`giaTriHienHanh=1000000`) | `B6_cho_tiep_nhan.json`, `B6_lap_bao_tri.json`, `B6_hoan_thanh_thanh_ly.json`, `B6_cho_quyet_dinh.json` |
| `B8` | QT lập quyết định thanh lý `D34L-TB-001` | HTTP 201 `QD-261215-000474`; `cho-quyet-dinh` về `0`; `D34L-TB-001` thành `DA_THANH_LY` | `B8_quyet_dinh.json`, `B8_cho_quyet_dinh_sau.json`, `B8_thiet_bi.json` |
| `B10` | QT ngưng sử dụng `D34L Loại thử` | HTTP 200, `ngungSuDung = True` | `B10_ngung_loai.json` |
| `Z1` | Khôi phục `gioMoCua` (`07:00:00`) & `gioDongCua` (`17:00:00`) | HTTP 200; so khớp baseline = `True` | `Z1_put_tham_so_goc.json`, `Z1_tham_so_sau.json` |

### 4.2 Bảng ca Android (`U34-01`…`U34-18`)

| Ca | Màn hình | Kỳ vọng | Quan sát nguyên văn (Actual) | Bằng chứng (`%TEMP%\d34l`) | Kết quả |
|---|---|---|---|---|---|
| `U34-01` | SV-01, SV-14, SV-02 | SV1 `Bình thường` `0/2`; SV-02 khớp `S0_tra_cuu.json` | SV-01: `Bình thường`, `Đang mượn: 0/2 thiết bị`; SV-14: `Trạng thái quyền mượn Bình thường`, `0/2`; SV-02: hiển thị danh sách thiết bị đúng `S0` | `U34-01_SV01.png/.xml`, `U34-01_SV14.png/.xml`, `U34-01_SV02.png/.xml`, `U34-01_SV02_phongA.png/.xml` | Đạt |
| `U34-02` | SV-02, SV-03 | Laptop `Hết hàng`, Máy chiếu `Còn: 1`; SV-03 `0`, `15/12/2026 22:20`, nút `Đăng ký chờ` | SV-02: `Laptop \| Phòng Thiết bị A · Cơ sở 1 \| Hết hàng`, `Máy chiếu \| Phòng Thiết bị A · Cơ sở 1 \| Còn: 1`; SV-03: `Số lượng khả dụng \| 0 \| Hết hàng \| Ngày dự kiến có sẵn \| 15/12/2026 22:20 \| Đăng ký chờ` (khớp oracle) | `U34-02_SV02.png/.xml`, `U34-02_SV03.png/.xml`, `U34-02_ct_laptop.json` | Đạt |
| `U34-03` | SV-03, DLG-SV-01, SV-08 | DLG-SV-01 `Đã đăng ký chờ`, `DK-…`, STT `1`, `30 phút`; SV-08 `Đang chờ`, `Rời danh sách`; khớp API | DLG: `Đã đăng ký chờ \| DK-261215-000270 · Laptop · Phòng Thiết bị A \| Đang chờ \| Số thứ tự chờ: 1 \| … (mặc định 30 phút). \| Đóng \| Xem danh sách chờ`; SV-08: `Laptop · Phòng Thiết bị A \| Đang chờ \| Đăng ký: 15/12/2026 17:21 \| Số thứ tự chờ: 1 \| Rời danh sách`; khớp `sv/dang-ky-cho` & `quay/danh-sach-cho` | `U34-03_DLG.png/.xml`, `U34-03_SV08.png/.xml`, `U34-03_sv1_dk.json`, `U34-03_quay_dsc.json` | Đạt |
| `U34-04` | SV-02, SV-03, SV-08, SV-13 | Sau trả `HU_HONG`: Laptop `0` `Hết hàng`, `Chưa có ngày dự kiến` (oracle `null`), SV-08 vẫn `Đang chờ`, SV-13 không có thông báo mới | SV-02: Laptop `Hết hàng`, Máy chiếu `Còn: 1`; SV-03: `0`, `Hết hàng`, `Chưa có ngày dự kiến`, `Đăng ký chờ`; SV-08: vẫn `Đang chờ`, STT `1`; SV-13: mới nhất vẫn `15/12/2026 03:47` | `U34-04_SV02.png/.xml`, `U34-04_SV03.png/.xml`, `U34-04_SV08.png/.xml`, `U34-04_SV13.png/.xml`, `U34-04_ct_laptop.json` | Đạt |
| `U34-05` | SV-02, SV-03, SV-08 | Sau tiếp nhận sửa chữa: không đổi so với `U34-04`, không cấp lượt | SV-02: Laptop `Hết hàng`; SV-03: `0`, `Chưa có ngày dự kiến`; SV-08: vẫn `Đang chờ`, STT `1` (khớp oracle) | `U34-05_SV02.png/.xml`, `U34-05_SV03.png/.xml`, `U34-05_SV08.png/.xml`, `U34-05_ct_laptop.json` | Đạt |
| `U34-06` | SV-08, SV-02, SV-03 | Sau `DUA_VE_SAN_SANG`: SV-08 `Đã thông báo`, `Thiết bị đã sẵn sàng`, hạn `15/12/2026 17:53`, đếm ngược giảm, nút `Từ chối nhận`; SV-02/03 khớp `A7_ct_laptop.json` (`0`) | SV-08 `t1`: `Đã thông báo`, `Thiết bị đã sẵn sàng`, `Còn lại 29:48`, `Hạn giữ chỗ: 15/12/2026 17:53`, `Từ chối nhận`; `t2` (+62s thực tế): `Còn lại 28:33` (giảm); SV-02: Laptop `Hết hàng`; SV-03: `0`, `Chưa có ngày dự kiến` (khớp giữ chỗ) | `U34-06_SV08_t1.png`, `U34-06_SV08_t2.png`, `U34-06_SV02.png/.xml`, `U34-06_SV03.png/.xml`, `A7_sv1_dk.json`, `A7_ct_laptop.json` | Đạt |
| `U34-07` | SV-13 → SV-08 | Thông báo `Thiết bị chờ sẵn sàng` (`15/12/2026 17:23`); chạm → SV-08; Back → SV-13 | SV-13: `Thiết bị chờ sẵn sàng \| 15/12/2026 17:23 \| Thiết bị Laptop bạn đăng ký chờ đã sẵn sàng. Thiết bị được giữ chỗ đến 17:53 ngày 15/12/2026…`; chạm → mở SV-08 (`26:54`); Back → về SV-13 | `U34-07_SV13.png/.xml`, `U34-07_SV08.png`, `U34-07_after_back.png/.xml`, `A7_sv1_tb.json` | Đạt |
| `U34-08` | SV-08 | Hộp xác nhận `Từ chối nhận thiết bị?` đúng nội dung; xác nhận → `Đã hủy`, `Đã hủy, không tính vi phạm.`; `vp` không tăng | Hộp thoại: `Từ chối nhận thiết bị? \| Laptop · Phòng Thiết bị A · Hạn giữ chỗ: 15/12/2026 17:53 \| Lượt giữ chỗ sẽ chuyển cho người kế tiếp trong danh sách. Từ chối nhận không tính vi phạm. \| Hủy \| Từ chối nhận`; sau xác nhận: `Đã hủy \| Đăng ký: 15/12/2026 17:21 \| Đã hủy, không tính vi phạm.`; API `$dk=DA_HUY`, `vp tongSo=10` (không tăng) | `U34-08_DLG.png`, `U34-08_SV08.png/.xml`, `A9_sv1_dk.json`, `A9_sv1_vp.json` | Đạt |
| `U34-09` | SV-02, SV-03, SV-01, SV-14 | Sau từ chối: Laptop khả dụng `1`, nút `Đặt trước`; SV1 `Bình thường` `0/2`; `quay/danh-sach-cho` về `0` | SV-03: `Số lượng khả dụng \| 1 \| Đặt trước`; SV-01: `Bình thường`, `Đang mượn: 0/2 thiết bị`; SV-14: `Bình thường`, `0/2`; API khả dụng `1`, `ds_cho=0` (Ghi chú: ở `U34-09_SV02` khi mới chuyển tab chưa kéo làm mới, thẻ `Laptop` vẫn hiện cache `Hết hàng` trước khi vào SV-03) | `U34-09_SV02.png/.xml`, `U34-09_SV03.png/.xml`, `U34-09_SV01.png/.xml`, `U34-09_SV14.png/.xml`, `A10_ct_laptop.json`, `A10_quay_dsc.json` | Đạt |
| `U34-10` | SV-02, SV-03 | Loại riêng `D34L Loại thử` hiện `Còn: 1`; SV-03 `1`, nút `Đặt trước` | SV-02: `D34L Loại thử · UAT \| Phòng Thiết bị A · Cơ sở 1 \| Còn: 1`; SV-03: `D34L Loại thử \| UAT · Phòng Thiết bị A · Cơ sở 1 \| Số lượng khả dụng \| 1 \| Đặt trước` | `U34-10_SV02.png/.xml`, `U34-10_SV03.png/.xml`, `U34-10_ct_d34l.json` | Đạt |
| `U34-11` | SV-09, SV-10, SV-01, SV-02 | SV-01 `1/2`; SV-02 `D34L` `Hết hàng`; SV-09 `$pmB` `Đang mượn` `· 1 thiết bị`; SV-10 `Thiết bị thử D34L`, `D34L-TB-001`, `Lúc giao`, `Chưa trả`, ẩn biên bản | SV-01: `Đang mượn: 1/2 thiết bị`; SV-02: `D34L Loại thử · UAT \| Hết hàng`; SV-09: `PM-261215-001593 \| Đang mượn \| … · 1 thiết bị`; SV-10: `Thiết bị thử D34L \| D34L-TB-001 · D34L Loại thử \| Lúc giao \| Kiểm thử D34-L: nguyên vẹn lúc giao \| Kết quả kiểm tra \| Chưa trả \| Trả thực tế: Chưa trả` | `U34-11_SV01.png/.xml`, `U34-11_SV02.png/.xml`, `U34-11_SV09.png/.xml`, `U34-11_SV10.png/.xml`, `B3_pm_b.json` | Đạt |
| `U34-12` | SV-09, SV-10, SV-01 | SV-09 `Đã trả`; SV-10 `Hư hỏng`, mô tả lúc trả, `Trả thực tế`, ẩn khối biên bản; SV-01 `0/2` (ảnh khi trả: `AnhOK=false`) | SV-09: `PM-261215-001593 \| Đã trả`; SV-10: `Kết quả kiểm tra \| Hư hỏng \| Lúc trả \| Kiểm thử D34-L: vỡ góc khi trả \| Trả thực tế: 15/12/2026 17:32`, ẩn biên bản; SV-01: `0/2` (ảnh khi trả không gửi được vì `AnhOK=false`) | `U34-12_SV09.png/.xml`, `U34-12_SV10.png/.xml`, `U34-12_SV01.png/.xml`, `B5_pm_b.json` | Đạt |
| `U34-13` | SV-02, SV-03, SV-10 | Sau `DE_XUAT_THANH_LY`: `D34L` `Hết hàng`, `0`, `Chưa có ngày dự kiến`; SV-10 vẫn đọc đủ | SV-02: `D34L Loại thử · UAT \| Hết hàng`; SV-03: `0 \| Hết hàng \| Chưa có ngày dự kiến`; SV-10: đọc đủ `PM-261215-001593` như `U34-12` | `U34-13_SV02.png/.xml`, `U34-13_SV03.png/.xml`, `U34-13_SV10.png/.xml`, `U34-13_ct_d34l.json` | Đạt |
| `U34-14` | SV-02, SV-03 | Sau quyết định thanh lý: khả dụng `0`, không trở lại `Đặt trước` | SV-02: `D34L Loại thử · UAT \| Hết hàng`; SV-03: `Số lượng khả dụng \| 0 \| Hết hàng`, không có nút `Đặt trước` (khớp oracle) | `U34-14_SV02.png/.xml`, `U34-14_SV03.png/.xml`, `U34-14_ct_d34l.json` | Đạt |
| `U34-15` | SV-02, SV-03 | Quan sát loại chỉ còn thiết bị `DA_THANH_LY` (không bấm `Đăng ký chờ`) | Loại `D34L Loại thử · UAT` vẫn hiện ở SV-02 với nhãn `Hết hàng`; SV-03 hiện `Chưa có ngày dự kiến` và nút `Đăng ký chờ` (không bấm; ghi nhận ở mục 6.2) | `U34-14_SV02.png/.xml`, `U34-14_SV03.png/.xml` | Đạt |
| `U34-16` | SV-09, SV-10 | Lịch sử/ảnh đọc được sau thanh lý và sau `am force-stop` mở lại app | Phần chữ/lịch sử đọc đủ cả trước và sau `force-stop` (`Thiết bị thử D34L \| D34L-TB-001 · D34L Loại thử \| Lúc giao … \| Hư hỏng \| Lúc trả … \| Trả thực tế: 15/12/2026 17:32`); **phần ảnh lúc giao/trả không kiểm được vì `user-secrets` chưa có `Supabase:Url`/`Supabase:ServiceRoleKey`** | `U34-16_SV09.png/.xml`, `U34-16_SV10.png/.xml`, `U34-16_SV10_reopen.png/.xml` | Bị chặn |
| `U34-17` | SV-02, SV-10 | Sau ngưng loại `D34L`: SV-02 không còn `D34L`; SV-10 vẫn đọc được lịch sử | SV-02 (cuộn tới cuối): chỉ còn `D28K…`, `Laptop`, `Máy chiếu`, không còn `D34L Loại thử`; SV-10: `PM-261215-001593` vẫn đọc đủ tên thiết bị và tên loại | `U34-17_SV02.png/.xml`, `U34-17_SV02_cuon.png/.xml`, `U34-17_SV10.png/.xml` | Đạt |
| `U34-18` | — | Không rò rỉ token/mật khẩu; trạng thái cuối khớp baseline | `Test-Leak`: `Files=136, FilesCoJwt=0, FilesCoBearer=0, FilesCoMatKhau=0`; `Z2` khớp bảng 4.4 | `Z3_logcat.txt`, `Z2_*` | Đạt |

### 4.3 Bảng hồi quy web QT05–09 (`R34-01`…`R34-09`)

| Ca | Kiểm chứng | Kỳ vọng | Kết quả thật | Kết quả |
|---|---|---|---|---|
| `R34-01` | `npm run gen:api` + `git status --porcelain -- src/shared/api/schema.d.ts` | Exit 0, `schema.d.ts` không đổi | Exit 0, `SCHEMA_DIFF=''` (634.3ms) | Đạt |
| `R34-02` | `npm run lint` | Exit 0 | Exit 0 | Đạt |
| `R34-03` | `npm run typecheck` | Exit 0 | Exit 0 (`next typegen && tsc --noEmit`) | Đạt |
| `R34-04` | `npm run test` | Toàn bộ test web đạt | `71 passed (71)`, `886 passed (886)`, `236.27s`, exit 0 | Đạt |
| `R34-05` | `npx vitest run src/features/quan-tri/cau-hinh src/features/quan-tri/tai-khoan-nhan-vien` | Toàn bộ test QT05–09 đạt | `7 passed (7)`, `157 passed (157)`, `30.95s`, exit 0 | Đạt |
| `R34-06` | `npm run build` | Build production thành công | Lần 1 dừng ở cảnh báo bảo mật Next.js `16.4.3` (`SecurityFatalError`); chạy lại lần 2 **exit 0** (30 static routes, gồm đủ 5 tuyến QT05–09) | Đạt |
| `R34-07` | Đọc API GET 5 màn QT05–09 (`R_qt05.json`…`R_qt09.json`) | Cả 5 trả `200`, đúng schema | `qt05=200, qt06=200, qt07=200, qt08=200, qt09=200` | Đạt |
| `R34-08` | Mở 5 tuyến `/qt/cau-hinh/...` và `/qt/tai-khoan-nhan-vien` trên trình duyệt | Hiển thị khớp dữ liệu API, không lỗi console | Không mở trình duyệt trực tiếp trong phiên; đã kiểm build/test/API (`R34-01`…`R34-07`) | Chưa chạy |
| `R34-09` | Giá trị `tham-so` sau khôi phục `Z1` | Khớp `S0_tham_so_goc.json` | `MATCH_BASELINE=True` (`gioMoCua=07:00:00`, `gioDongCua=17:00:00`) | Đạt |

### 4.4 Chênh lệch số liệu cuối (`Z2` so với `S0`)

| Đối tượng | pm | bb | vp | tb | dk | Trạng thái cuối |
|---|---|---|---|---|---|---|
| `SV1` (`24520001`) | 12 → 13 (+1, `$pmB`) | 6 → 6 (0) | 10 → 10 (0) | 26 → 27 (+1, `THIET_BI_CHO_SAN_SANG`) | 5 → 6 (+1, `$dk` `DA_HUY`) | `BINH_THUONG 0/2` |
| `SV2` (`24520000`) | 8 → 9 (+1, `$pmA`) | 2 → 2 (0) | 4 → 4 (0) | 13 → 13 (0) | 5 → 5 (0) | `BINH_THUONG 0/2` |

## 5. Đối chiếu với UI demo

| Màn hình | Khung demo (`man-hinh.js`) | Thành phần đối chiếu | Android thật | Kết luận |
|---|---|---|---|---|
| SV-02 | `tra-cuu` | Thẻ loại, nhãn `Hết hàng` / `Còn: n`, `Tên phòng · Cơ sở` | `D34L Loại thử · UAT`, `Phòng Thiết bị A · Cơ sở 1`, `Còn: 1` / `Hết hàng` | Khớp |
| SV-03 | `chi-tiet-het` | `Số lượng khả dụng` + `Hết hàng`, `Ngày dự kiến có sẵn` / `"Chưa có ngày dự kiến"`, nút `Đăng ký chờ` | Hiện `0`, `Hết hàng`, `15/12/2026 22:20` hoặc `Chưa có ngày dự kiến`, nút `Đăng ký chờ` | Khớp |
| DLG-SV-01 | `dlg-dang-ky-cho` | Tiêu đề `Đã đăng ký chờ`, dòng thông tin, `Đóng` & `Xem danh sách chờ` | `Đã đăng ký chờ`, `DK-261215-000270 · Laptop · Phòng Thiết bị A`, `Đang chờ`, `Số thứ tự chờ: 1`, `Đóng`, `Xem danh sách chờ` | Khớp |
| SV-08 | `ds-cho`, `dlg-roi` | Nhãn `Đang chờ`/`Đã thông báo`, `Thiết bị đã sẵn sàng`, hạn giữ chỗ + đếm ngược, `Từ chối nhận`, hộp xác nhận | Thẻ `Đã thông báo` có thêm dòng `Đăng ký: 15/12/2026 17:21` và đếm ngược dạng `MM:SS` (`29:48`) trong khung vàng nổi bật; hộp xác nhận `Từ chối nhận thiết bị?` tương ứng `dlg-roi` | Quan sát |
| SV-13 | `thong-bao` | Nhãn `Thiết bị chờ sẵn sàng`, giờ, nội dung, điều hướng | Khớp nhãn/nội dung/điều hướng; có chevron điều hướng (DS CMP-16) | Đã biết (D28-L; CHECKLIST 19 #4, dẫn từ D33-L mục 5) |
| SV-09, SV-10 | `lich-su`, `chi-tiet-pm` | Nhãn trạng thái, `Lúc giao`, `Kết quả kiểm tra`, `Trả thực tế`, ẩn khối biên bản | Khớp hoàn toàn nhãn trạng thái (`Đang mượn`, `Đã trả`), `Lúc giao`, `Hư hỏng`, `Lúc trả`, `Trả thực tế`, ẩn khối biên bản | Khớp |
| SV-01, SV-14 | `trang-chu`, `ho-so` | Quyền mượn, số thiết bị đang mượn | SV-01 khớp; SV-14 dùng `Số thiết bị đang mượn` / `Trạng thái quyền mượn`, chuỗi hướng dẫn đầy đủ hơn | Đã biết (D26-L mục 5 #2, dẫn từ D33-L mục 5) |

## 6. Lỗi và tồn đọng

### 6.1 Lỗi

| ID | Mức | Mô tả | Bằng chứng | Owner | Ticket đề xuất | Trạng thái |
|---|---|---|---|---|---|---|
| — | — | Không phát hiện lỗi mới phía Android hay hồi quy test/build QT05–09 trong phạm vi D34-L. (Lưu ý: cổng RC30 Android từ D30-L đang ghi nhận **KHÔNG ĐẠT**, tồn đọng ngoài phạm vi D34-L.) | — | — | — | — |

### 6.2 Ghi nhận (không phải lỗi Android)

1. **Quan sát `U34-15` (cần nhóm chốt nghiệp vụ, mức Hỏi):** Loại chỉ còn thiết bị `DA_THANH_LY` (`D34L Loại thử`) vẫn xuất hiện ở SV-02 (`Hết hàng`) và hiện nút `Đăng ký chờ` ở SV-03, do `TraCuuTruyVan.LayCapLoaiPhong` liệt kê cặp loại–phòng miễn còn dòng thiết bị (kể cả `DA_THANH_LY`) và chỉ loại khi `ngung_su_dung = true`. Owner đề xuất: **Vương** (module MuonTra).
2. **Cache `SV-02` khi chuyển tab (`U34-09`):** Khi vừa chuyển tab sang `Tra cứu` mà chưa kéo làm mới, `SV-02` hiển thị trạng thái cache trước đó (`Hết hàng`) trước khi vào `SV-03` (`1` khả dụng); sau khi kéo làm mới (ở `U34-10`) thì cập nhật đúng.
3. **Cảnh báo bảo mật Next.js `16.4.3` (`R34-06`):** `npm run build` lần đầu dừng vì `SecurityFatalError` khuyến nghị nâng cấp Next.js; chạy lại lần 2 thành công (exit 0). Không tự nâng cấp trong gói UAT này.
4. **Hạn chế từ môi trường:** `AnhOK = false` khiến phần ảnh ở `U34-12`/`U34-16` bị chặn; `R34-08` chưa mở trình duyệt trực tiếp; thao tác NV/QT dùng Cách A (API), gate web NV/QT giữ **OPEN**.

## 7. Kết luận

Tổng hợp **27 ca** kiểm thử D34-L (`18` ca Android `U34-01`…`U34-18` và `9` ca hồi quy web `R34-01`…`R34-09`): **25 Đạt**, **0 Không đạt**, **1 Chưa chạy** (`R34-08` — chưa mở trình duyệt trực tiếp cho 5 tuyến QT05–09), **1 Bị chặn** (`U34-16` — phần kiểm ảnh lúc giao/trả sau thanh lý bị chặn do chưa cấu hình Supabase Storage local, dù phần đọc chữ lịch sử trước và sau `force-stop` đã Đạt), **0 Chưa kết luận**.

## 8. Tác động lên dữ liệu (CSDL dùng chung)

- **Chứng từ phát sinh:** `PM-261215-001592` (`SV2`, `DA_TRA`), `DK-261215-000270` (`SV1`, `DA_HUY`), `PM-261215-001593` (`SV1`, `DA_TRA`), `QD-261215-000474` (`DA_THANH_LY`). Không phát sinh biên bản hay vi phạm mới.
- **Thiết bị & loại:** `TEST-LAP-002` đã khôi phục về `SAN_SANG`; `TEST-MC-001` ở `SAN_SANG`. Thiết bị riêng `D34L-TB-001` chuyển `DA_THANH_LY` vĩnh viễn và loại `D34L Loại thử` đã được ngưng sử dụng (`ngungSuDung = True`).
- **Tham số hệ thống:** `gioMoCua` (`07:00:00`) và `gioDongCua` (`17:00:00`) đã khôi phục khớp baseline (`True`).
- **An toàn dữ liệu:** `Test-Leak` trên `136` tệp tại `%TEMP%\d34l`: `FilesCoJwt=0, FilesCoBearer=0, FilesCoMatKhau=0`.

## 9. Giới hạn kiểm chứng

1. Thao tác NV/QT thực hiện qua API (**Cách A**), không qua giao diện web; gate thao tác qua web vẫn **OPEN**.
2. Không truy vấn SQL trực tiếp; không lập/nộp biên bản vi phạm trong phiên này (đã kiểm ở D33-L).
3. Không chạy hết hạn giữ chỗ trong D34-L (đã kiểm ở D32-L).
4. `AnhOK = false`: không kiểm được tải ảnh lúc giao/lúc trả và đọc ảnh sau thanh lý (`U34-16`).
5. Thực thi trên emulator API 29 (`Asia/Bangkok`), không chạy trên thiết bị Android thật; chưa kiểm G3 (`bao-tri/dang-mo`, hẹn D36); `R34-08` chưa mở trình duyệt trực tiếp.

## 10. Đề xuất cập nhật cột Theo dõi (`BANG_THEO_DOI_40_NGAY.md`)

`D34-L: Hoàn thành biên bản UAT UF-E2E-04 trên RC30 và hồi quy QT05–09 (25/27 Đạt, 1 Bị chặn U34-16 phần ảnh do thiếu Supabase Storage local, 1 Chưa chạy R34-08 chưa mở trình duyệt trực tiếp; 0 lỗi mới, 1 quan sát U34-15 cho Vương; đã khôi phục TEST-LAP-002, ngưng loại D34L và khôi phục giờ quầy). Xem frontend/docs/03-delivery/D34-L-uat-sua-chua-tro-lai-san-sang-thanh-ly-android.md.`
