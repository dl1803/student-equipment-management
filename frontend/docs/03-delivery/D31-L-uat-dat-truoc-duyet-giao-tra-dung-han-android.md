# D31-L — UAT đặt trước, duyệt, giao và trả đúng hạn — phía Android

Cập nhật: 12/12/2026 · Người lập: Long (FE Android) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D31-L; UF-E2E-01 (`User-Flows.md` mục 9); `UI-Screens.md` 5.2–5.10, 5.13, 5.14, 6.2–6.9; `demo-ui-android/`; `D30-L-dong-ban-android-rc30.md`; bằng chứng thô tại `%TEMP%\d31l`.

Quy ước năm mức kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn · Chưa kết luận**. Mọi dòng **Đạt** là quan sát thật trên emulator/API; không dùng fixture hay mock thay thế.

---

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh làm việc | `test/uf-e2e-01-android-uat-d31l` (tạo từ `chore/dong-ban-android-rc30`) |
| `HEAD` | `5c2d5cdbe3d12936daa1d7a24276576b2a86ad49` (`docs(android): biên bản đóng bản RC30 và ghi nhận quyết định D30-L`) |
| Commit RC30 | `692773d2878101b8c0b63c2ed813d301f61c052f` (`chore(android): đặt địa chỉ API production cho bản release`) |
| Kiểm tra E1 (`merge-base` / `diff`) | `git merge-base --is-ancestor 692773d2... HEAD` trả về `ancestor_exit=0`; `git diff --stat 692773d2... HEAD -- frontend/android/app/src frontend/android/app/build.gradle.kts frontend/android/app/openapi backend/src` không có dòng thay đổi nào |
| JDK | OpenJDK `17.0.20.1` (Temurin-17.0.20.1+1) |
| Gradle / AGP | Gradle `8.13` / AGP `8.13.2` (theo RC30; không build lại) |
| Emulator & API level | `Pixel_4` (`emulator-5554`), Android API `29` |
| Giờ & múi giờ thiết bị | `Sat Dec 12 20:44:41 +07 2026`, `Asia/Bangkok` (khớp giờ máy chủ) |
| `adb` | `1.0.41` (Platform-Tools `37.0.0-14910828`) |
| Backend | Cục bộ `http://localhost:5283` (`dotnet run --project backend\src\QuanLyMuonTra.Api --launch-profile http`, `ASPNETCORE_ENVIRONMENT=Development`, `Scheduler__Bat=true`, `dotnet 9.0.320`, `/health` trả HTTP `200`) |
| Web NV | Không dùng (thao tác NV theo **Cách A — qua API NV** theo xác nhận của người dùng ở cổng P4) |
| APK kiểm thử | `%TEMP%\d30l\app-debug-RC30.apk` (dùng lại bản RC30 D30-L), SHA256 `5B20A8760BC6CED84F12DB423465D09947658DFB3CBD4A45562ED1E77426B5E6` |
| SHA256 `openapi.yaml` | `CB5EA486A939519E89F515F38F52607A1CBED6C2B2BE948DCA4618845192094C` (theo D30-L, trùng giữa Android và backend) |
| Cách thao tác vai trò NV | **Cách A — qua API NV** (`nvthu01`) |
| Thư mục bằng chứng (ngoài repo) | `%TEMP%\d31l` (`126` tệp `.png`, `.xml`, `.json`, `U31-17_logcat.txt`) |

---

## 2. Dữ liệu seed, tài khoản và chứng từ

