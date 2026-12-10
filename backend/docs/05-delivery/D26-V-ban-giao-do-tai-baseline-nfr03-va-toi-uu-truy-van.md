# D26-V — Bàn giao đo tải baseline NFR-03 và tối ưu truy vấn

Người lập: Nguyễn Đại Vương · Ngày: 08/12/2026 · Giờ thực tế: 1.5 giờ · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Đã làm:
  - Chạy đo tải baseline NFR-03 (100 VU) trên candidate K25 (`https://quan-ly-muon-tra-api.onrender.com`) bằng kịch bản `backend/tests/load/nfr03-tai-100vu.js`.
  - Thu `EXPLAIN (ANALYZE, BUFFERS)` cho các truy vấn tra cứu (`TraCuuTruyVan`) và đếm thiết bị đang cầm (`MuonTraReader.DemThietBiDangCamAsync`) trên Supabase DB #2.
  - Đo số lệnh SQL mỗi request bằng log EF cục bộ (`Microsoft.EntityFrameworkCore.Database.Command=Information`).
  - Phân tích bằng chứng theo mục D.5 và lập tài liệu bàn giao này.
- Không đổi: mã sản xuất, OpenAPI (`openapi.yaml`), `schema.sql`, migration, `Program.cs`, DTO, logic khả dụng (`han_giu_cho > now`), khóa tư vấn (`AdvisoryLockService`).
- Nhánh: `feature/load-testing-and-query-optimization` (tách từ `develop` tại `dfb17dd`).

