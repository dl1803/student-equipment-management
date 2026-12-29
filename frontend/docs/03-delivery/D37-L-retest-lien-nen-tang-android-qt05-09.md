# D37-L — Retest liên nền tảng và lỗi còn lại — Android và QT05–09

Cập nhật: 17/12/2026 · Người lập: Nguyễn Phi Long · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D37-L; Jira `SEM-184`; `D35-L-gate-35-android-qt05-09.md` mục 9–11; `D36-L-sua-loi-sau-gate-35-android.md`.

## 1. Build và môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh / HEAD kiểm | `test/retest-lien-nen-tang-d37l` / mốc retest `360d6009b53a79dadbdff938bb7da6e0c8babe07`; sửa bổ sung `c46c725`, `86de8f9`, `84d942a` |
| Có `8941ddc` / `360d600` | Có (`D36=0`) / Có (`TAB=0`) |
| SHA-256 APK | Bản retest (`360d600`): `BE3B72ED5EC22625E8D5BDA7AA7B84F1BCFF05DC4DB82FACACE8DC2FA985D386` · Bản sau sửa bổ sung (`84d942a`): `9FF06AB551DA1B7B018CD8BE8C11165AAD7BAD41E335EF0DD3A1A75B3D3E3355` |
| Emulator | `emulator-5554` (`Android SDK built for x86_64` / `Pixel_4`), API `29`, `1080×2280`, density `440 dpi` (`D37-06` kiểm ở `540 dpi` + `font_scale 1.3` rồi khôi phục) |
| Backend / CSDL | Cục bộ qua proxy `127.0.0.1:5283` → API `127.0.0.1:5290` (`ASPNETCORE_ENVIRONMENT=Development`, `Scheduler__Bat=true`); CSDL test Supabase dùng chung |
| Bằng chứng ngoài repo | `%TEMP%\d37l` (ảnh/XML các ca, `proxy_d37l.py`, `proxy.log`) |

## 2. Thay đổi từ ngày trước

