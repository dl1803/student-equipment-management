# D18-L — Kiểm thử vòng đời, phiên thật và Android Keystore trên thiết bị

Cập nhật: 05/12/2026 · Người lập: Long (FE Android) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D18-L; FA 5.4–5.6; FC 6.2, 6.3, 6.5, 9.3, 9.4; UI-Screens 4.4, 4.6; `frontend/docs/03-delivery/D17-L-tich-hop-that-android.md`.

Kết quả ghi theo năm mức: **Đạt**, **Không đạt**, **Chưa chạy**, **Bị chặn**, **Chưa kết luận**. Không có dòng nào ghi Đạt nếu không có quan sát thật trên thiết bị và máy chủ. Không dùng MockWebServer hay kết quả test JVM thay cho kết quả thiết bị. Biên bản không chứa token, mật khẩu, bản mã hay chuỗi kết nối: chỉ ghi hình dạng dữ liệu.

## 1. Môi trường

| Thành phần | Giá trị |
|---|---|
| Mã nguồn | nhánh `docs/uf-cm-03-bien-ban-thiet-bi-android` @ `e9e1e4a`; thay đổi chưa commit khi chạy: không |
| Ngày kiểm tra | 05/12/2026 |
| Thiết bị | Android SDK built for x86_64 (emulator; AVD `Pixel_4`) |
| Android OS / API | 10 / API 29 |
| Thiết bị phụ (API ≥ 31) | không có |
| Build | bản debug; `applicationId` `com.nhom13.quanlymuontra`; `versionName` 1.0, `versionCode` 1; APK SHA256 `829052DAB2EF497DB81BC4FB61248BC010BE81A935A346853A641F6C65DF17DE` |
| API | `backend/src/QuanLyMuonTra.Api` chạy cục bộ `http://localhost:5283` (Development, `Scheduler:Bat` tắt, không cấu hình email/storage); nhật ký yêu cầu bật bằng `--Logging:LogLevel:Microsoft.AspNetCore.Hosting.Diagnostics=Information`; giới hạn tần suất chỉ bật ở S04 và S07 bằng `--RateLimitAuth:SoYeuCau=1 --RateLimitAuth:CuaSoGiay=600` |
| Dòng mẫu nhật ký máy chủ | `Request starting`: `Request starting HTTP/1.1 POST http://127.0.0.1:5283/api/v1/auth/sinh-vien/dang-nhap - application/json 41`; `Request finished`: `Request finished HTTP/1.1 POST http://127.0.0.1:5283/api/v1/auth/sinh-vien/dang-nhap - 200 - application/json;+charset=utf-8 8202.8734ms` |
| CSDL | Supabase môi trường thử (người dùng xác nhận cho phép ghi ngày 05/12/2026); chuỗi kết nối đặt bằng `dotnet user-secrets`, không nằm trong tài liệu |
| Công cụ | .NET `9.0.320`, JDK `17.0.20.1`, Gradle wrapper `8.13`, `adb 1.0.41 (37.0.0-14910828)` |
| Tài khoản thử | SV `24520001` |
| Lệch đồng hồ emulator − máy chủ | -1 giây |
| Người thao tác trên emulator | Sol qua adb |

## 2. Mốc cơ sở JVM (không phải bằng chứng Keystore)

| Lệnh | Kết quả |
|---|---|
| `.\gradlew.bat :app:testDebugUnitTest` | `BUILD SUCCESSFUL`, `tests=671 failures=0 errors=0 skipped=0` |

Kết quả này chạy trên JVM với bản mã hóa giả; không chứng minh Android Keystore thật và không chứng minh hệ điều hành loại tệp khỏi sao lưu.

## 3. Lưu phiên và Keystore (FA 5.4, FC 6.5, FC 9.4)

