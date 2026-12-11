# D27-L — Kiểm tra ảnh ký hết hạn, mất mạng và write đã phát trên Android

Cập nhật: 10/12/2026 · Người lập: Long (FE Android) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D27-L; FA 3.9, 3.11, 5.6, 5.7; FC 9.3; DS TC-13.

Quy ước năm mức kết quả: **Đạt**, **Không đạt**, **Chưa chạy**, **Bị chặn**, **Chưa kết luận**. Dòng **Đạt** là quan sát thật trên thiết bị và/hoặc proxy kiểm thử; ảnh giả và proxy là dữ liệu kiểm thử, không phải Storage thật (trừ E5).

---

## 1. Môi trường

| Thành phần | Giá trị |
|---|---|
| Mã nguồn | nhánh `test/anh-ky-mat-mang-write-da-phat-android` (tách từ `test/uf-e2e-03-android-bien-ban-vi-pham-mo-khoa` commit `9e72df4`; commit sửa lỗi F-01: `bc0d289`) |
| Ngày kiểm thử | 10/12/2026 |
| API & Proxy | `backend/src/QuanLyMuonTra.Api` chạy cục bộ tại `http://127.0.0.1:5290` (`ASPNETCORE_ENVIRONMENT=Development`); proxy kiểm thử `D27LProxy.java` nghe cổng `5283` chuyển tiếp tới `5290` |
| CSDL | Supabase môi trường thử (chuỗi kết nối đặt trong `dotnet user-secrets`, không lưu trong báo cáo) |
| Android | emulator `Pixel_4`, API 29 (`emulator-5554`); bản debug trỏ `http://10.0.2.2:5283/` |
| Công cụ | `.NET 9.0.320`, OpenJDK `17.0.20.1`, Gradle wrapper, `adb 1.0.41` (`37.0.0-14910828`) |
| SHA256 APK | Trước sửa (`app-truoc.apk`): `58CA5D82E34F6FA3FFE20D46503F2F7B67BBD9D9F69751BA50096DC3E0137DFF`; Sau sửa (`app-sau.apk`): `D8989DE60A2E8FEB5871F6D6BC11F4A19C96BD309D9986DA9288F7ED627B665B` |
| Mốc JVM | Trước sửa: `tests=672 failures=0 errors=0 skipped=0`; Sau sửa & hồi quy cuối: `tests=673 failures=0 errors=0 skipped=0` |
| Lint | Trước & sau sửa giữ nguyên `1 error, 44 warnings` (`PropertyEscape` tại `frontend/android/local.properties`, lỗi máy cục bộ đã biết; không phát sinh lỗi mới ở `UngDung.java` và `UngDungNhatKyAnhD27Test.java`) |
| Supabase Storage | Chưa cấu hình (`dotnet user-secrets list` không có khóa `Supabase:Url` / `Supabase:ServiceRoleKey`) |
| Tài khoản thử | SV1 `24520001`; SV2 `24520000`; NV `nvthu01` |
| Thư mục bằng chứng ngoài repo | `%TEMP%\d27l` (`L01-truoc.log`/`.png`, `L01-sau.log`/`.png`, `E1.png`/`.xml`, `E2a.png`/`.xml`, `E2b.png`/`.xml`, `E4a.png`/`.xml`, `E4b.png`/`.xml`, `W1a.png`/`.xml`, `W1b.png`/`.xml`, `W2a-1/2/3.png`/`.xml`, `W2b.png`/`.xml`, `W3.png`/`.xml`, `S2a.png`/`.xml`, `S2b.png`/`.xml`, `app-truoc.apk`, `app-sau.apk`, `D27LProxy.java`) |

---

## 2. Ca L01 — log URL ký (trước/sau sửa)

