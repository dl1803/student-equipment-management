# D30-L — Đóng bản Android tích hợp và bộ chứng cứ RC30

Cập nhật: 12/12/2026 · Người lập: Long (FE Android) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D30-L; `D29-L-ra-soat-tiep-can-android.md`; `frontend/android/CHECKLIST.md`; `frontend/docs/01-design/demo-ui-android/app.html`; kết quả chạy lệnh và ảnh chụp/dump tại `%TEMP%\d30l`.

Quy ước năm mức kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn · Chưa kết luận**.

---

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh làm việc | `chore/dong-ban-android-rc30` |
| Commit nền | `af0bea7c80718d9a23278fb319f6c18fdad6b922` (`docs(android): biên bản D29-L rà tiếp cận và bằng chứng thiết bị`) |
| Commit RC30 (`$sha`) | `692773d2878101b8c0b63c2ed813d301f61c052f` (`chore(android): đặt địa chỉ API production cho bản release`) |
| Các commit chuẩn bị RC30 | `7e58f5f5` (sửa 3 test cấu trúc), `4422d599` (spotlessApply — DG-1), `a2001583` (đồng bộ `openapi.yaml`), `692773d2` (URL API release) |
| JDK | OpenJDK `17.0.20.1` (Temurin-17.0.20.1+1) |
| Gradle / AGP | Gradle `8.13` / AGP `8.13.2` |
| Thiết bị kiểm thử | Emulator `Pixel_4` (`emulator-5554`), Android API `29` |
| `adb` | `1.0.41` |
| Ngày thực hiện | `12/12/2026` |
| Thư mục bằng chứng (ngoài repo) | `%TEMP%\d30l` |
| `versionCode` / `versionName` | `1` / `1.0` |
| SHA256 `app-debug.apk` (RC30 @ `692773d2`) | `5B20A8760BC6CED84F12DB423465D09947658DFB3CBD4A45562ED1E77426B5E6` |
| SHA256 `app-release-unsigned.apk` (RC30 @ `692773d2`) | `51B00C1817C4173C30A118658E29947DB9FEE428C50E08498BA8BF22409F385E` |
| SHA256 `app/openapi/openapi.yaml` trước đồng bộ | `C9EAE1AE9920E592F742CB7F5BDF07DE88CCC374FA04D4DCEEE70C2678895049` |
| SHA256 `backend/docs/04-api/openapi.yaml` & Android sau đồng bộ | `CB5EA486A939519E89F515F38F52607A1CBED6C2B2BE948DCA4618845192094C` (trùng byte; 134 tệp sinh bởi `openApiGenerate` không đổi) |
| Spotless (`spotlessJavaApply`) | Đổi `198` tệp `.java` trong `frontend/android/app/src/` (`numstat_ignore_eol=198`, `numstat=198`) |

---

## 2. Kết quả chạy sạch từ checkout mới

Chạy trên bản clone mới tại `%TEMP%\rc30-checkout` tại đúng commit `692773d2878101b8c0b63c2ed813d301f61c052f` (`local.properties`: `False`, `app/build`: `False`):

| Lệnh / Kiểm tra | Kết quả | Số đo thực tế |
|---|---|---|
| `:app:spotlessJavaCheck` | **Đạt** | `BUILD SUCCESSFUL` (55s) |
| `:app:lintDebug` | **Đạt** | `BUILD SUCCESSFUL` (3m 2s); `0 errors, 43 warnings` |
| `:app:testDebugUnitTest` | **Đạt** | `BUILD SUCCESSFUL` (23s); `tests=675 failures=0 errors=0 skipped=0` |
| `:app:assembleDebug :app:assembleRelease` | **Đạt** | `BUILD SUCCESSFUL` (3m 20s); xuất `app-debug.apk` và `app-release-unsigned.apk` |
| Client OpenAPI sinh tự động | **Đạt** | Có `SinhVienApi.java` và `XacThucApi.java` trong `app/build/generated/openapi/`; không có tệp sinh nào được commit |

---

## 3. Backend dùng cho smoke

| Mục | Giá trị |
|---|---|
| Mã nguồn | Cùng commit RC30 `692773d2878101b8c0b63c2ed813d301f61c052f` |
| Cách chạy | `dotnet run --project backend\src\QuanLyMuonTra.Api --launch-profile http` với `ASPNETCORE_ENVIRONMENT=Development`, `Scheduler__Bat=true` |
| CSDL | CSDL nghiệm thu do người dùng cấp qua `dotnet user-secrets` |
| Kiểm tra `/health` | HTTP `200` (`http://localhost:5283/health`) |

---

## 4. Dữ liệu seed và tài khoản