| Hạng mục | Giá trị |
|---|---|
| Tài khoản SV | MSSV `24520001` (`Sinh viên Kiểm thử`, `KTPM2024`, quyền mượn `BINH_THUONG` / `Bình thường`, tối đa `2` thiết bị) |
| Mốc SV trước UAT (`U31-01`) | Đang mượn `0/2`; `ds_pm tongSo=3`; `ds_bb tongSo=2`; `ds_vp tongSo=5`; `ds_tb tongSo=14` |
| Mốc SV sau UAT (`U31-16`) | Đang mượn `0/2` (`BINH_THUONG`); `ds_pm tongSo=4` (+1); `ds_bb tongSo=2` (+0); `ds_vp tongSo=5` (+0); `ds_tb tongSo=15` (+1 thông báo duyệt) |
| Tài khoản NV đối ứng | `nvthu01` (thao tác qua API NV) |
| Phòng & loại thiết bị | `Phòng Thiết bị A · Cơ sở 1` (`maPhong=019c0000-0000-7000-8000-000000000001`); `Laptop` (`019c0000-0000-7000-8000-000000000011`, mốc `Còn: 1`); `Máy chiếu` (`019c0000-0000-7000-8000-000000000012`, mốc `Còn: 1`) |
| Mã thiết bị sử dụng | `TEST-LAP-002` (`Laptop thử 002`, HTTP `200`); `TEST-MC-001` (`Máy chiếu thử 001`, HTTP `200`). *(Ghi chú: `TEST-LAP-001` trả `HTTP 422` khi kiểm tra)* |
| Giờ quầy (cổng P5) | Đọc từ `GET /quan-tri/cau-hinh/tham-so` (`admin-e2e-d04k`): mặc định `07:00:00`–`17:00:00`, `thoiGianGiuChoPhut=30`, `anHanPhut=15`. Do thời điểm chạy UAT là `20:47`, theo yêu cầu trực tiếp của người dùng, đã cập nhật tạm `gioDongCua` thành `23:30:00` (`PUT /quan-tri/cau-hinh/tham-so` HTTP `200`) để đủ điều kiện `≥ 90 phút` trước giờ đóng cửa |
| Phiếu yêu cầu D31-L (`$maYC`) | **`YC-261212-000571`** (`Laptop × 1`, `Máy chiếu × 1`, `2 giờ`, `CHO_DUYET` → `DA_DUYET` → `DA_NHAN`) |
| Phiếu mượn D31-L (`$maPM`) | **`PM-261212-001436`** (nguồn `YC-261212-000571`, `2 thiết bị`, `DANG_MUON` → `DA_TRA`) |
| Trạng thái `YC-261212-000569` (D30-L) | `CHO_DUYET` (giữ nguyên, không thao tác trong D31-L) |

---

## 3. Dòng thời gian

| Mốc sự kiện | Thời điểm API (UTC) | Giờ VN (`UTC+7`) / Hiển thị | Ghi chú |
|---|---|---|---|
| Gửi phiếu yêu cầu (`U31-04`) | `2026-12-12T13:54:39.677048+00:00` | `12/12/2026 20:54` | `GioVN` bấm gửi `20:54:37` |
| NV duyệt phiếu (`U31-06`) | `2026-12-12T13:56:25.972912+00:00` | `12/12/2026 20:56` | `GioVN` gọi API `20:56:24` |
| Hạn giữ chỗ `hanGiuCho` | `2026-12-12T14:26:25.972912+00:00` | `12/12/2026 21:26` | `+30 phút` từ lúc duyệt |
| NV giao thiết bị (`U31-10`) | `2026-12-12T14:01:11.9486357+00:00` | `12/12/2026 21:01` | Giao **trước** `hanGiuCho` ~25 phút |
| Hạn trả `ngayGioHenTra` | `2026-12-12T16:01:11.9486357+00:00` | `12/12/2026 23:01` | `+2 giờ` từ lúc giao, trước `23:30` |
| NV nhận trả Nguyên vẹn (`U31-14`) | `2026-12-12T14:04:15.928662+00:00` | `12/12/2026 21:04` | Trả **trước** `ngayGioHenTra` ~1 giờ 57 phút |

---

## 4. Bảng ca U31-01…U31-17

