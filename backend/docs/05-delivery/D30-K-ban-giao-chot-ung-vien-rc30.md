# D30-K — Bàn giao chốt bản ứng viên đầy đủ backend (RC30)

Người lập: Đinh Nhật Khôi · Ngày lập: 2026-12-12 · Nhánh: `chore/chot-ung-vien-rc30`

---

## 1. Manifest RC30

| Hạng mục | Giá trị thực tế | Trạng thái |
|---|---|---|
| `SHA_RC30` (`origin/develop`) | `87a83679271340472ee0b45abd233b61f53608dc` (`Merge pull request #171 from dl1803/fix/d29-k-sua-loi-tich-hop`) | Đã kiểm chứng |
| CI `backend-ci.yml` trên `SHA_RC30` | Run `48784512759`, `status: completed`, `conclusion: success` (`https://github.com/dl1803/student-equipment-management/actions/runs/48784512759`) | Đã kiểm chứng |
| `origin/main` hiện tại | `766b6d375eb726df50b934da412036ae7caf36b4` (`Merge pull request #173 from dl1803/develop`; `87a8367` là tổ tiên của `origin/main`, `exit=0`; CI `backend-ci` trên `main` run `48918689476` `success`) | Đã kiểm chứng |
| Render Live hiện tại (`srv-dc2gd7mk1f9s73fu12i0`) | Deploy `dep-dcebd5t9fdbs73ehahp0`, `status: live`, commit `766b6d375eb726df50b934da412036ae7caf36b4`, Live lúc `2026-12-12T02:52:19Z` (`09:52:19 +07:00`) | Đã kiểm chứng |
| So `origin/main..origin/develop` (Bước 6.3) | Trước merge `main` có 3 file runtime thay đổi (`QuyDinhMuon.cs`, `XuLyLoiToanCuc.cs`, `Program.cs`); sau merge PR #173 `main` đã chứa `SHA_RC30` (`87a8367`), `schema.sql`, `openapi.yaml`, `backend/db/migrations` không đổi (`0` diff) | Đã kiểm chứng |
| Trạng thái phát hành RC30 lên `main` / Render | **Đã phát hành** (`main` = `766b6d37`, chứa `SHA_RC30 = 87a8367`; Render Live = `dep-dcebd5t9fdbs73ehahp0`) | Đã kiểm chứng |
| SHA-256 `backend/docs/03-database/schema.sql` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` (checkout Windows CRLF) | Đã kiểm chứng |
| SHA-256 `backend/docs/04-api/openapi.yaml` | `CB5EA486A939519E89F515F38F52607A1CBED6C2B2BE948DCA4618845192094C` (checkout Windows CRLF) | Đã kiểm chứng |
| Migration | Nền `0001_nen` (trùng `schema.sql`), chưa có migration `0002` (K-128), chưa chạy bundle trên prod (K-129) | Đã kiểm chứng |
| Cấu hình `render.yaml` | `Cors__AllowedOrigins=http://localhost:3000`, `Email__Provider=Log`, `Scheduler__Bat="true"`, `RateLimitAuth__SoYeuCau="30"`, `RateLimitAuth__CuaSoGiay="60"`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED="true"`, `autoDeployTrigger: checksPass` | Đã kiểm chứng |
| Bản sao lưu prod (Bước 6.10) | `csdl-20261212-090036.sql` (`SHA-256: 6FEEAE4F37476087BC6A2377F9651688369CF1AA79070B3E6F7BE21097690112`, `242.016` bytes, 11 schema qua `pg_dump --format=plain --no-owner`, lưu ngoài repo) | Đã kiểm chứng |
| Smoke sau Live (Bước 6.12) | `/health` → `200`, `/health/ready` → `200`, `/api/v1/auth/toi` → `401` trên `https://quan-ly-muon-tra-api.onrender.com` (`dep-dcebd5t9fdbs73ehahp0`) | Đã kiểm chứng |

---

## 2. Kết quả đối chiếu

### 2.1. Chạy lại hôm nay trên `SHA_RC30` (`87a8367`, Bước 6.4)

- **Build & Format:** `dotnet build backend\QuanLyMuonTra.sln -c Release --disable-build-servers` (`0 Warning(s), 0 Error(s)`); `dotnet format backend\QuanLyMuonTra.sln --verify-no-changes --no-restore` (`exit=0`) — **đã kiểm chứng**.

