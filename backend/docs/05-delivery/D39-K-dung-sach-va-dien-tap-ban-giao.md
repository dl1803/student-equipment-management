# D39-K — Dựng từ bản sao sạch và diễn tập bàn giao Backend

- **Ngày thực hiện:** 2026-12-21 (UTC+7)
- **Người thực hiện:** Đinh Nhật Khôi (Backend)
- **Nhánh thực hiện:** `docs/d39-k-dung-sach-va-dien-tap-ban-giao` (tách từ `develop` `111a9db`)
- **Căn cứ:** `KE_HOACH_CHI_TIET_40_NGAY.md` (`D39-K`), `backend-architecture.md` (mục 16–17), `Backend-Conventions.md` (mục 18), `D38-K`, `D38-V`, `D38-N`, `D38-L`, `D38-T`.
- **Trạng thái:** **PARTIALLY COMPLETED** (hoàn tất dựng từ checkout sạch, đối chiếu checksum mã/build/migration/hợp đồng, kiểm nhanh API Live, xác nhận sao lưu/đường quay lui và danh sách lỗi còn mở; phần diễn tập trực tiếp với bản dựng Web/Android mới còn phụ thuộc `K38T-01` (Vercel chưa redeploy) và lịch diễn tập cùng nhóm D39-V/N/L/T).

> [!IMPORTANT]
> Tài liệu này **không chứa bí mật, khóa API, mật khẩu, token hoặc chuỗi kết nối thật**. Quá trình kiểm chứng không đặt lại hay chỉnh sửa CSDL production (`Supabase #2`).

---

## 1. Prerequisites và trạng thái nhánh/PR

| Đầu ra trước | Trạng thái | Ghi chú |
|---|---|---|
| `D38-K` (Khôi) | Đã hợp nhất (`4e0a8d2`, PR `#227`) | Hướng dẫn vận hành và minh chứng Backend |
| `D38-V` (Vương) | Đã hợp nhất (`develop`) | Bản đồ nghiệp vụ và dữ liệu `MuonTra` |
| `D38-N` (Lợi) | Đã hợp nhất (`369ae47`, PR `#229`) | Hướng dẫn dữ liệu và 6 báo cáo |
| `D37-L` / `D38-L` (Long) | Đã hợp nhất (`30ed4e6` PR `#213`, `111a9db` PR `#217`) | Hiện `0` PR đang mở trên GitHub |
| `D37-T` / `D38-T` (Thịnh) | Đã hợp nhất (`58d723f`, PR `#226`) | Vercel vẫn phục vụ bản dựng cũ (`K38T-01`) |

So sánh `origin/main` (`b7e561f20d31d543ac78cb06b05a0908961d6c6d`) với `origin/develop` (`111a9db6ab61cc63a9e6c1aa7e9e3e2106318e85`) trên `backend/src`, `backend/db`, `backend/docs/03-database`, `backend/docs/04-api`, `frontend/web/openapi`:
- **Backend & DB & OpenAPI gốc:** `0` tệp khác biệt (cùng phiên bản với bản đang chạy trên Render Live).
- **Web OpenAPI:** chỉ có `frontend/web/openapi/openapi.yaml` (`+76/-1` dòng) đã được đồng bộ trên `develop` để đóng `F-2`.

---

## 2. Kết quả dựng từ checkout sạch

Thực hiện `git clone --no-hardlinks` nhánh `docs/d39-k-dung-sach-va-dien-tap-ban-giao` (commit `111a9db6ab61cc63a9e6c1aa7e9e3e2106318e85`) vào thư mục tạm sạch `%TEMP%\d39k-clean` (công cụ: .NET SDK `9.0.305` khớp `global.json` `9.0.100`, `rollForward: latestFeature`):

