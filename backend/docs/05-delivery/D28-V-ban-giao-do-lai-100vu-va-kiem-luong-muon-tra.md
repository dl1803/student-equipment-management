# D28-V — Bàn giao đo lại NFR-03 trên candidate K27 và kiểm luồng mượn trả với Android/web thật

Người lập: Nguyễn Đại Vương · Ngày: 10/12/2026 · Giờ thực tế: đang thực hiện · Trạng thái: chờ review (đã xong Phần 3 đo lại 100 VU, chờ E2E-1/E2E-2)

## 1. Phạm vi đã làm
- Đã làm (Phần 1, Gate 0, Phần 3 — đo lại 100 VU):
  - Tạo nhánh mới từ `develop` (`6538281`) tại `feature/retest-load-and-borrow-return-e2e`.
  - Kiểm tra công cụ: `k6.exe v1.2.3 (commit/e4a5a88f7c, go1.24.6, windows/amd64)`, Node `v24.15.0`.
  - Kiểm tra SHA-256 `backend/docs/03-database/schema.sql`: `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` (khớp).
  - Kiểm tra SHA-256 `du-lieu-do.json` (`backend/TestResults/D26V/du-lieu-do.json`): `55466F451E02A25C7EB7E6382D0ADBF9C95297D22952178F5D694BCEC98247AB` (khớp).
  - Tạo thư mục `backend/TestResults/D28V` (đã gitignore).
  - Cấu hình web (`frontend/web/.env.local`) và sửa cục bộ Android (`API_BASE_URL`, không commit) trỏ `https://quan-ly-muon-tra-api.onrender.com`, build `:app:assembleDebug` thành công.
  - Xác nhận Gate 0 và đo lại 100 VU trên candidate K27 (`ab55c19ab8b32d38792fd1d6775ad13b7cbd7d8e`, `dep-dcd7qts9v7es739aau30`).
- Chưa làm: Phần 4 (cấp dữ liệu E2E sau k6), Phần 5 (E2E-1), Phần 6 (E2E-2), và bổ sung quan sát hạ tầng từ Khôi (mục 6.8e).
- Không đổi: mã production, OpenAPI, schema, migration, `Program.cs`, `render.yaml`.
- Nhánh: `feature/retest-load-and-borrow-return-e2e` (tách từ `develop` tại `6538281`).

