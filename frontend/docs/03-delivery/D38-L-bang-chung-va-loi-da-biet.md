# D38-L — Bằng chứng và lỗi đã biết — Android và QT05–09

Cập nhật: 19/12/2026 · Người lập: Nguyễn Phi Long · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D38-L; Jira `SEM-190`; `D35-L`, `D36-L`, `D37-L` cùng thư mục; `D35-K` (nhánh `develop`, `backend/docs/05-delivery/`).

## 1. Phiên bản và build

| Hạng mục | Giá trị |
|---|---|
| Nhánh / commit mã nguồn | `docs/chung-huong-dan-d38l` / `5db38f1` (PR #213 sau rebase; mã nguồn tương đương `86de8f98f7872a6eb5ef5ecede6d7491417281b8`) |
| Android | `versionName 1.0`, `versionCode 1`, `minSdk 26`, `compileSdk/targetSdk 36` |
| APK debug SHA-256 | `D55E13E6B595396377B1997D292E9BFFB54B415F89AE829C55CA2DF8A26EB20B` |
| Công cụ Android | JDK `17.0.20.1`, Gradle 8.13, AGP 8.13.2 |
| Công cụ web | Node `v24.14.0`, npm `11.9.0`, Next.js 16.4.3 |

## 2. API base URL theo môi trường

| Môi trường | Địa chỉ gốc (không gồm `/api/v1`) | Trạng thái |
|---|---|---|
| Android debug | `http://10.0.2.2:5283/` | Chỉ emulator |
| Android release | `https://quan-ly-muon-tra-api.onrender.com/` | APK chưa ký, chưa kiểm |
| Web cục bộ | `http://localhost:5283` | Đặt ở `.env.local` |
| API Render | `https://quan-ly-muon-tra-api.onrender.com` | Theo `D35-K`: commit `782216fa`, chưa có PR #209; D38-L không kiểm lại |
| Web Vercel | `https://quan-ly-muon-tra-web.vercel.app` | Có trong CORS (`render.yaml`); D38-L chưa kiểm bản đang chạy |

Cấu hình mẫu không bí mật: web dùng `frontend/web/.env.example` (một biến `NEXT_PUBLIC_API_BASE_URL`); Android đặt `API_BASE_URL` theo `buildType` trong `frontend/android/app/build.gradle.kts`, máy dev chỉ cần `sdk.dir` trong `local.properties` (không commit).

## 3. Hồi quy trên commit chốt

| Kiểm | Kết quả đo |
|---|---|
| `spotlessJavaCheck` | `exit 0` |
| `lintDebug` | `exit 1` (`1 error` `PropertyEscape` tại `local.properties`, `44 warnings`; `0` lỗi mã nguồn) |
| `testDebugUnitTest --rerun-tasks` | `exit 0` (`679/0/0/0`) |
| `assembleDebug` | `exit 0` |
| Web `gen:api` | `exit 0`; `schema.d.ts` không có diff |
| Web `lint` / `format:check` / `typecheck` | `exit 0` / `exit 0` / `exit 0` (`format:check` kiểm với `git config core.autocrlf false` trên worktree sạch; lần chạy trước báo lệch 32 tệp do checkout Windows đổi LF→CRLF) |
| Web `test` | `exit 0` (`71` tệp / `886` ca) |
| Web test QT05–09 | `exit 0` (`7` tệp / `157` ca) |
| Web `build` | Lần 1 `exit 1` (`SecurityFatalError`); lần 2 `exit 0` |
| `D38-R01` (`86de8f9`, backend `1515659`) | Đạt — tài khoản `24520001` đã có sẵn đăng ký chờ `Laptop · Phòng Thiết bị A` (`17/12/2026 20:53`); bấm `Đăng ký chờ` nhận 409 `DA_DANG_KY_CHO`, hiện khối cảnh báo `Đã đăng ký chờ` / `Bạn đã đăng ký chờ loại thiết bị này tại phòng này rồi.` + `Xem danh sách chờ`; danh sách chỉ có 1 đăng ký đang chờ cho loại đó (không tạo trùng) |
| Hồi quy `86de8f9` / `0990e21` (đăng xuất sau khi mở màn từ Trang chủ rồi đổi tab) | Đạt — kiểm chứng trong `D37-L` mục 9.2 trên `emulator-5554` (`24520001` → Trang chủ → Tra cứu thiết bị → lọc Hết hàng → tab Hồ sơ → Đăng xuất → về sạch màn đăng nhập, `0` log `Ignoring popBackStack`, `0` gọi API `401`; đăng nhập lại `24520000` không rò rỉ bộ lọc cũ) và unit test `FA53_MainActivity_XoaNganXepDaLuuTruocKhiVeDangNhap` trong `KhungDieuHuongD06Test` |

## 4. Ma trận nguồn → task → bằng chứng cho tiêu chí còn thiếu sau Gate35

Bảng này bổ sung bằng chứng, **không ký lại gate**.

| Tiêu chí | Nguồn | Task | Bằng chứng | Trạng thái |
|---|---|---|---|---|
| `TC-05` không cắt chữ 320 dp × 1,3 | DS mục 12 | D29-L | `D29-L` mục 2 | Không đạt (`SV-06`, `SV-09`, `G35-A03`) |
| `TC-06`, `CMP-03` vùng chạm liên kết | DS mục 12 | D36-L, D37-L | `D36-L` mục 3; `D37-01`..`06` | Hai lỗi đã đóng (`G35-A01`, `A02`) |
| `DLG-SV-01` xoay màn hình | UI-Screens | D37-L | `D37-19` | Đạt |
| `SCR-SV-10`, `TC-13`, `CMP-23` ảnh thật | UI-Screens, DS | D33-L, D34-L | `U33-15`, `U34-16` | Bị chặn (`G35-A07`) |
| `CMP-06` `SelectView` với TalkBack | DS 8.1 | D29-L | `D29-L` mục 4 | Chưa kết luận |
| `CMP-07` trên Android | DS 8.1 | D35-L | `D35-L` mục 6 | Chưa kết luận |
| `SCR-QT-05..09` trên trình duyệt | UI-Screens 7.5–7.9 | D37-L | `D37-14`..`18` | Đạt ca mở màn ở 1280×800 và 1024×768; còn ca ở các dòng dưới |
| `TC-02`, `TC-04`, `TC-15` web QT05–09 | DS mục 12 | — | Chưa có | Chưa chạy |
| `TC-08` bàn phím web | DS mục 12 | D25-L | `D25-L` mục 5 | Chưa đủ (`K-1..4` của QT-06/08, `K-5`, `F-1/F-2`) |
| `TC-10` trạng thái vùng dữ liệu web | DS mục 12 | D37-L | `TC-10` (chỉ QT-07, lỗi mạng) | Chưa đủ |
| `TC-12` lý do cạnh hành động bị tắt | DS mục 12 | D37-L | `U09-11` (một phần) | Chưa đủ |
| `U05-5`, `U08-2`, `U09-12`, `Q07-05` | D25-L | — | Chưa có | Chưa chạy |
| `U07-8` xóa khung phạt đã dùng | D25-L | — | Thiếu dữ liệu | Bị chặn (`G35-W02`) |
| `KS-12`, `KS-13` sao lưu API ≥ 31 | FC 9.4 | D29-L | Chưa có | Chưa chạy (`G35-A09`) |
| 409 đăng ký chờ trùng | PR #209 | c46c7259 | Unit test; `D38-R01` | Đạt (`D38-R01` trên `86de8f9` với backend `1515659`) |
| Hồi quy đăng xuất sau khi mở màn từ Trang chủ rồi đổi tab | PR #213 | `86de8f9` / `0990e21` | `D37-L` mục 9.2; `KhungDieuHuongD06Test` | Đạt |

## 5. Lỗi và hạn chế còn mở

| ID | Nội dung | Ảnh hưởng tới người dùng | Owner |
|---|---|---|---|
| `D35-K` | Cổng phát hành **NO-GO** | Bản này chưa được duyệt phát hành | Cả nhóm |
| `BR-36` | Lượt giữ chỗ quá hạn vẫn hủy được trước khi job quét, không ghi vi phạm | Trạng thái vi phạm có thể thiếu | Vương |
| `BR-60` | Bồi thường thiết bị mất lấy giá trị lúc lập biên bản, không phải lúc ghi mất | Số tiền có thể sai; đối chiếu tại quầy | Khôi |
| `K-136` | Nhóm sinh viên thiếu quy định mượn gây HTTP 500 | Sinh viên nhóm đó gặp lỗi hệ thống | Khôi |
| `F-2` | `openapi.yaml` phía FE chưa có `DA_DANG_KY_CHO` của PR #209 | Không sinh lại client; app xử lý theo chuỗi `maLoi` | Long, Thịnh |
| `F6` | `develop` chưa có sửa Android D36-L, `360d600`, `c46c7259`, `86de8f9`; nhánh chốt chưa có backend PR #209 | APK từ `develop` khác bản trong biên bản này; backend chạy từ nhánh chốt chưa chặn đăng ký chờ trùng | Long |
| `NFR-03` | p95 không đạt trên Render miễn phí | Có thể chậm | Cả nhóm |
| `G35-A03` | Cắt/gãy chữ ở 320 dp × 1,3 (`SV-06`, `SV-09`) | Khó đọc trên màn hẹp chữ lớn | Nhóm, Long |
| `G35-A04` | `SelectView` chưa gộp nhãn và giá trị cho trình đọc màn hình | Ảnh hưởng tiếp cận | Long |
| `G35-A05` | `Q1`–`Q3` chờ quyết định | Xem `D27-L` mục 6 | Nhóm |
| `G35-A06` | Danh sách tra cứu giữ dữ liệu cũ tới khi làm mới | Kéo để làm mới | Nhóm |
| `G35-A07` | Máy cục bộ chưa cấu hình kho ảnh | Ảnh không tải được | Khôi, Long |
| `G35-A09` | Chưa kiểm API ≥ 31, thiết bị thật | Chưa bảo đảm trên thiết bị thật | Long |
| `G35-W05` | Đề xuất thanh lý ở `NV-14` không có xác nhận lần hai | Ngoài phạm vi QT05–09 | Thịnh, Long |
| Release | Chưa có khóa ký APK | Chỉ cài được bản debug trên emulator | Nhóm |

Ghi nhận thuộc người khác, xem `D35-K` mục 5: `G3`, `D-D33T-01`, `D-D33T-02`, `D34-N`.

## 6. Giới hạn kiểm chứng

- Chỉ kiểm trên emulator, backend cục bộ; không kiểm Render, Vercel, thiết bị thật.
- Không có thêm.

## 7. Đối chiếu hướng dẫn trên build

| Ca | Kết quả | Ghi chú |
|---|---|---|
| `D38-A01` | Đạt | Màn đăng nhập `Hệ thống mượn trả thiết bị`; nút `Đăng nhập` tắt (`enabled=false`) khi chưa nhập đủ |
| `D38-A02` | Đạt | Nhập sai mật khẩu 1 lần: hiện `Thông tin đăng nhập không đúng` |
| `D38-A03` | Đạt | Đăng nhập `24520001` vào `Trang chủ`, đủ 8 lối vào và 4 tab (`Trang chủ`, `Tra cứu`, `Thông báo`, `Hồ sơ`) |
| `D38-A04` | Đạt | Lọc `Còn hàng`, tìm kiếm rỗng hiện `Không tìm thấy thiết bị phù hợp` và `Xóa bộ lọc`; bấm `Xóa bộ lọc` khôi phục danh sách |
| `D38-A05` | Đạt | Loại còn hàng (`Máy chiếu`) có nút `Đặt trước`; loại hết hàng (`D20-V Loai A`) có nút `Đăng ký chờ` |
| `D38-A06` | Đạt | Chọn `D28K-A-261210175334`, `D28K-Loai-261210175334 × 1`, `2 giờ` → `Xem lại phiếu` đúng tóm tắt → `Sửa` quay lại biểu mẫu |
| `D38-A07` | Đạt | Mở đủ 6 lối vào còn lại và tab `Thông báo`, tiêu đề đúng tên, không crash |
| `D38-A08` | Đạt | Kéo làm mới khi có dữ liệu giữ cache; khi mở `Hồ sơ mượn` chưa có dữ liệu lúc tắt backend hiện `Hệ thống đang khởi động, vui lòng chờ` rồi khối `Không tải được dữ liệu. Kiểm tra kết nối rồi thử lại.` + `Thử lại`; bật lại backend và bấm `Thử lại` tải lại được |
| `D38-A09` | Đạt | `Hồ sơ mượn` → `Đăng xuất` về màn đăng nhập (ca hồi quy `86de8f9` / `0990e21` mở màn từ Trang chủ rồi đổi tab trước khi đăng xuất ghi tại mục 3 và `D37-L` mục 9.2) |
| `D38-W01` | Đạt | Đăng nhập `admin-e2e-d04k` vào `/qt`; menu có `Cấu hình` (4 mục) và `Tài khoản nhân viên` |
| `D38-W02` | Đạt | Mở 4 màn Cấu hình; mở hộp sửa `Quy định mượn`, `Phí trả trễ` rồi `Hủy`; kiểm tra menu `Sửa`, `Tắt`, `Xóa` ở `Khung phạt` và 8 trường ở `Tham số hệ thống` |
| `D38-W03` | Đạt | Mở `Tài khoản nhân viên`, mở hộp `Tạo tài khoản` có đủ 5 trường (thứ tự thực tế trên hộp thoại: `Tên đăng nhập`, `Mật khẩu`, `Họ tên`, `Mã nhân viên`, `Email` — đã chỉnh mục 5.5 của hướng dẫn theo đúng thứ tự này) rồi `Hủy` |
| `D38-W04` | Đạt | Phiên mới chưa có dữ liệu đệm, tắt backend, mở `Khung phạt` hiện `Không tải được dữ liệu. Kiểm tra kết nối rồi thử lại.` + `Thử lại`; bật backend và bấm `Thử lại` hiện danh sách 6 khung phạt |
| `D38-W05` | Đạt | `Đăng xuất` chuyển về `/dang-nhap`; đăng nhập lại, đóng tab cũ mở `/qt` ở tab mới đều yêu cầu đăng nhập lại |

Phần của hướng dẫn dựa trên mã nguồn và biên bản cũ, không thao tác lại trong D38-L: gửi phiếu (mục 3.2), rời danh sách và từ chối nhận (3.3), chi tiết từng danh sách (3.4), khóa quyền mượn (3.5), các thao tác lưu (mục 5) và mục 7.
