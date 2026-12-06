# D24-K — Kiểm job sau khởi động lại và giám sát độ trễ

Người lập: Đinh Nhật Khôi · Ngày lập: 2026-12-06 · Trạng thái: bàn giao nội bộ nhóm

## 1. Phạm vi và môi trường kiểm chứng

- **Phạm vi:** D24-K (NFR-08; FR-41; KT mục 9.1–9.3, 3.4, 16.6; CV mục 12; J1–J9). Bao gồm: kiểm đăng ký đúng 9 job J1–J9 của host thật, `/health` không chạm CSDL, bộ chạy lịch với 9 job (lỗi từng job, khởi động lại, hai instance, ngủ 3 giờ, ngưỡng trễ 5 phút), `SchedulerHostedService` (tick đầu ngay, dừng/khởi động lại, dừng giữa lúc job chạy), hồi quy nghiệp vụ job và lỗi email, workflow `keep-awake`, request `/health` thật tới Render, smoke 2 tiến trình thật + tắt cưỡng bức + `pg_locks` + khởi động lại, đo `EXPLAIN (ANALYZE, BUFFERS)` cho `ix_tb_gui_cho`.
- **Nhánh / commit nền:** `develop` · commit nền `253f3b6` (giữ thay đổi trên working tree để review trước khi commit).
- **Môi trường:** .NET SDK `10.0.401` (target `net9.0`); CSDL kiểm thử: PostgreSQL Supabase qua `ConnectionStrings:Test` / `ConnectionStrings:Default` (`user-secrets`, không ghi chuỗi kết nối/bí mật vào tài liệu); URL Render: `https://quan-ly-muon-tra-api.onrender.com`; ngày chạy: `2026-12-06`.

## 2. Kết quả kiểm tra tổng hợp

