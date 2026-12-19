# Android (sinh viên) — Checklist khởi tạo D01-L

> Tài liệu truy vết của dự án Android, lập ở D01-L ngày làm việc 01. Mục ghi **OPEN** là chưa được nhóm duyệt và không được tự triển khai.
> Nguồn: `Frontend-Architecture.md` (FA), `Frontend-Conventions.md` (FC), `UI-Screens.md`, `User-Flows.md`, `openapi.yaml` v1.1.0, `BANG_THEO_DOI_40_NGAY.md`.

## 1. Quyết định cấu hình dự án

| Hạng mục | Giá trị | Trạng thái | Căn cứ |
|---|---|---|---|
| Vị trí dự án Gradle | `frontend/android/` | Người dùng chốt ngày 13/11/2026, theo cấu trúc repo hiện tại | `README.md` |
| Ngôn ngữ | Java | Đã chốt | FA-02, KT-04 |
| Giao diện | XML Views, ViewBinding | Theo kế hoạch D01-L và ĐX-FA-12 | D01-L, ĐX-FA-12 |
| `minSdk` | 26 | Theo kế hoạch D01-L và ĐX-FA-13 | D01-L, ĐX-FA-13 |
| Gói gốc (`namespace` và `applicationId`) | `com.nhom13.quanlymuontra` | Đề xuất của Architect theo ủy quyền ngày 13/11/2026, chờ nhóm xác nhận | FA 5.2: "do nhóm đặt" |
| `compileSdk`, `targetSdk` | 36, 36 | Như trên | AGP 8.13 hỗ trợ tối đa API 36 trở lên |
| Android Gradle Plugin | 8.13.2 | Như trên | Bản cuối của dòng 8.x |
| Gradle wrapper | 8.13 | Như trên | Gradle tối thiểu và mặc định của AGP 8.13 |
| JDK dùng để build | 17 đến 24 (khuyến nghị 17) | Như trên | AGP cần JDK 17 trở lên; Gradle 8.13 chạy được đến JDK 24 |
| Mức ngôn ngữ Java | 17 | Như trên | Khớp JDK tối thiểu của AGP |
| Cách khai báo Gradle | Kotlin DSL, `gradle/libs.versions.toml` | Như trên | FC 10.2: khai báo tập trung, khóa phiên bản |
| Phiên bản thư viện (D02-L) | Plugin `org.openapi.generator` 7.25.0, Retrofit 3.0.0, OkHttp 4.12.0, Gson 2.13.2, gson-fire 1.9.0, `lifecycle-viewmodel` 2.10.0, `androidx.annotation` 1.9.1, JUnit 4.13.2; khóa trong `gradle/libs.versions.toml` | Đề xuất của Architect, chờ nhóm xác nhận | FC 1.4, FC 10.2; Gson, gson-fire, `androidx.annotation` ngoài danh sách FC 1.4 nên cần nhóm duyệt và cập nhật `Frontend-Architecture.md` |
| Phiên bản thư viện (D03-L) | `androidx.lifecycle:lifecycle-livedata` 2.10.0, dùng chung khóa `lifecycle` trong `gradle/libs.versions.toml` | Đề xuất của Architect, chờ nhóm xác nhận | FC 1.4, FC 10.2; LiveData thuộc ĐX-FA-12 nhưng artifact chưa nằm trong danh sách đã khóa |
| Phiên bản thư viện (D05-L) | `com.google.android.material:material` 1.14.0, khóa `material` trong `gradle/libs.versions.toml` | Đề xuất của Architect, chờ nhóm xác nhận | FC 1.4, FC 10.2; xem mục 10 |
| Phiên bản thư viện (D06-L) | `androidx.navigation:navigation-fragment` 2.9.8 và plugin Safe Args `androidx.navigation.safeargs` 2.9.8 (khóa `navigation`); `com.squareup.retrofit2:converter-gson` 3.0.0 (dùng chung khóa `retrofit`) | Đề xuất của Architect, chờ nhóm xác nhận | FC 1.4, FC 10.2; xem mục 11 |
| Phiên bản thư viện (D07-L) | `androidx.swiperefreshlayout:swiperefreshlayout` 1.1.0 (khóa `swiperefreshlayout`) | Đề xuất của Architect, chờ nhóm xác nhận | FC 1.4, FC 6.6 (kéo để làm mới); xem mục 12 |
| Phiên bản thư viện (D08-L) | `androidx.recyclerview:recyclerview` `1.2.1` (khóa `recyclerview`), đúng bản `material` 1.14.0 đang kéo vào, đo bằng `:app:dependencies` | Đề xuất của Architect, chờ nhóm xác nhận | FC 1.4, FC 6.6 (`ListAdapter`, `DiffUtil`); xem mục 13 |
| Phiên bản thư viện (D09-L) | `com.github.bumptech.glide:glide` `5.0.7` (khóa `glide`), dòng ổn định 5.0.x hiện hành; phương án lùi 4.16.0 nếu kiểm metadata AAR không qua | Đề xuất của Architect, chờ nhóm xác nhận | FC 1.4, FC 10.2, ĐX-FA-15; xem mục 14 |
| Phiên bản thư viện khác | Chưa có thư viện nào khác chưa khóa; MockWebServer đã khóa ở D04-L, Navigation ở D06-L, RecyclerView ở D08-L, Glide ở D09-L | OPEN | FC 1.4: thư viện mới khóa khi task đầu tiên dùng và phải được nhóm duyệt |

Lý do chọn AGP 8.13.2 thay vì dòng 9.x: AGP 9 đổi mô hình DSL và bỏ API cũ mà một số plugin còn dùng. Plugin sinh client (D02-L) và Safe Args (D06-L) chưa được kiểm chứng với AGP 9 trong tài liệu này. Chuyển lên AGP 9 là một quyết định riêng của nhóm.

Hệ quả cần nhớ cho các ngày sau, không thuộc D01-L: với `targetSdk` 36, Android bắt buộc giao diện tràn viền; bố cục các màn hình phải xử lý inset hệ thống.

## 2. Checklist build (mẫu dùng lại)

Chạy trong thư mục `frontend/android`. Kết quả của từng lần chạy ghi ở mô tả pull request, không ghi vào tệp này.

- [ ] `java -version` cho JDK từ 17 đến 24
- [ ] Biến `ANDROID_HOME` trỏ tới Android SDK có `platforms;android-36` và `build-tools;35.0.0`
- [ ] `.\gradlew.bat --version` báo Gradle 8.13
- [ ] `.\gradlew.bat :app:assembleDebug` kết thúc `BUILD SUCCESSFUL`
- [ ] `.\gradlew.bat :app:testDebugUnitTest` kết thúc `BUILD SUCCESSFUL`
- [ ] `git status` không liệt kê `local.properties`, `build/`, `.gradle/`, `.idea/`
- [ ] Không có mã client sinh từ OpenAPI trong kho mã (FA 5.8)
- [ ] `app/openapi/openapi.yaml` trùng byte với `openapi.yaml` nguồn của backend
- [ ] Không có Activity, Fragment hay layout nào do D01-L tạo

## 3. Hợp đồng API

| Mục | Giá trị |
|---|---|
| Tệp hợp đồng trong dự án | `app/openapi/openapi.yaml` (FC 10.2) |
| Phiên bản | `info.version` 1.1.0, OpenAPI 3.0.3 |
| Tổng số thao tác | 88 |
| Nhóm cần sinh cho Android | Tag `Xác thực` (5 thao tác) và tag `Sinh viên` (16 thao tác), tổng 21 (ĐX-FA-16) |
| Bao đóng schema của 21 thao tác | 49 schema; không có `oneOf` hay `discriminator` |
| Schema có `discriminator` ngoài phạm vi | `KiemTraNguonRequest`, `LapPhieuMuonRequest`, `BaoCaoJson` (thuộc nhóm Quầy và Quản trị, không sinh) |
| Mã lỗi `MaLoi` | 32 giá trị |
| Quy tắc mã sinh | Sinh vào thư mục build, không commit, không sửa tay (FA 3.2, 5.8); kiểu thời gian `java.time`; giữ nguyên mã trạng thái lạ (ĐX-FC-21) |

Danh sách khóa. Cột "Android gọi" ghi màn hình theo Phụ lục B của `UI-Screens.md`.

| # | Phương thức và đường dẫn (sau `/api/v1`) | `operationId` | Cần token | Android gọi |
|---|---|---|---|---|
| 1 | POST `/auth/sinh-vien/dang-nhap` | `authDangNhapSinhVien` | Không | SCR-CM-01 |
| 2 | POST `/auth/nhan-vien/dang-nhap` | `authDangNhapNhanVien` | Không | Không gọi (web, SCR-CM-02) |
| 3 | POST `/auth/lam-moi` | `authLamMoi` | Không | SCR-CM-03 và tầng mạng |
| 4 | POST `/auth/dang-xuat` | `authDangXuat` | Không | SCR-CM-03; nút Đăng xuất ở SCR-SV-14 |
| 5 | GET `/auth/toi` | `authToi` | Có | Không gọi (web) |
| 6 | GET `/sv/tra-cuu/thiet-bi` | `svTraCuuThietBi` | Có | SCR-SV-02, SCR-SV-04 |
| 7 | GET `/sv/tra-cuu/thiet-bi/{maLoai}` | `svTraCuuThietBiChiTiet` | Có | SCR-SV-03 |
| 8 | POST `/sv/phieu-yeu-cau-muon` | `svGuiPhieuYeuCauMuon` | Có | SCR-SV-05 |
| 9 | GET `/sv/phieu-yeu-cau-muon` | `svDsPhieuYeuCauMuon` | Có | SCR-SV-06, SCR-SV-07 |
| 10 | GET `/sv/phieu-yeu-cau-muon/{ma}` | `svChiTietPhieuYeuCauMuon` | Có | SCR-SV-06, SCR-SV-07 |
| 11 | POST `/sv/dang-ky-cho` | `svDangKyCho` | Có | SCR-SV-03, SCR-SV-04, DLG-SV-01 |
| 12 | GET `/sv/dang-ky-cho` | `svDsDangKyCho` | Có | SCR-SV-08 |
| 13 | POST `/sv/dang-ky-cho/{ma}/roi` | `svRoiDangKyCho` | Có | SCR-SV-08 |
| 14 | GET `/sv/phieu-muon` | `svDsPhieuMuon` | Có | SCR-SV-09, SCR-SV-10 |
| 15 | GET `/sv/phieu-muon/{ma}` | `svChiTietPhieuMuon` | Có | SCR-SV-09, SCR-SV-10 |
| 16 | GET `/sv/bien-ban-vi-pham` | `svDsBienBanViPham` | Có | SCR-SV-11 |
| 17 | GET `/sv/thong-bao` | `svDsThongBao` | Có | SCR-SV-13 |
| 18 | GET `/sv/toi` | `svToi` | Có | SCR-SV-01, SCR-SV-03, SCR-SV-04, SCR-SV-14 |
| 19 | GET `/sv/vi-pham` | `svDsViPham` | Có | SCR-SV-12 |
| 20 | GET `/sv/phong-thiet-bi` | `svDsPhongThietBi` | Có | SCR-SV-02, SCR-SV-04 |
| 21 | GET `/sv/loai-thiet-bi` | `svDsLoaiThietBi` | Có | SCR-SV-02, SCR-SV-04 |

Ghi chú cho D02-L:

- Hai thao tác Xác thực (`authDangNhapNhanVien`, `authToi`) Android không gọi nhưng nằm cùng tag `Xác thực`. Cách lọc để sinh hoặc bỏ chúng do D02-L quyết định, không quyết định ở D01-L.
- Tên tag trong `openapi.yaml` có dấu và khoảng trắng (`Xác thực`, `Sinh viên`). D02-L phải kiểm tra bộ sinh lọc đúng theo tag và đặt tên lớp sinh đúng.
- Tên phương thức `Repository` trùng `operationId` (ĐX-FC-02).

## 4. Bảng truy vết màn hình Android

Tổng cộng 16 màn hình và 1 hộp thoại. Tên Fragment và tham số theo FA 5.3; luồng theo `UI-Screens.md` 2.1; use case theo `User-Flows.md` 2.3; API theo Phụ lục B của `UI-Screens.md`.

| Mã | Tên | Fragment | Tham số Safe Args | Vị trí điều hướng | Luồng | Use case | API (`operationId`) |
|---|---|---|---|---|---|---|---|
| SCR-CM-03 | Khởi động và khôi phục phiên | `KhoiDongFragment` | Không | Điểm bắt đầu của graph; không có thanh điều hướng dưới | UF-CM-03 | UC-19 | `authLamMoi`, `authDangXuat` |
| SCR-CM-01 | Đăng nhập sinh viên | `DangNhapSinhVienFragment` | Không | Không có thanh điều hướng dưới | UF-CM-01 | UC-19 | `authDangNhapSinhVien` |
| SCR-SV-01 | Trang chủ sinh viên | `TrangChuFragment` | Không | Tab Trang chủ | ĐX-UF-02, UF-SV-08 | UC-17, UC-02 | `svToi` |
| SCR-SV-02 | Tra cứu thiết bị | `TraCuuThietBiFragment` | Không | Tab Tra cứu | UF-SV-01 | UC-01 | `svTraCuuThietBi`, `svDsLoaiThietBi`, `svDsPhongThietBi` |
| SCR-SV-03 | Chi tiết loại thiết bị tại phòng | `ChiTietLoaiThietBiFragment` | `maLoai`, `maPhong` | Mở chồng lên | UF-SV-01, 02, 03 | UC-01, UC-02, UC-03 | `svTraCuuThietBiChiTiet`, `svToi`, `svDangKyCho` |
| SCR-SV-04 | Soạn phiếu yêu cầu mượn | `SoanPhieuYeuCauFragment` | `maPhong`, `maLoai` (cả hai tùy chọn); số lượng ban đầu 1 | Nav graph con soạn phiếu, dùng chung `SoanPhieuViewModel` với SCR-SV-05 | UF-SV-02, UF-SV-03 | UC-02, UC-03 | `svTraCuuThietBi`, `svDsLoaiThietBi`, `svDsPhongThietBi`, `svToi`, `svDangKyCho` |
| SCR-SV-05 | Xem lại và gửi phiếu yêu cầu | `XemLaiPhieuYeuCauFragment` | Không | Nav graph con soạn phiếu | UF-SV-02 | UC-02 | `svGuiPhieuYeuCauMuon` |
| SCR-SV-06 | Danh sách phiếu yêu cầu của tôi | `DanhSachPhieuYeuCauFragment` | Không | Mở chồng lên | UF-SV-05 | UC-02, UC-06 | `svDsPhieuYeuCauMuon`, `svChiTietPhieuYeuCauMuon` |
| SCR-SV-07 | Chi tiết phiếu yêu cầu mượn | `ChiTietPhieuYeuCauFragment` | `maPhieu`, `cheDoVuaGui` | Mở chồng lên | UF-SV-02, UF-SV-05 | UC-02, UC-06 | `svDsPhieuYeuCauMuon`, `svChiTietPhieuYeuCauMuon` |
| SCR-SV-08 | Danh sách đăng ký chờ của tôi | `DanhSachDangKyChoFragment` | Không | Mở chồng lên | UF-SV-03, UF-SV-04 | UC-03, UC-10 | `svDsDangKyCho`, `svRoiDangKyCho` |
| SCR-SV-09 | Lịch sử mượn/trả | `LichSuMuonTraFragment` | Không | Mở chồng lên | UF-SV-06 | UC-05 | `svDsPhieuMuon`, `svChiTietPhieuMuon` |
| SCR-SV-10 | Chi tiết phiếu mượn | `ChiTietPhieuMuonFragment` | `maPhieu` | Mở chồng lên | UF-SV-06 | UC-05 | `svDsPhieuMuon`, `svChiTietPhieuMuon` |
| SCR-SV-11 | Biên bản và phí phạt | `BienBanPhiPhatFragment` | Không | Mở chồng lên | UF-SV-06 | UC-05 | `svDsBienBanViPham` |
| SCR-SV-12 | Danh sách vi phạm | `DanhSachViPhamFragment` | Không | Mở chồng lên | UF-SV-06 | UC-05 | `svDsViPham` |
| SCR-SV-13 | Thông báo | `ThongBaoFragment` | Không | Tab Thông báo | UF-SV-07 | UC-17, FR-24 | `svDsThongBao` |
| SCR-SV-14 | Hồ sơ mượn | `HoSoMuonFragment` | `cheDoBiChan`, `hanhDongDaChon`, `coNutQuayLai` | Tab Hồ sơ | UF-SV-08 | UC-17, UC-02 | `svToi`; nút Đăng xuất gọi `authDangXuat` |
| DLG-SV-01 | Hộp thoại Đã đăng ký chờ | `DaDangKyChoDialogFragment` | Không | Hộp thoại, có nút tới SCR-SV-08 | UF-SV-03 | UC-03 | `svDangKyCho` |

