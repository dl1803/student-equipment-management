# D33-L — UAT trả trễ, hư hỏng, nộp phạt và mở khóa — phía Android

Cập nhật: 15/12/2026 · Người lập: Nguyễn Phi Long (FE Android) · Thực thi: Antigravity

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D33-L; UF-E2E-03, UF-NV-03, UF-NV-04 (`User-Flows.md`); `UI-Screens.md` 5.9–5.14; `demo-ui-android/man-hinh.js`; `backend/docs/01-requirements/BusinessRule.md` BR-43, 50, 51, 53, 57–59, 62, 63, 65–67, 76; `D30-L`, `D31-L`, `D32-L`; bằng chứng thô tại `%TEMP%\d33l`.

Quy ước năm mức kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn · Chưa kết luận**. Mọi dòng **Đạt** là quan sát thật trên emulator và API; không dùng fixture hay mock. Các bước bằng API NV/QT là *tiền điều kiện*, ghi riêng, không tính vào ca Đạt của Android.

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh làm việc | `test/uf-e2e-03-android-uat-d33l` (tạo từ `HEAD` `e2f31e92590fa5d16eba1f07a5487e90fdf269bd` trên `develop`) |
| Kiểm tra G0 (`merge-base`/`diff`) | `merge-base --is-ancestor`: `ancestor_exit=1` (như D32-L); `git diff --stat 692773d2... HEAD -- frontend/android/app/src frontend/android/app/build.gradle.kts frontend/android/app/openapi backend/src`: rỗng; người dùng đồng ý tạo nhánh |
| Commit RC30 | `692773d2878101b8c0b63c2ed813d301f61c052f` (ghi nhận từ D30-L: cổng RC30 đang **KHÔNG ĐẠT**) |
| APK kiểm thử | `%TEMP%\d30l\app-debug-RC30.apk`, SHA-256 `5B20A8760BC6CED84F12DB423465D09947658DFB3CBD4A45562ED1E77426B5E6` (khớp D30-L) |
| Backend | `http://localhost:5283`, `ASPNETCORE_ENVIRONMENT=Development`, `Scheduler__Bat=true`, `/health` `200 Healthy`, CSDL Supabase dùng chung; `user-secrets` chưa có `Supabase:Url` và `Supabase:ServiceRoleKey` |
| Emulator | `Android SDK built for x86_64` (`emulator-5554`), API level `29`, múi giờ `Asia/Bangkok` (UTC+7, cùng múi giờ VN) |
| Công cụ | Windows PowerShell `5.1.19041.6456`, `adb` `Android Debug Bridge version 1.0.41`, script `d33l-helpers.ps1` |
| Thao tác NV/QT | Cách A: qua API (`nvthu01`, `admin-e2e-d04k`); web không tham gia |
| Khung giờ chạy thật | `02:56:16`–`03:54:07` giờ VN (15/12/2026); tổng thời gian chờ Quá hạn ~38 phút (Pha A ~20 phút 33 giây, Pha B ~17 phút 24 giây) |

## 2. Dữ liệu seed, tài khoản và chứng từ

- **Tài khoản:**
  - SV2 (`24520000`, Pha A): đầu `BINH_THUONG`, `0/2`, `hopLe = True`, `bbChuaNop = 0`; cuối `BINH_THUONG`, `0/2`, `bbChuaNop = 0`. Mốc đếm đầu `pm=5, bb=1, vp=3, tb=8`; cuối `pm=8, bb=2, vp=4, tb=13`.
  - SV1 (`24520001`, Pha B): đầu `BINH_THUONG`, `0/2`, `hopLe = True`, `bbChuaNop = 0`; cuối `BINH_THUONG`, `0/2`, `bbChuaNop = 0`. Mốc đếm đầu `pm=11, bb=4, vp=7, tb=22`; cuối `pm=12, bb=6, vp=10, tb=26`.
  - Nhân viên quầy: `nvthu01`; Quản trị: `admin-e2e-d04k`.
- **Thiết bị phòng A (`019c0000-0000-7000-8000-000000000001`):**
  - `TEST-LAP-002` (Laptop, `019c0000-0000-7000-8000-000000000011`): đầu `SAN_SANG`, cuối `SAN_SANG` (sau khôi phục B10), giá trị `15.000.000 VNĐ`, phí trễ `50.000 VNĐ/ngày`.
  - `TEST-MC-001` (Máy chiếu, `019c0000-0000-7000-8000-000000000012`): đầu `SAN_SANG`, cuối `SAN_SANG`, giá trị `8.000.000 VNĐ`, phí trễ `30.000 VNĐ/ngày`.
  - Danh sách chờ phòng A đầu: `tongSo = 0`.