| Nhóm kiểm tra | Bộ lọc / Dự án | Kết quả thực tế | Trạng thái |
|---|---|---|---|
| Nhóm 1 (88 thao tác ↔ manifest ↔ OpenAPI ↔ mã ↔ ma trận quyền) | `IntegrationTests.Contracts \| MaTranPhanQuyenHttpTests` | `Passed: 11, Failed: 0, Skipped: 0` (`23 s`) | Đã kiểm chứng |
| Nhóm 2 (9 job & health) | `DanhSachJobHostTests \| HealthKhongChamCsdlTests` | `Passed: 2, Failed: 0, Skipped: 0` (`2 s`) | Đã kiểm chứng |
| Nhóm 3 (DI runtime & một `AppDbContext`) | `DiRuntime \| AppDbContextTests \| MoHinhHostTests` | `Passed: 6, Failed: 0, Skipped: 0` (`2 s`) | Đã kiểm chứng |
| Nhóm 4 (Unit test) | `QuanLyMuonTra.UnitTests.csproj` | `Passed: 638, Failed: 0, Skipped: 0` (`1 s`) | Đã kiểm chứng |

**Bằng chứng nền dùng lại (không chạy lại hôm nay):**

- Ma trận quyền 88 thao tác (`NFR-01`): *dùng lại bằng chứng cũ* từ `D21-K` (`88 DA_CAI KHOP`; 82 thao tác có chính sách × 4 probe, 0 lỗi) + chạy lại `MaTranPhanQuyenHttpTests` ở Nhóm 1 hôm nay.
- Tương tranh (`NFR-06`): *dùng lại bằng chứng cũ* từ `D21-V`, `D22-V` (ma trận 15 ca, 3 lần liên tiếp `Passed: 15`).
- Nhật ký + role `app_backend` (`NFR-02`): *dùng lại bằng chứng cũ* từ `D22-K` (4/4 test role) và `D29-N` (đóng `K-98`).
- Migration/sao lưu (`NFR-07`): *dùng lại bằng chứng cũ* từ `D27-K` (fresh + upgrade `0001_nen` PASS; DB/Storage restore PASS).

### 2.2. Đối chiếu 17 UC và 7 UC hoãn (Bước 6.5)

| UC | Phần backend (task) | Tích hợp thật đã có | Trạng thái / Lưu ý |
|---|---|---|---|
| UC-01 | D05-V | E2E-1 (`D28-V`) | Dùng lại bằng chứng cũ (`D28-V`) |
| UC-02 | D06-V | E2E-1 PASS 11/11 (`D28-V`, `D29-K`) | Dùng lại bằng chứng cũ; lưu ý `K-136` |
| UC-03 | D12-V | E2E-2 PASS 12/12 (`D28-V`) | Dùng lại bằng chứng cũ; UAT luồng 2 ở D32 |
| UC-05 | D11-V, D14-K | Đọc phiếu/biên bản (`D19-K`, `D28-V`) | Dùng lại bằng chứng cũ; UAT D33 |
| UC-06 | D07-V, D10-V | E2E-1 (`D28-V`) | Dùng lại bằng chứng cũ; lưu ý `K-136` |
| UC-07 | D08-V, D09-V, D10-V | E2E-1 (`D28-V`) | Dùng lại bằng chứng cũ; G1/G2 đã chốt; lưu ý `K-136` |
| UC-08 | D14-V, D15-V, D16-V | Có test tích hợp (`D16-V`) | Dùng lại bằng chứng cũ; UAT D33 |
| UC-09 | D04-V, D14-K…D19-K | `D19-K` | Dùng lại bằng chứng cũ; UAT D33; email thật chưa bật (`K-114`) |
| UC-10 | D12-V, D13-V, D18-V, D19-V | E2E-2 (`D28-V`) | Dùng lại bằng chứng cũ; UAT D32 |
| UC-11 | D13-N…D15-N, D24-N | Có test (`D28-N`) | **Chưa trọn vẹn do G3** (`OPEN`): chưa có GET tìm lại `maBaoTri` mở sau tải lại |
| UC-12 | D02-N…D11-N, D22-N | `D28-N` (web + K27) | Dùng lại bằng chứng cũ (`D28-N`) |
| UC-13 | D03-N, D06-N, D11-N | `D28-N` | Dùng lại bằng chứng cũ (`D28-N`) |
| UC-14 | D06-K | `D28-K` | Dùng lại bằng chứng cũ (`D28-K`) |
| UC-15 | D16-N | `D28-N` | Dùng lại bằng chứng cũ (`D28-N`); UAT D34 |
| UC-16 | D17-N…D21-N, D26-N | `D28-N` (Json = Csv = Xlsx = SQL cho 6 báo cáo) | Dùng lại bằng chứng cũ (`D28-N`) |
| UC-17 | D10-K, D11-K, D12-K, D17-K, D17-V, D18-V, D16-N, D24-K | `J8` trên Render (`K-139`, `D29-K`) | `DanhSachJobHostTests` đã kiểm chứng hôm nay; `J1–J7, J9` **chưa kiểm chứng** trên Render |
| UC-19 | D04-K, D05-K, D07-K | `D28-K` | Dùng lại bằng chứng cũ (`D28-K`) |