| Mốc | Số dòng `D27L-FAKE-TOKEN` | Số dòng `Load failed for` | Trích bằng chứng / Quan sát | Kết quả |
|---|---|---|---|---|
| Trước sửa (`app-truoc.apk`) | 8 | 4 | `12-10 15:25:45.759 W/Glide ( 6932): Load failed for [http://10.0.2.2:5283/__anh/lan1/d27l-0.png?token=D27L-FAKE-TOKEN-lan1] with dimensions [242x242]`; màn hình hiện `"Không tải được ảnh"` | **Không đạt** (F-01 tái hiện) |
| Sau sửa (`bc0d289`, `app-sau.apk`) | 0 | 0 | Logcat không còn dòng `Load failed for` hay `D27L-FAKE-TOKEN`; màn hình vẫn hiển thị khối `"Không tải được ảnh"` trên phiếu `PM-261209-001270` | **Đạt** |

---

## 3. Ảnh hết hạn (E1–E5)

| Ca | Thao tác | Kỳ vọng | Quan sát (số `GET chi tiết`, số lần `lan`, chữ trên màn hình) | Kết quả |
|---|---|---|---|---|
| E1 | `mode=anh&kieu=het1&xoa=1`; mở `PM-261209-001270` ở SCR-SV-10, đợi 10 s | Tải lại chi tiết đúng 1 lần khi ảnh lỗi (`lan1` 403 → `lan2` 200), không còn khối lỗi, ảnh hiển thị | `GET chi tiết = 2`, `lan = 2` (`/__anh/lan1/* -> 403`, `/__anh/lan2/* -> 200`); `Không tải được ảnh = False`; `SO_NODE_ANH_1 = 2` | **Đạt** |
| E2 | `mode=anh&kieu=het&xoa=1`; mở `PM-261209-001270` (sau force-stop xóa RAM cache Glide), đợi 30 s (`E2a`), chạm `"Tải lại"`, đợi 15 s + 20 s (`E2b`) | Dừng sau 1 lần tải lại (`GET = 2`), không tự lặp sau 30 s; chạm `"Tải lại"` chỉ thêm 2 `GET` (`= 4`) rồi dừng | `E2a`: `GET = 2` (`lan1` 403, `lan2` 403), đợi 30 s không tăng, hiện `"Không tải được ảnh"` + `"Tải lại"`. `E2b`: sau chạm `"Tải lại"` tổng `GET = 4` (`lan3` 403, `lan4` 403) ở 15 s và vẫn `= 4` ở 35 s, khối lỗi vẫn hiện | **Đạt** |
| E3 | Xoay màn hình `user_rotation 1` → `0` ở trạng thái cuối E1 (thành công) và cuối E2 (lỗi) | Không gọi thêm `GET chi tiết`; giữ nguyên trạng thái ảnh hoặc khối lỗi | Cuối E1: `GET` giữ nguyên `2 -> 2`, `SO_NODE_ANH_1 = 2`. Cuối E2: `GET` giữ nguyên `4 -> 4`, vẫn hiện `"Không tải được ảnh"` | **Đạt** |
| E4 | `mode=anh&kieu=ok&xoa=1`; mở `PM-261209-001270`, chạm ảnh mở hộp xem lớn (`E4a`), đóng, chuyển `kieu=het`, chạm lại ảnh (`E4b`) | Ghi nhận hành vi hộp xem ảnh lớn, không treo/crash, không tự gọi `GET chi tiết` | `E4a`: hộp mở `img_anh_lon` (`Ảnh 1 của Laptop thử 002`), `GET chi tiết = 1`. `E4b`: Glide phục vụ từ RAM cache (không gọi `/__anh/`), hộp vẫn mở bình thường, đóng được bằng `btn_dong`, `GET chi tiết = 1` (Q1 giữ mở) | **Đạt** |
| E5 | URL ký thật trên Supabase Storage (đợi ≥ 11 phút) | Tải lại 1 lần và hiển thị ảnh với URL ký mới | API cục bộ chưa cấu hình `Supabase:Url` / `Supabase:ServiceRoleKey` trong `dotnet user-secrets` | **Bị chặn** |

