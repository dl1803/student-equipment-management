# Bàn giao D37-K — Kiểm lại sửa lỗi ngày 36, kiểm tra bản ứng viên và hướng dẫn khôi phục

- **Ngày thực hiện:** 2026-12-19 (UTC+7)
- **Người thực hiện:** Đinh Nhật Khôi (Backend)
- **Nhánh thực hiện:** `docs/d37-k-kiem-lai-va-trien-khai-ung-vien` (tách từ `develop` `64f397761ab1d07098acd809b4c83eea5e6ffd7b`)
- **Căn cứ:** `KE_HOACH_CHI_TIET_40_NGAY.md` (`D37-K`), `backend-architecture.md` (mục 7.4, 10, 16), `Backend-Conventions.md` (mục 18), `D35-K-tong-hop-uat-va-quyet-dinh-phat-hanh.md`, `D36-V-ban-giao-sua-loi-br36-va-on-dinh-d27v.md`.
- **Kết luận D37-K:** **PARTIALLY COMPLETED** — Toàn bộ bản sửa ngày 36 (`PR #218`, `#219`, `#220`) đã xanh trên CI `develop` (`run 50432037270`), CI `main` (`run 50434030151`) và kiểm thử tích hợp cục bộ trên Supabase #1 (`20/20`). Bản ứng viên `b7e561f2` (`Merge pull request #221 from dl1803/develop`) đã được triển khai **live** trên Render (`dep-dciv3ruq1p3s73eo5pdg`), smoke đạt `/health`, `/health/ready`, `/api/v1/auth/toi` (`401`), `/api/v1/quay/bao-tri/dang-mo` (`401`), log scheduler hậu triển khai (`04:00–04:01Z`) chạy ổn định không lỗi. Đã tạo và kiểm checksum bản sao lưu mới ngày 19/12 qua Docker (`postgres:17-alpine`). **Còn chờ xác minh:** (1) đối soát địa chỉ người nhận thực tế trên Supabase #2 theo điều kiện `K-114` (do `Email__Provider=Http` đã được bật trên Render nhưng `K-114` chưa có bằng chứng đóng); (2) xác nhận một lượt gửi/nhận email thật end-to-end (`J7` hiện xử lý `0` phần tử sau triển khai).

---

## 1. Manifest bản ứng viên và phạm vi thay đổi

