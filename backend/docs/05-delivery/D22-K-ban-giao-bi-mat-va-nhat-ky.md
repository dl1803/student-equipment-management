# D22-K — Kiểm bí mật và nhật ký của mọi đường ghi dữ liệu

Người lập: Đinh Nhật Khôi · Ngày lập: 2026-12-04 · Trạng thái: bàn giao nội bộ nhóm

## 1. Phạm vi và môi trường kiểm chứng

- **Phạm vi:** D22-K (NFR-01, NFR-02, NFR-05; KT mục 12–14; CV mục 10–11, 15; `schema.sql` phần quyền và trigger nhật ký). Bao gồm: rà tĩnh mã nguồn/log/ProblemDetails, kiểm tra 500/ngoài quyền/log qua HTTP thật, hạ mức log SQL EF Core, kiểm tra quyền role `app_backend` trên `nhat_ky.nhat_ky_he_thong`, đối chiếu nhật ký trước/sau/tác nhân theo KT 12.1 và ghi nhận `DF-D22-K-01`.
- **Nhánh / commit nền:** `test/d22k-bi-mat-nhat-ky` · commit nền `3f6866c` (nhánh đang giữ thay đổi trên working tree để review trước khi commit).
- **Môi trường:** .NET SDK `10.0.401` (target `net9.0` theo `global.json`); CSDL kiểm thử: PostgreSQL qua `ConnectionStrings:Test` (lưu trong `user-secrets`/biến môi trường, không ghi chuỗi kết nối/token/mật khẩu vào tài liệu); ngày chạy: `2026-12-04`.

## 2. Kết quả kiểm tra tổng hợp

| Việc / Hạng mục | Bằng chứng | Trạng thái |
|---|---|---|
| 1a. Rà tĩnh mã nguồn, log, ProblemDetails, bí mật | Lệnh 1.1–1.6 + đọc `XuLyLoiToanCuc.cs`, `NhatKyInterceptor.cs`, `appsettings.json` | ĐÃ KIỂM CHỨNG (ghi nhận phát hiện C, E, F, G) |
| 1b. Hạ log lệnh SQL của EF Core (phát hiện C) | `backend/src/QuanLyMuonTra.Api/appsettings.json` + kiểm chứng qua `RoRiBiMatLogHttpTests` | ĐÃ KIỂM CHỨNG |
| 1c. Lỗi 500 không lộ chi tiết & phản hồi ngoài quyền/log không lộ bí mật | `RoRiBiMat500HttpTests` + `RoRiBiMatLogHttpTests` (2/2 Passed) | ĐÃ KIỂM CHỨNG |
| 2. Nhật ký trước/sau/tác nhân theo KT 12.1 + hoàn tác khi lỗi | Bảng đối chiếu mục 6 + 2 truy vấn thống kê trên DB test + `QuyDinhMuonNhatKyTests` (`Skip`) | LỖI GHI NHẬN (`DF-D22-K-01` ở module QuyDinh) |
| 3. Thử `INSERT/SELECT/UPDATE/DELETE/TRUNCATE` bằng role `app_backend` thật | `NhatKyRoleUngDungTests` (4/4 Failed với `BLOCKED`: role `postgres` trên Supabase `test` chưa có quyền `SET LOCAL ROLE app_backend`) | BLOCKED (R1 / K-97) |

## 3. Kết quả rà soát tĩnh mã nguồn (Phần 1)