---

## 4. Write đã phát (W1–W5)

| Ca | Thao tác | Kỳ vọng | Quan sát (màn hình) | `postGhi` & Nhật ký proxy liên quan | Kết quả |
|---|---|---|---|---|---|
| W1 | `mode=drop&xoa=1`; gửi phiếu Laptop (sl 1, 2 giờ); đợi 10 s (`W1a`); chuyển `mode=pass`, tắt/bật wifi+data, Back và mở lại luồng Đặt trước (`W1b`) | Không báo thành công/thất bại giả; mở SCR-SV-06 kèm `"Chưa xác định được kết quả"`; không tự POST lại sau reconnect/quay lại | `W1a`: mở SCR-SV-06 kèm `"Chưa xác định được kết quả"` và `"Chưa biết phiếu đã được tạo hay chưa. Hãy kiểm tra danh sách phiếu yêu cầu trước khi gửi lại."`; phiếu `YC-261210-000528` (`CHO_DUYET`) đã commit. `W1b`: không tự gửi lại khi reconnect/quay lại | `postGhi = 1` (`17:24:46.392 POST /api/v1/sv/phieu-yeu-cau-muon -> API 201 (POST ghi #1, API da commit) -> KHONG tra loi app [drop]`); sau đó chỉ có `GET` | **Đạt** |
| W2a | `mode=hang&giay=60&xoa=1`; bấm `Gửi`, bấm `Sửa` trong lúc chờ (`W2a-1`); đợi `het 60s giu ket noi` + 5 s (`W2a-2`); bấm `Xem lại` (`W2a-3`) | `Xem lại` bị khóa khi đang gửi; không tự POST lại; sau khi mất kết nối, dẫn tới SCR-SV-06 kèm cảnh báo | `W2a-1`: `btn_xem_lai.enabled=false`. `W2a-2`: sau 60 s `btn_xem_lai.enabled=true`. `W2a-3`: chuyển SCR-SV-06 kèm `"Chưa xác định được kết quả"`, hiện `YC-261210-000529` (`Chờ duyệt`) | `postGhi = 1` (`17:32:41.406 POST /api/v1/sv/phieu-yeu-cau-muon -> API 201 (POST ghi #1, API da commit) -> KHONG tra loi app [hang]`; `17:33:41.411 het 60s giu ket noi, dong khong tra loi`) | **Đạt** |
| W2b | `mode=hang&giay=60&xoa=1`; bấm `Gửi`, Back 2 lần thoát hẳn nav graph con về Trang chủ khi đang chờ; đợi `het 60s giu ket noi` + 5 s; mở SCR-SV-06 rồi mở lại SCR-SV-04 | Không tự POST lại; kiểm tra biểu mẫu và cảnh báo khi quay lại | Không tự POST lại; mở lại SCR-SV-04 trống không, không còn cảnh báo `'chưa xác định'` do `SoanPhieuViewModel` gắn với `soanPhieuGraph` đã bị hủy (M4/Q2) | `postGhi = 1` (`17:47:42.264 POST /api/v1/sv/phieu-yeu-cau-muon -> API 201 (POST ghi #1, API da commit) -> KHONG tra loi app [hang]`; `17:48:42.286 het 60s giu ket noi, dong khong tra loi`) | **Chưa kết luận** *(không tự POST lại; không có cảnh báo 'chưa xác định' khi quay lại sau khi rời hẳn luồng — chờ quyết định Q2)* |
| W3 | `mode=hang&giay=100&xoa=1`; bấm `Gửi`, đợi ~95 s (OkHttp `callTimeout` 90 s) | Sau ~90 s tự ngắt sang SCR-SV-06 kèm `"Chưa xác định được kết quả"` | Sau ~89.4 s app tự chuyển sang SCR-SV-06 kèm `"Chưa xác định được kết quả"`, hiện `YC-261210-000534` (`Chờ duyệt`) | `postGhi = 1` (`17:55:12.215 POST ... -> API 201 (POST ghi #1)`; `17:56:41.651 GET /api/v1/sv/phieu-yeu-cau-muon... -> 200`; `17:56:52.229 het 100s giu ket noi`) | **Đạt** |
| W4 | Rời hàng chờ (`drop`) | Hộp đóng, hiện cảnh báo chưa xác định, tự tải lại `DA_HUY`, không tự POST lại | Không có loại thiết bị hết hàng (`soLuongKhaDung = 0`); tạo hết hàng bằng giao trực tiếp qua `/api/v1/quay/phieu-muon` bị API từ chối `422 GIAO_SAU_GIO_DONG_CUA` (sau giờ đóng cửa quầy lúc 17:59) | — | **Bị chặn** |
| W5 | Rời hàng chờ rồi Back khi đang chờ (`hang`) | Tải lại danh sách khi mở lại, `postGhi = 1` | Cùng lý do với W4 (không có loại hết hàng và không thể giao thiết bị sau giờ đóng cửa quầy `GIAO_SAU_GIO_DONG_CUA`) | — | **Bị chặn** |

