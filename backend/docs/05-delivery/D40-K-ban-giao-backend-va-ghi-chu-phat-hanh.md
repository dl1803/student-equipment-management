# D40-K — Bàn giao Backend, ghi chú phát hành và trạng thái nghiệm thu thực tế

- **Ngày thực hiện:** 2026-12-22 (UTC+7)
- **Người thực hiện:** Đinh Nhật Khôi (Backend)
- **Nhánh thực hiện:** `docs/d40-k-ban-giao-backend-va-trang-thai-nghiem-thu` (tách từ `develop` `3bb848c`)
- **Căn cứ:** `KE_HOACH_CHI_TIET_40_NGAY.md` (`D40-K`), `backend-architecture.md` (mục 1.2, 16–18), `D38-K`, `D39-K`, `D39-V`, `D39-N`, `D39-T` (PR `#234` đang mở), `C0-decision-register.md`.
- **Kết luận cổng phát hành (`GO/NO-GO`) thực tế:** **`NO-GO`** (chưa đủ điều kiện công bố đạt toàn bộ giai đoạn 1 do còn thiếu `D39-L`, PR `D39-T` (`#234`) chưa merge, `K38T-01` Vercel đang phục vụ bản dựng cũ ~`15.2` ngày, `Seed__AdminUser`/`Seed__AdminPassword` chưa gỡ khỏi Render Live, `K-114` & email thật trên `b7e561f2` chưa xác minh end-to-end, `E2E-2` Live còn `BLOCKED`, `NFR-03` không đạt trên Render Free Tier, `G3` UI chưa nối `dang-mo`, `K-129` chưa tự động hóa `Migrator`, và `QĐ-35V-2/3` còn `OPEN`).

> [!IMPORTANT]
> Tài liệu này **không chứa bí mật, khóa API, mật khẩu, token hoặc chuỗi kết nối thật**. Việc quyết định thời điểm và kênh nộp bài thuộc hoàn toàn về người dùng/nhóm.

---

## 1. Ghi chú phát hành (Release Notes)

| Hạng mục | Giá trị thực tế (kiểm chứng 2026-12-22) |
|---|---|
| `develop` HEAD (nền tạo D40-K) | `3bb848c` (`Merge pull request #231 from dl1803/feature/clean-build-and-data-drill`) |
| `main` / Render Live | `b7e561f20d31d543ac78cb06b05a0908961d6c6d` · deploy `dep-dciv3ruq1p3s73eo5pdg` (`live`, `branch=main`, `autoDeploy=yes`, `not_suspended`, Finished `2026-12-19T02:55:54Z`) |
| Rollback deploy dự phòng | `dep-dcfn3mq9lscs739gqoj0` (`782216fa520d4ff1b738ea51ab7e2a87df5fc4ca`, `deactivated`, tương thích `schema.sql`) |
| Khác biệt `origin/main..origin/develop` (mã, DB, OpenAPI) | `0` tệp khác biệt trong `backend/src`, `backend/db`, `backend/docs/03-database`, `backend/docs/04-api`; chỉ `frontend/web/openapi/openapi.yaml` (`+76/-1` dòng, đã đồng bộ LF khớp 100% với backend) |
| Runtime | ASP.NET Core `.NET 9`, PostgreSQL `17` (Supabase), Docker trên Render (`plan: free`) |