- **7 UC hoãn (không đánh hoàn thành):** `UC-04`, `UC-18`, `UC-20`, `UC-21`, `UC-22`, `UC-23`, `UC-24` (đúng phạm vi giai đoạn 1).

### 2.3. Trạng thái 9 NFR

| NFR | Bằng chứng trong repo | Trạng thái ghi nhận | Chạy lại D30 |
|---|---|---|---|
| NFR-01 Phân quyền | `D21-K`, `D23-K`, `D28-K` | Đã kiểm chứng (HTTP + tĩnh) | Đã chạy lại (`MaTranPhanQuyenHttpTests` trong Nhóm 1) |
| NFR-02 Nhật ký | `D22-K`; `K-98` đóng ở `D29-K` | Dùng lại bằng chứng cũ; hạn chế: chưa có Serilog JSON (`K-94` OPEN) | Không (bao phủ bởi CI `48784512759`) |
| NFR-03 Hiệu năng | `D26-V`, `D28-V` (k6 100 VU) | **Không đạt** — cả 6 ngưỡng `p95 < 1500 ms` đều vượt (`3.563–8.135 ms`) do hạ tầng free (`D26-K`, `K-120`) | Không chạy lại |
| NFR-04 Giao diện | Không có bằng chứng backend | **Chưa kiểm chứng** (thuộc FE — không nằm trong phạm vi `D30-K`) | Không |
| NFR-05 Mật khẩu/token | `D22-K`, `D23-K`, `D28-K` | Dùng lại bằng chứng cũ; hạn chế: Keystore Android thật thuộc Long (`D18-L`), `LogEmailSender` ghi nội dung email khi `Provider=Log` (`K-96`) | Không (bao phủ bởi CI `48784512759`) |
| NFR-06 Toàn vẹn | `D21-V`, `D22-V` | Dùng lại bằng chứng cũ (PostgreSQL thật, barrier) | Không |
| NFR-07 Lịch sử | `D23-K/V/N`, `D27-K` | Dùng lại bằng chứng cũ; sao lưu prod gần nhất ngày `2026-12-09` (cần sao lại trước merge `main` — `K-131`) | Không |
| NFR-08 Job/thông báo | `D24-K`, `D24-V`; `J8` trên Render (`K-139`) | Đã kiểm chứng `DanhSachJobHostTests` (Nhóm 2) + `J8` trên Render (`D29-K`); **email thật trên prod chưa bật** (`Email__Provider=Log`, `K-114` OPEN) | Đã chạy lại `DanhSachJobHostTests` |
| NFR-09 Tiền | `D04-V`, `D19-K`, `D24-V` | Dùng lại bằng chứng cũ (`240.000 VNĐ`, ân hạn, ngày lịch VN, trần, làm tròn) | Không |

### 2.4. Rà G1–G7 (Bước 6.9)

- **G1:** Đã chốt phương án A (exact-match SV trên thẻ vs nguồn giao, `2026-12-03`).
- **G2:** Đã chốt phương án A (giao đủ đúng số lượng mỗi loại của nguồn, `2026-12-03`).
- **G3:** **Đã chốt phương án `K-142` (2026-12-12)** — thêm `GET /api/v1/quay/bao-tri/dang-mo` ở buffer D36 (Lợi D36-N, Thịnh D36-T, Khôi D36-K); tại RC30 giữ trạng thái UC-11 chưa trọn vẹn đến khi hoàn tất D36.
- **G4:** Đã chốt (`K-39`, `2026-11-22`) — outbox `CHO_GUI`/`DANG_GUI`/`DA_GUI`/`LOI`/`LOI_VINH_VIEN`.
- **G5:** Đã chốt kiến trúc 1 `AppDbContext` + migration bundle (`K-125`–`K-129`); ca upgrade migration thật `0002` giữ `OPEN` đến khi có thay đổi lược đồ đầu tiên.
- **G6:** Thuộc FE (`Long`, `Thịnh`), Khôi phối hợp API.
- **G7:** Đã chốt baseline & giờ quầy `07:00–17:00` (`2026-12-03`).