---

## 5. Dữ liệu trên thiết bị và rò phiên (S1, S2a, S2b)

| Ca | Thao tác | Kỳ vọng | Quan sát | Kết quả |
|---|---|---|---|---|
| S1 | Chạy `run-as com.nhom13.quanlymuontra grep -rl` tìm `D27L-FAKE-TOKEN` và `object/sign`; liệt kê `/data/data/com.nhom13.quanlymuontra` | Cả hai `grep` trả `rc=1`; không lưu URL ký hay ảnh riêng tư trên đĩa | `rc_token=1`, `rc_sign=1`; chỉ có `shared_prefs/phien_dang_nhap.xml` và `files/profileInstalled` | **Đạt** |
| S2a | SV1 nhập bản nháp trên SCR-SV-04 (sl 1, giờ `5`); bật `mode=phien`, kéo làm mới (`401` + `lam-moi` `401`); đăng nhập SV2 `24520000`, mở SCR-SV-04, rồi Back từ Trang chủ | Hết phiên về màn đăng nhập; SCR-SV-04 của SV2 trống (không còn giờ `5`); Back từ Trang chủ thoát app | Về màn đăng nhập sau `401 -> lam-moi 401`; SCR-SV-04 của SV2 `et_thoi_gian` trống (`CON_GIO_5=False`); `VE_TRANG_CHU=True`, `BACK_THOAT_APP=True` | **Đạt** |
| S2b | SV2 mở `Biên bản và phí phạt`, vào `Hồ sơ mượn` → `Đăng xuất`; đăng nhập SV1 `24520001`, mở `Lịch sử mượn/trả`, nhấn Back nhiều lần | Chỉ hiện dữ liệu của SV1; Back không lộ màn hình của SV2 | Lịch sử chỉ hiển thị phiếu của SV1 (`PM-261209-001270`, `PM-261209-001269`, `PM-261204-000643`); `RO_DU_LIEU_SV2=False` | **Đạt** |

---

## 6. Sai lệch phát hiện