Thanh điều hướng dưới có bốn mục: Trang chủ (SCR-SV-01), Tra cứu (SCR-SV-02), Thông báo (SCR-SV-13), Hồ sơ (SCR-SV-14). Mỗi tab giữ ngăn xếp quay lại riêng (FA 5.3).

Mọi lối vào SCR-SV-04 (từ SCR-SV-01, 03, 06, 07) và hành động Đăng ký chờ (SCR-SV-03, 04) phải kiểm tra quyền mượn bằng `svToi` tại thời điểm đó; quyền khác Bình thường thì mở SCR-SV-14 với `cheDoBiChan` và `hanhDongDaChon` (FA 5.3, quy tắc 3).

## 5. Điều hướng dự kiến

Theo sơ đồ `UI-Screens.md` 2.2. Đây là bản ghi truy vết; nav graph thật nằm ở `app/src/main/res/navigation/nav_graph.xml` (D06-L), hiện có sáu điểm đến: `khoiDongFragment` (điểm bắt đầu), `dangNhapSinhVienFragment` và bốn tab gốc; các màn hình mở chồng thêm ở các ngày sau.

| Từ | Đến | Điều kiện |
|---|---|---|
| SCR-CM-03 | SCR-CM-01 | Không có phiên hoặc làm mới thất bại |
| SCR-CM-03 | SCR-SV-01 | Khôi phục được phiên |
| SCR-CM-01 | SCR-SV-01 | Đăng nhập thành công |
| SCR-SV-01 | SCR-SV-02, SCR-SV-06, SCR-SV-08, SCR-SV-09, SCR-SV-11, SCR-SV-12, SCR-SV-14 | Lối vào chức năng |
| SCR-SV-01 | SCR-SV-04 | Đặt trước thiết bị |
| SCR-SV-02 | SCR-SV-03 | Chọn một loại thiết bị |
| SCR-SV-03 | SCR-SV-04 | Đặt trước, loại còn hàng |
| SCR-SV-03 | DLG-SV-01 | Đăng ký chờ, loại hết hàng |
| SCR-SV-03 | SCR-SV-14 | Quyền mượn bị chặn |
| SCR-SV-04 | SCR-SV-05 | Xem lại phiếu |
| SCR-SV-04 | DLG-SV-01 | Đăng ký chờ cho loại hết hàng |
| SCR-SV-05 | SCR-SV-07 | Gửi thành công |
| SCR-SV-05 | SCR-SV-04 | Lỗi cần sửa |
| SCR-SV-05 | SCR-SV-14 | Quyền mượn bị chặn |
| SCR-SV-06 | SCR-SV-07 | Chọn một phiếu |
| SCR-SV-06 | SCR-SV-04 | Tạo phiếu mới |
| SCR-SV-07 | SCR-SV-04 | Tạo phiếu mới |
| SCR-SV-07 | SCR-SV-09 | Phiếu đã nhận |
| SCR-SV-08 | SCR-SV-09 | Đã nhận |
| SCR-SV-08 | SCR-SV-12 | Hết hạn |
| DLG-SV-01 | SCR-SV-08 | Nút trong hộp thoại |
| SCR-SV-09 | SCR-SV-10 | Chọn một phiếu mượn |
| SCR-SV-11 | SCR-SV-10 | Chọn một phiếu mượn |
| SCR-SV-12 | SCR-SV-11 | Xem biên bản |
| SCR-SV-14 | SCR-SV-11 | Có biên bản chưa nộp |
| SCR-SV-13 | SCR-SV-06, SCR-SV-08, SCR-SV-09, SCR-SV-11 | Chọn thông báo theo `loaiThongBao` (FA 5.3, quy tắc 4) |

## 6. Phạm vi Android giai đoạn 1

- 17 use case giai đoạn 1: UC-01, 02, 03, 05, 06, 07, 08, 09, 10, 11, 12, 13, 14, 15, 16, 17, 19 (`User-Flows.md` 2.2).
- Use case có màn hình hoặc hiệu ứng nhìn thấy trên Android qua các luồng ở mục 4: UC-01, 02, 03, 05, 06, 10, 17, 19.
- Use case chỉ làm trên web, Android không có màn hình: UC-07, 08, 09, 11, 12, 13, 14, 15, 16.
- Ngoài giai đoạn 1, không có màn hình hay hành động: UC-04, 18, 20, 21, 22, 23, 24 (FA-09).
- Không có trên Android: tự đăng ký, quên mật khẩu, đổi mật khẩu, thông báo đẩy, đánh dấu đã đọc thông báo, chọn hoặc tải ảnh lên, quét mã bằng camera.

## 7. Quyết định G1–G3

Trạng thái chung: **OPEN**. Định nghĩa gốc của G1–G7 nằm trong `KE_HOACH_CHI_TIET_40_NGAY.md`; tệp này chưa có trong tài liệu dùng để lập D01-L (xác minh ngày 13/11/2026). Vì vậy tệp này không diễn giải nội dung của G1–G3.

| Quyết định | Trạng thái | Task trong `BANG_THEO_DOI_40_NGAY.md` có nhắc |
|---|---|---|
| G1 | OPEN | D01-K, D01-V, D01-L, D02-K, D08-V, D09-V, D13-K, D14-T, D16-T, D19-T, D20-V, D30-T, D31-V, D31-T, D38-V |
| G2 | OPEN | D01-K, D01-V, D01-L, D02-K, D08-V, D09-V, D13-K, D15-T, D16-T, D18-T, D19-T, D20-V, D30-T, D31-V, D31-T, D38-V |
| G3 | OPEN | D01-K, D01-L, D02-K, D12-N, D13-K, D13-N, D14-N, D15-N, D24-N, D24-T, D26-T, D27-N, D30-N, D30-T, D34-K, D34-N, D34-T, D36-N, D38-N |

- D02-K, bước 3 ghi sẽ "Chốt G1/G2/G3/G5/G7 từ phương án đã chuẩn bị".
- Ngoài D01-L, không task Android (cột L) nào trong `BANG_THEO_DOI_40_NGAY.md` nhắc G1–G3. Điều này cần xác nhận lại khi có `KE_HOACH_CHI_TIET_40_NGAY.md`.
- Quy tắc: Android không tự đặt chính sách cho G1–G3. Khi một task Android cần kết quả của chúng, giữ gate OPEN theo `BANG_THEO_DOI_40_NGAY.md` cho đến khi có quyết định được duyệt.

## 8. Quyết định D02-L

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Sinh cả 21 thao tác của hai tag, gồm `authDangNhapNhanVien` và `authToi` dù Android không gọi | ĐX-FA-16 định nghĩa phạm vi theo tag; lọc theo `operationId` phải bảo trì danh sách khi hợp đồng đổi |
| 2 | Lọc bằng quy tắc normalizer `FILTER` giá trị `tag:XacThuc\|SinhVien` | Cơ chế chính thức của openapi-generator: thao tác không khớp bị đánh `x-internal` và không sinh |
| 3 | Bản hợp đồng Android `app/build/openapi/openapi-android.yaml` do task `taoHopDongAndroid` tạo; `app/openapi/openapi.yaml` không bị sửa | Giữ nguyên hợp đồng nguồn |
| 4 | Bản Android bỏ khóa `enum` trong `components.schemas`: mọi mã trạng thái, loại, kết quả, vai trò, `maLoi` là `String` | Enum Java do bộ sinh tạo ném lỗi (hoặc trả `null` nếu trường nullable) khi gặp mã lạ; `enumUnknownDefaultCase` làm mất mã gốc. FA 5.5 và ĐX-FC-21 yêu cầu hiển thị nguyên mã |
| 5 | Đổi tag `Xác thực` thành `XacThuc`, `Sinh viên` thành `SinhVien` trong bản Android | Lớp API sinh ra có tên ASCII: `XacThucApi`, `SinhVienApi` |
| 6 | Chỉ sinh tệp hỗ trợ `JSON.java`; không sinh `ApiClient` và lớp xác thực sinh sẵn | `Retrofit` và `OkHttpClient` do `AppContainer` dựng ở D04-L (FA 5.5) |
| 7 | `schemaMappings` loại 3 schema `discriminator` (`KiemTraNguonRequest`, `LapPhieuMuonRequest`, `BaoCaoJson`) | ĐX-FA-16 |
| 8 | Sinh kiểu thời gian `java.time` (`dateLibrary=java8`), Gson | FC 6.4 |
| 9 | `ApiCallback`, `ApiError`, `UiState`, `Event`, `AppContainer`, `UngDung`, `AppViewModelFactory` đã có; chưa có `Repository` cụ thể | Repository đầu tiên là `XacThucRepository` ở D06-L; cần Retrofit và bộ chuẩn hóa lỗi của D04-L |

Cảnh báo cho D04-L (mâu thuẫn M1, chưa giải quyết): FA 3.2 và FC 6.4 coi `/api/v1` là hằng số của `data/api` còn `API_BASE_URL` không có `/api/v1`; nhưng mỗi `path` trong `openapi.yaml` đã chứa `/api/v1`. Dòng chú thích do bộ sinh tạo, quan sát được ngày D02-L:

- @GET("api/v1/sv/phieu-muon/{ma}")
- @GET("api/v1/sv/phieu-yeu-cau-muon/{ma}")
- @POST("api/v1/sv/dang-ky-cho")

Không thêm hằng số `/api/v1` vào địa chỉ gốc khi dựng Retrofit nếu các dòng trên đã bắt đầu bằng `api/v1/` hoặc `/api/v1/`; cần nhóm xác nhận cách xử lý trước khi cài D04-L.

Chưa có trong D02-L: `NhomLoi` (FA 3.4, FC 7.4) và `LoiTruong` (FC 9.3) không nằm trong task nào của `BANG_THEO_DOI_40_NGAY.md`, cần người dùng giao việc; chuẩn hóa lỗi (`ApiErrorParser`) thuộc D04-L bước 2.

## 9. Quyết định D03-L

Nguồn: FA 5.4, 5.10; FC 6.5, 6.8, 9.1–9.4; ĐX-FA-13, ĐX-FA-14. Mọi quyết định dưới đây là đề xuất của Architect, chờ nhóm xác nhận.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Mỗi token mã hóa riêng; chuỗi lưu là `Base64(IV)` + `:` + `Base64(bản mã)` bằng `java.util.Base64`; hai giá trị ghi trong một `commit()` | FA 5.4; `java.util.Base64` có từ API 26 (ĐX-FA-13); `commit()` để cặp token mới xuống đĩa trước khi replay (FA 3.5) |
| 2 | Ranh giới mã hóa `TokenCipher`, lỗi là `GeneralSecurityException`; bản thật `KeystoreCipher` | Kế hoạch D03-L; FC 9.1 (boundary mã hóa giả khi kiểm thử JVM) |
| 3 | Tệp `SharedPreferences` tên `phien_dang_nhap`; `allowBackup="false"` cùng `backup_rules.xml` và `data_extraction_rules.xml` loại tệp này; `CauHinhSaoLuuPhienTest` kiểm sự trùng khớp | FA 5.4, FC 6.5, ĐX-FA-14 |
| 4 | `SessionManager` phát `TrangThaiPhien` (`CHUA_KHOI_PHUC`, `CO_PHIEN`, `KHONG_CO_PHIEN`) bằng `postValue`; token lấy qua `getTokenPair()` | FA 5.1, 5.3 quy tắc 5; D04-L gọi từ luồng mạng |
| 5 | Chưa nối `SessionManager` vào `AppContainer`; `TokenStore.create(Context)` sẵn để nối ở D04-L | `AppContainer` cần `Context`; người dùng đầu tiên là `AuthInterceptor` (D04-L) |
| 6 | Test `SessionManager` thay bộ thực thi của `LiveData` bằng `ArchTaskExecutor.setDelegate`, không thêm `core-testing` | FC 9.1 cấm thêm thư viện kiểm thử |

Phạm vi kiểm chứng của D03-L: test trong `src/test` chạy trên JVM với boundary mã hóa giả; **không** chứng minh Android Keystore thật và **không** chứng minh hệ điều hành loại tệp khỏi sao lưu. Kiểm tra trên thiết bị/emulator theo FC 9.4 thuộc D18-L: **chưa chạy**.

Chưa có trong D03-L (thuộc ngày sau): kiểm hạn `exp` của JWT khi khởi động và điều hướng theo `TrangThaiPhien` (D06-L), `AuthInterceptor`/`TokenAuthenticator` và lý do `ApiError` khi kết thúc phiên (D04-L).

## 10. Quyết định D05-L