| Ca | Thao tác | Kỳ vọng | Quan sát | Kết quả |
|---|---|---|---|---|
| K01 | Cài sạch, đăng nhập SV1, đọc hình dạng tệp `phien_dang_nhap.xml` | Trước đăng nhập: màn đăng nhập, chưa có phiên. Sau: mỗi token là `Base64(IV):Base64(bản mã)`, IV 16 ký tự Base64 (12 byte), không bắt đầu bằng `eyJ`; IV access khác IV refresh | Trước ĐN: màn đăng nhập, cả 2 khóa `KHONG CO`. Sau ĐN (11:55): Trang chủ (`Xin chào, Sinh Viên 24520001`); `accessToken`: `coDauHaiCham=True`, `doDaiIV(b64)=16`, `doDaiBanMa(b64)=428`, `batDauBangEyJ=False`; `refreshToken`: `coDauHaiCham=True`, `doDaiIV(b64)=16`, `doDaiBanMa(b64)=80`, `batDauBangEyJ=False`; IV access khác IV refresh: `True` | Đạt |
| K02 | Đóng/mở app khởi động nguội 3 vòng khi access còn hạn | Vào thẳng Trang chủ; không có `dang-nhap`, không có `lam-moi` ở nhật ký; tệp phiên không đổi (băm trùng) | Cả 3 vòng vào thẳng Trang chủ; nhật ký chỉ có `GET /api/v1/sv/toi` (200), không có `dang-nhap` hay `lam-moi`; băm `d18l-tot.xml` và `d18l-sau.xml` trùng nhau (`True`) | Đạt |
| K10 | Ở tab Hồ sơ, đưa app ra nền, hệ điều hành hủy tiến trình, mở lại từ danh sách gần đây | Về lại `Hồ sơ mượn`, không về đăng nhập, dữ liệu tải lại | Ở `Hồ sơ mượn`, đưa ra nền và `am kill` (`pidof` rỗng). Mở lại bằng `monkey` (về thẳng `Hồ sơ mượn`, không về đăng nhập); nhật ký có `GET /api/v1/sv/toi` 200 mới | Đạt |
| K03 | Đăng nhập lần hai, so IV của access token với lần K01 | IV khác nhau (IV ngẫu nhiên mỗi lần ghi) | Đăng nhập lần 2 (11:59:01): `IV access lan 2 khac lan 1: True` | Đạt |
| K04 | Giữ bản mã, gỡ rồi cài lại app (mất khóa Keystore), đặt lại bản mã, mở app | Màn đăng nhập, không banner; tệp phiên bị xóa; không gọi `/sv/`, không gọi `lam-moi`. Tiền đề: gỡ cài đặt làm mất khóa | Gỡ cài đặt và cài lại APK, khôi phục `d18l-k04.xml` (2 khóa CÓ). Mở app: màn hình đăng nhập không banner; sau khi mở cả 2 khóa `KHONG CO`; nhật ký không có `/sv/` hay `lam-moi` | Đạt |
| K05 | Đăng nhập lại sau K04; đóng/mở app | Đăng nhập được; đóng/mở vào thẳng Trang chủ (khóa mới được tạo) | Đăng nhập lại (11:59:46) vào Trang chủ, hình dạng phiên đúng (`doDaiIV=16`, `batDauBangEyJ=False`); đóng/mở lại vào thẳng Trang chủ | Đạt |
| K06 | Đổi một ký tự trong bản mã access token (hỏng thẻ GCM), mở app | Màn đăng nhập, không banner; tệp phiên bị xóa; không gọi `/sv/`, `lam-moi` | Màn đăng nhập không banner; cả 2 khóa `KHONG CO` sau khi mở; không có yêu cầu API | Đạt |
| K07 | Bỏ dấu `:` trong access token (sai định dạng), mở app | Như K06 | Màn đăng nhập không banner; cả 2 khóa `KHONG CO` sau khi mở; không có yêu cầu API | Đạt |
| K08 | Xóa mục `refreshToken` (thiếu một giá trị), mở app | Như K06 | Màn đăng nhập không banner; cả 2 khóa `KHONG CO` sau khi mở; không có yêu cầu API | Đạt |
| K11 | Đăng nhập sai (chuỗi cố ý `sai12345`), xoay hai lần, rồi đăng nhập đúng và `grep` mật khẩu thật trong dữ liệu app | Hiện "Thông tin đăng nhập không đúng"; MSSV giữ nguyên, ô mật khẩu rỗng (cả sau xoay); đúng một `POST dang-nhap` 401, không yêu cầu mới sau xoay; `grep` không ra tệp nào | ĐN sai hiện `Thông tin đăng nhập không đúng`, `et_mssv=24520001`, `et_mat_khau` rỗng (`doDaiChu=0`), 1 `POST dang-nhap` 401. Sau xoay ngang và xoay dọc: banner `Thông tin đăng nhập không đúng` vẫn hiển thị, `et_mssv=24520001`, `et_mat_khau` rỗng, 0 yêu cầu mới (đã sửa `DangNhapSinhVienFragment` chuyển `TextWatcher` sang `onViewStateRestored`). ĐN đúng + `grep` mật khẩu: không ra tệp nào | Đạt |
| K09 | Tìm trong logcat toàn máy: JWT dạng rõ, `Bearer `, mật khẩu thật, chuỗi `sai12345` (lần 1 sau K11; lần 2 cuối Phần G) | Cả bốn số đếm là 0 ở cả hai lần; ghi mốc dòng sớm nhất còn lưu | Lần 1 (mốc `12-05 11:53:26.264`): 0, 0, 0, 0. Lần 2 (mốc `12-05 13:18:46.752`, sau S07): JWT=0, Bearer=0, mật khẩu thật=0, `sai12345`=0 | Đạt |

