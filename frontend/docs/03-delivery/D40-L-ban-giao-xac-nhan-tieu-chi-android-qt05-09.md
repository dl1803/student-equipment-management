# D40-L — Bàn giao và xác nhận tiêu chí hoàn thành: Android và QT05–09

Cập nhật: 25/12/2026 · Người bàn giao: Nguyễn Phi Long · Người nhận: chưa có · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D40-L; Jira `SEM-200`; `UI-Screens.md` 2.1; `Design-System.md` mục 12; `Frontend-Conventions.md` 9–11; `D35-L`..`D38-L`; `D40-K`.

Quy ước: **Đạt · Không đạt · Chưa chạy · Bị chặn · Chưa kết luận**.

## 1. Kết luận

**Phần D40-L (Android và QT05–09): CHƯA ĐẠT.** Phần mềm chưa đủ điều kiện nghiệm thu vì:

- `D39-L` chưa có: chưa diễn tập bốn luồng UAT trên bản cuối.
- `TC-05` Không đạt (`G35-A03`).
- Còn tiêu chí Chưa chạy, Bị chặn, Chưa kết luận ở mục 6.
- Dự án: `D40-K` ghi `NO-GO`.

Kết quả smoke hôm nay: 16/16 bước Đạt, 0 Không đạt, 0 Chưa chạy/Bị chặn.

## 2. Artefact và vị trí

| Hạng mục | Giá trị |
|---|---|
| Commit bàn giao (`develop`) | `fe9c19b33093a89fc34231fa1230bfac175d3bda` |
| Thư mục gói (ngoài Git, máy Long) | `D:\Rin\Hoc\HDT\D40-L-ban-giao` |
| APK | `app-debug.apk`, `versionName 1.0`, `versionCode 1`, `minSdk 26`, `targetSdk 36` |
| SHA-256 APK | `EEB09E03ACF99F79DEB60D7338489BCA2122838D931EC737060026164AC86871` |
| SHA-256 `SHA256SUMS.txt` | `5E7113905354D328CFFFB00F0ADD36BC80D05CFE69CADEF2326D1285625A20B6` |
| Web | `web-build.tgz`, dựng từ cùng commit bằng `npm ci`, `npm run build`; `BUILD_ID` `HHRx-njQC4qxW7atL5iU7`; nhúng API `http://localhost:5283` |
| SHA-256 web | `4692558E0CD89A73F3F4BE2C383B05591EB5065512A90F505ECCF4F666371E7D` |
| API gốc | Android debug `http://10.0.2.2:5283/`; release `https://quan-ly-muon-tra-api.onrender.com/`; web theo `NEXT_PUBLIC_API_BASE_URL` |
| APK release | Không bàn giao: chưa có khóa ký |

## 3. Hướng dẫn và cấu hình mẫu

- Cài đặt, sử dụng: [D38-L-huong-dan-android-qt05-09.md](D38-L-huong-dan-android-qt05-09.md).
- Bằng chứng ngày 38: [D38-L-bang-chung-va-loi-da-biet.md](D38-L-bang-chung-va-loi-da-biet.md).
- Cấu hình mẫu không bí mật: `frontend/web/.env.example`; `API_BASE_URL` theo `buildType` trong `frontend/android/app/build.gradle.kts`.

Đính chính so với tài liệu D38-L (không sửa tệp cũ):

- Ghi chú "máy chủ cũ hơn chưa chặn đăng ký chờ trùng": theo `D40-K`, bản Render hiện hành đã có PR #209.
- `BR-36`, `BR-60` ghi là còn mở: theo `D40-K`, đã sửa bằng PR #219, #220 (FE chưa tự kiểm lại).

## 4. Phụ thuộc