| Hạng mục | Giá trị thực tế | Trạng thái |
|---|---|---|
| Candidate trên `develop` | `64f397761ab1d07098acd809b4c83eea5e6ffd7b` (sau PR #220) | CI xanh, sẵn sàng mở PR `develop → main` |
| `main` hiện hành | `b7e561f20d31d543ac78cb06b05a0908961d6c6d` (sau PR #221 `develop → main`) | CI xanh (`run 50434030151`) |
| Render Live (`srv-dc2gd7mk1f9s73fu12i0`) | Deploy `dep-dciv3ruq1p3s73eo5pdg` · Commit `b7e561f20d31d543ac78cb06b05a0908961d6c6d` (`2026-12-19T02:55:54Z`) | `live` (`branch=main`, `autoDeploy=yes`) |
| SHA-256 `backend/docs/03-database/schema.sql` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` | Không đổi so với `main` — không cần migration |
| SHA-256 `backend/docs/04-api/openapi.yaml` | `0F858DC34DD02BE18AF64EABC0EC68B0BD736D462AB46551AF42E8A75A6AA8D6` | `89` thao tác (thêm `GET /api/v1/quay/bao-tri/dang-mo`, `409 DA_DANG_KY_CHO`) |
| Phạm vi runtime `main..develop` | `22` file thuộc `backend/src`, `backend/docs/04-api` (`+315 / -11` dòng): PR #209 (`O-D32T-02`), PR #218 (`G3`, `O-D34T-02`), PR #219 (`BR-36`), PR #220 (`BR-60`) | Không đổi `render.yaml`, `.github/`, `backend/db/` |
| Đường quay lui (rollback) | Render deploy `dep-dcfn3mq9lscs739gqoj0` (`782216fa520d4ff1b738ea51ab7e2a87df5fc4ca`) | Lược đồ CSDL tương thích (`schema.sql` không đổi), nhưng **quay lui mã nguồn làm tái xuất hiện lỗi `BR-36`, `BR-60`, `O-D32T-02` và mất endpoint `GET /api/v1/quay/bao-tri/dang-mo`** — xem điều kiện ở mục 5.2 |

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
| GitHub Actions CI `main` (`b7e561f`) | Run `50434030151` (`backend-ci`) | `completed` / `success` |
| PR mở hướng `main` | `gh pr list --base main --state open` | PR #221 đã merge vào `main` |

---

## 3. Kiểm tra nhanh Render Live, tác vụ nền và email

- **Smoke HTTP** (`https://quan-ly-muon-tra-api.onrender.com`, ngày 2026-12-19 sau deploy `dep-dciv3ruq1p3s73eo5pdg`):
  - `GET /health` → `"Healthy"`
  - `GET /health/ready` → `"Healthy"`
  - `GET /api/v1/auth/toi` (không token) → `401`
  - `GET /api/v1/quay/bao-tri/dang-mo` (không token, endpoint mới PR #218) → `401`
- **Cấu hình an toàn trên Render** (đọc tên biến và giá trị không nhạy cảm qua Render API):
  - `Cors__AllowedOrigins=https://quan-ly-muon-tra-web.vercel.app`
  - `Scheduler__Bat=true`
  - `Email__Provider=Http`, `Email__From=nhatkhoi30@gmail.com`, `Email__ApiKey=[REDACTED_SET]` *(đã nạp từ `dotnet user-secrets` của `QuanLyMuonTra.IntegrationTests` và deploy thành công, không lỗi khởi động; **lưu ý `K-114` OPEN:** chưa có bằng chứng đối soát toàn bộ email trong dữ liệu `sinh_vien`/`nguoi_dung_he_thong` trên Supabase #2 đều do nhóm kiểm soát — cần xác minh hoặc chuyển lại chế độ dừng gửi an toàn trước khi phát sinh thông báo UAT)*
  - `RateLimitAuth__SoYeuCau=30`, `RateLimitAuth__CuaSoGiay=60`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`
  - Các biến bí mật đã đặt: `ConnectionStrings__Default`, `Jwt__Secret`, `Supabase__Url`, `Supabase__ServiceRoleKey`, `Seed__AdminUser`, `Seed__AdminPassword`
- **Lần chạy job hậu triển khai trên `dep-dciv3ruq1p3s73eo5pdg` (`b7e561f2`)** (Render Logs API, `2026-12-19T04:00:49Z–04:01:53Z`, sau khi bản mới live lúc `02:55:54Z`):
  - `J1 NhacHanTra`: `0` phần tử (`526–528 ms`)
  - `J2 DanhDauQuaHan`: `0` phần tử (`704–706 ms`)
  - `J3 KhoaQuyenMuon`: `0` phần tử (`881–938 ms`)
  - `J4 HetHanGiuCho`: `0` phần tử (`705 ms`)
  - `J5 HetHieuLucPhieuChoDuyet`: `0` phần tử (`525–529 ms`)
  - `J7 GuiEmail`: `0` phần tử (`886–2448 ms` — **chưa kiểm chứng lượt gửi/nhận email thật trên bản mới**)
- **Log mức `error` từ sau triển khai (`2026-12-19T02:56:00Z` trở đi):** `0` bản ghi.
- **Keep-awake:** workflow `keep-awake` trên `main` chạy gần nhất `2026-12-18T23:33:01Z` (`success`).

---

## 4. Trạng thái bản sao lưu

- **Bản sao lưu mới ngày 2026-12-19 (đã tạo qua `docker run postgres:17-alpine pg_dump`):**
  - Tệp: `plan/sao-luu-quanly-muon-tra/D37-K-2026-12-19/csdl-20261219-095341.dump` (lưu kèm `.sha256`, `plan/` nằm trong `.gitignore`).
  - Kích thước: `317,023` bytes · `pg_restore --list`: `35` mục `TABLE DATA`.
  - SHA-256: `305E7C34C8AE8165529F40D6D73701EFC5EEF3FED5165E5EA8A9921372666C3A`.
- **Kiểm tra chỉ đọc Supabase #2 (qua `psql` trong `postgres:17-alpine`):**
  - `thong_bao.thong_bao` (`kenh_gui='EMAIL'`): `70` dòng `DA_GUI` (lần cuối `2026-12-16 01:07:04.2649+00`), `0` dòng `CHO_GUI`/`LOI`/`LOI_VINH_VIEN`.
  - `public.lich_su_migration`: `NULL` (đúng `K-129`).
  - `luu_tru.anh_tai_len`: `21` dòng.
  - `nhat_ky.nhat_ky_he_thong` (7 ngày gần nhất): hoạt động gần nhất `SUA` lúc `2026-12-17 12:27:50.920431+00`.
- **Bản sao lưu cũ đã kiểm chứng SHA-256** trong `plan/sao-luu-quanly-muon-tra/`:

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
4. Nếu sự cố nghiêm trọng xảy ra ngay sau đợt deploy `b7e561f2` và buộc phải rollback về `dep-dcfn3mq9lscs739gqoj0` (`782216fa`), cần biết rõ:
   - Lược đồ CSDL vẫn tương thích (`schema.sql` không đổi), nên không cần rollback migration.
   - **Cảnh báo hồi quy nghiệp vụ:** bản `782216fa` có trước PR #209, #218, #219, #220. Quay về bản này sẽ **tái xuất hiện** lỗi `BR-36` (rời/chuyển lượt giữ chỗ quá hạn làm mất vi phạm `KHONG_DEN_NHAN`), lỗi `BR-60` (tính bồi thường `MAT` theo giá hiện hành thay vì giá lúc ghi nhận mất), lỗi `O-D32T-02` (cho đăng ký trùng hàng chờ) và **mất endpoint** `GET /api/v1/quay/bao-tri/dang-mo` (`G3`).
   - **Điều kiện sử dụng rollback:** chỉ dùng khi hệ thống ngưng hoạt động nghiêm trọng không khắc phục nhanh được; trong thời gian chạy bản cũ phải tạm dừng/rà soát lại các nghiệp vụ rời/chuyển lượt quá hạn, lập biên bản mất thiết bị sau đổi giá và khẩn trương hotfix tiến lên (forward fix).
   - Nếu dữ liệu hỏng, khôi phục từ bản sao lưu đã xác minh SHA-256 vào CSDL trống bằng `backend/db/khoi-phuc-csdl.ps1`.

### 5.3. Lỗi nhà cung cấp email
Căn cứ `EmailDependencyInjection.cs` và `GuiEmailJob.cs`:
1. Ứng dụng chấp nhận `Email__Provider` là `Log` (mặc định, ghi log không gửi thật) hoặc `Http` (yêu cầu đủ `Email__ApiKey` và `Email__From`). Giá trị khác làm ứng dụng không khởi động được.
2. Khi dùng `Http` và nhà cung cấp gặp lỗi tạm thời, `GuiEmailJob` (`J7`, chạy mỗi 1 phút, tối đa `50` dòng/tick) tự chuyển dòng lỗi sang `LOI` và thử lại với giãn cách `1`, `5`, `15`, `60` phút (tối đa `5` lần), sau đó chuyển `LOI_VINH_VIEN` và ghi log mức `Warning`. Các dòng kẹt ở `DANG_GUI` quá `5` phút tự được phục hồi ở lượt quét kế tiếp.
3. **Cách xử lý khẩn cấp mà không làm mất lượt gửi:**
   - **Cảnh báo (`K-146`):** KHÔNG chuyển `Email__Provider=Log` để tạm dừng khi còn email cần gửi thật. `LogEmailSender` luôn trả thành công sau khi ghi log, nên `J7` sẽ đánh dấu các dòng trong outbox là `DA_GUI`. Khi bật lại `Http`, `J7` chỉ chọn `CHO_GUI` hoặc `LOI` đến hạn nên toàn bộ email cấp lượt FIFO/nhắc hạn/biên bản đã bị đánh dấu `DA_GUI` trong lúc bật `Log` sẽ **bị bỏ qua vĩnh viễn** (không tự gửi lại).
   - **Phương án giữ hàng đợi và gửi bù:**
     1. Nếu nhà cung cấp lỗi (hết hạn mức, khóa bị thu hồi): **giữ `Email__Provider=Http`** để các bản ghi thất bại nằm lại ở `LOI` / `LOI_VINH_VIEN` (không mất dấu), hoặc nếu cần ngừng gọi API ngoài hoàn toàn và chấp nhận dừng tạm toàn bộ job định kỳ thì đặt `Scheduler__Bat=false` (mọi dòng mới vẫn nằm an toàn ở `CHO_GUI`).
     2. Sau khi xoay khóa mới hoặc khôi phục nhà cung cấp (và bật lại `Scheduler__Bat=true` nếu đã tắt), truy vấn kiểm tra các dòng `LOI` / `LOI_VINH_VIEN` trong `thong_bao.thong_bao` (`kenh_gui='EMAIL'`).
     3. Với các dòng `LOI_VINH_VIEN` cần gửi bù, cập nhật có chủ đích `trang_thai_gui='CHO_GUI'`, `so_lan_thu=0` theo đúng phạm vi `ma_thong_bao` để `J7` gửi lại ở lượt quét kế tiếp.
   - Các nghiệp vụ chính không bị lỗi khi gửi email thất bại.

---

## 6. Blockers và mục còn mở chuyển sang D38

1. **Đối soát điều kiện `K-114` cho `Email__Provider=Http`:** Chưa có bằng chứng xác nhận toàn bộ địa chỉ email trong dữ liệu `sinh_vien`/`nguoi_dung_he_thong` trên Supabase #2 đều do nhóm kiểm soát. Cần chạy kiểm tra domain/địa chỉ trên Supabase #2 và chốt với nhóm trước khi phát sinh thông báo UAT (nếu chưa đạt điều kiện `K-114`, chuyển về tạm dừng an toàn thay vì gửi ra ngoài).
2. **Xác nhận gửi/nhận email thật end-to-end:** `J7` trên bản `dep-dciv3ruq1p3s73eo5pdg` mới ghi nhận `0` phần tử xử lý; mục kiểm chứng email thật vẫn ở trạng thái **chờ xác minh** cho tới khi có bằng chứng lượt gửi `Http` và hộp thư nhận thành công.
3. **Đồng bộ `openapi.yaml` phía FE (`F-2`):** Bản API mới trên Render Live đã có `GET /api/v1/quay/bao-tri/dang-mo` và `409 DA_DANG_KY_CHO`; FE cần hoàn tất PR `#216` (`D37-T`) và kiểm lại trên Vercel/Android.
4. **Hồ sơ `D34-N` / `NFR-03` / `D30-L` / `D30-T`:** Theo dõi tiếp tại cổng D38–D40 cùng Vương, Lợi, Long, Thịnh.

