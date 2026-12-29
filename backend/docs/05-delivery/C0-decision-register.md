# C0 — Sổ quyết định và xác nhận phạm vi (D01-K)

Cập nhật lần đầu: 13/11/2026 · Cập nhật gần nhất: 03/12/2026 (chốt G1, G2, G7 giờ quầy & các đề xuất K-*) · Người lập: Đinh Nhật Khôi · Trạng thái chung: **ĐANG CẬP NHẬT**

## 1. Xác nhận phạm vi (D01-K, việc 1)

| Hạng mục | Kết quả xác nhận | Nguồn |
|---|---|---|
| Use case giai đoạn 1 | 17 UC: UC-01, 02, 03, 05, 06, 07, 08, 09, 10, 11, 12, 13, 14, 15, 16, 17, 19 (16 UC Bắt buộc + UC-03 do phụ thuộc) | KT 1.2, KT-10, ĐX-KT-01 |
| Thao tác API | 88 operation trong `openapi.yaml`; manifest ở `C0-manifest-operation.csv`, tất cả `CHUA_CAI` | `openapi.yaml` |
| Phân công | Khôi: Host, `AppDbContext`, model snapshot và thứ tự migration, CI chung, xác thực/hạ tầng, TaiKhoan, SinhVien, ThongBao, NhatKy, ViPham. Vương: MuonTra, khả dụng/FIFO. Lợi: DanhMuc, QuyDinh, BaoTri, BaoCao. Long: Android. Thịnh: web | Kế hoạch mục 4 và các hàng D01 |
| Baseline tài liệu | 16 tài liệu kỹ thuật trong repo, SHA-256 ở `C0-baseline-sha256.txt`. 5 tài liệu nguồn ngoài repo chưa có SHA | Kế hoạch mục 9 |

## 2. Quyết định nhóm đã cung cấp

| # | Quyết định | Ngày ghi | Ghi chú |
|---|---|---|---|
| Q1 | Solution backend đặt trong `backend/` | 13/11/2026 | Thay `apps/api/` của kế hoạch mục 4 |
| Q2 | Nhóm chốt .NET 9 | 13/11/2026 | Đã đồng bộ KT-13, KT 3.3, CV 2.1 và hai README (commit đồng bộ 13/11/2026). Còn lệch: Dockerfile `10.0` ở KT 16.1 và CV 18.2, chưa sửa vì nhóm yêu cầu không đụng Docker |
| Q3 | Nhánh chính `main`, nhánh nền `develop` | 13/11/2026 | Đã đồng bộ CV 18.3. Cách đưa `develop` vào `main` nhóm chưa quy định |
| Q4 | Không dùng PostgreSQL cục bộ hay Docker Desktop; dùng PostgreSQL trên Supabase | 13/11/2026 | Đã xác nhận Supabase. Đã đồng bộ KT 15, 16.4, 17 và CV 16, 17.1, 17.3, 18.1 |
| Q5 | Kiểm thử tích hợp và đồng thời chạy trên PostgreSQL Supabase (môi trường `test`), không dùng Docker | 13/11/2026 | Do Khôi giao mình quyết; tên `ConnectionStrings__Test` do mình đề xuất |

## 3. Danh sách quyết định cần chốt

Mọi dòng dưới đây đang **OPEN**. Một quyết định OPEN chặn đúng nhánh ghi ở cột "Chặn" và không chặn phần còn lại.

| Mã | Nội dung cần chốt | Người quyết định | Hạn | Dữ kiện nguồn đã xác minh | Chặn |
|---|---|---|---|---|---|
| G1 | SV trên thẻ và nguồn: xử lý khi hai SV khác nhau (dừng, quét lại, đổi nguồn hoặc phương án được nhóm duyệt). Ghi danh tính cuối, lỗi, cách xóa ngữ cảnh, dữ liệu gửi khi lập phiếu | Khôi cùng Vương, Thịnh; nhóm quyết định nghiệp vụ | **ĐÃ CHỐT (2026-12-03)** | **ĐÃ CHỐT phương án A** (theo D08-V mục 8 & D09-V mục 3): dừng khi SV trên thẻ khác SV nguồn giao; BE không nhận thông tin thẻ khi lập phiếu (lấy từ nguồn YC/DK hoặc `maSV` trực tiếp); FE đối chiếu thẻ, giữ nguyên API (`GET /quay/sinh-vien/the/{maThe}`, `hopLe`, `dsLyDoKhongHopLe`). | Đã mở khóa cho kiểm nguồn, lập phiếu giao thật và nghiệm thu D20-V |
| G2 | Lượng giao và giữ chỗ: mỗi loại phải giao đủ hay cho phép một phần; thiếu/thừa/sai loại/trùng mã; tiêu thụ giữ chỗ, lượng dư, trạng thái YC/DK, giao lại | Vương chủ trì nghiệp vụ, Khôi ghi quyết định; Thịnh dùng hợp đồng | **ĐÃ CHỐT (2026-12-03)** | **ĐÃ CHỐT phương án A (exact-match)** (theo D09-V mục 3): giao đủ đúng số lượng mỗi loại của nguồn, không giao một phần; mỗi nguồn tối đa 1 phiếu (giữ nguyên DDL); thiếu/thừa hoặc trùng mã thiết bị → `400 DU_LIEU_KHONG_HOP_LE`; sai loại → `422 THIET_BI_SAI_LOAI`; không tìm thấy → `404 KHONG_TIM_THAY`. | Đã mở khóa cho giao dịch giao thật và nghiệm thu D20-V |
| G3 | Cách tìm lại hồ sơ bảo trì mở/`maBaoTri` sau khi tải lại. Nếu cần GET mới: đường dẫn, DTO, quyền, lỗi; cập nhật YAML, client sinh tự động, dữ liệu thử, kiểm thử cùng lúc | Lợi, Khôi, Thịnh | **ĐÃ CHỐT (2026-12-12, K-142)** | Nhóm đã chốt phương án `K-142`: thêm một GET chỉ đọc `GET /api/v1/quay/bao-tri/dang-mo` (policy nhân viên, lọc theo phòng được cấp, phân trang, trả hồ sơ `ngay_hoan_thanh IS NULL`), thực hiện ở buffer D36 (Lợi D36-N, Thịnh D36-T, Khôi D36-K đồng bộ manifest/CI lên 89) | Thực hiện ở buffer D36; UC-11 ghi chưa trọn vẹn ở RC30 đến khi hoàn tất D36 |
| G4 | Outbox khi tiến trình dừng: phục hồi `DANG_GUI` bị bỏ dở, thời hạn giữ quyền xử lý/claim/retry, khả năng gửi lặp; thay đổi schema nếu cần | Khôi; Vương review giao dịch | ĐÃ CHỐT (K-39), ngày 2026-11-22 | Trạng thái `CHO_GUI`, `DANG_GUI`, `DA_GUI`, `LOI`, `LOI_VINH_VIEN`; job `GuiEmail` mỗi phút, tối đa 50 dòng/tick, đặt `DANG_GUI` có điều kiện; thử lại tối đa 5 lần cách 1, 5, 15, 60 phút (KT 10.2, CV 13.2). Trong 10 tài liệu backend không có quy tắc phục hồi `DANG_GUI` bị bỏ dở. Quyết định K-39 ở mục 4. | Nghiệm thu dừng/khởi động lại và email. Không chặn mẫu email, bộ gửi giả lập |
| G5 | Migration chung: một model/snapshot và một thứ tự migration cho `AppDbContext`; module gửi cấu hình/phần thay đổi riêng; chứng minh tạo mới và nâng cấp | Khôi tích hợp; Vương, Lợi gửi phần module | D02 | KT 16.4 và CV 18.1: không chạy migration lúc khởi động, dùng migration bundle; CV 18.3: mỗi thay đổi lược đồ kèm migration trong cùng PR, không sửa migration đã vào `main`; ĐX-KT-08: một `AppDbContext`; đường nâng cấp: K-125–K-129 (D27-K); ca upgrade bằng migration thật: OPEN đến migration đầu tiên | Nghiệm thu DB/migration. Vẫn làm kiểm đơn vị, kiểm qua cổng giả |
| G6 | Lựa chọn FE: rà ĐX-FA/FC/DS/WF thực sự áp dụng (App Router, phiên phía client, bộ sinh mã, SDK/package, 90 giây/8 giây/400 ms, lưu token, công cụ kiểm thử, phiên bản) | Long, Thịnh; Khôi phối hợp API | D02 | Thuộc FE, Khôi chỉ phối hợp phần API | Nghiệm thu nền phiên/CI. Không chặn phác màn bằng dữ liệu thử |
| G7 | Baseline và môi trường: duyệt 13 FR nháp và NFR-07/08/09 theo ĐX-07; giờ quầy thực tế; thông tin truy cập/hạn mức; CORS; giới hạn tần suất auth; phân biệt seed demo | Khôi và toàn nhóm; người quản môi trường cung cấp giá trị | **ĐÃ CHỐT phần baseline & giờ quầy (2026-12-03)**; thông tin prod điền khi triển khai Render | **ĐÃ CHỐT**: duyệt 13 FR nháp (FR-30..41, FR-43) và NFR-07/08/09 theo ĐX-07; **giờ mở/đóng cửa quầy chính thức: `07:00–17:00` (giờ Việt Nam)** (khớp seed chuẩn đang dùng ở D20-V). CORS/RateLimitAuth dùng cơ chế cấu hình biến môi trường (K-17), giá trị prod điền khi triển khai Render (D25-K). | Đã mở khóa giờ quầy cho lập phiếu giao và nghiệm thu D20-V |

## 4. Quyết định kỹ thuật do D01-K đặt ra (OPEN)