| Hạng mục | Chi tiết |
|---|---|
| Tài khoản SV thử | MSSV `24520001` (`Sinh viên Kiểm thử`, `KTPM2024`, quyền mượn `Bình thường`, đang mượn `0/2 thiết bị`) |
| Thiết bị / Phòng đã đọc | `Laptop`, `Máy chiếu` tại `Phòng Thiết bị A · Cơ sở 1` (đều `Còn: 1`); `D28K-Loai-261210175334` |
| Chứng từ tạo mới khi smoke | `YC-261212-000569` (`Laptop × 1`, `Máy chiếu × 1`, `2 giờ`, trạng thái `Chờ duyệt`) |
| Chứng từ đã đọc khi smoke | `PM-261209-001270`, `PM-261209-001269`, `PM-261204-000643`, `BB-261209-001016` (`2.400.000 VNĐ`), `BB-261209-001015` (`150.000 VNĐ`) |
| Dữ liệu còn thiếu | Không có loại thiết bị nào có `soLuongKhaDung = 0` trong CSDL nghiệm thu (lọc "Hết hàng" trả về danh sách rỗng) |

---

## 5. Bảng smoke S30-01…S30-11

Build: `app-debug-RC30.apk` (`5B20A876`, commit `692773d2`).

| Ca | Màn hình | Kỳ vọng | Quan sát | Bằng chứng (`%TEMP%\d30l`) | Kết quả |
|---|---|---|---|---|---|
| `S30-01` | `SCR-CM-01` → `SCR-SV-01` | Đăng nhập thành công vào Trang chủ; hiện quyền mượn từ `/sv/toi`; thanh dưới 4 mục | Vào `Trang chủ`, hiện `Xin chào, Sinh viên Kiểm thử`, `Quyền mượn: Bình thường`, `Đang mượn: 0/2 thiết bị`, 4 tab dưới | `S30-00_login.png`, `S30-01.png/.xml` | **Đạt** |
| `S30-02` | `SCR-CM-01` | Sai mật khẩu hiện lỗi, giữ màn đăng nhập, không lưu phiên | Hiện `Thông tin đăng nhập không đúng` dưới trường mật khẩu, vẫn ở màn đăng nhập | `S30-02.png/.xml` | **Đạt** |
| `S30-03` | `SCR-CM-03` | `force-stop` rồi mở lại vào thẳng Trang chủ | Mở lại vào thẳng `Trang chủ`, không hỏi đăng nhập lại | `S30-03.png` | **Đạt** |
| `S30-04` | `SCR-SV-02`, `SCR-SV-03` | Danh sách, tìm kiếm, lọc và chi tiết thiết bị khớp API | Danh sách có `Laptop`, `Máy chiếu`; lọc `Hết hàng` hiện trạng thái rỗng; tìm `Laptop` và mở chi tiết hiện `Phòng Thiết bị A · Cơ sở 1`, `Số lượng khả dụng: 1` | `S30-04_ds.*`, `S30-04_het_hang.*`, `S30-04_tim.*`, `S30-04_ct.*` | **Đạt** |
| `S30-05` | `SCR-SV-04`, `SCR-SV-05`, `SCR-SV-07` | Soạn phiếu một phòng nhiều loại, xem lại, gửi cấp mã `YC-...` | Soạn `Laptop × 1` + `Máy chiếu × 1` (`2 giờ`), xem lại, gửi thành công nhận `YC-261212-000569` (`Chờ duyệt`, `12/12/2026 13:20`) | `S30-05_soan.*`, `S30-05_xemlai.*`, `S30-05_gui.*` | **Đạt** |
| `S30-06` | `SCR-SV-06`, `SCR-SV-07` | Danh sách phiếu yêu cầu và chi tiết phiếu khớp máy chủ | Danh sách hiện `YC-261212-000569` (`Chờ duyệt`) và các phiếu cũ; mở chi tiết khớp dữ liệu máy chủ | `S30-06_ds.*`, `S30-06_ct.*` | **Đạt** |
| `S30-07` | `SCR-SV-08` (`DLG-SV-01`) | Hiển thị danh sách đăng ký chờ; đăng ký chờ mới khi hết hàng | `SCR-SV-08` hiển thị đúng bản ghi cũ (`Đã hủy`); nhánh đăng ký mới `DLG-SV-01` không thử được do CSDL không có loại `soLuongKhaDung = 0` | `S30-07.png/.xml` | **Bị chặn** |
| `S30-08` | `SCR-SV-09` → `SCR-SV-10` | Danh sách lịch sử mượn/trả và chi tiết một phiếu | Hiện `PM-261209-001270` và các phiếu; mở chi tiết hiện đủ thời gian giao/trả, tình trạng thiết bị, biên bản `BB-261209-001015` | `S30-08_ds.*`, `S30-08_ct.*` | **Đạt** |
| `S30-09` | `SCR-SV-11`, `SCR-SV-12` | Biên bản, vi phạm, mở biên bản từ vi phạm, đúng định dạng | `BB-261209-001016` (`2.400.000\u00A0VNĐ`), `BB-261209-001015` (`150.000\u00A0VNĐ`); chạm mã biên bản từ `Vi phạm` mở đúng `Biên bản và phí phạt` | `S30-09_bb.*`, `S30-09_vp.*`, `S30-09_vp_bb.*` | **Đạt** |
| `S30-10` | `SCR-SV-13` | Chạm thông báo mở đúng đích; Back về Thông báo | Chạm thông báo `Duyệt hoặc từ chối` mở `Phiếu yêu cầu của tôi`; Back quay lại `Thông báo` | `S30-10_ds.*`, `S30-10_dich.*`, `S30-10_back.*` | **Đạt** |
| `S30-11` | `SCR-SV-14`, `SCR-CM-01` | Hồ sơ mượn; Đăng xuất; mở lại không còn phiên | Hiện đúng hồ sơ `24520001`; `Đăng xuất` về màn đăng nhập; `force-stop` mở lại vẫn ở màn đăng nhập | `S30-11_hoso.*`, `S30-11_logout.*`, `S30-11_reopen.png` | **Đạt** |