**Các thay đổi runtime đã phát hành từ `RC30` (`87a8367`) → `main` (`b7e561f2`):**
- **PR `#209` (`O-D32T-02`):** Chặn sinh viên đăng ký trùng hàng chờ đang hoạt động (`409 DA_DANG_KY_CHO`, nâng từ `32` lên `33` mã lỗi).
- **PR `#218` (`G3` / `K-142`, `O-D34T-02`):** Bổ sung `GET /api/v1/quay/bao-tri/dang-mo` (nâng từ `88` lên `89` thao tác); chuẩn hóa validation `ngayHoanThanh < ngayLap`.
- **PR `#219` (`BR-36`):** Chặn rời/chuyển lượt giữ chỗ đã quá hạn (`han_giu_cho <= now`) trả `409 TRANG_THAI_KHONG_HOP_LE` để `J4` ghi nhận vi phạm `KHONG_DEN_NHAN` (`QĐ-35V-1` Phương án A).
- **PR `#220` (`BR-60`):** Sửa bồi thường thiết bị mất lấy giá trị tại thời điểm ghi nhận mất thay vì giá trị hiện hành lúc lập biên bản.
- **`K-147`:** Cập nhật `Cors__AllowedOrigins` trên Render sang `https://quan-ly-muon-tra-web.vercel.app`.

**Giải đáp ghi nhận rà chéo từ `D39-V`:**
- **`R5` (`render.yaml` vs Render Live):** `render.yaml` giữ mặc định an toàn `Email__Provider: Log` (theo `K-146`), trong khi Render Live được cấu hình trực tiếp `Email__Provider: Http` kèm `Email__ApiKey` và `Email__From` qua bảng điều khiển để thử nghiệm Brevo. Vì `K-114` (domain email mẫu trên Supabase `#2`) chưa đóng và chưa có lượt gửi/nhận email end-to-end mới trên `b7e561f2`, giữ nguyên trạng thái **`OPEN`** cho email thật.
- **`R8` (NuGet lock file):** Không bổ sung `packages.lock.json` trong ngày bàn giao `D40-K` để tránh thay đổi cấu hình build/CI ngoài phạm vi; các phiên bản package hiện đã ghim cố định trong từng `.csproj`.

---

## 2. Đối chiếu đầu ra ngày 39 (Prerequisites & Dependencies)

| Đầu ra | Chủ trì | Trạng thái | Ghi chú |
|---|---|---|---|
| `D39-K` | Đinh Nhật Khôi | **MERGED** (`18e9309`, PR `#230`) | Build sạch Release `0` warning/error, `642/642` Unit, `7/7` Architecture, smoke Live |
| `D39-V` | Nguyễn Đại Vương | **MERGED** (`3bb848c`, PR `#231`) | `1118/0/9/1127` Integration, `376/376` MuonTra, `150` dòng `NFR-06 chongLan` (`0` `False`), `7/7` Migration |
| `D39-N` | Trần Lê Đức Lợi | **MERGED** (`09cba60`, PR `#233`) | `278/0/3/281` bốn module trên DB sạch, `48/48` phép kiểm HTTP 6 báo cáo × 3 định dạng |
| `D39-T` | Nguyễn Huỳnh Quốc Thịnh | **PR `#234` OPEN** (`e6f3d38`, CI `backend-ci` `51016431701` `success`) | Clean build `890/890`, diễn tập cục bộ 4 luồng (`PM-261222-002419..002422`, `BB-261222-001386`), đóng `O-D31T-01`; chưa merge, `K38T-01` Vercel vẫn mở |
| `D39-L` | Nguyễn Phi Long | **CHƯA CÓ** | Chưa có nhánh, PR hoặc biên bản `D39-L` trong repository |

---

## 3. Danh mục artefact, checksum và minh chứng kiểm thử

### 3.1. Checksum mã, hợp đồng, migration và sao lưu (kiểm 2026-12-22)