- So với mốc `b99297b`, `origin/develop` có 10 commit mới tới `1515659` (PR #209 sửa BE chặn đăng ký trùng hàng chờ `409 DA_DANG_KY_CHO`, sửa `backend/docs/04-api/openapi.yaml` sang blob `dd17847cb048856667c83f6590502a21e3d3b131`; PR #210 báo cáo UAT4; PR #211 biên bản `D35-K`). Theo xác nhận của Long, nhánh kiểm `test/retest-lien-nen-tang-d37l` tách trực tiếp từ `fix/android-vung-cham-lien-ket-d36l` (`360d600`) và **không merge `origin/develop`**.
- Trên `360d600`, ba tệp `openapi.yaml` (`backend/docs/04-api/openapi.yaml`, `frontend/web/openapi/openapi.yaml`, `frontend/android/app/openapi/openapi.yaml`) cùng blob `35d7a248fa834d7296c874c91cce0edd1a8ae184`. Không sinh lại hay sửa tay DTO; `npm run gen:api` trên web giữ `schema.d.ts` không diff.
- Hai nhánh chưa merge của người khác (`fix/web-nv11-can-hang-bo-loc` @ `daed6be`, `test/web-gate-d35t` @ `c51f290`) không retest trong D37-L.

## 3. Hồi quy tự động

| Kiểm | Exit | Số đo |
|---|---|---|
| spotlessJavaCheck | `0` | `BUILD SUCCESSFUL` (đạt cả ở mốc `360d600` và sau `84d942a`) |
| lintDebug | `1` | `1 error, 44 warnings` ở `360d600` (`1 error, 36 warnings` sau `86de8f9`) — lỗi duy nhất `PropertyEscape` tại `frontend/android/local.properties:1` (lỗi môi trường cục bộ đã biết, không sửa; `0` lỗi mã nguồn) |
| testDebugUnitTest | `0` | Mốc retest (`360d600`): `tests=675 failures=0 errors=0 skipped=0` · Sau sửa bổ sung (`c46c725`, `86de8f9`, `84d942a`): `tests=679 failures=0 errors=0 skipped=0` (`93` suite, `--rerun-tasks`) |
| assembleDebug | `0` | `BUILD SUCCESSFUL`, SHA-256 sau `84d942a`: `9FF06AB551DA1B7B018CD8BE8C11165AAD7BAD41E335EF0DD3A1A75B3D3E3355` |
| gen:api / lint / typecheck | `0` / `0` / `0` | `schema.d.ts` không diff (`846.4ms`); eslint và `next typegen && tsc --noEmit` đạt |
| test / test QT05–09 | `0` / `0` | `71` file / `886` test (`412.68s`); QT05–09 `7` file / `157` test (`48.15s`) |
| build | Lần 1: `1` · Lần 2: `0` | Lần 1 dừng ở `SecurityFatalError` (Next.js `16.4.3`, không nâng `next`); lần 2 thành công (`30/30` static routes). *(Lưu ý: `npm run dev` gặp `EPERM` khi xóa tệp cũ trong `.next\dev` thiếu quyền xóa cho user hiện tại, nên web phục vụ kiểm tra trình duyệt bằng `npm run start`.)* |

## 4. Retest và ca bổ sung

| Ca | Lỗi/nguồn | Quan sát thật | Kết quả | Bằng chứng |
|---|---|---|---|---|
| `D37-01` | `G35-A01` | SV2 (`24520000`) tại `SCR-SV-08`, thẻ `Đã nhận` (`Laptop · Phòng Thiết bị A`): `tlv_lien_ket` `'Xem lịch sử mượn/trả'` đo `154.9 × 48.0 dp` (`[88,1451][514,1583]`, ≥ `48,0 dp`) | **Đạt** | `D37-01.xml`, `D37-01.png` |
| `D37-02` | `G35-A01` | Chạm sát mép trên (`x=300, y=1454`, mép trên `1451 + 3`): mở `SCR-SV-09` (`Lịch sử mượn/trả`), bấm Back quay lại `SCR-SV-08` | **Đạt** | `D37-02.xml`, `D37-02.png` |
| `D37-03` | `G35-A01` | Cùng `SCR-SV-08`, thẻ `Hết hạn` (`Máy chiếu · Phòng Thiết bị A`): `tlv_lien_ket` `'Xem vi phạm'` đo `92.7 × 48.0 dp` (`[88,974][343,1106]`); chạm mở `SCR-SV-12` (`Vi phạm`), Back về `SCR-SV-08` | **Đạt** | `D37-03.xml`, `D37-03.png`, `D37-03_dest.xml`, `D37-03_dest.png` |
| `D37-04` | `G35-A01` | Cùng `SCR-SV-08`, thẻ `Đã hủy` (`Máy chiếu` 13/12 13:41 và `Laptop` 04/12): không có liên kết, không có khoảng trống thừa | **Đạt** | `D37-01.xml`, `D37-01.png` |
| `D37-05` | `G35-A02` | SV1 (`24520001`), phiếu `YC-261213-000574` (`Đã nhận`) tại `SCR-SV-07`: `tlv_lich_su` `'Xem lịch sử mượn/trả'` đo `154.9 × 48.0 dp` (`[44,1239][470,1371]`); chạm mở `SCR-SV-09` (`Lịch sử mượn/trả`) | **Đạt** | `D37-05.xml`, `D37-05.png`, `D37-05_dest.xml` |
| `D37-06` | `G35-A01`, `A02` | Đặt `wm density 540` và `font_scale 1.3`: `SV-08` `'Xem vi phạm'` đo `119.4 × 48.0 dp` (`[108,1632][511,1794]`), `SV-07` `'Xem lịch sử mượn/trả'` đo `200.6 × 48.0 dp` (`[54,1734][731,1896]`); không cắt chữ, không đè. Đã `wm density reset` và `font_scale 1.0` | **Đạt** | `D37-06a.xml`, `D37-06a.png`, `D37-06b.xml`, `D37-06b.png` |
| `D37-07` | `360d600` | SV1: Trang chủ → ô `Tra cứu thiết bị` → chạm tab `Trang chủ` 1 lần → về `Trang chủ`, tab `Trang chủ` được chọn | **Đạt** | `D37-07_mid.xml`, `D37-07.xml`, `D37-07.png` |
| `D37-08` | `360d600` | SV1: Trang chủ → ô `Hồ sơ mượn` (`hasBack=True`) → chạm tab `Trang chủ` 1 lần → về `Trang chủ` | **Đạt** | `D37-08_mid.xml`, `D37-08.xml`, `D37-08.png` |
| `D37-09` | `360d600` | SV1: Trang chủ → ô `Tra cứu thiết bị` → tab `Thông báo` → tab `Trang chủ` → hiện `Trang chủ`, không bật lại Tra cứu | **Đạt** | `D37-09_step1.xml`, `D37-09_step2.xml`, `D37-09.xml`, `D37-09.png` |
| `D37-10` | `360d600` | Tab `Tra cứu`, gõ `Laptop` → tab `Trang chủ` → tab `Tra cứu` → khôi phục Tra cứu, `et_tim_kiem` giữ nguyên `'Laptop'` | **Đạt** | `D37-10_mid.xml`, `D37-10.xml`, `D37-10.png` |
| `D37-11` | `360d600` | Tab `Hồ sơ` từ thanh dưới → `Hồ sơ mượn`, `hasBack=False` (không có nút Quay lại) | **Đạt** | `D37-11.xml`, `D37-11.png` |
| `D37-12` | `360d600` | Ở Trang chủ chạm lại tab `Trang chủ` → vẫn `Trang chủ`; bấm Back → `NexusLauncherActivity` (thoát app) | **Đạt** | `D37-12_reselect.xml`, `D37-12_afterback.png` |
| `D37-13` | `360d600` | Trang chủ → ô `Tra cứu thiết bị` → bấm Back → về `Trang chủ` | **Đạt** | `D37-13_mid.xml`, `D37-13.xml`, `D37-13.png` |
| `D37-14` | `G35-W04` (`R34-08`) | `/qt/cau-hinh/quy-dinh-muon`: hiển thị 4 thẻ nhóm SV, mỗi thẻ có nút `Sửa`, không có thêm/xóa nhóm; API `200 OK` khớp `dsNhom`; `0` lỗi Console; không cuộn ngang ở `1280×800` và `1024×768` | **Đạt** | `D37-14.png` |
| `D37-15` | `G35-W04` (`R34-08`) | `/qt/cau-hinh/phi-tre`: bảng `Tên loại`, `Phí trả trễ mỗi ngày (VNĐ)` (20 dòng/trang, tổng 44), có phân trang; API `200 OK` khớp dữ liệu; `0` lỗi Console; không cuộn ngang ở `1280×800` và `1024×768` | **Đạt** | `D37-15.png` |
| `D37-16` | `G35-W04` (`R34-08`) | `/qt/cau-hinh/khung-phat`: bảng `Tên khung`, `Tỷ lệ (%)`, `Trạng thái` (6 dòng); API `200 OK` khớp dữ liệu; `0` lỗi Console; không cuộn ngang ở `1280×800` và `1024×768` | **Đạt** | `D37-16.png` |
| `D37-17` | `G35-W04` (`R34-08`) | `/qt/cau-hinh/tham-so`: đủ 8 trường tham số (`gioMoCua=07:00`, `gioDongCua=17:00`, …) và 1 nút `Lưu`; API `200 OK` khớp dữ liệu; `0` lỗi Console; không cuộn ngang ở `1280×800` và `1024×768` | **Đạt** | `D37-17.png` |
| `D37-18` | `G35-W04` (`R34-08`) | `/qt/tai-khoan-nhan-vien`: đủ cột `Mã NV`, `Tên đăng nhập`, `Họ tên`, `Email`, `Trạng thái`, `Phòng` (18 dòng); API `200 OK` khớp dữ liệu; `0` lỗi Console; không cuộn ngang cấp trang (`html`/`body`/`main`), bảng cuộn trong wrapper theo `TC-07` ở `1280×800` và `1024×768` | **Đạt** | `D37-18.png` |
| `D37-19` | `G35-A08` (`DLG01-O5`) | SV1 đăng ký chờ `Máy chiếu · Phòng Thiết bị A` (`DK-261217-000318`, `Số thứ tự chờ: 1`); xoay màn hình `user_rotation 1` rồi `0` khi hộp thoại `Đã đăng ký chờ` mở: không crash, giữ nguyên mã `DK-…` và thứ tự `1`; `SCR-SV-08` chỉ có 1 đăng ký đang chờ cho `Máy chiếu` *(lưu ý: bỏ qua G1 vì `Máy chiếu` đã sẵn `Hết hàng`)* | **Đạt** | `D37-19_before.png`, `D37-19_rot1.png`, `D37-19_rot0.png`, `D37-19_sv08.png` |
| `D37-20` | `G35-A08` (`W4`) | Proxy `drop`, `Rời danh sách` → xác nhận: hiện `Chưa biết thao tác vừa rồi đã được xử lý hay chưa. Danh sách đang được tải lại; hãy kiểm tra trạng thái trước khi thao tác lại.`, danh sách tải lại hiện `Đã hủy`; `proxy.log` có đúng 1 dòng `12:12:28 POST /api/v1/sv/dang-ky-cho/DK-261217-000318/roi API 200 che_do drop` | **Đạt** | `D37-20.xml`, `D37-20.png`, `proxy.log` |
| `D37-21` | `G35-A08` (`W5`) | Đăng ký chờ lại `DK-261217-000319`, proxy `hang`, `Rời danh sách` → xác nhận → Back ngay → đợi 35s: không crash (`MainActivity`), mở lại `SCR-SV-08` thấy `DK-261217-000319` là `Đã hủy`; `proxy.log` có đúng 1 dòng `12:13:32 POST /api/v1/sv/dang-ky-cho/DK-261217-000319/roi API 200 che_do hang` | **Đạt** | `D37-21_dlg.xml`, `D37-21_sv08.png`, `proxy.log` |
| `U09-4` | `G35-W03` (Phần H) | QT-09: tạo `nvd37l01` với mã NV `NVD25L01` → API `409 Conflict` (`MA_NV_TRUNG`), hiển thị `Mã nhân viên đã tồn tại`, đóng hộp thoại, không tạo tài khoản mới | **Đạt** | Phiên trình duyệt QT (`9822d923`) |
| `S-5` | `G35-W03` (Phần H) | Hai tab QT cùng mở QT-09 (`nvd25l01` đã mở khóa trước về `Hoạt động`); Tab 1 khóa `nvd25l01`, Tab 2 (chưa tải lại) cũng khóa → `409` (`TRANG_THAI_KHONG_HOP_LE`), Tab 2 hiện `Trạng thái tài khoản vừa được thay đổi. Danh sách đã được tải lại; kiểm tra trạng thái hiện tại.` và tự tải lại sang `Bị khóa`; đã mở khóa lại `nvd25l01` | **Đạt** | Phiên trình duyệt QT (`9822d923`) |
| `U07-4` | `G35-W03` (Phần H) | QT-07: nhập lần lượt `1.234,5`, `NaN`, `Infinity` ở hộp `Thêm khung phạt` → cả 3 báo `Nhập tỷ lệ là số, ví dụ 15 hoặc 15,5`; `0` request `POST` được gửi đi | **Đạt** | Phiên trình duyệt QT (`9822d923`) |
| `U07-3` | `G35-W03` (Phần H) | QT-07: thêm `D37L thử`, tỷ lệ `15.5` → banner `Đã thêm khung phạt D37L thử: 15,5%`; đã tắt và xóa sạch khung vừa tạo (còn 6 dòng) | **Đạt** | Phiên trình duyệt QT (`9822d923`) |
| `U09-11` | `G35-W03` (Phần H) | Phiên sạch đăng nhập sai `nvd25l01` 5 lần (`401 DANG_NHAP_SAI`); tải lại QT-09 thấy trạng thái `Tạm khóa đăng nhập` (`TAM_KHOA_DANG_NHAP`); đã mở khóa lại về `Hoạt động` | **Đạt** | Phiên trình duyệt (`b6cda7cb`, `9822d923`) |
| `TC-10` | `G35-W03` (Phần H) | Đăng nhập QT phiên mới tại `/qt` (chưa mở QT-07), dừng proxy `5283`, bấm menu `Khung phạt` (không tải lại) → hiện `Không tải được dữ liệu. Kiểm tra kết nối rồi thử lại.` + nút `Thử lại`, không màn trắng; bật lại proxy, bấm `Thử lại` → tải đủ 6 dòng (`200 OK`, `0` lỗi Console) | **Đạt** | `TC-10_error.png`, `TC-10_retry.png` |

## 5. Sổ lỗi sau D37-L

| ID | Trạng thái | Lý do / người cần hỗ trợ |
|---|---|---|
| `G35-A01` | **Đã đóng** | Retest `D37-01`..`04`, `D37-06` đều Đạt (`tlv_lien_ket` cao `48,0 dp`, mở đúng `SCR-SV-09` và `SCR-SV-12`) |
| `G35-A02` | **Đã đóng** | Retest `D37-05`, `D37-06` Đạt (`tlv_lich_su` cao `48,0 dp`, mở đúng `SCR-SV-09`) |
| `G35-A03` | Mở | Mức «Hỏi» (`DG-3` ở `320dp` / `1,3` trên `SV-06`, `SV-09`), chờ nhóm quyết định; không sửa trong D37-L |
| `G35-A04` | Mở | Mức «Hỏi» (`SelectView` TalkBack), chờ nhóm quyết định / thiết bị có TalkBack; không sửa trong D37-L |
| `G35-A05` | Mở | Mức «Hỏi» (`Q1`–`Q3`), chờ nhóm quyết định; không sửa trong D37-L |
| `G35-A06` | Mở | Mức «Hỏi» (cache `SCR-SV-02` `U34-09`), chờ nhóm quyết định; không sửa trong D37-L |
| `G35-A07` | Bị chặn | Chưa cấu hình `Supabase:Url` và `Supabase:ServiceRoleKey` local (`AnhOK=false`) — Khôi / Hạ tầng + Long |
| `G35-A08` | **Đã đóng** | Retest `D37-19` (`DLG01-O5`), `D37-20` (`W4`), `D37-21` (`W5`) đều Đạt trên emulator với `proxy_d37l.py` |
| `G35-A09` | Chưa chạy | `KS-12/13` cần AVD API ≥ 31 / thiết bị thật — chờ thiết bị/AVD |
| `G35-A10` | Theo dõi | Cổng RC30 đã đóng thêm `G35-A01`, `A02`, `A08`; còn mở `G35-A03`..`A07`, `A09` |
| `G35-W01` | Chưa chạy | `Q07-05` chưa có tài khoản `D25L_NV_USER` để kiểm tra đọc `/quay/khung-phat` sau khi tắt khung |
| `G35-W02` | Bị chặn | `U07-8` / `KHUNG_PHAT_DA_DUNG_KHONG_XOA` chưa có dữ liệu khung phạt tham chiếu trên CSDL test — Vương / Khôi + Long |
| `G35-W03` | Mở (còn thiếu một phần) | Đã chạy Đạt 6 ca Phần H (`U09-4`, `S-5`, `U07-4`, `U07-3`, `U09-11`, `TC-10`); còn `Chưa chạy`: `U05-5`, `U08-2`, `U09-12`, `K-5`, `F-1/F-2`, `K-1..4` (`QT-06`/`QT-08`), `TC-02`, `TC-04`, `TC-08` (phần còn lại), `TC-12` (phần còn lại), `TC-15` |
| `G35-W04` | **Đã đóng** | `R34-08` (`D37-14`..`18`) cả 5 tuyến QT05–09 đạt trên trình duyệt ở `1280×800` và `1024×768` |
| `G35-W05` | Mở | Mức «Hỏi» (`O-D34T-01` ở `SCR-NV-14`), chờ nhóm quyết định — Thịnh, Long |
| `G35-W07` | Ghi nhận | Lệch CRLF/LF trên `frontend/web/openapi/openapi.yaml`, nội dung giống nhau; không thuộc Long |

Không phát sinh lỗi mới (`D37-Fxx`) trong các ca đã chạy của D37-L.

## 6. Tác động lên dữ liệu dùng chung

- **Bước G1:** Không lập phiếu mượn mới do `Máy chiếu` (`Phòng Thiết bị A`) đã sẵn trạng thái `Hết hàng` (`soLuongKhaDung = 0`, `TEST-MC-001` ở trạng thái `DANG_DUOC_MUON` từ trước, `TEST-MC-002` là `DA_BAO_MAT`). Trạng thái `TEST-MC-001` được giữ nguyên.
- **Đăng ký chờ (`SV1` `24520001`):** Đã tạo và hủy `DK-261217-000318` (`D37-19`/`D37-20`), `DK-261217-000319` (`D37-21`) và `DK-261217-000320` (phát sinh khi điều hướng ở `D37-21`). Sau khôi phục G3, `GET /api/v1/quay/danh-sach-cho` của `Phòng Thiết bị A` có `tongSo = 0`; `SV2` giữ `0/2`, `Bình thường`.
- **QT-07 (`khung-phat`):** Đã tạo khung `D37L thử` (`15,5%`) cho `U07-3`, sau đó tắt và xóa sạch; bảng trở về đúng 6 khung ban đầu.
- **QT-09 (`tai-khoan-nhan-vien`):** Tài khoản `nvd25l01` (`NVD25L01`) ban đầu ở trạng thái `BI_KHOA`, đã mở khóa để chạy `S-5` và `U09-11`, cuối phiên đã mở khóa trả về trạng thái `HOAT_DONG`. Không tạo thêm `nvd37l01` (`U09-4` bị chặn `409`).

## 7. Giới hạn kiểm chứng

- Gate tích hợp thật `D35-K`: `OPEN` trên nhánh kiểm `test/retest-lien-nen-tang-d37l` (do tách từ `360d600`, chưa merge `origin/develop` có PR #211 `D35-K` và `SEM-171` theo ghi nhận kế hoạch).
- Chạy trên emulator `Pixel_4` (API 29), chưa kiểm trên thiết bị vật lý, TalkBack thật (`G35-A04`), AVD API ≥ 31 (`G35-A09`: `KS-12/13`), và ảnh thật Supabase Storage (`G35-A07`: `AnhOK=false`).
- Bước G1 không dựng hết hàng qua web NV vì `Máy chiếu` đã hết hàng sẵn từ trạng thái `DANG_DUOC_MUON` của `TEST-MC-001`.
- Trong kiểm tra trình duyệt (Phần F), sandbox trình duyệt không hỗ trợ `page.evaluate`, nên kiểm tra tràn ngang được thực hiện bằng `boundingBox()` (`html`, `body`, `main`, bảng/form), thao tác cuộn ngang `mouse.wheel(500, 0)` và ảnh chụp ở cả `1280×800` và `1024×768`.
- `npm run dev` trên máy cục bộ vướng `EPERM` trên các tệp cũ trong `.next\dev`, nên kiểm tra trình duyệt chạy trên `npm run start` sau khi `npm run build` thành công.
- Các ca web còn lại (`U05-5`, `U08-2`, `U09-12`, `K-5`, `F-1/F-2`, `K-1..4` của `QT-06`/`QT-08`, `TC-02/04/08/15`, `Q07-05`, `U07-8`) giữ `Chưa chạy`/`Bị chặn`.

## 8. Kết luận

- **Tổng hợp ca đã thực hiện trong D37-L:** **27 Đạt / 0 Không đạt / 0 Chưa chạy / 0 Bị chặn / 0 Chưa kết luận** (`D37-01`..`D37-21` và 6 ca Phần H `U09-4`, `S-5`, `U07-4`, `U07-3`, `U09-11`, `TC-10`). Các ca còn thiếu mang sang từ trước (`Q07-05`, `U07-8`, phần còn lại của `G35-W03`, `G35-A07`, `G35-A09`) giữ trạng thái `Chưa chạy`/`Bị chặn` trong sổ lỗi.
- **Đóng lỗi:** Đã đóng **`G35-A01`**, **`G35-A02`**, **`G35-A08`**, **`G35-W04`** và hoàn tất 6 ca bổ sung thuộc `G35-W03` trong hạn mức 3 giờ (không vượt hạn mức).
- **Hạng mục còn lại:** Các mục mức «Hỏi» (`G35-A03`..`A06`, `G35-W05`) chờ nhóm quyết định; các blocker hạ tầng/dữ liệu/tài khoản (`G35-A07`, `G35-A09`, `G35-W01`, `G35-W02`) và phần còn lại của `G35-W03` báo cáo lại gate.

## 9. Sửa bổ sung sau retest (`c46c725`, `86de8f9`, `84d942a`)

Sau khi hoàn tất 27 ca retest ở mốc `360d600`, nhánh `test/retest-lien-nen-tang-d37l` (PR #213) nhận hai bản sửa lỗi Android kèm tinh chỉnh theo review:

### 9.1. `c46c725` + `84d942a` — Xử lý `409 DA_DANG_KY_CHO` khi đăng ký chờ trùng (`SCR-SV-03` / `SCR-SV-04`)

- **Trước sửa:** SV đã có đăng ký chờ đang hoạt động (`DANG_CHO` / `DA_THONG_BAO`) cho cùng `(maPhong, maLoai)` khi gửi đăng ký lại nhận `409 DA_DANG_KY_CHO` từ BE (PR #209, `develop` `17ef5e2`), nhưng Android rơi vào `PhanLoai.HE_THONG` và báo `"Đã xảy ra lỗi hệ thống."`.
- **Sau sửa:**
  - `TrinhBayLoiDangKyCho.phanLoaiGui` phân loại `PhanLoai.DA_DANG_KY_CHO`, ưu tiên `maLoi` và chỉ fallback `status == 409` khi `maLoi` rỗng (`84d942a`) để không gộp nhầm mã `409` khác trong tương lai (ví dụ `XUNG_DOT_CAP_NHAT` → `HE_THONG`).
  - Hiển thị banner cảnh báo `"Bạn đã đăng ký chờ loại thiết bị này tại phòng này rồi."` kèm nút `"Xem danh sách chờ"` mở `SCR-SV-08`, không khóa gửi lại, giữ cơ chế chống bấm đúp khi request đang chạy (`NutDangXuLy`, `GuiDangKyCho`, `ChiTietLoaiThietBiViewModel`, `SoanPhieuViewModel`).
- **Kiểm thử JVM:** `TrinhBayLoiDangKyChoTest`, `GuiDangKyChoTest`, `ChiTietLoaiThietBiViewModelTest` đạt trong tổng `679/679` (`93` suite). *(Khi rebase lên `develop`, cần chạy lại `:app:openApiGenerate` và `:app:testDebugUnitTest`.)*

### 9.2. `86de8f9` — Xóa ngăn xếp tab đã lưu trước khi về đăng nhập (`MainActivity`)

- **Lỗi gốc:** Khi mở một màn hình từ thẻ lối vào trên `TrangChuFragment` (ví dụ `TraCuuThietBiFragment`) rồi chuyển tab khác qua thanh điều hướng dưới (`setPopUpTo(R.id.trangChuFragment, false, true)`), `NavController` lưu ngăn xếp vừa pop dưới khóa `R.id.trangChuFragment` trong `backStackMap`. Trước đây `MainActivity.khiTrangThaiPhienDoi` gọi `navigate(actionGlobalToDangNhapSinhVienFragment())` (pop `trangChuFragment` và ẩn `tb_man_hinh`, `bnv_dieu_huong`) **trước** `clearBackStack(tab)`, khiến `clearBackStack(R.id.trangChuFragment)` khôi phục ngược `TraCuuThietBiFragment` lên trên `DangNhapSinhVienFragment` rồi bỏ qua bước pop.
- **Cách sửa:** `xoaTatCaNganXepDaLuuTruocKhiDangXuat()` pop không bao gồm về `R.id.trangChuFragment` (nếu có trên ngăn xếp) và duyệt đệ quy xóa toàn bộ ngăn xếp đã lưu trong graph trước khi gọi `actionGlobalToDangNhapSinhVienFragment()`.
- **Bằng chứng chạy tay trên `emulator-5554` (`Pixel_4`, API 29):**
  - *Trước sửa (repro):* Đăng nhập `24520001` → **Trang chủ** → thẻ **Tra cứu thiết bị** → lọc **Hết hàng** → chạm tab **Hồ sơ** → cuộn bấm **Đăng xuất** → kẹt `TraCuuThietBiFragment` không có TopBar/BottomNav, 3 API báo `"Đã xảy ra lỗi hệ thống."` kèm `Mã theo dõi` (`00-f4a013ab6bd58efe75c5bfdcd4f49a21-9b71bb7efedf4a54-00`, `00-f6813deba5fc22d69eb868a5cb3fe685-41e228aa3cd61f91-00`, `00-efefb4b2859d3e75222e2b170af24c41-034604b849b03a3d-00`); logcat ghi `Ignoring popBackStack to destination com.nhom13.quanlymuontra:id/trangChuFragment as it was not found on the current back stack`.
  - *Sau sửa (retest):* Thực hiện lại đúng luồng `24520001` → **Trang chủ** → thẻ **Tra cứu thiết bị** → lọc **Hết hàng** → tab **Hồ sơ** → **Đăng xuất** → chuyển sạch về `DangNhapSinhVienFragment` (`et_mssv`, `et_mat_khau`, `btn_dang_nhap`), `0` log `Ignoring popBackStack`, `0` gọi API `401`.
  - *Đăng nhập lại tài khoản khác:* Đăng nhập `24520000` → Trang chủ hiện `Xin chào, Sinh Viên 24520000` → mở tab **Tra cứu thiết bị** ở trạng thái mới (`btn_tinh_trang_tat_ca` `checked=true`, danh sách mặc định, không rò rỉ bộ lọc **Hết hàng** hay lỗi cũ).
  - *Lưu ý nhánh hết phiên:* Chưa chạy kịch bản ép token hết hạn/thu hồi trực tiếp từ máy chủ trên emulator; cả đăng xuất và hết phiên đều đi qua cùng một đường `SessionManager` → `TrangThaiPhien.KHONG_CO_PHIEN` → `MainActivity.khiTrangThaiPhienDoi`.
- **Test tự động:** `FA53_MainActivity_XoaNganXepDaLuuTruocKhiVeDangNhap` trong `KhungDieuHuongD06Test` chỉ kiểm cấu trúc thứ tự gọi trong mã nguồn JVM; hành vi điều hướng thực tế được kiểm chứng bằng lượt chạy tay ở trên.

### 9.3. Thứ tự merge PR trong Stack #207

`#205` (`docs/gate-35-android-qt05-09`) → `#206` (`fix/android-vung-cham-lien-ket-d36l`, đã bổ sung `0a63d54`) → `#213` (`test/retest-lien-nen-tang-d37l`) → `#217` (`docs/chung-huong-dan-d38l`).

Người review diff: Chờ review lại sau khi bổ sung biên bản D37-L