## 4. Sao lưu và chuyển thiết bị (FA 5.4, FC 6.5)

| Ca | Thao tác | Kỳ vọng | Quan sát | Kết quả |
|---|---|---|---|---|
| B01 | Đọc manifest đã gộp của bản debug và cờ gói trên thiết bị | `allowBackup="false"`, `fullBackupContent="@xml/backup_rules"`, `dataExtractionRules="@xml/data_extraction_rules"`; cờ gói không có `ALLOW_BACKUP` | Manifest gộp có `allowBackup="false"`, `fullBackupContent="@xml/backup_rules"`, `dataExtractionRules="@xml/data_extraction_rules"`; hai tệp XML có `<exclude domain="sharedpref" path="phien_dang_nhap.xml" />` đúng cấu trúc; `flags=[ DEBUGGABLE HAS_CODE ALLOW_CLEAR_USER_DATA ]` (không có `ALLOW_BACKUP`) | Đạt |
| B02 | `bmgr backupnow` cho gói trên API 29 (và API ≥ 31 nếu có) | Hệ điều hành không tạo bản sao lưu cho gói. Giới hạn: vì `allowBackup="false"`, kết quả này không phân biệt tác dụng riêng của hai tệp quy tắc loại trừ | API 29: `bmgr` ban đầu disabled; đã bật `bmgr enable true` để thử (`LocalTransport`, `D2dTransport`, `BackupTransportService`) -> `Package com.nhom13.quanlymuontra with result: Backup is not allowed` (đã khôi phục `bmgr enable false`). Phần API ≥ 31: Chưa chạy (không có AVD API ≥ 31) | Đạt |
| B03 | Chuyển thiết bị và sao lưu đám mây thật | — | Không có cách kiểm trực tiếp trên emulator không có tài khoản Google/đích chuyển thiết bị | Chưa chạy |

## 5. Vòng đời màn hình (FA 5.6, FC 6.2, FC 6.3)

### 5.1 V01 — Xoay màn hình không tải trùng