- **Khung phạt & tham số hệ thống:**
  - Khung phạt 15%: `d51ca9ed-9aef-4d34-b5ff-e98d2f50f259` (`Nhẹ`, `15.00%`, `dangSuDung = True`).
  - Tham số gốc: `gioMoCua = 07:00:00`, `gioDongCua = 17:00:00`, `anHanPhut = 15`, `soNgayKhoa = 3`. (Do chạy lúc `02:56` sáng ngoài giờ mở cửa, được người dùng cho phép tạm đặt `gioMoCua = 00:00:00` cùng `gioDongCua` tạm và đã khôi phục nguyên trạng ở C1).
- **Chứng từ phát sinh:**
  - `PA1`: `PM-261215-001587` (`DA_TRA`, SV2, `TEST-LAP-002`)
  - `PA2`: `PM-261215-001588` (`DA_TRA`, SV2, `TEST-MC-001`, không lập biên bản theo kịch bản)
  - `PA3`: `PM-261215-001589` (`DA_TRA`, SV2, `TEST-LAP-002`, chưa đến hạn)
  - `BB-A`: `BB-261215-001122` (`DA_NOP`, `50.000 VNĐ`)
  - `PB1`: `PM-261215-001590` (`DA_TRA`, SV1, `TEST-LAP-002` + `TEST-MC-001`)
  - `BB1`: `BB-261215-001123` (`DA_NOP`, `2.300.000 VNĐ`)
  - `BB2`: `BB-261215-001124` (`DA_NOP`, `30.000 VNĐ`)

## 3. Dòng thời gian

| Giờ VN | Bước | Sự kiện / kết quả |
|---|---|---|
| `02:56:16` | Baseline | Hoàn tất kiểm tra B1–B6 và oracle |
| `02:57:45` | A0–A1 | Đặt `gioMoCua=00:00:00`, `gioDongCua=03:02:45`; giao `PA1`, `PA2` (hẹn trả `03:02:45`) |
| `03:00:35` | A1b | Quan sát U33-01 trên Android (`Đang mượn`) |
| `03:18:18` | A2 | Job J2 đánh dấu `PA1` `QUA_HAN` (trễ +33s sau `03:17:45`); `PA2` `QUA_HAN` lúc `03:18:19` |
| `03:18:55` | A3 | Quan sát U33-02, U33-03, U33-04 trên Android |
| `03:20:08` | A4 | Trả `PA1` (`NGUYEN_VEN`) |
| `03:20:13` | A5 | Đặt `gioDongCua=23:59:00`; giao `PA3` (hẹn trả `08:20:13`) |
| `03:20:30` | A6 | Đề xuất & lập `BB-A` (`50.000 VNĐ`); SV2 sang `TAM_KHOA` |
| `03:21:10` | A7 | Quan sát U33-05…U33-09 trên Android |
| `03:23:25` | A8 | Xác nhận nhận đủ trước nộp → `daMoKhoa=False` (U33-10) |
| `03:23:58` | A9 | Nộp `BB-A` (`DA_NOP`); xác nhận vẫn khóa vì còn `PA2` quá hạn (U33-11) |
| `03:25:00` | A10 | Trả `PA2` (`NGUYEN_VEN`); xác nhận mở khóa `BINH_THUONG` `1/2` (U33-12) |
| `03:25:45` | A11–B1 | Trả `PA3`; đặt `gioDongCua=03:30:49`, giao `PB1` cho SV1 (hẹn trả `03:30:49`) |
| `03:46:27` | B2 | Job J2 đánh dấu `PB1` `QUA_HAN` (trễ +38s sau `03:45:49`); quan sát U33-13 |
| `03:47:31` | B4–B6 | Trả `PB1` (Laptop `HU_HONG` 15%, Máy chiếu `NGUYEN_VEN`); lập `BB1` (`2.300.000`), `BB2` (`30.000`) |
| `03:48:10` | B7 | Quan sát U33-14, U33-16…U33-19 (U33-15 Bị chặn do thiếu Supabase Storage) |
| `03:50:15` | B8 | Nộp `BB2` (`DA_NOP`); SV1 vẫn `TAM_KHOA` vì còn `BB1` (U33-20) |
| `03:50:56` | B9 | Nộp `BB1` (`DA_NOP`); SV1 tự mở khóa `BINH_THUONG` `0/2` (U33-21) |
| `03:52:30` | B10 | Khôi phục `TEST-LAP-002` về `SAN_SANG` qua API bảo trì (`01a27654-...`) |
| `03:53:00` | C1–C3 | Khôi phục `gioMoCua=07:00:00`, `gioDongCua=17:00:00` (`True`); kiểm tra C2, C3 |

## 4. Tiền điều kiện (API NV/QT) và bảng ca U33-01…U33-25

### 4.1 Tiền điều kiện