| Tệp / Artefact | Kích thước | SHA-256 (RAW) | SHA-256 (LF) | Trạng thái |
|---|---:|---|---|---|
| `backend/docs/03-database/schema.sql` | — | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` | `1CAF39D21926629FC91904890CE11C5B09D1BF46C7F59DF6237ED108DFFD5EB3` | Khớp `D38-K`/`D39-K`/`D39-V` |
| `backend/docs/04-api/openapi.yaml` | — | `0F858DC34DD02BE18AF64EABC0EC68B0BD736D462AB46551AF42E8A75A6AA8D6` | `AFCB3EC67CDEF9C3E7A9F1687C01D02D40B4F32A1E2CB120512C0DAA9F527419` | `89` `operationId` |
| `frontend/web/openapi/openapi.yaml` | — | `AFCB3EC67CDEF9C3E7A9F1687C01D02D40B4F32A1E2CB120512C0DAA9F527419` | `AFCB3EC67CDEF9C3E7A9F1687C01D02D40B4F32A1E2CB120512C0DAA9F527419` | Khớp 100% LF với backend |
| `backend/db/seed-required/quy-dinh-bat-buoc.sql` | — | `26DA64C4E39E7F735206FBE23A177E9FEB2A2A91B64A94CAF97E7A10CC237813` | `041885B57E9664E382FF776E779F2946AA1DBB777F2B5EB968B4D600FB845439` | Idempotent |
| `backend/docs/05-delivery/C0-manifest-operation.csv` | — | `30120B674F987CE6798E88F86DB117D943D5DFB6754EDAE0DB7BDFD6D1905B4C` | `6B453F67EA795BD0FA45BEA9CAA5DEEECC0673FDDC925FEF1A44D49F973F722E` | `90` dòng (`89/89` `DA_CAI`) |
| `QuanLyMuonTra.Api.dll` (Release, `D39-K`) | `212,480` B | `A51A66828A72C0A693615E66A1E636CA4CACF6F9F41584C1CCD557A0F474FFA1` | — | Từ build sạch `111a9db` (`0` diff `backend/src` tới `3bb848c`) |
| `QuanLyMuonTra.Migrator.dll` (Release, `D39-K`) | `114,688` B | `9F09C69296871CEC4E130262045B8A214D6287CEE88873596418D7FB0BC3F3CB` | — | Từ build sạch `111a9db` |
| `plan/sao-luu-quanly-muon-tra/D37-K-2026-12-19/csdl-20261219-095341.dump` | `317,023` B | `305E7C34C8AE8165529F40D6D73701EFC5EEF3FED5165E5EA8A9921372666C3A` | — | **MATCH** `.sha256` (ngoài Git) |
| `plan/sao-luu-quanly-muon-tra/D27-K-2026-12-09/csdl-20261209-100311.dump` | `216,251` B | `93F2E50C1D0AB2BD869C2559FC3D94FEB2E096F40C82593C3A7AF93C732C229E` | — | **MATCH** `.sha256` (ngoài Git) |
| `plan/sao-luu-quanly-muon-tra/csdl-20261212-090036.sql` | `242,016` B | `6FEEAE4F37476087BC6A2377F9651688369CF1AA79070B3E6F7BE21097690112` | — | Không có sidecar (ngoài Git) |
| `plan/sao-luu-quanly-muon-tra/csdl-20261212-085933.sql` | `103,591` B | `E5A7A4AD11366AF2FED4E4E55D187974EA79FC92367B4629AC2A4C546993027D` | — | Không có sidecar (ngoài Git) |

Kiểm tra vệ sinh bí mật: `git ls-files` trả `0` tệp `.env*` thật (ngoài `.env.example`), `local.properties`, `*.keystore`, `*.jks`.

### 3.2. Minh chứng CI và kiểm thử

| Hạng mục | Nguồn / run | Kết quả |
|---|---|---|
| CI `develop` (`3bb848c`) | GitHub Actions `backend-ci` run `50797759911` | `success` (`3m18s`) |
| CI `main` (`b7e561f2`) | GitHub Actions `backend-ci` run `50434030151` | `success` |
| `keep-awake` (`main`) | GitHub Actions run `51024003467` (`2026-12-22T09:36:42Z`) | `success` (`12s`) |
| Build & Format (`D39-K`/`D39-V`/`D39-N`) | `dotnet format` / `dotnet build -c Release` | `exit 0` / `0 Warning, 0 Error` |
| Unit / Architecture / Migration | `D39-V` (`18e9309`) | `642/642` Unit · `7/7` Architecture · `7/7` Migration |
| Integration toàn bộ | `D39-V` (`18e9309`) | `1118/0/9/1127` (`376/376` MuonTra; `150` dòng `chongLan`, `0` `False`; `9` skipped do cô lập secret/cờ đo) |
| 4 module & báo cáo 6×3 | `D39-N` (`111a9db`, DB sạch) | `278/0/3/281` · `48/48` phép kiểm HTTP báo cáo |
| Web D39-T (PR `#234`, cục bộ) | `3bb848c` | `890/890` Vitest · `PM-261222-002419..002422`, `BB-261222-001386` (lưu ý `B-01` build `next`) |