| # | Lệnh kiểm tra | Kết quả thực tế | Nhận xét |
|---|---|---|---|
| 1.1 | `Tim backend\src 'EnableSensitiveDataLogging\|EnableDetailedErrors\|UseDeveloperExceptionPage\|Console\.Write\|Debug\.Write'` | 0 kết quả | Đạt. Không bật sensitive logging, detailed errors hay ghi stdout thô. |
| 1.2 | `Tim backend\src '\.Log(Trace\|Debug\|Information\|Warning\|Error\|Critical)\('` | 25 dòng khớp | Hầu hết chỉ ghi ID, bucket/key, đếm số lượng, thời lượng, tên job, loại ngoại lệ. Chi tiết xem các dòng đã đối chiếu bên dưới; phát hiện F ở `LogEmailSender`. |
| 1.3 | `Tim backend\src\QuanLyMuonTra.Api '\.Message\|StackTrace\|ToString\(\)'` | 5 dòng khớp (`AnhEndpoints`, `ChinhSachPhanQuyen`, `CauHinhBaoMat`, `XuLyLoiToanCuc` ×2) | Đạt. Chỉ đưa `Message` của `LoiNghiepVuException`/`NghiepVuException` do mã tự viết vào ProblemDetails; nhánh 500 trả `detail: null`, `maLoi: null`, có `traceId`. |
| 1.4 | `Tim backend\src '(Loi)?NghiepVuException\(.*\$"'` | 9 dòng khớp | Đạt. Thông điệp nội suy chỉ chứa mã thiết bị, mã đăng ký, mã phiếu, mã nhóm, mã loại, kích thước trang; không chứa bí mật. |
| 1.5 | `Tim backend 'Password=\|ServiceRoleKey\|postgres://\|eyJ[A-Za-z0-9_-]{10,}'` và `Tim .github 'Password='` | `backend/src`: chỉ đọc cấu hình `Supabase:ServiceRoleKey` (không hardcode). `backend/tests`: chỉ chuỗi giả `Host=localhost;Database=khong-dung;...` và key cấu hình. `.github/workflows/backend-ci.yml`: mật khẩu container tạm CI `postgrespassword`. | Đạt. Không lộ bí mật thật trong repo. |
| 1.6 | `git ls-files \| Select-String -Pattern '\.env\|secrets\|\.pfx\|\.key'` | Chỉ có `frontend/web/.env.example` | Đạt. Không có tệp bí mật bị theo dõi trong Git. |

**Đối chiếu chi tiết các dòng log ở `AnhService`, `DonAnhMoCoJob`, `BoChayLich` và các job (lệnh 1.2):**

- `AnhService.cs` (dòng 180, 270): chỉ ghi `MaAnh`, `Bucket`, `KhoaLuuTru` và exception cảnh báo; không ghi token/signed URL hay nội dung ảnh.
- `DonAnhMoCoJob.cs` (dòng 59, 77): chỉ ghi `Bucket`, `KhoaLuuTru`, `MaAnh`, `SoDong`; không ghi bí mật.
- `BoChayLich.cs` (dòng 59, 85, 100, 113) & `SchedulerHostedService.cs` (dòng 12, 41): chỉ ghi `MaJob`, `TenJob`, số phút/ms, `SoPhanTu`; không ghi bí mật.
- `XuLyTungPhanTuTrongJob.cs` (dòng 46), `DongBoSinhVienJob.cs` (dòng 56, 94, 100), `KhoaQuyenMuonJob.cs` (dòng 59): chỉ ghi `TenJob`, `PhanTu`, `MaSv`, `SoLoi`, `SoThanhCong`; không ghi mật khẩu/email.
- `QuanTriVienSeeder.cs` (dòng 43): chỉ ghi `TenDangNhap` quản trị viên khởi tạo.
- `GuiEmailJob.cs` (dòng 73, 80, 134, 152, 165, 197): ghi `MaThongBao`, `LoaiThongBao`, `SoLanThu`, `TrangThai`, `loi.GetType().Name` và `ThongDiepLoi` (xem phát hiện G).
- `LogEmailSender.cs` (dòng 10): ghi `{NguoiNhan}`, `{TieuDe}`, `{NoiDung}` (xem phát hiện F).

**Các phát hiện từ rà soát tĩnh:**
- **Phát hiện C (đã xử lý — K-95):** `appsettings.json` trước đây chưa hạ `Microsoft.EntityFrameworkCore.Database.Command`, khiến EF Core ghi lệnh SQL ở mức `Information`. Đã thêm `"Microsoft.EntityFrameworkCore.Database.Command": "Warning"` vào `backend/src/QuanLyMuonTra.Api/appsettings.json`.
- **Phát hiện E (OPEN — K-94):** KT mục 14 / CV mục 15 nêu Serilog JSON ra stdout có `traceId` và mã người dùng, nhưng mã nguồn hiện dùng logging mặc định của .NET (không thêm Serilog trong D22-K).
- **Phát hiện F (rủi ro — K-96):** `LogEmailSender` ghi toàn bộ nội dung email ở mức `Information` khi `Email__Provider=Log` (chế độ dev và lần triển khai đầu theo K-55), lệch quy ước "không ghi nội dung email" của KT 14 / CV 15. Giữ nguyên theo K-96; khắc phục bằng `Email__Provider=Http` ở D25-K.
- **Phát hiện G (giới hạn kiểm chứng):** `GuiEmailJob` ghi `{ThongDiepLoi}` ở mức `Warning`; với `HttpEmailSender`, thông điệp lỗi có kèm phản hồi từ nhà cung cấp email. Chưa kiểm chứng với nhà cung cấp thật rằng phản hồi lỗi không chứa khóa.