| Mã | Bước | Kết quả thật | Bằng chứng |
|---|---|---|---|
| A0 | Đặt `gioMoCua=00:00:00`, `gioDongCua=03:02:45` | HTTP 200 | `A0_put_gio_dong_cua.json` |
| A1 | Giao `PA1` (`TEST-LAP-002`), `PA2` (`TEST-MC-001`) cho SV2 | HTTP 201, `DANG_MUON`, hạn `03:02:45`, SV2 `dang=2/2` | `A1_giao_pa1_lap_phieu.json`, `A1_giao_pa2_lap_phieu.json`, `A1_sv2_toi.json` |
| A2 | Chờ J2 đánh dấu `PA1`, `PA2` `QUA_HAN` | `PA1` `QUA_HAN` `03:18:18`, `PA2` `QUA_HAN` `03:18:19` | `A3_sv2_toi.json` |
| A4 | Trả `PA1` (`NGUYEN_VEN`) | HTTP 200, `DA_TRA`, trả `03:20:08` | `A4_tra_l1.json` |
| A5 | Đặt `gioDongCua=23:59:00`, giao `PA3` | HTTP 201, `PM-261215-001589`, hạn `08:20:13` | `A5_put_gio_dong_cua_xa.json`, `A5_giao_pa3_lap_phieu.json` |
| A6 | Đề xuất & lập `BB-A` | Đề xuất `50.000`; lập HTTP 201 `BB-261215-001122` `CHUA_NOP`, SV2 `TAM_KHOA` | `A6_de_xuat.json`, `A6_lap_bb.json`, `A6_sv2_toi.json` |
| A8 | Xác nhận nhận đủ trước nộp | HTTP 200, `daMoKhoa=False`, `TAM_KHOA`, 2 lý do | `A8_xac_nhan_truoc_nop.json` |
| A9 | Nộp `BB-A` + xác nhận lại | Nộp HTTP 200 `DA_NOP` `03:23:58`; xác nhận `daMoKhoa=False` (còn 1 TB quá hạn) | `A9_da_nop.json`, `A9_xac_nhan_sau_nop.json` |
| A10 | Trả `PA2` + xác nhận mở khóa | Trả HTTP 200 `DA_TRA`; xác nhận `daMoKhoa=True`, `BINH_THUONG`, `dang=1` | `A10_tra_l2.json`, `A10_xac_nhan_mo_khoa.json` |
| A11 | Trả `PA3` (`NGUYEN_VEN`) | HTTP 200, `DA_TRA`, SV2 `BINH_THUONG`, `dang=0/2` | `A11_tra_pa3.json`, `A11_sv2_toi.json` |
| B1 | Đặt `gioDongCua=03:30:49`, giao `PB1` (2 TB) cho SV1 | HTTP 201, `PM-261215-001590`, hạn `03:30:49`, SV1 `dang=2/2` | `B1_put_gio_dong_cua.json`, `B1_giao_pb1_lap_phieu.json` |
| B2 | Chờ J2 đánh dấu `PB1` `QUA_HAN` | `PB1` `QUA_HAN` lúc `03:46:27` | log `task-150` |
| B3 | Chuẩn bị ảnh lúc trả | Bỏ qua do `user-secrets` chưa có `Supabase:Url`/`ServiceRoleKey` | kết quả kiểm tra G1 |
| B4 | Trả `PB1` (Laptop `HU_HONG` 15%, MC `NGUYEN_VEN`) | HTTP 200, `DA_TRA`, trả `03:47:31` | `B4_tra_pb1.json` |
| B5 | Đề xuất biên bản `PB1` | 3 khoản: `50.000`, `2.250.000`, `30.000`; tổng `2.330.000` | `B5_de_xuat.json` |
| B6 | Lập `BB1` (`2.300.000`) và `BB2` (`30.000`) | HTTP 201 `BB-261215-001123` & `BB-261215-001124` `CHUA_NOP`, SV1 `TAM_KHOA` | `B6_lap_bb1_laptop.json`, `B6_lap_bb2_mc.json`, `B6_sv1_toi.json` |
| B8 | Nộp `BB2` + xác nhận | Nộp HTTP 200 `DA_NOP` `03:50:15`; xác nhận `daMoKhoa=False` (còn 1 BB chưa nộp) | `B8_da_nop_bb2.json`, `B8_xac_nhan.json` |
| B9 | Nộp `BB1` + xác nhận | Nộp HTTP 200 `DA_NOP` `03:50:56`; SV1 tự mở `BINH_THUONG`; xác nhận `daMoKhoa=False` | `B9_da_nop_bb1.json`, `B9_sv1_toi.json`, `B9_xac_nhan.json` |
| B10 | Khôi phục `TEST-LAP-002` (dọn dữ liệu) | Tạo bảo trì HTTP 201 `01a27654-...`; hoàn thành HTTP 200 `DUA_VE_SAN_SANG` | `B10_bao_tri_lap.json`, `B10_hoan_thanh.json` |
| C1 | Khôi phục `gioMoCua` & `gioDongCua` gốc | HTTP 200; so sánh baseline = `True` | `C1_put_gio_dong_cua_goc.json`, `C1_tham_so_sau.json` |
| C2 | Kiểm tra cuối SV1, SV2 & thiết bị | SV1, SV2 `BINH_THUONG` `0/2`; 2 TB `SAN_SANG` | `C2_sv1_toi.json`, `C2_sv2_toi.json`, `C2_thiet_bi_phong_a.json` |
| C3 | Lưu logcat và kiểm tra rò rỉ | `FilesCoJwt=0`, `FilesCoBearer=0`, `Test-LeakPassword=0` | `C3_logcat.txt` |