| Bước kiểm tra | Lệnh | Kết quả thực tế | Trạng thái |
|---|---|---|---|
| Restore | `dotnet restore QuanLyMuonTra.sln --verbosity quiet` | Exit `0` | **PASSED** |
| Format | `dotnet format QuanLyMuonTra.sln --verify-no-changes --no-restore` | Exit `0` | **PASSED** |
| Build Release | `dotnet build QuanLyMuonTra.sln -c Release --no-restore` | `0 Warning(s), 0 Error(s)` (`12.31s`) | **PASSED** |
| Unit tests | `dotnet test tests/QuanLyMuonTra.UnitTests -c Release --no-build` | `642 Passed, 0 Failed, 0 Skipped` (`1s`) | **PASSED** |
| Architecture tests | `dotnet test tests/QuanLyMuonTra.ArchitectureTests -c Release --no-build` | `7 Passed, 0 Failed, 0 Skipped` (`1s`) | **PASSED** |
| Kiểm hợp đồng/OpenAPI (không đụng DB) | `dotnet test tests/QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "ManifestOperationTests\|MaTranPhanQuyenOpenApiTests\|BonModuleDoiChieuOpenApiTests"` | `4 Passed, 0 Failed, 0 Skipped` (`710ms`) | **PASSED** |
| Khởi động API từ checkout sạch nối `Supabase #1` (theo cấu hình `D38-K`) | Clone sạch `ed4297e` (`%TEMP%\d39k-reverify`), đặt `ConnectionStrings__Default`=`SUPABASE_1_CONNECTION_STRING`, `Jwt__Secret` ngẫu nhiên 48 byte, `Email__Provider=Log`, `Scheduler__Bat=false`, `Cors__AllowedOrigins=http://localhost:3000`; gọi `curl.exe` | `API_STARTED=True`, `/health` → `200 Healthy`, `/health/ready` (`Supabase #1`) → `200 Healthy`, `/api/v1/quay/bao-tri/dang-mo` (không token) → `401 CHUA_XAC_THUC`, CORS preflight `http://localhost:3000` → `204` | **PASSED** (smoke công khai) |
| Kiểm thử tích hợp DB sạch (CI) | GitHub Actions `backend-ci` run `50639083130` (`111a9db`, `develop`) | Chạy trên container `postgres:16-alpine` sạch (không phải PostgreSQL 17 / `Supabase #1` và không kiểm bước cấu hình biến `D38-K`); build bundle migration, nạp schema và chạy full `dotnet test -c Release --no-build` thành công (`14:43:40Z–14:47:08Z`) | **PASSED (chỉ CI `postgres:16-alpine`)** |
| `IntegrationTests` có đụng DB trên `Supabase #1` (không reset) | Chưa chạy trong `D39-K` (lượt `D39-K` mới kiểm metadata + `/health/ready` qua API dựng sạch) | Chưa có bằng chứng đọc/ghi tích hợp trên `Supabase #1` từ checkout sạch | **CHƯA KIỂM CHỨNG** |
| Kiểm kết nối DB test tách biệt | `SUPABASE_1_CONNECTION_STRING` (`mpmmhxefphacqccgdgip`) | Khác `SUPABASE_2_REF` (`qkymogudgoeqhuwpvnbj`), kết nối thành công (`db=postgres`, `tai_khoan_tables=5`, `has_thiet_bi=1`); không đặt lại | **PASSED (chỉ đọc metadata)** |
| Smoke có xác thực với client `D38-T`/`D38-L` cục bộ | Chưa chạy trong `D39-K` (cần dựng Web `D38-T` / Android `D38-L` nối API cục bộ) | Chưa kiểm luồng đăng nhập và thao tác thật từ client ứng viên ngày 38 | **CHƯA KIỂM CHỨNG** |

> [!NOTE]
> Máy cục bộ hiện không bật Docker Desktop daemon và chưa cài `psql`/`pg_dump` trong `PATH`, nên bước dựng CSDL kiểm thử sạch hoàn toàn mới chỉ được kiểm chứng trên `postgres:16-alpine` qua GitHub Actions `backend-ci` run `50639083130` (commit `111a9db`). Phần kiểm chứng trực tiếp trên `Supabase #1` (`PostgreSQL 17`) trong `D39-K` mới dừng ở khởi động API sạch + `/health/ready` + đọc metadata; chưa chạy bộ `IntegrationTests` có đụng DB trên `Supabase #1` và chưa smoke có xác thực với client `D38-T`/`D38-L`.

---

## 3. Đối chiếu checksum mã, build, migration và hợp đồng