## 4. Kết quả kiểm tra role `app_backend` (Phần 2)

- **File test:** `backend/tests/QuanLyMuonTra.IntegrationTests/Database/NhatKyRoleUngDungTests.cs` (4 test: `NFR02_RoleApp_ThemVaDocNhatKy_DuocPhep`, `NFR02_RoleApp_UpdateNhatKy_BiTuChoiQuyen`, `NFR02_RoleApp_DeleteNhatKy_BiTuChoiQuyen`, `NFR02_RoleApp_TruncateNhatKy_BiTuChoiQuyen`).
- **Kết quả chạy:** `4 Failed / 0 Passed` — cả 4 test thất bại với thông điệp:
  `BLOCKED: role của ConnectionStrings:Test không SET ROLE được app_backend. Cấp quyền trên môi trường test (xem K-97) rồi chạy lại.`
- **Nguyên nhân:** `SELECT current_user` trên DB test trả về `postgres`, nhưng role này trên Supabase chưa được `GRANT app_backend TO postgres;` nên lệnh `SET LOCAL ROLE app_backend` bị từ chối với SQLSTATE `42501`. Theo K-97, ghi nhận trạng thái **BLOCKED** (không dùng `has_table_privilege` thay thế).

## 5. Kết quả test 500, phản hồi ngoài quyền, log và nhật ký tài khoản (Phần 4)

- **File hỗ trợ & test:**
  - `backend/tests/QuanLyMuonTra.IntegrationTests/Api/BoThuLog.cs`
  - `backend/tests/QuanLyMuonTra.IntegrationTests/Api/RoRiBiMat500HttpTests.cs`
  - `backend/tests/QuanLyMuonTra.IntegrationTests/Api/RoRiBiMatLogHttpTests.cs`
- **Kết quả chạy (`dotnet test backend\QuanLyMuonTra.sln -c Release --filter "FullyQualifiedName~RoRiBiMat"`):** `2 Passed / 0 Failed / 0 Skipped`.
  - `NFR05_LoiKetNoiDb_Tra500KhongLoChiTietVaLogKhongLoMatKhau`: lỗi kết nối DB thật qua HTTP pipeline trả `500`, không có `maLoi`/`detail`, có `traceId`, không chứa từ khóa nội bộ (`Npgsql`, `StackTrace`, SQL, `Password=`, mật khẩu thử/DB), và log không chứa mật khẩu thử/DB hay `Password=`.
  - `NFR05_DangNhapVaNgoaiQuyen_PhanHoiVaLogKhongLoBiMat`: kiểm tra đăng nhập sai (`4xx`), đăng nhập đúng (`200`), truy cập quản trị không token (`401`), token rác (`401`), sai vai trò (`403`); xác nhận phản hồi và log không chứa mật khẩu, `accessToken`, `refreshToken`, `DbCommand`, `SELECT `; đồng thời xác nhận nhật ký `THEM` của nhân viên tạo qua API ghi đúng tác nhân quản trị viên và không chứa `MatKhauBam`, `AQAAAA` hay mật khẩu gốc.

## 6. Đối chiếu KT 12.1 và thống kê trên DB test (Phần 5)

### 6.1 Bảng đối chiếu KT 12.1