| Ca | Màn hình | Cách thao tác | Expected | Actual (quan sát) | Đối chiếu API/DB | Bằng chứng (`%TEMP%\d31l`) | Kết quả |
|---|---|---|---|---|---|---|---|
| `U31-01` | `SCR-CM-01` → `SCR-SV-01` | Android + API SV/NV/QT | Mọi cổng P1–P8 thỏa; SV-01 hiện `Xin chào, Sinh viên Kiểm thử`, `Bình thường`, `0/2 thiết bị`, 4 tab dưới | Vào `SCR-SV-01` hiện đúng `Xin chào, Sinh viên Kiểm thử`, `Quyền mượn: Bình thường`, `Đang mượn: 0/2 thiết bị`, 4 tab `Trang chủ · Tra cứu · Thông báo · Hồ sơ`. *(Lưu ý: P5 ban đầu `17:00:00` đã quá giờ lúc `20:47`, được người dùng yêu cầu chỉnh `gioDongCua` thành `23:30:00`)* | 7 API SV HTTP `200`, khớp `$toi`; kiểm thiết bị `TEST-LAP-002`, `TEST-MC-001` HTTP `200`; DB: **Chưa chạy (không có quyền đọc CSDL)** | `U31-01_sv01_trangchu.png/.xml`, `U31-01_sv_toi.json`, `U31-01_tra_cuu.json`, `U31-01_tham_so.json`, `U31-01_put_tham_so.json`, `U31-01_ktb_*.json` | **Đạt** |
| `U31-02` | `SCR-SV-02`, `SCR-SV-03` | Android | SV-02 có ô tìm, 3 bộ lọc, `Laptop` và `Máy chiếu` `Còn: 1`; tìm `Laptop` lọc đúng, `Xóa bộ lọc` trả đủ 3 dòng; SV-03 `Laptop` `Số lượng khả dụng: 1`, nút `Đặt trước` | SV-02 hiện đủ ô tìm, 3 bộ lọc, `Laptop` và `Máy chiếu` đều `Phòng Thiết bị A · Cơ sở 1`, `Còn: 1`; tìm `Laptop` còn 1 dòng; `Xóa bộ lọc` trả về 3 dòng; SV-03 hiện `Số lượng khả dụng: 1`, nút `Đặt trước` | `GET /sv/tra-cuu/thiet-bi/{maLoaiLap}` HTTP `200`, `soLuongKhaDung=1` khớp SV-03; DB: Chưa chạy | `U31-02_sv02_ds.*`, `U31-02_sv02_tim.*`, `U31-02_sv03_laptop.*`, `U31-02_ct_laptop.json` | **Đạt** |
| `U31-03` | `SCR-SV-04`, `SCR-SV-05` | Android | SV-04 chọn `Phòng Thiết bị A · Cơ sở 1`, `Laptop × 1`, `Máy chiếu × 1`, `2 giờ`; xóa ô giờ thì `Xem lại` vô hiệu; SV-05 tóm tắt đúng 2 loại, 2 nút `Sửa`/`Gửi` | SV-04 mặc định chọn sẵn phòng và `Laptop: 1` (`btn_tang` disabled), tăng `Máy chiếu` lên `1`, nhập `2` giờ thì `btn_xem_lai` bật (`true`); xóa trắng ô giờ thì `btn_xem_lai` tắt (`false`, không hiện dòng lỗi chữ khi chỉ xóa trắng); nhập `2` → SV-05 hiện `Phòng Thiết bị A · Cơ sở 1`, `· Laptop × 1`, `· Máy chiếu × 1`, `2 giờ`, nút `Sửa`, `Gửi` | Khớp dữ liệu đã chọn trên UI | `U31-03_sv04_soan.*`, `U31-03_sv04_loi_gio.*`, `U31-03_sv05_xemlai.*` | **Đạt** |
| `U31-04` | `SCR-SV-07` (vừa gửi) | Android | Bấm `Gửi` 1 lần → SV-07 có mã `YC-…`, `Chờ duyệt`, đủ 6 ý khối `Lưu ý`, `Laptop × 1`, `Máy chiếu × 1`, `2 giờ`, giờ gửi VN | Hiện `YC-261212-000571`, `Chờ duyệt`, đủ 6 ý khối `Lưu ý`, `Phòng Thiết bị A`, `Laptop × 1 / Máy chiếu × 1`, `2 giờ`, `12/12/2026 20:54`, `Chờ nhân viên duyệt trong ngày; chưa giữ chỗ.` | `GET /sv/phieu-yeu-cau-muon/YC-261212-000571` HTTP `200`, `CHO_DUYET`, `thoiGianGui=13:54:39Z` (`20:54 +07`), `hanGiuCho=null`; DB: Chưa chạy | `U31-04_sv07_vuagui_1.*`, `U31-04_sv07_vuagui_2.*`, `U31-04_yc_sau_gui.json`, `U31-04_yc_moi_nhat.json` | **Đạt** |
| `U31-05` | `SCR-SV-06`, `SCR-SV-07`, `SCR-SV-02` | Android | SV-06 có `YC-261212-000571` ở đầu (`Chờ duyệt`); mở SV-07 không còn khối `Lưu ý`; SV-02 `Còn: 1` chưa đổi | SV-06 hiện `YC-261212-000571 · Phòng Thiết bị A` ở đầu (`Chờ duyệt`, `Gửi: 12/12/2026 20:54`); mở SV-07 không còn khối `Lưu ý`; SV-02 `Laptop` và `Máy chiếu` vẫn `Còn: 1` | `U31-05_tra_cuu.json` HTTP `200`, `Laptop=1`, `Máy chiếu=1` khớp U31-01 | `U31-05_sv06_ds.*`, `U31-05_sv07_tu_ds.*`, `U31-05_sv02_chua_doi.*`, `U31-05_tra_cuu.json` | **Đạt** |
| `U31-06` | API NV | **Cách A — qua API NV** | `kiem-tra` trả `duocDuyet=true`; `duyet` trả HTTP `200`, `DA_DUYET`, `hanGiuCho = thoiDiemDuyet + 30p` | `kiem-tra` `duocDuyet=true`; `POST /duyet` lúc `20:56:24` trả HTTP `200`, `trangThai=DA_DUYET`, `hanGiuCho=12/12/2026 21:26:25 +07`. *(Web NV SCR-NV-02/03: Chưa chạy)* | `U31-06_duyet.json` khớp; DB: Chưa chạy | `U31-06_ds_cho_duyet.json`, `U31-06_kiem_tra.json`, `U31-06_duyet.json` | **Đạt** *(API NV; web Chưa chạy)* |
| `U31-07` | `SCR-SV-07` (`Đã duyệt`) | Android | Nhãn `Đã duyệt`, `Đã giữ chỗ lúc …`, `Hạn giữ chỗ: …`, `Còn lại` đếm ngược giảm sau ≥ 1 phút | Chụp 1 (`20:56:53`): `Đã duyệt`, `Đã giữ chỗ lúc 12/12/2026 20:56`, `Hạn giữ chỗ: 12/12/2026 21:26`, `Còn lại 29:30`. Chụp 2 (`20:58:10`): `Còn lại 28:15` (giảm đúng 1 phút 15 giây) | `U31-07_yc_da_duyet.json` HTTP `200`, `DA_DUYET`, `hanGiuCho=2026-12-12T14:26:25.972912+00:00` | `U31-07_sv07_daduyet_1.*`, `U31-07_sv07_daduyet_2.*`, `U31-07_yc_da_duyet.json` | **Đạt** |
| `U31-08` | `SCR-SV-13` | Android | Thông báo `Duyệt hoặc từ chối` mới cho `YC-261212-000571` ở đầu; chạm mở **SCR-SV-06** (M2); Back về `Thông báo` | Đầu danh sách hiện `Duyệt hoặc từ chối` (`12/12/2026 20:56`), nội dung duyệt `YC-261212-000571` giữ chỗ đến `21:26 ngày 12/12/2026`; chạm → mở `SCR-SV-06` `Phiếu yêu cầu của tôi`; Back → về `Thông báo` | `U31-08_ds_tb.json` HTTP `200`, `tongSo=15` (+1 bản ghi `DUYET_HOAC_TU_CHOI` mới) | `U31-08_sv13_ds.*`, `U31-08_sv13_dich.*`, `U31-08_sv13_back.*`, `U31-08_ds_tb.json` | **Đạt** |
| `U31-09` | `SCR-SV-02`, `SCR-SV-03` | Android | Số khả dụng giảm 1 (`0` / `Hết hàng`); SV-03 hiện `Đăng ký chờ` (không bấm) | Lần vuốt làm mới đầu trên SV-02 báo lỗi kết nối tạm thời (`Không tải được dữ liệu…`); sau khi bấm `Thử lại`, SV-02 hiện `Laptop` và `Máy chiếu` đều `Hết hàng`; mở SV-03 `Laptop` hiện `Số lượng khả dụng: 0`, `Hết hàng`, nút `Đăng ký chờ` (không bấm) | `U31-09_tra_cuu.json` HTTP `200`, `Laptop=0`, `Máy chiếu=0` | `U31-09_sv02.*`, `U31-09_sv03_laptop.*`, `U31-09_tra_cuu.json` | **Đạt** |
| `U31-10` | API NV | **Cách A — qua API NV** | Thẻ & nguồn hợp lệ; kiểm 2 thiết bị HTTP `200`; lập phiếu HTTP `201`, `DANG_MUON`, 2 thiết bị, trước `hanGiuCho` | Thẻ `hopLe=true`, nguồn `hopLe=true`, kiểm `TEST-LAP-002` & `TEST-MC-001` HTTP `200`; `POST /quay/phieu-muon` lúc `21:01:10` trả HTTP **`201`**, `maPhieu=PM-261212-001436`, `DANG_MUON`, `ngayGioHenTra=12/12/2026 23:01 +07`. *(Web SCR-NV-04…07: Chưa chạy)* | `U31-10_lap_phieu.json` khớp; DB: Chưa chạy | `U31-10_the_sv.json`, `U31-10_kt_nguon.json`, `U31-10_ktb_*.json`, `U31-10_lap_phieu.json` | **Đạt** *(API NV; web Chưa chạy)* |
| `U31-11` | `SCR-SV-07`, `SCR-SV-09` | Android | SV-07 nhãn `Đã nhận`, `Thiết bị đã giao tại quầy.`, link `Xem lịch sử mượn/trả`; SV-09 có `PM-261212-001436` đầu danh sách (`Đang mượn`, `2 thiết bị`) | SV-07 hiện đúng `Đã nhận`, `Thiết bị đã giao tại quầy.`, `Xem lịch sử mượn/trả`; chạm link → SV-09 hiện `PM-261212-001436` ở đầu, `Đang mượn`, `Mượn: 12/12/2026 21:01`, `Hẹn trả: 12/12/2026 23:01 · 2 thiết bị` | `U31-11_yc.json` (`DA_NHAN`), `U31-11_ds_pm.json` (`PM-261212-001436`, `DANG_MUON`) | `U31-11_sv07_danhan.*`, `U31-11_sv09_ds.*`, `U31-11_yc.json`, `U31-11_ds_pm.json` | **Đạt** |
| `U31-12` | `SCR-SV-10` (sau giao) | Android | `Đang mượn`, gia hạn `0`, 2 thẻ thiết bị với mô tả `Lúc giao` đúng từng chữ có dấu, `Chưa trả`, không có khối biên bản | Hiện `PM-261212-001436`, `Đang mượn`, `Mượn: 12/12/2026 21:01`, `Hẹn trả: 12/12/2026 23:01`, `Số lần gia hạn: 0`; `TEST-LAP-002` và `TEST-MC-001` hiển thị đúng nguyên văn tiếng Việt có dấu `Lúc giao`, `Chưa trả`, không có khối biên bản hay ảnh (không đính ảnh) | `U31-12_pm.json` HTTP `200`, `dsBienBan` rỗng, khớp từng trường | `U31-12_sv10_1.*`, `U31-12_sv10_2.*`, `U31-12_pm.json` | **Đạt** |
| `U31-13` | `SCR-SV-01`, `SCR-SV-14`, `SCR-SV-02` | Android | SV-01 & SV-14 hiện `2/2` đang mượn, `Bình thường`; SV-02 `Laptop`/`Máy chiếu` `Hết hàng` | SV-01: `Đang mượn: 2/2 thiết bị`, `Bình thường`; SV-14: `Số thiết bị đang mượn: 2/2`, `Bình thường`, không có khối vi phạm; SV-02: `Laptop` và `Máy chiếu` `Hết hàng` | `U31-13_sv_toi.json` (`soThietBiDangMuon=2`), `U31-13_tra_cuu.json` (`0`, `0`) | `U31-13_sv01.*`, `U31-13_sv14.*`, `U31-13_sv02.*`, `U31-13_sv_toi.json`, `U31-13_tra_cuu.json` | **Đạt** |
| `U31-14` | API NV | **Cách A — qua API NV** | Còn hạn (`CON_HAN`); `ban-giao` đúng `PM-261212-001436`; `ket-qua-kiem-tra` HTTP `200`, `DA_TRA`, 2 thiết bị `NGUYEN_VEN` trước hạn | `CON_HAN`; `ban-giao` HTTP `200` khớp; `POST /ket-qua-kiem-tra` lúc `21:04:14` trả HTTP `200`, `trangThai=DA_TRA`, cả 2 thiết bị `NGUYEN_VEN`, `ngayGioTraThucTe=12/12/2026 21:04:15 +07`. *(Web SCR-NV-08/09: Chưa chạy)* | `U31-14_ghi_ket_qua.json` khớp; DB: Chưa chạy | `U31-14_ban_giao_lap.json`, `U31-14_ghi_ket_qua.json` | **Đạt** *(API NV; web Chưa chạy)* |
| `U31-15` | `SCR-SV-09`, `SCR-SV-10` (sau trả) | Android | SV-09 `PM-261212-001436` nhãn `Đã trả`; SV-10 `Nguyên vẹn`, `Trả thực tế: 12/12/2026 21:04`, giữ nguyên `Lúc giao`, không có biên bản | SV-09 hiện `PM-261212-001436` `Đã trả`; SV-10 hiện `Đã trả`, cả 2 thiết bị `Kết quả kiểm tra: Nguyên vẹn`, `Trả thực tế: 12/12/2026 21:04`, giữ nguyên mô tả `Lúc giao`, không có khối biên bản | `U31-15_pm.json` HTTP `200`, `DA_TRA`, 2 `NGUYEN_VEN`, `dsBienBan=[]` | `U31-15_sv09.*`, `U31-15_sv10_1.*`, `U31-15_sv10_2.*`, `U31-15_pm.json` | **Đạt** |
| `U31-16` | `SV-01`, `SV-14`, `SV-11`, `SV-12`, `SV-13`, `SV-02` | Android | Về `0/2`, `Bình thường`; không phát sinh biên bản/vi phạm/thông báo vi phạm; `Laptop` & `Máy chiếu` về `Còn: 1` | SV-01 `0/2`, `Bình thường`; SV-14 `0/2`, `Bình thường`; SV-11/SV-12 chỉ có dữ liệu cũ `BB-261209-*`; SV-13 không có thông báo vi phạm mới; SV-02 `Laptop` & `Máy chiếu` về `Còn: 1` | 7 API `U31-16_*` HTTP `200`: `soThietBiDangMuon=0`, `ds_bb=2`, `ds_vp=5`, `Laptop=1`, `Máy chiếu=1` | `U31-16_sv01.*`, `sv14.*`, `sv11.*`, `sv12.*`, `sv13.*`, `sv02.*`, `U31-16_*.json` | **Đạt** |
| `U31-17` | Tổng hợp, `logcat` | Android + API | Giao trước `hanGiuCho`, trả trước `ngayGioHenTra`; `logcat` không lộ `eyJ`/`Bearer `/mật khẩu (`0`); tệp bằng chứng không chứa token (`0`) | Dòng thời gian hợp lệ (giao `21:01` < `21:26`, trả `21:04` < `23:01`); `logcat`: `eyJ=0`, `Bearer =0`, `MKSV=0`; `.json`/`.xml` chứa `eyJ`: `0`; tổng `126` tệp bằng chứng; DB: Chưa chạy | Đủ dữ liệu API đối chiếu; DB: Chưa chạy | `U31-17_logcat.txt` và toàn bộ `%TEMP%\d31l` | **Đạt** |