Nguồn: DS 3 đến 9, Phụ lục A đến C; FC 3.3, 3.5, 6.6, 7.1 đến 7.3, 8.4, 9.3, 10.3, Phụ lục A; FA 5.2; UI-Screens 3.1 đến 3.4; `BANG_THEO_DOI_40_NGAY.md` D05-L. Mọi quyết định dưới đây là đề xuất của Architect, chờ nhóm xác nhận.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Khóa Material Components `1.14.0` trong `libs.versions.toml` (khóa `material`) | FC 1.4: khóa khi task đầu tiên dùng và phải được nhóm duyệt. Bản ổn định 13/05/2026 yêu cầu compileSdk 35 trở lên, minSdk 23 trở lên, dựng bằng AGP 8.11.1; tương thích compileSdk 36, minSdk 26, AGP 8.13.2 của dự án |
| 2 | Theme `Theme.QuanLyMuonTra` kế thừa `Theme.MaterialComponents.Light.NoActionBar` (dòng M2), áp dụng ở `<application>`, `android:forceDarkAllowed=false` | FC 6.6 yêu cầu biến thể sáng của Material Components, không DayNight. Dòng M2 gần Design-System hơn M3 (bo góc 8 dp, thẻ không đổ bóng, nút cao 48 dp) |
| 3 | Token Android chỉ gồm token áp dụng cho Android: bỏ `hover`, `-pressed` của nút, `text.link-hover`, `border.control-hover`, `size.control.*`, `size.table.*`, `z.*`, `layout.web.*`, `motion.*` | DS mục 6 (nhấn trên Android là gợn sóng `ds_color_overlay_pressed`), DS Phụ lục C (token riêng nền tảng). Token `motion.*` thêm khi có thành phần dùng chuyển động |
| 4 | Độ đậm 400 và 700 dùng `sans-serif`, độ đậm 500 dùng `sans-serif-medium`, mã dùng `monospace`; không gói phông | ĐX-DS-04; `android:textFontWeight` cần API 28 trong khi minSdk là 26 |
| 5 | Nhãn trạng thái tra theo cặp (`HoTrangThai`, mã) trong `NhanTrangThai`; mã lạ hiển thị nguyên mã, tông trung tính, không biểu tượng; tra phân biệt chữ hoa chữ thường; `null` hiển thị dấu gạch dài | DS 7.1, FC 7.3, UI-Screens 3.3; mã API là chữ hoa cố định (mọi giá trị enum trong `openapi.yaml`) |
| 6 | Thêm `HangSo.MUI_GIO_VN`, `HangSo.NGUONG_THONG_BAO_KHOI_DONG_GIAY` (8 giây) và `HangSo.GIA_TRI_THIEU` (U+2014) | FC 7.1, ĐX-FA-04, ĐX-DS-12; mỗi hằng số một nơi định nghĩa |
| 7 | Thêm lớp `TextLinkView` (kế thừa `MaterialTextView`) cho CMP-03 | XML không có thuộc tính gạch chân mà DS CMP-03 (kèm NT-02) yêu cầu luôn gạch chân. Phụ lục A của FC chỉ ghi `Widget.Ds.Link`; cần bổ sung tên lớp này vào Phụ lục A khi nhóm duyệt |
| 8 | `ErrorView` chọn nội dung bằng `TrinhBayLoi.choVung`: `MANG` và `QUA_THOI_GIAN` là lỗi mạng; mọi lỗi HTTP là lỗi hệ thống kèm `traceId` nếu có; `HUY` ẩn view | DS 9.4, 9.8; FA 3.3 quy tắc 4; FA 3.4 đoạn cuối (mã không có xử lý riêng và phản hồi không phải problem+json) |
| 9 | Biểu tượng lỗi mạng và rỗng dùng tông trung tính; biểu tượng lỗi hệ thống dùng `ds_color_tone_danger_icon` | DS 8 CMP-25 chỉ chỉ định màu cho lỗi hệ thống; rỗng không phải lỗi (DS 9.3) |
| 10 | Ô nhập: nhãn là `TextView` riêng phía trên ô (có `android:labelFor`), tắt nhãn nổi `hintEnabled`; biểu tượng lỗi là biểu tượng tích hợp của `TextInputLayout` ở cuối ô | DS CMP-04 đặt nhãn luôn hiện phía trên; `TextInputLayout` không có biểu tượng đầu dòng lỗi |
| 11 | Thẻ chỉ có hình thức tĩnh `Widget.Ds.Card`; biến thể chạm được, chọn được, theo tông thêm khi màn hình dùng đến | Kế hoạch D05-L chỉ yêu cầu hình thức nền |
| 12 | Tiền tố id `ll_`, `fl_`, `pi_` cho `LinearLayout`, `FrameLayout`, `CircularProgressIndicator` | FC 3.3 chỉ liệt kê các tiền tố `btn_`, `tv_`, `et_`, `til_`, `rv_`, `img_`, `chip_`, `srl_`; cần bổ sung khi nhóm duyệt |
| 13 | `TokenThietKeTest` thực hiện cục bộ phép kiểm TC-01 (không mã màu hay kích thước thô ngoài tệp token) bằng đọc tệp trong `src/main` | FC 10.3 mô tả bước grep trên CI; CI Android chưa tồn tại nên kiểm bằng test để chạy được ở mọi máy |
| 14 | Điều chỉnh sau review PR #31: đặt `colorPrimaryVariant`, `colorSecondaryVariant`, `android:statusBarColor` và `windowLightStatusBar` trong theme; thêm `android:minWidth` cho `Widget.Ds.Link`; đặt `setAccessibilityLiveRegion` trước khi đổi hiển thị trong `BannerView`; coi chuỗi rỗng là giá trị thiếu trong `ThongTinTrangThai.maLa`; bọc `Collections.unmodifiableSet` trong `NhanTrangThai.maDaBiet` | Ngăn rò rỉ màu mặc định tím trên API 26–34, bảo đảm vùng chạm 48×48 dp (TC-06), TalkBack đọc banner ngay lần đầu (kiểm tra D29-L), chuẩn hóa giá trị thiếu (DS 9.7) và bảo vệ bảng ánh xạ |

Biểu tượng (`ic_check_circle`, `ic_info`, `ic_warning`, `ic_error`, `ic_inbox`, `ic_cloud_off`) lấy từ Material Icons kiểu Outlined (Apache License 2.0); Design-System ghi Material Symbols Outlined độ đậm 400. Hình hai bộ gần như trùng nhau nhưng chưa được so bằng mắt: **chưa chạy** (mở từng tệp trong Android Studio để xem trước).

Phạm vi kiểm chứng của D05-L: test trong `src/test` chạy trên JVM và kiểm token, bảng nhãn, định dạng và quy tắc chọn nội dung lỗi. **Không** chứng minh giao diện thật: bố cục, màu, bo góc, chiều cao 48 dp, hành vi `LoadingView` sau 8 giây, giảm chuyển động, chữ cỡ 1,3 lần, TalkBack. Các kiểm tra này cần thiết bị hoặc emulator (FC 9.4, TC-02, TC-05, TC-06): **chưa chạy**, thuộc D19-L (rà giao diện Android: TC-01 đến 06, 10, 11, 14, 15) và D29-L (rà tiếp cận, bằng chứng thiết bị).

Chưa có trong D05-L (thuộc ngày sau): `BottomNav`, `TopBar`, hộp thoại xác nhận, `MainActivity`, điều hướng (D06-L); ô tìm kiếm, ô chọn, nút phân đoạn, chip lọc, dòng danh sách (D08-L); khung ảnh (D09-L); chữ "Đang xử lý" và trạng thái đang xử lý của nút (thêm khi màn hình đầu tiên cần, dự kiến SCR-CM-01 ở D06-L); cấu hình lint và spotless cho Android (D19-L chạy chúng); `ic_search_off` (D08-L); Navigation và Glide chưa được khóa phiên bản.

Điểm cần người dùng xác nhận (chưa có ngày nào sở hữu): ghi chú nguồn của D05-L trích FC 7.4 và bước 4 nói "lỗi từng vùng", nhưng không bước nào của D05-L yêu cầu `NhomLoi` và `ApiError.nhom()` (FC 7.4, kèm kiểm thử 32 mã ở FC 9.3) hay `LoiTruong` (lỗi theo trường, FC 9.3); mục 8 đã ghi `NhomLoi` không nằm trong task nào. D05-L không làm các phần này vì không cần chúng để đạt kết quả của ngày; "lỗi từng vùng" được hiểu là lỗi theo vùng tải dữ liệu, mỗi vùng một `ErrorView` (ĐX-UI-04). Nếu ý định là giao `NhomLoi` hoặc `LoiTruong` cho D05-L hay ngày khác thì cần ghi vào kế hoạch.

## 11. Quyết định D06-L

Nguồn: FA 3.3 đến 3.5, 3.11, 5.1, 5.3 đến 5.5, 5.8; FC 3.3, 6.2 đến 6.5, 6.8, 9.1, Phụ lục A; DS CMP-01, CMP-24 đến CMP-28, 9.2, 9.4, 9.8; UI-Screens 3.5, 4.1, 4.4, 4.6; User-Flows 3.1; Wireframes SCR-CM-01, SCR-CM-03; `BANG_THEO_DOI_40_NGAY.md` D06-L. Mọi quyết định dưới đây là đề xuất của Architect, chờ nhóm xác nhận.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Khóa `androidx.navigation:navigation-fragment` và plugin Safe Args `androidx.navigation.safeargs` cùng phiên bản `2.9.8` (khóa `navigation`); không thêm `navigation-ui` | FC 1.4: khóa khi task đầu tiên dùng và phải được nhóm duyệt. 2.9.8 là bản ổn định cuối của dòng 2.9 (22/04/2026); Safe Args từ 2.9.6 tương thích mọi AGP từ 8.4.2. Không chọn 2.10.2 (23/09/2026, mới nhất) vì chưa kiểm chứng yêu cầu compileSdk của các thư viện AndroidX đi kèm: `androidx.core` 1.19.0 trở lên yêu cầu compileSdk 37 trong khi dự án dùng compileSdk 36. Chuyển tab không dùng `NavigationUI` (quyết định 5) nên không cần `navigation-ui` |
| 2 | Khóa `com.squareup.retrofit2:converter-gson` `3.0.0`, dùng chung khóa `retrofit` | Bộ sinh chỉ sinh `JSON.java` (D02-L), không sinh bộ chuyển đổi Retrofit; cần một `Converter.Factory` cho Gson để Retrofit đọc ghi thân JSON bằng `JSON.getGson()` (FA 5.5: bộ chuyển đổi do bộ sinh cấu hình, bỏ qua trường lạ). Cùng phiên bản Retrofit 3.0.0 đã khóa |
| 3 | `BuildConfig.API_BASE_URL` theo buildType: debug `http://10.0.2.2:5283/`, release `https://chua-cau-hinh.invalid/` | FA 5.5, 5.8; FC 10.2. 5283 là cổng http trong `launchSettings.json` của backend, 10.0.2.2 là địa chỉ máy tính nhìn từ emulator (thiết bị thật không dùng được). Máy chủ production chưa có (triển khai lần đầu ở D12-K): `.invalid` do RFC 2606 dành riêng nên bản release không thể gọi nhầm máy chủ nào. **OPEN**: nhóm điền địa chỉ production khi có |
| 4 | Chỉ bản debug được gọi http, và chỉ tới `10.0.2.2` (`src/debug/AndroidManifest.xml` và `network_security_config_debug.xml`); `main` giữ `usesCleartextTraffic=false` | FC 6.8, FA 5.5; thực hiện ghi chú D04-L trong manifest. Bản release không có cấu hình mạng riêng |
| 5 | Chuyển tab bằng `NavOptions` (một bản duy nhất, lưu và khôi phục trạng thái, `popUpTo` `trangChuFragment` có `saveState`), không dùng `NavigationUI.setupWithNavController`; chạm lại tab đang chọn thì về màn hình gốc của tab | FA 5.3 ghi "NavigationUI với lưu trạng thái", hành vi chuẩn là Back ở tab phụ đưa về tab chính (Trang chủ) trước rồi mới thoát. Trang chủ luôn ở đáy ngăn xếp sau khi khởi động hoặc đăng nhập nên `popUpTo` `trangChuFragment` giúp phím Back ở các tab phụ quay về Trang chủ trước khi thoát ứng dụng. Chuyển tab gọi `navigate` bằng mã mục menu (trùng mã điểm đến), là ngoại lệ có chủ đích của FC 6.2 "không `navigate(R.id.…)` với id thô" vì tab không có `Directions` |
| 6 | Phiên kết thúc: `MainActivity` quan sát `TrangThaiPhien`; khi `KHONG_CO_PHIEN` và điểm đến hiện tại không phải `KhoiDongFragment` hay `DangNhapSinhVienFragment` thì dùng action toàn cục `action_global_to_dangNhapSinhVienFragment` (`popUpTo` graph gốc, `inclusive`) rồi `clearBackStack` cho cả bốn tab | FA 5.3 quy tắc 5, FA 3.5 (xóa dữ liệu phiên trước); trạng thái các tab đã lưu nằm trong `NavController` nên phải xóa riêng. Ở hai màn hình chung không làm gì vì `KhoiDongFragment` tự điều hướng và đang ở đăng nhập thì không cần |
| 7 | Tiến trình bị hệ điều hành hủy rồi dựng lại (`savedInstanceState` khác `null` và trạng thái còn `CHUA_KHOI_PHUC`): `MainActivity` gọi `SessionManager.restore()` | Ngăn xếp điều hướng được khôi phục nhưng `SessionManager` mới còn trống; nếu không còn phiên thì quyết định 6 đưa người dùng về đăng nhập |
| 8 | `MainActivity` xử lý giao diện tràn viền: `WindowCompat.setDecorFitsSystemWindows(false)` và đặt padding khối gốc theo `systemBars`, `displayCutout`, `ime` | Hệ quả `targetSdk` 36 đã ghi ở mục 1; nếu không, thanh tiêu đề nằm dưới thanh trạng thái |
| 9 | `XacThucRepository` không trả token ra ngoài tầng dữ liệu (`ApiCallback<Void>`); đăng nhập và làm mới ghi token qua `SessionManager`; làm mới lỗi (mọi loại) gọi `ketThucPhien(ApiError)`; đăng xuất xóa phiên cục bộ **trước** khi gửi và báo kết quả máy chủ qua callback | FC 6.5 (token chỉ qua `SessionManager`), FA 5.4 (mọi lỗi làm mới kết thúc phiên kèm `ApiError`), UI-Screens 4.6 và User-Flows 3.1 (xóa phiên cục bộ kể cả khi đăng xuất lỗi; chưa biết máy chủ đã thu hồi thì không tự gửi lại) |
| 10 | `HanAccessToken.conHan`: so `exp` (giây) với thời điểm hiện tại, không có dung sai; token không đọc được hoặc thiếu `exp` coi là hết hạn | FA 5.4: chỉ để tránh một lần gọi chắc chắn bị 401; máy chủ vẫn kiểm lại. Hết hạn mà thực ra còn hạn thì chỉ tốn một lần làm mới; còn hạn mà thực ra hết thì `TokenAuthenticator` làm mới khi gặp 401 |
| 11 | Bảng chọn nội dung lỗi của SCR-CM-01 (`TrinhBayLoiDangNhap`): `DANG_NHAP_SAI` đặt dưới ô mật khẩu; `CHUA_XAC_THUC` là thông báo `info` phiên hết hạn; 429 là `warning` chờ rồi thử lại; mạng và quá thời gian là `danger` lỗi kết nối; còn lại là lỗi hệ thống kèm `traceId`; yêu cầu bị hủy không hiển thị gì. Dùng chung cho lỗi của lần đăng nhập và lý do kết thúc phiên | UI-Screens 4.4, DS 9.4, FA 3.3 quy tắc 1 và 4, FA 3.4. `TAI_KHOAN_BI_KHOA` không có xử lý riêng ở D06-L vì hợp đồng của `authDangNhapSinhVien` và `authLamMoi` không có 403 |
| 12 | Hai câu do Architect viết vì tài liệu chỉ nêu ý: `qua_nhieu_yeu_cau` ("Bạn thao tác quá nhiều lần, vui lòng chờ một lúc rồi thử lại") và `loi_ket_noi_may_chu` ("Không kết nối được máy chủ. Kiểm tra kết nối rồi thử lại.") | DS 9.4 và UI-Screens 4.4 chỉ nêu "chờ rồi thử lại" và "lỗi mạng"; DS 9.8 quy định xưng "Bạn", câu đơn không dấu chấm cuối. Các chữ còn lại lấy nguyên văn tài liệu. Chờ nhóm duyệt chữ |
| 13 | SCR-CM-01 và SCR-CM-03 không có thanh tiêu đề; SCR-CM-03 không có dòng chữ "Đang kiểm tra phiên" | DS CMP-28 ("mọi màn hình sinh viên trừ SCR-CM-01 và SCR-CM-03"), UI-Screens 4.1, 4.6 chỉ quy định chỉ báo tải. Wireframe vẽ dòng tiêu đề và dòng chữ đó, mâu thuẫn với DS và UI-Screens; Design-System quyết định hình thức nên theo DS. **Cần nhóm xác nhận** |
| 14 | Nền chỉ báo mục đang chọn của `BottomNavigationView` rộng `ds_size_touch_min` và cao `ds_size_chip_height` (48 × 32 dp); bo tròn bằng `50%`; biểu tượng Tra cứu dùng chung một hình cho hai trạng thái | DS CMP-27 chỉ nêu màu `color.nav.indicator` và `radius.full`, không nêu kích thước; hai token sẵn có được dùng lại. Material Icons không có `search` dạng đặc riêng. Cần nhóm xác nhận hoặc bổ sung kích thước vào DS |
| 15 | Bốn Fragment khung tab rỗng (`TrangChuFragment`, `TraCuuThietBiFragment`, `ThongBaoFragment`, `HoSoMuonFragment`) cùng layout rỗng, tạo ở D06-L | Kế hoạch yêu cầu "các tuyến gốc hoạt động" và "bốn tab giữ ngăn xếp"; không có điểm đến thì không dựng được. Các ngày sau **sửa** chính các tệp này, không tạo mới: SCR-SV-01 và SCR-SV-14 (D07-L), SCR-SV-02 (D08-L), SCR-SV-13 theo ngày của nó |
| 16 | Tiền tố id `tb_` (thanh tiêu đề), `bnv_` (thanh điều hướng dưới), `fcv_` (vùng chứa Fragment), `v_` (đường kẻ), `lv_` (`LoadingView`) | FC 3.3 chưa có các tiền tố này; cần bổ sung khi nhóm duyệt |
| 17 | `NutDangXuLy.batDau/ketThuc` cho trạng thái "Đang xử lý" của nút (chữ đổi, vô hiệu, chỉ báo quay `IndeterminateDrawable`, giữ chiều rộng), dùng ở nút Đăng nhập và nút xác nhận của hộp thoại | DS CMP-01, CMP-26, 9.8; CHECKLIST mục 10 đã hẹn thêm khi SCR-CM-01 cần |
| 18 | `XacNhanDialogFragment` gửi kết quả bằng Fragment Result API và ở lại trạng thái đang xử lý tới khi bên gọi gọi `datDangXuLy(false)` hoặc `dismiss()`; hiển thị bằng `childFragmentManager` của màn hình; trạng thái đang xử lý giữ qua xoay màn hình; màn hình gọi lấy lại hộp sau xoay bằng `findFragmentByTag(TAG)` để gọi `dismiss()` hoặc `datDangXuLy(false)` | DS CMP-26, 9.2; hộp thuộc `childFragmentManager` nên bị hủy cùng màn hình khi phiên kết thúc. Hộp không phải điểm đến của nav graph nên nội dung hiển thị truyền bằng `Bundle` arguments của `DialogFragment` (ngoại lệ của FC 6.2 "không dùng `Bundle` thủ công"; Safe Args chỉ áp dụng cho điểm đến). Chưa có màn hình nào gọi hộp ở D06-L |
| 19 | Mã số sinh viên được cắt khoảng trắng trước khi kiểm tra và gửi (chuỗi chỉ gồm khoảng trắng bị coi là thiếu trường bắt buộc); lỗi 400 hiển thị theo từng trường dưới ô tương ứng (FA 3.11), không gộp vào DANG_NHAP_SAI; làm mới trả 400 hiện ở khối thông báo | Đã điều chỉnh theo code review. UI-Screens 4.4 yêu cầu bắt buộc; máy chủ trả 400 khi MSSV rỗng hoặc chỉ có khoảng trắng; phân tách rõ ràng lỗi sai thông tin đăng nhập và lỗi 400 dữ liệu không hợp lệ |
| 20 | Nhãn ứng dụng và tiêu đề SCR-CM-01 là "Hệ thống mượn trả thiết bị" | Wireframe SCR-CM-01 ghi "HỆ THỐNG MƯỢN TRẢ THIẾT BỊ"; DS 9.8 cấm chữ in hoa toàn bộ nên viết hoa chữ đầu câu |
| 21 | Test dùng `FakeCall` và `java.lang.reflect.Proxy` dựng `XacThucApi` giả theo tên thao tác; test `XacThucRepositoryTest` dùng Retrofit thật với MockWebServer | FC 9.1 cấm thêm thư viện giả lập; `Proxy` không phụ thuộc chữ ký đầy đủ của mã sinh |
| 22 | Màn hình đăng nhập không dùng `UiState<T>`: trạng thái gửi, lỗi đang hiển thị và các sự kiện một lần đi qua `LiveData` riêng của `DangNhapSinhVienViewModel` | FC 6.3 mô tả `UiState<T>` cho dữ liệu tải về; biểu mẫu đăng nhập không có dữ liệu tải. `KhoiDongViewModel` chỉ phát một `Event` điều hướng và chạy đúng một lần nên không cần cờ `canTaiLai` của FC 6.2 |

