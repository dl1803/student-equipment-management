# Bàn giao D37-K — Kiểm lại sửa lỗi ngày 36, kiểm tra bản ứng viên và hướng dẫn khôi phục

- **Ngày thực hiện:** 2026-12-19 (UTC+7)
- **Người thực hiện:** Đinh Nhật Khôi (Backend)
- **Nhánh thực hiện:** `docs/d37-k-kiem-lai-va-trien-khai-ung-vien` (tách từ `develop` `64f397761ab1d07098acd809b4c83eea5e6ffd7b`)
- **Căn cứ:** `KE_HOACH_CHI_TIET_40_NGAY.md` (`D37-K`), `backend-architecture.md` (mục 7.4, 10, 16), `Backend-Conventions.md` (mục 18), `D35-K-tong-hop-uat-va-quyet-dinh-phat-hanh.md`, `D36-V-ban-giao-sua-loi-br36-va-on-dinh-d27v.md`.
- **Kết luận D37-K:** **PARTIALLY COMPLETED** — Toàn bộ bản sửa ngày 36 (`PR #218`, `#219`, `#220`) đã xanh trên CI `develop` (`run 50432037270`) và kiểm thử tích hợp cục bộ trên Supabase #1 (`20/20`). Bản ứng viên `64f39776` **chưa triển khai lên Render Live** vì `render.yaml` bám nhánh `main` (`782216fa`), cần tạo và duyệt release PR `develop → main`. Bản sao lưu **mới** ngày 19/12 bị chặn cục bộ do máy thiếu `psql`/`pg_dump`, Docker Desktop chưa chạy và `SUPABASE_2_TOKEN` không hợp lệ cho Management API.

---

## 1. Manifest bản ứng viên và phạm vi thay đổi

