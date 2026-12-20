# D38-K — Hướng dẫn vận hành và minh chứng Backend

- **Ngày thực hiện:** 2026-12-20 (UTC+7)
- **Người thực hiện:** Đinh Nhật Khôi (Backend)
- **Nhánh thực hiện:** `docs/d38-k-van-hanh-va-minh-chung-backend` (tách từ `develop` `58d723f`)
- **Căn cứ:** `KE_HOACH_CHI_TIET_40_NGAY.md` (`D38-K`), `backend-architecture.md` (mục 15–17), `Backend-Conventions.md` (mục 18), `NFR-02`, `NFR-07`, `NFR-08`, cùng minh chứng `D26–D37`.
- **Trạng thái:** **COMPLETED** (hoàn tất tài liệu vận hành và gom minh chứng Backend theo phiên bản hiện hành; các hạn chế thực tế và điều kiện còn mở `K-114`, `K-129`, `NFR-03` được ghi rõ tại mục 9).

> [!IMPORTANT]
> Tài liệu này **không chứa bí mật, khóa API, mật khẩu, token hoặc chuỗi kết nối thật**. Mọi giá trị nhạy cảm chỉ đặt trong `dotnet user-secrets` (máy cá nhân), GitHub Actions Secrets (CI) hoặc Render Environment Variables (production).

---

## 1. Định danh phiên bản và tính nhất quán hợp đồng