### 4.2 Bảng ca

| Ca | Màn hình | Kỳ vọng | Quan sát | Bằng chứng (`%TEMP%\d33l`) | Kết quả |
|---|---|---|---|---|---|
| U33-01 | SV-01, SV-09, SV-10 | SV-01 Bình thường 2/2; SV-09 2 phiếu Đang mượn `03:02`; SV-10 PA1 Laptop nguyên vẹn lúc giao, Chưa trả | SV-01: `Bình thường`, `Đang mượn: 2/2 thiết bị`; SV-09: `PM-261215-001588`, `PM-261215-001587` `Đang mượn` `Hẹn trả: 15/12/2026 03:02 · 1 thiết bị`; SV-10: `Laptop thử 002`, mô tả lúc giao khớp, `Chưa trả` | `U33-01_SV01.png/.xml`, `U33-01_SV09.png/.xml`, `U33-01_SV10.png/.xml` | Đạt |
| U33-02 | SV-09, SV-10 | SV-09: PA1, PA2 nhãn Quá hạn; SV-10: cả hai Chưa trả, chưa biên bản | SV-09: cả 2 phiếu nhãn `Quá hạn`; SV-10a, SV-10b: đều `Kết quả kiểm tra Chưa trả`, `Trả thực tế: Chưa trả` | `U33-02_SV09.png/.xml`, `U33-02_SV10a.png/.xml`, `U33-02_SV10b.png/.xml` | Đạt |
| U33-03 | SV-13, SV-09 | 2 thông báo mới Quá hạn cho PA1, PA2; chạm → SV-09; Back → SV-13 | SV-13: 2 thông báo `Quá hạn` (`15/12/2026 03:18`) cho `PM-261215-001588` và `PM-261215-001587`; chạm → SV-09; Back → SV-13 | `U33-03_SV13.png/.xml`, `U33-03_SV09.png/.xml`, `U33-03_after_back.xml` | Đạt |
| U33-04 | SV-14 | Quá hạn nhưng chưa biên bản: vẫn Bình thường `2/2`, không có biên bản chưa nộp | SV-14: `Trạng thái quyền mượn Bình thường`, `Số thiết bị đang mượn 2/2`, khớp `A3_sv2_toi.json` | `U33-04_SV14.png/.xml`, `A3_sv2_toi.json` | Đạt |
| U33-05 | SV-09, SV-10 | PA1 Đã trả; SV-10 Nguyên vẹn, Trả thực tế muộn, khối Biên bản Chưa nộp `50.000 VNĐ`, khoản dùng tên thiết bị | SV-09: `PM-261215-001587` `Đã trả`; SV-10: `Nguyên vẹn`, `Trả thực tế: 15/12/2026 03:20`, `BB-261215-001122 · 15/12/2026 03:20`, `50.000 VNĐ`, `Laptop thử 002 · Trả trễ · 1 ngày · 50.000 VNĐ` | `U33-05_SV09.png/.xml`, `U33-05_SV10.png/.xml` | Đạt |
| U33-06 | SV-11 | 1 biên bản Chưa nộp `50.000 VNĐ`; mở khoản dùng mã `TEST-LAP-002`; chạm mã phiếu → SV-10 | `BB-261215-001122` `Chưa nộp`, `Lập: 15/12/2026 03:20 · 50.000 VNĐ`, mở rộng: `TEST-LAP-002 · Trả trễ · 1 ngày · 50.000 VNĐ`; chạm `PM-261215-001587` → SV-10 | `U33-06_SV11.png/.xml`, `U33-06_SV11_mo.png/.xml`, `U33-06_link_SV10.xml` | Đạt |
| U33-07 | SV-12 | Vi phạm mới Trả trễ (+1 so với baseline), học kỳ, liên kết biên bản → SV-11 | `Trả trễ`, `15/12/2026 03:20`, `Học kỳ: HK1-2026`, `BB-261215-001122` (tổng `vp=4`, +1); chạm `BB-261215-001122` → SV-11 | `U33-07_SV12.png/.xml`, `U33-07_link_SV11.xml`, `A6_sv2_vp.json` | Đạt |
| U33-08 | SV-13, SV-11 | Thông báo Vi phạm, phí phạt `50.000 đồng`; chạm → SV-11; Back → SV-13 | `Vi phạm, phí phạt` (`15/12/2026 03:20`), `...BB-261215-001122... 50.000 đồng...`; chạm → SV-11; Back → SV-13 | `U33-08_SV13.png/.xml`, `U33-08_SV11.png/.xml`, `U33-08_after_back.xml` | Đạt |
| U33-09 | SV-01, SV-14 | SV-01 Tạm khóa; SV-14 Tạm khóa `2/2`, thẻ Biên bản chưa nộp `50.000 VNĐ`, thẻ Lý do và Hướng dẫn | SV-01: `Tạm khóa`, `Bạn chưa thể đặt trước hoặc đăng ký chờ`; SV-14: `Tạm khóa`, `2/2`, `BB-261215-001122 50.000 VNĐ · 15/12/2026 03:20`, `• Quyền mượn của sinh viên đang bị khóa.` | `U33-09_SV01.png/.xml`, `U33-09_SV14.png/.xml`, `U33-09_SV14_cuon.png/.xml` | Đạt |
| U33-10 | SV-14 | Còn nợ + còn thiết bị quá hạn: xác nhận không mở khóa; biên bản chưa nộp vẫn hiện | API `daMoKhoa=False`; SV-14 vẫn `Tạm khóa`, `2/2`, vẫn hiện `BB-261215-001122` và thẻ lý do | `U33-10_SV14.png/.xml`, `U33-10_SV14_cuon.png/.xml`, `A8_xac_nhan_truoc_nop.json` | Đạt |
| U33-11 | SV-11, SV-14 | SV-11: BB-A Đã nộp + `Nộp: <giờ>`; SV-14: vẫn Tạm khóa vì PA2, ẩn thẻ Biên bản chưa nộp | SV-11: `BB-261215-001122` `Đã nộp`, `Nộp: 15/12/2026 03:23`; SV-14: `Tạm khóa`, `2/2`, ẩn thẻ Biên bản chưa nộp, còn thẻ Lý do | `U33-11_SV11.png/.xml`, `U33-11_SV14.png/.xml`, `U33-11_SV14_cuon.png/.xml` | Đạt |
| U33-12 | SV-14, SV-09, SV-01 | Trả PA2 + xác nhận: Bình thường `1/2`; PA3 Đang mượn không cản mở khóa | SV-01: `Bình thường`, `Đang mượn: 1/2 thiết bị`; SV-14: `Bình thường`, `1/2`, ẩn lý do/biên bản; SV-09: `PA3` `Đang mượn`, `PA1`/`PA2` `Đã trả` | `U33-12_SV01.png/.xml`, `U33-12_SV14.png/.xml`, `U33-12_SV09.png/.xml` | Đạt |
| U33-13 | SV-09, SV-10, SV-14 | PB1 Quá hạn `2 thiết bị`, hai thiết bị Chưa trả; SV-14 Bình thường `2/2` | SV-09: `PM-261215-001590` `Quá hạn` `· 2 thiết bị`; SV-10: Laptop & Máy chiếu đều `Chưa trả`; SV-14: `Bình thường` `2/2` | `U33-13_SV09.png/.xml`, `U33-13_SV10.png/.xml`, `U33-13_SV10_cuon.png/.xml`, `U33-13_SV14.png/.xml` | Đạt |
| U33-14 | SV-09, SV-10 | PB1 Đã trả: Laptop Hư hỏng (+mô tả), MC Nguyên vẹn, 2 khối biên bản `2.300.000` và `30.000` | SV-09: `Đã trả`; SV-10: `Hư hỏng`, `Kiểm thử D33-L: màn hình nứt góc trái khi trả`, `Nguyên vẹn`, `BB-261215-001123` `2.300.000 VNĐ`, `BB-261215-001124` `30.000 VNĐ` | `U33-14_SV09.png/.xml`, `U33-14_SV10.png/.xml`, `U33-14_SV10_cuon.png/.xml` | Đạt |
| U33-15 | SV-10 | *(Tùy chọn)* Ảnh lúc trả hiển thị trong thẻ Laptop | Không thể tải ảnh lúc trả vì `user-secrets` backend local chưa cấu hình `Supabase:Url` và `Supabase:ServiceRoleKey` | kết quả kiểm tra G1 | Bị chặn |
| U33-16 | SV-11 | 2 biên bản Chưa nộp (`2.300.000` & `30.000`), mở 3 khoản đúng số tiền; chạm mã phiếu → SV-10 | `BB-261215-001124` (`30.000 VNĐ`: `TEST-MC-001 · Trả trễ · 1 ngày · 30.000 VNĐ`), `BB-261215-001123` (`2.300.000 VNĐ`: `TEST-LAP-002 · Hư hỏng · 2.250.000 VNĐ`, `TEST-LAP-002 · Trả trễ · 1 ngày · 50.000 VNĐ`); chạm → SV-10 | `U33-16_SV11.png/.xml`, `U33-16_SV11_mo.png/.xml`, `U33-16_link_SV10.xml` | Đạt |
| U33-17 | SV-12 | Vi phạm mới +3 (2 Trả trễ, 1 Hư hỏng), có học kỳ và liên kết → SV-11 | 3 dòng mới (`15/12/2026 03:47`, `Học kỳ: 2026-1`): `Trả trễ` (`BB-001124`), `Hư hỏng` (`BB-001123`), `Trả trễ` (`BB-001123`); tổng `vp=10` (+3); chạm → SV-11 | `U33-17_SV12.png/.xml`, `U33-17_link_SV11.xml`, `B6_sv1_vp.json` | Đạt |
| U33-18 | SV-13, SV-11 | 2 thông báo Vi phạm, phí phạt `30.000 đồng` và `2.300.000 đồng`; chạm → SV-11; Back → SV-13 | 2 thông báo `Vi phạm, phí phạt` (`15/12/2026 03:47`) đúng mã và số tiền `đồng`; chạm → SV-11; Back → SV-13 | `U33-18_SV13.png/.xml`, `U33-18_SV11.png/.xml`, `U33-18_after_back.xml` | Đạt |
| U33-19 | SV-01, SV-14 | SV-01 Tạm khóa; SV-14 Tạm khóa `0/2`, thẻ Biên bản chưa nộp liệt kê 2 biên bản | SV-01: `Tạm khóa`; SV-14: `Tạm khóa`, `0/2`, `BB-261215-001123` `2.300.000 VNĐ` và `BB-261215-001124` `30.000 VNĐ`, thẻ lý do và hướng dẫn | `U33-19_SV01.png/.xml`, `U33-19_SV14.png/.xml`, `U33-19_SV14_cuon.png/.xml` | Đạt |
| U33-20 | SV-11, SV-14 | Nộp BB2: SV-11 BB2 Đã nộp, BB1 Chưa nộp; SV-14 vẫn Tạm khóa, còn 1 biên bản `2.300.000 VNĐ` | SV-11: `BB-261215-001124` `Đã nộp` `Nộp: 15/12/2026 03:50`, `BB-261215-001123` `Chưa nộp`; SV-14: `Tạm khóa` `0/2`, còn `BB-261215-001123` `2.300.000 VNĐ` | `U33-20_SV11.png/.xml`, `U33-20_SV14.png/.xml`, `U33-20_SV14_cuon.png/.xml` | Đạt |
| U33-21 | SV-11, SV-14, SV-01 | Nộp BB1: cả 2 Đã nộp; SV-14 Bình thường `0/2`, ẩn lý do/biên bản, hiện "Không có hạn chế do quyền mượn" | SV-11: cả 2 `Đã nộp` `Nộp: 15/12/2026 03:50`; SV-14: `Bình thường` `0/2`, `Không có hạn chế do quyền mượn`; SV-01: `Bình thường`, `Đang mượn: 0/2 thiết bị` | `U33-21_SV11.png/.xml`, `U33-21_SV14.png/.xml`, `U33-21_SV14_cuon.png/.xml`, `U33-21_SV01.png/.xml` | Đạt |
| U33-22 | SV-10, 11, 13, 14 | Oracle = API đề xuất = API lập biên bản = giao diện Android ở cả 7 dòng | Khớp tuyệt đối 7/7 dòng (xem bảng 4.3) | `A6_de_xuat.json`, `B5_de_xuat.json`, ảnh SV-10/11/13/14 | Đạt |
| U33-23 | Tất cả | Định dạng tiền `n.nnn VNĐ` (U+00A0), giờ VN khớp API, nhãn trạng thái đúng chuẩn | Xác nhận `hasNbspMoney=True` trong XML (`U33-05_SV10`, `U33-06_SV11_mo`, `U33-16_SV11_mo`, `U33-19_SV14_cuon`); giờ VN khớp `To-Vn`; nhãn đúng chuẩn | các tệp `.xml` và `.png` trong `%TEMP%\d33l` | Đạt |
| U33-24 | — | Không rò rỉ JWT/Bearer/mật khẩu trong bằng chứng và logcat | Sau khi xóa tệp tạm `_login_clean.xml`: `FilesCoJwt=0`, `FilesCoBearer=0`, `Test-LeakPassword=0` (161 tệp) | `C3_logcat.txt`, đầu ra `Test-Leak` | Đạt |
| U33-25 | — | SV1, SV2 `BINH_THUONG 0/2`; 2 thiết bị `SAN_SANG`; `gioDongCua` & `gioMoCua` về gốc; chênh lệch khớp | SV1, SV2 `BINH_THUONG 0/2`; `TEST-LAP-002` & `TEST-MC-001` `SAN_SANG`; tham số khớp baseline `True`; chênh lệch khớp (bảng 4.4) | `C1_tham_so_sau.json`, `C2_sv1_toi.json`, `C2_sv2_toi.json`, `C2_thiet_bi_phong_a.json` | Đạt |