Phạm vi kiểm chứng của D06-L: test trong `src/test` chạy trên JVM và kiểm đường dẫn, thân yêu cầu, ghi token, lý do kết thúc phiên, quyết định khởi động, trạng thái gửi, bảng chọn lỗi, cấu trúc nav graph, menu, cấu hình mạng và hộp xác nhận. Đã kiểm chứng thực tế trên thiết bị giả lập (Emulator Pixel 4) kết nối backend thật: khởi động không nháy, xác thực lỗi/đúng, chuyển 4 tab và khôi phục phiên tự động.

Hình các biểu tượng mới (`ic_arrow_back`, `ic_home`, `ic_home_filled`, `ic_search`, `ic_notifications`, `ic_notifications_filled`, `ic_person`, `ic_person_filled`) lấy từ Material Icons (Apache License 2.0).

Chưa có trong D06-L (thuộc ngày sau): nút Đăng xuất và nội dung SCR-SV-14 (D07-L, dùng `XacThucRepository.authDangXuat` đã có); nội dung bốn tab; `NhomLoi` và `LoiTruong` (vẫn chưa có ngày nào sở hữu, xem mục 10); Glide chưa được khóa phiên bản; biểu tượng launcher; địa chỉ máy chủ production (D12-K).

## 12. Quyết định D07-L

Nguồn: UI-Screens 4.1, 5.1, 5.14; User-Flows UF-SV-08, UF-CM-03; Wireframes SCR-SV-01, SCR-SV-14, ĐX-WF-14; FA 5.1 đến 5.4, 5.6, 5.9; FC 3.3, 6.2, 6.3, 6.6, 6.7, 7.2; DS CMP-13, 14, 15, 24, 25; `BANG_THEO_DOI_40_NGAY.md` D07-L. Mọi quyết định dưới đây là đề xuất của Architect, chờ nhóm xác nhận.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Thêm tham số Safe Args thứ ba `coNutQuayLai` (boolean, mặc định false) cho `hoSoMuonFragment`; `MainActivity` hiện nút Quay lại khi `coNutQuayLai` hoặc `cheDoBiChan` là true | ĐX-WF-14 cần phân biệt mở từ Xem lý do với mở từ thanh điều hướng; ngăn xếp của hai đường vào giống nhau nên cần cờ. FA 5.3 quy tắc 1 cho phép "cờ chế độ" |
| 2 | Chạm tab Hồ sơ dùng `NavOptions` không `restoreState`; ba tab còn lại giữ nguyên | Bản đã lưu của `hoSoMuonFragment` có thể mang `coNutQuayLai=true`. Điều chỉnh quyết định 5 của mục 11 chỉ cho tab Hồ sơ |
| 3 | Khóa `swiperefreshlayout` 1.1.0 | FC 6.6, FC 1.4 |
| 4 | `HoSoMuonRepository.svToi` không đệm; `TaiHoSoViewModel` dùng chung cho SCR-SV-01 và SCR-SV-14 (cờ `canTaiLai`, bỏ phản hồi cũ, hủy truy vấn đọc ở `onCleared`) | FA 5.3 quy tắc 3, FA 5.6, FC 6.2, 6.3, ĐX-FC-22 |
| 5 | Tám lối vào hiển thị đủ; chỉ nối Tra cứu thiết bị và Hồ sơ mượn | Các đích còn lại chưa có trong nav graph |
| 6 | Liên kết "Xem biên bản" của SCR-SV-14 chưa thêm | Đích SCR-SV-11 chưa có; thêm cùng SCR-SV-11 |
| 7 | Lỗi tải ở SCR-SV-01 thay thẻ quyền mượn bằng `ErrorView`; lời chào chỉ hiện khi đã có `hoTen` | ĐX-UI-04 |
| 8 | Lớp công khai `TheTong` (CMP-15 biến thể Tông), `QuyenMuon` (mã quyền mượn), `FormatSoLuong` (`n/m`, DS 9.7); kiểu `Widget.Ds.Card.Interactive`; biểu tượng `ic_chevron_right` | `GiaoDienTong` không công khai; CMP-15; DS 9.7. Cần ghi `TheTong` vào Phụ lục A của FC khi nhóm duyệt |
| 9 | Tiền tố id `card_`, `kvl_`, `sb_`, `ev_`, `banner_` | FC 3.3 chưa có; cần bổ sung khi nhóm duyệt |
| 10 | Chữ do Architect viết: `trang_chu_quyen_muon_nhan`, `trang_chu_dang_muon`, `ho_so_bi_chan_dang_ky_cho`, `ho_so_bi_chan_chung`, `ho_so_huong_dan_cam_muon_dai_han`, các nhãn dòng thông tin. Hướng dẫn Tạm khóa viết đủ chữ "nhân viên", "quản trị viên" thay cho NV, QT | DS 9.8; UI-Screens 5.14 chỉ nêu ý |
| 11 | Số thiết bị hiển thị `n/m` ("1/3"), ngày lập biên bản hiển thị `dd/MM/yyyy HH:mm` | DS 9.7, ĐX-UI-12; Wireframes vẽ "1 / 3" và ngày không giờ |
| 12 | Cập nhật FA 5.3 thêm tham số `coNutQuayLai` | CLAUDE.md: sửa tài liệu trước khi sửa mã |

Lối vào đã có chữ nhưng **chưa nối** (nối ở ngày của màn hình đích; không làm ở D07-L):

| Lối vào | Đích | Ngày dự kiến theo `BANG_THEO_DOI_40_NGAY.md` |
|---|---|---|
| Đặt trước thiết bị | SCR-SV-04 (kèm kiểm quyền mượn bằng `svToi`, FA 5.3 quy tắc 3) | D10-L |
| Phiếu yêu cầu của tôi | SCR-SV-06 | D12-L |
| Đăng ký chờ của tôi | SCR-SV-08 | D13-L |
| Lịch sử mượn/trả | SCR-SV-09 | D14-L |
| Biên bản và phí phạt; liên kết "Xem biên bản" ở SCR-SV-14 | SCR-SV-11 | D15-L |
| Vi phạm | SCR-SV-12 | D15-L |

Phạm vi kiểm chứng của D07-L: test trong `src/test` chạy trên JVM và kiểm repository (đường dẫn, lỗi, không đệm), logic tải của `ViewModel`, đăng xuất, bảng chữ, cấu trúc layout và nav graph, quy tắc mã. **Không** chứng minh hình thức thật, bố cục ở 320/360/412 dp và cỡ chữ 1,3 lần, TalkBack, nút Quay lại, khôi phục tab, chế độ bị chặn: cần thiết bị hoặc emulator (FC 9.4, TC-05, TC-06). Chế độ bị chặn chỉ kiểm được khi có lối vào (D09-L, D10-L). Kiểm với backend thật (`/sv/toi`) thuộc gate tích hợp, giữ **OPEN**.

## 13. Quyết định D08-L

Nguồn: UI-Screens 5.2, 3.7, 3.9; User-Flows UF-SV-01; Wireframes SCR-SV-02, ĐX-WF-15; FA 3.10, 5.6; FC 3.3, 6.2, 6.3, 6.6, 7.1, 9; DS CMP-05, 06, 08, 16, 17, 9.5, 9.8; demo-ui-android; `BANG_THEO_DOI_40_NGAY.md` D08-L. Mọi quyết định dưới đây là đề xuất của Architect, chờ nhóm xác nhận.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Khóa `androidx.recyclerview:recyclerview` cùng phiên bản mà Material 1.14.0 đang kéo vào | FC 1.4: khóa khi task đầu tiên dùng; không đổi phiên bản đang chạy |
| 2 | Hằng số `HangSo.DO_TRE_GO_TIM_KIEM_MS` = 400, `KICH_THUOC_TRANG` = 20 (FC 7.1) và thêm `KICH_THUOC_TRANG_TOI_DA` = 100 | UI-Screens 3.7 (tối đa 100); dùng để tải trọn nguồn bộ lọc |
| 3 | Nguồn bộ lọc Loại và Phòng tải **trọn mọi trang** (kichThuoc 100) trong ViewModel; lỗi nguồn nào chỉ làm ô đó lỗi kèm Thử lại | OpenAPI: hai nguồn phân trang; UI-Screens 5.2 |
| 4 | Ô tìm kiếm không thành chip; nút Xóa bộ lọc hiện khi có ≥ 1 trong 4 bộ lọc (tên, loại, phòng, tình trạng) và xóa cả bốn | UI-Screens 5.2; DS 9.5 chỉ nói "có ít nhất một chip". **Cần nhóm xác nhận** |
| 5 | Đổi tìm kiếm/bộ lọc xóa dòng cũ và hiện đang tải; kéo làm mới giữ dòng cũ; lỗi trang đầu hiện `ErrorView`, không giữ dòng cũ | FA 5.1, 3.10: dòng cũ không khớp bộ lọc mới |
| 6 | Debounce ở ViewModel qua giao diện `BoHenGio` (`ui/tracuu`), phím tìm gửi ngay, đổi bộ lọc khác khi đang chờ thì chốt tên và chỉ gửi một yêu cầu | FA 5.6; kiểm thử JVM không cần Looper |
| 7 | Ô tìm và bộ lọc nằm trong view đầu của `RecyclerView` (view dựng sẵn bọc bằng ViewHolder) | Wireframes ĐX-WF-15; ô nhập không bị bind lại |
| 8 | `SelectView`, `ChonMotDialogFragment` (`common/widget`) cho CMP-06; hộp chọn trả kết quả theo mã bằng Fragment Result; `BoHenGio` ở `ui/tracuu`. Cần ghi vào FC Phụ lục A khi nhóm duyệt | DS CMP-06 "hộp thoại hoặc trang dưới"; FC 3.4 |
| 9 | Style: `Widget.Ds.SearchField`, `Select`, `SegmentedControl(.Button)`, `FilterChip`, `ListRow`, `ShapeAppearance.Ds.Full`; `ListRow` dùng `ds_radius_lg` | FC Phụ lục A; DS 4.4, demo |
| 10 | Phân đoạn: viền dày và dấu check của ô đang chọn đặt bằng Java | `MaterialButton` không có độ dày viền theo trạng thái |
| 11 | Dòng kết quả theo demo (tên loại · hãng, chevron, phòng · cơ sở, "Còn: n" hoặc nhãn Hết hàng); chevron chỉ là hình thức, dòng chưa bấm được vì SCR-SV-03 thuộc D09-L | Demo; tiền lệ D07-L |
| 12 | Chữ do Architect viết: `tra_cuu_tim_kiem_goi_y`, `tra_cuu_xoa_noi_dung`, `tra_cuu_chip_xoa` | DS 9.8 không nêu |
| 13 | Tiền tố id mới `sel_`, `tg_`, `cg_` | FC 3.3 chưa có; cần bổ sung khi nhóm duyệt |
| 14 | Biểu tượng `ic_expand_more`, `ic_search_off` chép từ demo; `ic_close`, `ic_check` là Material Icons Outlined (Apache License 2.0), **chưa so bằng mắt**: xem trước trong Android Studio |  |
| 15 | Ghi nhận, không sửa: `Widget.Ds.Card` dùng `ds_radius_md` trong khi DS 4.4 và demo dùng `radius.lg` cho thẻ | Báo nhóm quyết định |

Phạm vi kiểm chứng của D08-L: test trong `src/test` chạy trên JVM (293 test): `TraCuuRepository` bằng MockWebServer (đường dẫn và tên tham số), logic `TraCuuThietBiViewModel` (debounce 400 ms, hủy yêu cầu cũ và bỏ phản hồi muộn, tải thêm theo `tongSo`, lỗi tải thêm giữ dòng cũ, lỗi nguồn bộ lọc độc lập, xóa một/tất cả bộ lọc, kết quả rỗng, nguồn nhiều trang), cấu trúc layout, style và quy tắc mã. **Không** chứng minh hình thức thật, bố cục ở 320/360/412 dp, cỡ chữ 1,3 lần, vùng chạm 48 dp, TalkBack, cuộn cùng đầu danh sách, tiêu điểm ô tìm, hiển thị phân đoạn/chip/hộp chọn: cần thiết bị hoặc emulator (FC 9.4, TC-05, TC-06): **chưa chạy**. Kiểm với backend thật (`/sv/tra-cuu/thiet-bi`, `/sv/loai-thiet-bi`, `/sv/phong-thiet-bi`) thuộc gate tích hợp D05-V, D07-K: **OPEN**.

Chưa có trong D08-L (thuộc ngày sau): mở SCR-SV-03 khi chọn dòng (D09-L), Glide và ảnh (D09-L), Đặt trước (D10-L), tích hợp thật (D17-L), lint và spotless (D19-L).

## 14. Quyết định D09-L

