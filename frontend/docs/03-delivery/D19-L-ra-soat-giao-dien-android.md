# D19-L — Rà giao diện Android trước khi chuyển sang gói web

Cập nhật: 05/12/2026 · Người lập: Long (FE Android) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` (D19-L); Design-System mục 12 (`TC-01`–`06`, `10`, `11`, `14`, `15`); Frontend-Conventions `9.4`, `10.3`; UI-Screens `3.8`, `3.9`, `4.1`; `frontend/android/CHECKLIST.md`; `frontend/docs/03-delivery/D17-L-tich-hop-that-android.md`.

Quy ước năm mức kết quả: **Đạt**, **Không đạt**, **Chưa chạy**, **Bị chặn**, **Chưa kết luận**. Không ghi **Đạt** nếu chưa có quan sát thật; kết quả test JVM không thay cho kết quả thiết bị. Biên bản không chứa token, mật khẩu, chuỗi kết nối.

---

## 1. Môi trường

| Thành phần | Giá trị |
|---|---|
| Mã nguồn | Nhánh `fix/android-ra-soat-giao-dien-d19l` (tạo từ `develop` @ `8fc2238`) |
| Ngày thực hiện | 05/12/2026 |
| Thiết bị | Emulator `Pixel_4` (`emulator-5554`), `Android SDK built for x86_64`, Android 10 (API 29), kích thước vật lý `1080x2280`, mật độ `440 dpi` |
| Bản dựng APK debug | `com.nhom13.quanlymuontra`, SHA256 đầu vào: `7E75AD416FC62B431EF301DD84743C31F87818CC176BEB9B2F467A8E26693425` |
| API | `backend/src/QuanLyMuonTra.Api` cục bộ (`http://127.0.0.1:5283` ở chế độ A; `http://127.0.0.1:5284` sau proxy ở chế độ B; app debug gọi `http://10.0.2.2:5283/`) |
| CSDL | Supabase môi trường thử, chuỗi kết nối bằng `dotnet user-secrets` |
| Công cụ | `.NET 9.0.320`, `OpenJDK 17.0.20.1`, `Gradle wrapper 8.13`, `adb 1.0.41` (`37.0.0-14910828`), `Python 3.14.7`, `Pillow 12.3.0` |
| Cấu hình màn hình đã dùng | `wm density 320` kết hợp `wm size` `640x1280` (320 dp), `720x1440` (360 dp), `824x1648` (412 dp) và `font_scale` `1.0` / `1.3` |
| Proxy cục bộ | Có dùng `proxy_d19l.py` (chế độ `dai`, `thay /sv/toi`, `loi500`, `cham 12`) đặt ngoài repo |
| Khôi phục thiết bị | Đã chạy `Reset-ThietBi` (`Physical size: 1080x2280`, `Physical density: 440`, `font_scale = 1.0`, tắt daltonizer, `animation_scale = 1`), đã dừng toàn bộ tiến trình backend/proxy |

---

## 2. Mốc cơ sở và kiểm tra dựng/tĩnh

| Lệnh | Mốc đầu (trước sửa) | Kết quả cuối (sau sửa) | Ghi chú |
|---|---|---|---|
| `:app:testDebugUnitTest` | `tests=671 failures=0 errors=0 skipped=0` | `tests=671 failures=0 errors=0 skipped=0` | Test JVM, không thay thế kiểm tra giao diện thiết bị |
| `:app:lintDebug` | 12 errors, 45 warnings (`app/lint.xml` mới tạo) | 0 lỗi mã nguồn; 1 error `PropertyEscape` tại `local.properties:1` (cục bộ máy), 43 warnings | 0 lỗi ở mã sinh `build/generated/openapi/**` |
| `:app:assembleDebug` | `BUILD SUCCESSFUL` | `BUILD SUCCESSFUL` | — |
| `:app:spotlessCheck` | Chưa cấu hình | `spotless` `7.0.3` đã khóa; `spotlessJavaCheck` báo **196 tệp Java** lệch định dạng (wrap Javadoc tiếng Việt > 100 ký tự) | Chưa chạy `spotlessApply` (chờ người dùng chốt phạm vi/diff theo DG-1) |