| Mã | Nội dung | Người quyết định | Hạn đề xuất |
|---|---|---|---|
| K-1 | Bố trí dự án Supabase cho `dev`, `test`, `prod` (gói miễn phí tối đa hai dự án hoạt động) và cách cô lập dữ liệu kiểm thử khi dev và test dùng chung PostgreSQL | Khôi, nhóm | D02 |
| K-2 | Vị trí các cổng dùng chung `ICurrentUser`, `IAuditLogger`, `IAnhStorage` (L7): SharedKernel hay nơi khác; cần nhóm duyệt vì KT 4.4 chưa liệt kê | Khôi, nhóm | D02 (ICurrentUser), D03 (IAuditLogger), D08 (IAnhStorage) |
| K-3 | Tránh chu trình khi MuonTra/SinhVien cần reader nợ của ViPham (L8) | Khôi, Vương | Trước D03 |
| K-4 | Hướng tham chiếu `Infrastructure` ↔ module (nạp cấu hình EF, runner job) | Khôi | D02 |
| K-5 | Dòng Dockerfile `10.0` (KT 16.1, CV 18.2) và cách triển khai Render khi nhóm không muốn đụng Docker (đóng phần phiên bản Dockerfile bằng K-49) | Nhóm | Khi nhóm quyết định |

### Quyết định D03-K cho K-2, K-3, K-4

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-2 | `ICurrentUser`, `IAuditable`, `IAuditLogger`, `LoiNghiepVuException`, `MaLoiNghiepVu` đặt trong SharedKernel; `HttpContextCurrentUser` ở Api; interceptor, entity nhật ký, `AuditLogger` ở Infrastructure | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-15 |
| K-3 | `IBienBanChuaNopReader` và `BienBanChuaNopDto` ở SinhVien.Contracts; ViPham hiện thực | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-15 |
| K-4 | Module không phụ thuộc Infrastructure; dùng DbContext trừu tượng qua DI container, loại bỏ hoàn toàn nguy cơ phụ thuộc vòng | Đã chốt theo review của Vương | 2026-11-15 |

### Quyết định D04-K cho K-6, K-7, K-8

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-6 | Thêm tham chiếu `TaiKhoan → QuyDinh.Contracts` để đọc `SoLanDangNhapSaiToiDa` qua `IQuyDinhReader.LayThamSoAsync`; không tạo chu trình phụ thuộc | Đã chốt theo D04-K | 2026-11-16 |
| K-7 | Ở D04-K làm nửa phát hành refresh token (sinh token ngẫu nhiên, lưu băm SHA-256 hạn 7 ngày vào `tai_khoan.refresh_token`). D05-K làm phần xoay vòng, thu hồi, làm mới và đăng xuất | Đã chốt theo D04-K | 2026-11-16 |
| K-8 | Dùng giá trị `Seed:AdminUser` cho cả `ten_dang_nhap`, `ma_qt` và `ho_ten` của quản trị viên khởi tạo; mật khẩu tối thiểu 8 ký tự | Đã chốt theo D04-K | 2026-11-16 |

### Quyết định D05-K cho K-9, K-10, K-11

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-9 | Handler đăng nhập SV đặt ở `TaiKhoan` (phát hành JWT và refresh token). `ISchoolDirectory` ở `SinhVien.Application` (KT 7.1). Hai module nối bằng `IXacThucSinhVien` ở `SinhVien.Contracts`; thêm tham chiếu `TaiKhoan → SinhVien.Contracts`, không tạo chu trình | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-16 |
| K-10 | `ISchoolDirectory` ở D05 chỉ có `XacThucAsync` (trả kèm thông tin SV); `LayTheoMssvAsync`, `LayThayDoiTuAsync` thêm ở D11-K. Đăng nhập SV thành công làm mới hồ sơ bằng một câu upsert 9 cột, không ghi `trang_thai_quyen_muon`, không upsert `nhom_sinh_vien` (nhóm phải có ở cả hai phía, đã seed ở `schema.sql` mục 10.4). `MockSchoolDirectory` là bản giả lập đọc `truong_gia_lap` (KT-05) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-16 |
| K-11 | `lam-moi`: mọi lỗi (không thấy, hết hạn, đã thu hồi, tài khoản NV/QT không `HOAT_DONG`) trả 401 `CHUA_XAC_THUC`, vì OpenAPI `authLamMoi` không khai báo 403. Dùng lại token đã xoay vòng: thu hồi các token phía sau theo `thay_the_boi` rồi trả 401. Làm mới đồng thời cùng token: một thành công, một 401 và chuỗi bị thu hồi. `dang-xuat`: token không tồn tại trả 401; tồn tại thì thu hồi token và các token phía sau, trả 204 (lặp lại vẫn 204). Việc thu hồi refresh token ngay khi QT khóa tài khoản thuộc D06-K | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-16 |

### Quyết định D06-K cho K-12, K-13, K-14, K-15

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-12 | `PUT /quan-tri/nhan-vien/{ma}/quyen-phong`: `maPhong` không tồn tại trả 404 `KHONG_TIM_THAY`; danh sách trùng `maPhong` trả 400 `DU_LIEU_KHONG_HOP_LE`. Khóa bi quan `SELECT 1 FROM tai_khoan.nhan_vien_quan_ly WHERE ma_nguoi_dung = {ma} FOR UPDATE` trong cùng giao dịch trước khi đọc và thay thế để chống race condition gộp quyền (privilege escalation) | Đã chốt theo review của Vương | 2026-11-18 |
| K-13 | Khóa tài khoản NV từ `HOAT_DONG` hoặc `TAM_KHOA_DANG_NHAP`, chỉ 409 `TRANG_THAI_KHONG_HOP_LE` khi đã `BI_KHOA`; mở khóa từ `BI_KHOA` hoặc `TAM_KHOA_DANG_NHAP`, 409 khi đã `HOAT_DONG`. Khóa thu hồi toàn bộ refresh token của NV trong cùng giao dịch (K-11) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-17 |
| K-14 | Mở khóa đặt `so_lan_dang_nhap_sai = 0` | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-17 |
| K-15 | Bảng `nguoi_dung_he_thong` chưa có concurrency token `xmin`; xử lý đồng thời cho khóa/mở khóa bằng khóa bi quan `SELECT 1 FROM tai_khoan.nguoi_dung_he_thong WHERE ma_nguoi_dung = {ma} FOR UPDATE` đảm bảo trả 409 `TRANG_THAI_KHONG_HOP_LE`. Đặt lại mật khẩu nhân viên thu hồi toàn bộ refresh token trong cùng giao dịch; xóa cache quyền phòng khi khóa/mở khóa tài khoản. `QuyenPhongService` dùng `IMemoryCache` cho mô hình single-instance Render free tier; khi mở rộng multi-node cần chuyển sang `IDistributedCache` (Redis) / pub-sub invalidation | Đã chốt theo review của Vương | 2026-11-18 |

### Quyết định D07-K cho K-16, K-17, K-18, K-19, K-20, K-21

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-16 | Quét thẻ tại quầy (UC-07) kiểm `vuotGioiHanThietBi = QuyDinhNhomDto.VuotGioiHanSoThietBi(soDangCam, 1)` (coi giao mới tối thiểu là 1; SV đã cầm đủ tối đa thì `hopLe=false` với lý do `VUOT_GIOI_HAN_THIET_BI`). Tra cứu hồ sơ cá nhân (`GET /sv/toi` UC-17) kiểm `VuotGioiHanSoThietBi(soDangCam, 0)` để phản ánh đúng tính hợp lệ của trạng thái hiện tại (không báo vượt hạn khi đang giữ đủ số lượng tối đa). Việc chặn chính thức vẫn ở bước kiểm nguồn và lập phiếu | Đã thống nhất với review Vương | 2026-11-19 |
| K-17 | CORS và giới hạn tần suất auth: `Cors__AllowedOrigins` (danh sách origin cách nhau dấu phẩy, cấm `*`, dev tự động fallback `http://localhost:3000,http://localhost:5173`), `RateLimitAuth__SoYeuCau` + `RateLimitAuth__CuaSoGiay` (giới hạn theo IP chỉ áp dụng cho 4 endpoint auth nhạy cảm: nhan-vien/dang-nhap, sinh-vien/dang-nhap, lam-moi, dang-xuat; không áp dụng cho GET /auth/toi; lỗi 429 `QUA_NHIEU_YEU_CAU`). Thiếu cấu hình thì không bật limiter. Giá trị thật thuộc G7 (vẫn OPEN). `UseForwardedHeaders` và kiểm HTTPS/HSTS trên Render thuộc D12-K/D25-K | Đã thống nhất với review Vương | 2026-11-19 |
| K-18 | Gỡ `Jwt:Secret` khỏi `appsettings.json` (trái KT mục 15). Dev đặt bằng `dotnet user-secrets`, môi trường thật dùng `Jwt__Secret`; thiếu thì ứng dụng dừng khi khởi động | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-19 |
| K-19 | Thẻ hết hạn khi `hanThe` nhỏ hơn ngày lịch Việt Nam hiện tại (đúng ngày `hanThe` vẫn dùng được); nguồn ghi "Ngày hết hiệu lực của thẻ" chưa nêu rõ biên | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-19 |
| K-20 | Quét thẻ đọc `sinh_vien.sinh_vien`; MSSV chưa có dòng (chưa đăng nhập, chưa đồng bộ J8 ở D11-K) trả 404 `KHONG_TIM_THAY`. `dsBienBanChuaNop` chỉ để hiển thị (ĐX-API-24), không tạo lý do riêng; khóa vì nợ đi qua `trangThaiQuyenMuon` (J3) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-19 |
| K-21 | Ghép thông tin thẻ SV ở project Api (`LayHoSoSinhVienHandler`) theo C5; quy tắc `DieuKienMuonSinhVien` đặt trong `SinhVien.Contracts` để D06-V, D08-V dùng lại. `Program.cs` nạp thêm assembly MuonTra vào `AppDbContext` của Host (phần "bàn giao ánh xạ để Host tích hợp" của D02-V còn thiếu) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-19 |