---

## 5. Đối chiếu với UI demo

| Màn hình | Thành phần demo (`app.html`) | Khớp / Không | Ghi chú |
|---|---|---|---|
| `SCR-SV-01` (`trang-chu`) | Lời chào, quyền mượn, số đang mượn, 8 lối vào, 4 tab dưới | Khớp | — |
| `SCR-SV-02` / `03` (`tra-cuu`, `chi-tiet-*`) | Ô tìm, 3 bộ lọc, `Còn: n` / `Hết hàng`, nút `Đặt trước` / `Đăng ký chờ` | Khớp | M4: dữ liệu thật (`Phòng Thiết bị A`, `Laptop`, `Máy chiếu`) khác dữ liệu ví dụ demo |
| `SCR-SV-04` / `05` (`soan-phieu`, `xem-lai`) | Chọn phòng, bộ chọn số lượng từng loại, ô giờ, tóm tắt `Sửa`/`Gửi` | Khớp | Khi xóa trắng ô giờ trên SV-04, nút `Xem lại` tắt (`enabled=false`), không hiện dòng lỗi văn bản khi chưa nhập sai định dạng |
| `SCR-SV-07` (`chi-tiet-phieu-*`) | Nhãn trạng thái, khối `Lưu ý` (vừa gửi), đếm ngược `Còn lại` (`Đã duyệt`), link `Xem lịch sử mượn/trả` (`Đã nhận`) | Khớp | M3: câu chữ khối `Lưu ý` theo `strings.xml` / `UI-Screens.md` 5.7 |
| `SCR-SV-13` (`thong-bao`) | Nhãn `Duyệt hoặc từ chối`, giờ gửi, nội dung, điều hướng khi chạm | Khớp tài liệu | M2: chạm thông báo mở `SCR-SV-06` theo `UI-Screens.md` 5.13 (demo mở `SCR-SV-07`) |
| `SCR-SV-09` / `10` (`lich-su`, `chi-tiet-pm`) | Danh sách phiếu, trạng thái `Đang mượn`/`Đã trả`, chi tiết thiết bị `Lúc giao`/`Kết quả kiểm tra`/`Trả thực tế` | Khớp | — |
| `SCR-SV-11`, `12`, `14` | Biên bản, vi phạm, hồ sơ mượn | Khớp | — |

