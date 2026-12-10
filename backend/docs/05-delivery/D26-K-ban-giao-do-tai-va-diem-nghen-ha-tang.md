# D26-K — Đo và sửa điểm nghẽn hạ tầng trên bản triển khai thật

Người lập: Đinh Nhật Khôi · Ngày lập: 2026-12-08 (UTC+7) · Trạng thái: bàn giao nội bộ nhóm (baseline candidate K25 hoàn tất; một số mục quan sát trong cửa sổ không chụp kịp được ghi nhận rõ)

## 1. Phạm vi và môi trường kiểm chứng

- D26-K (NFR-03, NFR-08; KT mục 13, 16–17) quan sát log, tài nguyên, pool, health và độ trễ job của candidate K25 trong lượt k6 do Vương thực hiện theo giao thức V25. V26/V28 phụ trách kết luận NFR-03.
- Tài liệu được chuẩn bị trên nhánh hiện tại `develop` theo yêu cầu của Khôi. HEAD nền và `origin/develop` tại lúc đối chiếu GitHub là `dfb17dd1a63a9d2b7033cbe1d0843415f30f3546`. Tài liệu đang ở working tree.

| Thông tin đối tượng đo | Bằng chứng và trạng thái |
|---|---|
| Commit đang Live, giờ triển khai, nhánh chứa SHA | **ĐÃ KIỂM CHỨNG** — Render Deploy `dep-dcb27fjrjlhs73bo9bkg` (`status: live`), commit `bfa275904934afd541f8857a4865b0ae458255af` (`Merge pull request #131 from dl1803/develop`), triển khai hoàn tất lúc `2026-12-07 10:11:26` UTC+7 (`2026-12-07T03:11:26.46271Z`), nằm trên `origin/main`. |
| Instance, vùng và Auto-Deploy | **ĐÃ KIỂM CHỨNG** — Render API xác nhận dịch vụ `quan-ly-muon-tra-api` (`srv-dc2gd7mk1f9s73fu12i0`), `plan: free`, `region: oregon`, `autoDeploy: yes`, `branch: main` (khớp `render.yaml` và D25-K). |
| Cấu hình Render không bí mật | `render.yaml` và D25-V ghi `RateLimitAuth__SoYeuCau=30`, `RateLimitAuth__CuaSoGiay=60`, `Scheduler__Bat=true`, `Email__Provider=Log`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`. Đọc trực tiếp `env-vars` qua Render API trả `403 forbidden` theo phân quyền token. |
| Pool và timeout | **ĐÃ KIỂM CHỨNG** (Khôi cung cấp từ `ConnectionStrings__Default` trên Render, chỉ ghi thuộc tính không bí mật) — `Port=5432` (session pooler, `SSL Mode=Require`), `Maximum Pool Size=10`. Các thuộc tính `Minimum Pool Size`, `Pooling`, `Timeout`, `Command Timeout` không đặt. |
| Supabase #2 và Reports/Database | **ĐÃ KIỂM CHỨNG** — Dự án `HDT production` (`qkymogudgoeqhuwpvnbj`), `region: ap-southeast-1`, `status: ACTIVE_HEALTHY`, PostgreSQL `17.12.0.000`, `show max_connections` = **`60`**. Transaction pooler cổng `6543` (`pool_mode: transaction`), kết nối ứng dụng qua session pooler cổng `5432`. Render ở `oregon` (US West) nối tới Supabase ở `ap-southeast-1` (Singapore), giải thích RTT ~189 ms. |
| Quy mô và seed trên DB #2 | **ĐÃ KIỂM CHỨNG** — Kết hợp xuất `xuat-du-lieu-do.sql` (`du-lieu-do.json` SHA-256 `55466F451E02A25C7EB7E6382D0ADBF9C95297D22952178F5D694BCEC98247AB`: 1 mã thẻ, 3 thiết bị, 2 loại, 2 phòng, 2 từ khóa) và truy vấn trực tiếp DB #2: `sinh_vien=1`, `loai_thiet_bi=2`, `thiet_bi=10`, `phieu_muon=0`, `bien_ban_vi_pham=0`, `nguoi_dung_he_thong=2` (cùng `phong_thiet_bi=2`, `thiet_bi_san_sang=5`, `sinh_vien_dang_hoc=1`, `nhan_vien_phong=1`, `phieu_yeu_cau_muon=0`, `dang_ky_cho=0`, `chi_tiet_phieu_muon=0`). SHA-256 `schema.sql` trùng D25-V (`5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1`). |

### Đầu ra D25-V và cửa sổ đo

| Mục cần từ Vương (6.0.2) | Bằng chứng và trạng thái |
|---|---|
| 1. Script và commit/PR | **ĐÃ KIỂM CHỨNG** — `backend/tests/load/nfr03-tai-100vu.js`, commit script `d003c0399afdee58c3716e9d9c537a10c93d817d`. [PR #133](https://github.com/dl1803/student-equipment-management/pull/133) đã merge vào `develop` tại `e344b6582686432d7ff7841e1337707dcaa11e4a`. |
| 2. Bắt đầu, kết thúc và warm-up | **ĐÃ KIỂM CHỨNG** — Lượt hợp lệ chính: **09:00:29 – 09:06:56** (giờ VN, 2026-12-08), warm-up 60 giây (`0 → 100 VU`, `phase=warmup`), giữ tải 300 giây ở 100 VU (`phase=do`), graceful 30 giây. Các lượt dừng ở `setup()` (exit 107, không hợp lệ): `08:31:14–08:31:19` & `08:32:04–08:32:10` (401 trước khi cấp tài khoản DB #2), `08:42:27–08:42:39` (`kiem_thiet_bi=404` do xuất nhầm JSON từ DB #1), `08:54:14–08:54:37` (TCP timeout `status=0` ở `GET /health`), `09:19:40–09:20:04` (TCP timeout `status=0` ở `GET /health`). |
| 3. Profile và token | **ĐÃ KIỂM CHỨNG** — 100 VU (`ramping-vus`), think time 1 giây, 3 endpoint: `GET /api/v1/sv/tra-cuu/thiet-bi`, `GET /api/v1/quay/sinh-vien/the/{maThe}`, `POST /api/v1/quay/phieu-muon/kiem-tra-thiet-bi`. `setup()` gọi `GET /health` rồi đăng nhập 1 lần SV + 1 lần NV lấy access token (TTL 15 phút) dùng chung cho các VU; không đăng nhập lại trong vòng lặp đo. |
| 4. Commit API, DB và seed | **ĐÃ KIỂM CHỨNG theo báo cáo của Vương** — API `https://quan-ly-muon-tra-api.onrender.com` (`main` commit `bfa275904934afd541f8857a4865b0ae458255af`), DB Supabase #2, seed `du-lieu-do.json` (SHA-256 `55466F451E02A25C7EB7E6382D0ADBF9C95297D22952178F5D694BCEC98247AB`). Chi tiết xác nhận trực tiếp từ Render Events và Supabase #2 ghi ở bảng đối tượng đo. |
| 5. Kết quả và tính hợp lệ | **ĐÃ KIỂM CHỨNG** — Exit code 99 (HỢP LỆ — KHÔNG ĐẠT NFR-03; D26-K không kết luận NFR-03). `KHOI_DONG_HEALTH` 200 (313 ms); `MAU` 200 cả 3 endpoint. `tra_cuu`: p50 tổng 3176,02 ms / ổn định 3219,29 ms, p95 tổng 4321,52 ms / ổn định 4339,15 ms; `kiem_the`: p50 tổng 7122,03 ms / ổn định 7222,48 ms, p95 tổng 8468,90 ms / ổn định 8723,52 ms; `kiem_thiet_bi`: p50 tổng 5849,18 ms / ổn định 5953,75 ms, p95 tổng 7330,72 ms / ổn định 7381,42 ms. `http_reqs=5397`, `http_req_failed=0,40%` (22/5397), `phan_hoi_2xx=5369`, `4xx=0`, `5xx=0`, `loi_401=0`, `phan_hoi_khong_co=22` (đều `status=0` trong warmup: 20 `tra_cuu`, 1 `kiem_the`, 1 `kiem_thiet_bi`). |