Kiểm tra rò rỉ nhật ký sau toàn bộ các ca (`adb logcat -d`): `eyJ = 0`, `Bearer  = 0`, mật khẩu thử = `0`.

---

## 6. Kiểm tra release / HTTPS / bí mật

| Mục kiểm tra | Kết quả | Chi tiết xác minh |
|---|---|---|
| 8.1 Base URL `debug` | **Đạt** | `BuildConfig.API_BASE_URL = "http://10.0.2.2:5283/"`, `DEBUG = true` |
| 8.1 Base URL `release` | **Đạt** | `BuildConfig.API_BASE_URL = "https://quan-ly-muon-tra-api.onrender.com/"`, `DEBUG = false` (đã cập nhật theo xác nhận của người dùng ở commit `692773d2`) |
| 8.2 HTTPS / Manifest `release` | **Đạt** | `aapt2 dump xmltree`: `usesCleartextTraffic=false`, `allowBackup=false`, không có `networkSecurityConfig` |
| 8.2 HTTPS / Manifest `debug` | **Đạt** | `aapt2 dump xmltree`: `usesCleartextTraffic=false`, `allowBackup=false`, có `networkSecurityConfig=@0x7f130007` (chỉ cho phép `10.0.2.2`) |
| 8.3 Không có keystore/bí mật trong repo | **Đạt** | `git ls-files` không có `.jks`/`.keystore`/`local.properties`; `git grep` không có `storePassword`/`keyPassword`/`signingConfigs`/`eyJ...`; `local.properties` ở trạng thái ignored (`!!`) |

---

## 7. Lỗi và tồn đọng → Gate RC

| ID | Nội dung | Trạng thái | Owner đề xuất | Tiêu đề ticket |
|---|---|---|---|---|
| `DG-1` | Định dạng toàn bộ mã nguồn Java theo `google-java-format` AOSP (`spotlessJavaApply`) | **Đã đóng** (`4422d599`) | Long (FE Android) | — |
| `URL Release` | Đặt địa chỉ API production `https://quan-ly-muon-tra-api.onrender.com/` cho `release` | **Đã đóng** (`692773d2`) | Long (FE Android) | — |
| `P-1`, `C-01` (`DG-3`) | Tiêu đề `SV-06` rút gọn `…` và mã `YC`/`PM` gãy dòng ở `320/1,3` (`SV-06`, `SV-09`) | OPEN | Nhóm / Architect + FE Android | `[PHASE 2] Android: Chốt phương án bố cục tiêu đề và mã dài ở 320dp/1.3 (DG-3)` |
| `SelectView` TalkBack | `ll_o_chon` chưa gắn mô tả gồm nhãn + giá trị; chưa kiểm được TalkBack thật | OPEN | Long (FE Android) | `[PHASE 2] Android: Xác minh SelectView với TalkBack trên máy thật / AVD Google Play` |
| `Q1`, `Q2`, `Q3` | Ảnh xem lớn, cảnh báo "chưa xác định" sau khi rời `soanPhieuGraph`, `Glide.init` (từ D27-L/D28-L) | OPEN | Nhóm / FE Android | `[PHASE 2] Android: Rà soát các điểm mở Q1-Q3 trước RC` |
| `E5` | Kiểm tra URL ký thật từ Supabase Storage trên `SCR-SV-10` | Bị chặn | Hạ tầng / BE + FE | `[PHASE 2] Android: Xác minh ảnh ký thật Supabase Storage (E5)` |
| `W4/W5`, `R11/DLG01-O5`, `S30-07` | Rời hàng chờ khi mất mạng & đăng ký chờ `DLG-SV-01` khi loại hết hàng (`soLuongKhaDung = 0`) | Bị chặn | BE / QA + FE Android | `[PHASE 2] Android: Bổ sung dữ liệu loại hết hàng trong giờ quầy cho DLG-SV-01 và W4/W5` |
| `KS-12`, `KS-13` | Nhánh `dataExtractionRules` (API ≥ 31) và chuyển thiết bị / sao lưu đám mây thật | Chưa chạy | Long (FE Android) | `[PHASE 2] Android: Kiểm tra sao lưu trên AVD API >= 31 và thiết bị thật` |
| `Web OpenAPI` | `frontend/web/openapi/openapi.yaml` lệch 1 dòng so với `backend/docs/04-api/openapi.yaml` | OPEN | Thịnh (FE Web / D30-T) | `[PHASE 2] Web: Đồng bộ openapi.yaml với hợp đồng backend RC30` |

