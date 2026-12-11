# D29-L — Rà tiếp cận Android và hoàn tất bằng chứng thiết bị

Cập nhật: 11/12/2026 · Người lập: Long (FE Android) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` mục D29-L; `Design-System.md` mục 5.4, 10, 11.1, 12 (TC-02, 04, 05, 06, 10, 11, 13, 14, 15); `Frontend-Conventions.md` 9.4, 10.1, 10.3; `UI-Screens.md` 3.8, 3.9; biên bản `D18-L`, `D19-L`, `D27-L`, `D28-L`; `demo-ui-android`.

**Quy ước năm mức kết quả:** **Đạt** · **Không đạt** · **Chưa chạy** · **Bị chặn** · **Chưa kết luận**. Mọi ô có kết quả đều gắn với bản build APK cụ thể (SHA256).

---

## 1. Môi trường

| Thành phần | Giá trị |
|---|---|
| Nhánh / Commit nền | `test/ra-soat-tiep-can-android` tách từ `develop` (`87a8367`) |
| Ngày thực hiện | 11/12/2026 |
| Thiết bị / Emulator | `emulator-5554` (`Pixel_4`), API `29`, **không có gói TalkBack** (`pm list packages \| findstr /i talkback` rỗng), không có AVD API ≥ 31 sẵn có |
| Công cụ | OpenJDK `17.0.20.1`, Gradle `8.13`, `adb`, Python `3.14.7`, Pillow (`PIL OK`) |
| SHA256 APK nền (`app-debug.apk`) | `D8989DE60A2E8FEB5871F6D6BC11F4A19C96BD309D9986DA9288F7ED627B665B` (không sửa `src/main` nên không có build sau sửa) |
| `:app:testDebugUnitTest` | **675** tests, 0 failures (trước & sau rà soát như nhau) |
| `:app:lintDebug` | **1 error, 44 warnings** (`PropertyEscape` tại `frontend/android/local.properties:1` — lỗi máy cục bộ đã biết; 0 lỗi ở `src`) |
| `:app:assembleDebug` | `BUILD SUCCESSFUL` |
| `:app:spotlessJavaCheck` | Thất bại ở các tệp sẵn có (`Violations also present in 196 other files`), lưu mốc tại `%TEMP%\d29l_spotless_truoc.txt`; không có tệp Java mới/sửa |
| API / Proxy | `backend/src/QuanLyMuonTra.Api` cục bộ (`127.0.0.1:5290`, Development); proxy kiểm thử ngoài repo `%TEMP%\d29l\proxy_d29l.py` trên cổng `5283` (chế độ `pass`, `thay`, `dai`, `cham`, `rong`, `mat`, `loi500`); tài khoản thử `24520001`. **Lưu ý:** dữ liệu từ proxy là dữ liệu kiểm thử, không phải phản hồi thật của máy chủ |
| Thư mục bằng chứng ngoài repo | `%TEMP%\d29l` (`.png`, `.xml`, `proxy.log`, script đo) |
| Khôi phục cuối buổi | Đã chạy `wm size reset`, `wm density reset`, `font_scale=1.0`, `daltonizer_enabled=0`, `animator/transition/window_animation_scale=1`, `svc wifi/data enable`, `bmgr enable false`; đã dừng API và proxy |

---

## 2. TC-05 / TC-06 — Kích thước, cỡ chữ, vùng chạm, bàn phím, tên dài

### 2.1 Bậc A (6 cấu hình: 320/360/412 dp × font 1,0/1,3)

| Màn hình | Build | 320/1,0 | 320/1,3 | 360/1,0 | 360/1,3 | 412/1,0 | 412/1,3 | Số đo `NHO`/`CHONG` & ghi chú |
|---|---|---|---|---|---|---|---|---|
| `SCR-CM-01` | `D8989DE6` | Đạt (`CM-01_320_1.0_1/2`) | Đạt (`CM-01_320_1.3_1/2`) | Đạt (`CM-01_360_1.0_1/2`) | Đạt (`CM-01_360_1.3_1/2`) | Đạt (`CM-01_412_1.0_1/2`) | Đạt (`CM-01_412_1.3_1/2`) | 0 `NHO`, 0 `CHONG`. `uia_kiem` báo `KHONG_TEN` cho `et_mssv`/`et_mat_khau` do chỉ đọc `text`/`content-desc` (layout có `labelFor`) |
| `SCR-SV-13` | `D8989DE6` | Đạt (`SV-13_320_1.0_1/2`) | Đạt (`SV-13_320_1.3_1/2`) | Đạt (`SV-13_360_1.0_1/2`) | Đạt (`SV-13_360_1.3_1/2`) | Đạt (`SV-13_412_1.0_1/2`) | Đạt (`SV-13_412_1.3_1/2`) | 0 `NHO`/`CHONG` thật (chỉ báo card mép dưới bị thanh điều hướng che một phần trước khi cuộn) |
| `SCR-SV-14` (Bình thường) | `D8989DE6` | Đạt (`SV-14_320_1.0_1/2`) | Đạt (`SV-14_320_1.3_1/2`) | Đạt (`SV-14_360_1.0_1/2`) | Đạt (`SV-14_360_1.3_1/2`) | Đạt (`SV-14_412_1.0_1/2`) | Đạt (`SV-14_412_1.3_1/2`) | 0 `CHONG`; `Đăng xuất` ở `320/1,0` bị cắt mép dưới khi chưa cuộn hết, không phải nút nhỏ |
| `SCR-SV-14` (Bị chặn, proxy `thay`) | `D8989DE6` | Đạt (`SV-14-chan_320_1.0_1/2`) | Đạt (`SV-14-chan_320_1.3_1/2`) | Đạt (`SV-14-chan_360_1.0_1/2`) | Đạt (`SV-14-chan_360_1.3_1/2`) | Đạt (`SV-14-chan_412_1.0_1/2`) | Đạt (`SV-14-chan_412_1.3_1/2`) | `tlv_xem_bien_ban` bị cắt mép dưới ở `320/1,0` (`46,5 dp`), khi không bị cắt ở `360/1,0` đo được `48,0 dp` |
| `SCR-SV-10` (màn chính) | `D8989DE6` | Đạt (`SV-10_320_1.0_1/2`) | Đạt (`SV-10_320_1.3_1/2`) | Đạt (`SV-10_360_1.0_1/2`) | Đạt (`SV-10_360_1.3_1/2`) | Đạt (`SV-10_412_1.0_1/2`) | Đạt (`SV-10_412_1.3_1/2`) | 0 `NHO`, 0 `CHONG`. **Hộp xem ảnh lớn:** Chưa chạy (dữ liệu `PM-261209-001270` không có ảnh giao/trả) |

### 2.2 Bậc B (3 cấu hình: 320/1,3 · 360/1,0 · 412/1,0)

| Màn hình | Build | 320/1,3 | 360/1,0 | 412/1,0 | Số đo `NHO`/`CHONG` & ghi chú |
|---|---|---|---|---|---|
| `SCR-SV-01` | `D8989DE6` | Đạt (`SV-01_320_1.3_1/2`) | Đạt (`SV-01_360_1.0_1/2`) | Đạt (`SV-01_412_1.0_1/2`) | 0 `NHO`, 0 `CHONG` |
| `SCR-SV-02` | `D8989DE6` | Đạt (`SV-02_320_1.3_1/2`) | Đạt (`SV-02_360_1.0_1/2`) | Đạt (`SV-02_412_1.0_1/2`) | 0 `NHO`/`CHONG` thật. **Thử chạm nút × của chip (`32×32 dp`):** chạm cách `20 dp` theo chiều dọc (`SV-02_chip_360_1.0` → `SV-02_chip_after_tap`) **xóa được chip** |
| `SCR-SV-03` | `D8989DE6` | Đạt (`SV-03_320_1.3_1/2`) | Đạt (`SV-03_360_1.0_1/2`) | Đạt (`SV-03_412_1.0_1/2`) | 0 `NHO`, 0 `CHONG` |
| `SCR-SV-04` | `D8989DE6` | Đạt (`SV-04_320_1.3_1/2`) | Đạt (`SV-04_360_1.0_1/2`) | Đạt (`SV-04_412_1.0_1/2`) | 0 `NHO`, 0 `CHONG`; `et_thoi_gian` có `labelFor` trong layout |
| `SCR-SV-05` | `D8989DE6` | Chưa chạy | Chưa chạy | Đạt (`SV-05_412_1.0_1/2`) | Ở `320/1,3` và `360/1,0` script chưa cuộn tới `Phòng Thiết bị A` trong hộp chọn phòng |
| `SCR-SV-06` | `D8989DE6` | **Không đạt** (`SV-06_320_1.3_1/2`) | Đạt (`SV-06_360_1.0_1/2`) | Đạt (`SV-06_412_1.0_1/2`) | Ở `320/1,3` xác nhận còn **P-1** (`Phiếu yêu cầu của...`) và **C-01** (`YC-...` gãy dòng) — thuộc **DG-3**, không sửa |
| `SCR-SV-07` | `D8989DE6` | Đạt (`SV-07_320_1.3_1/2`) | Đạt (`SV-07_360_1.0_1/2`) | Đạt (`SV-07_412_1.0_1/2`) | 0 `NHO`, 0 `CHONG` |
| `SCR-SV-08` | `D8989DE6` | Đạt (`SV-08_320_1.3_1/2`) | Đạt (`SV-08_360_1.0_1/2`) | Đạt (`SV-08_412_1.0_1/2`) | 0 `NHO`, 0 `CHONG` |
| `SCR-SV-09` | `D8989DE6` | **Không đạt** (`SV-09_320_1.3_1/2`) | Đạt (`SV-09_360_1.0_1/2`) | Đạt (`SV-09_412_1.0_1/2`) | Ở `320/1,3` xác nhận còn **C-01** (`PM-261209-001270` gãy dòng) — thuộc **DG-3**, không sửa |
| `SCR-SV-11` | `D8989DE6` | Đạt (`SV-11_320_1.3_1/2`) | Đạt (`SV-11_360_1.0_1/2`) | Đạt (`SV-11_412_1.0_1/2`) | 0 `NHO`, 0 `CHONG` (sau khi cuộn `Xem các khoản` vào giữa màn hình) |
| `SCR-SV-12` | `D8989DE6` | Đạt (`SV-12_320_1.3_1/2`) | Đạt (`SV-12_360_1.0_1/2`) | Đạt (`SV-12_412_1.0_1/2`) | 0 `NHO`, 0 `CHONG` (`BB-261209-001016` đo `48,0 dp` khi không bị app bar cắt) |
| `DLG-SV-01` | `D8989DE6` | Bị chặn | Bị chặn | Bị chặn | Bộ lọc `Hết hàng` trên `SV-02` không có loại thiết bị nào `soLuongKhaDung = 0` (giống D28-L) |
| `SCR-CM-03` | `D8989DE6` | Chưa chạy | Chưa chạy | Chưa chạy | Màn chờ thoáng qua, không chụp được |

### 2.3 Bàn phím che trường & Tên dài (Mục 5.4)

| Kiểm tra | Build | Cấu hình | Bằng chứng | Kết quả |
|---|---|---|---|---|
| Bàn phím che trường `CM-01` (`et_mssv`) | `D8989DE6` | 320/1,3 | `KB_CM-01_mssv_320_1.3.png` | **Đạt** (ô nhập, nhãn và nút `Đăng nhập` hiện phía trên bàn phím) |
| Bàn phím che trường `SV-02` (`et_tim_kiem`) | `D8989DE6` | 320/1,3 · 360/1,0 | `KB_SV-02_320_1.3.png`, `KB_SV-02_360_1.0.png` | **Đạt** |
| Bàn phím che trường `SV-04` (`et_thoi_gian`) | `D8989DE6` | 320/1,3 · 360/1,0 | `KB_SV-04_320_1.3.png`, `KB_SV-04_360_1.0.png` | **Đạt** |
| Tên dài (`m=dai` qua proxy) trên `SV-01, 02, 03, 04, 14` | `D8989DE6` | 320/1,3 | `DAI_SV-01/02/03/04/14_320_1.3_1.png/.xml` | **Đạt** (xuống dòng, không tràn, không mất chữ) |

---

## 3. TC-02, TC-04, TC-10, TC-11, TC-13, TC-14, TC-15

### 3.1 TC-02 — Tương phản

- **Mức token (`tuong_phan.py token` trên `ds_colors.xml`, tính từ giá trị token):** `TONG=31, KHONG_DAT=0` (**Đạt**).
- **Giao diện thực (`tuong_phan.py vung` ở 360/1,0, Build `D8989DE6` — số liệu xấp xỉ trên ảnh chụp):**

| Mẫu | Màn hình / Ảnh | Yêu cầu | Đo thực tế (xấp xỉ) | Token DS 5.4 | Kết quả |
|---|---|---|---|---|---|
| Nút chính `Đăng nhập` (bật) | `TC02_CM-01_enabled.png` | 4,5 | `12,11` | 12,11 | **Đạt** |
| Chữ phụ `* Bắt buộc` | `CM-01_360_1.0_1.png` | 4,5 | `5,20` | 5,43 | **Đạt** |
| Liên kết `Xem biên bản` | `SV-14-chan_360_1.0_2.png` | 4,5 | `6,04` | 6,04 | **Đạt** |
| Tab chọn (`Trang chủ`) | `SV-01_360_1.0_1.png` | 4,5 | `6,04` | — | **Đạt** |
| Tab không chọn (`Tra cứu`) | `SV-01_360_1.0_1.png` | 4,5 | `16,13` | — | **Đạt** |
| Nhãn `success` (`Bình thường`) | `SV-01_360_1.0_1.png` | 4,5 | `6,60` | 6,60 | **Đạt** |
| Nhãn `danger` (`Từ chối`) | `SV-06_360_1.0_1.png` | 4,5 | `6,70` | 6,70 | **Đạt** |
| Nhãn `info` (`Duyệt hoặc từ chối`) | `SV-13_360_1.0_1.png` | 4,5 | `8,81` | 8,81 | **Đạt** |
| Nhãn `warning` (`Tạm khóa` on solid) | `SV-14-chan_360_1.0_2.png` | 4,5 | `4,58` | 4,58 | **Đạt** |
| Khối thông báo lỗi 500 | `TC10_SV-01_500.png` | 4,5 | `15,45` | 15,45 | **Đạt** |
| Thông báo sai mật khẩu | `TC02_CM-01_wrongpass.png` | 4,5 | `7,34` | — | **Đạt** |
| Placeholder ô tìm kiếm | `SV-02_360_1.0_1.png` | 4,5 | `4,72` | 4,72 | **Đạt** |
| Viền ô nhập | `CM-01_360_1.0_1.png` | 3,0 | `3,38` | 3,53 | **Đạt** |

### 3.2 TC-04 — Thang xám

- Đã bật `accessibility_display_daltonizer_enabled=1`, `accessibility_display_daltonizer=0` trên `emulator-5554` (Build `D8989DE6`, 360/1,0) cho `SV-01` (bình thường & tạm khóa qua proxy `thay`), `SV-02` + chip lọc, `SV-06`, `SV-07`, `SV-09`, `SV-11`, `SV-13`, `SV-14` bị chặn.
- **Giới hạn ghi nhận:** `screencap` trên API 29 chụp trước lớp shader SurfaceFlinger nên ảnh `GS_*.png` vẫn lưu màu gốc; kiểm tra trực quan xác nhận mọi trạng thái, lỗi và bộ lọc đều có biểu tượng/dấu tích/chữ đi kèm, phân biệt được không phụ thuộc màu sắc → **Đạt**.

### 3.3 TC-10 — Năm trạng thái vùng dữ liệu (360/1,0, Build `D8989DE6`, qua `proxy_d29l.py`)

| Màn hình | Đang tải (`m=cham`) | Tải chậm >8 s (`giay=15`) | Rỗng (`m=rong`) | Lỗi mạng (`m=mat`) + `Thử lại` | Lỗi hệ thống (`m=loi500`) |
|---|---|---|---|---|---|
| `SV-01` | Đạt | Đạt (`TC10_SV-01_slow15`) | Không áp dụng | Đạt (`Thử lại` khôi phục; 8 lối vào còn bấm được) | Đạt |
| `SV-02` | Đạt | Đạt (`TC10_SV-02_slow15`) | Đạt | Đạt (`Thử lại` khôi phục; ô tìm kiếm còn dùng được) | Đạt |
| `SV-06` | Đạt | Đạt (`TC10_SV-06_slow15`) | Đạt | Đạt (`Thử lại` khôi phục) | Đạt |
| `SV-08` | Đạt | Đạt (`TC10_SV-08_slow15`) | Đạt | Đạt (`Thử lại` khôi phục) | Đạt |
| `SV-09` | Đạt | Đạt (`TC10_SV-09_slow15`) | Đạt | Đạt (`Thử lại` khôi phục) | Đạt |
| `SV-11` | Đạt | Đạt (`TC10_SV-11_slow15`) | Đạt | Đạt (`Thử lại` khôi phục) | Đạt |
| `SV-12` | Đạt | Đạt (`TC10_SV-12_slow15`) | Đạt | Đạt (`Thử lại` khôi phục) | Đạt |
| `SV-13` | Đạt | Đạt (`TC10_SV-13_slow15`) | Đạt | Đạt (`Thử lại` khôi phục) | Đạt (`TC10_SV-13_500_recheck`) |
| `SV-14` | Đạt | Đạt (`TC10_SV-14_slow15`) | Không áp dụng | Đạt (`Thử lại` khôi phục) | Đạt |

### 3.4 TC-11, TC-13 (Android), TC-14, TC-15

| Tiêu chí | Build | Bằng chứng | Kết quả |
|---|---|---|---|
| **TC-11 Định dạng** | `D8989DE6` | Kiểm regex trên dump `SV-01, 06, 09, 10, 11, 12, 13, 14-chan`: ngày giờ `dd/MM/yyyy HH:mm`, tiền tệ dấu chấm nghìn + `\u00A0VNĐ` (`150.000\xa0VNĐ`, `240.000\xa0VNĐ`, `2.400.000\xa0VNĐ`), `rel: False` | **Đạt** |
| **TC-13 (Android)** | `D8989DE6` | Kế thừa `D27-L` E1–E4 (`build D8989DE6, không chạy lại ở D29-L`); E5 **Bị chặn** (thiếu Supabase Storage); vế khu đính ảnh/giới hạn tải **Không áp dụng cho Android** | E1–E4 **Đạt** (kế thừa cùng build) / E5 **Bị chặn** |
| **TC-14 Tiếng Việt có dấu** | `D8989DE6` | `DAI_SV-01/02/03/14_320_1.3_1.xml/.png` (`m=dai`): hiển thị đủ dấu `ơ ư ă â ê ô đ Ệ Ữ Ặ`, không ô vuông, không cắt đầu dòng | **Đạt** |
| **TC-15 Giảm chuyển động** | `D8989DE6` | Đặt 3 scale = `0` (`RM_SV-02`, `RM_SV-02_dlg`, `RM_SV-13`); kiểm tra mã nguồn `app/src/main/{java,res}` tìm `animat\|Animator\|Transition` = 0 kết quả | **Đạt** |

---

## 4. Tên truy cập và TalkBack

- **Từ dump `uiautomator`:** `KHONG_TEN` thực tế = 0 ở mọi nút/ảnh bấm được; `et_mssv`, `et_mat_khau`, `et_tim_kiem`, `et_thoi_gian` có `labelFor` trong layout.
- **Từ đọc mã (`JVM-cấu trúc`):** `TraCuuThietBiFragment.java:381` đặt `setCloseIconContentDescription`; 11 biểu tượng trang trí đặt `android:importantForAccessibility="no"`; `BannerView` (`assertive`/`polite`), `LoadingView` (`Đang tải`), stepper (`polite`), bộ đếm ngược không đọc từng giây.
- **TalkBack thật:** Emulator API 29 không có gói TalkBack → các ô TalkBack ghi **Chưa chạy**. Ứng viên `SelectView` (`ll_o_chon` vs `tv_nhan`) giữ **Chưa kết luận** và đưa vào gate RC.

---

## 5. Keystore KS-01…KS-13 (FC 9.4, Build `D8989DE6`, API 29)

| Ca | Kết quả | Quan sát thực tế |
|---|---|---|
| `KS-01` | **Đạt** | Trước đăng nhập: không có `phien_dang_nhap.xml`. Sau đăng nhập `24520001`: `accessToken` (`coDauHaiCham=True`, `doDaiIV(b64)=16`, `doDaiBanMa(b64)=428`, `batDauBangEyJ=False`), `refreshToken` (`coDauHaiCham=True`, `doDaiIV(b64)=16`, `doDaiBanMa(b64)=80`, `batDauBangEyJ=False`), `ivs_differ=True` |
| `KS-02` | **Đạt** | `force-stop` và mở lại 3 lần: đều vào thẳng Trang chủ, `proxy.log` không có `dang-nhap`/`lam-moi`, SHA256 tệp phiên không đổi |
| `KS-03` | **Đạt** | Đăng xuất rồi đăng nhập lại: IV `accessToken` hai lần khác nhau (`access_iv_changed=True`) |
| `KS-04` | **Đạt** | Gỡ cài lại rồi chép `phien.xml` cũ vào `shared_prefs`: về màn Đăng nhập, không banner, hai khóa `KHONG CO`, `proxy.log` không có `/sv/` hay `lam-moi` |
| `KS-05` | **Đạt** | Đăng nhập lại sau KS-04, `force-stop` mở lại → vào thẳng Trang chủ |
| `KS-06` | **Đạt** | `hong_the`: về màn Đăng nhập, không banner, tệp phiên bị xóa, không gọi `/sv/` hay `lam-moi` |
| `KS-07` | **Đạt** | `bo_dau_hai_cham`: như KS-06 |
| `KS-08` | **Đạt** | `xoa_refresh`: như KS-06 |
| `KS-09` | **Đạt** | `adb logcat -d`: số lần tìm thấy (`eyJ` / `Bearer ` / mật khẩu) = `0 / 0 / 0` |
| `KS-10` | **Đạt** | `dumpsys package`: `flags=[ DEBUGGABLE HAS_CODE ALLOW_CLEAR_USER_DATA ]` (không có `ALLOW_BACKUP`); `backup_rules.xml` và `data_extraction_rules.xml` đều loại `phien_dang_nhap.xml` |
| `KS-11` | **Đạt** | `bmgr enable true` → `bmgr backupnow`: `Backup is not allowed`; đã chạy `bmgr enable false` |
| `KS-12` | **Chưa chạy** | Không có AVD API ≥ 31 sẵn có để thử nhánh `dataExtractionRules` |
| `KS-13` | **Chưa chạy** | Chuyển thiết bị và sao lưu đám mây thật không kiểm trực tiếp được trên emulator |

---

## 6. Lỗi đã sửa

Không có (không phát hiện khiếm khuyết mới đủ điều kiện sửa trong `src/main`).

---

## 7. Lỗi còn lại / OPEN → Gate RC (D30-L)

| ID | Nội dung | Trạng thái | Owner đề xuất | Tiêu đề ticket |
|---|---|---|---|---|
| `P-1`, `C-01` (`DG-3`) | Tiêu đề `SV-06` rút gọn `…` và mã `YC`/`PM` gãy dòng ở `320/1,3` (`SV-06`, `SV-09`) | OPEN | Nhóm / Architect + FE Android | `[PHASE 2] Android: Chốt phương án bố cục tiêu đề và mã dài ở 320dp/1.3 (DG-3)` |
| `DG-1` | 196+2 tệp Java lệch định dạng `spotlessJavaCheck` (D30-L bước 1 yêu cầu chạy sạch spotless) | OPEN | Long (FE Android) | `[PHASE 2] Android: Chốt thời điểm chạy spotlessApply trước RC30 (DG-1)` |
| `SelectView` TalkBack | `ll_o_chon` chưa gắn mô tả gồm nhãn `tv_nhan` + giá trị `tv_gia_tri` (Chưa kết luận vì thiếu TalkBack) | OPEN | Long (FE Android) | `[PHASE 2] Android: Xác minh SelectView với TalkBack trên máy thật / AVD Google Play` |
| `Q1`, `Q2`, `Q3` | Ảnh xem lớn, cảnh báo "chưa xác định" sau khi rời `soanPhieuGraph`, `Glide.init` (từ D27-L/D28-L) | OPEN | Nhóm / FE Android | `[PHASE 2] Android: Rà soát các điểm mở Q1-Q3 trước RC` |
| `E5` | Kiểm tra URL ký thật từ Supabase Storage trên `SCR-SV-10` | Bị chặn | Hạ tầng / BE + FE | `[PHASE 2] Android: Xác minh ảnh ký thật Supabase Storage (E5)` |
| `W4/W5`, `R11/DLG01-O5` | Rời hàng chờ khi mất mạng & `DLG-SV-01` khi loại hết hàng trong giờ quầy | Bị chặn | BE / QA + FE Android | `[PHASE 2] Android: Bổ sung dữ liệu loại hết hàng trong giờ quầy cho DLG-SV-01 và W4/W5` |

---

## 8. Bảng tổng kết theo TC

| Nhóm | Đạt | Không đạt | Chưa chạy | Bị chặn | Chưa kết luận | Ghi chú |
|---|---:|---:|---:|---:|---:|---|
| TC-05 / TC-06 (Bậc A: 5 màn × 6 ô) | 29 | 0 | 1 | 0 | 0 | Hộp xem ảnh lớn `SV-10` chưa chạy |
| TC-05 / TC-06 (Bậc B: 13 màn × 3 ô) | 28 | 2 | 6 | 3 | 0 | `SV-06`, `SV-09` ở `320/1,3` (DG-3); `SV-05` (2 ô), `CM-03` (3 ô), `DLG-SV-01` (3 ô) |
| Mục 5.4 (Bàn phím + Tên dài) | 4 | 0 | 0 | 0 | 0 | `KB_CM-01`, `KB_SV-02`, `KB_SV-04`, `DAI` |
| TC-02 (Token + 13 vùng UI) | 14 | 0 | 0 | 0 | 0 | Số đo UI là xấp xỉ trên ảnh chụp |
| TC-04 / TC-11 / TC-14 / TC-15 | 4 | 0 | 0 | 0 | 0 | — |
| TC-10 (9 màn hình × 5 trạng thái) | 43 | 0 | 0 | 0 | 0 | 2 ô `Rỗng` (`SV-01`, `SV-14`) không áp dụng |
| TC-13 (Android) | 1 | 0 | 0 | 1 | 0 | E1–E4 kế thừa `D8989DE6`; E5 bị chặn; đính ảnh không áp dụng |
| Tên truy cập & TalkBack | 1 | 0 | 1 | 0 | 1 | Dump/mã đạt; TalkBack chưa chạy; `SelectView` chưa kết luận |
| Keystore (`KS-01`…`KS-13`) | 11 | 0 | 2 | 0 | 0 | `KS-12` (API ≥ 31), `KS-13` (cloud/chuyển máy) |

---

## 9. Giới hạn kiểm chứng

1. Toàn bộ ca thiết bị chạy trên emulator `Pixel_4` API 29, không phải thiết bị vật lý.
2. `uiautomator dump` chỉ đọc khung view, không đo vùng chạm mở rộng (`TouchDelegate`) và không đo trực tiếp nút × của chip (đã thử chạm riêng cách 20 dp).
3. Số đo tương phản `tuong_phan.py vung` là **xấp xỉ** trên ảnh chụp (có ảnh hưởng khử răng cưa).
4. `TC-10`, `TC-14`, `SV-14` bị chặn và `SV-01` bị chặn dùng `proxy_d29l.py` ngoài repo, không phải phản hồi thật của máy chủ.
5. Emulator API 29 không có TalkBack nên hành vi đọc màn hình thực tế chưa kiểm chứng.
6. Chỉ có một AVD API 29 duy nhất nên nhánh `dataExtractionRules` (API ≥ 31) chưa chạy trên thiết bị.
7. Keystore chỉ chứng minh trên AVD `Pixel_4` API 29 đã ghi nhận.