| Nhóm KT 12.1 | Đường ghi trong mã | Test có kiểm nhật ký | Nhận xét |
|---|---|---|---|
| Mượn trả | `IAuditLogger` (duyệt/từ chối, giao, nhận trả, đổi tình trạng thiết bị) | `TichHopThatDuyetGiaoTests`, `GhiKetQuaKiemTraGiaoDichTests`, `TraTungPhanBonKetQuaTests`, `ThietBiServiceCsdlTests`, `HoanTacThatTests` | Có tác nhân; trước/sau có ở nhóm đổi tình trạng và xác nhận trên DB test (mục 6.2). |
| Vi phạm | `IAuditLogger` (lập, hủy, điều chỉnh, `DA_NOP`), `QuyenMuonService` (khóa/mở) | `NopPhatMoKhoaTests`, `ViPhamPhamViHttpTests`, `ViPhamTuongTranhTests`, `LapBienBanTests`, `QuyenMuonServiceTests` | Đủ tác nhân và trước/sau cho cập nhật/hủy/điều chỉnh. |
| Cấu hình — phí, khung phạt, tham số | Thực thể `IAuditable` | `CapNhatPhiTreCsdlTests`, `KhungPhatCsdlTests`, `ThamSoCsdlTests` | Có trước/sau. |
| Cấu hình — quy định mượn | **Không có** (`QuyDinhMuon` không gắn `IAuditable`, `CapNhatQuyDinhMuonHandler` không gọi `IAuditLogger`) | `QuyDinhMuonNhatKyTests` (`Skip` — tái hiện `DF-D22-K-01`) | **LỖI GHI NHẬN (`DF-D22-K-01`)**, owner Lợi. |
| Tài khoản | `IAuditable` + `QuyenPhong` | `KhoaMoKhoaDatLaiMatKhauNhanVienEndToEndTests`, `QuyenPhongNhanVienEndToEndTests`, `QuanTriVienSeederTests`, `RoRiBiMatLogHttpTests` | Có tác nhân, trước/sau và xác nhận không lộ mật khẩu/hash. |
| Danh mục và thanh lý | `IAuditable` (phòng/loại/thiết bị/giá trị), `IAuditLogger` (quyết định thanh lý) | `GhiPhongLoaiNhatKyCsdlTests`, `ThietBiGhiCsdlTests`, `NgungSuDungCsdlTests`, `XoaThietBiCsdlTests`, `ThanhLyDuLieu` | Có. |
| Bảo trì | `IAuditable` (`BaoTriSuaChua`) | `LapBaoTriCsdlTests`, `HoanThanhBaoTriCsdlTests` | Có tác nhân và trước/sau trên DB test. |
| Job (Hệ thống) | `IAuditLogger` trong J1, J2, J6, `GhiViPhamKhongDenNhanHandler`; J3 qua `QuyenMuonService` | `GhiViPhamKhongDenNhanTests`, `KhoaQuyenMuonJobTests`, `HetHanGiuChoHoanTacTests` | Có dòng `he_thong > 0` trên DB test. |
| Hoàn tác khi nhật ký lỗi | Cơ chế chung (`NhatKyInterceptor`, `IAuditLogger`) | `NhatKyTests`, `QuyenMuonServiceTests`, `HoanThanhBaoTriThatTests`, `LapQuyetDinhThanhLyThatTests`, `HetHanGiuChoHoanTacTests` | Đủ theo K-99. |

### 6.2 Kết quả truy vấn thống kê trên DB test (`2026-12-04`)

**Truy vấn 1 (phân bố `doi_tuong`, `thao_tac`, trước/sau và tác nhân):**