Nguồn: UI-Screens 5.3, 3.2; User-Flows UF-SV-01, UF-SV-03; Wireframes SCR-SV-03, ĐX-WF-14; FA 5.3, 5.6, 5.7; FC 1.4, 6.2, 6.3; ĐX-FA-12; DS CMP-23, CMP-24, ĐX-DS-16, 9.8; demo-ui-android (SCR-SV-03); `BANG_THEO_DOI_40_NGAY.md` D09-L, D10-L, D13-L. Mọi quyết định dưới đây là đề xuất của Architect, chờ nhóm xác nhận.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Khóa Glide `5.0.7`, thêm `implementation(libs.glide)`; không thêm bộ xử lý chú thích | FC 1.4: khóa khi task đầu tiên dùng; ĐX-FA-15. Chưa kiểm chứng yêu cầu compileSdk của phụ thuộc đi kèm (kiểm bằng `:app:assembleDebug`); phương án lùi 4.16.0 |
| 2 | **Phạm vi:** D09-L chỉ làm cổng kiểm tra quyền mượn. Khi cổng cho phép chỉ phát sự kiện, chưa điều hướng SCR-SV-04 (D10-L), chưa gọi `POST /sv/dang-ky-cho`, chưa có DLG-SV-01 và SCR-SV-08 (D13-L). Hai nút chưa dẫn đi đâu với quyền Bình thường | Kế hoạch tách D10-L, D13-L; tiền lệ D07-L. **Cần nhóm xác nhận** vì UI-Screens 5.3 mô tả cả phần gửi đăng ký chờ |
| 3 | "Nhánh hàng vừa có lại" của D09-L được hiểu là tải lại chi tiết thấy `soLuongKhaDung` > 0 thì nút đổi sang Đặt trước theo giá trị máy chủ | Lỗi `CON_HANG_KHONG_DANG_KY_CHO` thuộc D13-L (kiểm thử "còn hàng không cho đăng ký") |
| 4 | Cổng chỉ dựa vào `trangThaiQuyenMuon`; mã khác `BINH_THUONG` (kể cả mã chưa biết) là bị chặn; mỗi lần bấm gọi `svToi` mới | ĐX-UF-03; UI-Screens 5.3 ghi chú; UF-SV-01 |
| 5 | Lỗi `svToi` hiển thị bằng khối thông báo DANGER ở đầu màn hình (kèm mã theo dõi khi có), không điều hướng, không tự thử lại | UI-Screens 3.2, ĐX-DS-16 (lỗi hệ thống dùng `danger`, không toast); tài liệu chưa nêu chữ: `chi_tiet_loi_quyen_muon_tieu_de` do Architect viết |
| 6 | 404 `KHONG_TIM_THAY` khi tải chi tiết: khối thông báo "Không tìm thấy" kèm nút "Quay lại danh sách"; SCR-SV-02 tự tải lại khi mở lại | UI-Screens 3.2 ("quay về danh sách và tải lại") không nêu thông báo đặt ở đâu khi màn hình đã đóng. Tông `warning` theo ĐX-DS-16 (dữ liệu đã đổi), UI-Screens 3.2 không nêu tông. **Cần nhóm xác nhận** |
| 7 | `AnhGalleryView` và `ImageViewerDialogFragment` đặt ở `common/widget`; màn hình, ViewModel, `ChiTietLoaiTrinhBay` đặt ở `ui/tracuu` | FC Phụ lục tên CMP-23; cùng thư mục với màn hình gọi tới |
| 8 | Có ảnh không tải được thì thay **cả dải** bằng một khối lỗi (biểu tượng `broken_image`, "Không tải được ảnh", "Tải lại"); "Tải lại" gọi `refresh()` của chi tiết; không tự thử lại | DS CMP-23; URL ảnh danh mục là công khai nên không hết hạn |
| 9 | Ảnh danh mục dùng bộ nhớ đệm mặc định của Glide (không `DiskCacheStrategy.NONE`) | FC 6.x (bảng Ảnh); ĐX-FA-15 chỉ áp dụng cho ảnh tình trạng |
| 10 | Ô ảnh và ô thay thế cỡ `ds_size_photo_thumb`; demo dùng ô thay thế rộng hơn nhưng Design-System không có token cho cỡ đó | DS CMP-23 ("Android: size.photo.thumb"). **Cần nhóm xác nhận** |
| 11 | Dòng phụ "hãng · phòng · cơ sở" theo demo (một dòng); Wireframes vẽ hai dòng | Demo là nguồn hình thức; **cần nhóm xác nhận** |
| 12 | `ChiTietLoaiThietBiViewModel.khoiTao(maLoai, maPhong)` nhận đối tượng xem; chỉ lần đầu có tác dụng | `AppViewModelFactory` tạo ViewModel không tham số; không đổi `AppContainer` |
| 13 | Biểu tượng `ic_image` chép từ demo; `ic_broken_image` là Material Icons (Apache License 2.0), **chưa so bằng mắt**; nền `ds_anh_o_nen` (surface.muted, radius.md) | Demo; tiền lệ mục 13 dòng 14 |
| 14 | Sửa có chủ đích `NavGraphD06Test` (7 điểm đến, bỏ qua hành động mở chồng của tra cứu và chi tiết, nhãn của chi tiết) và `NavGraphD07Test` (7 điểm đến, đổi tên test) | D06-L đã ghi "màn hình mở chồng thêm ở các ngày sau" |
| 15 | Kiểm tra "đang đứng đúng điểm đến" trước `navigate` ở hai nơi mới | Tránh văng khi bấm hai lần liên tiếp |
| 16 | Chữ do Architect viết, tài liệu chưa nêu: `chi_tiet_ghep_ba`, `chi_tiet_ve_danh_sach`, `chi_tiet_loi_quyen_muon_tieu_de`, `anh_thay_the_mo_ta` | DS 9.8 không nêu |

Phạm vi kiểm chứng của D09-L: test trong `src/test` chạy trên JVM: `TraCuuRepository.svTraCuuThietBiChiTiet` bằng MockWebServer (đường dẫn, tên tham số, giải mã còn hàng và hết hàng, lỗi 404), logic `ChiTietLoaiThietBiViewModel` (tải, tải lại, nhánh hàng vừa có lại, 404, phản hồi muộn bị bỏ, cổng kiểm tra quyền mượn với quyền Bình thường, tạm khóa, cấm mượn dài hạn, mã chưa biết, lỗi mạng và 500, chống bấm trùng, mỗi lần chọn gọi `svToi` mới, không bao giờ gọi `svDangKyCho`, hủy khi bị hủy), `ChiTietLoaiTrinhBay`, cấu trúc layout, nav graph và quy tắc mã. **Không** chứng minh hình thức thật, bố cục ở 320/360/412 dp và cỡ chữ 1,3 lần, ảnh thật tải bằng Glide, cuộn ngang của dải ảnh, khối lỗi ảnh, nút Back và chạm ngoài đóng ảnh lớn, tên truy cập (TalkBack), vùng chạm 48 dp, nút Quay lại ở SCR-SV-14 bị chặn, điều hướng thật: cần thiết bị hoặc emulator (FC 9.4).

Chưa có trong D09-L (thuộc ngày sau): SCR-SV-04 và Đặt trước (D10-L), gọi `POST /sv/dang-ky-cho`, DLG-SV-01, SCR-SV-08, lỗi `CON_HANG_KHONG_DANG_KY_CHO` (D13-L), ảnh tình trạng (ngày có SCR-SV-10), tích hợp thật (D17-L), lint và spotless (D19-L).

## 15. Quyết định D10-L

Nguồn: UI-Screens 5.4, 3.2; User-Flows UF-SV-02; Wireframes SCR-SV-04; FA 5.3, 5.6, 5.9; FC 3.3, 6.2, 6.3, 6.6; DS CMP-10, CMP-16, CMP-06; `BANG_THEO_DOI_40_NGAY.md` D10-L, D11-L, D12-L, D13-L. Mọi quyết định dưới đây do Architect đề xuất và đã được người dùng ủy quyền chọn ngày 27/11/2026 (nhánh tích hợp `develop`, cộng phương án xử lý lỗi Safe Args `T1` đã được người dùng cho phép sửa ngày 27/11/2026); nhóm có thể xem lại ở D11-L.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | **Phạm vi:** D10-L làm SCR-SV-04, `QuantityStepperView` (CMP-10), `SoanPhieuViewModel` phạm vi nav graph con `soanPhieuGraph`, cổng quyền mượn cho lối vào SCR-SV-01 và SCR-SV-03. Không có SCR-SV-05, không gửi `POST /sv/phieu-yeu-cau-muon` | Kế hoạch tách D10-L, D11-L; tiền lệ D07-L, D09-L |
| 2 | Nút **Xem lại** bật đúng điều kiện (phòng, ít nhất một loại số lượng từ 1, thời gian số nguyên từ 1) nhưng chưa có đích; SCR-SV-05 nối ở D11-L. Vòng đi–về SV-04 ↔ SV-05 chưa kiểm được ở D10-L | Wireframes SCR-SV-04; D11-L bước 1. Phương án ẩn nút tới D11-L đã cân nhắc và loại vì buộc D11-L sửa lại bố cục và test |
| 3 | Cổng quyền mượn đặt ở nơi bấm (SCR-SV-01, SCR-SV-03, liên kết Đăng ký chờ ở SCR-SV-04) bằng lớp dùng chung `CongQuyenMuon` (`ui/phieuyeucau`); SCR-SV-04 không tự kiểm khi mở. `ChiTietLoaiThietBiViewModel` (D09-L) giữ bản cổng riêng, chưa gộp | UI-Screens 5.4 ("màn hình này không mở mà chuyển tới SCR-SV-14"); FA 5.3 quy tắc 3; không refactor ngoài phạm vi. SCR-SV-06/07 nối ở D12-L bằng cùng cách |
| 4 | `SoanPhieuViewModel` lấy bằng `NavController.getViewModelStoreOwner(R.id.soanPhieuGraph)`; hành động từ SCR-SV-01 và SCR-SV-03 trỏ tới `soanPhieuGraph` (`action_*_to_soanPhieuGraph`) và khai báo hai tham số tùy chọn `maPhong`, `maLoai` trên cả `soanPhieuGraph` lẫn `soanPhieuYeuCauFragment` (áp dụng phương án `T1`) | FA 5.3 quy tắc 2, FC 3.3, FC 6.3; trỏ thẳng vào `soanPhieuYeuCauFragment` khiến Safe Args 2.9.8 sinh `ActionOnlyNavDirections` không có `.setMaPhong`/`.setMaLoai` |
| 5 | Số lượng của một loại kẹp trong [0, `soLuongKhaDung` của dòng đang hiển thị]; 0 là không đưa loại vào phiếu; loại hết hàng không chọn được. Client không kiểm giới hạn số thiết bị của nhóm hay thời gian tối đa | UI-Screens 5.4 "Ghi chú"; CLAUDE.md "Client không tự tính" |
| 6 | Mở lại màn hình (quay lại từ ngăn xếp) tải lại phòng và các trang loại đã có; lựa chọn vượt số mới về mức tối đa còn lại, loại hết hàng bị bỏ khỏi phiếu | UI-Screens 5.4 "Trạng thái đặc thù"; FA 5.6 "Tải khi mở" |
| 7 | `maLoai` không kèm `maPhong` bị bỏ qua; loại chọn sẵn (số lượng 1) chỉ áp dụng khi dòng của loại nằm trong các trang đã tải và còn hàng, chờ tới hết trang | FA 5.3 ghi cả hai tùy chọn, không nêu trường hợp lẻ |
| 8 | Ô thời gian: chỉ chữ số ASCII, tối đa 9 chữ số (chống tràn `int`), giá trị từ 1; lỗi theo trường bằng `TextInputLayout.setError` ngay khi nhập sai | UI-Screens 5.4; FA 5.9; FC 6.6. 9 chữ số không phải giới hạn nghiệp vụ |
| 9 | Dùng lại `SelectView`, `ChonMotDialogFragment` (không có mục "Tất cả"), `XacNhanDialogFragment` (kiểu hủy bỏ) cho đổi phòng, `BannerView`, `ErrorView`, `EmptyView`, `LoadingView`; không thêm thư viện, không đổi `libs.versions.toml` | FC 3.4; FC 1.4 |
| 10 | Danh sách dùng một `RecyclerView` với đầu và cuối là view dựng sẵn (ô thời gian nằm cuối danh sách đúng Wireframes), tải thêm bằng `OnScrollListener` | FA 5.6, Wireframes SCR-SV-04, tiền lệ SCR-SV-02 |
| 11 | Chữ do Architect viết (tài liệu chỉ nêu ý): `soan_phieu_ghi_chu_phong`, `soan_phieu_chua_chon_phong`, `soan_phieu_chon_phong_tieu_de`, `soan_phieu_don_vi_gio`, `soan_phieu_thoi_gian_loi`, `soan_phieu_phong_rong`, `soan_phieu_doi_phong_tieu_de/tom_tat/he_qua/nhan`, `so_luong_giam`, `so_luong_tang` | DS 9.8 không nêu |
| 12 | Tiền tố id mới `qs_` (QuantityStepper); nút giảm/tăng vô hiệu dùng độ trong suốt `0,38`; biểu tượng `ic_add`, `ic_remove` là Material Icons (Apache License 2.0), **chưa so bằng mắt** | FC 3.3 chưa có; DS chưa nêu giá trị vô hiệu |
| 13 | Sửa có chủ đích `NavGraphD06Test` (8 điểm đến, nhãn của `soanPhieuYeuCauFragment`, bỏ qua hành động của nó), `NavGraphD07Test` (8 điểm đến, thêm hành động mở `soanPhieuGraph` của Trang chủ), `NavGraphD09Test` (thêm hành động mở `soanPhieuGraph` của chi tiết loại) | D09-L đã làm tương tự |
| 14 | Ghi nhận, không sửa: `app/openapi/openapi.yaml` lệch `backend/docs/04-api/openapi.yaml` ở ba phản hồi `404` của nhóm Quầy (`quayLapPhieuMuon`, `quayKiemTraNguonGiao`, `quayKiemTraThietBiGiao`); không ảnh hưởng nhóm Xác thực/Sinh viên | CHECKLIST mục 2 yêu cầu trùng byte; báo nhóm quyết định ngày đồng bộ |

Phạm vi kiểm chứng của D10-L: test trong `src/test` chạy trên JVM: `SoanPhieuViewModel` (tải phòng và loại, chọn sẵn theo Safe Args, kẹp số lượng, đổi phòng có xác nhận, xóa lựa chọn, điều kiện bật Xem lại, `NoiDungPhieu` đúng `maPhong`/`thoiGianMuonDuKienGio`/`dsLoaiVaSoLuong`, mở lại kẹp theo số khả dụng mới, tải thêm theo `tongSo`, lỗi tải thêm giữ dòng cũ, cờ `canTaiLai`, hủy khi `onCleared`), `CongQuyenMuon` (mỗi lần gọi `svToi` mới, quyền khác Bình thường kể cả mã lạ bị chặn, chống bấm trùng, lỗi mạng), `TrangChuViewModel` (cổng của Đặt trước), cấu trúc layout, nav graph con, chữ nguyên văn, quy tắc mã. **Không** chứng minh hình thức thật, bố cục ở 320/360/412 dp và cỡ chữ 1,3 lần, vùng chạm 48 dp, TalkBack, hộp xác nhận đổi phòng, tải thêm khi cuộn, bàn phím số và lỗi ô thời gian, vòng đi–về với SCR-SV-05: cần thiết bị hoặc emulator (FC 9.4, TC-05, TC-06): **chưa chạy**. Kiểm với backend thật (`/sv/phong-thiet-bi`, `/sv/tra-cuu/thiet-bi`, `/sv/toi`) thuộc gate tích hợp D17-L: **OPEN**.

Chưa có trong D10-L (thuộc ngày sau): SCR-SV-05 và gửi phiếu (D11-L), `LoiTruong`/`NhomLoi` (chưa có ngày nào sở hữu, xem mục 10), SCR-SV-06/07 và lối vào "Tạo phiếu mới" (D12-L), gửi đăng ký chờ và DLG-SV-01 (D13-L), tích hợp thật (D17-L), lint và spotless (D19-L).

## 16. Quyết định D12-L