---

## 4. Kiểm chứng môi trường Live ngày 22/12/2026

| Kiểm tra | Nguồn / Endpoint | Kết quả thực tế | Trạng thái |
|---|---|---|---|
| Render service | `quan-ly-muon-tra-api` (`srv-dc2gd7mk1f9s73fu12i0`) | `branch=main`, `autoDeploy=yes`, `not_suspended`, live `dep-dciv3ruq1p3s73eo5pdg` (`b7e561f2`) | **PASSED** |
| Tên biến Render (chỉ đọc tên) | Render API | `14` biến (`Seed__AdminPassword`, `Seed__AdminUser` **vẫn còn**, chưa gỡ theo `D38-K` mục 4.3) | **OPEN** |
| `GET /health` | `https://quan-ly-muon-tra-api.onrender.com/health` | `200 Healthy` | **PASSED** |
| `GET /health/ready` | `https://quan-ly-muon-tra-api.onrender.com/health/ready` | `200 Healthy` | **PASSED** |
| `GET /api/v1/quay/bao-tri/dang-mo` (không token) | Render Live | `401 Unauthorized` (`application/problem+json`) | **PASSED** |
| CORS preflight từ Vercel | `OPTIONS /api/v1/xac-thuc/sinh-vien/dang-nhap` | `204 No Content`, `access-control-allow-origin: https://quan-ly-muon-tra-web.vercel.app` | **PASSED** |
| Render scheduler log gần nhất | Render Logs API (`2026-12-22T12:28:52Z`) | `Job J4 HetHanGiuCho xử lý 0 phần tử trong 702 ms` | **PASSED** |
| Render error logs (3 ngày) | Render Logs API (`2026-12-19T02:56Z` → hiện tại) | Timeout khi truy vấn khoảng 3 ngày; không có lỗi runtime trong log 3 phút gần nhất ngoài `401` do probe không token | **NOT VERIFIED** |
| SQL chỉ đọc Supabase `#2` | Management API (`SUPABASE_2_TOKEN`) | Token trong `.env` trả `Invalid access token`; máy không có `psql`. Kế thừa số liệu ngày `21/12` từ `D39-K` (`35` bảng, `thieu_k136=0`, `gio_quay=1`, `email_da_gui=70`, `so_anh=21`, `so_nhat_ky=892`, `lich_su_migration=NULL`) | **NOT VERIFIED** (mới ngày 22/12) |
| Web client Vercel | `https://quan-ly-muon-tra-web.vercel.app/dang-nhap` | `200 OK`, `Age: 1316282` (~`15.2` ngày, `X-Vercel-Cache: HIT`) — chưa redeploy | **OPEN (`K38T-01`)** |

---

## 5. Bàn giao hướng dẫn vận hành và phục hồi