| Tệp / Artifact | Kích thước | SHA-256 (RAW) | SHA-256 (chuẩn hóa LF) | Ghi chú |
|---|---:|---|---|---|
| `backend/docs/03-database/schema.sql` | — | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` | `1CAF39D21926629FC91904890CE11C5B09D1BF46C7F59DF6237ED108DFFD5EB3` | Khớp `D38-K` & `D38-N` |
| `backend/docs/04-api/openapi.yaml` | — | `0F858DC34DD02BE18AF64EABC0EC68B0BD736D462AB46551AF42E8A75A6AA8D6` | `AFCB3EC67CDEF9C3E7A9F1687C01D02D40B4F32A1E2CB120512C0DAA9F527419` | `89` `operationId`, khớp `D38-K` & `D38-N` |
| `frontend/web/openapi/openapi.yaml` | — | `AFCB3EC67CDEF9C3E7A9F1687C01D02D40B4F32A1E2CB120512C0DAA9F527419` | `AFCB3EC67CDEF9C3E7A9F1687C01D02D40B4F32A1E2CB120512C0DAA9F527419` | Khớp 100% sau chuẩn hóa LF (`F-2` đã đóng) |
| `backend/db/seed-required/quy-dinh-bat-buoc.sql` | — | `26DA64C4E39E7F735206FBE23A177E9FEB2A2A91B64A94CAF97E7A10CC237813` | `041885B57E9664E382FF776E779F2946AA1DBB777F2B5EB968B4D600FB845439` | Idempotent |
| `backend/db/migrations/` | — | — | — | Chỉ có `README.md` (`1,027` bytes); chưa có migration `0002+` |
| `QuanLyMuonTra.Api.dll` (build sạch Release) | `212,480` B | `A51A66828A72C0A693615E66A1E636CA4CACF6F9F41584C1CCD557A0F474FFA1` | — | Commit `111a9db` |
| `QuanLyMuonTra.Migrator.dll` (build sạch Release) | `114,688` B | `9F09C69296871CEC4E130262045B8A214D6287CEE88873596418D7FB0BC3F3CB` | — | Commit `111a9db` |

Kiểm tra không rò rỉ bí mật trong Git: `git ls-files` không có tệp `.env*` thật (ngoài `.env.example`), `local.properties`, `*.keystore`, `*.jks`.

---

## 4. Kiểm nhanh Live API, Scheduler, SQL chỉ đọc và client ứng viên (2026-12-21)

| Kiểm tra | Nguồn / endpoint | Kết quả thực tế | Trạng thái |
|---|---|---|---|
| Render service | `quan-ly-muon-tra-api` (`srv-dc2gd7mk1f9s73fu12i0`) | `branch=main`, `autoDeploy=yes`, `not_suspended`; deploy live `dep-dciv3ruq1p3s73eo5pdg` (`b7e561f2`, `2026-12-19T02:55:54Z`) | **PASSED** |
| Render env var names (chỉ đọc tên) | Render API | Đủ `14` biến chuẩn (`ASPNETCORE_FORWARDEDHEADERS_ENABLED`, `ConnectionStrings__Default`, `Cors__AllowedOrigins`, `Email__ApiKey`, `Email__From`, `Email__Provider`, `Jwt__Secret`, `RateLimitAuth__CuaSoGiay`, `RateLimitAuth__SoYeuCau`, `Scheduler__Bat`, `Seed__AdminPassword`, `Seed__AdminUser`, `Supabase__ServiceRoleKey`, `Supabase__Url`) — **tuy nhiên còn giữ `Seed__AdminUser` và `Seed__AdminPassword` trái quy trình `D38-K` mục 4.3** | **CẦN XỬ LÝ** (gỡ trước khi chốt `D40`) |
| `GET /health` | `https://quan-ly-muon-tra-api.onrender.com/health` | `200 Healthy` (`1.09s`) | **PASSED** |
| `GET /health/ready` | `https://quan-ly-muon-tra-api.onrender.com/health/ready` | `200 Healthy` (`0.50s`) | **PASSED** |
| `GET /api/v1/quay/bao-tri/dang-mo` (không token) | Render Live | `401 CHUA_XAC_THUC` (`0.83s`) — endpoint G3 đã live và có bảo vệ auth | **PASSED** |
| CORS preflight từ Vercel | `OPTIONS /api/v1/xac-thuc/sinh-vien/dang-nhap` | `204 No Content`, `access-control-allow-origin: https://quan-ly-muon-tra-web.vercel.app`, `allow-methods: POST`, `allow-headers: content-type,authorization` | **PASSED** |
| Render error logs | Từ `2026-12-19T02:56:00Z` đến `2026-12-21T01:31Z` | `0` bản ghi lỗi (`COUNT=0`) | **PASSED** |
| Render scheduler logs | `2026-12-21T01:29:51Z–01:30:52Z` | `J1`, `J2`, `J3`, `J4`, `J5`, `J7` chạy đều nhịp `1` phút, xử lý `0` phần tử, không lỗi | **PASSED** |
| `keep-awake` | GitHub Actions (`main`) | Run `50697081649` (`2026-12-20T23:51:10Z`, `success`) | **PASSED** |
| SQL chỉ đọc Supabase #2 | `SUPABASE_2_ADMIN_CONNECTION_STRING` | `35` bảng, `thieu_k136=0`, `gio_quay_da_cau_hinh=1`, `email_da_gui=70`, `email_khac=0`, `so_anh=21`, `so_nhat_ky=892`, `lich_su_migration=NULL`, `app_backend_can_login=True` | **PASSED** (`K-129` vẫn mở) |
| Kiểm tra domain email (`K-114`) | SQL chỉ đọc Supabase #2 (không in PII) | `nguoi_dung`: `example.test` (`1`), `school.edu.vn` (`1`), `example.com` (`1`); `sinh_vien`: `student.edu.vn` (`15`), `example.test` (`14`), `gm.uit.edu.vn` (`9`), `gmail.com` (`1`) | **OPEN (`K-114`)** |
| Web client trên Vercel | `https://quan-ly-muon-tra-web.vercel.app/dang-nhap` | `200 OK`, `Age: 1190437` (~`13.8` ngày, `X-Vercel-Cache: HIT`) — vẫn là bản dựng cũ chưa có sửa D31–D37 | **OPEN (`K38T-01`)** |