| Hạng mục | Bằng chứng (lệnh / test / kết quả thật) | Trạng thái |
|---|---|---|
| Baseline `BoChayLichTests` | `dotnet build backend\QuanLyMuonTra.sln -c Release --disable-build-servers` (`0 Warning(s), 0 Error(s)`) & `dotnet test ... --filter "FullyQualifiedName~Scheduler" -- xUnit.ParallelizeTestCollections=false` → `Passed! - Failed: 0, Passed: 7, Skipped: 0, Total: 7` | ĐÃ KIỂM CHỨNG |
| Host đăng ký đúng J1–J9 | `DanhSachJobHostTests.UC17_HostThat_DangKyDungChinJobTheoKt92_KhongTrungMaTenVaKhoa` → `Passed! - Failed: 0, Passed: 2, Skipped: 0, Total: 2` (cùng `HealthKhongChamCsdlTests`); `dotnet format --verify-no-changes --no-restore` exit `0` | ĐÃ KIỂM CHỨNG |
| `/health` sống khi CSDL chết | `HealthKhongChamCsdlTests.KT16_6_HealthSongTra200KhiCsdlKhongKetNoiDuoc_ReadyTra503` (`/health` trả `200`, `/health/ready` trả `503`) → `Passed` | ĐÃ KIỂM CHỨNG |
| Lỗi từng job (9 ca) | `BoChayLichChinJobTests.UC17_LoiMotJob_CacJobConLaiVanChay_KhoaDuocNha_NhipSauThuLai` (`Theory` 9 ca J1–J9) → `Passed` | ĐÃ KIỂM CHỨNG |
| Tick đầu / Khởi động lại / Hai instance / Ngủ 3 giờ / Ngưỡng 5 phút | `BoChayLichChinJobTests` (14 ca mới) + `BoChayLichTests` (7 ca cũ) + `SchedulerHostedServiceTests` (3 ca mới) → `Passed! - Failed: 0, Passed: 24, Skipped: 0, Total: 24`; `dotnet format --verify-no-changes --no-restore` exit `0` | ĐÃ KIỂM CHỨNG |
| Dừng dịch vụ giữa lúc job chạy | `SchedulerHostedServiceTests` (3 ca: tick đầu ngay, dừng rồi khởi động lại, dừng giữa lúc job chạy hủy giao dịch & nhả khóa) → `Passed` | ĐÃ KIỂM CHỨNG |
| Hồi quy nghiệp vụ (không trùng, email lỗi không hoàn tác, phục hồi `DANG_GUI`) | `dotnet test ... --filter "FullyQualifiedName~EmailLoiNghiepVuDaCommit\|...\|FullyQualifiedName~DonAnhMoCoJobTests" -- xUnit.ParallelizeTestCollections=false` → `Passed! - Failed: 0, Passed: 77, Skipped: 0, Total: 77` | ĐÃ KIỂM CHỨNG |
| Workflow `keep-awake` | Tạo `.github/workflows/keep-awake.yml` (`cron: "7-57/10 * * * *"`, `workflow_dispatch`, `-w "HTTP %{http_code} sau %{time_total}s\n"`, `\|\| true`). Kiểm nhánh mặc định qua `gh repo view`: `main`, repo `PUBLIC` | ĐÃ TẠO FILE (chưa chạy trên GitHub Actions vì chưa push/cấu hình secret `API_URL`) |
| Request `/health` thật trên Render | `Invoke-WebRequest "https://quan-ly-muon-tra-api.onrender.com/health" -UseBasicParsing -TimeoutSec 90` → `200` trong `24.89s` (đánh thức từ trạng thái ngủ). Hạn mức đã kiểm: Render Free `750 giờ/tháng` (tháng 31 ngày cần `744 giờ`, dư `6 giờ`), GitHub Actions `schedule` tối thiểu `5 phút`, tắt sau `60 ngày` không hoạt động trên kho `PUBLIC` | ĐÃ KIỂM CHỨNG `/health` (log Render & ping chính UptimeRobot cần kiểm trên dashboard) |
| Smoke tiến trình thật (hai instance, kill, `pg_locks`, restart) | Chạy 2 tiến trình `QuanLyMuonTra.Api` (`5291` và `5292`, `Scheduler__Bat=true`, `Email__Provider=Log`, không đặt `Supabase:*`): cả hai in `Bộ chạy lịch khởi động, nhịp quét 1 phút.` và chạy đủ 9 dòng `Job J1..J9` ở tick đầu; `/health` & `/health/ready` trả `200`; tắt cưỡng bức A (`Stop-Process -Id 10972 -Force`), kiểm tra `pg_locks WHERE locktype = 'advisory'` 3 lần cách 3 giây đều `0 rows`; B tiếp tục chạy bình thường; khởi động lại A sau >3 phút chạy ngay 9 job ở tick đầu và không có cảnh báo `trễ` | ĐÃ KIỂM CHỨNG |
| `EXPLAIN ix_tb_gui_cho` (K-109) | `thong_bao.thong_bao` có `46` dòng; `EXPLAIN (ANALYZE, BUFFERS)` cho câu `UPDATE ... WHERE kenh_gui = 'EMAIL' AND trang_thai_gui = 'DANG_GUI' ...` (trong giao dịch `ROLLBACK`): `Seq Scan on thong_bao`, `Planning Time: 0.093 ms`, `Execution Time: 0.103 ms` (< `100 ms` → không cần xử lý) | ĐÃ KIỂM CHỨNG |

## 3. Phát hiện và xử lý

- **Sửa kỳ vọng test ở `BoChayLichChinJobTests.UC17_DichVuNguBaGio_MoiJobChayBuDungMotLanVaCanhBaoTreTruJ9`:** Trong lần chạy đầu Phần 2 (`23 Passed, 1 Failed`), test này thất bại ở `Assert.All(ChinJob, ...)` tại phần tử `J9` (`Expected: 2, Actual: 1`). Nguyên nhân do lỗi kỳ vọng của test (không phải lỗi `BoChayLich`): trên cùng một instance `BoChayLich`, sau tick đầu ở `MocDau`, đồng hồ chỉ nhảy `+3 giờ`, trong khi `J9` (`DonAnhMoCo`) có chu kỳ `1 ngày` (24 giờ) nên chưa đến lượt chạy lại ở tick thứ 2 (`3 giờ < 24 giờ - 5 giây`). Đã sửa assertion thành kiểm tra `J1`–`J8` có `SoLanChay == 2` và `J9` có `SoLanChay == 1` (không sửa mã production theo K-105); chạy lại đạt `24/24 Passed`.

## 4. Rủi ro đã biết, không sửa trong D24-K