### Quyết định D08-K cho K-22, K-23, K-24, K-25, K-26, K-27

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-22 | `IAnhStorage` và `SupabaseAnhStorage` đặt ở `Infrastructure/LuuTru`; module chỉ dùng `IAnhService`, `AnhRefDto`, `MaGiaiDoanAnh`, `MaDoiTuongAnh` ở SharedKernel. Chốt phần `IAnhStorage` của K-2 | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-20 |
| K-23 | Khóa lưu `{loai}/{yyyy}/{mm}/{uuid}`: `{loai}` là `ban-dau`, `khi-tra`, `thiet-bi` theo giai đoạn lúc tải (nguồn không định nghĩa `{loai}`); `yyyy`, `mm` theo UTC; `uuid` là `ma_anh`. Ảnh chưa gắn không lưu giai đoạn trong CSDL (CHECK `ck_anh_gan_doi_tuong`) nên khi gắn dùng tiền tố khóa để kiểm đúng giai đoạn | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-20 |
| K-24 | `GanAsync` gắn bằng một câu UPDATE có điều kiện (chưa gắn, đúng người tải [với ảnh phiếu] hoặc đối tượng thiết bị, đúng bucket, đúng tiền tố) và so số dòng; thiếu dòng nào trả 400 `DU_LIEU_KHONG_HOP_LE`; không tự mở giao dịch, caller gọi trong giao dịch của mình; tối đa 5 ảnh mỗi (đối tượng, giai đoạn) tính cả ảnh đã gắn và dùng `pg_advisory_xact_lock` chống race condition | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-20 |
| K-25 | Điểm kiểm quyền ảnh riêng tư: handler đọc phiếu/bàn giao của MuonTra (V11, V14) kiểm quyền phòng hoặc chủ phiếu trước rồi mới gọi `IAnhService.LayDsAnhKyAsync`; `AnhService` không tự kiểm quyền và chỉ ký ảnh bucket riêng tư (bỏ qua ảnh lỗi đơn lẻ và ghi log warning) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-20 |
| K-26 | Thêm `GoAnhThietBiAsync` (chỉ ảnh `THIET_BI`) phục vụ D10-N; không gỡ ảnh phiếu (NFR-07) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-20 |
| K-27 | Thiếu `Supabase:Url` hoặc `Supabase:ServiceRoleKey` không làm ứng dụng dừng khi khởi động; lỗi 500 chỉ xảy ra khi dùng Storage (khác K-18 có chủ ý để các test dựng host không cần cấu hình Supabase) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-20 |
| K-28 | `IAnhService.LayDsAnhCongKhaiAsync` cấp URL công khai dạng `{Supabase:Url}/storage/v1/object/public/{bucket}/{khoa}` cho ảnh `THIET_BI` (đóng O-D08-1) | Đã chốt theo review của Vương (nhóm đồng ý 2026-12-03) | 2026-11-20 |

### Quyết định D09-K cho K-29, K-30, K-31, K-32, K-33

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-29 | `IEmailSender` (`GuiAsync(nguoiNhan, tieuDe, noiDungHtml, ct)`) đặt ở SharedKernel; `LogEmailSender`, `HttpEmailSender`, `EmailOptions`, `AddEmailSender` ở `Infrastructure/Email`. Điều chỉnh dòng C7 (ghi `ThongBao.Application`) vì `Infrastructure` chỉ tham chiếu SharedKernel; theo tiền lệ K-22 | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-21 |
| K-30 | `IThongBaoOutbox.GhiAsync(YeuCauGhiThongBao)` ở `ThongBao.Contracts`: đúng một người nhận (SV hoặc NV), tham số mẫu, đối tượng nguồn, khóa chống trùng; yêu cầu giao dịch đang mở; ghi bằng `INSERT … ON CONFLICT (khoa_trung_lap, kenh_gui) … DO NOTHING`. Dòng `UNG_DUNG` lưu văn bản thường và `DA_GUI`; dòng `EMAIL` lưu HTML và `CHO_GUI`; tiêu đề email tra bằng `MauThongBao.TieuDe(loai)` khi gửi (D10-K). Sáu loại có mẫu; `NHAC_NHO_NV` không có (UC-18 hoãn) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-21 |
| K-30b | Khóa chống trùng với thông báo gửi nhiều người nhận phải chứa người nhận trong `{moc}` (unique index không có cột người nhận), ví dụ `NHAC_BAO_TRI:{maThietBi}:{ngay}:{maNv}`; nếu không, người nhận thứ hai bị bỏ qua lặng lẽ. Báo D16-N | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-21 |
| K-31 | Thêm `INhanVienEmailReader.LayEmailAsync` vào `TaiKhoan.Contracts` (SQL thô trong `TaiKhoan`) để `ThongBao` quyết định có tạo dòng `EMAIL` cho NV hay không (KT 10.2, 4.2) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-21 |
| K-32 | `HttpEmailSender` theo định dạng API Brevo (KT 10.3 chỉ đề xuất, nhóm chưa chốt nhà cung cấp); chưa xác minh với tài liệu hiện hành; chỉ kiểm bằng `HttpMessageHandler` giả; gate email thật là D20-K. `Email__Provider` trống = `Log`; `Http` thiếu `ApiKey`/`From` hoặc giá trị lạ làm ứng dụng dừng khi khởi động | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-21 |
| K-33 | Chưa xây cơ chế phát/nhận sự kiện miền trong tiến trình ở D09 (dòng "Sự kiện miền" của C7 ghi D09). "Xử lý trước commit" ở D09 nghĩa là ghi outbox bên trong giao dịch nghiệp vụ. `ThongBao` không phải bên nhận sự kiện của MuonTra (KT 4.2 không có cạnh `ThongBao → MuonTra`); cơ chế được làm ở task đầu tiên có bên nhận (D17-K nhận `GiuChoHetHan`) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-21 |

### Quyết định D10-K cho K-34 đến K-41

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-34 | `IJob` (`MaJob`, `TenJob`, `ChuKy`, `ChayAsync` trả số phần tử) ở SharedKernel; `BoChayLich`, `SchedulerHostedService`, `AddScheduler` ở `Infrastructure/Scheduler`; module đăng ký job bằng `AddScoped<IJob, …>` (đóng dòng OPEN "Interface của job" của C8) | Khôi duyệt (ủy quyền) | 2026-11-22 |
| K-35 | Bộ chạy mở giao dịch giữ khóa `pg_try_advisory_xact_lock` rồi gọi job (KT 9.1); khóa = 8 byte đầu SHA-256 của `QuanLyMuonTra.Job:{TenJob}`; dung sai nhịp 5 giây; ghi nhận lần chạy khi hoàn tất thành công hoặc khi trượt khóa (Vương review: tránh double-run đa instance); lỗi tức thời cho phép retry nhịp kế tiếp; cảnh báo trễ quá 5 phút; job chạy tuần tự trong tick | Khôi duyệt (ủy quyền); hoàn thiện theo review Vương | 2026-11-22 |
| K-36 | `Scheduler__Bat=true` mới đăng ký bộ chạy lịch, mặc định tắt (tránh chạy trong các host test `WebApplicationFactory`); D12-K đặt `true` trên Render, D12-K/D24-K kiểm | Khôi duyệt (ủy quyền) | 2026-11-22 |
| K-37 | Thêm `Microsoft.Extensions.Hosting.Abstractions` 9.0.4 vào `Infrastructure` | Khôi duyệt (ủy quyền) | 2026-11-22 |
| K-38 | Lịch thử lại J7: 5 lần thử tổng cộng; sau lần lỗi 1–4 chờ 1, 5, 15, 60 phút; lần lỗi thứ 5 → `LOI_VINH_VIEN` (`LichGuiLaiEmail`) | Khôi duyệt (ủy quyền) | 2026-11-22 |
| K-39 (G4) | Chiếm dòng bằng UPDATE có điều kiện (`DANG_GUI`, `so_lan_thu`+1, `lan_thu_cuoi`) và commit ngay; gửi ngoài giao dịch DB; ghi kết quả bằng UPDATE có điều kiện (`DA_GUI`/`LOI`/`LOI_VINH_VIEN`). Hạn giữ quyền xử lý 5 phút; đầu mỗi lần chạy, dòng `DANG_GUI` quá hạn chuyển `LOI` (hoặc `LOI_VINH_VIEN` khi đã đủ 5 lần). Chấp nhận gửi lặp (at-least-once). Bao bọc đọc địa chỉ trong try-catch chống sập batch; bổ sung COALESCE và ELSE trong điều kiện chọn retry. Không đổi schema | Khôi duyệt (ủy quyền); hoàn thiện theo review Vương | 2026-11-22 |
| K-40 | `ISinhVienEmailReader` (`SinhVien.Contracts`) + `SinhVienEmailReader` (SQL thô đọc `sinh_vien.sinh_vien.email`) theo mẫu K-31 | Khôi duyệt (ủy quyền) | 2026-11-22 |
| K-41 | `GuiEmailJob` ở `ThongBao/Application`, đăng ký `AddScoped<IJob, GuiEmailJob>`; mở scope riêng và tự commit từng câu lệnh (không ghi bằng giao dịch giữ khóa của bộ chạy); tối đa 50 dòng/lần; ghi kết quả bằng `CancellationToken.None`; người nhận không còn email → `LOI_VINH_VIEN` ngay; hủy bởi tắt ứng dụng giữa lúc gửi để dòng ở `DANG_GUI` chờ phục hồi | Khôi duyệt (ủy quyền) | 2026-11-22 |