---

## 5. Xác nhận bản sao lưu và đường quay lui

### 5.1. Bản sao lưu cục bộ (ngoài Git, `plan/sao-luu-quanly-muon-tra/`)

| Tệp | Kích thước | SHA-256 thực tế | Đối chiếu `.sha256` |
|---|---:|---|---|
| `D37-K-2026-12-19/csdl-20261219-095341.dump` | `317,023` B | `305E7C34C8AE8165529F40D6D73701EFC5EEF3FED5165E5EA8A9921372666C3A` | **Khớp** |
| `D27-K-2026-12-09/csdl-20261209-100311.dump` | `216,251` B | `93F2E50C1D0AB2BD869C2559FC3D94FEB2E096F40C82593C3A7AF93C732C229E` | **Khớp** |
| `csdl-20261212-090036.sql` | `242,016` B | `6FEEAE4F37476087BC6A2377F9651688369CF1AA79070B3E6F7BE21097690112` | Không có sidecar |
| `csdl-20261212-085933.sql` | `103,591` B | `E5A7A4AD11366AF2FED4E4E55D187974EA79FC92367B4629AC2A4C546993027D` | Không có sidecar |

### 5.2. Đường quay lui (rollback)

- Deploy hiện hành (live): `dep-dciv3ruq1p3s73eo5pdg` (`b7e561f20d31d543ac78cb06b05a0908961d6c6d`).
- Deploy dự phòng quay lui: `dep-dcfn3mq9lscs739gqoj0` (`782216fa520d4ff1b738ea51ab7e2a87df5fc4ca`, trạng thái `deactivated`, tương thích `schema.sql`).
- Lưu ý: chỉ rollback khi sự cố nghiêm trọng vì sẽ làm tái xuất hiện `BR-36`, `BR-60`, `O-D32T-02` và mất endpoint `GET /api/v1/quay/bao-tri/dang-mo`.

---

## 6. Danh sách lỗi và mục còn mở chuyển sang D40 (GO/NO-GO)

