# D29-K — Bàn giao sửa lỗi xác thực, hạ tầng và ViPham từ tích hợp

Ngày thực hiện: 2026-12-11 (UTC+7) · Người lập: Đinh Nhật Khôi · Nhánh: `fix/d29-k-sua-loi-tich-hop` (tách từ `origin/develop` tại `5fea5d5`).

## 1. Phân loại và xử lý lỗi mở từ ngày 28

| Mã / Mục | Mô tả | Nguồn | Xử lý trong D29-K | Trạng thái |
|---|---|---|---|---|
| F-9 | JSON sai / thiếu trường `[JsonRequired]` ngoài `Development` trả HTTP `400` rỗng, không trả `application/problem+json` | D27-N, D29-N (mục 7) | Bật `RouteHandlerOptions.ThrowOnBadRequest = true` trong `backend/src/QuanLyMuonTra.Api/Program.cs` để `BadHttpRequestException` đi qua `XuLyLoiToanCuc`; bỏ `Skip` trên `UC12_TaoLoai_BodyThieuTruongJsonRequired_MoiTruongProduction_VanTra400ProblemJson` | Đã đóng (`K-138`) |
| K-98 (`DF-D22-K-01`) | Thiếu nhật ký khi cập nhật `quy_dinh.quy_dinh_muon` | D22-K, D29-N (PR #166) | Đối chiếu PR #166 đã merge (`68a671b`), chạy lại `QuyDinhMuonNhatKyTests` đạt; cập nhật `C0-decision-register.md` sang `Đã đóng` | Đã đóng |
| K-134 (J8 Render) | Chưa quan sát `Job J8 DongBoSinhVien` trong scheduler thật trên Render | D28-K (mục 5) | Kiểm tra log thực tế Render (`srv-dc2gd7mk1f9s73fu12i0`, `ab55c19`, `Scheduler:Bat=true`): `Job J8 DongBoSinhVien` chạy định kỳ mỗi 30 phút (`06:53Z`–`11:23Z` ngày 11/12/2026), thời lượng `703–734 ms`, `0` lỗi | Đã đóng (`K-139`) |
| `QuanTriVienSeederTests` trên DB dùng chung | `UC19_Seed_MatKhauNganHoacThieuCauHinh_NemLoiVaKhongGhiDuLieu` lỗi FK `fk_qd_qt` khi DB test có bản ghi `bao_tri.quyet_dinh_thanh_ly` | Chạy hồi quy D29-K | Bổ sung xóa `bao_tri.chi_tiet_thanh_ly` và `bao_tri.quyet_dinh_thanh_ly` trong giao dịch rollback ở `XoaQuanTriAsync` | Đã đóng |
| K-136 | Nhóm do trường cấp chưa có quy định mượn chung (`ma_loai IS NULL`) gây HTTP `500` ở `/sv/toi` và `/sv/phieu-yeu-cau-muon` | D28-K (4.10), D29-V, D29-N | Giữ nguyên theo `K-135`/`K-136`; không tự đổi hợp đồng hoặc chính sách nghiệp vụ | OPEN (chờ nhóm) |
| NFR-03 | `p95 > 1500 ms` trên Render free / Oregon ↔ Singapore | D28-V, D29-V | Không sửa mã theo `K-120` | FAIL hạ tầng |
| F-4, F-6, F-7 | Các mục hợp đồng OpenAPI / cập nhật bộ 4 module | D27-N, D29-N | Ngoài phạm vi tự quyết định | OPEN (chờ nhóm) |
| E5 (Storage thật) | Chưa kiểm chứng URL ký hết hạn trên Supabase Storage thật | D28-L | Ngoài phạm vi sửa mã D29-K (chờ môi trường Storage thật) | OPEN / BLOCKED |

## 2. Review PR của Vương/Lợi từ hôm trước và rà bản phát hành

- **PR #161 (`feature/retest-load-and-borrow-return-e2e`, D28-V)** & **PR #167 (`feature/integration-bug-review-and-traceability`, D29-V):** Đã merge vào `develop`; xác nhận `E2E-1` (`11/11`) và `E2E-2` (`12/12`) PASS, `V27-1` đã đóng, `17/17` fixture MuonTra khớp `csproj`.
- **PR #163 (`feature/verify-catalog-config-maintenance-reports`, D28-N)** & **PR #166 (`feature/borrowing-rule-audit-log`, D29-N):** Đã merge vào `develop`; xác nhận đối chiếu 6 báo cáo `Json = Csv = Xlsx = SQL` trên K27 và `QuyDinhMuon` đã triển khai `IAuditable` (`K-98` đóng).
- **Danh mục bản phát hành:** Không thay đổi `openapi.yaml`, `schema.sql` hay `backend/db/migrations` (giữ nguyên nền `0001_nen`). Thay đổi runtime duy nhất là `Program.cs` (`ThrowOnBadRequest = true`).

## 3. Kết quả kiểm chứng sau chỉnh sửa cuối

| Kiểm tra | Phạm vi | Kết quả |
|---|---|---|
| `dotnet format backend/QuanLyMuonTra.sln --verify-no-changes --no-restore` | Toàn bộ solution | Đạt (exit 0) |
| `QuanLyMuonTra.UnitTests` (Release) | Toàn bộ unit test | Passed 638 / Failed 0 / Skipped 0 |
| `HopDongCauHinhDanhMucHttpTests` (Release) | Hợp đồng `F-9` Production ProblemDetails | Passed 4 / Failed 0 / Skipped 0 |
| `QuanTriVienSeederTests` (Release) | Seeder quản trị viên | Passed 4 / Failed 0 / Skipped 0 |
| `QuanLyMuonTra.IntegrationTests` (Release, bộ lọc D29-K) | `HopDongCauHinhDanhMucHttpTests`, `QuyDinhMuonNhatKyTests`, `Api`, `Contracts`, `TaiKhoan`, `SinhVien`, `ThongBao`, `ViPham`, `SuKien`, `Scheduler` | Passed 382 / Failed 0 / Skipped 0 (15 m 17 s) |