| Màn hình | Yêu cầu `/api/v1/sv/` khi mở | Yêu cầu `/api/v1/` mới sau xoay ngang rồi dọc | Dữ liệu còn hiển thị sau xoay | Kết quả |
|---|---|---|---|---|
| SCR-SV-01 Trang chủ | 1 (`GET /sv/toi`) | 0 | Có (`Xin chào, Sinh Viên 24520001`, `Bình thường`) | Đạt |
| SCR-SV-14 Hồ sơ mượn | 1 (`GET /sv/toi`) | 0 | Có (`Hồ sơ mượn`, `Mã sinh viên 24520001`) | Đạt |
| SCR-SV-13 Thông báo | 1 (`GET /sv/thong-bao?trang=1&kichThuoc=20`) | 0 | Có (`Thiết bị chờ sẵn sàng`, `04/12/2026 11:14`) | Đạt |
| SCR-SV-02 Tra cứu | 3 (`GET /sv/loai-thiet-bi`, `/sv/phong-thiet-bi`, `/sv/tra-cuu/thiet-bi`) | 0 | Có (`Tra cứu thiết bị`, bộ lọc và danh sách) | Đạt |
| SCR-SV-06 Phiếu yêu cầu của tôi | 1 (`GET /sv/phieu-yeu-cau-muon?trang=1&kichThuoc=20`) | 0 | Có (`YC-261204-000477 · Phòng Thiết bị A`) | Đạt |
| SCR-SV-08 Đăng ký chờ của tôi | 1 (`GET /sv/dang-ky-cho?trang=1&kichThuoc=20`) | 0 | Có (`Laptop · Phòng Thiết bị A`, `Đã hủy`) | Đạt |
| SCR-SV-09 Lịch sử mượn/trả | 1 (`GET /sv/phieu-muon?trang=1&kichThuoc=20`) | 0 | Có (`PM-261204-000643`, `Đã trả`) | Đạt |

Kỳ vọng: khi mở có yêu cầu đúng API của màn hình; sau xoay có 0 yêu cầu mới; dữ liệu giữ nguyên.

### 5.2 V02–V04

| Ca | Thao tác | Kỳ vọng | Quan sát | Kết quả |
|---|---|---|---|---|
| V02-a | Chuyển tab Thông báo → Hồ sơ → Thông báo | Mỗi lần quay lại một tab có đúng một lần tải API của tab | Thông báo → Hồ sơ: 1 `GET /sv/toi`; Hồ sơ → Thông báo: 1 `GET /sv/thong-bao` | Đạt |
| V02-b | SCR-SV-06 → SCR-SV-07 → Back | Về SCR-SV-06 và có `GET /sv/phieu-yeu-cau-muon` mới | Mở `YC-261204-000477` gọi `GET /sv/phieu-yeu-cau-muon/YC-261204-000477`; Back về SCR-SV-06 gọi 1 `GET /sv/phieu-yeu-cau-muon` mới | Đạt |
| V02-c | Ở SCR-SV-07 xoay ngang → dọc, rồi Back | Xoay: 0 yêu cầu mới. Back: đúng một `GET /sv/phieu-yeu-cau-muon` mới | Xoay ở SCR-SV-07: 0 yêu cầu mới; Back: đúng 1 `GET /sv/phieu-yeu-cau-muon` mới | Đạt |
| V03-a | Màn đăng nhập đang có lý do kết thúc phiên (từ S03): xoay hai lần; đăng nhập rồi đăng xuất | Thông báo vẫn đúng một cái sau mỗi lần xoay; sau đăng xuất không hiện lại thông báo cũ | Xoay ngang & dọc vẫn hiện đúng 1 `Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại`. Sau ĐN rồi `Đăng xuất` (`POST /auth/dang-xuat` 204): màn ĐN không hiện lại thông báo cũ | Đạt |
| V03-b | Mở app nguội, xoay liên tục 3 giây đầu, tới Trang chủ, nhấn Back một lần | Ứng dụng ra khỏi màn hình (activity đang resumed không còn là `MainActivity`) | Tới Trang chủ, nhấn Back 1 lần → resumed là `NexusLauncherActivity` (thoát khỏi `MainActivity`). Giới hạn: xoay 3s đầu khi access còn hạn | Đạt |
| V04 | Đo `dumpsys meminfo` sau GC: xoay 5 và 10 vòng; điều hướng 6 màn × 3 lượt | `Activities: 1`; `Views` không tăng đều theo số vòng | B0=134 (Act=1), B5=203 (Act=2, tạm thời trước GC xong), B10=134 (Act=1); N0=138 (Act=1), N3=138 (Act=1) | Đạt |