Nguồn: UI-Screens 5.5 đến 5.7, 3.2, 3.4; User-Flows UF-SV-02, UF-SV-05, ĐX-UF-04, ĐX-UF-06; Wireframes SCR-SV-06, SCR-SV-07; FA 3.8, 5.3, 5.6; FC 6.2, 6.3, 7.1, 7.5, ĐX-FC-20; DS CMP-13, 14, 21, 24; ĐX-FA-18; demo-ui-android; `BANG_THEO_DOI_40_NGAY.md` D12-L, D13-L, D14-L. Mọi quyết định dưới đây là đề xuất của Architect, chờ nhóm xác nhận.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Phạm vi: SCR-SV-06, SCR-SV-07, CMP-21 `CountdownView`, nối SCR-SV-05 sang hai màn này, nối lối vào Trang chủ. Không SCR-SV-08, 09, không đăng ký chờ | Kế hoạch tách D13-L, D14-L; tiền lệ D07-L |
| 2 | Tham số mới `chuaXacDinhKetQua` (boolean, mặc định false) cho SCR-SV-06; đã cập nhật FA 5.3 | UI-Screens 5.5 yêu cầu báo lỗi rồi dẫn tới SCR-SV-06; FA 5.3 quy tắc 1 cho phép cờ chế độ |
| 3 | SCR-SV-05 → SCR-SV-07 (gửi thành công, cờ `cheDoVuaGui`) và → SCR-SV-06 (chưa xác định) dùng `popUpTo` `soanPhieuGraph` inclusive; `SoanPhieuViewModel` bị hủy nên khóa gửi hết; "Tạo phiếu mới" mở nhập trống | UI-Screens 5.5, 5.6; FA 5.3 quy tắc 2 |
| 4 | `SoanPhieuViewModel.DieuHuongGui` thêm `MO_CHI_TIET_VUA_GUI`; bỏ khối thông báo tạm "Đã gửi phiếu" ở SCR-SV-05. Hai chữ `gui_thanh_cong_*` còn trong `strings.xml` nhưng không còn dùng (xử lý ở D19-L nếu lint báo) | D11-L đã ghi "SCR-SV-07 nối ở D12-L" |
| 5 | Chuỗi tải lại khi đếm ngược về 0 nằm trong `ChiTietPhieuYeuCauViewModel` (nhận `BoHenGio` và `Clock`): lần 1 ngay, lần 2 đến 6 cách 10 giây sau khi lần trước có phản hồi; hủy khi rời màn hình (`onStop`), đổi trạng thái, lỗi, làm mới thủ công; hết 6 lần thì dừng tới khi làm mới thủ công hoặc mở lại màn hình (`load()` cho phép chuỗi mới). Rời rồi quay lại cùng một màn hình mà không hủy view (`onStop` rồi `onStart`) bắt đầu chuỗi mới tính từ lần 1, trừ khi đã dùng hết lượt. Hằng số `HangSo.SO_LAN_TAI_LAI_TOI_DA` = 6, `KHOANG_CACH_TAI_LAI_GIAY` = 10 | FA 5.6, FC 7.1, 7.5, ĐX-FA-18, ĐX-FC-20 |
| 6 | Nhịp đếm 1 giây của Fragment (`Handler`, `onStart` đến `onStop`); chỉ tính `hanGiuCho` trừ thời điểm hiện tại, không lưu số giây còn lại | FA 5.6, FC 7.5 |
| 7 | `CountdownView` theo DS CMP-21 (khối tông `warning`, `type.numeric-lg`, hạn tuyệt đối); demo đặt bộ đếm trong khối tông `success`. Biểu tượng `ic_schedule` Material Icons Outlined (Apache License 2.0), **chưa so bằng mắt** | DS CMP-21 là đặc tả thành phần; README demo: khác tài liệu thì theo tài liệu. **Cần nhóm xác nhận** |
| 8 | Chỉ hiển thị `tenPhong`, không có cơ sở | Schema `PhieuYeuCauMuon` không có trường cơ sở; demo và wireframe ghi "Cơ sở…" |
| 9 | Khối Lưu ý dùng `BannerView` (dấu đầu dòng), sáu ý theo UI-Screens 5.7; demo đánh số | `BannerView` chỉ có dấu đầu dòng |
| 10 | Mã phiếu ở đầu SCR-SV-07 dùng `TextAppearance.Ds.Code` | Chưa có token cỡ 20 dp chữ mã như demo |
| 11 | Hết hạn: có `thoiDiemDuyet` thì khối cảnh báo "Quá thời gian giữ chỗ" kèm "đã ghi 1 vi phạm"; không có thì khối thông tin "Chưa được duyệt trong ngày", không tính vi phạm | UI-Screens 5.7; UF-SV-05 |
| 12 | Liên kết "Xem lịch sử mượn/trả" (Đã nhận) hiển thị nhưng vô hiệu; D14-L nối tới SCR-SV-09 | SCR-SV-09 thuộc D14-L; tiền lệ D07-L |
| 13 | Nút Tạo phiếu mới ở SCR-SV-06 và SCR-SV-07 chạy `CongQuyenMuon` (mỗi lần `svToi` mới) | FA 5.3 quy tắc 3; mục 15 #3 |
| 14 | Chữ do Architect viết, chờ nhóm xác nhận: `phieu_yeu_cau_dong_loai`, `phieu_yeu_cau_thoi_gian_gui`, `phieu_yeu_cau_giu_cho_luc`, `phieu_yeu_cau_het_han_*`, `phieu_yeu_cau_da_nhan_noi_dung`, `phieu_yeu_cau_cho_duyet_noi_dung` | DS 9.8, UI-Screens 5.7 chỉ nêu ý |
| 15 | Sửa có chủ đích `NavGraphD06Test` (11 điểm đến, bỏ qua hành động mở chồng của SCR-SV-06/07, nhãn), `NavGraphD07Test` (11 điểm đến, thêm hành động của Trang chủ), `ManHinhXemLaiD11Test` (hành động mới của SCR-SV-05 có `popUpTo` graph) | Tiền lệ D09-L đến D11-L |

Phạm vi kiểm chứng của D12-L: test trong `src/test` chạy trên JVM: `PhieuYeuCauRepository` (tham số, 404, phản hồi không có thân, đường dẫn qua MockWebServer), `FormatDemNguoc`, `ChiTietPhieuTrinhBay`, `DanhSachPhieuYeuCauViewModel` (tải, phân trang, rỗng, lỗi, làm mới, cổng), `ChiTietPhieuYeuCauViewModel` với đồng hồ giả và bộ hẹn giờ giả (sáu lần tải lại cách 10 giây rồi dừng; dừng khi rời màn hình, khi đổi trạng thái, khi lỗi, khi làm mới thủ công), `SoanPhieuViewModel` (sự kiện mở chi tiết), cấu trúc layout, nav graph, chữ, quy tắc mã. **Không** chứng minh hình thức thật, bố cục ở 320/360/412 dp và cỡ chữ 1,3 lần, nhịp đếm trên máy, TalkBack, vùng chạm 48 dp, kéo làm mới, tải thêm khi cuộn, điều hướng thật (`popUpTo` hủy `ViewModel`, Back sau gửi), `onStop` hủy chuỗi: cần thiết bị hoặc emulator (FC 9.4): **chưa chạy**. Kiểm với backend thật (`/sv/phieu-yeu-cau-muon`) thuộc gate tích hợp D07-K, D17-L: **OPEN**.

Chưa có trong D12-L (thuộc ngày sau): SCR-SV-08, DLG-SV-01 và gửi đăng ký chờ (D13-L), SCR-SV-09, SCR-SV-10 và nối liên kết "Xem lịch sử mượn/trả" (D14-L), SCR-SV-11, SCR-SV-12 (D15-L), tích hợp thật (D17-L), lint và spotless (D19-L), rà tiếp cận (D29-L).


## 17. Quyết định D14-L

Nguồn: UI-Screens 5.9, 5.10, 3.2, 3.4, 3.6; User-Flows UF-SV-06, ĐX-UF-04; Wireframes SCR-SV-09, SCR-SV-10; FA 3.9, 5.2, 5.3, 5.6, 5.7; FC 6.2, 6.3, 6.6; DS CMP-13, 15, 16, 23, 24; ĐX-FA-15; demo-ui-android; `BANG_THEO_DOI_40_NGAY.md` D14-L; `backend/docs/05-delivery/D11-V-ban-giao-doc-phieu-muon.md`.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Phạm vi: SCR-SV-09, SCR-SV-10, `PhieuMuonRepository`, chế độ ảnh riêng tư của `AnhGalleryView`/`ImageViewerDialogFragment`, nối ba lối vào chờ SCR-SV-09 (Trang chủ, SCR-SV-07 Đã nhận, SCR-SV-08 Đã nhận). Không SCR-SV-11, 12, không nối "Xem vi phạm" | Kế hoạch D14-L; mục 12 và 16 giao việc nối cho D14-L |
| 2 | Gói `ui/lichsu`; không có hành động ghi, không Gia hạn; "Số lần gia hạn" chỉ là dòng thông tin | UI-Screens 5.10; kế hoạch D14-L "không hiện hành động Gia hạn" |
| 3 | Danh sách: mã phiếu (kiểu chữ mã), nhãn trạng thái, "Mượn", "Hẹn trả · n thiết bị"; Quá hạn nhấn mạnh bằng nhãn (đã `nhanDam`); thứ tự do máy chủ | UI-Screens 5.9; FA 3.10 |
| 4 | Thẻ thiết bị xếp dọc, lúc giao trước lúc trả; chưa trả ghi "Chưa trả" ở kết quả, lúc trả, trả thực tế; Mất ẩn dòng "Trả thực tế"; chỉ dựa vào `ketQuaKiemTra` do máy chủ trả | UI-Screens 5.10; UF-SV-06 bước 3 |
| 5 | Dải ảnh không có ảnh thì **ẩn dải** (không ô thay thế) vì ảnh tình trạng là tùy chọn. **Chờ nhóm xác nhận** | UI-Screens 3.6 không nêu |
| 6 | Biên bản: ẩn khi rỗng; Chưa nộp nhắc nộp trực tiếp cho nhân viên tại quầy; Đã nộp hiện thời điểm nộp; tên thiết bị của khoản tra theo `maThietBi` trong chính phiếu | UI-Screens 5.10; UF-SV-06 A1; BR-80 |
| 7 | Ảnh tình trạng: `DiskCacheStrategy.NONE` chỉ khi cờ riêng tư bật; ảnh danh mục (SCR-SV-03) giữ mặc định. Sửa có chủ đích test `FA57_WidgetAnh_...` của D09-L (trước đây cấm chuỗi `DiskCacheStrategy`) | FA 5.7; ĐX-FA-15 |
| 8 | `AnhGalleryView` thêm `datAnhRiengTu` và `datKhiAnhLoi`; `ImageViewerDialogFragment.tao` thêm bản 4 tham số, giữ bản 3 tham số | Giữ nguyên hành vi SCR-SV-03 |
| 9 | Tải lại vì ảnh hết hạn: tối đa một lần cho mỗi lần mở màn hình hoặc làm mới chủ động; lỗi lần hai dừng và hiện khối "Không tải được ảnh" | FA 3.9 "đúng một lần rồi dừng"; UF-SV-06 E2 |
| 10 | 403 `KHONG_DU_QUYEN`: khối "Bạn không có quyền thực hiện thao tác này" + "Quay lại danh sách"; 404: "Không tìm thấy" + "Quay lại danh sách"; cả hai về SCR-SV-09 bằng `popBackStack` rồi dự phòng `navigate` | UI-Screens 3.2, 5.10; UF-SV-06 E1 |
| 11 | URL ảnh ký không vào Safe Args, không lưu đĩa, ViewModel chỉ giữ trong bộ nhớ. URL còn nằm trong tham số của `ImageViewerDialogFragment` khi đang mở (có thể sống trong trạng thái hệ thống khi xoay màn hình hoặc bị hệ điều hành thu hồi tiến trình); ảnh hết hạn thì hiển thị biểu tượng ảnh lỗi | FA 5.7; **chưa xác minh trên thiết bị** |
| 12 | Chữ do Architect viết, chờ nhóm xác nhận: `pm_bien_ban_nhac_nop`, `pm_bien_ban_khoan`, `pm_bien_ban_khoan_tre`, `lich_su_*`, `pm_*` còn lại lấy từ Wireframes và demo | DS 9.8 |
| 13 | Ngày lập biên bản hiển thị `dd/MM/yyyy HH:mm` thay vì chỉ ngày như wireframe | Cùng quyết định 11 của mục 12 (D07-L): API trả thời điểm |
| 14 | Sửa có chủ đích `NavGraphD06Test` (14 điểm đến, bỏ qua hành động mở chồng của SCR-SV-09/10, nhãn), `NavGraphD07Test` (14 điểm đến, hành động Trang chủ), `ManHinhPhieuYeuCauD12Test` (hành động mới của SCR-SV-07), `ManHinhDangKyChoD13Test` (hành động mới và adapter nối Đã nhận) | Tiền lệ D09-L đến D13-L |

Phạm vi kiểm chứng của D14-L: test trong `src/test` chạy trên JVM: `PhieuMuonRepository` (tham số, 403/404, phản hồi không có thân, mã lạ, đường dẫn qua MockWebServer), `LichSuMuonTraViewModel` (tải, phân trang, rỗng, lỗi), `ChiTietPhieuMuonViewModel` (tải, 403/404, tải lại vì ảnh đúng một lần, bỏ phản hồi muộn), `ChiTietPhieuMuonTrinhBay` (chưa trả, trả một phần, Mất, mã lạ, biên bản, 403) và kiểm cấu trúc layout/nav graph/mã nguồn. **Chưa kiểm** (cần thiết bị hoặc môi trường thật): hình thức thật, bố cục 320/360/412 dp, cỡ chữ 1,3, TalkBack, vùng chạm 48 dp, tải ảnh thật bằng Glide và việc Glide không ghi đĩa, xem ảnh lớn, kéo làm mới, nút Back; tích hợp thật với backend D11-V (URL ảnh ký thật và `dsBienBan` thật chưa kiểm chứng ở phía backend, xem bàn giao D11-V mục 5).

Chưa có trong D14-L (thuộc ngày sau): SCR-SV-11 và SCR-SV-12, liên kết mã phiếu từ SCR-SV-11 sang SCR-SV-10 (D15-L); thông báo mở màn hình đích và hoàn thiện lối vào còn lại (D16-L); lint, spotless và rà giao diện (D19-L); rà tiếp cận (D29-L). Tích hợp thật của lịch sử phiếu mượn chưa có ngày riêng trong kế hoạch D15–D19 (D17-L chỉ gồm tra cứu, đặt trước, chờ): giữ gate OPEN.

## 18. Quyết định D15-L