| `doi_tuong` | `thao_tac` | `so_dong` | `co_truoc` | `co_sau` | `nv_qt` | `sv` | `he_thong` |
|---|---|---:|---:|---:|---:|---:|---:|
| `bao_tri.bao_tri_sua_chua` | `SUA` | 34 | 34 | 34 | 0 | 0 | 34 |
| `bao_tri.quyet_dinh_thanh_ly` | `THEM` | 26 | 0 | 26 | 0 | 0 | 26 |
| `danh_muc.thiet_bi` | `SUA` | 244 | 244 | 244 | 184 | 0 | 60 |
| `muon_tra.chi_tiet_phieu_muon` | `GHI_KET_QUA_KIEM_TRA` | 37 | 37 | 37 | 37 | 0 | 0 |
| `muon_tra.dang_ky_cho` | `NHAN_DANG_KY_CHO` | 8 | 8 | 8 | 8 | 0 | 0 |
| `muon_tra.phieu_muon` | `LAP_PHIEU_MUON` | 133 | 0 | 133 | 133 | 0 | 0 |
| `muon_tra.phieu_yeu_cau_muon` | `DUYET_YEU_CAU_MUON` | 17 | 17 | 17 | 17 | 0 | 0 |
| `muon_tra.phieu_yeu_cau_muon` | `NHAN_YEU_CAU_MUON` | 118 | 118 | 118 | 118 | 0 | 0 |
| `muon_tra.phieu_yeu_cau_muon` | `TU_CHOI_YEU_CAU_MUON` | 2 | 2 | 2 | 2 | 0 | 0 |
| `sinh_vien.sinh_vien` | `SUA` | 848 | 848 | 848 | 37 | 0 | 811 |
| `tai_khoan.nhan_vien_phong` | `THEM` | 234 | 0 | 234 | 234 | 0 | 0 |
| `tai_khoan.nhan_vien_phong` | `XOA` | 179 | 179 | 0 | 179 | 0 | 0 |
| `tai_khoan.nhan_vien_quan_ly` | `SUA` | 1762 | 1708 | 1708 | 460 | 0 | 1302 |
| `tai_khoan.nhan_vien_quan_ly` | `THEM` | 1319 | 0 | 1319 | 1319 | 0 | 0 |
| `tai_khoan.quan_tri_vien` | `SUA` | 1900 | 1900 | 1900 | 0 | 0 | 1900 |
| `tai_khoan.quan_tri_vien` | `THEM` | 18 | 0 | 18 | 0 | 0 | 18 |
| `vi_pham.bien_ban_vi_pham` | `DIEU_CHINH_BIEN_BAN_VI_PHAM` | 106 | 106 | 106 | 0 | 0 | 106 |
| `vi_pham.bien_ban_vi_pham` | `GHI_NHAN_NOP_BIEN_BAN_VI_PHAM` | 518 | 518 | 518 | 76 | 0 | 442 |
| `vi_pham.bien_ban_vi_pham` | `HUY_BIEN_BAN_VI_PHAM` | 220 | 220 | 220 | 0 | 0 | 220 |
| `vi_pham.bien_ban_vi_pham` | `LAP_BIEN_BAN_VI_PHAM` | 274 | 0 | 274 | 31 | 0 | 243 |
| `vi_pham.vi_pham` | `GHI_VI_PHAM_KHONG_DEN_NHAN` | 2609 | 0 | 2609 | 0 | 0 | 2609 |

- Không có dòng nào cho `quy_dinh.quy_dinh_muon` ⇒ xác nhận `DF-D22-K-01`.
- Có dòng `he_thong > 0` cho job (`vi_pham.vi_pham | GHI_VI_PHAM_KHONG_DEN_NHAN`: `2609`; `sinh_vien.sinh_vien | SUA`: `811`).

**Truy vấn 2 (kiểm rò rỉ mật khẩu/token trong `gia_tri_truoc`/`gia_tri_sau`):**
- Kết quả: **0 dòng** khớp `(mat_?khau|MatKhauBam|AQAAAA|bearer|refresh)`.

## 7. Lỗi ghi nhận và rủi ro

- **`DF-D22-K-01` (Owner: Lợi — module QuyDinh):** `QuyDinhMuon` không gắn `IAuditable` và `CapNhatQuyDinhMuonHandler` không gọi `IAuditLogger`, nên thao tác cập nhật quy định mượn (`PUT /api/v1/quan-tri/cau-hinh/quy-dinh-muon`) không ghi nhật ký trước/sau theo KT 12.1. Handler xóa toàn bộ dòng cũ của nhóm rồi thêm mới nên nhật ký cần ghi nhận đủ giá trị trước (các dòng cũ) và giá trị sau (các dòng mới). Test tái hiện đặt `Skip` tại `backend/tests/QuanLyMuonTra.IntegrationTests/QuyDinh/QuyDinhMuonNhatKyTests.cs` (K-98).
- **Rủi ro phát hiện F & G (Owner: Khôi — D25-K):** `LogEmailSender` ghi nội dung email ở mức `Information` khi `Email__Provider=Log` (K-96); `GuiEmailJob` ghi `{ThongDiepLoi}` khi gửi lỗi (cần xác nhận ở D25-K với nhà cung cấp thật).

## 8. Giới hạn

- `NhatKyRoleUngDungTests` hiện đang `BLOCKED` do role kết nối test (`postgres` trên Supabase) chưa được cấp `GRANT app_backend TO postgres;` trên môi trường test (K-97).
- Tiến độ bàn giao `D21-V` chưa xác minh được trong tài liệu repo (không ảnh hưởng đến phạm vi D22-K).
- Chưa chạy `HttpEmailSender` với nhà cung cấp email thật cho phần G.
- Không kiểm tra ảnh riêng tư / refresh token / đua dọn ảnh (thuộc D23-K), job sau khởi động lại (thuộc D24-K), hoặc bật `Email__Provider=Http` (thuộc D25-K).
- Quyết định K-94 đến K-99 đã được cập nhật vào `backend/docs/05-delivery/C0-decision-register.md`.