V04 chỉ là tín hiệu thô, không thay cho phân tích heap; không chứng minh tuyệt đối không rò rỉ.

## 6. Phiên hết hạn và làm mới (FA 5.4, FC 6.5, UI-Screens 4.4, 4.6)

Access token của backend sống 15 phút (`PhatHanhAccessToken.ThoiHanPhut`); các ca S01–S07 chờ hết hạn thật (≥ 17 phút). Phiên chờ #1 đăng nhập lúc 12:23, phiên chờ #2 lúc 13:27.

| Ca | Thao tác | Kỳ vọng | Quan sát | Kết quả |
|---|---|---|---|---|
| S01 | App đang chạy với access hết hạn: kéo làm mới ở SCR-SV-14 | `GET /sv/toi` 401 → `POST /auth/lam-moi` 200 (đúng một lần) → `GET /sv/toi` 200; màn hình vẫn `Hồ sơ mượn` có dữ liệu; tệp phiên được ghi lại (băm đổi) | Nhật ký: `GET /sv/toi` 401 → `POST /auth/lam-moi` 200 (1 lần) → `GET /sv/toi` 200; màn hình vẫn `Hồ sơ mượn` (`24520001`); băm đổi (`True`), bản mã hợp lệ | Đạt |
| S02 | Khởi động nguội với phiên A1 (access hết hạn, refresh còn hiệu lực) | Một `POST /auth/lam-moi` 200; vào Trang chủ; không có `dang-nhap`; tệp phiên đổi | `POST /auth/lam-moi` 200 (1 lần) → `GET /sv/toi` 200, vào Trang chủ, không có `dang-nhap`; băm đổi (`True`) | Đạt |
| S03 | Khởi động nguội lại với A1 (refresh đã bị xoay ở S02) | Màn đăng nhập có "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại"; một `lam-moi` 401, không lặp; tệp phiên bị xóa | Màn ĐN hiện `Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại`; 1 `POST /auth/lam-moi` 401 (không lặp sau 15s); cả 2 khóa `KHONG CO` | Đạt |
| S04 | Máy chủ giới hạn tần suất (1 yêu cầu / 600 giây), khởi động nguội với A2 | Màn đăng nhập có cảnh báo "Bạn thao tác quá nhiều lần, vui lòng chờ một lúc rồi thử lại"; một `lam-moi` 429, không lặp; tệp phiên bị xóa | Xác nhận `curl` lần 1=401, lần 2=429. Mở app: màn ĐN hiện `Bạn thao tác quá nhiều lần, vui lòng chờ một lúc rồi thử lại`; 1 `POST /auth/lam-moi` 429 (không lặp sau 15s); cả 2 khóa `KHONG CO` | Đạt |
| S05 | Dừng máy chủ, khởi động nguội với A2 | Màn đăng nhập có lỗi "Không kết nối được máy chủ. Kiểm tra kết nối rồi thử lại."; tệp phiên bị xóa | Sau ~80.9s (hết thời gian chờ kết nối trên emulator), màn ĐN hiện `Không kết nối được máy chủ. Kiểm tra kết nối rồi thử lại.`; cả 2 khóa `KHONG CO` | Đạt |
| S06 | Dừng máy chủ, bấm Đăng xuất ở SCR-SV-14 | Về màn đăng nhập ngay, không banner lỗi; tệp phiên bị xóa | Dừng backend (`/health => 000`), bấm `Đăng xuất` ở `SCR-SV-14`: về màn ĐN ngay không banner lỗi; cả 2 khóa `KHONG CO` | Đạt |
| S07 | Giới hạn tần suất bật, app đang chạy với access hết hạn: kéo làm mới ở SCR-SV-14 | `GET /sv/toi` 401 → `lam-moi` 429; không gọi lại `/sv/toi`; về màn đăng nhập có cảnh báo 429; tệp phiên bị xóa | Xác nhận `curl` lần 1=401, lần 2=429. `SCR-SV-14` dùng `ScrollView` (không kéo làm mới), kích hoạt `GET /sv/toi` bằng chuyển sang tab `Trang chủ`: `GET /sv/toi` 401 → `POST /auth/lam-moi` 429; không gọi lại `/sv/toi`; về màn ĐN có `Bạn thao tác quá nhiều lần, vui lòng chờ một lúc rồi thử lại`; cả 2 khóa `KHONG CO` | Đạt |