---

## 8. Kết luận Gate RC30

**Gate RC30 Android: KHÔNG ĐẠT**

Lý do: Dù bộ kiểm tra xây dựng sạch từ checkout mới (`spotlessJavaCheck`, `lintDebug`, `testDebugUnitTest` 675/675, `assembleDebug`, `assembleRelease`), cấu hình release/HTTPS/bí mật và 10/11 ca smoke đều **Đạt**, vẫn còn các blocker/OPEN chưa đóng trước RC:
1. `S30-07` nhánh đăng ký chờ (`DLG-SV-01`) **Bị chặn** do thiếu dữ liệu loại thiết bị `soLuongKhaDung = 0`.
2. Các mục OPEN/Bị chặn chuyển từ D29-L chưa được xử lý (`DG-3`, `SelectView` TalkBack, `Q1–Q3`, `E5`, `W4/W5`, `KS-12/13`).

---

## 9. Giới hạn kiểm chứng

1. Toàn bộ ca smoke chạy trên emulator `Pixel_4` API `29` với backend cục bộ (`http://localhost:5283`) và CSDL nghiệm thu dùng chung.
2. Bản `release` (`https://quan-ly-muon-tra-api.onrender.com/`) đã kiểm tra `BuildConfig` và `AndroidManifest.xml` nhưng chưa ký release và chưa smoke trực tiếp trên thiết bị thật với máy chủ Render.
3. Chưa có dữ liệu loại hết hàng (`soLuongKhaDung = 0`) nên chưa kiểm chứng được luồng gửi đăng ký chờ mới (`DLG-SV-01`) với backend RC30.
4. Chưa chạy TalkBack (emulator API 29 không có) và chưa kiểm chứng `dataExtractionRules` trên API ≥ 31.

---

## 10. Hướng dẫn tái lập cho UAT ngày 31–34

1. **Checkout đúng RC30:**
   - Commit: `692773d2878101b8c0b63c2ed813d301f61c052f` (trên nhánh `chore/dong-ban-android-rc30`).
2. **Dựng backend cùng commit:**
   ```powershell
   $env:ASPNETCORE_ENVIRONMENT = "Development"
   $env:Scheduler__Bat = "true"
   dotnet run --project backend\src\QuanLyMuonTra.Api --launch-profile http
   ```
   Kiểm tra `http://localhost:5283/health` trả về `200`.
3. **Cài APK RC30 lên emulator:**
   ```powershell
   adb install -r "$env:TEMP\d30l\app-debug-RC30.apk"
   adb shell am start -n com.nhom13.quanlymuontra/.MainActivity
   ```
   *(Hoặc build lại bằng `.\gradlew.bat :app:assembleDebug` từ thư mục `frontend/android` của commit `692773d2`.)*
4. **Tài khoản thử:** MSSV `24520001` (mật khẩu lấy từ quản trị/người phụ trách môi trường UAT).
5. **Dữ liệu cần bổ sung từ BE/QA trước UAT:** ít nhất 1 loại thiết bị có `soLuongKhaDung = 0` trong giờ quầy để kiểm `DLG-SV-01` / `W4`–`W5`, và 1 phiếu mượn có ảnh ký thật trên Supabase Storage để kiểm `E5`.