Toàn bộ quy trình vận hành, cấu hình biến môi trường (không bí mật), phân biệt seed bắt buộc/demo, sao lưu và phục hồi CSDL/Storage, khôi phục tài khoản QT và rollback được bàn giao tại các tài liệu chuẩn cùng phiên bản:
- **Vận hành & minh chứng Backend:** [D38-K-huong-dan-van-hanh-va-minh-chung-backend.md](D38-K-huong-dan-van-hanh-va-minh-chung-backend.md)
- **Nghiệp vụ & dữ liệu `MuonTra`:** [D38-V-ban-giao-huong-dan-nghiep-vu-va-du-lieu-muontra.md](D38-V-ban-giao-huong-dan-nghiep-vu-va-du-lieu-muontra.md)
- **Dữ liệu & 6 báo cáo:** [HUONG-DAN-DU-LIEU-VA-BAO-CAO.md](HUONG-DAN-DU-LIEU-VA-BAO-CAO.md)
- **Quy trình migration:** [backend/db/migrations/README.md](../../db/migrations/README.md)
- **Script sao lưu/phục hồi:** `backend/db/sao-luu-csdl.ps1`, `khoi-phuc-csdl.ps1`, `sao-luu-storage.ps1`, `khoi-phuc-storage.ps1`.
- **Đường quay lui Render:** deploy `dep-dcfn3mq9lscs739gqoj0` (`782216fa`), chỉ dùng khi sự cố nghiêm trọng vì làm tái xuất hiện `BR-36`, `BR-60`, `O-D32T-02` và mất `GET /api/v1/quay/bao-tri/dang-mo`.

---

## 6. Trạng thái phạm vi giai đoạn 1 và GO/NO-GO

### 6.1. 17 Use Case trong phạm vi giai đoạn 1
`UC-01`, `UC-02`, `UC-03`, `UC-05`, `UC-06`, `UC-07`, `UC-08`, `UC-09`, `UC-10`, `UC-11`, `UC-12`, `UC-13`, `UC-14`, `UC-15`, `UC-16`, `UC-17`, `UC-19`:
- **Backend (test tự động & host kiểm thử):** Toàn bộ 17 UC đã có mã nguồn, hợp đồng (`89/89` `operationId`) và bằng chứng kiểm thử (`D39-V` mục 4, `D39-N` mục 3–4).
- **Hạn chế/chưa khép vòng liên nền tảng:** `UC-11` (`G3` đã có API Live nhưng UI `NV-14` chưa nối), `E2E-2` trên Render Live (`BLOCKED` theo `D37-V`), web production Vercel (`K38T-01`), và `D39-L` (Android) chưa nộp.

### 6.2. Bảy Use Case ngoài phạm vi giai đoạn 1 (HOÃN — không đánh đạt)
| UC | Nội dung | Ghi chú |
|---|---|---|
| `UC-04` | Gia hạn | Ngoài phạm vi giai đoạn 1 (`KT` 1.2 / `FA-09`) |
| `UC-18` | Nhắc thủ công | Ngoài phạm vi giai đoạn 1 |
| `UC-20` | Hủy phiếu yêu cầu | Ngoài phạm vi giai đoạn 1 |
| `UC-21` | Phản hồi sau trả | Ngoài phạm vi giai đoạn 1 |
| `UC-22` | CRUD nhà cung cấp | Ngoài phạm vi giai đoạn 1 (chỉ seed/GET/gán cho `UC-12`) |
| `UC-23` | Màn xem nhật ký | Ngoài phạm vi giai đoạn 1 (vẫn ghi nhật ký theo `NFR-02`) |
| `UC-24` | Cấm/gỡ cấm dài hạn | Ngoài phạm vi giai đoạn 1 (vẫn tôn trọng trạng thái khi xét mượn/mở khóa) |