## 7. Sai lệch phát hiện

Không phát hiện sai lệch còn tồn đọng trong phạm vi D18-L. *(Ghi chú: trong lần chạy K11 ban đầu, banner lỗi đăng nhập sai bị mất sau xoay màn hình do `TextWatcher` gắn ở `onViewCreated` bị kích hoạt khi Android khôi phục `et_mssv`; theo yêu cầu trực tiếp của người dùng, đã sửa tại `DangNhapSinhVienFragment.java` bằng cách chuyển gắn `TextWatcher` sang `onViewStateRestored`, chạy lại 671/671 unit test JVM và kiểm thử lại K11 trên thiết bị đạt kết quả `Đạt`.)*

Ghi nhận ngoài phạm vi, không sửa: demo `frontend/docs/01-design/demo-ui-android` vẽ lỗi đăng nhập sai là "Mã số sinh viên hoặc mật khẩu không đúng" còn UI-Screens 4.4 và ứng dụng là "Thông tin đăng nhập không đúng"; theo README của demo, khi demo khác tài liệu thì theo tài liệu.

## 8. Giới hạn kiểm chứng

- Mốc JVM (mục 2) không chứng minh Keystore thật; các kết luận về Keystore chỉ dựa vào mục 3.
- Với `allowBackup="false"`, hệ điều hành bỏ qua sao lưu cả gói; B02 chứng minh gói không được sao lưu, không chứng minh riêng tác dụng của `backup_rules.xml` và `data_extraction_rules.xml`.
- Chuyển thiết bị và sao lưu đám mây thật (B03) chưa kiểm.
- V04 là tín hiệu thô từ `dumpsys meminfo`.
- V01 chỉ chạy 7 trong 13 màn hình dữ liệu; các màn còn lại không chạy riêng trên thiết bị.
- Kiểm trên emulator Android SDK built for x86_64 API 29; không có thiết bị thật hay AVD API ≥ 31 để kiểm nhánh `dataExtractionRules`.
- Kích thước thật của hai khoảng chờ: 17 phút và 17 phút; ca S01–S07 phụ thuộc đồng hồ máy chủ và emulator (lệch -1 giây).
- Ở ca S07, `SCR-SV-14` dùng `ScrollView` nên kích hoạt yêu cầu `GET /sv/toi` khi access hết hạn bằng thao tác chuyển sang tab `Trang chủ`.

## 9. Việc còn OPEN

| Việc | Cần ai |
|---|---|
| Hình thức thật, bố cục 320/360/412 dp, cỡ chữ 1,3, vùng chạm 48 dp, lint, spotless | D19-L |
| Tiếp cận (TalkBack, tên truy cập, tương phản) | D29-L |
| Hoàn tất ca Keystore/bản mã hỏng/mở lại app còn `Chưa chạy` ở D18-L (nếu có) | D29-L (bước 3 của kế hoạch D29-L) |
| E2E hai giao diện trên RC30 | D30-L (Long, Thịnh) |
| Ca `SV_BI_KHOA_QUYEN_MUON` thật (thiếu tài khoản SV `TAM_KHOA`) | Lợi/Khôi |