### 4.3 Đối chiếu tiền (U33-22)

| Khoản / biên bản | Oracle | API đề xuất | API lập biên bản | SV-10 | SV-11 | SV-14 | SV-13 | Kết quả |
|---|---|---|---|---|---|---|---|---|
| BB-A Trả trễ Laptop | 50.000 | 50.000 | 50.000 | 50.000 VNĐ | 50.000 VNĐ | 50.000 VNĐ | 50.000 đồng | Đạt |
| BB1 Trả trễ Laptop | 50.000 | 50.000 | 50.000 | 50.000 VNĐ | 50.000 VNĐ | — | — | Đạt |
| BB1 Hư hỏng Laptop | 2.250.000 | 2.250.000 | 2.250.000 | 2.250.000 VNĐ | 2.250.000 VNĐ | — | — | Đạt |
| BB1 tổng | 2.300.000 | 2.300.000 | 2.300.000 | 2.300.000 VNĐ | 2.300.000 VNĐ | 2.300.000 VNĐ | 2.300.000 đồng | Đạt |
| BB2 Trả trễ Máy chiếu | 30.000 | 30.000 | 30.000 | 30.000 VNĐ | 30.000 VNĐ | — | — | Đạt |
| BB2 tổng | 30.000 | 30.000 | 30.000 | 30.000 VNĐ | 30.000 VNĐ | 30.000 VNĐ | 30.000 đồng | Đạt |
| Tổng SV1 | 2.330.000 | 2.330.000 | 2.330.000 | 2.300.000 + 30.000 | 2.300.000 + 30.000 | 2.300.000 + 30.000 | 2.300.000 + 30.000 | Đạt |