### Quyết định D11-K cho K-42 đến K-47

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-42 | `IQuyenMuonService` ở `SinhVien.Contracts`: `KhoaAsync(string maSv, CancellationToken ct)` và `MoKhoaAsync(string maSv, CancellationToken ct)` trả `KetQuaDoiQuyenMuon(TrangThaiTruoc, TrangThaiSau)` kèm `DaThayDoi`; hằng `MaTrangThaiQuyenMuon`. Hiện thực `QuyenMuonService` ở `SinhVien/Infrastructure`. Yêu cầu giao dịch đang mở (ném `InvalidOperationException` nếu không). Đổi thật thì ghi nhật ký `SUA` trên `sinh_vien.sinh_vien` (trước/sau) qua `IAuditLogger`. Port không đọc biên bản hay phiếu; ViPham quyết định điều kiện khóa/mở | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-23 |
| K-43 | `KhoaAsync` chỉ đổi `BINH_THUONG` → `TAM_KHOA`; `MoKhoaAsync` chỉ đổi `TAM_KHOA` → `BINH_THUONG`, bằng cập nhật có điều kiện. Trạng thái khác (gồm `CAM_MUON_DAI_HAN`) không phải lỗi: trả trước = sau, không ghi nhật ký. SV không tồn tại: `LoiNghiepVuException` `KHONG_TIM_THAY`. Lệch dòng "Lỗi" của bảng C4 (`TRANG_THAI_KHONG_HOP_LE`) có chủ ý, vì lập biên bản khi SV đã `TAM_KHOA` vẫn phải thành công (BR-66; KT 8.6: J3 không đổi nếu đã `TAM_KHOA` hoặc `CAM_MUON_DAI_HAN`) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-23 |
| K-44 | `ISchoolDirectory` thêm `LayTheoMssvAsync`, `LayThayDoiTuAsync` (K-10, KT 7.1). `SinhVienTruongDto` thêm hai tham số cuối mặc định null: `TenNhom`, `CapNhatLuc` (`XacThucAsync` để null). `MockSchoolDirectory` đọc `truong_gia_lap`, không đọc `mat_khau_bam` ở hai phương thức mới | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-23 |
| K-45 | Mốc J8: kéo `cap_nhat_luc` lớn hơn mốc, sắp theo `cap_nhat_luc, ma_sv`, không giới hạn số dòng. Mốc mới = lớn nhất của các bản ghi thành công trong lô (điều chỉnh theo review của Vương: tránh kẹt mốc vô hạn/Watermark Starvation khi có bản ghi lỗi; mốc tiến theo bản ghi an toàn). Mốc rỗng = kéo tất cả. Tách upsert nhóm duy nhất (`DistinctBy`) giảm bão round-trip mạng. Bản ghi thiếu `CapNhatLuc` được bắt và bỏ qua an toàn. Giới hạn đã biết: trigger phía trường dùng `now()` là giờ bắt đầu giao dịch nên giao dịch của trường bắt đầu trước mốc nhưng commit sau có thể bị bỏ sót (chỉ là mô phỏng); đổi tên nhóm ở trường mà không có SV đổi thì J8 không kéo | Khôi hoàn thiện theo review Vương | 2026-11-23 |
| K-46 | `DongBoSinhVienJob` (J8, mã `J8`, chu kỳ 30 phút) ở `SinhVien/Application`, đăng ký `AddScoped<IJob, DongBoSinhVienJob>`; dùng `DbContext` của scope bộ chạy (cùng giao dịch giữ khóa). Dùng savepoint cho từng SV khi có giao dịch; SV lỗi được log cảnh báo, các SV khác vẫn ghi, mốc giữ nguyên. J8 không ghi nhật ký kiểm toán (không thuộc danh sách KT 12.1) và không dùng `IClock`. J8 không ghi `trang_thai_quyen_muon` | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-23 |
| K-47 | J8 upsert nhóm bằng `ON CONFLICT (ma_nhom) DO UPDATE` khi tên đổi, tên lấy từ port. `XacThucSinhVien` giữ nguyên. Đính chính K-10: câu K-10 "không upsert `nhom_sinh_vien`" chưa khớp code, vì đăng nhập SV hiện có `INSERT INTO sinh_vien.nhom_sinh_vien ... ON CONFLICT DO NOTHING` (có test `UC19_SinhVienCoNhomMoi...`) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-23 |

### Quyết định D12-K cho K-48 đến K-55

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-48 | J9 đặt ở `Infrastructure/LuuTru/DonAnhMoCoJob.cs`; mã `J9`, tên `DonAnhMoCo`, chu kỳ 1 ngày. Chạy trong giao dịch của bộ chạy (như J8/K-46), bắt buộc có giao dịch mở. Chọn tối đa 200 dòng `doi_tuong_id IS NULL AND thoi_diem < now − 24h` bằng `FOR UPDATE SKIP LOCKED`, xóa object Storage trước, xóa dòng sau. Lỗi Storage của một dòng: ghi cảnh báo, giữ dòng, thử lại lần sau. Không ghi nhật ký kiểm toán (như K-46; KT 12.1 không liệt kê xóa ảnh mồ côi) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-24 |
| K-49 | `backend/Dockerfile` dùng image `9.0` (không `10.0` như KT 16.1/CV 18.2), sửa 2 dòng `10.0 → 9.0` trong KT 16.1 và CV 18.2. Không build image ở máy (Q4: không dùng Docker Desktop); lần build đầu tiên là trên Render | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-24 |
| K-50 | `Program.cs` đọc biến `PORT` (Render cấp) → `UseUrls("http://0.0.0.0:{PORT}")`; sai định dạng thì dừng khi khởi động | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-24 |
| K-51 | `render.yaml` ở gốc repo, `runtime: docker`, `branch: develop`, `autoDeploy: false` (deploy tay lần đầu, sau khi migration xong); đổi sang tự triển khai theo CI ở D25-K. Biến bí mật `sync: false` | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-24 |
| K-52 | Gói migration nền = workflow `backend-migrate.yml` chạy `schema.sql` bằng `psql` trên CSDL trống (tự bỏ qua nếu đã có schema). Không tạo migration EF/`efbundle` ở D12 | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-24 |
| K-53 | Supabase: dự án #1 dùng chung dev+test (đang dùng); dự án #2 = triển khai thử/prod | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-24 |
| K-54 | Thêm test manifest ↔ `openapi.yaml` đọc YAML bằng `Regex`, không thêm package | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-24 |
| K-55 | Lần triển khai đầu: `Email__Provider=Log`, `Scheduler__Bat=true`, `Cors__AllowedOrigins=http://localhost:3000` (tạm), không đặt giới hạn tần suất auth | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-24 |