## 2. Điều kiện đo (khóa cho D26 và D28)
| Mục | D26 (baseline K25) | D28 (candidate K27) |
|---|---|---|
| Commit/image build Live | `bfa275904934afd541f8857a4865b0ae458255af` (`main`, deploy `dep-dcb27fjrjlhs73bo9bkg` lúc `2026-12-07 10:11:26 UTC+7`; CI không dựng Docker image) | OPEN |
| Phiên bản k6 | `k6.exe v1.2.3 (commit/e4a5a88f7c, go1.24.6, windows/amd64)` | `k6.exe v1.2.3 (commit/e4a5a88f7c, go1.24.6, windows/amd64)` |
| `schema.sql` SHA256 | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| Dự án Supabase / Pool | #2 (`ap-southeast-1`) / `Maximum Pool Size=10` | #2 / `Maximum Pool Size=10` |
| Biến Render | `Scheduler__Bat="true"`, `Email__Provider="Log"`, `RateLimitAuth__SoYeuCau="30"`, `RateLimitAuth__CuaSoGiay="60"`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED="true"`, `Cors__AllowedOrigins="http://localhost:3000"` | giữ nguyên |
| Vùng Render | Oregon (US West), gói Render free | giữ nguyên |
| Dữ liệu (số dòng DB #2) | `phong_thiet_bi=2`, `loai_thiet_bi=2`, `thiet_bi=10`, `thiet_bi_san_sang=5`, `sinh_vien=1`, `sinh_vien_dang_hoc=1`, `nhan_vien_phong=1`, `phieu_yeu_cau_muon=0`, `dang_ky_cho=0`, `phieu_muon=0`, `chi_tiet_phieu_muon=0` | giữ nguyên |
| `du-lieu-do.json` SHA256 + số phần tử | `55466F451E02A25C7EB7E6382D0ADBF9C95297D22952178F5D694BCEC98247AB` (`1 ma the; 3 thiet bi; 2 loai; 2 phong; 2 tu khoa`) | giữ nguyên |
| Máy chạy k6 (CPU/RAM), mạng, vị trí | `Intel(R) Core(TM) i7-10610U CPU @ 1.80GHz` (8 logical processors), RAM `16885047296` bytes (~15.73 GiB), Windows; mạng/vị trí: `OPEN` | `OPEN` |
| `SO_VU` / nóng / giữ / think | `100 / 60 / 300 / 1` | `100 / 60 / 300 / 1` |

## 3. Kết quả baseline
- **Lượt hợp lệ chính:** `2026-12-08 09:00:29` – `09:06:56` (giờ VN, có báo trước Khôi).
- **Phân loại lượt:** **HỢP LỆ — KHÔNG ĐẠT (FAIL)** (`setup()` đạt, `loi_401=0`, không có 4xx/5xx, không bị dừng giữa chừng; cả 6 ngưỡng p95 đều vượt `1500 ms`). **Exit code:** `99`.

| Chỉ số | `tra_cuu` | `kiem_the` | `kiem_thiet_bi` |
|---|---:|---:|---:|
| p95 **tổng** (ms) — `http_req_duration{endpoint:…}` (gồm warmup) | 4321.52 | 8468.90 | 7330.72 |
| p95 **ổn định** (ms) — `do_*` (pha giữ 100 VU) | 4339.15 | 8723.52 | 7381.42 |
| med (p50) tổng / ổn định (ms) | 3176.02 / 3219.29 | 7122.03 / 7222.48 | 5849.18 / 5953.75 |
| avg / p99 ổn định (ms) | 3349.61 / 5869.50 | 7285.55 / 9637.49 | 5957.96 / 8001.52 |
| Ngưỡng p95 < 1500 ms | ✗ (tổng, ổn định) | ✗ (tổng, ổn định) | ✗ (tổng, ổn định) |

- **Warm/cold:** `KHOI_DONG_HEALTH status=200 thoiGianMs=313`; `MAU tra_cuu=200 kiem_the=200 kiem_thiet_bi=200`. Toàn bộ 22 lỗi kết nối (`status=0`) xảy ra trong pha `warmup`.
- **Lỗi & tổng hợp:** `http_reqs=5397`, `http_req_failed=0.40%` (`22/5397`), `checks=10738/10782` (`99.59%`), `phan_hoi_2xx=5369`, `phan_hoi_4xx=0`, `phan_hoi_5xx=0`, `phan_hoi_khong_co=22` (`20` `tra_cuu`, `1` `kiem_the`, `1` `kiem_thiet_bi` đều `status=0` ở `pha=warmup`), `loi_401=0`.
- **Quan sát của Khôi (Render/Supabase, deploy `dep-dcb27fjrjlhs73bo9bkg`):**
  - Warm/Restart: Dịch vụ nóng liên tục từ `2026-12-07 10:11:18`, không có restart trong khung `08:30–09:25`.
  - CPU/RAM Render (gói Free `0,1 vCPU / 512 MB`): CPU tăng từ `0,005–0,009 vCPU` lên đỉnh `0,0940 vCPU` lúc `09:03` (≈ 94% trần `0,1 vCPU`), giữ `0,074–0,094` trong `09:02–09:07` rồi về `0,0050` lúc `09:08`. RAM từ `171,89 MB` lên đỉnh `192,13 MB` lúc `09:06` (không OOM).
  - Log ứng dụng (`09:00:29–09:06:56`): `0` lỗi Unhandled/exception/fail, `0` cảnh báo pool/exhausted/timeout, `0` dòng trễ/bỏ qua tick. (3 dòng fail trước đó lúc `08:31:16`, `08:32:07`, `08:42:37` đều thuộc các lượt `setup()` lỗi.)
  - Job lag: 6 job 1 phút (`J1–J5, J7`) chạy đủ `6/6` lần, không trễ hay bỏ tick; thời lượng xử lý tăng `2,5×–6,7×` so với lúc rảnh (đỉnh `J7` lên `6576 ms` so với med rảnh `877 ms`).
  - Pool & Supabase #2 (`pg_stat_activity`, `max_connections`): `BLOCKED` trong D26-K (Render API env-vars trả `403 forbidden`; Khôi chưa đọc trực tiếp được SQL Editor/Reports của Supabase #2).
- **Nhật ký các lượt không hợp lệ khác trong ngày (ghi nhận đủ theo nguyên tắc không chọn lượt):**
  - `08:31:14–08:31:19` (exit `107`), `08:32:04–08:32:10` (exit `107`): `setup()` lỗi `HTTP 401` khi đăng nhập SV trước khi Khôi cấp tài khoản `24520000` trên DB #2.
  - `08:42:27–08:42:39` (exit `107`): `setup()` lỗi `kiem_thiet_bi=404` do trước đó xuất nhầm `du-lieu-do.json` từ DB #1.
  - `08:54:14–08:54:37` (exit `107`) và `09:19:40–09:20:04` (exit `107`): `setup()` lỗi `dial tcp 216.24.57.18:443: connectex` ở `GET /health` (`status=0`).

## 4. Bằng chứng truy vấn

### 4.1 `EXPLAIN (ANALYZE, BUFFERS)` trên Supabase DB #2 (ngoài cửa sổ tải, chạy 3 lần lấy 2 lần cuối)
| Truy vấn | Planning Time (ms) | Execution Time (ms) | Kiểu scan & Buffers đáng chú ý |
|---|---|---|---|
| D.1 `TraCuuTruyVan` — `CountAsync` (không lọc) | 0.338–0.345 | 0.106–0.146 | `Hash Join` + `Seq Scan` bảng nhỏ (`phong_thiet_bi=2`, `loai_thiet_bi=2`, `thiet_bi=10`), `shared hit=3` |
| D.1 `TraCuuTruyVan` — `ToListAsync` (không lọc) | 1.278–1.286 | 0.255–0.258 | `Index Scan using pk_phong_thiet_bi`, `Index Scan using ix_tb_phong_loai_tinh_trang`, `Index Scan using ix_yc_phong_trang_thai_han`, `Bitmap Index Scan on ix_dk_sv_trang_thai`, `shared hit=8` |
| D.1 `ToListAsync` — lọc `ten='Laptop'` | 1.257–1.346 | 0.261–0.290 | `Seq Scan on loai_thiet_bi` + `Index Scan` các bảng còn lại, `shared hit=10` |
| D.1 `ToListAsync` — lọc `maLoai` (lần 3) | 0.891 | 0.206 | Lần 2 bị timeout kết nối pooler khi mở phiên; lần 3 `0.206 ms` |
| D.1 `ToListAsync` — lọc `maPhong` | 0.925–0.936 | 0.202–0.213 | `0.202–0.213 ms` |
| D.1 `ToListAsync` — lọc `conHang=true` | 1.296–1.317 | 0.236–0.242 | `0.236–0.242 ms` |
| D.2 `MuonTraReader.DemThietBiDangCamAsync` (`24520000`) | 0.203–0.286 | 0.051–0.056 | `Bitmap Heap/Index Scan on ix_pm_sv_trang_thai`, `shared hit=2` |

### 4.2 Số lệnh SQL mỗi request (đo cục bộ qua log EF trỏ DB #2)
> Lưu ý: thời gian ms dưới đây đo từ máy cá nhân tới Supabase Singapore (`ap-southeast-1`), chỉ dùng để đếm số round-trip và tỷ trọng, không dùng làm số NFR-03.

- **`GET /api/v1/quay/sinh-vien/the/24520000` (`kiem_the`):**
  - Lần 1: **5 lệnh** tuần tự (tổng `1746 ms`):
    1. Auth `nguoi_dung_he_thong.trang_thai_khoa` (`123 ms`)
    2. `HoSoSinhVienReader` (`451 ms`)
    3. `QuyDinhReader` (`321 ms`)
    4. `MuonTraReader.DemThietBiDangCamAsync` (`372 ms`)
    5. `BienBanChuaNopReader` (`479 ms`)
  - Lần 2: **5 lệnh** tuần tự (tổng `2065 ms`) — không có cache.
- **`POST /api/v1/quay/phieu-muon/kiem-tra-thiet-bi` (`kiem_thiet_bi`):**
  - Lần 1: **5 lệnh** tuần tự (tổng `809 ms`): Auth (`176 ms`) + `IQuyenPhongService` (`220 ms`) + `LayThietBiAsync` (`195 ms`) + `LayPhongAsync` (`152 ms`) + `LayLoaiAsync` (`66 ms`).
  - Lần 2: **4 lệnh** tuần tự (tổng `622 ms`): bỏ qua truy vấn `nhan_vien_phong` nhờ `IMemoryCache` của `IQuyenPhongService` (K-15).
- **`GET /api/v1/sv/tra-cuu/thiet-bi?trang=1&kichThuoc=20` (`tra_cuu`):**
  - Lần 1: **2 lệnh** (`268 ms` = `102 ms` `CountAsync` + `166 ms` `ToListAsync`).
  - Lần 2: **2 lệnh** (`523 ms` = `221 ms` + `302 ms`).

### 4.3 Phân tích và quyết định theo D.5
- Thời gian thực thi trên PostgreSQL (`0.05–0.29 ms`) chiếm tỷ trọng không đáng kể so với p95 trên Render (`4321.52–8723.52 ms`).
- Ngay cả `tra_cuu` chỉ có 2 lệnh SQL nhưng p95 đã đạt `4.34 s` dưới tải 100 VU. Nguyên nhân nút cổ chai nằm ngoài truy vấn SQL: giới hạn CPU/RAM của **gói Render free**, khoảng cách địa lý **Render Oregon (US West) ↔ Supabase Singapore (`ap-southeast-1`)**, và `Maximum Pool Size=10` khiến các request phải chờ kết nối và nhân độ trễ theo số round-trip tuần tự (`kiem_the` 5 lệnh → `8.72 s`, `kiem_thiet_bi` 4 lệnh → `7.38 s`).
- **Quyết định (theo bảng D.5):** **Không sửa mã nguồn** trong D26-V. Ghi nhận hạn chế của gói miễn phí theo KT 13 / CV 17.2 và chuyển bằng chứng round-trip sang owner tương ứng.

## 5. Thay đổi mã (nếu có)
- Không có thay đổi mã sản xuất trong D26-V (theo quyết định D.5).
- Không áp dụng sửa đổi nào; việc đo lại sau điều chỉnh hạ tầng/tối ưu của nhóm thuộc V28 trên candidate K27.

## 6. Chuyển owner / đề xuất
- **Gửi Khôi (hạ tầng & module Auth/SinhVien/ViPham):**
  - Hạ tầng: Render Oregon ↔ Supabase Singapore + `Maximum Pool Size=10` + gói free là nguyên nhân chính khiến p95 vượt `1500 ms` và phát sinh 22 lỗi `status=0` lúc warmup.
  - `kiem_the`: đang chạy 5 round-trip tuần tự (trong đó 4 lệnh thuộc Auth/Khôi/Lợi; `MuonTraReader` chỉ 1 lệnh).
- **Gửi Lợi (`DanhMucReader`):**
  - `kiem_thiet_bi`: đang gọi tuần tự 3 lệnh `LayThietBiAsync`, `LayPhongAsync`, `LayLoaiAsync`.
- **Đề xuất cần nhóm duyệt (KT 13 / CV 5.3, chưa đưa vào mã D26-V):**
  - Nếu giữ nguyên hạ tầng gói miễn phí, nhóm xem xét cho phép dùng `IMemoryCache` 5–10 giây **chỉ cho kết quả hiển thị** của `GET /api/v1/sv/tra-cuu/thiet-bi` (tuyệt đối không cache quyết định khả dụng ở luồng ghi).

## 7. Chưa kiểm chứng / BLOCKED / OPEN
- Số liệu `pg_stat_activity` và `max_connections` phía Supabase #2 trong lúc chạy tải: `BLOCKED` (chờ Khôi bổ sung nếu trích xuất thêm từ dashboard).
- Loại mạng và vị trí địa lý máy chạy k6: `OPEN`.
- Quy mô dữ liệu DB #2 hiện tại còn ít (`1 SV`, `2 phòng`, `2 loại`, `10 thiết bị`, `0 phiếu mượn`) — nếu nhóm muốn đo với dữ liệu lớn hơn cho D28 cần chốt lại trước khi chạy V28.
- Kết quả đo lại trên môi trường triển khai (V28): chưa thực hiện.