- **Loại (a) — đã có cách sửa và đã sửa (`bc0d289`):** **F-01** — Glide 5.0.7 mặc định `logLevel = Log.INFO` nên ghi `W/Glide: Load failed for [<URL>]` (chứa `token=`) vào logcat khi tải ảnh tình trạng lỗi. Đã sửa bằng `Glide.init(this, new GlideBuilder().setLogLevel(Log.ERROR))` trong `UngDung.onCreate()` trước `AppContainer.taoChoUngDung(this)`, kèm test `UngDungNhatKyAnhD27Test`.
- **Loại (b) — lifecycle/điều hướng (chưa sửa, chờ Q2):** Khi thoát hẳn nav graph con `soanPhieuGraph` trong lúc `POST` tạo phiếu đang treo (`W2b`), `SoanPhieuViewModel` bị hủy nên khi mở lại SCR-SV-04 không còn cảnh báo `'chưa xác định'` (tuy nhiên app không tự POST lại).
- **Loại (c) — hợp đồng / backend:** Không phát hiện sai lệch hợp đồng mới.
- **Loại (d) — môi trường / dữ liệu thử:**
  - API cục bộ chưa cấu hình Supabase Storage (`E5` bị chặn).
  - Không có loại thiết bị hết hàng và thời điểm kiểm thử (17:59) sau giờ đóng cửa quầy nên `POST /quay/phieu-muon` trả `422 GIAO_SAU_GIO_DONG_CUA` (`W4`, `W5` bị chặn).
  - Trong quá trình kiểm thử qua `D27LProxy` trên Windows loopback, đóng socket ngay sau `out.flush()` ở các phản hồi lớn gây lỗi đọc ngẫu nhiên phía OkHttp (`Không tải được dữ liệu`); đã xử lý tại công cụ kiểm thử ngoài repo (`D27LProxy.java`: `sk.shutdownOutput(); Thread.sleep(150);`), không sửa mã ứng dụng.

---

## 7. Giới hạn kiểm chứng

- Chế độ mất phản hồi (`drop`), treo kết nối (`hang`), hết hạn ảnh (`anh`) và hết phiên (`phien`) được mô phỏng qua `D27LProxy.java`, không phải mạng di động/Wi-Fi thật ngoài thực địa.
- Thao tác `adb shell svc wifi/data` trên emulator kiểm chứng không tự POST lại khi quay lại luồng, nhưng không thay thế hoàn toàn chuyển mạch mạng vật lý.
- Ca **E5** (URL ký thật trên Supabase Storage) **Bị chặn** do thiếu cấu hình `Supabase:*` ở API cục bộ.
- Ca **W4**, **W5** (rời hàng chờ) **Bị chặn** do không có loại thiết bị hết hàng và bị chặn nghiệp vụ `GIAO_SAU_GIO_DONG_CUA` khi giao thiết bị lúc 17:59.
- Xoay màn hình thực hiện bằng `adb shell settings put system user_rotation`, kiểm chứng trên một thiết bị ảo (`Pixel_4`, API 29).
- Keystore không thuộc phạm vi D27-L.

---

## 8. Dữ liệu thử đã dọn / còn lại

- Đã từ chối 4 phiếu yêu cầu mượn tạo trong W1–W3 (`YC-261210-000528`, `YC-261210-000529`, `YC-261210-000530`, `YC-261210-000534`) bằng `POST /api/v1/quay/phieu-yeu-cau-muon/{ma}/tu-choi`.
- Đã khôi phục `user_rotation = 0`, `wifi enable`, `data enable`, dừng proxy và API cục bộ.
- Kiểm tra cuối `GET /api/v1/sv/toi`: cả SV1 (`24520001`) và SV2 (`24520000`) đều `trangThaiQuyenMuon = BINH_THUONG`, `soThietBiDangMuon = 0`. Không còn dữ liệu dở dang.

---

## 9. Việc còn OPEN

| Việc | Cần ai / Ngày |
|---|---|
| Rà đủ màn hình, ma trận coverage theo màn hình | D28-L |
| TalkBack, 320 dp / cỡ chữ 1,3, vùng chạm 48 dp | D29-L |
| E2E hai giao diện trên RC30 | D30-L |
| Chạy lại E5 khi môi trường có Supabase Storage; chạy lại W4–W5 trong giờ mở cửa quầy hoặc khi có loại hết hàng | Người dùng / Nhóm |
| Q1 (hộp xem ảnh lớn `ImageViewerDialogFragment` có cần tự làm mới URL hết hạn không), Q2 (bộ nhớ write đang chờ khi rời hẳn `soanPhieuGraph`), Q3 (xác nhận `Glide.init(...)` với `@SuppressLint("VisibleForTests")`) | Người dùng / Nhóm |