### 4.4 Chênh lệch số liệu cuối (U33-25)

| Đối tượng | pm | bb | vp | tb |
|---|---|---|---|---|
| SV1 (`24520001`) | 11 → 12 (dự kiến +1, thật +1) | 4 → 6 (dự kiến +2, thật +2) | 7 → 10 (dự kiến +3, thật +3) | 22 → 26 (tăng, thật +4) |
| SV2 (`24520000`) | 5 → 8 (dự kiến +3, thật +3) | 1 → 2 (dự kiến +1, thật +1) | 3 → 4 (dự kiến +1, thật +1) | 8 → 13 (tăng, thật +5) |

## 5. Đối chiếu với UI demo

| Màn hình | Thành phần đối chiếu | Demo (`man-hinh.js`) | Android thật | Kết luận (Khớp / Đã biết / Quan sát / Sai lệch mới) |
|---|---|---|---|---|
| SV-09 | Toàn bộ thẻ phiếu | Mã phiếu, nhãn trạng thái, `Mượn`, `Hẹn trả · N thiết bị`, chạm được | Khớp hoàn toàn về cấu trúc, nhãn và điều hướng | Khớp |
| SV-10 | Dòng khoản biên bản | Tên rút gọn (`Laptop · …`), số liệu minh họa | Dùng tên thiết bị đầy đủ (`Laptop thử 002 · …`); cấu trúc khớp | Đã biết (D26-L mục 5 #3) |
| SV-11 | Dòng khoản biên bản | Ghi tên thiết bị | Ghi mã thiết bị (`TEST-LAP-002 · …`, `TEST-MC-001 · …`) | Đã biết (D26-L #3; D28-L; CHECKLIST 18 #3) |
| SV-12 | Thẻ vi phạm | Nhãn loại, thời điểm, học kỳ, liên kết biên bản hoặc `Không có biên bản` | Khớp hoàn toàn | Khớp |
| SV-13 | Thẻ thông báo & nội dung | Không chevron, đơn vị `VNĐ` | Có chevron điều hướng (DS CMP-16); chuỗi máy chủ dùng `đồng` | Đã biết (D28-L; CHECKLIST 19 #4) & Quan sát |
| SV-14 | Nhãn quyền mượn & lý do | `Đang mượn`/`Quyền mượn`, chuỗi hướng dẫn ngắn | `Số thiết bị đang mượn`/`Trạng thái quyền mượn`, chuỗi hướng dẫn đầy đủ hơn, lý do chung từ máy chủ | Đã biết (D26-L mục 5 #2) |

## 6. Lỗi và tồn đọng

### 6.1 Lỗi

| ID | Mức | Mô tả | Bằng chứng | Owner | Ticket đề xuất | Trạng thái |
|---|---|---|---|---|---|---|
| — | — | Không phát hiện lỗi mới trong phạm vi D33-L. (Lưu ý: cổng RC30 Android từ D30-L đang ghi nhận **KHÔNG ĐẠT**.) | — | — | — | — |

### 6.2 Ghi nhận (không phải lỗi Android)

1. Chuỗi thông báo `VI_PHAM_PHI_PHAT` do máy chủ tạo dùng đơn vị `đồng` (`50.000 đồng`, `2.300.000 đồng`, `30.000 đồng`), khác với giao diện Android dùng `VNĐ`.
2. Hạn trả các phiếu test được rút ngắn theo `gioDongCua` tạm (`03:02:45`, `03:30:49`), và `gioMoCua` được tạm chỉnh về `00:00:00` (theo xác nhận người dùng do chạy lúc `02:56` sáng), sau đó đã khôi phục nguyên trạng ở C1.
3. Không lập biên bản cho `PA2` (`TEST-MC-001`) theo đúng thiết kế kịch bản Pha A (chỉ kiểm tra điều kiện trả hết thiết bị quá hạn để mở khóa).
4. Ca trễ nhiều ngày (ví dụ `240.000 VNĐ` = 3 ngày) không chạy do không dùng SQL dịch ngày.
5. Các tồn đọng đã biết từ D30-L (cổng RC30 đang **KHÔNG ĐẠT**) không thuộc phạm vi ngày D33-L.

## 7. Kết luận

Tổng hợp 25 ca kiểm thử D33-L (`U33-01`…`U33-25`): **24 Đạt**, **0 Không đạt**, **0 Chưa chạy**, **1 Bị chặn** (`U33-15` — ảnh lúc trả do `user-secrets` backend local chưa cấu hình `Supabase:Url` và `Supabase:ServiceRoleKey`), **0 Chưa kết luận**. Luồng UF-E2E-03 phía Android (trả trễ, hư hỏng, nộp phạt từng phần/đủ, còn thiết bị quá hạn, phiếu chưa đến hạn, mở khóa và đối chiếu tiền) hoạt động đúng trên các ca đã thực thi; cổng ảnh lúc trả (`U33-15`) vẫn ở trạng thái Bị chặn.

## 8. Tác động lên dữ liệu (CSDL dùng chung)

- **Chứng từ phát sinh (tồn tại trong lịch sử SV1/SV2):** `PM-261215-001587`, `PM-261215-001588`, `PM-261215-001589`, `BB-261215-001122` (SV2); `PM-261215-001590`, `BB-261215-001123`, `BB-261215-001124` (SV1), cùng các bản ghi vi phạm và thông báo tương ứng. Tất cả phiếu đều ở trạng thái `DA_TRA`, tất cả biên bản đều `DA_NOP`.
- **Thiết bị:** `TEST-LAP-002` đã được khôi phục về `SAN_SANG` qua API bảo trì (`01a27654-0d74-74ca-a41f-b90ab43367b1`); `TEST-MC-001` ở `SAN_SANG`.
- **Tham số hệ thống:** `gioMoCua` (`07:00:00`) và `gioDongCua` (`17:00:00`) đã khôi phục khớp baseline (`True`).
- **An toàn dữ liệu:** `FilesCoJwt=0`, `FilesCoBearer=0`, `Test-LeakPassword=0` trên toàn bộ `161` tệp bằng chứng tại `%TEMP%\d33l`.

## 9. Giới hạn kiểm chứng

1. Không sử dụng SQL trực tiếp; không kiểm ca trễ nhiều ngày (ví dụ `240.000 VNĐ`).
2. Không chạy nhánh báo mất thiết bị hoặc quá 30 ngày.
3. Ca ảnh lúc trả (`U33-15`) bị chặn do backend local chưa cấu hình Supabase Storage.
4. Thao tác của nhân viên quầy và quản trị viên thực hiện qua API (Cách A), không qua giao diện web.
5. Thực thi trên emulator API 29 (`Asia/Bangkok`), không chạy trên thiết bị Android thật.
6. Kiểm tra baseline K-136 chưa chạy do không có kết nối SQL đọc.

## 10. Đề xuất cập nhật cột Theo dõi (`BANG_THEO_DOI_40_NGAY.md`)

`D33-L: Hoàn thành biên bản UAT UF-E2E-03 trên RC30 (24/25 Đạt, 1 Bị chặn U33-15 do chưa cấu hình Supabase Storage local; 0 lỗi mới; đã khôi phục TEST-LAP-002 và tham số giờ mở/đóng cửa). Xem frontend/docs/03-delivery/D33-L-uat-tra-tre-hu-hong-nop-phat-mo-khoa-android.md.`