### 6.3. Tình trạng 9 NFR tại `D40-K`
| NFR | Trạng thái | Ghi chú |
|---|---|---|
| `NFR-01` Phân quyền | **ĐẠT** (Backend) | `MaTranPhanQuyenOpenApiTests` & `19/19` bảo mật/phân quyền PASS |
| `NFR-02` Nhật ký | **ĐẠT có hạn chế (`K-94`)** | Đã ghi nhận lệch logging mặc định .NET vs Serilog JSON |
| `NFR-03` Hiệu năng | **KHÔNG ĐẠT** | `p95 < 1500 ms` ở `100 VU` vượt ngưỡng trên Render Free Tier (`D28-V`) |
| `NFR-04` Giao diện | **CHƯA ĐẠT GATE** | Chờ `D39-L`, `D39-T` merge & `K38T-01` |
| `NFR-05` Mật khẩu/token | **ĐẠT phần Backend** | `0` bí mật trong Git; FE còn APK release chưa ký / `KS-12/13` |
| `NFR-06` Toàn vẹn | **ĐẠT** (PostgreSQL thật) | `BR-36` đã sửa (`PR #219`), `D39-V` `150` dòng `chongLan`, `0` `False` |
| `NFR-07` Lịch sử | **ĐẠT** (Backend) | Ảnh/lịch sử/báo cáo bảo toàn; Android local Storage thiếu secret |
| `NFR-08` Thông báo/job | **CHƯA ĐÓNG** | `J1–J8` chạy trên Render nhưng `K-114` còn mở và chưa xác minh email thật trên `b7e561f2` |
| `NFR-09` Tiền | **ĐẠT** (test tự động) | `BR-60` đã sửa (`PR #220`); còn `CapNhatGiaTri` chưa có test đua `FOR UPDATE` |

### 6.4. Danh sách lỗi / mục còn mở chuyển giao cho người quyết định
| Mã | Mức | Nội dung | Owner |
|---|---|---|---|
| `D39-L` | Cao | Thiếu bản dựng sạch và biên bản bàn giao Android ngày 39 | Long |
| `K38T-01` | Cao | Vercel phục vụ bản dựng cũ (`Age: 1316282` ≈ `15.2` ngày), chưa redeploy từ `develop` | Thịnh |
| `PR #234` (`D39-T`) | Trung bình | Đã xanh CI nhưng chưa merge vào `develop` | Thịnh / Nhóm |
| Gỡ biến seed QT Render | Cao | `Seed__AdminUser`/`Seed__AdminPassword` vẫn còn trên Render Live (`D38-K` mục 4.3) | Khôi |
| `QĐ-35V-2`, `QĐ-35V-3` | Trung bình | Đã cập nhật vào [C0-decision-register.md](C0-decision-register.md), đang `OPEN` chờ nhóm chốt | Cả nhóm |
| `K-114` & Email thật `b7e561f2` | Trung bình | Domain email mẫu còn trên Supabase `#2`; chưa xác minh 1 lượt gửi/nhận thật trên `b7e561f2` | Khôi / Nhóm |
| `K-129` | Trung bình | Chưa tự động hóa `QuanLyMuonTra.Migrator` trên pipeline | Khôi |
| `NFR-03` | Trung bình | `p95 < 1500 ms` không đạt trên Render Free Tier | Cả nhóm |
| `E2E-2` Live | Trung bình | `BLOCKED` trên Render Live (`D37-V`), đạt `70/70` trên host test | Vương / Khôi |
| `B-01` | Trung bình | `next` `16.4.3` có advisory moderate và chặn build khi phát hiện tự động (`D39-T`) | Thịnh / Nhóm |
| `G3` UI | Trung bình | `NV-14` chưa nối `GET /api/v1/quay/bao-tri/dang-mo` | Thịnh |
| `CapNhatGiaTri` & oracle Live | Thấp | Chưa có test đua `FOR UPDATE` và đối chiếu từng ô SQL oracle 6 báo cáo trên Live | Lợi |
| Android mở | Thấp–TB | `G35-A03/A04/A05/A06/A07/A09`, APK release chưa ký | Long / Nhóm |
| Token Supabase `#2` | Thấp | `SUPABASE_2_TOKEN` trong `.env` cục bộ đã hết hạn/không hợp lệ (`Invalid access token`) | Khôi |

---

## 7. Quyết định bàn giao & nộp bài

- Trạng thái hiện tại: **`NO-GO`** (bàn giao trung thực theo bằng chứng thực tế, không tuyên bố đạt toàn bộ giai đoạn 1).
- Không tự ý merge vào `main`, không tự ý push lên remote, không tự ý gỡ biến môi trường trên Render hoặc nộp bài. Thời điểm, kênh nộp bài và quyết định chấp nhận hạn chế/khắc phục do người dùng và nhóm quyết định.