### Quyết định D13-K cho K-56 đến K-60

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-56 | D13-K **không sửa mã**, chỉ tạo tài liệu rà soát và bàn giao; lỗi ghi vào danh sách DF-xx kèm chủ sở hữu | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-25 |
| K-57 | Hồ sơ rà soát và bàn giao đặt tại `backend/docs/05-delivery/D13-K-ra-soat-nen-tang-va-ban-giao-vipham.md` | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-25 |
| K-58 | Trong sổ C0, G1 và G2 trước đây ghi bổ sung **"ĐỀ XUẤT phương án trong D08-V mục 8 / D09-V mục 3 — CHỜ NHÓM XÁC NHẬN"**, giữ OPEN. **Cập nhật 2026-12-03:** nhóm đã xác nhận chốt G1 và G2 theo phương án A | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-25 |
| K-59 | Việc `XuLyLoiToanCuc` chưa ánh xạ `NghiepVuException` (DF-03): **ghi nhận ở D13-K, sửa ở đầu D14-K kèm 1 test** | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-25 |
| K-60 | Sửa kiểu hợp đồng DTO/event còn lệch DDL (`DangKyChoDto.MaDangKy`, `GiuChoHetHanEvent.MaDangKy` từ `Guid` sang `string`; phần `PhieuMuonDto`/`ChiTietPhieuMuonDto`/`IPhieuMuonReader` đã được đồng bộ trong D11-V PR #59) do **Vương** thực hiện; Khôi không sửa hộ (kế hoạch mục 4: thay hợp đồng do owner chủ trì) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-25 |
| K-61 | Ánh xạ EF của ViPham dùng tên `BanGhiViPham`, `BienBanViPham`, `ChiTietBienBan` (tránh trùng namespace `ViPham`); không khai báo FK (DDL giữ FK, tránh EF sinh chỉ mục FK ngoài DDL); không ánh xạ `chi_tiet_bien_ban.bien_ban_da_huy` (trigger quản lý); chưa `IAuditable`, chưa khai báo mặc định/cách sinh mã — D15-K quyết khi cần ghi | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-26 |
| K-62 | Danh sách biên bản/vi phạm dùng SQL đọc (`Database.SqlQuery`) theo mẫu hiện có; SV của biên bản lấy qua `muon_tra.phieu_muon.ma_sv`; phạm vi phòng NV = phiếu có ít nhất một thiết bị thuộc phòng được cấp; chi tiết lấy bằng truy vấn riêng để JOIN không nhân khoản tiền; JOIN chỉ đọc sang `muon_tra`/`danh_muc` theo tiền lệ `PhieuMuonTruyVan.DongPhieuTheoPhong` | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-26 |
| K-63 | Đề xuất biên bản chỉ xét thiết bị đã có kết quả kiểm tra (thiết bị chưa có kết quả bị bỏ qua; nhánh chưa trả quá 30 ngày đi qua `POST` ở D15-K), nên không cần `IClock` (thay ghi chú D13-K). `TRA_TRE` dùng `ngayGioTraThucTe`; `HU_HONG` cho cả `HU_HONG` và `THIEU_PHU_KIEN`; `MAT` không kèm `TRA_TRE` | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-26 |
| K-64 | OPEN, giao D15-K: đề xuất chưa loại khoản đã nằm trong biên bản chưa hủy (OpenAPI không nêu); chặn trùng thực hiện ở `POST` bằng chỉ mục `ux_ctbb_khoan` | OPEN — chờ D15-K | 2026-11-26 |
| K-65 | Không thay `BienBanPhieuTruyVan.cs` của MuonTra trong D14-K (D13-K mục 8.2 đề nghị nhưng file thuộc Vương, đang chạy đúng, kế hoạch D14-K không yêu cầu) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-26 |

| K-66 | `dsLyDoConKhoa[].maLoi` của `quayXacNhanNhanDuThietBi` dùng `SV_BI_KHOA_QUYEN_MUON` cho cả ba lý do (cấm dài hạn, còn biên bản chưa nộp, còn thiết bị chưa trả của phiếu quá hạn), phân biệt bằng `thongDiep` (schema `LyDo` bắt buộc `maLoi` thuộc enum, mô tả trường lại ghi "không dùng mã lỗi") | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-28 |

| K-67 | "Thiết bị chưa trả của phiếu quá hạn" (ĐX-KT-14) đếm bằng SQL đọc trong ViPham (`chi_tiet_phieu_muon` JOIN `phieu_muon`, `trang_thai='QUA_HAN'`, `ket_qua_kiem_tra IS NULL`) theo tiền lệ K-62; không sửa `IPhieuMuonReader` (thuộc Vương) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-28 |

| K-68 | Bốn thao tác D16-K không phát sinh `XUNG_DOT_CAP_NHAT`: khóa dòng SV trước, `UPDATE` có điều kiện; bên thua nhận `TRANG_THAI_KHONG_HOP_LE` (409); không dùng xmin | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-28 |

| K-69 | Điều chỉnh biên bản: khoản không có trong biên bản, khoản trùng, `loaiViPham` lạ, `soTien` < 0 hoặc > 99.999.999.999.999 (`numeric(14,0)`), tổng mới vượt trần → 400 `DU_LIEU_KHONG_HOP_LE` | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-28 |

| K-70 | `da-nop` giới hạn theo phòng (403 `PHONG_CHUA_CAP_QUYEN`); `xac-nhan-nhan-du-thiet-bi` không giới hạn phòng (ĐX-PQ-11) và không ghi nhật ký riêng (chỉ nhật ký `SUA` của `QuyenMuonService` khi mở); trạng thái `BINH_THUONG` trả `daMoKhoa=false`, `dsLyDoConKhoa=[]` | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-28 |

| K-71 | Hủy biên bản không sửa `vi_pham.vi_pham` và không hoàn tác trạng thái thiết bị đã `DA_BAO_MAT` (ĐX-PQ-09 không quy định tác động lên số lần vi phạm) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-28 |

| K-72 | Cơ chế sự kiện miền (đóng K-33): `IXuLySuKien<TSuKien>` và `IBoPhatSuKien` ở `SharedKernel`; `BoPhatSuKien` ở `Infrastructure` (Scoped, đồng bộ). Phát bắt buộc trong giao dịch đang mở (thiếu → `InvalidOperationException`); gọi tuần tự mọi bộ xử lý đã đăng ký; lỗi bộ xử lý nổi lên để hoàn tác cả giao dịch; không dùng mediator/bus (KT-16) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-29 |

| K-73 | Hình dạng mới của `GiuChoHetHanEvent(string MaSv, string? MaYeuCau, string? MaDangKy, DateTimeOffset ThoiDiemHetHan)`, đúng một trong hai mã có giá trị (khớp `ck_vp_dung_mot_chung_tu`); bỏ `MaPhong`, `MaLoai`; gộp K-60 (kiểu `string`). Vương sửa theo kế hoạch mục 4 | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-29 |

| K-74 | Bộ nhận `GhiViPhamKhongDenNhanHandler`: `INSERT … ON CONFLICT DO NOTHING` (idempotent theo `ux_vp_yeu_cau`, `ux_vp_dang_ky`); không khóa dòng SV (giữ thứ tự khóa SV → cặp, KT 8.2); không đổi quyền mượn; `thoi_diem_ghi_nhan = IClock.UtcNow`; `hoc_ky` lấy từ `sinh_vien`; nhật ký `GHI_VI_PHAM_KHONG_DEN_NHAN` chỉ khi chèn được dòng mới | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-29 |

| K-75 | J3 `KhoaQuyenMuonJob`: phiếu quá hạn = `QUA_HAN` còn thiết bị chưa có kết quả (ĐX-KT-14); khóa khi `SoNgayTre(hạn trả sớm nhất) > soNgayKhoa` (CV 9.2); biên bản `CHUA_NOP` tính toàn hệ thống; chỉ xét SV `BINH_THUONG`; khóa dòng SV rồi kiểm lại trước `KhoaAsync`; savepoint theo SV. Không gửi thông báo khi ghi không đến nhận hay khi J3 khóa (UC-17 không nêu; BR-75 "phát sinh vi phạm" chưa nói rõ cho không đến nhận) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-29 |

| K-76 | Kiểm thử tương tranh/phạm vi ViPham (D18-K) dùng dữ liệu **commit thật** với tiền tố `KT18-SV-`, `KT18-TB-`, `PM-999990-`, dọn bằng `DELETE` theo tiền tố ở đầu và cuối mỗi test; dữ liệu nền cố định (2 phòng, 1 loại, 1 khung phạt, 3 nhân viên, 1 quản trị, gán phòng) tạo idempotent với GUID `…0000000d18xx` và **không xóa** vì `nhat_ky_he_thong` append-only và có FK tới `nguoi_dung_he_thong`; test chạy tuần tự (`DisableTestParallelization`) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-30 |

| K-77 | Với cặp có hai kết cục hợp lệ (nộp×hủy, điều chỉnh×nộp, lập mới×nộp cũ, J3×nộp), test khẳng định **bất biến cuối** và số dòng nhật ký khớp bên thắng, không ấn định thứ tự thắng; mọi lỗi thua phải là `TRANG_THAI_KHONG_HOP_LE` (409) theo K-68, mọi `PostgresException` lọt ra là lỗi | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-30 |

| K-78 | Test J3×ghi nhận nộp có tiền điều kiện: fail nếu DB có sinh viên ngoài bộ thử thuộc diện J3 khóa (J3 quét toàn DB, commit sẽ đổi dữ liệu dùng chung) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-30 |

| K-79 | D19-K chỉ thêm kiểm thử tích hợp và tài liệu, không sửa mã production; lỗi phát hiện trong mã của người khác ghi `DF-xx` kèm cách tái hiện và báo chủ sở hữu, không sửa hộ | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-30 |

| K-80 | Kiểm thử tích hợp D19-K dùng lại dữ liệu D14-V của Vương; ca chuẩn 240.000 dùng `PM-261126-914002` (T5 50.000/ngày phòng P1 + T6 30.000/ngày phòng P2, trả `2026-11-29 03:00Z` so với hạn `2026-11-26 09:00Z` ⇒ 3 ngày lịch) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-30 |

| K-81 | Trạng thái phiếu `QUA_HAN` trong kiểm thử D19-K đặt bằng SQL vì J2 (D17-V) chưa có; không coi là đã kiểm J2 hay J2 phối hợp J3 | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-30 |

| K-82 | Test D19-K chạy trong giao dịch rollback cuối test qua `MoiTruongTichHopMuonTra`; riêng test hoàn tác đồng bộ dùng dữ liệu commit tách riêng (`D19-SV-HOANTAC`, `D19-TB-T*`, `PM-261126-919001`, `NvD19`), giữ nền bằng `ON CONFLICT DO NOTHING` (không xóa `nguoi_dung_he_thong`/`sinh_vien` theo K-76), chỉ xóa dữ liệu nghiệp vụ động bằng `XoaDuLieuDongD19` | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-30 |

| K-83 | Mốc báo mất kiểm bằng luồng thật ở hai ngày biên: `2026-12-26 03:00Z` (đúng 30 ngày lịch VN ⇒ 409 `TRANG_THAI_KHONG_HOP_LE`) và `2026-12-27 03:00Z` (31 ngày ⇒ lập được, MAT qua `IPortGhiNhanMat` thật) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-11-30 |

### Quyết định D20-K cho K-84 đến K-88

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-84 | Nhà cung cấp email thử: **Brevo** (K-32/KT 10.3 đã dự kiến; `HttpEmailSender` đã gọi đúng API; đối chiếu tài liệu Brevo ngày 02/12/2026: endpoint, header `api-key`, body khớp `HttpEmailSender`) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-12-02 |
| K-85 | Hộp thư thử là địa chỉ do thành viên/nhóm kiểm soát, **không** dùng email sinh viên thật; khóa API, địa chỉ gửi, hộp thư nhận chỉ để trong `user-secrets`, không vào Git/tài liệu (G7) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-12-02 |
| K-86 | "Dừng tiến trình" ở D20-K = hủy token **trước/sau** lúc gửi (trạng thái dòng sau đó giống hệt khi tiến trình bị tắt); tắt tiến trình thật + hai instance để D24-K | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-12-02 |
| K-87 | Kiểm email thật bằng **test có điều kiện cấu hình** (`CoEmailThatFact`, bỏ qua khi thiếu secrets `EmailThat:*`), không bật scheduler trên DB chung | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-12-02 |
| K-88 | Rà ViPham ↔ OpenAPI = rà tĩnh + chạy test hiện có; **không** thêm endpoint, không đổi `openapi.yaml`, `C0-manifest-operation.csv` hay mã production (YAGNI) | Đã chốt (nhóm đồng ý 2026-12-03) | 2026-12-02 |

### Quyết định D21-K cho K-89 đến K-93 và vấn đề V-1

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-89 | Ma trận phân quyền sinh tự động từ `openapi.yaml` × metadata `EndpointDataSource` thực (không dùng danh sách tay), gồm kiểm tĩnh (không DB) và kiểm HTTP (DB thật) | Đã duyệt | 2026-12-03 |
| K-90 | Thao tác `CHUA_CAI` ghi nhận `BLOCKED`, không fail test và không giả đạt (nhất quán K-88) | Đã duyệt | 2026-12-03 |
| K-91 | Probe "đúng vai trò" dùng ID ngẫu nhiên (GUID) và body `{}` để không tạo/sửa dữ liệu thật; chỉ khẳng định không bị cổng phân quyền chặn (`CHUA_XAC_THUC`, `KHONG_DU_QUYEN`, `TAI_KHOAN_BI_KHOA`). Mã 5xx chỉ ghi nhận, không assert | Đã duyệt | 2026-12-03 |
| K-92 | Chủ dữ liệu/phòng qua HTTP kiểm trên 2 thao tác đọc chi tiết phiếu (`GET /api/v1/sv/phieu-muon/{ma}`, `GET /api/v1/quay/phieu-muon/{ma}`) bằng fixture K-76; các thao tác còn lại dựa test mức handler/nhóm ViPham hiện có và ghi rõ "chưa kiểm HTTP" | Đã duyệt | 2026-12-03 |
| K-93 | Không sửa mã production nếu ma trận không phát hiện lỗi chính sách | Đã duyệt | 2026-12-03 |
| V-1 | 33/88 thao tác (DanhMuc/QuyDinh/BaoTri/BaoCao) trước đó chưa có endpoint HTTP nên `BLOCKED` ở lượt chạy đầu D21-K. Đã đóng sau khi Lợi hoàn thiện 4 file `*Endpoints.cs` trên `feature/map-33-endpoints`, Khôi nối `Program.cs`, sửa route `POST /api/v1/quay/bao-tri` và kiểm tra lại đạt 88/88 | Đã đóng | 2026-12-03 |
| K-94 | Không thêm Serilog trong D22-K; ghi nhận KT 14/CV 15 (Serilog JSON, traceId, mã người dùng) lệch với mã (logging mặc định của .NET) là mục OPEN cho nhóm | Đã duyệt | 2026-12-04 |
| K-95 | Hạ `Microsoft.EntityFrameworkCore.Database.Command` xuống `Warning` trong `appsettings.json` để log không in câu SQL; bật lại ở cấu hình cục bộ khi debug | Đã duyệt | 2026-12-04 |
| K-96 | Giữ `LogEmailSender` in nội dung email ở chế độ `Log` (K-29, K-55); rủi ro: môi trường dùng `Email__Provider=Log` in nội dung email ra stdout, lệch KT 14/CV 15; khắc phục bằng `Email__Provider=Http` ở D25-K | Đã duyệt | 2026-12-04 |
| K-97 | Test role `app_backend` dùng `SET LOCAL ROLE app_backend`; nếu không SET được thì thất bại với thông điệp BLOCKED (không giả đạt); chỉ `GRANT app_backend TO <role test>` trên môi trường test | Đã duyệt | 2026-12-04 |
| K-98 | Thiếu nhật ký ở `CapNhatQuyDinhMuonHandler` ghi là DF-D22-K-01, owner Lợi; Khôi không sửa module QuyDinh; test tái hiện đặt `Skip` đến khi sửa. Đã đóng sau D29-N (PR #166): `QuyDinhMuon` triển khai `IAuditable` và bỏ `Skip` trên `QuyDinhMuonNhatKyTests` | Đã đóng | 2026-12-11 |
| K-99 | Không viết thêm test hoàn tác-khi-nhật-ký-lỗi cho từng handler; dùng test của cơ chế dùng chung | Đã duyệt | 2026-12-04 |

### Quyết định D22-K cho K-94 đến K-99

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-94 | Không thêm Serilog trong D22-K; ghi nhận KT 14/CV 15 (Serilog JSON, traceId, mã người dùng) lệch với mã (logging mặc định của .NET) là mục OPEN cho nhóm | Đã duyệt | 2026-12-04 |
| K-95 | Hạ `Microsoft.EntityFrameworkCore.Database.Command` xuống `Warning` trong `appsettings.json` để log không in câu SQL; bật lại ở cấu hình cục bộ khi debug | Đã duyệt | 2026-12-04 |
| K-96 | Giữ `LogEmailSender` in nội dung email ở chế độ `Log` (K-29, K-55); rủi ro: môi trường dùng `Email__Provider=Log` in nội dung email ra stdout, lệch KT 14/CV 15; khắc phục bằng `Email__Provider=Http` ở D25-K | Đã duyệt | 2026-12-04 |
| K-97 | Test role `app_backend` dùng `SET LOCAL ROLE app_backend`; nếu không SET được thì thất bại với thông điệp BLOCKED (không giả đạt); chỉ `GRANT app_backend TO <role test>` trên môi trường test | Đã duyệt | 2026-12-04 |
| K-98 | Thiếu nhật ký ở `CapNhatQuyDinhMuonHandler` ghi là DF-D22-K-01, owner Lợi; Khôi không sửa module QuyDinh; test tái hiện đặt `Skip` đến khi sửa. Đã đóng sau D29-N (PR #166): `QuyDinhMuon` triển khai `IAuditable` và bỏ `Skip` trên `QuyDinhMuonNhatKyTests` | Đã đóng | 2026-12-11 |
| K-99 | Không viết thêm test hoàn tác-khi-nhật-ký-lỗi cho từng handler; dùng test của cơ chế dùng chung | Đã duyệt | 2026-12-04 |

### Quyết định D23-K cho K-100 đến K-103

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-100 | Thu hồi toàn bộ refresh token còn hiệu lực khi QT mở khóa NV (cùng giao dịch); chỉ áp dụng sau khi test tái hiện DF-D23-K-01 FAIL | Đã duyệt | 2026-12-05 |
| K-101 | Không sửa bộ nhớ đệm quyền phòng; rủi ro đọc-cũ-ghi-sau-khi-xóa tối đa 30 giây trên một instance được ghi nhận | Đã duyệt | 2026-12-05 |
| K-102 | Không thêm test J9-đua-gắn-ảnh ở mức nghiệp vụ; dùng test NFR06_J9_* và NFR07_J9_* sẵn có | Đã duyệt | 2026-12-05 |
| K-103 | Test URL ký hết hạn dùng TTL 3 giây, chờ 6 giây, không GET URL ngắn hạn trước khi hết hạn; đối chứng bằng URL mới 10 phút | Đã duyệt | 2026-12-05 |

### Quyết định D24-K cho K-104 đến K-109

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-104 | Kiểm chín job ở mức hệ thống bằng job giả mang metadata thật (mã J1–J9, chu kỳ KT 9.2), tên job thêm tiền tố `D24K-` để khóa tư vấn không đụng job thật; hành vi nghiệp vụ từng job dùng test sẵn có; test riêng đối chiếu danh sách job thật của host với KT 9.2 | Đã duyệt | 2026-12-06 |
| K-105 | Không sửa mã production (BoChayLich, SchedulerHostedService, các job) trừ khi test D24-K tái hiện lỗi | Đã duyệt | 2026-12-06 |
| K-106 | Smoke tiến trình thật (hai `dotnet run`, tắt cưỡng bức, khởi động lại) chạy trên CSDL dùng chung dev+test (K-53) trong cửa sổ ≤ 10 phút, báo nhóm trước, `Email__Provider=Log`, không đặt khóa Supabase; ngoại lệ có giới hạn của K-87 | Đã duyệt | 2026-12-06 |
| K-107 | Workflow keep-awake theo KT 16.6, chỉnh nhỏ: lệch phút `7-57/10` và in mã HTTP/thời gian (`-w`); giữ `\|\| true` | Đã duyệt | 2026-12-06 |
| K-108 | Ghi nhận không sửa: cảnh báo trễ dựa mốc trong bộ nhớ nên không báo thời gian dịch vụ ngủ/tắt | Đã duyệt | 2026-12-06 |
| K-109 | EXPLAIN `ix_tb_gui_cho`: chỉ đo và ghi, không thêm chỉ mục; `Execution Time` ≥ 100 ms thì ghi OPEN cho nhóm | Đã duyệt | 2026-12-06 |

### Quyết định D25-K cho K-110 đến K-118

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-110 | Render theo dõi `main`; phát hành qua PR `develop → main` bằng merge commit, giữ nhánh `develop`; thay nhánh theo dõi của K-51 và xử lý R8 của D24-K | Khôi duyệt đề xuất; chờ nhóm xác nhận tại họp D25 | 2026-12-06 |
| K-111 | `render.yaml` dùng `autoDeployTrigger: checksPass` thay `autoDeploy: false` của K-51; xác nhận CI xanh trên `develop` trước khi bật trên Render | Khôi duyệt đề xuất; chờ nhóm xác nhận tại họp D25 | 2026-12-06 |
| K-112 | Giữ cổng migration chạy tay `backend-migrate.yml` theo K-52; kiểm `prod` tự bỏ qua khi đã có schema. Chặn thay đổi lược đồ trên prod đến khi có đường nâng cấp D27-K và áp dụng trước khi merge `main` | Khôi duyệt đề xuất; chờ nhóm xác nhận tại họp D25 | 2026-12-06 |
| K-113 | Hoãn bước xuất `openapi.json` trong CI đến D27-V/D27-N | Đã chốt (nhóm xác nhận) | 2026-12-06 |
| K-114 | Giữ `Email__Provider=Log` đến khi xác nhận mọi địa chỉ email prod do nhóm kiểm soát theo K-85; sau đó dùng `Http` với `Email__ApiKey` và `Email__From` đặt qua Render (`sync: false`) | OPEN — Khôi xác minh người nhận và cấu hình Brevo; chờ nhóm xác nhận tại họp D25 | 2026-12-06 |
| K-115 | Giữ CORS theo K-55 đến khi có origin production Vercel chính xác; khi có origin, chỉ cho phép origin đó, bỏ localhost và từ chối preview | OPEN — Thịnh cung cấp origin production; chờ nhóm xác nhận tại họp D25 | 2026-12-06 |
| K-116 | Đặt `RateLimitAuth__SoYeuCau=30`, `RateLimitAuth__CuaSoGiay=60` và `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` để dùng HTTPS và IP máy khách sau proxy Render | Khôi duyệt đề xuất; chờ nhóm xác nhận tại họp D25 | 2026-12-06 |
| K-117 | Kiểm tra `/usr/share/zoneinfo/Asia/Ho_Chi_Minh` ở giai đoạn `runtime`; dừng build nếu thiếu tệp múi giờ | Khôi duyệt đề xuất; chờ nhóm xác nhận tại họp D25 | 2026-12-06 |
| K-118 | Giữ cấu hình CI dùng PostgreSQL 16 container khi thiếu secret `ConnectionStrings__Test`; nếu secret trỏ về Supabase dùng chung, ghi nhận rủi ro chạy test đồng thời | Khôi duyệt đề xuất; chờ nhóm xác nhận tại họp D25 | 2026-12-06 |

## 5. Mâu thuẫn giữa các nguồn đã phát hiện

| # | Nội dung | Nguồn A | Nguồn B | Cách xử lý |
|---|---|---|---|---|
| M1 | Phiên bản .NET | KT-13, CV 2.1: .NET 10 (đã sửa); Dockerfile 16.1 và CV 18.2: 10.0 (chưa sửa) | Hai README: .NET 8 (đã sửa); nhóm: .NET 9 | Theo quyết định nhóm (Q2); Dockerfile còn lệch (K-5) |
| M2 | Số UC | README gốc và `backend/docs/README.md`: 19 UC | SRS và `Usecase.md`: 24 UC (17 UC thuộc giai đoạn 1 theo KT 1.2) | Sửa hai README thành 24 là tùy chọn (nhóm E ở file đồng bộ); phạm vi giai đoạn 1 vẫn là 17 |
| M3 | Môi trường dev và kiểm thử | KT 15, 17, CV 16, 17: Docker Compose, Testcontainers (đã sửa) | Nhóm: Supabase, không Docker | Theo Q4, Q5; bố trí dự án còn OPEN (K-1) |
| M4 | Nhánh nền | CV 18.3: tách từ `main` (đã sửa) | Nhóm: nhánh nền `develop` | Theo quyết định nhóm (Q3) |
| M5 | Công cụ migration | KT 5.7/16.4, CV 7.4/18.1, DatabaseDesign 13.1, đầu schema.sql mô tả EF Core migration bundle | K-52 (không EF migration), K-125 (bundle SQL) | Theo K-125. Đã sửa KT, CV; DatabaseDesign 13.1 và chú thích đầu `schema.sql` giữ nguyên để không đổi hash nền — ghi nhận là chưa đồng bộ, nhóm quyết định có đổi hay không |

### Quyết định D26-K cho K-119 đến K-124

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-119 | Trong cửa sổ tải chỉ quan sát chỉ đọc: probe nhẹ ≤ 1 request/10 giây tới `/health` và `/health/ready`, đọc log/số liệu dashboard, truy vấn đọc `pg_stat_activity` tối đa 1 lần/2 phút; không chạy k6, không gọi API nghiệp vụ, không chạy `dotnet test` nối DB prod, không deploy, không merge vào `main` | Khôi duyệt đề xuất | 2026-12-08 |
| K-120 | Chỉ sửa mã khi đủ: có dấu hiệu lặp lại hoặc trùng thời điểm với p95 vượt 1,5 s; nguyên nhân trong phạm vi Khôi sở hữu; sửa tối thiểu không đổi nghiệp vụ, hợp đồng API, lược đồ. Không đủ thì không sửa mã production và ghi hạn chế gói miễn phí theo KT 13 | Khôi duyệt đề xuất | 2026-12-08 |
| K-121 | Giữ nguyên giới hạn tần suất auth, bước băm mật khẩu, kiểm tra trạng thái tài khoản mỗi request và scheduler; nếu số đo chỉ vào các lớp này thì ghi OPEN cho nhóm quyết định | Khôi duyệt đề xuất | 2026-12-08 |
| K-122 | Bản sửa ở nhánh riêng, PR vào `develop` có CI xanh và 1 review; không merge `develop → main` ở D26; image do Render dựng khi K27 publish nên ghi OPEN; thay đổi pool nếu có chỉ áp dụng cùng K27 | Khôi duyệt đề xuất | 2026-12-08 |
| K-123 | Số đo D26 là baseline của candidate K25; bản sửa ghi "CHƯA KIỂM CHỨNG trên bản triển khai — chờ V28"; D26 không kết luận NFR-03 | Khôi duyệt đề xuất | 2026-12-08 |
| K-124 | `UPPER(ma_sv)` ở `HoSoSinhVienReader` và `BienBanChuaNopReader`: chỉ đo EXPLAIN trên Supabase #1 và ghi OPEN; không thêm chỉ mục, không đổi cách so khớp mã (K-112, K-109) | Khôi duyệt đề xuất | 2026-12-08 |

### Quyết định D27-K cho K-125 đến K-131

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-125 | "Bundle" là ứng dụng console `QuanLyMuonTra.Migrator` (`backend/src/QuanLyMuonTra.Migrator/`). Giao diện dòng lệnh giống `efbundle`: `QuanLyMuonTra.Migrator [<phien_ban>] --connection <chuoi_npgsql>`. Phát hành bằng `dotnet publish`. **Không** dùng EF migrations/`dotnet ef` | Khôi duyệt đề xuất; chờ nhóm xác nhận khi review PR | 2026-12-09 |
| K-126 | Phiên bản `0001_nen` dùng trực tiếp `docs/03-database/schema.sql`. Bundle bỏ `BEGIN` và `COMMIT` bao ngoài của tệp nền. Tệp `backend/db/migrations/NNNN_mo-ta.sql` từ `0002` chỉ tiến và không chứa lệnh điều khiển giao dịch. Bundle thực thi từng tệp và ghi lịch sử trong cùng một giao dịch. Bảng mới phải `GRANT`, bật RLS và thêm policy cho `app_backend` (DatabaseDesign 13.1). Giữ nguyên tệp đã gộp (CV 18.3). | Khôi duyệt đề xuất; chờ nhóm xác nhận khi review PR | 2026-12-09 |
| K-127 | Lịch sử áp dụng nằm trong `public.lich_su_migration(phien_ban, ap_dung_luc)`, bật RLS không policy. Với CSDL đã có schema ứng dụng nhưng chưa có bản ghi lịch sử, bundle đối chiếu định nghĩa lược đồ với `0001_nen`. Nếu khớp, bundle chỉ ghi lịch sử. Nếu sai, bundle thoát mã 2 và để trống lịch sử. | Khôi duyệt đề xuất; chờ nhóm xác nhận khi review PR | 2026-12-09 |
| K-128 | Hiện **chưa có** thay đổi lược đồ thật nên **không bịa** migration `0002`. "Phiên bản trước" cho ca upgrade = CSDL tạo bằng `schema.sql` có dữ liệu mẫu (đúng trạng thái prod, K-52). Kiểm: bundle nhận nền, dữ liệu không đổi, lược đồ giống CSDL tạo mới. `MigrationBundle:PhienBanTruoc = 0001_nen`. Ca upgrade bằng migration thật `0002` giữ **OPEN** đến khi có migration đầu tiên | Khôi duyệt đề xuất; chờ nhóm xác nhận khi review PR | 2026-12-09 |
| K-129 | **Không chạy bundle trên prod ở D27** (tạo `public.lich_su_migration` là một thay đổi prod). Chỉ kiểm **chỉ đọc** "prod == nền". `backend-migrate.yml` giữ nguyên; mở rộng khi có migration đầu tiên (OPEN: định dạng secret `DB_ADMIN_*` là libpq hay Npgsql chưa xác minh) | Khôi duyệt đề xuất; chờ nhóm xác nhận khi review PR | 2026-12-09 |
| K-130 | Sao lưu DB bằng `pg_dump --format=plain --no-owner`, giữ quyền và lấy 11 schema ứng dụng cùng `public.lich_su_migration` (nếu có) từ cùng một snapshot. Script phục hồi dùng một giao dịch cho cả tệp `.sql` và archive `.dump` cũ. Sao lưu Storage lấy danh sách từ `luu_tru.anh_tai_len`, tải qua URL ký (cùng cơ chế adapter đã kiểm bằng test thật), ghi manifest CSV có SHA-256 và kích thước. Phục hồi thử vào **CSDL tạm** và **bucket thử riêng**. Khóa/URI chỉ qua biến môi trường của phiên PowerShell, không ghi vào repo/log. | Khôi duyệt đề xuất; chờ nhóm xác nhận khi review PR | 2026-12-09 |
| K-131 | Publish K27: nếu `develop` so với `main` **có** thay đổi ảnh hưởng runtime (`backend/src` trừ Migrator, `backend/Dockerfile`, `render.yaml`) thì làm release PR `develop → main` (K-110), chờ CI xanh **trước** khi merge, rồi smoke. Nếu **không có**, không redeploy: candidate K27 = bản đang chạy trên `main`, ghi rõ trong manifest. Trước khi merge `main` luôn `pg_dump` prod (chỉ đọc) | Khôi duyệt đề xuất; chờ nhóm xác nhận khi review PR | 2026-12-09 |

### Quyết định D28-K cho K-132 đến K-137

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-132 | D28-K chạy trên API cục bộ (build từ `develop`) trỏ Supabase #1, scheduler tắt. Không gọi Render, không đụng Supabase #2 (đích k6 D28-V). Dừng nếu chuỗi kết nối chứa project ref của #2 | Khôi duyệt đề xuất | 2026-12-10 |
| K-133 | Dữ liệu thử có tiền tố `D28K` (SV `D28K0001` sao hash từ `24520000`, QT `d28k-qt`, NV/phòng/loại/thiết bị `D28K-*`). Không xóa sau khi thử vì nhật ký chỉ thêm và có khóa ngoại | Khôi duyệt đề xuất | 2026-12-10 |
| K-134 | J8 kiểm bằng test tự động; không bật scheduler cục bộ vì chạy cả 9 job lúc khởi động. Quan sát J8 trên Render là OPEN, làm sau cửa sổ k6 khi candidate K27 Live | Khôi duyệt đề xuất | 2026-12-10 |
| K-135 | Không thêm mã/test mới trừ khi kịch bản tái hiện lỗi thuộc module Khôi (sửa tối thiểu + test hồi quy, commit tách riêng). Lỗi cần đổi hợp đồng/mã lỗi/chính sách ghi OPEN | Khôi duyệt đề xuất | 2026-12-10 |
| K-136 | Nhóm do trường cấp chưa có quy định mượn chung ném `InvalidOperationException` (500) ở `/sv/toi`, quét thẻ, gửi yêu cầu. D28-K chỉ ghi nhận kết quả thực tế; hướng xử lý (mã lỗi/vận hành) chờ nhóm quyết định | Khôi duyệt đề xuất; OPEN chờ nhóm | 2026-12-10 |
| K-137 | Quan sát client chỉ khi Long/Thịnh có build D27 chạy được với API cục bộ; nếu không thì BLOCKED, không ký | Khôi duyệt đề xuất | 2026-12-10 |

### Quyết định D29-K cho K-138 đến K-139

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-138 | Sửa lỗi F-9 (`D27-N`/`D29-N`): bật `RouteHandlerOptions.ThrowOnBadRequest = true` trong `Program.cs` để `BadHttpRequestException` ngoài `Development` đi qua `XuLyLoiToanCuc` và trả `400 application/problem+json` (`DU_LIEU_KHONG_HOP_LE`); bỏ `Skip` trên `UC12_TaoLoai_BodyThieuTruongJsonRequired_MoiTruongProduction_VanTra400ProblemJson` | Đã đóng | 2026-12-11 |
| K-139 | Đóng quan sát `K-134`: `Job J8 DongBoSinhVien` chạy thực tế trên Render scheduler (`Scheduler:Bat=true`, `ab55c19`) mỗi 30 phút (`703–734 ms`, 0 lỗi). `K-136` giữ OPEN chờ nhóm chốt chính sách | Đã duyệt | 2026-12-11 |

### Quyết định D30-K cho K-140 đến K-146

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-140 | RC30 backend = SHA của `develop` sau khi PR D29-K/V/N đã gộp và CI xanh trên đúng SHA đó (`87a83679271340472ee0b45abd233b61f53608dc`). Đóng băng từ lúc ghi vào manifest; mọi thay đổi runtime sau đó phải đặt tên candidate mới (ví dụ RC36) và kiểm lại | Đã chốt (nhóm xác nhận) | 2026-12-12 |
| K-141 | Áp dụng K-131/K-110 cho RC30: vì `develop` so với `main` có thay đổi runtime (`QuyDinhMuon.cs`, `XuLyLoiToanCuc.cs`, `Program.cs`), thực hiện release PR `develop → main` bằng merge commit, CI xanh trước khi merge, `pg_dump` prod (chỉ đọc) trước khi merge, rồi smoke. Không chạy migration (chưa có `0002`) | Đã chốt (nhóm xác nhận) | 2026-12-12 |
| K-142 | G3 (tìm lại hồ sơ bảo trì mở sau tải lại): đề xuất thêm một GET chỉ đọc cạnh nhóm `/api/v1/quay/bao-tri`: `GET /api/v1/quay/bao-tri/dang-mo` (policy nhân viên, lọc theo phòng được cấp, phân trang, trả hồ sơ `ngay_hoan_thanh IS NULL`). Thực hiện ở buffer D36 (Lợi D36-N, Thịnh D36-T, Khôi D36-K đồng bộ manifest/CI lên 89); nếu không làm kịp thì UC-11 ghi chưa đạt ở gate D35/D40 | Đã chốt (nhóm xác nhận) | 2026-12-12 |
| K-143 | K-136 (nhóm sinh viên chưa có quy định mượn chung → HTTP 500 ở `/sv/toi`, quét thẻ, gửi/duyệt yêu cầu, giao): cho UAT không sửa mã, chạy truy vấn chỉ đọc trước mỗi đợt UAT và chỉ dùng SV thuộc nhóm đã có quy định chung. Nhóm chọn Phương án A cho UAT (giữ ràng buộc vận hành ở D38-K) | Đã chốt (nhóm xác nhận) | 2026-12-12 |
| K-144 | Ghi trạng thái không đánh PASS: NFR-03 không đạt (hạ tầng); NFR-04 thuộc FE chưa xác minh ở backend; gate NetArchTest chưa có bằng chứng (DF-07). Đề xuất bổ sung bộ test kiến trúc tối thiểu ở D36-K (chỉ test, không đổi runtime) | Đã chốt (nhóm xác nhận) | 2026-12-12 |
| K-145 | F-2: Khôi không sửa `frontend/`. Thịnh chép `backend/docs/04-api/openapi.yaml` sang `frontend/web/openapi/openapi.yaml` và chạy `npm run gen:api`; Long chép sang `frontend/android/app/openapi/openapi.yaml` trước khi dựng RC30 phía FE | Đã chốt (nhóm xác nhận) | 2026-12-12 |
| K-146 | Cấu hình môi trường UAT giữ nguyên theo `render.yaml`: `Email__Provider=Log` (K-114 OPEN), `Cors__AllowedOrigins=http://localhost:3000`. Ghi rõ `http://localhost:3000` là môi trường Web UAT (web trên Vercel sẽ bị chặn CORS khi gọi trực tiếp API Render; nếu dùng URL Vercel phải chốt origin, cập nhật `Cors__AllowedOrigins` và smoke đăng nhập từ chính URL bàn giao). Ở chế độ `Email__Provider=Log`, J7 ghi log và đánh dấu outbox `DA_GUI` nhưng không gửi thư thật (bật gửi thật sau đó không tự gửi lại các bản ghi này), nên ca nhận email thật ở D32 giữ trạng thái `BLOCKED` đến khi có môi trường gửi tới hộp thư thử và xác nhận thư đến | Đã chốt (nhóm xác nhận) | 2026-12-12 |
| K-147 | Cập nhật `K-146`: chuyển `Cors__AllowedOrigins` trong `render.yaml` sang `https://quan-ly-muon-tra-web.vercel.app` (bỏ `http://localhost:3000` theo KT 16.3 / yêu cầu D29-T để web production trên Vercel gọi API Render), triển khai lại lên `main` và smoke CORS/đăng nhập từ URL Vercel. `Email__Provider=Log` và trạng thái `BLOCKED` của ca email thật ở D32 giữ nguyên như `K-146` | Đã chốt | 2026-12-12 |

### Quyết định D31-K cho K-148 đến K-153

| Mã | Quyết định | Trạng thái | Ngày |
|---|---|---|---|
| K-148 | Candidate UAT D31-K = RC30 (`87a83679271340472ee0b45abd233b61f53608dc`, nằm trong `origin/main` `782216f`, deploy `dep-dcej2ll9el5s73au6h2g`, 0 thay đổi runtime C# so với RC30); API Render Live + Supabase #2; truy vấn đối chiếu chạy `BEGIN READ ONLY … ROLLBACK`; chỉ một lệnh ghi trực tiếp: `INSERT` SV `D31K0001` vào `truong_gia_lap.sinh_vien_truong`; dữ liệu nghiệp vụ tạo qua API; không redeploy, không merge `main` | Khôi duyệt đề xuất | 2026-12-13 |
| K-149 | Lượt chính chạy bằng API trực tiếp (PowerShell + `curl.exe`); client RC30 chỉ quan sát đối chiếu; chưa có build thì ghi `BLOCKED`, không ký | Khôi duyệt đề xuất | 2026-12-13 |
| K-150 | Tiền tố `D31K`: phòng `D31K-PHONG`, loại `D31K-LOAI-A/B`, thiết bị `D31K-A-TB-1/2`, `D31K-B-TB-1/2`, NV `d31k-nv` (`D31K-NV`), SV `D31K0001`; không xóa sau thử | Khôi duyệt đề xuất | 2026-12-13 |
| K-151 | Không đổi tham số dùng chung; chạy giao khi còn ≥ 30 phút trước giờ đóng cửa và cùng ngày lịch với lúc gửi phiếu (BR-30); ngoài giờ thì hoãn, hoặc đổi tạm giờ đóng cửa sau khi báo nhóm, ghi giờ đổi/khôi phục và khôi phục ngay | Khôi duyệt đề xuất | 2026-12-13 |
| K-152 | Lỗi hạ tầng của Khôi: sửa tối thiểu trên nhánh riêng, test hồi quy, commit tách; lỗi MuonTra: ticket cho Vương, không tự sửa; bản sửa runtime là candidate mới (K-140), không merge `main` ở D31; chạy lại ghi "CHƯA KIỂM CHỨNG trên bản triển khai" đến khi candidate mới Live | Khôi duyệt đề xuất | 2026-12-13 |
| K-153 | D31-K chỉ PASS khi toàn bộ đối chiếu ở UAT luồng 1 (API, nhật ký, outbox, ảnh, DB) PASS; có FAIL hoặc bước bị chặn thì ghi FAIL/BLOCKED kèm owner | Khôi duyệt đề xuất | 2026-12-13 |

### Bổ sung D35-V / D40-K cho QĐ-35V-1 đến QĐ-35V-3

| Mã | Nội dung | Trạng thái | Ngày |
|---|---|---|---|
| QĐ-35V-1 | Xử lý `POST /sv/dang-ky-cho/{ma}/roi` và `POST /quay/danh-sach-cho/{ma}/chuyen-luot` khi `han_giu_cho <= now` (`BR-36`): thực tế mã nguồn (`D36-V`, PR #219, đã lên Live `b7e561f2`) triển khai **Phương án A** — trả `409 TRANG_THAI_KHONG_HOP_LE` qua `KiemTraDieuKienDangKyCho.KiemTraChuaQuaHanGiuCho`, giữ `DA_THONG_BAO`, để `J4` ghi vi phạm `KHONG_DEN_NHAN` | Đang áp dụng (`D36-V` PR #219); chờ nhóm xác nhận chính thức | 2026-12-22 |
| QĐ-35V-2 | Lệch quy ước biên thời gian tại `han_giu_cho = now`: `KT` 9.2 và `CV` bảng `J4` ghi `<`, mã nguồn dùng `<=` | Đã chốt theo mã nguồn (`<=`) — đã đồng bộ `KT` 9.2 và `CV` bảng `J4` | 2026-12-28 |
| QĐ-35V-3 | Lệch mã lỗi lượt thua ca giao cùng thiết bị: tài liệu/`openapi.yaml` ghi `409 THIET_BI_DA_DUOC_GIAO`, mã nguồn/test trả `422 THIET_BI_KHONG_SAN_SANG` | Đã chốt theo mã nguồn (`422 THIET_BI_KHONG_SAN_SANG`) — đã đồng bộ `KT`, `CV`, `API-Notes.md` và mô tả `openapi.yaml` | 2026-12-28 |