---

## 6. Lỗi và tồn đọng

| ID | Ca | Nội dung (expected vs actual) | Mức | Owner đề xuất | Tiêu đề ticket | Bằng chứng |
|---|---|---|---|---|---|---|
| — | — | Không phát hiện lỗi ứng dụng Android trong 17 ca `U31-01`…`U31-17` đã chạy. *(Lưu ý tồn đọng ngoài phạm vi: Gate thao tác NV qua giao diện web giữ **OPEN** do dùng Cách A — API NV; đối chiếu `SELECT` CSDL trực tiếp **Chưa chạy** do không có quyền đọc CSDL.)* | — | — | — | `%TEMP%\d31l` |

---

## 7. Kết luận

UAT E2E-1 phía Android trên RC30 (`692773d2`): **Đạt** cho toàn bộ **17/17 ca (`U31-01`…`U31-17`)** trên luồng Android + API (không có ca `Không đạt` hay `Bị chặn`; `0` rò rỉ token/mật khẩu; quyền mượn `24520001` giữ `Bình thường` `0/2` khi kết thúc).

- **Gate "thao tác NV qua giao diện web": OPEN** (thao tác vai trò NV trong D31-L thực hiện qua API NV — Cách A).
- **Đối chiếu SQL trực tiếp CSDL:** **Chưa chạy** (không có quyền đọc CSDL; toàn bộ đối chiếu thực hiện qua API JSON).