- **R1 — Thông báo đúng mốc có thể trễ/bị bỏ lỡ khi dịch vụ ngủ hoặc bị Render khởi động lại** (KT 3.4, 9.3; hạn chế đã chấp nhận). Nhắc trước 1 giờ đã quá hạn thì **không gửi bù** (J1 chỉ chọn hạn trong tương lai; test `UC17_J1_HanTraDaQuaKhiJobChayLanDau_KhongGuiBu`). Đúng/sai nghiệp vụ không phụ thuộc cron (lazy catch-up, ĐX-KT-12).
- **R2 — Ping không phải SLA:** ping ngoài không phải cách Render hỗ trợ chính thức; GitHub `schedule` có thể trễ/bỏ lượt và bị tắt sau 60 ngày không hoạt động (kho công khai `PUBLIC`); workflow vẫn xanh khi ping hỏng (`|| true`), cần đọc dòng `HTTP …` trong log để xác nhận.
- **R3 — Hạn mức giờ Render:** `744 giờ`/tháng 31 ngày so với `750 giờ`/workspace/tháng → dư ~`6 giờ`; không tạo thêm dịch vụ Free trong cùng workspace; hết giờ thì toàn bộ dịch vụ Free bị ngưng đến đầu tháng sau.
- **R4 (K-108) — Cảnh báo trễ không thấy thời gian tắt:** mốc chạy cuối nằm trong bộ nhớ; sau khởi động lại không có cảnh báo `trễ` dù đã tắt lâu (đã xác nhận ở bước 5.3). Nhận biết qua log `Bộ chạy lịch khởi động` và khoảng cách giữa các dòng job.
- **R5 — Tắt tiến trình giữa lúc gửi email có thể gửi lặp** (at-least-once, K-39) — đã chấp nhận.
- **R6 — Dừng dịch vụ giữa tick bỏ dở các job còn lại của tick đó** (chạy ở tick đầu lần khởi động sau; đã kiểm chứng ở `SchedulerHostedServiceTests`).
- **R7 — `autoDeploy: false` trong `render.yaml` lệch KT 16.4:** thuộc D25-K, ghi nhận không sửa.
- **R8 — Lịch GitHub chỉ chạy trên nhánh mặc định:** đã xác nhận nhánh mặc định là `main` trong khi `render.yaml` trỏ `develop`; cách đưa `develop` vào `main` nhóm chưa quy định (cần nhóm quyết định trước khi lịch `keep-awake` chạy tự động).

## 5. Chưa kiểm chứng / BLOCKED

- **Chạy thật workflow `keep-awake` trên GitHub Actions (`API_URL` secret & `workflow_dispatch`) và ping chính UptimeRobot (Phần 4.4–4.5):** Chưa thực hiện vì thay đổi chưa được commit/push lên GitHub và cần thao tác trực tiếp trên GitHub Settings / UptimeRobot dashboard.
- **Kiểm tra log Render dashboard (`Bộ chạy lịch khởi động...` và `Job Jx...` trên Render):** Cần kiểm tra trực tiếp trên Render dashboard để xác nhận `Scheduler__Bat=true` đang chạy trên host Render (K-36).

## 6. Danh sách file đã thêm / sửa

- Tạo mới: `backend/tests/QuanLyMuonTra.IntegrationTests/Scheduler/DanhSachJobKt92.cs`
- Tạo mới: `backend/tests/QuanLyMuonTra.IntegrationTests/Scheduler/DanhSachJobHostTests.cs`
- Tạo mới: `backend/tests/QuanLyMuonTra.IntegrationTests/Api/HealthKhongChamCsdlTests.cs`
- Tạo mới: `backend/tests/QuanLyMuonTra.IntegrationTests/Scheduler/MoiTruongChinJob.cs`
- Tạo mới: `backend/tests/QuanLyMuonTra.IntegrationTests/Scheduler/BoChayLichChinJobTests.cs`
- Tạo mới: `backend/tests/QuanLyMuonTra.IntegrationTests/Scheduler/SchedulerHostedServiceTests.cs`
- Tạo mới: `.github/workflows/keep-awake.yml`
- Tạo mới: `backend/docs/05-delivery/D24-K-ban-giao-kiem-job-khoi-dong-lai-va-giam-sat-do-tre.md`
- Sửa: `backend/docs/05-delivery/C0-decision-register.md` (thêm K-104 đến K-109)