## 2. Kết quả kiểm tra tổng hợp

| Hạng mục | Bằng chứng | Trạng thái |
|---|---|---|
| Nóng/lạnh và khởi động lại | **ĐÃ KIỂM CHỨNG** — Dịch vụ **nóng** liên tục từ `2026-12-07 10:11:18` UTC+7 (mốc `Bộ chạy lịch khởi động, nhịp quét 1 phút.` gần nhất trước cửa sổ, ~22 giờ 49 phút trước lượt đo). **Không có khởi động lại** trong `08:30–09:25` hay trong `09:00:29–09:06:56`. Mẫu `KHOI_DONG_HEALTH` của Vương đạt `200` trong `313 ms`. | ĐÃ KIỂM CHỨNG qua Render Logs & Deploy API. |
| Health (probe nhẹ) | Probe độc lập trước tải (`08:29:36–08:44:36`) có 85/85 mẫu HTTP 200. Bảng chi tiết bên dưới. Chưa có CSV probe chạy trong khung `09:00–09:07`. | ĐÃ KIỂM CHỨNG cho thời đoạn độc lập. **BLOCKED** cho khung `09:00–09:07` (không có CSV cục bộ khung này). |
| RTT ước lượng Render → DB | Chênh lệch trung vị của probe độc lập là 491 − 302 = 189 ms. | ĐÃ KIỂM CHỨNG phép tính trên mẫu độc lập. **BLOCKED** cho khung `09:00–09:07`. |
| Lỗi log ứng dụng | **ĐÃ KIỂM CHỨNG** — Trong khung chính `09:00:29–09:06:56` (96 dòng log): **0** `Bộ chạy lịch khởi động`, **0** `trễ`/`bỏ qua tick`/`lỗi sau`, **0** `pool`/`exhausted`/`timeout`, **0** `Unhandled`/`exception`/`fail`. Trong khoảng `08:30–09:25` (725 dòng), chỉ có 3 nhóm `fail`/`Unhandled` lúc `08:31:16`, `08:32:07`, `08:42:37` (đều thuộc các lượt `setup()` lỗi của Vương trước lượt chính, gồm `LoiNghiepVuException: Không tìm thấy thiết bị TEST-LAP-001.`). | ĐÃ KIỂM CHỨNG qua Render Logs API. |
| CPU/RAM Render | **ĐÃ KIỂM CHỨNG** — CPU tăng từ mức rảnh `0,005–0,009` vCPU lên đỉnh **`0,0940` vCPU lúc `09:03:00` (≈ 94% trần 0,1 vCPU gói Free)**, duy trì `0,074–0,094` vCPU trong `09:02–09:07` rồi về `0,0050` lúc `09:08:00`. RAM tăng từ `171,89 MB` (`09:00`) lên đỉnh **`192,13 MB` (`09:06`)** trên 512 MB. | ĐÃ KIỂM CHỨNG qua Render Metrics API. |
| PostgreSQL, `max_connections` và wait event | **ĐÃ KIỂM CHỨNG một phần** — `max_connections = 60`. Ảnh chụp `pg_stat_activity` sau lượt (09:36 UTC+7) truy vấn được bình thường (`app_backend` idle = 2, `pgbouncer` = 2, `supabase_admin` = 2, `authenticator` = 1, `supabase_read_only_user` active = 1, `supabase_storage_admin` = 1). **Không có ảnh chụp 4 thời điểm trong cửa sổ `09:00–09:07`** (PostgreSQL không lưu lịch sử `pg_stat_activity`). | ĐÃ KIỂM CHỨNG `max_connections` & quyền đọc; thiếu ảnh chụp trong cửa sổ. |
| Job lag | **ĐÃ KIỂM CHỨNG** — Trong `09:00:29–09:06:56`, tất cả 6 job 1 phút (`J1–J5, J7`) chạy đủ **6/6 lần**, `0` trễ, `0` bỏ qua tick, `0` lỗi. Thời lượng `ms` tăng 2,5×–6,7× so với rảnh (`08:30–09:00:28`): `J1` max `2002` vs `529`, `J2` max `1970` vs `702`, `J3` max `2234` vs `903`, `J4` max `2032` vs `705`, `J5` max `1746` vs `529`, `J7` max `6576` (med `5846`) vs `2456` (med `877`). | ĐÃ KIỂM CHỨNG qua Render Logs API. |
| k6 | **ĐÃ KIỂM CHỨNG** — Lượt chính 09:00:29–09:06:56 (exit 99, hợp lệ — không đạt): p95 ổn định `tra_cuu=4339,15 ms`, `kiem_the=8723,52 ms`, `kiem_thiet_bi=7381,42 ms`; 22/5397 lỗi `status=0` ở pha warmup; `4xx=0`, `5xx=0`, `loi_401=0`. | ĐÃ KIỂM CHỨNG từ báo cáo của Vương. |
| EXPLAIN quét thẻ | **ĐÃ KIỂM CHỨNG trên Supabase #1** (mục 6.3.4, bảng `sinh_vien` có 11 dòng): (1) `where upper(sv.ma_sv) = ...` dùng **`Seq Scan on sinh_vien`** (`Execution Time: 0,184 ms`); (2) `where sv.ma_sv = ...` dùng **`Index Only Scan using pk_sinh_vien`** (`Execution Time: 0,727 ms`); (3) `bien_ban_vi_pham` + `upper(vp.ma_sv)` dùng `Index Scan using ix_bb_chua_nop` + `Seq Scan on vi_pham` (`Execution Time: 0,252 ms`). | ĐÃ KIỂM CHỨNG trên #1; ghi **OPEN** theo K-124 (không thêm chỉ mục/đổi mã). |
| Phân loại H1–H8 | **ĐÃ PHÂN LOẠI ĐẦY ĐỦ** — H7 (CPU Render Free chạm ~94% trần 0,1 vCPU) và H2 (tuần tự + kiểm tra trạng thái ở nhóm quầy) là nguyên nhân chính; H5 mức nhẹ; H3/H4/H6 không có bằng chứng; H1 chưa thấy dấu hiệu trong log; H8 không phải nguyên nhân ở quy mô dữ liệu nhỏ (`1` dòng DB #2). | ĐÃ KIỂM CHỨNG — kết luận **Trường hợp A** (không sửa mã). |
| Sửa bottleneck | **Trường hợp A (K-120)** — Không có nguyên nhân đủ 3 điều kiện K-120 nằm trong phạm vi sửa mã của D26-K (nguyên nhân chính là giới hạn CPU 0,1 vCPU gói Free + thiết kế tuần tự giữ nguyên theo K-121 + RTT liên vùng Oregon ↔ Singapore). | KHÔNG CẦN SỬA MÃ (nhánh 6.4 không kích hoạt). |

### Probe health độc lập trước tải

Thời đoạn 08:29:36–08:44:36 ngày 2026-12-08 (UTC+7), trước lượt k6 chưa diễn ra. CSV cục bộ: `%TEMP%\d26k-probe-20261208-012936.csv`. Hai đường dẫn được gọi luân phiên; khoảng cách nhỏ nhất giữa hai lần bắt đầu request xấp xỉ 10,199 giây.

| Đường dẫn | Số mẫu | Min (ms) | Trung vị (ms) | Max (ms) | Khác 200 |
|---|---:|---:|---:|---:|---:|
| `/health` | 43 | 204 | 302 | 22.546 | 0 |
| `/health/ready` | 42 | 375 | 491 | 1.040 | 0 |

Trung vị dùng cách chọn mẫu ở mục 6.2.3. Chênh lệch 189 ms là ước lượng theo hai đường dẫn HTTP, có thể chịu ảnh hưởng của mạng và thời gian xử lý giữa các request. Chưa xác nhận SHA Live và chưa có log job rảnh, nên số probe chỉ phản ánh endpoint công khai tại thời gian ghi trên.

## 3. Phát hiện và xử lý

| Mã | Kết luận hiện tại | Bằng chứng và dữ liệu cần đối chiếu |
|---|---|---|
| H1 — Cạn pool | Không thấy dấu hiệu (chưa đủ ảnh chụp trong lượt) | Log Render `09:00–09:07` có `0` dòng `pool`/`exhausted`/`timeout`. `Maximum Pool Size=10` nằm xa dưới `max_connections=60` của Supabase #2. Không có ảnh chụp `pg_stat_activity` lúc `09:00–09:07`, nên chưa khẳng định tuyệt đối nhưng không có bằng chứng cạn pool để đề xuất đổi cấu hình. |
| H2 — Nhiều lần đi–về DB ở nhóm quầy | **Có bằng chứng phù hợp thiết kế** (ghi OPEN theo K-121) | `kiem_the` (1 kiểm tra trạng thái tài khoản + 4 truy vấn tuần tự) có p95 ổn định `8723,52 ms`, cao gấp ~2× `tra_cuu` (`4339,15 ms`), `kiem_thiet_bi` là `7381,42 ms`. Theo K-121, không bỏ kiểm tra trạng thái tài khoản hay đổi handler trong D26-K; ghi OPEN. |
| H3 — 429 ở auth | **Không có bằng chứng** | `setup()` chỉ đăng nhập 1 SV + 1 NV trước tải; kết quả lượt chính ghi nhận `phan_hoi_4xx=0`. |
| H4 — Token hết hạn gây 401 | **Không có bằng chứng** | Lượt đo dài 6 phút 27 giây (< TTL 15 phút); kết quả ghi nhận `loi_401=0`. |
| H5 — Scheduler tranh chấp tài nguyên | **Có bằng chứng mức độ nhẹ** (không trễ/bỏ tick; ghi OPEN theo K-121) | Tất cả job J1–J5, J7 chạy đủ 6/6 lần trong `09:00–09:07`, `0` trễ, `0` bỏ qua tick; tuy nhiên thời gian xử lý tăng 2,5×–6,7× so với lúc rảnh (đỉnh `J7` `6576 ms`). Theo K-121, không tắt scheduler. |
| H6 — Dịch vụ ngủ hoặc khởi động lại giữa lượt | **Không có bằng chứng** | Mốc `Bộ chạy lịch khởi động` gần nhất là `2026-12-07 10:11:18`, không có restart nào trong `08:30–09:25`. 22 lỗi `status=0` trong pha warmup (`0` lỗi trong pha giữ tải) không kèm restart hay lỗi ứng dụng trên Render. |
| H7 — Giới hạn CPU/RAM | **Có bằng chứng rõ rệt ở CPU** (hạn chế gói miễn phí, không sửa theo K-120) | CPU Render Free chạm đỉnh `0,0940` vCPU (≈ 94% trần 0,1 vCPU) trong `09:02–09:07`; RAM tối đa `192,13 MB`/512 MB. Đây là hạn chế tài nguyên gói miễn phí theo KT 13. |
| H8 — Truy vấn chậm ở DB | **Không phải nguyên nhân trên tập seed hiện tại** (ghi OPEN `UPPER(ma_sv)` theo K-124) | DB #2 chỉ có `sinh_vien=1`, `thiet_bi=10`, `phieu_muon=0`, `bien_ban_vi_pham=0`. EXPLAIN trên Supabase #1 (`sinh_vien=11` dòng) cho `Execution Time` 0,184–0,727 ms (< 100 ms), nhưng xác nhận `UPPER(sv.ma_sv)` ép `Seq Scan` thay vì `Index Only Scan using pk_sinh_vien`. Theo K-124, ghi OPEN cho giai đoạn dữ liệu lớn, không thêm chỉ mục/đổi mã ở D26-K. |

## 4. Rủi ro đã biết, không sửa trong D26-K

- KT 3.4, 9.3 và D24-K ghi nhận cảnh báo trễ dựa trên mốc trong bộ nhớ, có thể bỏ lỡ thời gian dịch vụ ngủ hoặc tắt. Giới hạn tài nguyên của gói miễn phí là rủi ro đã ghi trong KT 13; tác động lên lượt D26 còn chờ số liệu.
- Lưu lượng nền gồm workflow `keep-awake` theo lịch 10 phút/lần và UptimeRobot 5 phút/lần theo bàn giao D25-K.
- K-114 giữ `Email__Provider=Log`. Khi bổ sung bằng chứng Render, che nội dung và địa chỉ email trong log.
- K-121 giữ các lớp bảo vệ auth và scheduler. K-112 giữ cổng migration và hoãn thay đổi lược đồ tới khi có đường nâng cấp.

## 5. Chưa kiểm chứng / BLOCKED

- **Không có CSV probe `/health` & `/health/ready` và ảnh chụp `pg_stat_activity` trong khung `09:00–09:07`:** Chỉ có probe độc lập trước tải (`08:29:36–08:44:36`, 85/85 HTTP 200, RTT ước lượng 189 ms) và ảnh chụp `pg_stat_activity` sau lượt (`09:36`). PostgreSQL không lưu lịch sử `pg_stat_activity`.
- **Image K26 / chuyển tiếp K27:** Không có bản sửa mã hoặc đề xuất đổi pool (Trường hợp A theo K-120). Image ở trạng thái `OPEN` theo K-122 (Render dựng từ `Dockerfile` khi K27 publish). V28 đo lại sau các tối ưu của N25/N26/V26 (nếu có).

## 6. Danh sách file đã thêm / sửa

- Tạo mới: `backend/docs/05-delivery/D26-K-ban-giao-do-tai-va-diem-nghen-ha-tang.md`.
- Sửa: `backend/docs/05-delivery/C0-decision-register.md` (thêm K-119 đến K-124).