---

## 3. Sổ lỗi mở (Bước 6.8 & Bước 6.7)

- **Kết quả truy vấn chỉ đọc `K-136` trên Supabase #2 (Bước 6.7):** thực thi `BEGIN READ ONLY; SELECT DISTINCT sv.ma_nhom FROM sinh_vien.sinh_vien sv WHERE NOT EXISTS (SELECT 1 FROM quy_dinh.quy_dinh_muon q WHERE q.ma_nhom = sv.ma_nhom AND q.ma_loai IS NULL); ROLLBACK;` → **`0` dòng** (mọi nhóm sinh viên hiện có trên Supabase #2 đều đã có quy định chung). Trạng thái: **đã kiểm chứng**.

| ID | Mô tả | Mức | Owner | Trạng thái / Hạn đề xuất | Nguồn |
|---|---|---|---|---|---|
| G3 | Không có GET tìm hồ sơ bảo trì mở ⇒ UC-11 chưa trọn vẹn | **P1 (chặn GO UC-11)** | Lợi (API), Thịnh (web), Khôi (đồng bộ CI) | OPEN; đề xuất `K-142`; làm D36–D37 | D14-N, D24-N, D29-N |
| K-136 | Nhóm không có quy định chung ⇒ 500 (5 handler MuonTra + `/sv/toi`) | **P1** | Nhóm; Khôi (`/sv/toi`, quét thẻ), Vương (luồng mượn trả) | OPEN; xử lý vận hành theo `K-143` (DB #2 hiện `0` nhóm thiếu) | D28-K 4.10, D29-V |
| NFR-03 | `p95 < 1500 ms` không đạt (6/6 ngưỡng) | **P1 (NFR không đạt)** | Nhóm (quyết định chấp nhận/khắc phục) | Không đạt hạ tầng; quyết ở D35/D40 | D26-V, D28-V, K-120 |
| F-2 | Hai bản `openapi.yaml` FE lệch bản backend | P3 | Thịnh (web), Long (Android) | Sửa trước khi dựng RC30 FE (`K-145`) | D27-N |
| DF-07 | `ArchitectureTests` không có test (thiếu bằng chứng NetArchTest) | P3 | Khôi | Đề xuất D36-K (`K-144`) | D13-K, D29-N |
| K-114 | `Email__Provider=Log` trên prod; `J7` đánh dấu outbox `DA_GUI` dù không gửi thư thật (bật gửi thật sau đó không tự gửi lại) | P2 | Khôi / nhóm | OPEN; ca nhận email thật D32 ghi `BLOCKED` (`K-146`) | D25-K |
| CORS | `Cors__AllowedOrigins` chỉ `http://localhost:3000`; web RC30 trên Vercel sẽ bị chặn CORS khi gọi API Render | P2 | Thịnh (cung cấp origin) | OPEN; Web UAT chạy cục bộ `http://localhost:3000` (`K-146`) | D25-K |
| F-4 / F-6 / F-7 | Khai báo OpenAPI chưa khớp hành vi (404 cập nhật quy định mượn; 409 `XUNG_DOT_CAP_NHAT` không phát sinh; PUT thiết bị thiếu `dsMaNCC`/`dsMaAnh`) | P3 | Nhóm | OPEN; không đổi YAML hôm nay | D20-K, D27-N, D29-N |
| K-124 | `UPPER(ma_sv)` làm Seq Scan (chỉ ảnh hưởng khi dữ liệu lớn) | P3 | Khôi | OPEN | D26-K |
| K-94 / K-96 | Chưa có Serilog JSON; `LogEmailSender` ghi nội dung email khi `Provider=Log` | P3 | Khôi | OPEN | D22-K |
| M5 | `DatabaseDesign` 13.1 và đầu `schema.sql` còn nói EF bundle, lệch `K-125` | P3 (tài liệu) | Nhóm | Không sửa để giữ hash nền | D27-K |
| G5 | Ca upgrade bằng migration thật `0002` chưa có (chưa có thay đổi lược đồ) | P3 | Khôi | OPEN đến migration đầu tiên | K-128 |
| E5 | Chưa kiểm URL ký hết hạn trên Android với Storage thật | P2 | Long | Thuộc FE | D28-L, D29-K |

---

## 4. Hợp đồng ba bản (Bước 6.6)

| File | SHA-256 (máy Windows) | Lệch so với `backend/docs/04-api/openapi.yaml` |
|---|---|---|
| `backend/docs/04-api/openapi.yaml` | `CB5EA486A939519E89F515F38F52607A1CBED6C2B2BE948DCA4618845192094C` | Chuẩn gốc (đã kiểm chứng) |
| `frontend/web/openapi/openapi.yaml` | `D7C5F1250C6CD395A3A0233B3A2D741C8B5930860F04EFE5343444D6D669300F` | Thiếu 1 dòng mô tả `SO_LUONG_KHA_DUNG_THAY_DOI` (`git diff --no-index --stat`: `1 deletion(-)`) — mục `F-2` |
| `frontend/android/app/openapi/openapi.yaml` | `C9EAE1AE9920E592F742CB7F5BDF07DE88CCC374FA04D4DCEEE70C2678895049` | Thiếu 1 dòng mô tả trên và khối `'404' → KhongTimThay` ở `POST /api/v1/quay/phieu-muon` (`git diff --no-index --stat`: `3 deletions(-)`) — mục `F-2` |

---

## 5. Chưa kiểm chứng / BLOCKED

- **Phát hành RC30 lên `main` / Render (Bước 6.10–6.12):** **Đã hoàn tất** (backup `csdl-20261212-090036.sql`, PR #173 `develop → main` `766b6d37`, CI `main` `48918689476` `success`, Render Live `dep-dcebd5t9fdbs73ehahp0`, smoke `200/200/401`).
- **Job `J1–J7, J9` trên Render:** **chưa kiểm chứng** trên Render (mới quan sát `J8 DongBoSinhVien` trong `D29-K`).
- **Ca nhận email thật (D32 / `K-114`):** **BLOCKED** — cấu hình UAT đang dùng `Email__Provider=Log`, provider chỉ ghi log và trả thành công nên `J7` đánh dấu outbox `DA_GUI` dù hộp thư không nhận được thư; bật gửi thật sau đó cũng không tự gửi lại các bản ghi đã đánh `DA_GUI`. Giữ `BLOCKED` cho đến khi có môi trường gửi thư thật tới hộp thư thử và xác nhận thư đến.
- **Web RC30 trên Vercel (`CORS` / `K-146`):** **BLOCKED** nếu gọi trực tiếp API Render từ domain Vercel vì `Cors__AllowedOrigins` chỉ cho phép `http://localhost:3000`.
- **Dashboard Brevo / email thật trên prod (`K-114`):** **chưa kiểm chứng** (`Email__Provider=Log`).
- **Họp tuần D30 (Bước 6.15):** **đã chốt** `K-140`–`K-146` và `G3` trong `C0-decision-register.md`.

---

## 6. Chuẩn bị UAT D31

- Backend ứng viên UAT là `SHA_RC30 = 87a83679271340472ee0b45abd233b61f53608dc` (đã phát hành lên `main` `766b6d37` / Render Live `dep-dcebd5t9fdbs73ehahp0`).
- **Môi trường Web UAT:** chạy cục bộ tại **`http://localhost:3000`** trỏ API Render (khớp `Cors__AllowedOrigins=http://localhost:3000` trong `render.yaml`). Nếu triển khai lên Vercel để UAT, bắt buộc chốt origin Vercel, cập nhật `Cors__AllowedOrigins` và smoke đăng nhập từ chính URL bàn giao.
- **Lưu ý email D32:** với `Email__Provider=Log`, ca nhận email thật ở D32 giữ trạng thái **`BLOCKED`** (không suy diễn pass từ trạng thái `DA_GUI` trong outbox).
- Seed/DB nghiệm thu do `D30-N` và `D30-V` công bố.
- Trước mỗi đợt UAT chạy lại truy vấn chỉ đọc `K-136` (Bước 6.7) để bảo đảm không có nhóm sinh viên thiếu quy định chung.
- Client Web (`D30-T`) và Android (`D30-L`) dựng từ RC30 sau khi đồng bộ `openapi.yaml` (`F-2`, `K-145`).