Nguồn: UI-Screens 5.8, 5.11, 5.12, 5.14, 3.9; User-Flows UF-SV-06; Wireframes SCR-SV-11, SCR-SV-12, SCR-SV-14; FA 3.10, 5.2, 5.3, 5.6; FC 6.2, 6.3, 6.6; DS CMP-03, 16; demo-ui-android; `BANG_THEO_DOI_40_NGAY.md` D15-L.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Phạm vi: SCR-SV-11, SCR-SV-12, `ViPhamRepository`, nối Trang chủ (2 ô), SCR-SV-14 ("Xem biên bản"), SCR-SV-08 (dòng Hết hạn "Xem vi phạm"), SCR-SV-12 → SCR-SV-11, SCR-SV-11 → SCR-SV-10. Không nối thông báo → SCR-SV-11 | Kế hoạch D15-L; mục 12 #6 và mục 16 #12 giao việc nối cho D15-L; thông báo thuộc D16-L |
| 2 | Gói `ui/bienban` cho cả hai màn hình | FA 5.2 chỉ liệt kê `bienban/` |
| 3 | Dòng khoản hiển thị mã thiết bị (`maThietBi`), không có tên thiết bị; không gọi thêm API | `ChiTietBienBan` trong openapi không có tên thiết bị. Demo hiển thị tên. **Cần nhóm xác nhận** |
| 4 | "Mở rộng các khoản" là nút "Xem các khoản"/"Ẩn các khoản" từng thẻ, mặc định thu gọn; trạng thái mở rộng nằm trong ViewModel (sống qua xoay màn hình, giữ khi làm mới) | demo-ui-android; kế hoạch D15-L bước 1 |
| 5 | Mã biên bản và mã phiếu xếp hai dòng (mã biên bản + nhãn; "Phiếu mượn: <mã>") thay vì một dòng "BB · PM" như demo | Mỗi mã 16 ký tự, không vừa một dòng ở 360 dp; UI-Screens 3.9 chữ dài xuống dòng không cắt. **Chưa so bằng mắt trên thiết bị** |
| 6 | Ngày lập hiển thị `dd/MM/yyyy HH:mm` | Cùng mục 12 #11 và mục 17 #13 |
| 7 | SCR-SV-12: có `maBienBan` → liên kết mở SCR-SV-11 (danh sách, không lọc theo mã); không có → "Không có biên bản" (áp cho mọi loại) | UI-Screens 5.12; FA 5.3 SCR-SV-11 không tham số |
| 8 | "Tham chiếu: <mã>" từ `maYeuCau`/`maDangKy`, cả hai thì nối dấu phẩy, không có thì ẩn; "Học kỳ: <hocKy>" nguyên văn máy chủ | UI-Screens 5.12; Wireframes SCR-SV-12 |
| 9 | SCR-SV-14: một liên kết "Xem biên bản" ở cuối thẻ "Biên bản chưa nộp" | demo có đúng một liên kết; đích là danh sách chung |
| 10 | Chữ do Architect viết, chờ nhóm xác nhận: `bien_ban_rong`, `bien_ban_phieu_muon`, `bien_ban_lap`, `vi_pham_rong`, `vi_pham_khong_co_bien_ban`, `vi_pham_tham_chieu`. Lấy từ Wireframes/demo: `bien_ban_ds_tieu_de`, `bien_ban_xem_khoan`, `bien_ban_an_khoan`, `vi_pham_ds_tieu_de`, `vi_pham_hoc_ky`, `ho_so_xem_bien_ban` | DS 9.8 |
| 11 | Mọi số tiền, loại khoản, số ngày trễ do máy chủ trả; app chỉ định dạng. Không thanh toán trực tuyến, không nút nộp tiền; Chưa nộp chỉ nhắc nộp tại quầy (dùng lại `pm_bien_ban_nhac_nop`) | FA-07; BR-02, BR-65; UF-SV-06 A1 |
| 12 | Hai ViewModel và hai Adapter là bản sao có chủ đích của bộ SCR-SV-09, không tạo lớp cơ sở | Tiền lệ D12-L đến D14-L; YAGNI |
| 13 | Sửa có chủ đích `NavGraphD06Test` (16 điểm đến, bỏ qua hành động mở chồng của SCR-SV-11/12 và của hoSoMuonFragment, nhãn), `NavGraphD07Test` (16 điểm đến, hai hành động mới của Trang chủ), `ManHinhDangKyChoD13Test` (hành động mới và adapter nối Hết hạn), `ManHinhLichSuD14Test` (bỏ khẳng định "chưa nối" của Trang chủ và của SCR-SV-08), `AppViewModelFactoryTest` (tham số thứ 8) | Tiền lệ D09-L đến D14-L |
| 14 | Rủi ro ghi nhận, chưa xử lý: khi mở SCR-SV-10 từ SCR-SV-11 mà gặp 403/404, nút "Quay lại danh sách" (D14-L) `popBackStack` tới SCR-SV-09 không thành nên `navigate` sang SCR-SV-09 (đẩy thêm một màn hình) | `ChiTietPhieuMuonFragment.veDanhSach`; không sửa SCR-SV-10 ở D15-L |
| 15 | Quan sát chưa xử lý: `tlv_lien_ket` (item_dang_ky_cho.xml) và `tlv_lich_su` (fragment_chi_tiet_phieu_yeu_cau.xml) dùng `TextLinkView` không khai báo `Widget.Ds.Link`; layout D15-L có khai báo. **Chưa kiểm trên thiết bị** | DS CMP-03 |

Phạm vi kiểm chứng của D15-L: test trong `src/test` chạy trên JVM: `ViPhamRepository` (tham số, 403, phản hồi không có thân, mã lạ, đường dẫn qua MockWebServer), `BienBanPhiPhatViewModel` (tải, phân trang, rỗng, lỗi, mở rộng các khoản), `DanhSachViPhamViewModel` (tải, phân trang, rỗng, lỗi), `ViPhamTrinhBay` (Không đến nhận không có biên bản, mã tham chiếu), quy tắc trình bày biên bản Chưa nộp/Đã nộp/Đã hủy, kiểm cấu trúc layout/nav graph/chữ/quy tắc mã/bốn chỗ nối. **Chưa kiểm** (cần thiết bị hoặc môi trường thật): hình thức thật, bố cục 320/360/412 dp, cỡ chữ 1,3, TalkBack, vùng chạm 48 dp, mở rộng các khoản trên máy, kéo làm mới, tải thêm khi cuộn, điều hướng thật và nút Back; tích hợp thật với backend (`/sv/bien-ban-vi-pham`, `/sv/vi-pham`): gate **OPEN**.

Chưa có trong D15-L (thuộc ngày sau): SCR-SV-13 và điều hướng từ thông báo tới SCR-SV-11 (D16-L); lint, spotless và rà giao diện (D19-L); rà tiếp cận (D29-L).

## 19. Quyết định D16-L

Nguồn: UI-Screens 5.13, 3.9; User-Flows UF-SV-07, 3.8; Wireframes SCR-SV-13; FA 5.3 (quy tắc 4), 5.6, FA-10; FC 6.2, 6.3, 6.6; DS CMP-16, 9.5; demo-ui-android (SCR-SV-13); `BANG_THEO_DOI_40_NGAY.md` D16-L, D17-L.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Phạm vi: SCR-SV-13, `ThongBaoRepository` (`svDsThongBao`), `ThongBaoViewModel`, `ThongBaoAdapter`, `DichThongBao`, bốn action từ `thongBaoFragment`. Không điểm đến mới, không API mới, không tích hợp thật (D17-L) | Kế hoạch D16-L |
| 2 | Ánh xạ chỉ theo `loaiThongBao`: `NHAC_HAN_TRA`, `QUA_HAN` → SCR-SV-09; `THIET_BI_CHO_SAN_SANG` → SCR-SV-08; `DUYET_HOAC_TU_CHOI` → SCR-SV-06; `VI_PHAM_PHI_PHAT` → SCR-SV-11. `NHAC_NHO_NV`, `NHAC_BAO_TRI`, mã lạ, thiếu mã: không điều hướng. Không dùng `doiTuongLoai`, `doiTuongId` | UI-Screens 5.13; FA 5.3 quy tắc 4 |
| 3 | `QUA_HAN` chỉ mở SCR-SV-09; "tình trạng quyền mượn xem ở SCR-SV-14" hiểu là ghi chú. **Cần nhóm xác nhận** | UI-Screens 5.13 |
| 4 | Dòng có đích hiện `chevron_right` và bấm được; dòng không có đích không chevron, không bấm được. Demo không vẽ chevron; theo DS CMP-16 vì README demo ghi khác tài liệu thì theo tài liệu. **Cần nhóm xác nhận** | DS CMP-16 |
| 5 | Thời điểm gửi `dd/MM/yyyy HH:mm` (`FormatThoiGian.ngayGio`) | Wireframes SCR-SV-13, DS 9.7, tiền lệ mục 17 #13, mục 18 #6 |
| 6 | Điều hướng do Fragment thực hiện sau khi tra `DichThongBao`; `ViewModel` không biết đích | FA 5.3 quy tắc 4, FC 6.2 |
| 7 | `ThongBaoViewModel`, `ThongBaoAdapter` là bản sao có chủ đích của bộ SCR-SV-12, không tạo lớp cơ sở | Mục 18 #12, YAGNI |
| 8 | Chữ mới: `thong_bao_rong` ("Bạn chưa có thông báo nào", nguyên văn UI-Screens 5.13). Biểu tượng rỗng `ic_notifications` (có sẵn) | UI-Screens 5.13, demo |
| 9 | Chỉ đọc: không đánh dấu đã đọc, xóa, huy hiệu, push, quyền `POST_NOTIFICATIONS`; `ManHinhThongBaoD16Test` kiểm bằng đọc mã nguồn | User-Flows 3.8, FA-10 |
| 10 | Sửa có chủ đích `NavGraphD06Test` (bỏ qua tiền tố `action_thongBaoFragment_to_`), `AppViewModelFactoryTest` (tham số thứ 9, test mới) | Tiền lệ D09-L đến D15-L |
| 11 | Sửa Javadoc `TrangChuFragment` (cả tám lối vào đã nối từ D15-L) | Chỉ chú thích |

Hiện trạng "đủ 14 màn SV và DLG được điều hướng": `NoiDuManHinhSinhVienD16Test` đi theo action của `nav_graph.xml` từ bốn tab gốc và đến đủ 14 điểm đến; DLG-SV-01 mở từ SCR-SV-03 và SCR-SV-04.

Phạm vi kiểm chứng của D16-L: test trong `src/test` chạy trên JVM: `ThongBaoRepository` (tham số, 403, phản hồi không có thân, đường dẫn qua MockWebServer), `ThongBaoViewModel` (tải, rỗng, phân trang, lỗi tải thêm, làm mới, xoay/rời màn hình), `DichThongBao`, cấu trúc layout/nav graph/chữ/quy tắc mã, khả năng đến được của 14 màn. **Chưa kiểm** (cần thiết bị hoặc môi trường thật): hình thức thật, bố cục 320/360/412 dp, cỡ chữ 1,3, TalkBack, vùng chạm 48 dp, chevron và dòng không bấm được trên máy, kéo làm mới, tải thêm khi cuộn, điều hướng thật và nút Back từ thông báo; tích hợp thật với backend (`/sv/thong-bao`, D09-K): gate **OPEN**, chưa có biên bản bàn giao D09-K trong repo.

Chưa có trong D16-L (thuộc ngày sau): tích hợp thật (D17-L); lint, spotless và rà giao diện (D19-L); rà tiếp cận (D29-L).

## 20. Quyết định D17-L

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D17-L; UF-E2E-01, UF-E2E-02; UI-Screens 5.2–5.8; OpenAPI nhóm Sinh viên; `frontend/docs/03-delivery/D17-L-tich-hop-that-android.md`.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Phạm vi: chạy thật tra cứu, hồ sơ, đặt trước (SCR-SV-01..07), đăng ký chờ (SCR-SV-08, DLG-SV-01). Không thêm màn hình, API, thư viện. Không làm E2E hai giao diện trên RC30 | Kế hoạch D17-L; RC30 chốt ở D30-L |
| 2 | Không có sai lệch cần sửa mã Android | Toàn bộ C01–C14 và 10 lượt kiểm hợp đồng đều Đạt trên API thật |
| 3 | Không có sai lệch backend/hợp đồng cần báo chủ sở hữu | Phản hồi thật khớp OpenAPI và xử lý phía Android |

Phạm vi kiểm chứng của D17-L: 14/14 ca (C01–C14) Đạt, 10/10 kiểm hợp đồng Đạt trên API thật (`http://localhost:5283`, CSDL thử Supabase, `feature/uf-e2e-android-tich-hop-that` @ `3f6866c`), emulator Pixel 4 API 29. Tích hợp thật các màn SCR-SV-09..13 không thuộc D17-L; gate giữ OPEN. **Chưa kiểm:** E2E hai giao diện trên RC30 (D30-L); ca `SV_BI_KHOA_QUYEN_MUON` thật (thiếu tài khoản `TAM_KHOA`); hình thức, 320/360/412 dp, cỡ chữ 1,3, TalkBack, Android Keystore trên thiết bị (D18-L, D19-L, D29-L).

## 21. Quyết định D18-L

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D18-L; FA 5.4–5.6; FC 6.2, 6.3, 6.5, 9.3, 9.4; `frontend/docs/03-delivery/D18-L-kiem-thu-thiet-bi-android.md`.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Phạm vi: kiểm thử trên thiết bị/emulator Keystore, lưu phiên, sao lưu, vòng đời màn hình (tải lại, xoay, `Event`, ViewBinding) và phiên hết hạn (401, 429, mạng, đăng xuất lỗi mạng). Không thêm màn hình, API, thư viện hay instrumentation. Không làm lint/spotless/rà giao diện (D19-L), TalkBack (D29-L), E2E RC30 (D30-L). *(Trong quá trình chạy đã sửa 1 lỗi vòng đời ở `DangNhapSinhVienFragment` theo yêu cầu người dùng để đạt K11.)* | Kế hoạch D18-L; FC 10.3 |
| 2 | Kết quả ghi ở biên bản riêng `frontend/docs/03-delivery/D18-L-kiem-thu-thiet-bi-android.md` theo tiền lệ D17-L, không nhập vào tệp này | FC 9.4; D17-L |
| 3 | Dựng ca bằng tệp phiên thật của bản debug (`run-as`), gỡ cài đặt để làm mất khóa, sửa bản mã, chờ hạn 15 phút thật của backend, và bật giới hạn tần suất bằng cấu hình `RateLimitAuth` của backend; không đổi mã | FC 10.3; `PhatHanhAccessToken` (15 phút); `CauHinhBaoMat` |
| 4 | Kết quả: 33/34 hàng Đạt (K01–K11: 11/11 Đạt; B01–B02: 2/2 Đạt; V01–V04: 13/13 hàng Đạt; S01–S07: 7/7 Đạt); 1 hàng Chưa chạy: B03 (chuyển thiết bị và sao lưu đám mây thật — emulator không có tài khoản Google/đích chuyển thiết bị); phần API ≥ 31 của B02 Chưa chạy (không có AVD API ≥ 31) | Biên bản D18-L |
| 5 | Sai lệch cần xử lý: không có (K11 đã được khắc phục trong phiên tại `DangNhapSinhVienFragment.java` và kiểm thử lại đạt 100%) | Biên bản D18-L mục 7 |

Phạm vi kiểm chứng của D18-L: 33 hàng ca chạy trên Android SDK built for x86_64 (emulator AVD `Pixel_4`) API 29, bản debug `829052DA` (SHA256 ngắn của APK), backend cục bộ `http://localhost:5283`, CSDL thử Supabase, `docs/uf-cm-03-bien-ban-thiet-bi-android` @ `e9e1e4a`. Mốc JVM `tests=671 failures=0 errors=0 skipped=0` không chứng minh Keystore thật. **Chưa kiểm:** chuyển thiết bị và sao lưu đám mây thật (B03); phần API ≥ 31 của B02; tác dụng riêng của hai tệp quy tắc loại trừ khi `allowBackup="false"`; thiết bị thật; hình thức, 320/360/412 dp, cỡ chữ 1,3, TalkBack (D19-L, D29-L); E2E hai giao diện trên RC30 (D30-L).