| Đầu ra | Trạng thái |
|---|---|
| `D39-K` | Đã merge (PR #230, theo `D40-K`) |
| `D39-L` | Chưa có (`SEM-195` To Do khi lập hướng dẫn ngày 25/12/2026) |

Trạng thái Jira ngày 25/12/2026 lệch với biên bản trong repo: `SEM-190` (`D38-L`) còn `To Do`, `SEM-184` (`D37-L`) còn `In Progress`. Long tự cập nhật.

## 5. Ma trận kiểm thử

### 5.1 Kiểm tự động trên commit bàn giao

| Kiểm | Kết quả đo |
|---|---|
| Android `spotlessJavaCheck` | `exit=0` |
| Android `lintDebug` | `exit=0`, 0 error / 42 warning |
| Android `testDebugUnitTest --rerun-tasks` | `exit=0`, 93 suite / 679 test / 0 failure / 0 error / 0 skipped |
| Android `assembleDebug` | `exit=0` |
| Web `npm ci` / `gen:api` (diff `schema.d.ts`) | `exit=0` / `exit=0`, không có diff `schema.d.ts` |
| Web `lint` / `format:check` / `typecheck` | `exit=0` / `exit=0` / `exit=0` |
| Web `test` | `exit=0`, 71 tệp / 891 ca |
| Web test QT05–09 | `exit=0`, 7 tệp / 157 ca |
| Web `build` | lần 1 `exit=1` (`SecurityFatalError`, lỗi `B-01`); lần 2 `exit=0` |

### 5.2 UAT kế thừa (chạy trên bản cũ RC30, không chạy lại hôm nay)

| Đợt | Phạm vi | Kết quả |
|---|---|---|
| `D31-L` | UF-E2E-01 Android | 17 Đạt / 17 |
| `D32-L` | UF-E2E-02 Android | 14 Đạt / 14 |
| `D33-L` | UF-E2E-03 Android | 24 Đạt, 1 Bị chặn (`U33-15`) |
| `D34-L` | UF-E2E-04 Android | 17 Đạt, 1 Bị chặn (`U34-16`) |
| `D34-L`, `D37-L` | Web QT05–09 | 8 Đạt ở `D34-L`; `R34-08` đạt sau ở `D37-14`..`18` |

Trên bản bàn giao: chỉ `UF-E2E-01` được chạy (mục 7). `UF-E2E-02..04`: Chưa chạy.

### 5.3 Smoke và kiểm triển khai

Xem mục 7. Render `/health`: `200`. Vercel `/dang-nhap`: `200`, `Age: 1553955`.

## 6. Đối chiếu acceptance

### 6.1 Bốn đầu việc D40-L

| Đầu việc | Kết quả | Bằng chứng |
|---|---|---|
| Bàn giao artefact, hướng dẫn, cấu hình, ma trận, hạn chế | Đạt | Biên bản này, `app-debug.apk`, `web-build.tgz`, `SHA256SUMS.txt` |
| Smoke cài đặt và một luồng cùng người nhận | Chưa chạy | S01–S16 Đạt (mục 7), nhưng chưa có người nhận bàn giao tham gia |
| Đối chiếu từng tiêu chí, ghi owner/ảnh hưởng/hướng xử lý | Đạt | Mục 6, 8 |
| Biên bản, vị trí artefact, kết quả; không đổi phạm vi | Đạt | Diff của PR chỉ có tệp biên bản này |

### 6.2 Màn hình (22 của Long)

Kế thừa bằng chứng `D25-L`..`D37-L`; không kiểm lại toàn bộ hôm nay.

| Màn | Kết quả | Còn thiếu |
|---|---|---|
| `SCR-CM-01` | Đạt | — |
| `SCR-CM-03` (Android) | Đạt | — |
| `SCR-SV-01`, `02`, `03`, `04`, `05` | Đạt (5 màn) | — |
| `SCR-SV-06`, `07`, `08`, `09` | Đạt (4 màn) | Lỗi bố cục tính ở `TC-05` |
| `SCR-SV-10` | Bị chặn | Ảnh thật (`G35-A07`) |
| `SCR-SV-11`, `12`, `13`, `14` | Đạt (4 màn) | — |
| `DLG-SV-01` | Đạt | Xoay màn hình đạt ở `D37-19` |
| `SCR-QT-05` | Chưa chạy | `U05-5` |
| `SCR-QT-06` | Chưa chạy | Bàn phím `K-1..4` |
| `SCR-QT-07` | Bị chặn | `U07-8`; `Q07-05` chưa chạy |
| `SCR-QT-08` | Chưa chạy | `U08-2`, `K-1..4` |
| `SCR-QT-09` | Chưa chạy | `U09-12` |

Tổng: 16 Đạt, 4 Chưa chạy, 2 Bị chặn.

### 6.3 Tiêu chí giao diện TC-01..15

| TC | Kết quả | Ghi chú |
|---|---|---|
| 01 Token | Đạt | `D29-L`, `D25-L` |
| 02 Tương phản | Chưa chạy | Thiếu web QT05–09 |
| 03 Nhãn trạng thái | Đạt | |
| 04 Thang xám | Chưa chạy | Thiếu web QT05–09 |
| 05 Không cắt chữ | Không đạt | `SV-06`, `SV-09` ở 320 dp × 1,3 |
| 06 Vùng chạm 48 dp | Chưa kết luận | Hai lỗi đã đóng (`D37-01`..`06`); ma trận `D29-L` còn ô chưa chạy/bị chặn |
| 07 Web ≥ 1024 px | Đạt | |
| 08 Bàn phím web | Chưa chạy | |
| 09 Hộp xác nhận | Đạt | |
| 10 Năm trạng thái dữ liệu | Chưa chạy | Android đạt qua proxy; web mới kiểm một ca ở QT-07 |
| 11 Định dạng | Đạt | |
| 12 Lý do khi bị tắt | Chưa chạy | |
| 13 Ảnh | Bị chặn | Chưa cấu hình kho ảnh cục bộ |
| 14 Tiếng Việt | Đạt | |
| 15 Giảm chuyển động | Chưa chạy | Thiếu web QT05–09 |

Tổng: 6 Đạt, 1 Không đạt, 6 Chưa chạy, 1 Bị chặn, 1 Chưa kết luận.

### 6.4 Thành phần CMP

31 thành phần: 7 ngoài phạm vi (`CMP-09, 11, 12, 22, 29, 30, 31`); 21 Đạt; `CMP-23` Bị chặn (ảnh thật); `CMP-06` (TalkBack), `CMP-07` (không thấy tham chiếu trong Android) Chưa kết luận. Chi tiết: `D35-L` mục 6, cập nhật `CMP-03` thành Đạt theo `D37-L`.

## 7. Smoke cùng người nhận

Môi trường: emulator `emulator-5554` (`Android SDK built for x86_64`, API 29 / Android 10), backend và web cục bộ từ commit bàn giao, CSDL kiểm thử, `Email__Provider=Log`, `Scheduler__Bat=false`, giờ chạy `13:35–14:17` ngày 25/12/2026. Chưa có người nhận bàn giao tham gia; các bước `S01–S16` do tác tử thực thi theo yêu cầu của Long.

| Mã | Nội dung | Kết quả | Quan sát / bằng chứng |
|---|---|---|---|
| S01 | Cài mới và mở app | Đạt | Màn `Hệ thống mượn trả thiết bị`, không thanh tiêu đề; nút `Đăng nhập` bị tắt khi trống (`anh/S01.png`) |
| S02 | QT đăng nhập, xem tham số | Đạt | Giờ mở/đóng cửa `07:00`–`17:00` (giờ chạy ~14:00 nằm trong giờ quầy). Ghi nhận lần đầu bấm đăng nhập QT gặp `net::ERR_ABORTED`, thử lại lần 2 thành công |
| S03 | Xem quy định, phí trễ, khung phạt | Đạt | Cả ba tải được: Quy định mượn (4 nhóm), Phí trả trễ (44 dòng), Khung phạt (6 dòng) |
| S04 | Tạo tài khoản NV, cấp phòng | Đạt | Tạo `nvd40l12251335` / mã `NVD40L12251335`, trạng thái `Hoạt động`, cấp quyền `Phòng Thiết bị A` (`Cơ sở 1`) |
| S05 | Nhập kho thiết bị mới | Đạt | Nhập `D40L-12251335-01` (`Máy chiếu Smoke D40L 01`), loại `Máy chiếu`, `Phòng Thiết bị A`, `Sẵn sàng cho mượn` |
| S06 | SV đăng nhập | Đạt | `Trang chủ`: `Xin chào, Sinh viên Kiểm thử`, quyền mượn `Bình thường`, `0 / 2 thiết bị`; đủ 4 tab dưới (`anh/S06.png`) |
| S07 | Tra cứu, chi tiết | Đạt | Lọc `Phòng Thiết bị A`, mở `Máy chiếu`, `Số lượng khả dụng: 4`, có nút `Đặt trước` (`anh/S07_filter.png`, `anh/S07.png`) |
| S08 | Gửi phiếu yêu cầu | Đạt | Qua `Đặt trước thiết bị` (SL 1, 1 giờ), `Xem lại phiếu`; phiếu mới `YC-261225-000711` trạng thái `Chờ duyệt` (`anh/S08_form.png`, `anh/S08_review.png`, `anh/S08.png`) |
| S09 | NV duyệt | Đạt | NV `nvd40l12251335` duyệt `YC-261225-000711` qua hộp xác nhận; hạn giữ chỗ `25/12/2026 14:38` |
| S10 | SV thấy Đã duyệt, thông báo | Đạt | Phiếu `YC-261225-000711` hiển thị `Đã duyệt`, đếm ngược `29:03`, hạn `14:38`; tab `Thông báo` có tin duyệt lúc `25/12/2026 14:08` (`anh/S10_phieu.png`, `anh/S10_thongbao.png`) |
| S11 | NV giao | Đạt | Thẻ SV `24520001`, nguồn `Phiếu yêu cầu` `YC-261225-000711`, giao `D40L-12251335-01`; lập `PM-261225-002423`, hẹn trả `25/12/2026 15:12` |
| S12 | SV thấy Đang mượn | Đạt | `Lịch sử mượn/trả` → `PM-261225-002423` trạng thái `Đang mượn`, đúng `D40L-12251335-01`, hẹn trả `25/12/2026 15:12` (`anh/S12_list.png`, `anh/S12.png`) |
| S13 | NV nhận trả Nguyên vẹn | Đạt | Nhận trả `D40L-12251335-01` kết quả `Nguyên vẹn` lúc `25/12/2026 14:15`; phiếu `PM-261225-002423` chuyển `Đã trả` |
| S14 | SV thấy Đã trả | Đạt | Kéo làm mới `Lịch sử mượn/trả`, `PM-261225-002423` hiển thị `Đã trả` (`anh/S14.png`) |
| S15 | SV đăng xuất | Đạt | `Hồ sơ mượn` → `Đăng xuất` quay về màn đăng nhập `Hệ thống mượn trả thiết bị` (`anh/S15_hoso.png`, `anh/S15.png`) |
| S16 | Khóa NV thử, QT đăng xuất | Đạt | QT khóa `nvd40l12251335` → `Bị khóa`; đăng xuất QT quay về `/dang-nhap` |

Đối chiếu demo UI: không có khác biệt mới quan sát được ngoài các mục đã ghi ở `D35-L` mục 8.

Dữ liệu để lại trên CSDL dùng chung: tài khoản NV `nvd40l12251335` / `NVD40L12251335` (đã `Bị khóa`), thiết bị `D40L-12251335-01` (`Phòng Thiết bị A`, `Máy chiếu`), phiếu yêu cầu `YC-261225-000711` (`Đã nhận`), phiếu mượn `PM-261225-002423` (`Đã trả`).

## 8. Lỗi, hạn chế và quyết định còn mở

| ID | Nội dung | Mức ảnh hưởng | Owner | Hướng xử lý |
|---|---|---|---|---|
| `D39-L` | Chưa clean build/diễn tập bốn luồng | Cao: chưa đủ điều kiện ký | Long | Thực hiện D39-L rồi xét lại nghiệm thu |
| `F-2` (mã của `D38-L`) | `openapi.yaml` Android thiếu `DA_DANG_KY_CHO`, `bao-tri/dang-mo` | Thấp về chức năng; lệch quy ước đồng bộ hợp đồng | Long | PR riêng: chép bản backend, sinh client, chạy lại test |
| `G35-A03` | Cắt/gãy chữ 320 dp × 1,3 | Khó đọc trên màn hẹp chữ lớn | Nhóm, Long | Nhóm chốt bố cục rồi đo lại `SV-06`, `SV-09` |
| `G35-A04` | `SelectView` chưa gộp nhãn và giá trị cho trình đọc màn hình | Tiếp cận | Long | Kiểm TalkBack trên AVD Google Play/máy thật |
| `G35-A05` | `Q1`–`Q3` (`D27-L`) chờ quyết định; gồm mất cảnh báo "chưa xác định" khi rời luồng soạn phiếu | Người dùng có thể không biết cần kiểm tra trước khi gửi lại | Nhóm, Long | Nhóm quyết định |
| `G35-A06` | Tra cứu giữ dữ liệu cũ tới khi làm mới | Thấy sai tình trạng hàng tạm thời | Nhóm, Long | Nhóm xác nhận lỗi hay thiết kế |
| `G35-A07` | Máy cục bộ chưa cấu hình kho ảnh | Chưa chứng minh được ảnh thật | Khôi, Long | Cấu hình rồi chạy `U33-15`, `U34-16`, `E5` |
| `G35-A09` | Chưa kiểm API ≥ 31, thiết bị thật (`KS-12/13`) | Chưa bảo đảm trên máy thật | Long | Kiểm trên AVD/thiết bị phù hợp |
| `G35-W01`, `W02` | `Q07-05` thiếu tài khoản; `U07-8` thiếu dữ liệu | QT-07 chưa đủ bằng chứng | Long, Vương, Khôi | Chuẩn bị tài khoản/dữ liệu rồi chạy |
| `G35-W03` | `U05-5`, `U08-2`, `U09-12`, `K-1..5`, `F-1/F-2`, `TC-02/04/08/10/12/15` còn thiếu | QT05–09 chưa đủ bằng chứng tiếp cận/UI | Long | Chạy trên trình duyệt thật |
| `G35-W05` | Đề xuất thanh lý ở `NV-14` không xác nhận lần hai | Thao tác khó đảo ngược | Thịnh, Long | Nhóm quyết định |
| Release | Chưa có khóa ký APK | Chỉ cài được bản debug trên emulator | Nhóm | Nhóm chốt cách ký |
| `K38T-01` | Vercel phục vụ bản cũ theo `D40-K` (22/12) | QT05–09 trên production có thể không đúng bản | Thịnh | Triển khai lại rồi smoke |
| `B-01` | `next` 16.4.3 chặn build do tác tử tự động chạy, có advisory | Build có thể lỗi | Thịnh, nhóm | Nhóm quyết định nâng phiên bản |
| `NFR-03` | p95 không đạt trên Render miễn phí (`D40-K`) | Ứng dụng có thể chậm | Cả nhóm | Nhóm quyết định hạ tầng |
| `K-136` | Nhóm SV thiếu quy định mượn gây HTTP 500 | SV nhóm đó gặp lỗi | Khôi, Vương | Ràng buộc vận hành `K-143`: kiểm trước mỗi đợt dùng |
| không có | không có lỗi chức năng mới trong smoke S01–S16 | — | — | Theo dõi ghi nhận `net::ERR_ABORTED` khi đăng nhập QT lần đầu ở S02 |

Đã đóng trước D40: `G35-A01`, `A02`, `A08`, `W04` (`D37-L`); `G35-W07` (hợp đồng web trùng byte với backend); `F6` của `D38-L` phần Android (mã bản bàn giao đã có các bản sửa D36, D37 và PR #209). `G35-A10` (cổng RC30) còn theo dõi theo các mục mở ở trên.

## 9. Giới hạn kiểm chứng

- Không kiểm trên thiết bị thật, TalkBack, AVD API ≥ 31, APK release.
- Smoke chạy cục bộ, không trên Render/Vercel; bộ lập lịch tắt nên không kiểm job.
- Tài khoản sinh viên có sẵn (do đồng bộ từ trường), không phải dữ liệu mới tạo.
- Mục 6 phần lớn kế thừa biên bản cũ.
- Smoke `S01–S16` chưa có người nhận bàn giao tham gia; các bước trình duyệt được ghi lại bằng video phiên làm việc (không tách ảnh PNG riêng cho từng màn web vào `anh/`).

## 10. Ký nhận

Bàn giao — Long: ____ · Nhận — chưa có: ____ · Trạng thái: Chờ ký

## 11. Đề xuất cập nhật cột Theo dõi

- Trạng thái: Chờ review (kết luận nghiệm thu: CHƯA ĐẠT)
- Giờ thực tế: Chưa đo
- PR/build/test evidence: biên bản này, commit `fe9c19b`, APK `EEB09E03`