| Hạng mục | Giá trị thực tế | Trạng thái |
|---|---|---|
| Candidate trên `develop` | `64f397761ab1d07098acd809b4c83eea5e6ffd7b` (sau PR #220) | CI xanh, sẵn sàng mở PR `develop → main` |
| `main` hiện hành | `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` (sau PR #183) | Chưa nhận PR #209, #218, #219, #220 |
| Render Live (`srv-dc2gd7mk1f9s73fu12i0`) | Deploy `dep-dcfn3mq9lscs739gqoj0` · Commit `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` (`2026-12-14T04:34:35Z`) | `live` (`branch=main`, `autoDeploy=yes`) |
| SHA-256 `backend/docs/03-database/schema.sql` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` | Không đổi so với `main` — không cần migration |
| SHA-256 `backend/docs/04-api/openapi.yaml` | `0F858DC34DD02BE18AF64EABC0EC68B0BD736D462AB46551AF42E8A75A6AA8D6` | `89` thao tác (thêm `GET /api/v1/quay/bao-tri/dang-mo`, `409 DA_DANG_KY_CHO`) |
| Phạm vi runtime `main..develop` | `22` file thuộc `backend/src`, `backend/docs/04-api` (`+315 / -11` dòng): PR #209 (`O-D32T-02`), PR #218 (`G3`, `O-D34T-02`), PR #219 (`BR-36`), PR #220 (`BR-60`) | Không đổi `render.yaml`, `.github/`, `backend/db/` |
| Đường quay lui (rollback) | Render deploy `dep-dcfn3mq9lscs739gqoj0` (`782216fa520d4ff1b738ea51ab7e2a87df5fc4ca`) | Quay lui ứng dụng an toàn vì lược đồ CSDL không đổi |

---

## 2. Kết quả kiểm CI và chạy lại lỗi ngày 36

| Kiểm tra | Lệnh / nguồn | Kết quả | Trạng thái |
|---|---|---|---|
| Định dạng mã nguồn | `dotnet format backend/QuanLyMuonTra.sln --verify-no-changes --no-restore` | Exit `0` | **PASSED** |
| Build Release | `dotnet build backend/QuanLyMuonTra.sln -c Release --no-restore` | `0 Warning(s), 0 Error(s)` | **PASSED** |
| Unit tests (cục bộ) | `QuanLyMuonTra.UnitTests` (`-c Release --no-restore`) | `642/642` Passed (`1s`) | **PASSED** |
| Architecture tests (cục bộ) | `QuanLyMuonTra.ArchitectureTests` (`-c Release --no-restore`) | `7/7` Passed (`1s`) | **PASSED** |
| Integration tests sửa lỗi D36 & hợp đồng (Supabase #1) | `ManifestOperationTests`, `MaTranPhanQuyenOpenApiTests`, `D36VGiuChoQuaHanRoiChuyenLuotTests`, `D23VLichSuPhiTests`, `D22VBonCapBatBuocTests`, `BaoTriHttpTests`, `BonModuleDoiChieuOpenApiTests` | `20/20` Passed (`7m19s`) | **PASSED** |
| GitHub Actions CI `develop` (`64f3977`) | Run `50432037270` (`backend-ci`) | Architecture `7/7`, Unit `642/642`, Integration `1118/1127` (`9` skipped, `0` failed) | **PASSED** |
| PR mở hướng `develop` | `gh pr list --base develop --state open` | `#216` (`D37-T`), `#215` (`D36-T`), `#205` (`D35-L`) | Ghi nhận (ngoài BE) |
| PR mở hướng `main` | `gh pr list --base main --state open` | Không có PR release đang mở | **BLOCKED (chờ release PR `develop → main`)** |

---

## 3. Kiểm tra nhanh Render Live, tác vụ nền và email

- **Smoke HTTP** (`https://quan-ly-muon-tra-api.onrender.com`, ngày 2026-12-19):
  - `GET /health` → `"Healthy"`
  - `GET /health/ready` → `"Healthy"`
  - `GET /api/v1/auth/toi` (không token) → `401`
- **Cấu hình an toàn trên Render** (đọc tên biến và giá trị không nhạy cảm qua Render API):
  - `Cors__AllowedOrigins=https://quan-ly-muon-tra-web.vercel.app`
  - `Scheduler__Bat=true`
  - `Email__Provider=Log` *(chưa bật `Http`, chưa đặt `Email__ApiKey`/`Email__From` — giữ mở `K-114`/`K-146`)*
  - `RateLimitAuth__SoYeuCau=30`, `RateLimitAuth__CuaSoGiay=60`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`
  - Các biến bí mật đã đặt: `ConnectionStrings__Default`, `Jwt__Secret`, `Supabase__Url`, `Supabase__ServiceRoleKey`, `Seed__AdminUser`, `Seed__AdminPassword`
- **Lần chạy job gần nhất** (Render Logs API, `2026-12-19T02:29Z–02:32Z`):
  - `J1 NhacHanTra`: `0` phần tử (`526 ms`)
  - `J2 DanhDauQuaHan`: `0` phần tử (`700–703 ms`)
  - `J3 KhoaQuyenMuon`: `0` phần tử (`877–878 ms`)
  - `J4 HetHanGiuCho`: `0` phần tử (`701–702 ms`)
  - `J5 HetHieuLucPhieuChoDuyet`: `0` phần tử (`525–527 ms`)
  - `J7 GuiEmail`: `0` phần tử (`877–1937 ms`)
- **Log mức `error` trong 24 giờ qua:** `0` bản ghi.
- **Keep-awake:** workflow `keep-awake` trên `main` chạy gần nhất `2026-12-18T23:33:01Z` (`success`).

---

## 4. Trạng thái bản sao lưu

- **Tạo bản sao lưu mới ngày 2026-12-19:** **BLOCKED** trên máy cục bộ vì:
  1. `psql` và `pg_dump` chưa được cài hoặc chưa có trên `PATH` / `C:\Program Files\PostgreSQL`.
  2. Docker Desktop daemon chưa chạy.
  3. `SUPABASE_2_TOKEN` trả `Invalid access token` khi gọi Supabase Management API (không thể truy vấn `thong_bao`, `nhat_ky_he_thong`, `K-136` qua HTTPS).
- **Bản sao lưu hiện có đã kiểm chứng SHA-256** trong `plan/sao-luu-quanly-muon-tra/`:

| Tệp | Kích thước | SHA-256 |
|---|---:|---|
| `D27-K-2026-12-09/csdl-20261209-100311.dump` | `216,251` bytes | `93F2E50C1D0AB2BD869C2559FC3D94FEB2E096F40C82593C3A7AF93C732C229E` (khớp `.sha256`) |
| `csdl-20261212-085933.sql` | `103,591` bytes | `E5A7A4AD11366AF2FED4E4E55D187974EA79FC92367B4629AC2A4C546993027D` |
| `csdl-20261212-090036.sql` | `242,016` bytes | `6FEEAE4F37476087BC6A2377F9651688369CF1AA79070B3E6F7BE21097690112` |

- **Lệnh tạo bản sao lưu mới khi có `psql`/`pg_dump` (dùng tài khoản quản trị có `BYPASSRLS`):**
  ```powershell
  $env:DB_BACKUP_URI = "<SUPABASE_2_ADMIN_CONNECTION_STRING>"
  ./backend/db/sao-luu-csdl.ps1 -TenBienUri DB_BACKUP_URI
  Remove-Item Env:DB_BACKUP_URI
  ```
- **Khôi phục vào CSDL trống:**
  ```powershell
  $env:DB_RESTORE_URI = "<URI_CSDL_TRONG>"
  ./backend/db/khoi-phuc-csdl.ps1 -TepSaoLuu "<duong-dan-tep-dump-hoac-sql>" -TenBienUriDich DB_RESTORE_URI
  Remove-Item Env:DB_RESTORE_URI
  ```

---

## 5. Hướng dẫn khôi phục sự cố vận hành

### 5.1. Khôi phục tài khoản Quản trị viên (QT)
Căn cứ `Program.cs` (dòng 133–140) và `QuanTriVienSeeder.cs`:
1. Khi ứng dụng khởi động, nếu `Seed__AdminUser` hoặc `Seed__AdminPassword` được đặt thì cả hai phải đặt cùng nhau và `Seed__AdminPassword` tối thiểu `8` ký tự.
2. Nếu `ten_dang_nhap` chưa tồn tại trong bảng quản trị viên, `QuanTriVienSeeder` tự tạo mới tài khoản QT. Nếu đã tồn tại, seeder bỏ qua (không ghi đè mật khẩu cũ).
3. Nếu mất quyền truy cập tài khoản QT hiện hữu: đặt `Seed__AdminUser` sang tên đăng nhập tạm mới kèm `Seed__AdminPassword` mới trên Render → restart dịch vụ để tạo tài khoản QT dự phòng → đăng nhập đổi mật khẩu hoặc xử lý tài khoản cũ → gỡ hoặc xoay lại biến khởi tạo. Không lưu mật khẩu trong Git.

### 5.2. Mất kết nối cơ sở dữ liệu (Supabase PostgreSQL)
1. Phân biệt lỗi ứng dụng và lỗi DB: gọi `GET /health` (không truy vấn DB) và `GET /health/ready` (kiểm DB). Nếu `/health` `Healthy` còn `/health/ready` lỗi → sự cố kết nối DB.
2. Kiểm tra dự án Supabase #2 trên dashboard: có bị tạm dừng (`paused`) do hết hoạt động trên gói miễn phí không; nếu có, bấm **Restore** và chờ dự án sẵn sàng.
3. Kiểm tra biến `ConnectionStrings__Default` trên Render dùng chuỗi connection pooler IPv4 và mật khẩu chưa đổi.
4. Nếu sự cố xảy ra ngay sau một đợt deploy mới: rollback về deploy ổn định gần nhất (`dep-dcfn3mq9lscs739gqoj0`, commit `782216fa`) trên Render Dashboard; nếu dữ liệu hỏng, khôi phục từ bản sao lưu đã xác minh SHA-256 vào CSDL trống bằng `backend/db/khoi-phuc-csdl.ps1`.

### 5.3. Lỗi nhà cung cấp email
Căn cứ `EmailDependencyInjection.cs` và `GuiEmailJob.cs`:
1. Ứng dụng chấp nhận `Email__Provider` là `Log` (mặc định, ghi log không gửi thật) hoặc `Http` (yêu cầu đủ `Email__ApiKey` và `Email__From`). Giá trị khác làm ứng dụng không khởi động được.
2. Khi dùng `Http` và nhà cung cấp gặp lỗi tạm thời, `GuiEmailJob` (`J7`, chạy mỗi 1 phút, tối đa `50` dòng/tick) tự chuyển dòng lỗi sang `LOI` và thử lại với giãn cách `1`, `5`, `15`, `60` phút (tối đa `5` lần), sau đó chuyển `LOI_VINH_VIEN` và ghi log mức `Warning`. Các dòng kẹt ở `DANG_GUI` quá `5` phút tự được phục hồi ở lượt quét kế tiếp.
3. Khi cần giảm sự cố khẩn cấp (hết hạn mức hoặc khóa bị thu hồi): đổi `Email__Provider=Log` trên Render để không tạo lỗi gọi API ngoài, đồng thời xoay khóa mới ở nhà cung cấp rồi mới bật lại `Email__Provider=Http` kèm `Email__ApiKey` và `Email__From`. Các nghiệp vụ chính không bị lỗi khi gửi email thất bại.

---

## 6. Blockers và công việc còn lại chuyển sang D38

1. **Triển khai candidate `64f39776` lên Render Live:** Cần tạo và duyệt release PR `develop → main` (agent không tự merge/push vào `main`). Sau khi deploy xong: kiểm lại `/health`, `/health/ready`, `GET /api/v1/quay/bao-tri/dang-mo` (`401`), tick job `J1–J7`, và đồng bộ `openapi.yaml` phía FE (`F-2`).
2. **Bản sao lưu mới ngày 19/12 & truy vấn trực tiếp Supabase #2:** Cần cài `psql`/`pg_dump` (hoặc khởi động Docker Desktop) và làm mới `SUPABASE_2_TOKEN` nếu muốn truy vấn qua Management API.
3. **Email thật (`K-114`/`K-146`):** Chưa bật `Email__Provider=Http` trên Render Live; cần quyết định nhóm trước D39–D40.
4. **Hồ sơ `D34-N` / `NFR-03` / `D30-L` / `D30-T`:** Theo dõi tiếp tại cổng D38–D40 cùng Vương, Lợi, Long, Thịnh.