| Hạng mục | Giá trị thực tế (kiểm chứng 2026-12-20) | Ghi chú |
|---|---|---|
| `develop` HEAD (nền tạo D38-K) | `58d723f` (`Merge pull request #226 from dl1803/docs/web-huong-dan-d38t`) | CI `backend-ci` run `50525867091` (`success`, `4m30s`) |
| `main` / Render Live | `b7e561f20d31d543ac78cb06b05a0908961d6c6d` · deploy `dep-dciv3ruq1p3s73eo5pdg` | `live` (`branch=main`, `autoDeploy=yes`, `not_suspended`, Finished `2026-12-19T02:55:54Z`) |
| Rollback deploy Render | `dep-dcfn3mq9lscs739gqoj0` (`782216fa520d4ff1b738ea51ab7e2a87df5fc4ca`) | Chỉ dùng khi sự cố nghiêm trọng (xem mục 4.4) |
| `backend/docs/03-database/schema.sql` | SHA-256 `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` | Không đổi so với `main` / RC30 |
| `backend/docs/04-api/openapi.yaml` | SHA-256 raw (CRLF): `0F858DC34DD02BE18AF64EABC0EC68B0BD736D462AB46551AF42E8A75A6AA8D6` | `89` thao tác (đã gồm `GET /api/v1/quay/bao-tri/dang-mo`, `409 DA_DANG_KY_CHO`) |
| `frontend/web/openapi/openapi.yaml` | SHA-256 raw (LF): `AFCB3EC67CDEF9C3E7A9F1687C01D02D40B4F32A1E2CB120512C0DAA9F527419` | **Khớp 100% nội dung sau chuẩn hóa LF** (`F-2` đã đóng sau PR #224) |
| Môi trường runtime | ASP.NET Core `.NET 9` (`mcr.microsoft.com/dotnet/aspnet:9.0`), PostgreSQL `17` (Supabase), Docker trên Render (`plan: free`) | `Dockerfile` kiểm sẵn `/usr/share/zoneinfo/Asia/Ho_Chi_Minh` |

---

## 2. Hướng dẫn cấu hình bằng tên biến (không bí mật)

Toàn bộ tên biến dưới đây đối chiếu trực tiếp từ `backend/src/QuanLyMuonTra.Api/Program.cs`, `XacThucJwt.cs`, `CauHinhBaoMat.cs`, `EmailDependencyInjection.cs`, `LuuTruDependencyInjection.cs` và `render.yaml`.

| Biến môi trường | Bắt buộc | Mặc định / giá trị mẫu | Mục đích & lưu ý |
|---|---|---|---|
| `ConnectionStrings__Default` | Có | `<URI_POOLER_SSL_MAX_POOL_10>` | Chuỗi kết nối PostgreSQL qua connection pooler IPv4 của Supabase, `SSL Mode=Require`, `Maximum Pool Size` nhỏ (khoảng `10`) |
| `ConnectionStrings__Test` | Khi chạy Integration test | `<URI_TEST_DB>` | Chỉ đặt ở `dotnet user-secrets` hoặc GitHub Secret `ConnectionStrings__Test` (CI tự fallback Postgres `16-alpine` cục bộ nếu thiếu secret) |
| `Jwt__Secret` | Có | `<CHUOI_NGAU_NHIEN_TOI_THIEU_32_BYTE>` | Khóa ký HS256; thiếu hoặc `< 32 byte` làm app không khởi động |
| `Jwt__Issuer` | Có | `QuanLyMuonTra.Api` | Có sẵn trong `appsettings.json` |
| `Jwt__Audience` | Có | `QuanLyMuonTra.Web` | Có sẵn trong `appsettings.json` |
| `Supabase__Url` | Khi dùng ảnh thật | `<SUPABASE_PROJECT_URL>` | URL dự án Supabase chứa Storage |
| `Supabase__ServiceRoleKey` | Khi dùng ảnh thật | `<SERVICE_ROLE_KEY>` | Chỉ backend giữ; không đưa xuống client hoặc Git |
| `Email__Provider` | Có (nếu gửi thật) | `Log` (mặc định ở **mọi** môi trường) | `EmailDependencyInjection.cs` mặc định là `Log` kể cả `Production` (và `render.yaml` cũng khai `Log`). Chỉ chấp nhận `Log` hoặc `Http`; giá trị khác làm app lỗi khởi động. **Cảnh báo:** nếu để `Log` ở production, `J7` vẫn đánh dấu outbox `DA_GUI` dù chưa gửi thật và không tự gửi lại (`K-146`). Muốn gửi email thật phải đặt tường minh `Email__Provider=Http` kèm `Email__ApiKey` và `Email__From`. |
| `Email__ApiKey` | Khi `Email__Provider=Http` | `<BREVO_API_KEY>` | Khóa API gọi `https://api.brevo.com/v3/smtp/email` |
| `Email__From` | Khi `Email__Provider=Http` | `<EMAIL_NGUOI_GUI>` | Địa chỉ người gửi đã xác minh với nhà cung cấp |
| `Cors__AllowedOrigins` | Production | `https://quan-ly-muon-tra-web.vercel.app` | Phân tách bằng dấu phẩy; **cấm** ký tự `*` |
| `Scheduler__Bat` | Không | `true` (prod) / `false` (khi test độc lập) | Bật `SchedulerHostedService` (nhịp quét `1` phút) |
| `RateLimitAuth__SoYeuCau` | Không | `30` (trên Render) | Phải đi cặp số nguyên dương với `CuaSoGiay`; áp dụng cho 4 endpoint auth |
| `RateLimitAuth__CuaSoGiay` | Không | `60` (trên Render) | Cửa sổ cố định tính bằng giây cho rate limit auth |
| `Seed__AdminUser` | Tùy chọn | `<TEN_DANG_NHAP_QT>` | Nếu đặt thì bắt buộc đặt kèm `Seed__AdminPassword` |
| `Seed__AdminPassword` | Tùy chọn | `<MAT_KHAU_TOI_THIEU_8_KY_TU>` | `QuanTriVienSeeder` tạo mới nếu chưa tồn tại, **không ghi đè** mật khẩu cũ |
| `ASPNETCORE_ENVIRONMENT` | Có | `Development` / `Production` | `Dockerfile` đặt `Production` |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | Production | `true` | Để đọc đúng IP gốc sau proxy Render |
| `PORT` | Render | `10000` (Render tự truyền) | Số nguyên `1..65535`; app lắng nghe `http://0.0.0.0:{PORT}` |

### 2.1. Dựng môi trường dev cục bộ (Windows PowerShell)

```powershell
Set-Location backend
dotnet restore QuanLyMuonTra.sln
dotnet user-secrets init --project src/QuanLyMuonTra.Api
dotnet user-secrets set "ConnectionStrings:Default" "<URI_DEV_DB>" --project src/QuanLyMuonTra.Api
dotnet user-secrets set "Jwt:Secret" "<CHUOI_TOI_THIEU_32_BYTE>" --project src/QuanLyMuonTra.Api
dotnet user-secrets set "Email:Provider" "Log" --project src/QuanLyMuonTra.Api
dotnet user-secrets set "Scheduler:Bat" "false" --project src/QuanLyMuonTra.Api
dotnet run --project src/QuanLyMuonTra.Api
```

- Khi cần tải/đọc ảnh thật cục bộ, đặt thêm `Supabase:Url` và `Supabase:ServiceRoleKey` trong `user-secrets`.
- Khi chạy Integration test, đặt `ConnectionStrings:Test` trong `user-secrets` của `tests/QuanLyMuonTra.IntegrationTests`.

### 2.2. Cấu hình đang đặt trên Render Live (kiểm chứng 2026-12-20, chỉ đọc tên biến)

- Biến công khai: `Cors__AllowedOrigins=https://quan-ly-muon-tra-web.vercel.app`, `Email__Provider=Http`, `Email__From=[SET]`, `Scheduler__Bat=true`, `RateLimitAuth__SoYeuCau=30`, `RateLimitAuth__CuaSoGiay=60`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`.
- Biến bí mật đã đặt: `ConnectionStrings__Default`, `Jwt__Secret`, `Supabase__Url`, `Supabase__ServiceRoleKey`, `Seed__AdminUser`, `Seed__AdminPassword`, `Email__ApiKey`.

---

## 3. Phân biệt Seed bắt buộc với dữ liệu Demo và quy trình Migration

### 3.1. Seed bắt buộc (chạy cho mọi môi trường)

| Thành phần | Nguồn trong repo | Tác dụng & quy tắc |
|---|---|---|
| Tham số hệ thống, khung phạt (`Nhẹ 15%`, `Vừa 40%`, `Nặng 80%`), quy định mượn chung (`DAI_HOC`, `CAO_HOC`, `DO_AN_TOT_NGHIEP`) | `backend/db/seed-required/quy-dinh-bat-buoc.sql` | Chạy idempotent (`ON CONFLICT DO NOTHING` / `WHERE NOT EXISTS`). **Bắt buộc** có `quy_dinh_muon` với `ma_loai IS NULL` cho mọi `nhom_sinh_vien` để tránh lỗi `K-136` (HTTP 500 ở `/sv/toi` và 5 handler `MuonTra`). |
| Cấu hình giờ mở/đóng cửa quầy (`gio_mo_cua`, `gio_dong_cua`) | API/UI cấu hình tham số hệ thống (hoặc SQL `quy_dinh.tham_so_he_thong`) | `schema.sql` để `gio_mo_cua`, `gio_dong_cua` là `NULL`. **Bắt buộc** thiết lập trước khi giao thiết bị, nếu không API sẽ trả `409 CHUA_CAU_HINH_GIO_QUAY`. Ví dụ minh họa từ chú thích `schema.sql`: `UPDATE quy_dinh.tham_so_he_thong SET gio_mo_cua = '07:30', gio_dong_cua = '17:00' WHERE id = 1;` |
| Tài khoản Quản trị viên khởi tạo | `Seed__AdminUser` + `Seed__AdminPassword` (`QuanTriVienSeeder`) | Tự tạo khi khởi động app nếu `ten_dang_nhap` chưa tồn tại; bỏ qua nếu đã tồn tại. |
| Dữ liệu xác thực sinh viên (`truong_gia_lap`) | Schema `truong_gia_lap` (đồng bộ bởi `J6 DongBoSinhVien`) | **Bắt buộc cho giai đoạn hiện tại** vì `SinhVienModule.cs` luôn đăng ký `ISchoolDirectory` bằng `MockSchoolDirectory`. Nếu bỏ trống schema này, **toàn bộ sinh viên sẽ không đăng nhập được**. Chỉ nạp dữ liệu sinh viên được phép dùng và lưu ý `K-114` về địa chỉ email. |

### 3.2. Dữ liệu Demo / Kiểm thử (KHÔNG chạy cho production sạch)

| Thành phần | Nguồn trong repo | Mục đích |
|---|---|---|
| Dữ liệu thử danh mục, nhà cung cấp, oracle tình trạng kho | `backend/db/seed-demo/C3-du-lieu-thu.sql`, `C3-du-lieu-thu-ncc.sql`, `C3-oracle-tinh-trang-kho.csv` | Dựng dữ liệu thử C3 / UAT nội bộ |
| Bộ dữ liệu và CSV chuẩn nghiệm thu 6 báo cáo | `backend/db/seed-demo/D30-N-ket-qua-chuan/`, `backend/db/nap-du-lieu-nghiem-thu-bao-cao.ps1`, `so-sanh-bao-cao-nghiem-thu.ps1` | Nghiệm thu `D30-N` / `D37-N` trên DB riêng |

### 3.3. Quy trình Migration và kích hoạt role `app_backend`

- Nền `0001_nen` là `backend/docs/03-database/schema.sql` (`35` bảng trong `11` schema).
- **Kiểm tra kích hoạt role `app_backend` sau khi khởi tạo bằng `schema.sql`:** Role trong PostgreSQL dùng chung cho toàn **cluster**, và `schema.sql` chỉ tạo `app_backend` ở trạng thái `NOLOGIN` nếu role chưa tồn tại. Trước khi cấp quyền đăng nhập, kiểm tra trạng thái role hiện tại:
  ```sql
  SELECT rolname, rolcanlogin FROM pg_roles WHERE rolname = 'app_backend';
  ```
  - **Chỉ khi `rolcanlogin = false`** (cluster mới / chưa từng kích hoạt), mới chạy:
    ```sql
    ALTER ROLE app_backend LOGIN PASSWORD '<mat-khau-ngau-nhien-dai>';
    ```
  - **Nếu `rolcanlogin = true`** (đang dùng chung cluster với môi trường khác đã chạy), **không** chạy lệnh đổi mật khẩu để tránh làm gián đoạn kết nối của môi trường đang hoạt động; giữ nguyên mật khẩu hiện có (hoặc tạo role đăng nhập riêng cho từng môi trường).
  Sau đó cấu hình `ConnectionStrings__Default` bằng đúng role đăng nhập (trên Supabase Pooler là `app_backend.<project-ref>`).
- Thay đổi mới (nếu có) đặt tại `backend/db/migrations/NNNN_mo-ta.sql` (bắt đầu từ `0002`, SQL tiến thẳng, không lệnh `BEGIN/COMMIT`, phải `GRANT` cho `app_backend`, bật RLS và policy). Hiện `backend/db/migrations/` chỉ có `README.md` vì `schema.sql` chưa đổi.
- Workflow thủ công `.github/workflows/backend-migrate.yml` chỉ khởi tạo CSDL mới khi chưa có schema `tai_khoan` (dùng secret `DB_ADMIN_PROD` hoặc `DB_ADMIN_TEST`).
- Tự động hóa `QuanLyMuonTra.Migrator` trên pipeline đang `OPEN` theo `K-129` (kiểm chứng Supabase #2 ngày 2026-12-20: `public.lich_su_migration` hiện là `NULL`).

---

## 4. Sao lưu và phục hồi (CSDL, Storage, tài khoản QT, rollback)

### 4.1. Sao lưu và phục hồi PostgreSQL

Script nằm tại `backend/db/sao-luu-csdl.ps1` và `backend/db/khoi-phuc-csdl.ps1` (yêu cầu tài khoản có `BYPASSRLS` và `psql`/`pg_dump`):

```powershell
# Sao lưu (tạo tệp .sql kèm .sha256)
$env:DB_BACKUP_URI = "<SUPABASE_2_ADMIN_CONNECTION_STRING>"
./backend/db/sao-luu-csdl.ps1 -TenBienUri DB_BACKUP_URI
Remove-Item Env:DB_BACKUP_URI

# Khôi phục (chỉ chấp nhận CSDL đích trống và tự đối chiếu .sha256)
$env:DB_RESTORE_URI = "<URI_CSDL_TRONG>"
./backend/db/khoi-phuc-csdl.ps1 -TepSaoLuu "<duong-dan-tep-dump-hoac-sql>" -TenBienUriDich DB_RESTORE_URI
Remove-Item Env:DB_RESTORE_URI
```

> [!IMPORTANT]
> Role PostgreSQL dùng chung cho toàn **cluster**; `schema.sql` và `khoi-phuc-csdl.ps1` chỉ tạo `app_backend` với `NOLOGIN` nếu chưa tồn tại. Sau khi khôi phục, kiểm tra `SELECT rolname, rolcanlogin FROM pg_roles WHERE rolname = 'app_backend';`: **chỉ chạy** `ALTER ROLE app_backend LOGIN PASSWORD '<mat-khau-ngau-nhien-dai>';` khi `rolcanlogin = false`. Nếu `rolcanlogin = true` (ví dụ khôi phục vào CSDL trống cùng cluster với môi trường đang chạy), **không** đổi mật khẩu role đang sử dụng để tránh làm gián đoạn kết nối mới của môi trường đó.

Bản sao lưu đã có cục bộ (ngoài Git, trong `plan/sao-luu-quanly-muon-tra/`):

| Tệp | Kích thước | SHA-256 |
|---|---:|---|
| `D37-K-2026-12-19/csdl-20261219-095341.dump` | `317,023` bytes | `305E7C34C8AE8165529F40D6D73701EFC5EEF3FED5165E5EA8A9921372666C3A` |
| `D27-K-2026-12-09/csdl-20261209-100311.dump` | `216,251` bytes | `93F2E50C1D0AB2BD869C2559FC3D94FEB2E096F40C82593C3A7AF93C732C229E` |
| `csdl-20261212-085933.sql` | `103,591` bytes | `E5A7A4AD11366AF2FED4E4E55D187974EA79FC92367B4629AC2A4C546993027D` |
| `csdl-20261212-090036.sql` | `242,016` bytes | `6FEEAE4F37476087BC6A2377F9651688369CF1AA79070B3E6F7BE21097690112` |

### 4.2. Sao lưu và phục hồi ảnh (Supabase Storage)

Hai bucket được định nghĩa trong `TenBucketAnh.cs`: `thiet-bi-anh` và `tinh-trang-anh`.

```powershell
# Sao lưu manifest.csv và toàn bộ object trong luu_tru.anh_tai_len
$env:DB_BACKUP_URI = "<SUPABASE_2_ADMIN_CONNECTION_STRING>"
$env:Supabase__Url = "<SUPABASE_PROJECT_URL>"
$env:Supabase__ServiceRoleKey = "<SERVICE_ROLE_KEY>"
./backend/db/sao-luu-storage.ps1 -TenBienUri DB_BACKUP_URI -ThuMucDich "<thu-muc-dich>"

# Khôi phục vào bucket gốc (hoặc truyền -BucketDich để thử cô lập)
./backend/db/khoi-phuc-storage.ps1 -ThuMucNguon "<thu-muc-nguon>"
Remove-Item Env:DB_BACKUP_URI, Env:Supabase__Url, Env:Supabase__ServiceRoleKey
```

### 4.3. Khôi phục tài khoản Quản trị viên (QT)

> [!WARNING]
> Hệ thống hiện **chỉ có** API đặt lại mật khẩu cho nhân viên (`DatLaiMatKhauNhanVienHandler`), **chưa có** API đổi hoặc đặt lại mật khẩu cho tài khoản `QUAN_TRI`. Đồng thời `QuanTriVienSeeder` chỉ tạo mới khi `ten_dang_nhap` chưa tồn tại (không ghi đè mật khẩu cũ), và việc gỡ hoặc xoay `Seed__AdminUser` / `Seed__AdminPassword` **không vô hiệu hóa** tài khoản QT đã được tạo trong CSDL.

Quy trình khôi phục khẩn cấp an toàn:
1. Đặt `Seed__AdminUser` sang tên đăng nhập QT tạm mới và `Seed__AdminPassword` mới (`>= 8` ký tự) trên Render rồi restart dịch vụ để tạo tài khoản QT dự phòng.
2. Sau khi xử lý xong sự cố (truy cập và thu hồi phiên cần thiết), quản trị CSDL (quyền admin) phải **trực tiếp khóa tài khoản QT không còn dùng** (cũ hoặc tạm) và thu hồi toàn bộ refresh token liên quan trong CSDL:
   ```sql
   UPDATE tai_khoan.nguoi_dung_he_thong
   SET trang_thai_khoa = 'BI_KHOA'
   WHERE ten_dang_nhap = '<TEN_DANG_NHAP_CAN_KHOA>';

   UPDATE tai_khoan.refresh_token
   SET da_thu_hoi = true
   WHERE chu_so_huu_loai = 'QUAN_TRI'
     AND chu_so_huu_ma = (
       SELECT ma_nguoi_dung::text
       FROM tai_khoan.nguoi_dung_he_thong
       WHERE ten_dang_nhap = '<TEN_DANG_NHAP_CAN_KHOA>'
     )
     AND da_thu_hoi = false;
   ```
3. **Gỡ bỏ hoàn toàn cả hai biến** `Seed__AdminUser` và `Seed__AdminPassword` trên Render sau khi đã xác nhận tài khoản QT chính còn truy cập được. **Không** xoay `Seed__AdminUser` sang tên đăng nhập mới vì `QuanTriVienSeeder` sẽ tự tạo thêm một tài khoản quản trị đang hoạt động ở lần restart kế tiếp; không lưu mật khẩu trong Git.

### 4.4. Xử lý mất kết nối CSDL và đường quay lui (rollback)

1. Gọi `GET /health` và `GET /health/ready` để phân biệt lỗi tiến trình ứng dụng với lỗi CSDL.
2. Kiểm tra dự án Supabase #2 có bị `paused` không; nếu có thì bấm **Restore** trên bảng điều khiển Supabase.
3. Kiểm tra `ConnectionStrings__Default` vẫn trỏ đúng pooler IPv4.
4. Rollback Render về `dep-dcfn3mq9lscs739gqoj0` (`782216fa`) **chỉ dùng khi sự cố nghiêm trọng** vì `schema.sql` tương thích nhưng sẽ làm tái xuất hiện `BR-36`, `BR-60`, `O-D32T-02` và mất endpoint `GET /api/v1/quay/bao-tri/dang-mo`.

---

## 5. Health check, tác vụ nền (Scheduler), email và ảnh

### 5.1. Health endpoints

| Endpoint | Mục đích | Hành vi |
|---|---|---|
| `GET /health` | Liveness / ping giữ thức | Không truy vấn CSDL; trả `200 Healthy` |
| `GET /health/ready` | Readiness | Chạy `CsdlHealthCheck`; kiểm tra kết nối PostgreSQL thật |

### 5.2. Danh sách tác vụ nền (`SchedulerHostedService`, nhịp quét `1` phút)

| Mã / `TenJob` | Chu kỳ | Ghi chú vận hành |
|---|---|---|
| `J1` `NhacHanTra` | `1` phút | Nhắc hạn trả, khử trùng theo `NHAC_HAN:{maPhieu}:{hanTra}` |
| `J2` `DanhDauQuaHan` | `1` phút | Đánh dấu quá hạn, khử trùng theo `QUA_HAN:{maPhieu}` |
| `J3` `KhoaQuyenMuon` | `1` phút | Khóa quyền mượn sinh viên vi phạm/quá hạn quá ngưỡng |
| `J4` `HetHanGiuCho` | `1` phút | Hết hạn giữ chỗ FIFO / phiếu đã duyệt quá hạn |
| `J5` `HetHieuLucPhieuChoDuyet` | `1` phút | Hết hiệu lực phiếu chờ duyệt |
| `J6` `DongBoSinhVien` | `30` phút | Đồng bộ dữ liệu từ `truong_gia_lap` vào `sinh_vien.sinh_vien` |
| `J7` `GuiEmail` | `1` phút | Gửi outbox `thong_bao.thong_bao` (`kenh_gui='EMAIL'`) |
| `J8` `NhacBaoTri` | `1` giờ | Nhắc lịch bảo trì đến hạn |
| `J9` `DonAnhMoCo` | `1` ngày | Dọn object ảnh mồ côi trên Storage; giữ dòng DB nếu xóa Storage lỗi |

### 5.3. Vận hành email và cảnh báo `K-114` / `K-146`

- `Email__Provider=Http` gọi Brevo (`https://api.brevo.com/v3/smtp/email`), thử lại theo giãn cách với các dòng `LOI` và dừng ở `LOI_VINH_VIEN` sau giới hạn lần thử.
- **Cảnh báo `K-146`:** **KHÔNG** chuyển `Email__Provider=Log` để tạm dừng khi còn email cần gửi thật, vì `LogEmailSender` trả thành công khiến `J7` đánh dấu `DA_GUI` vĩnh viễn. Nếu cần ngừng gọi API ngoài mà vẫn giữ hàng đợi, giữ `Email__Provider=Http` và đặt `Scheduler__Bat=false` (các dòng mới nằm lại an toàn ở `CHO_GUI`).
- **Kiểm chứng `K-114` trên Supabase #2 (2026-12-20, chỉ đọc domain, không in PII):**
  - `sinh_vien.sinh_vien`: `student.edu.vn` (`15`), `example.test` (`14`), `gm.uit.edu.vn` (`9`), `gmail.com` (`1`).
  - `tai_khoan.nguoi_dung_he_thong`: `example.com` (`1`), `example.test` (`1`), `school.edu.vn` (`1`).
  - Vì vẫn tồn tại domain mẫu/ngoài nhóm (`student.edu.vn`, `example.test`, `example.com`, `school.edu.vn`) trong khi Render đang bật `Email__Provider=Http`, **`K-114` vẫn `OPEN`** và cần nhóm chốt danh sách email thử trước khi phát sinh thông báo mới.

### 5.4. Xử lý dịch vụ ngủ (Render Free Tier)

- **Ping chính:** dịch vụ giám sát ngoài gọi `GET /health` mỗi `5–10` phút (dưới ngưỡng ngủ `15` phút).
- **Ping dự phòng:** `.github/workflows/keep-awake.yml` chạy lịch `cron: "7-57/10 * * * *"`, gọi `$API_URL/health` (timeout `90s`). Lượt chạy gần nhất ghi nhận `2026-12-20T00:52:30Z` (`success`, `16s`).
- **Quy trình trước buổi demo/bảo vệ:** gọi `GET /health` và `GET /health/ready` trước `3–5` phút; kiểm tra log job 1 phút gần nhất và trạng thái Supabase #2 không `paused`.

---

## 6. Tổng hợp minh chứng kiểm thử theo phiên bản

| Nhóm kiểm tra | Phiên bản / nền | Bằng chứng thực tế | Trạng thái |
|---|---|---|---|
| **Build & Format** | `develop` `58d723f` (CI `50525867091`) / `main` `b7e561f` (CI `50434030151`) | `dotnet format --verify-no-changes` exit `0`, `dotnet build -c Release` `0 Warning, 0 Error` | **PASSED** |
| **Unit tests** | `64f3977` / `3ce9970b` / `b7e561f` | `642/642` Passed (`QuanLyMuonTra.UnitTests`) | **PASSED** |
| **Architecture tests** | `64f3977` / `3ce9970b` / `b7e561f` | `7/7` Passed (`QuanLyMuonTra.ArchitectureTests`) | **PASSED** |
| **Integration CI đầy đủ** | `develop` `64f3977` (CI `50432037270`) | `1118/1127` Passed (`9` skipped, `0` failed) | **PASSED** |
| **Integration `MuonTra` & NFR-06** | `3ce9970b` (`D37-V`) | `muontra-toan-bo` `376/376`; `nfr06` `20/20` (`chongLan=False`); `d22v-d36v` `16/16`; `e2e2-hang-cho` `70/70`; `hop-dong` `19/19` | **PASSED** |
| **Integration 4 module & báo cáo** | `3ce9970b` (`D37-N`) | Lượt chạy gộp: `274 Passed / 4 Failed / 3 Skipped / 281 Total` (`3` ca `DanhMuc` lỗi cũ trên DB test dùng chung + `1` ca `D23NLichSuAnhBaoCaoThatTests` lỗi ở lượt chạy gộp, chạy riêng `1/1 Passed`, nguyên nhân gốc chưa xác nhận). Riêng đối chiếu 6 báo cáo local đạt `48/48` phép kiểm và Live số dòng đạt `6/6` (`json/csv/xlsx`). | **FAIL (lượt chạy gộp, theo `D37-N`)** |
| **Bảo mật & phân quyền (NFR-01/02/05)** | `46df0fd` (`D35-K`) + `3ce9970b` (`D37-K/V`) | `19/19` bảo mật/phân quyền/NFR-02/05 PASS; `ManifestOperationTests` (`89` op) & `MaTranPhanQuyenOpenApiTests` PASS | **PASSED** |
| **Kiểm thử tải (NFR-03)** | `ab55c19` (`D28-V`, kế thừa từ `D26-K`) | k6 `100 VU` (`nfr03-tai-100vu.js`), `6/6` ngưỡng vượt `p95 < 1500 ms` trên Render free | **FAILED (giới hạn hạ tầng free)** |
| **UAT 4 luồng (E2E-1..4)** | `D31–D34`, cập nhật sau sửa lỗi `D36–D37` | Các bản sửa `BR-36` (`D36-V`), `BR-60` (`D36-K`), `G3` (`D36-N`) đã xanh trên CI/integration test (`b7e561f` live mới smoke endpoint). Riêng **`E2E-2` trên Render Live chưa được kiểm chứng trực tiếp** (`D37-V` ghi **`BLOCKED`**; chỉ đạt `70/70` trên host test). Web `F-2` đã đồng bộ (`PR #224`), `D38-T` đã gộp (`PR #226`); Android `PR #217` (`D38-L`) đang mở. | **CHƯA ĐÓNG HOÀN TOÀN (`E2E-2` Live: `BLOCKED` theo `D37-V`)** |

---

## 7. Minh chứng kiểm tra Live & SQL chỉ đọc (2026-12-20)

| Kiểm tra | Nguồn / lệnh | Kết quả thực tế | Trạng thái |
|---|---|---|---|
| `GET /health` | `https://quan-ly-muon-tra-api.onrender.com/health` | `200 Healthy` | **PASSED** |
| `GET /health/ready` | `https://quan-ly-muon-tra-api.onrender.com/health/ready` | `200 Healthy` | **PASSED** |
| Log lỗi hậu triển khai | Render Logs API (`level=error`, từ `2026-12-19T02:56:00Z`) | `0` bản ghi lỗi | **PASSED** |
| Log scheduler gần nhất | Render Logs API (`2026-12-20T02:17:50Z–02:18:52Z`) | `J1`, `J2`, `J3`, `J4`, `J5`, `J7` chạy đủ nhịp `1` phút, không lỗi | **PASSED** |
| `K-136` thiếu quy định chung | SQL chỉ đọc Supabase #2 | `0` nhóm sinh viên thiếu `quy_dinh_muon` (`ma_loai IS NULL`) | **PASSED** |
| `thong_bao.thong_bao` (`EMAIL`) | SQL chỉ đọc Supabase #2 | `70` dòng `DA_GUI` (lần cuối `2026-12-16 01:06:45+00`), `0` `CHO_GUI`/`LOI`/`LOI_VINH_VIEN` | **PASSED** |
| `luu_tru.anh_tai_len` | SQL chỉ đọc Supabase #2 | `21` dòng | **PASSED** |
| `nhat_ky.nhat_ky_he_thong` | SQL chỉ đọc Supabase #2 | `892` dòng (mới nhất `2026-12-19 07:38:27+00`) | **PASSED** |
| `public.lich_su_migration` | SQL chỉ đọc Supabase #2 | `NULL` (đúng trạng thái `K-129` chưa tự động hóa `Migrator`) | **GHI NHẬN (`K-129`)** |
| `keep-awake` | GitHub Actions (`main`) | Run `50561739026` (`2026-12-20T00:52:30Z`, `success`) | **PASSED** |

---

## 8. Liên kết tài liệu đã đối chiếu

- Kiến trúc & quy ước: [backend-architecture.md](../02-architecture/backend-architecture.md), [Backend-Conventions.md](../02-architecture/Backend-Conventions.md), [Authorization.md](../02-architecture/Authorization.md).
- Dữ liệu & hợp đồng: [DatabaseDesign.md](../03-database/DatabaseDesign.md), [schema.sql](../03-database/schema.sql), [API-Notes.md](../04-api/API-Notes.md), [openapi.yaml](../04-api/openapi.yaml).
- Bàn giao & minh chứng liên quan: [D26-K](D26-K-ban-giao-do-tai-va-diem-nghen-ha-tang.md), [D27-K](D27-K-ban-giao-kiem-nang-cap-migration-va-phuc-hoi-csdl.md), [D28-V](D28-V-ban-giao-do-lai-100vu-va-kiem-luong-muon-tra.md), [D30-K](D30-K-ban-giao-chot-ung-vien-rc30.md), [D31-K](D31-K-ban-giao-uat-luong-1-dat-truoc-duyet-giao-tra.md), [D32-K](D32-K-ban-giao-uat-luong-2-hang-cho-va-moc-thoi-gian.md), [D33-K](D33-K-ban-giao-uat-luong-3-vi-pham-nop-phat-mo-khoa.md), [D34-K](D34-K-ban-giao-uat-luong-4-bao-tri-thanh-ly-va-bao-cao.md), [D35-K](D35-K-tong-hop-uat-va-quyet-dinh-phat-hanh.md), [D37-K](D37-K-ban-giao-kiem-lai-va-trien-khai-ung-vien.md), [D37-V](D37-V-ban-giao-kiem-lai-tich-hop-cuoi.md), [D37-N](D37-N-ban-giao-kiem-lai-sua-loi-va-hoi-quy-bao-cao.md).
- Quy trình migration: [backend/db/migrations/README.md](../../db/migrations/README.md).
- CI/CD & triển khai: [render.yaml](../../../render.yaml), [backend-ci.yml](../../../.github/workflows/backend-ci.yml), [backend-migrate.yml](../../../.github/workflows/backend-migrate.yml), [keep-awake.yml](../../../.github/workflows/keep-awake.yml).

---

## 9. Giới hạn thực tế và mục còn mở cho D39–D40

1. **Hạ tầng Render Free Tier:** Tự ngủ sau `15` phút không có traffic (độ trễ đánh thức ~`1` phút, job có thể trễ khi ping hụt); **NFR-03** (`p95 < 1500 ms` ở `100 VU`) không đạt trên gói miễn phí (`D28-V`).
2. **Email thật (`K-114` / `J7`):** Render Live đang bật `Email__Provider=Http`, nhưng Supabase #2 còn chứa email domain mẫu (`student.edu.vn`, `example.test`, `example.com`, `school.edu.vn`) và `J7` trên bản `b7e561f` mới xử lý `0` dòng; cần chốt chính sách dữ liệu email và xác nhận 1 lượt gửi/nhận thật end-to-end.
3. **Migration tự động (`K-129`):** Chưa gắn `QuanLyMuonTra.Migrator` vào pipeline triển khai (`public.lich_su_migration` trên Supabase #2 là `NULL`).
4. **Hạng mục ngoài Backend đang mở:** PR Android `#217` (`D38-L`), `#213` (`D37-L`), `#206` (`D36-L`), `#205` (`D35-L`) và việc chốt cuối cùng tại `D39–D40` (dựng từ bản sao sạch, diễn tập bàn giao, rà soát GO/NO-GO).
5. **Nhắc lại về `D37-N`:** Còn 3 ca `DanhMuc` lỗi cũ trên DB test dùng chung (xem `D37-N`), 1 ca `D23N` fail ở lượt gộp nhưng pass khi chạy riêng (`1/1`), và khóa `FOR UPDATE` ở `CapNhatGiaTri` chưa có ca test đua đồng thời.

