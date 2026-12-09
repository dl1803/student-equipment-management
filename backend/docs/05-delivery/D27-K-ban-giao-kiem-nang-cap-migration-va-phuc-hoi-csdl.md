# D27-K — Bàn giao kiểm nâng cấp migration và phục hồi CSDL

Ngày kiểm chứng 2026-12-09 (UTC+7). Phạm vi NFR-02, NFR-06, NFR-07. K27 đang chờ gate phát hành. Manifest ghi nhận bundle kiểm thử cục bộ và bản Render đang Live.

## 1. Manifest candidate K27

| Hạng mục | Giá trị đã xác minh |
|---|---|
| Nhánh thực hiện | `chore/d26-k-baseline-ha-tang`, `HEAD` `b8faa9b4a524ea889e16b1e2dbfb7235369d7502` |
| `main` và commit Render đang Live | `bfa275904934afd541f8857a4865b0ae458255af` |
| `develop` | `5ddb330aec9891160121e25934009d750eb652ea`. K26 tại #141 và #143, V26 tại #140 và #142, N26 tại #140 và #144. |
| Deploy Render đang Live | `dep-dcb27fjrjlhs73bo9bkg`, hoàn tất 2026-12-07 10:11:26 UTC+7 |
| Quyết định K-131 | Cần release PR `develop → main`. Diff có thay đổi runtime tại `DsThietBiHandler.cs`, `AnhService.cs` và `IAnhService.cs`. Bản K27 chưa phát hành. |
| SHA-256 `schema.sql`, checkout Windows | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| SHA-256 `openapi.yaml`, checkout Windows | `CB5EA486A939519E89F515F38F52607A1CBED6C2B2BE948DCA4618845192094C` |
| SHA-256 bundle DLL đã kiểm thử | `E4CC39CC1FA2D3264E5364A049FDE4345DD70A374913169847176A83EA3276F9` |
| Cấu hình trong `render.yaml` | Docker `./backend/Dockerfile`, context `./backend`, `plan: free`, nhánh `main`, `autoDeployTrigger: checksPass`, health `/health`. `Cors__AllowedOrigins=http://localhost:3000`, `Email__Provider=Log`, `Scheduler__Bat=true`, `RateLimitAuth__SoYeuCau=30`, `RateLimitAuth__CuaSoGiay=60`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`. |
| Migration production | Chưa chạy bundle theo K-129. Truy vấn chỉ đọc xác nhận chưa có `public.lich_su_migration`. |
| Bản sao lưu production trước publish | `csdl-20261209-100311.dump`, tạo lúc 10:03:11 UTC+7 và lưu cùng `.sha256` ngoài repo. SHA-256 `93F2E50C1D0AB2BD869C2559FC3D94FEB2E096F40C82593C3A7AF93C732C229E`. `pg_restore --list` có 35 mục dữ liệu bảng, archive đọc được toàn bộ. Kết nối quản trị xác nhận 0 ảnh trong `luu_tru.anh_tai_len`. |
| Smoke bản đang Live | 2026-12-09 09:57:09 UTC+7. `/health` 200 (0,341 s), `/health/ready` 200 (0,476 s), `/api/v1/auth/toi` 401 (0,310 s) khi không có token. |

## 2. Bốn kết quả kiểm chứng

### Fresh migration

**Đã kiểm chứng** trên Supabase #1. Lệnh `dotnet test` với bộ lọc `Database.MigrationBundleTests` và `Database.MigrationNhanNenTests` chạy từ 09:44:16 đến 09:44:46 UTC+7. Ca fresh PASS trong khoảng 3 s và xác nhận đủ 11 schema, 35 bảng ứng dụng. Log `migration.trx` lưu ngoài repo. B.2 so sánh DB dựng bằng `psql -f schema.sql` với DB dựng bằng bundle. Truy vấn đối chiếu có 0 khác biệt trên 136 dòng. `pg_dump --schema-only --no-owner` có 0 khác biệt trên 4.701 dòng sau lọc dòng ngẫu nhiên và chú thích phiên bản. GitHub Actions đã cập nhật và qua `actionlint`. Lần chạy trên PR còn chờ gate.

### Upgrade migration

**Đã kiểm chứng** trên cùng bundle ở 09:44 UTC+7. Ca chạy với đích `0001_nen` rồi chạy tiếp PASS trong khoảng 7 s. Ca nhận nền `schema.sql` có seed, chạy lại bundle và so với DB mới PASS trong khoảng 14 s. Đủ 10 dòng thiết bị mẫu, số dòng của tất cả bảng giữ nguyên, fingerprint lược đồ khớp, lịch sử có đúng một mục `0001_nen`. Ca nền thiếu bảng PASS trong khoảng 3 s với mã thoát `2` và lịch sử rỗng. Tổng 4/4 PASS, 0 skip. Ca thay đổi lược đồ thật `0002` giữ OPEN theo K-128. [Issue #147](https://github.com/dl1803/student-equipment-management/issues/147)

### DB restore

**Đã kiểm chứng** trên Supabase #1. B.3 chạy `sao-luu-csdl.ps1`, `khoi-phuc-csdl.ps1` và `doi-chieu-csdl.sql` với DB nguồn có seed và đích trống. Có 0 khác biệt trên 136 dòng gồm grant, RLS, trigger, policy, hàm, sequence và số dòng. Thiết bị `danh_muc.thiet_bi` có 10 dòng. Chạy restore lần hai bị từ chối vì đích đã có schema ứng dụng. Audit chạy lại sau sửa script và snapshot nguồn/đích giống từng byte. Ca backup thất bại có chủ đích cũng xác nhận thư mục đích rỗng.

| Lượt | Tệp ngoài repo | SHA-256 |
|---|---|---|
| B.3, 09:48 UTC+7 | `csdl-20261209-094803.dump` | `4E5EE955083A4BBECC2A48B412ED7D670C36DCBF29DA2A67FE5BDE296953F9D6` |
| Audit, 09:54 UTC+7 | `csdl-20261209-095434.dump` | `6E096725E1A857CDABD846AF691D66B63EFD1AF5178E79B0B556DF87C32ADC44` |

### Storage restore

**Đã kiểm chứng** trên Supabase #1 khoảng 09:51 UTC+7. `sao-luu-storage.ps1` tạo manifest hai dòng. `khoi-phuc-storage.ps1` phục hồi vào bucket private `khoi-phuc-kiem-thu-d27k`, tải lại và kiểm SHA-256. Đối chiếu metadata Storage xác nhận MIME type `image/png` và kích thước khớp. B.5 đã dọn và xác minh ba CSDL tạm, hai ảnh thử tại bucket nguồn và bucket đích. `storage-manifest.csv` lưu ngoài repo.

| Object key trong bucket phục hồi | Byte | SHA-256 |
|---|---:|---|
| `tinh-trang-anh/kiem-thu-d27k/mau-1.png` | 12 | `0F6C3A09018D44C79811CB205E1E03F0F214FDD8728F82E6E92AAAF95DA5EE49` |
| `thiet-bi-anh/kiem-thu-d27k/mau-2.png` | 13 | `8F08E5103D5C83F69CC416C65F8FF31B6AE7A70AF783E74918B30F93CA380112` |

## 3. Tiền điều kiện K-129

**Đạt** ở phép kiểm chỉ đọc D.1. Kết quả thô ban đầu lệch hash ở 9 hàm. Đối chiếu từng định nghĩa sau chuẩn hóa CRLF cho thấy nội dung khớp. Chạy lại `doi-chieu-csdl.sql` sau khi chuẩn hóa xuống dòng trước khi băm trả 0 khác biệt trên 96 mục sau khi loại số dòng và giá trị sequence.

D.2 lần đầu dùng `app_backend` và gặp lỗi RLS tại `bao_tri.bao_tri_sua_chua`. Tệp dở đã được dọn. Lần thử kế tiếp bị PostgreSQL từ chối xác thực `postgres`. Sau khi thông tin xác thực được cập nhật, tài khoản quản trị có `BYPASSRLS` tạo được archive hoàn chỉnh. Bản sao lưu được kiểm đọc cục bộ và đối chiếu SHA-256.

## 4. Audit và mục OPEN

| Mục trong plan | Thành phần và bằng chứng | Trạng thái |
|---|---|---|
| 0.1 | `git status` xác nhận working tree sạch khi bắt đầu. `git ls-remote` xác nhận SHA `main` và `develop`. Bàn giao K26/V26/N26 có trên `develop`. | PASS |
| 0.2 | Giữ nhánh hiện hành theo yêu cầu của người dùng. Thao tác tách nhánh trong plan thuộc phần Git do người dùng giữ lại. | BLOCKED cho thao tác tách nhánh |
| 0.3 | SDK .NET 9.0.305 và `psql`, `pg_dump`, `pg_restore` 17.12 đã kiểm phiên bản. | PASS |
| 0.4 | Supabase #1 được xác nhận qua session pooler cổng 5432. `SHOW server_version` trả 17.11. Khóa Storage được đọc từ API quản trị vào phiên PowerShell. | PASS |
| 0.5 | `CsdlTamThoiTests` 2/2 PASS. Harness tạo và dọn được DB tạm trên #1. | PASS |
| A.1 | `Program.cs` và project Migrator nhúng `schema.sql` làm `0001_nen`. CLI khớp harness. Phiên bản gói Npgsql trùng Infrastructure. | PASS |
| A.2 | `db/migrations/README.md` ghi quy ước tệp SQL tiến thẳng. Git diff và hash xác nhận không đổi nền và chưa có migration `0002`. | PASS |
| A.3 | Migrator đã vào solution. Build Release đạt 0 lỗi, 0 cảnh báo. `dotnet format --verify-no-changes` đạt. | PASS |
| A.4 | `dotnet publish` tạo bundle. Gọi không tham số in cách dùng và trả mã `2`. SHA-256 DLL ở manifest. | PASS |
| A.5 | 4/4 ca migration PASS trên Supabase #1. Regression toàn solution trên PostgreSQL 17.12 tạm tại localhost đạt 1.082 integration PASS, 3 skip và 634 unit PASS. Project ArchitectureTests không có ca được discover. Lượt regression bổ sung trên Supabase #1 bị gián đoạn trước khi xuất báo cáo. DB riêng của lượt bổ sung đã được dọn và xác minh. | PASS cho bốn ca migration trên #1 và regression toàn solution tại localhost. Lượt bổ sung trên #1 chưa có kết quả tổng. |
| A.6 | `backend-ci.yml` publish bundle và truyền hai biến `MigrationBundle__*` cho step test. `actionlint` PASS. CI với thay đổi này chưa chạy trên GitHub. | BLOCKED tại gate CI của PR |
| B.1 | `doi-chieu-csdl.sql` đã chạy với PostgreSQL 17. Bốn script PowerShell qua parser và kiểm ASCII. | PASS |
| B.2 | `psql schema.sql` và bundle khớp cả truy vấn và `pg_dump --schema-only`. | PASS |
| B.3 | DB restore khớp snapshot. Đích đã có schema bị từ chối. Tệp dump thử có SHA-256. | PASS |
| B.4 | Manifest hai ảnh. Bucket private đích có đúng kích thước, MIME type và SHA-256. | PASS |
| B.5 | Kiểm tra lại xác nhận đã dọn ba DB B.2/B.3, ảnh thử và bucket thử. Hai DB kiểm lại sau sửa cũng đã dọn. | PASS |
| C.1 | C0 register có K-125–K-131, M5 và cập nhật G5. Git diff xác nhận các hàng K-1–K-124 không đổi. | PASS |
| C.2 | Git diff xác nhận 5 dòng KT/CV được cập nhật theo K-125. | PASS |
| D.1 | Production khớp nền qua phép kiểm chỉ đọc. Xem mục 3. | PASS |
| D.2 | Dump có đủ 35 mục dữ liệu bảng và SHA-256 khớp. Production có 0 ảnh. | PASS tại thời điểm snapshot |
| D.3 | PR vào `develop`, CI và review của Lợi chờ quy trình Git do người dùng giữ lại. | BLOCKED |
| D.4 | Diff ref hiện hành xác nhận có 3 file runtime đổi và không có diff `schema.sql`. Cần chạy lại sau gate D.3 trên đúng SHA phát hành. | BLOCKED cho quyết định trên SHA đã qua gate |
| D.5 | Chờ release PR, CI xanh, merge và Render Live. | BLOCKED |
| D.6 | Smoke bản hiện hành 200, 200, 401. Smoke trên K27 chờ bản phát hành. | BLOCKED cho K27 |
| D.7 | SHA nhánh, deploy hiện hành, hash nền, OpenAPI, bundle và dump đã ghi. SHA deploy K27 còn chờ. | BLOCKED cho manifest phát hành |
| E.1 | Manifest và bốn kết quả thực tế có trong bàn giao cục bộ. Còn trạng thái final của publish cần bổ sung. | BLOCKED cho bàn giao K27 đã publish |

Ba ca skip trong regression là hai ca đo D25-N cần bật cấu hình đo và ca nhật ký quy định mượn đang được đánh dấu `DF-D22-K-01`. Bốn ca migration đã chạy đầy đủ trên Supabase #1.

- K-128/K-129 giữ OPEN ca `0002` thật và tự động hóa `backend-migrate.yml`. [Issue #147](https://github.com/dl1803/student-equipment-management/issues/147)
- M5 giữ OPEN đồng bộ `DatabaseDesign.md` mục 13.1 và chú thích đầu `schema.sql`. [Issue #148](https://github.com/dl1803/student-equipment-management/issues/148)
- Gate review của Lợi, CI PR và release giữ OPEN. Bản backup ở manifest là snapshot ngày 2026-12-09. Kiểm lại yêu cầu backup trước lần gộp `main` thực tế. Quy trình tạo nhánh, commit, push và merge do người dùng thực hiện. [Issue #149](https://github.com/dl1803/student-equipment-management/issues/149)

## 5. Bàn giao V28/N28

Chờ manifest cập nhật deploy Live và commit K27 trước khi chọn bản đo. V28 dùng đúng commit đó cho phép đo tải theo kế hoạch D28. D27-K giữ nguyên hash lược đồ nền và hợp đồng đã đối chiếu trong manifest.