---

## 8. Giới hạn kiểm chứng

1. Toàn bộ ca chạy trên emulator `Pixel_4` API `29` với backend cục bộ (`http://localhost:5283`) và CSDL nghiệm thu dùng chung; chưa kiểm trên thiết bị thật hay bản `release` kết nối Render.
2. Thời điểm chạy UAT là `20:47` (sau giờ đóng cửa mặc định `17:00:00`), nên theo yêu cầu trực tiếp của người dùng, đã cập nhật tạm `gioDongCua = 23:30:00` bằng tài khoản QT `admin-e2e-d04k` để thỏa cổng P5.
3. Thao tác NV (`U31-06`, `U31-10`, `U31-14`) chạy bằng API NV (Cách A), chưa kiểm tra thao tác trên giao diện web NV (`SCR-NV-02`…`09`).
4. Truy vấn `SELECT` CSDL mục 6.3 chưa chạy do không có quyền/công cụ đọc trực tiếp CSDL.
5. Các hạng mục ngoài phạm vi D31-L (`DLG-SV-01` hết hàng, trả trễ/hư hỏng/nộp phạt, `E5` ảnh Supabase, TalkBack, `320 dp`, `KE_HOACH_CHI_TIET_40_NGAY.md` thiếu trong gói tài liệu) không kiểm tra trong phiên này.

---

## 9. Cập nhật cột Theo dõi (đề xuất cho người dùng)

- **Trạng thái:** Đang làm / Chờ review (tùy trạng thái PR)
- **Giờ thực tế:** ~1 giờ
- **PR/build/test evidence:** Nhánh `test/uf-e2e-01-android-uat-d31l`; APK RC30 SHA256 `5B20A8760BC6CED84F12DB423465D09947658DFB3CBD4A45562ED1E77426B5E6`; chứng từ `YC-261212-000571`, `PM-261212-001436`; 17/17 ca Android+API Đạt (NV qua API, web OPEN); `eyJ=0`, `Bearer =0`, `MKSV=0`.