| Mã | Mức | Nội dung | Owner |
|---|---|---|---|
| `K38T-01` | Cao | Vercel đang phục vụ bản dựng cũ (~07/12/2026, `Age: 1190437`), chưa redeploy từ `develop` mới nhất | Thịnh (chủ Vercel) |
| Gỡ biến seed QT trên Render | Cao | `Seed__AdminUser` và `Seed__AdminPassword` vẫn còn trên Render Live, chưa gỡ sau khi xác nhận tài khoản QT chính truy cập được (`D38-K` mục 4.3) | Khôi |
| `QĐ-35V-2` | Trung bình | Lệch quy ước biên thời gian `<` (tài liệu `KT` 9.2 / `CV` bảng `J4`) so với `<=` (mã nguồn) tại `han_giu_cho = now` (`D38-V` mục 9–10) | Cả nhóm |
| `QĐ-35V-3` | Trung bình | Lệch mã lỗi lượt thua giao cùng thiết bị: `409 THIET_BI_DA_DUOC_GIAO` (OpenAPI/tài liệu) vs `422 THIET_BI_KHONG_SAN_SANG` (code/test) (`D38-V` mục 9–10) | Cả nhóm |
| `C0-decision-register.md` | Trung bình | Chưa cập nhật `QĐ-35V-1/2/3` vào sổ quyết định `C0` (`D38-V` mục 9–10 giao Khôi) | Khôi |
| `K-114` | Trung bình | Render Live bật `Email__Provider=Http` nhưng Supabase #2 còn email domain mẫu (`student.edu.vn`, `example.test`, `example.com`, `school.edu.vn`) | Khôi / cả nhóm |
| Xác minh email thật trên Live `b7e561f2` | Trung bình | `J7` sau triển khai mới xử lý `0` phần tử; chưa có bằng chứng gửi/nhận email thật end-to-end trên bản `b7e561f2` (`D38-K` mục 9.2) | Khôi |
| `K-129` | Trung bình | Chưa tự động hóa `QuanLyMuonTra.Migrator` trên pipeline (`public.lich_su_migration` = `NULL`) | Khôi |
| `NFR-03` | Trung bình | `p95 < 1500 ms` ở `100 VU` không đạt trên Render Free Tier (`D28-V`) | Cả nhóm |
| `E2E-2` Live | Trung bình | `E2E-2` trên Render Live vẫn `BLOCKED` theo `D37-V` (đã đạt `70/70` trên host test) | Vương / Khôi |
| `CapNhatGiaTri` (`FOR UPDATE`) | Thấp | Chưa có ca kiểm thử truy cập đồng thời cho khóa dòng `FOR UPDATE` ở `CapNhatGiaTri` (`D37-N` mục 7) | Lợi |
| Đối chiếu SQL oracle `6` báo cáo (Live) | Thấp | Chưa đối chiếu SQL oracle `6` báo cáo trên dữ liệu Live (`D37-N` mục 7) | Lợi |
| `D37-N` | Thấp | `3` ca `DanhMuc` lỗi cũ trên DB test dùng chung + `1` ca `D23N` không ổn định khi chạy gộp | Lợi |
| `B-01` | Trung bình | `next` `16.4.3` có `7` advisory moderate và `SecurityFatalError` chập chờn khi build | Thịnh / nhóm |
| `G3` UI | Trung bình | Hợp đồng `GET /quay/bao-tri/dang-mo` đã live và đồng bộ sang `frontend/web/openapi/openapi.yaml`, nhưng màn `NV-14` chưa nối API này | Thịnh |
| Android mở | Thấp–TB | `G35-A03` (320dp × 1,3), `G35-A04` (`SelectView`), `G35-A05` (`Q1–Q3`), `G35-A06`, `G35-A07`, `G35-A09` (thiết bị thật), APK release chưa ký | Long / nhóm |
| Kiểm chứng `Supabase #1` & client `D38` | Trung bình | Chưa chạy `IntegrationTests` có đụng DB trên `Supabase #1` (không reset) và chưa smoke có xác thực với client `D38-T`/`D38-L` cục bộ | Khôi / nhóm |
| Diễn tập D39 | Trung bình | Chưa diễn tập đồng thời cùng các thành viên khác (chờ `D39-V`, `D39-N`, `D39-L`, `D39-T` và `K38T-01`) | Cả nhóm |