---

## 3. Kết quả theo tiêu chí

### 3.1 TC-05 — Kích thước 320 / 360 / 412 dp × cỡ chữ 1,0 / 1,3 (và đối chiếu demo ở 360/1,0)

| Màn hình | 320/1,0 | 320/1,3 | 360/1,0 | 360/1,3 | 412/1,0 | 412/1,3 | Lệch demo (360/1,0) | Bằng chứng |
|---|---|---|---|---|---|---|---|---|
| SCR-CM-03 | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chỉ báo giữa màn | Thoáng qua khi mở app; rà `fragment_khoi_dong.xml` sạch |
| SCR-CM-01 | Chưa chạy | Đạt | Đạt | Chưa chạy | Chưa chạy | Chưa chạy | Chữ lỗi theo tài liệu (M-6) | `CM-01_320_1.3_1/kb/loi.png`, `CM-01_360_1.0_1.png` |
| SCR-SV-01 | Đạt | Đạt | Đạt | Đạt | Đạt | Đạt | Khớp bố cục thẻ | `SV-01_320_1.3_1/2.png`, `SV-01_360_1.0_1.png`, `SV-01_412_1.0_1.png` |
| SCR-SV-02 | Chưa chạy | Đạt | Đạt | Chưa chạy | Đạt | Chưa chạy | Khớp | `SV-02_320_1.3_1.png`, `SV-02_360_1.0_1.png`, `SV-02_dai_320_1.3_2.png` |
| SCR-SV-03 | Chưa chạy | Đạt | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chưa đối chiếu ảnh 360 | `SV-03_320_1.3_1.png` |
| SCR-SV-04 | Chưa chạy | Đạt | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chưa đối chiếu ảnh 360 | `SV-04_320_1.3_1/2/3.png` (`tv_don_vi_gio` P-3 bình thường) |
| SCR-SV-05 | Chưa chạy | Đạt | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chưa đối chiếu ảnh 360 | `SV-05_320_1.3_1.png` (không bấm Gửi) |
| SCR-SV-06 | Chưa chạy | Không đạt (P-1 / mã) | Đạt | Chưa chạy | Chưa chạy | Chưa chạy | Khớp | `SV-06_320_1.3_1.png` (tiêu đề rút gọn `…`; mã `YC-261204-000477` gãy dòng), `SV-06_360_1.0_1.png` |
| SCR-SV-07 | Chưa chạy | Đạt | Đạt | Chưa chạy | Chưa chạy | Chưa chạy | Khớp | `SV-07_320_1.3_1.png`, `SV-07_360_1.0_1.png` |
| SCR-SV-08 | Chưa chạy | Đạt | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chưa đối chiếu ảnh 360 | `SV-08_320_1.3_1.png` |
| SCR-SV-09 | Chưa chạy | Không đạt (mã gãy) | Đạt | Chưa chạy | Chưa chạy | Chưa chạy | Khớp | `SV-09_320_1.3_1.png` (`PM-261204-000643` gãy số `3`), `SV-09_360_1.0_1.png` |
| SCR-SV-10 | Chưa chạy | Đạt | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chưa đối chiếu ảnh 360 | `SV-10_320_1.3_1/2.png` |
| SCR-SV-11 | Chưa chạy | Đạt (rỗng) | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Trạng thái rỗng | `SV-11_320_1.3_1.png` |
| SCR-SV-12 | Chưa chạy | Đạt | Đạt | Chưa chạy | Chưa chạy | Chưa chạy | Khớp | `SV-12_320_1.3_1.png`, `SV-12_360_1.0_1.png` |
| SCR-SV-13 | Đạt | **Đã sửa → Đạt** | Đạt | **Đã sửa → Đạt** | Đạt | Đạt | Có chevron theo DS CMP-16 (D16-L #4) | Trước: `SV-13_320_1.3_1.png`; Sau: `SV-13_320_1.3_sau.png`, `SV-13_360_1.3_sau.png`, `SV-13_360_1.0_sau.png` |
| SCR-SV-14 | Chưa chạy | Đạt | Đạt | Chưa chạy | Đạt | Chưa chạy | Khớp | `SV-14_320_1.3_1/2/3.png`, `SV-14_bichan_320_1.3_1/2/3.png` (proxy) |
| DLG-SV-01 | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | — | Cần thao tác ghi `POST /sv/dang-ky-cho` |

### 3.2 TC-06 — Vùng chạm tối thiểu 48 × 48 dp

Đo bằng `uia.py touch` và `uia.py chong` (giới hạn: dump không đo vùng chạm mở rộng `TouchDelegate`/Material):
- **SCR-SV-01, 03, 05, 06, 08, 09, 10, 11, 12, 14, CM-01:** `0` nút `< 48 dp`, `0` cặp chồng lấn.
- **SCR-SV-02:** `0` nút `< 48 dp` ở `360/1.0`; ở `320/1.3` báo 1 `CardView` mép dưới trước khi cuộn (bị cắt bởi viewport, thực tế > 48 dp); 2 cặp chồng lấn 1 dp (`2 px`) giữa các nút trong `MaterialButtonToggleGroup` (viền chung chuẩn Material, không tính lỗi). Chip lọc đóng (×): không có trên màn hình SV.
- **SCR-SV-04:** 2 nút `btn_giam`/`btn_tang` và `et_thoi_gian` báo `< 48 dp` khi đang nằm một phần ở mép dưới trước khi cuộn; khi cuộn vào giữa màn hình đều đạt chuẩn.
- **SCR-SV-07:** ở `320/1.3` nút `btn_tao_moi` báo `cao_dp = 46.0` do chạm mép dưới `ScrollView`; ở `360/1.0` đạt `0` nút `< 48 dp`.
- **SCR-SV-13:** 1 `CardView` ở mép dưới `360/1.0` bị cắt bởi viewport (`30 dp` hiển thị), thẻ đầy đủ > 48 dp.

### 3.3 TC-02 — Tương phản

- **Mức token (`tuong_phan_token.py` trên `ds_colors.xml`):** **Đạt 32/32 cặp** (`khong dat: 0`), khớp DS 5.4.
- **Mức giao diện thực (`tuong_phan_man_hinh.py`, 360/1.0):**
  - Nút chính `Đăng nhập`: `12.11` (yêu cầu `4.5`) → **Đạt**.
  - Nút phụ `Tạo phiếu mới`: `16.13` (yêu cầu `4.5`) → **Đạt**.
  - Chữ phụ `* Bắt buộc`: `5.20` (yêu cầu `4.5`) → **Đạt**.
  - Liên kết `Xem biên bản`: `6.04` (yêu cầu `4.5`) → **Đạt**.
  - Nhãn nav chọn (`Trang chủ`): `16.13`; không chọn (`Tra cứu`): `5.43` → **Đạt**.
  - Badge `Bình thường` (success): `6.60`; `Duyệt hoặc từ chối` (info): `8.81`; `Từ chối` (danger): `6.70`; `Chờ duyệt` / `Không đến nhận` (warning): `6.28` → **Đạt**.
  - Nút vô hiệu `Đăng nhập`: `4.33` (ngoại lệ trạng thái vô hiệu DS 5.4).

### 3.4 TC-04 — Thang xám

Đã bật `accessibility_display_daltonizer_enabled=1`, `daltonizer=0` trên `SCR-SV-01, 02, 06, 13` (`360/1.0`). Mọi trạng thái đều phân biệt được qua biểu tượng (`✓`, `!`, `⚠`, `i`) và chữ rõ ràng; mục đang chọn có dấu `✓` hoặc nền/chữ đậm; không phụ thuộc màu sắc đơn thuần → **Đạt**.

### 3.5 TC-10 — Năm trạng thái vùng dữ liệu (bằng chứng proxy cục bộ)

| Trạng thái | Kết quả | Quan sát thực tế |
|---|---|---|
| Lỗi hệ thống (500) | **Đạt** (proxy `loi500`) | `SCR-SV-02` hiện `"Đã xảy ra lỗi hệ thống."`, `"Mã theo dõi: 00-4bf9…"`, nút `Thử lại`; ô tìm kiếm không biến mất |
| Lỗi mạng | **Đạt** (proxy / mất kết nối) | `SCR-SV-01`, `SCR-SV-02`, `SCR-SV-14` hiện `"Không tải được dữ liệu. Kiểm tra kết nối rồi thử lại."` + nút `Thử lại` |
| Rỗng | **Đạt** (thật ở `SCR-SV-11`) | `SCR-SV-11` hiện `"Bạn chưa có biên bản vi phạm nào"` tông trung tính; các màn khác chưa dựng qua proxy `rong` (**Chưa chạy**) |
| Đang tải / Tải chậm (> 8s) | **Chưa kết luận** | Thử `cham 12` khi bấm `Thử lại` bộ lọc trên `SCR-SV-02`: OkHttp timeout ở ~10s nên chuyển sang lỗi mạng; chưa chụp được dòng `"Hệ thống đang khởi động, vui lòng chờ"` trên `LoadingView` toàn màn |

### 3.6 TC-11 — Định dạng ngày giờ, ngày, tiền, giá trị thiếu

Kiểm bằng `uia.py dinhdang` trên dữ liệu thật và fixture `sv-toi-bi-chan.json` (proxy `thay /sv/toi`):
- Ngày giờ `dd/MM/yyyy HH:mm` (giờ VN = UTC+7): `04/12/2026 11:09`, `04/12/2026 11:11`, `04/12/2026 13:11`, `05/11/2026 14:30` (quy đổi từ `2026-11-05T07:30:00Z`) → **Đạt**.
- Ngày `dd/MM/yyyy`: `31/12/2028`, `30/09/2027` → **Đạt**.
- Tiền: `240.000\u00a0VNĐ` (`dung_khoang_trang_khong_ngat=True`, `dung_cham_nghin=True`) → **Đạt**.
- Giá trị thiếu `—` (`Lúc trả` ở `SCR-SV-10`); thời gian tương đối: `0` trường hợp → **Đạt**.

### 3.7 TC-14 (Tiếng Việt có dấu) và TC-15 (Giảm chuyển động)

- **TC-14:** Qua proxy `dai` trên `SCR-SV-02` ở `320/1.3` (`SV-02_dai_320_1.3_2.png`), chuỗi `"Nguyễn Thị Hương Thiếu phụ kiện đi kèm Đã báo mất ơ ư ă â ê ô đ Ệ Ữ Ặ"` hiển thị đủ dấu, không ô vuông, dấu chồng `Ệ Ữ Ặ` không bị cắt đầu → **Đạt**.
- **TC-15:** Không có hoạt họa tự viết (`Animator`/`.animate(` = 0); khi đặt `window/transition/animator_duration_scale = 0`, chuyển tab và mở/đóng `ChonMotDialogFragment` không có chuyển động trang trí → **Đạt**.

### 3.8 Lỗi nhãn và 3.9 TC-01

- **Lỗi nhãn:** Không phát hiện thiếu nhãn, sai chính tả hay lẫn tiếng Anh ở các màn đã chụp. Phát hiện 1 lỗi `ContentDescription` ở `dialog_xem_anh.xml:14` qua Lint (đã sửa).
- **TC-01 (rà tĩnh + `TokenThietKeTest`):** Sạch (`0` mã màu thô, `0` `px`, `0` `dp/sp` thô trong layout/nav/color, `0` màu nguyên thủy ngoài `ds_colors.xml`, `0` `Toast/Snackbar/Log.`, `0` chữ cứng trong layout, `16/16` fragment trong `nav_graph.xml`) → **Đạt**.

### 3.10 Checklist theo từng SCR

| Màn hình | TC-05 | TC-06 | TC-04 | TC-10 | TC-11 | TC-14 | TC-15 | TC-01 | Lỗi còn lại |
|---|---|---|---|---|---|---|---|---|---|
| SCR-CM-03 | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | — | — | — | Đạt | — |
| SCR-CM-01 | Đạt | Đạt | Chưa chạy | Chưa chạy | — | Đạt | Đạt | Đạt | — |
| SCR-SV-01 | Đạt | Đạt | Đạt | Đạt (mạng) | — | Đạt | Đạt | Đạt | — |
| SCR-SV-02 | Đạt | Đạt | Đạt | Đạt (500, mạng) | — | Đạt | Đạt | Đạt | — |
| SCR-SV-03 | Đạt | Đạt | Chưa chạy | Chưa chạy | — | Chưa chạy | Đạt | Đạt | — |
| SCR-SV-04 | Đạt | Đạt | Chưa chạy | Chưa chạy | — | Chưa chạy | Đạt | Đạt | — |
| SCR-SV-05 | Đạt | Đạt | Chưa chạy | Chưa chạy | — | Chưa chạy | Đạt | Đạt | — |
| SCR-SV-06 | Không đạt (320/1,3) | Đạt | Đạt | Chưa chạy | Đạt | Chưa chạy | Đạt | Đạt | P-1 tiêu đề rút gọn, mã phiếu gãy dòng ở 320/1,3 |
| SCR-SV-07 | Đạt | Đạt | Chưa chạy | Chưa chạy | Đạt | Chưa chạy | Đạt | Đạt | — |
| SCR-SV-08 | Đạt | Đạt | Chưa chạy | Chưa chạy | Đạt | Chưa chạy | Đạt | Đạt | — |
| SCR-SV-09 | Không đạt (320/1,3) | Đạt | Chưa chạy | Chưa chạy | Đạt | Chưa chạy | Đạt | Đạt | Mã `PM-261204-000643` gãy số `3` ở 320/1,3 |
| SCR-SV-10 | Đạt | Đạt | Chưa chạy | Chưa chạy | Đạt | Chưa chạy | Đạt | Đạt | — |
| SCR-SV-11 | Đạt (rỗng) | Đạt | Chưa chạy | Đạt (rỗng) | Chưa chạy | Chưa chạy | Đạt | Đạt | Chờ API D18-K/D19-K |
| SCR-SV-12 | Đạt | Đạt | Chưa chạy | Chưa chạy | Đạt | Chưa chạy | Đạt | Đạt | — |
| SCR-SV-13 | **Đã sửa → Đạt** | Đạt | Đạt | Chưa chạy | Đạt | Chưa chạy | Đạt | Đạt | — |
| SCR-SV-14 | Đạt | Đạt | Chưa chạy | Đạt (mạng) | Đạt | Chưa chạy | Đạt | Đạt | — |
| DLG-SV-01 | Chưa chạy | Chưa chạy | Chưa chạy | — | — | — | — | Đạt | Cần thao tác ghi để dựng |

---

## 4. Lỗi đã sửa

| ID | Màn hình / Phạm vi | Cấu hình tái hiện | Nguyên nhân | Tệp đã sửa | Kết quả sau sửa | Test |
|---|---|---|---|---|---|---|
| L-01 | SCR-SV-13 | `320/1,3`, `360/1,3` | `tv_thoi_diem` (`0dp`, `weight=1`) bị `sb_loai` ép vào cột hẹp bên phải, bẻ thành 3–6 dòng | `frontend/android/app/src/main/res/layout/item_thong_bao.xml` | `SV-13_320_1.3_sau.png`, `SV-13_360_1.3_sau.png`, `SV-13_360_1.0_sau.png`: xuống dòng nguyên vẹn khi hẹp, giữ nguyên 1 dòng ở `360/1,0` | `testDebugUnitTest` 671/671 PASS |
| L-02 | Lint (`ContentDescription`) | Tĩnh | `img_anh_lon` chưa có `android:contentDescription` mặc định trong XML (dù Java set động) | `frontend/android/app/src/main/res/layout/dialog_xem_anh.xml` | Hết lỗi `ContentDescription` ở `lintDebug` | `lintDebug` 0 lỗi mã nguồn |
| L-03 | Lint (`UnusedResources`) | Tĩnh | `gui_thanh_cong_tieu_de` và `gui_thanh_cong_noi_dung` không còn được dùng | `frontend/android/app/src/main/res/values/strings.xml` | Hết 2 cảnh báo `UnusedResources`, đã cập nhật chú thích D11-L | `testDebugUnitTest` 671/671 PASS |
| L-04 | Lint (`NewApi`) | Tĩnh | 10 `<style>` dùng `android:lineHeight` (API 28) trên `minSdk 26` | `frontend/android/app/src/main/res/values/ds_type.xml` | Đổi sang `lineHeight` (AppCompat/Material); hết 10 lỗi `NewApi` | `lintDebug` 0 lỗi mã nguồn |

---

## 5. Sai lệch / lỗi còn lại

| ID | Màn hình | Mô tả | Vì sao chưa sửa | Ai quyết định |
|---|---|---|---|---|
| P-1 | SCR-SV-06 | Tiêu đề `Phiếu yêu cầu của…` bị rút gọn ở `320 dp / 1,3` | **DG-3:** DS/UI-Screens không quy định tiêu đề thanh tiêu đề nhiều dòng | Nhóm / Architect |
| C-01 | SCR-SV-06, SCR-SV-09 | Ở `320 dp / 1,3`: `YC-261204-000477 · Phòng Thiết bị A` và `PM-261204-000643` bị gãy dòng ở chữ số cuối do chung hàng ngang với badge | **DG-3:** đổi sang xếp 2 dòng sẽ khác bố cục demo | Nhóm / Architect |
| E-01 | Môi trường cục bộ | `lintDebug` báo 1 lỗi `PropertyEscape` ở `frontend/android/local.properties:1` | Tệp máy cục bộ (ignored trong Git), không sửa trong repo | Máy cá nhân |
| SP-01 | Toàn gói Android | `:app:spotlessJavaCheck` báo 196 tệp Java lệch định dạng (Javadoc > 100 ký tự) | **DG-1:** tránh diff lớn hàng loạt trên 196 tệp khi chưa chốt phạm vi `spotlessApply` | Người dùng / Nhóm |

---

## 6. Phần chưa tích hợp

- **SCR-SV-11 (Biên bản và phí phạt)** và phần biên bản/phí phạt tại **SCR-SV-01**, **SCR-SV-12**, **SCR-SV-14**: tích hợp thật **chờ API D18-K và D19-K**. D19-L chỉ kiểm hình thức trạng thái rỗng thật trên `SCR-SV-11` và chế độ `TAM_KHOA` bằng fixture `sv-toi-bi-chan.json` qua proxy cục bộ; không kết luận tích hợp thật.

---

## 7. Giới hạn kiểm chứng

1. Kiểm chứng trên emulator `Pixel_4` API 29 (`Android 10`), chưa có thiết bị thật hay API ≥ 31.
2. `uiautomator dump` đo khung view, không đo vùng chạm mở rộng (`TouchDelegate`/Material) hay nút đóng (×) của chip.
3. Đo tương phản bằng `tuong_phan_man_hinh.py` là xấp xỉ trên ảnh chụp.
4. Các ca `dai`, `thay /sv/toi`, `loi500`, `cham 12` là bằng chứng **proxy cục bộ**, không phải phản hồi thật từ máy chủ.
5. `testDebugUnitTest` chạy trên JVM, không thay thế kiểm chứng giao diện trên thiết bị.
6. Các ô ghi `Chưa chạy` trong mục 3.1/3.5/3.10 chưa thực hiện do ưu tiên các cấu hình xấu nhất (`320/1,3`) và chuẩn đối chiếu (`360/1,0`), hoặc cần thao tác ghi dữ liệu (`DLG-SV-01`).

---

## 8. Việc còn OPEN

| Việc | Cần ai |
|---|---|
| Chốt chạy `spotlessApply` (196 tệp Java) hoặc giữ kiểm tra cấu hình | Người dùng / Nhóm |
| Quyết định xử lý tiêu đề dài P-1 và gãy dòng mã phiếu ở `320/1,3` (DG-3) | Nhóm / Architect |
| Kiểm tra TalkBack, tên truy cập, `accessibilityLiveRegion` | D29-L |
| Dữ liệu thật cho `TAM_KHOA`, `DLG-SV-01`, trạng thái rỗng từng màn | Lợi / Khôi hoặc người dùng |
| Tích hợp thật biên bản và phí phạt | API D18-K / D19-K |
| E2E hai giao diện trên RC30 | D30-L |