## 2. Cổng đầu bài (Gate 0)
| Điều kiện | Kết quả | Bằng chứng |
|---|---|---|
| G0.1 Có manifest K27 (SHA `main`, deploy id, giờ Live) | ĐẠT | Khôi xác nhận: `ab55c19ab8b32d38792fd1d6775ad13b7cbd7d8e`, `dep-dcd7qts9v7es739aau30`, Live `2026-12-10 17:24:07 (UTC+7)` |
| G0.2 SHA Render Live khác `bfa2759…` và khớp manifest | ĐẠT | `git ls-remote origin main` trả `ab55c19ab8b32d38792fd1d6775ad13b7cbd7d8e` |
| G0.3 Smoke `/health`, `/health/ready`, `/api/v1/auth/toi` | ĐẠT | `health 200 0.41s`, `ready 200 0.54s`, `toi 401 0.37s` |
| G0.4 `schema.sql` SHA-256 khớp | ĐẠT | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| G0.5 Biến Render giữ nguyên baseline | ĐẠT | Khôi xác nhận giữ nguyên `Scheduler__Bat=true`, `Email__Provider=Log`, `RateLimitAuth__SoYeuCau=30`, `RateLimitAuth__CuaSoGiay=60`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`, `Maximum Pool Size=10`, Render free/Oregon, Supabase #2 |
| G0.6 Số dòng DB #2 trước đo giống baseline D26 | ĐẠT (lệch +1 SV) | `2, 2, 10, 5, 2, 2, 1, 0, 0, 0, 0` (thêm SV `24520001`; các bảng khác khớp baseline D26) |
| G0.7 `du-lieu-do.json` SHA-256 khớp | ĐẠT | `55466F451E02A25C7EB7E6382D0ADBF9C95297D22952178F5D694BCEC98247AB` |
| G0.8 Khôi xác nhận quan sát lượt đo | ĐẠT | Khôi xác nhận không ai deploy và đang trực quan sát lượt đo lúc `18:10` ngày `10/12/2026` |

## 3. Điều kiện đo (D26 so với D28)
| Mục | D26 (K25) | D28 (K27) |
|---|---|---|
| Commit / image API | `bfa275904934afd541f8857a4865b0ae458255af` (`dep-dcb27fjrjlhs73bo9bkg`) | `ab55c19ab8b32d38792fd1d6775ad13b7cbd7d8e` (`dep-dcd7qts9v7es739aau30`, Live 2026-12-10 17:24:07 UTC+7) |
| Thời gian từ deploy tới lượt đo | — | ~46 phút (Live `17:24:07`, đo `18:10:13`); trạng thái ấm (`KHOI_DONG_HEALTH status=200 thoiGianMs=230`) |
| k6 version | `k6.exe v1.2.3 (commit/e4a5a88f7c, go1.24.6, windows/amd64)` | `k6.exe v1.2.3 (commit/e4a5a88f7c, go1.24.6, windows/amd64)` |
| `schema.sql` SHA-256 | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| `du-lieu-do.json` SHA-256 | `55466F451E02A25C7EB7E6382D0ADBF9C95297D22952178F5D694BCEC98247AB` | `55466F451E02A25C7EB7E6382D0ADBF9C95297D22952178F5D694BCEC98247AB` |
| Số dòng DB #2 trước đo | `2, 2, 10, 5, 1, 1, 1, 0, 0, 0, 0` | `2, 2, 10, 5, 2, 2, 1, 0, 0, 0, 0` |
| Máy chạy k6 (CPU/RAM) | — | Intel(R) Core(TM) i7-10610U CPU @ 1.80GHz (8 logical processors), 16 GB RAM (16885047296 bytes) |

## 4. Kết quả đo lại 100 VU
- **Lượt chính (duy nhất):** `2026-12-10 18:10:13` – `18:16:33` (UTC+7), mã thoát `99`, phân loại **HỢP LỆ — FAIL** (cả 6 ngưỡng `p(95) < 1500 ms` đều không đạt).
- `setup()`: `KHOI_DONG_HEALTH status=200 thoiGianMs=230`; `MAU tra_cuu=200 kiem_the=200 kiem_thiet_bi=200`.
- Lưu tệp kết quả ngoài Git: `backend/TestResults/D28V/summary.json`, `k6.log`, `console.txt`.

| Chỉ số | Before K25 | After K27 |
|---|---:|---:|
| `tra_cuu` p95 tổng / ổn định (ms) | 4321.52 / 4339.15 | 3537.80 / 3563.60 (med 3074.51 / 3112.80, avg ổn định 3218.30, p99 ổn định 4369.79) |
| `kiem_the` p95 tổng / ổn định (ms) | 8468.90 / 8723.52 | 8117.06 / 8134.74 (med 7347.62 / 7395.44, avg ổn định 7460.35, p99 ổn định 8426.72) |
| `kiem_thiet_bi` p95 tổng / ổn định (ms) | 7330.72 / 7381.42 | 7244.88 / 7279.73 (med 5935.62 / 5980.22, avg ổn định 6013.46, p99 ổn định 7926.60) |
| `http_reqs`, `http_req_failed` | 5397, 0.40% (22/5397) | 5430, 0.07% (4/5430) |
| `checks` | — | 99.92% (10840/10848) |
| `phan_hoi_2xx` | — | 5420 |
| `phan_hoi_khong_co` (`status=0`) | 22, đều ở warmup | 4 (3 ở warmup: `tra_cuu` ×2, `kiem_the` ×1; 1 ở pha `do`: `tra_cuu` timeout 30001 ms) |
| `loi_401`, 4xx, 5xx | 0, 0, 0 | 0, 0, 0 |
| Kết luận NFR-03 | HỢP LỆ — FAIL (exit 99) | HỢP LỆ — FAIL (exit 99) |

- **Quan sát hạ tầng (mục 6.8e):** Đang chờ Khôi cung cấp (Render CPU/RAM, log lỗi/pool, restart, job lag, `pg_stat_activity` trong khung `18:10–18:17` ngày `10/12/2026`).

## 5. Kết quả E2E
### 5.1 E2E-1 (namespace E1)
Chưa chạy (chờ Khôi cấp dữ liệu E2E sau k6).

### 5.2 E2E-2 (namespace E2)
Chưa chạy (chờ Khôi cấp dữ liệu E2E sau k6).

### 5.3 Đối chiếu DB (chỉ đọc)
Chưa chạy.

## 6. Phiên bản từng phần
| Thành phần | Giá trị |
|---|---|
| API (Render) | `ab55c19ab8b32d38792fd1d6775ad13b7cbd7d8e`, `dep-dcd7qts9v7es739aau30`, Live `2026-12-10 17:24:07 (UTC+7)` (bao gồm fix D27-V `a0ce469`) |
| DB #2 | Supabase #2, `schema.sql` SHA-256 `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1`, chỉ có nền `0001_nen` (chưa có migration `0002`) |
| k6 | `k6.exe v1.2.3 (commit/e4a5a88f7c, go1.24.6, windows/amd64)` |
| Web | Commit `6538281`, nhánh `feature/retest-load-and-borrow-return-e2e`, Node `v24.15.0`, `NEXT_PUBLIC_API_BASE_URL=https://quan-ly-muon-tra-api.onrender.com` (`.env.local` gitignored) |
| Android | Commit `6538281`, nhánh `feature/retest-load-and-borrow-return-e2e`, sửa cục bộ `API_BASE_URL` thành `https://quan-ly-muon-tra-api.onrender.com/` (không commit) |
| Dữ liệu | DB #2 trước k6: `2, 2, 10, 5, 2, 2, 1, 0, 0, 0, 0`; chưa cấp namespace E1/E2 |

## 7. Ticket lỗi
Chưa có (chờ kiểm E2E-1/E2E-2 và đối chiếu với Khôi về NFR-03).

## 8. Chưa kiểm chứng / BLOCKED / OPEN
- Quan sát hạ tầng khung `18:10–18:17` ngày `10/12/2026` (chờ Khôi).
- Cấp dữ liệu E2E (mục 6.6), Phần 4, Phần 5 (E2E-1) và Phần 6 (E2E-2): chưa chạy.