## 22. Quyết định D19-L

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D19-L; Design-System mục 12 (TC-01–06, 10, 11, 14, 15); Frontend-Conventions 9.4, 10.3; `frontend/docs/03-delivery/D19-L-ra-soat-giao-dien-android.md`. *(Lưu ý: trên nhánh `develop` hiện mới có tới mục 20 của D17-L; giữ số mục 22 theo hướng dẫn D19-L.)*

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Phạm vi: rà giao diện Android (16 màn SV + `DLG-SV-01`), cấu hình Android Lint, Spotless (DG-1), sửa lỗi đã xác minh, ghi phần biên bản/phí phạt chờ D18-K/D19-K. Không làm TalkBack (D29-L), E2E RC30 (D30-L), hay gói web | Kế hoạch D19-L; ranh giới D29-L, D30-L |
| 2 | Tạo `app/lint.xml` đặt `HardcodedText`, `ContentDescription`, `LabelFor`, `SetTextI18n` ở mức `error` | ĐX-FC-08, FC 6.1 |
| 3 | Khóa `com.diffplug.spotless` `7.0.3` (`googleJavaFormat().aosp()`) trong `libs.versions.toml` và `app/build.gradle.kts`; chưa chạy `spotlessApply` vì `spotlessJavaCheck` báo 196 tệp lệch định dạng (chủ yếu wrap Javadoc tiếng Việt) | DG-1; tránh diff lớn hàng loạt ngoài phạm vi |
| 4 | Kết quả tổng theo TC trên `emulator-5554` (API 29): TC-01 Đạt, TC-02 Đạt (32/32 token + 9 cặp giao diện thực), TC-04 Đạt, TC-05 Đạt (sau sửa `SCR-SV-13`), TC-06 Đạt, TC-10 Đạt (500/mạng/rỗng thật SV-11) & Chưa kết luận (tải chậm >8s), TC-11 Đạt, TC-14 Đạt, TC-15 Đạt | Biên bản `D19-L-ra-soat-giao-dien-android.md` mục 3 |
| 5 | Lỗi đã sửa: `item_thong_bao.xml` (`ConstraintLayout` + `Flow` tránh bẻ dòng ngày giờ ở `320/1,3` và `360/1,3`), `dialog_xem_anh.xml` (`contentDescription` mặc định), `strings.xml` (xóa 2 chuỗi `gui_thanh_cong_*` dư), `ds_type.xml` (`lineHeight` thay `android:lineHeight` hết 10 lỗi `NewApi`) | Bước 8C, Bước 10; `testDebugUnitTest` 671/671 PASS, `lintDebug` 0 lỗi mã nguồn |
| 6 | Ghi nhận DG-3 chưa sửa: P-1 tiêu đề `Phiếu yêu cầu của…` rút gọn và mã phiếu `YC`/`PM` gãy dòng ở `320/1,3` | DS/UI-Screens không quy định tiêu đề nhiều dòng; đổi bố cục thẻ sẽ khác demo |

Phạm vi kiểm chứng của D19-L: đã đo trên `emulator-5554` (API 29), chạy `:app:testDebugUnitTest` (671/671 PASS), `:app:assembleDebug` (BUILD SUCCESSFUL), `:app:lintDebug` (0 lỗi mã nguồn, 1 lỗi `PropertyEscape` tại `local.properties` máy cục bộ), `:app:spotlessCheck` (196 tệp lệch định dạng chờ chốt `spotlessApply`). Phần biên bản/phí phạt tích hợp thật vẫn **OPEN** chờ API D18-K/D19-K.

## 23. Quyết định D26-L

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D26-L; UF-E2E-03; UI-Screens 5.10–5.14; NFR09; `frontend/docs/03-delivery/D26-L-tich-hop-that-android-bien-ban-vi-pham-mo-khoa.md`.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Phạm vi: tích hợp thật `SCR-SV-10`, `SCR-SV-11`, `SCR-SV-12`, `SCR-SV-14` với API thật (`http://localhost:5283`, `Scheduler__Bat=true`); kiểm mở khóa theo điều kiện và giữ khóa `TAM_KHOA` / `CAM_MUON_DAI_HAN`. Không làm D27-L, D28-L, D29-L, RC30 | Kế hoạch D26-L |
| 2 | Sửa lỗi loại (a) tại `SCR-SV-14`: đổi `@+id/ll_ly_do` trong `fragment_ho_so_muon.xml` thành `@+id/ll_ly_do_khong_duoc_muon`, cập nhật `HoSoMuonFragment.java`, thêm test hồi quy `UI514_Layout_KhongTrungIdVoiBannerView` trong `ManHinhHoSoMuonD07Test` | Tránh trùng id với `view_banner.xml` (`banner_bi_chan`) khiến `b.llLyDo` trỏ vào view ẩn |
| 3 | Không sửa Android đối với thông điệp khóa chung của `/sv/toi` và việc `ChiTietBienBan` chỉ trả `maThietBi` | Hành vi backend / hợp đồng đã xác định |

Phạm vi kiểm chứng của D26-L: 8/8 mốc trên ứng dụng (`X1`–`X8`) Đạt và 5/5 lượt kiểm hợp đồng thô Đạt trên API thật (`http://localhost:5283`, CSDL thử Supabase, `Pixel_4` API 29); thao tác nhân viên thực hiện qua API NV (phần thao tác qua giao diện web giữ **OPEN**). Trạng thái gate tích hợp thật của `SCR-SV-10`, `SCR-SV-11`, `SCR-SV-12`, `SCR-SV-14` chuyển từ OPEN sang **Đạt (qua API NV)**. Sau sửa lỗi (`09baa07`): `:app:testDebugUnitTest` 672/672 PASS, `:app:assembleDebug` BUILD SUCCESSFUL, đã kiểm chứng lại hiển thị `Lý do không được mượn` trên `Pixel_4`. **Chưa kiểm:** E2E hai giao diện trên RC30 (D30-L); thao tác thu phạt qua giao diện web; ảnh ký/mất mạng (D27-L); rà toàn app (D28-L); tiếp cận (D29-L).

## 24. Quyết định D28-L

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D28-L; UI-Screens 2.2, 3, 4, 5; Wireframes mục 5; FC 9, 11; `frontend/docs/03-delivery/D28-L-ra-soat-day-du-man-hinh-android.md`.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Phạm vi: rà đủ SCR-CM-01, SCR-CM-03, SCR-SV-01…14, DLG-SV-01 và khung điều hướng; ma trận coverage theo nhánh ở biên bản. Không làm TalkBack/320 dp (D29-L), RC30 (D30-L); không giải Q1–Q3, DG-1, DG-3 | Kế hoạch D28-L; ranh giới D29-L, D30-L |
| 2 | Thêm `LuoiDieuHuongSinhVienD28Test` khóa 40 cạnh điều hướng theo UI-Screens 2.2 | Chưa có test từng cạnh; D16 chỉ kiểm đến được |
| 3 | Không có lỗi cần sửa | Không có lỗi `F-xx` tái hiện qua JVM (`675/675` PASS); chưa chạy R01–R12 trên thiết bị |
| 4 | Lỗi còn lại ghi ở biên bản mục Lỗi còn lại kèm owner đề xuất | Kế hoạch D28-L |

Phạm vi kiểm chứng của D28-L: 151 nhánh trên 16 màn hình + 1 hộp thoại + khung điều hướng (150 Đạt, 0 Không đạt, 0 Chưa chạy, 1 Bị chặn, 0 Chưa kết luận); `:app:testDebugUnitTest` `tests=675 failures=0 errors=0 skipped=0`; `:app:assembleDebug` `BUILD SUCCESSFUL`; `:app:lintDebug` `1 error, 44 warnings` (`PropertyEscape` tại `local.properties` máy cục bộ, 0 lỗi mã nguồn); trên `emulator-5554` (`Pixel_4`, API 29) với tài khoản `D28K0001` và `24520001` đã chạy **Đạt** R01, R02, R03, R07, R09, R10, R12 và **Chưa kết luận** một phần R04, R06, R08. **Chưa kiểm:** R04 (nhánh hết hàng), R05 (422), R06 (từ SV-07), R08 (`SV-07/08 Đã nhận/Hết hạn`), R11 (Bị chặn do không có loại hết hàng trong CSDL thử, dẫn tới `DLG01-O5` giữ mức Bị chặn); các tồn đọng OPEN mang sang từ trước (`Q1`–`Q3`, `DG-1`, `DG-3`, `E5`, `W4`, `W5`); TalkBack/320 dp (D29-L); E2E RC30 (D30-L).

## 25. Quyết định D30-L

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D30-L; `D29-L-ra-soat-tiep-can-android.md`; `frontend/docs/03-delivery/D30-L-dong-ban-android-rc30.md`.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Phạm vi: đóng bản tích hợp Android RC30 (spotless, đồng bộ `openapi.yaml`, chạy sạch từ checkout mới, smoke với backend cùng commit, kiểm release/HTTPS/bí mật, lập biên bản bàn giao); không sửa lỗi giao diện/chức năng mới phát hiện ở smoke và không làm E2E hai giao diện | Kế hoạch D30-L; ranh giới UAT D31–D34 |
| 2 | Đóng `DG-1`: sửa 3 test cấu trúc đọc mã nguồn (`ManHinhDangKyChoD13Test`, `ManHinhLichSuD14Test`, `NoiLoiVaoD15Test`) gộp khoảng trắng trước, rồi chạy `:app:spotlessJavaApply` trên `198` tệp `.java` (`7e58f5f5`, `4422d599`) | Kế hoạch D30-L bước 1 yêu cầu chạy sạch spotless; `tests=675 failures=0` |
| 3 | Đồng bộ `app/openapi/openapi.yaml` trùng byte với `backend/docs/04-api/openapi.yaml` (`a2001583`); kiểm chứng `134` tệp sinh bởi `:app:openApiGenerate` không đổi (`Compare-Object` rỗng). Không sửa `frontend/web/openapi/openapi.yaml` | `CHECKLIST.md` mục 2 yêu cầu trùng byte; bản web thuộc phạm vi Thịnh (D30-T) |
| 4 | Đặt `API_BASE_URL` cho buildType `release` thành `"https://quan-ly-muon-tra-api.onrender.com/"` theo xác nhận của người dùng (`692773d2`) | Yêu cầu người dùng (Q-RC-1); đảm bảo `https://`, kết thúc `/`, không có `/api/v1` |
| 5 | Định danh mã nguồn RC30 tại commit `692773d2878101b8c0b63c2ed813d301f61c052f`; kết luận **Gate RC30 Android: KHÔNG ĐẠT** do còn `S30-07` nhánh đăng ký mới bị chặn (thiếu dữ liệu hết hàng) và các mục OPEN/Bị chặn mang từ D29-L (`DG-3`, `SelectView` TalkBack, `Q1–Q3`, `E5`, `W4/W5`, `KS-12/13`) | Biên bản `D30-L-dong-ban-android-rc30.md` mục 7–8; không ghi "feature complete" theo hình thức khi còn blocker |

Phạm vi kiểm chứng của D30-L: chạy sạch từ checkout mới tại commit `692773d2` (`%TEMP%\rc30-checkout`, không `local.properties`): `:app:spotlessJavaCheck` Đạt, `:app:lintDebug` `0 errors, 43 warnings`, `:app:testDebugUnitTest` `tests=675 failures=0 errors=0 skipped=0`, `:app:assembleDebug` và `:app:assembleRelease` Đạt; kiểm tra `BuildConfig`, `aapt2 dump xmltree` trên cả hai APK và `git ls-files`/`git grep` không phát hiện bí mật đều Đạt; smoke trên `Pixel_4` API 29 với backend `692773d2` (`http://localhost:5283`, `/health` = `200`, `24520001`): `10/11` ca `S30` Đạt (tạo `YC-261212-000569`), `S30-07` nhánh đăng ký mới Bị chặn (không có loại `soLuongKhaDung = 0`), `logcat` `0/0/0`. **Chưa kiểm:** thiết bị thật, bản `release` đã ký với Render, TalkBack, API ≥ 31, và E2E hai giao diện (D31–D34).

## 26. Quyết định D36-L
Nguồn: `BANG_THEO_DOI_40_NGAY.md` D36-L; `frontend/docs/03-delivery/D35-L-gate-35-android-qt05-09.md` mục 9–11; DS CMP-03, TC-06; `frontend/docs/03-delivery/D36-L-sua-loi-sau-gate-35-android.md`.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Phạm vi: sửa `G35-A01`, `G35-A02` (`8941ddc`) và bổ sung sửa lỗi chạm tab Trang chủ phải bấm 2 lần sau khi mở lối vào từ Trang chủ (`360d600`); không xử lý các mục «Hỏi» chưa được nhóm chốt, không làm retest liên nền tảng của D37-L | Kế hoạch D36-L; Gate35 mục 10–11; lỗi phát hiện khi kiểm tra lại sau D36-L |
| 2 | Gắn `style="@style/Widget.Ds.Link"` có sẵn cho `tlv_lien_ket` và `tlv_lich_su`; không sửa `TextLinkView` hay `ds_styles.xml` | Nguyên nhân là hai layout thiếu style (quan sát ở mục 18 #15) |
| 3 | Thêm khẳng định style vào `ManHinhDangKyChoD13Test` và `ManHinhPhieuYeuCauD12Test`; không thêm test mới | Tái hiện được lỗi trên JVM, số test giữ 675 |
| 4 | Trong `MainActivity.caiThanhDieuHuong()`, tab `R.id.trangChuFragment` dùng `taoTuyChonTab(false)` (`restoreState = false`, vẫn giữ `launchSingleTop = true` và `popUpTo(trangChuFragment, false, saveState = true)`) | Khi mở Tra cứu hoặc Hồ sơ từ ô lối vào trên Trang chủ rồi chạm tab Trang chủ, `restoreState = true` khiến `NavController` khôi phục lại chính màn hình vừa pop nên phải chạm 2 lần mới về Trang chủ. Giữ nguyên hành vi khôi phục cho Tra cứu, Thông báo và mở mới cho Hồ sơ (D07-L) |

Kết quả build, test và đo trên thiết bị ghi tại biên bản D36-L.

## 27. Quyết định D37-L

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D37-L; `frontend/docs/03-delivery/D37-L-retest-lien-nen-tang-android-qt05-09.md`.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Ban đầu D37-L thực hiện retest và ghi bằng chứng trên `test/retest-lien-nen-tang-d37l`; sau đó sửa bổ sung 2 lỗi phát sinh/được nhóm chốt ngay trên cùng nhánh (`c46c725`, `86de8f9`) và cập nhật biên bản tương ứng | Nhóm chốt phương án xử lý `409 DA_DANG_KY_CHO` (`17ef5e2`) và phát hiện lỗi kẹt màn cũ khi đăng xuất ở `MainActivity`; tách PR #213 theo thứ tự merge `#205 -> #206 -> #213` |
| 2 | Ghi nhận commit `360d600`: chạm tab Trang chủ không khôi phục trạng thái đã lưu | Sửa sau biên bản D36-L, chưa có dòng quyết định; demo `app.html` về thẳng Trang chủ |
| 3 | Các mục mức «Hỏi» `G35-A03`…`A06`, `G35-W05` giữ mở | Chờ nhóm quyết định |
| 4 | `c46c725`: xử lý `409 DA_DANG_KY_CHO` trong `TrinhBayLoiDangKyCho.phanLoaiGui` (ưu tiên `maLoi`, chỉ fallback `status == 409` khi `maLoi` rỗng), hiện cảnh báo kèm nút `"Xem danh sách chờ"`, không khóa gửi lại, và chống bấm đúp khi đang gửi (`SCR-SV-03`, `SCR-SV-04`) | Tránh rơi vào `HE_THONG` khi SV đăng ký chờ trùng `(maPhong, maLoai)` đang `DANG_CHO`/`DA_THONG_BAO`; đồng bộ hợp đồng PR #209 |
| 5 | `86de8f9`: `MainActivity.khiTrangThaiPhienDoi` gọi `xoaTatCaNganXepDaLuuTruocKhiDangXuat()` trước `actionGlobalToDangNhapSinhVienFragment()` | Ngăn `clearBackStack(R.id.trangChuFragment)` khôi phục ngược màn cũ lên trên `DangNhapSinhVienFragment` (đã ẩn TopBar/BottomNav) khi trước đó mở màn từ thẻ Trang chủ rồi đổi tab |

## 28. Quyết định D38-L

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D38-L; `frontend/docs/03-delivery/D38-L-bang-chung-va-loi-da-biet.md`.

| # | Quyết định | Lý do và căn cứ |
|---|---|---|
| 1 | Hướng dẫn và bằng chứng đặt tại `frontend/docs/03-delivery/` | Tiền lệ D35-L..D37-L; không đưa tệp hướng dẫn thực thi `HD-D38-L` vào repo |
| 2 | Build chốt: `5db38f1` (PR #213 sau rebase, mã nguồn tương đương `86de8f9`), không merge `develop` | Quyết định Q2 của Long; tài liệu mô tả đúng bản đã kiểm |
| 3 | Không sửa mã, không đồng bộ `openapi.yaml` (`F-2`) trong D38-L | Kế hoạch D38-L; ghi thành lỗi còn mở |
