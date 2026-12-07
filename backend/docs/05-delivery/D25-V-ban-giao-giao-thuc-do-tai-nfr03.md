# D25-V — Bàn giao giao thức đo tải NFR-03 (100 người dùng ảo)

Người lập: Nguyễn Đại Vương · Ngày: 07/12/2026 · Giờ thực tế: 1 giờ · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Script `backend/tests/load/nfr03-tai-100vu.js`; câu SQL `backend/tests/load/xuat-du-lieu-do.sql`; tài liệu này.
- Không đổi mã production, OpenAPI, schema, migration, manifest, `Program.cs`.
- Nhánh: `feature/load-test-protocol-and-script` (tách từ `develop` tại `08f92b5`). Commit: `d003c03` (và commit tài liệu này).

## 2. Giao thức
| Mục | Giá trị |
|---|---|
| Yêu cầu | NFR-03: p95 < 1500 ms, 100 người dùng đồng thời (SRS; KT 13, 17) |
| Ba request đo | `GET /api/v1/sv/tra-cuu/thiet-bi` (SV); `GET /api/v1/quay/sinh-vien/the/{maThe}` (NV); `POST /api/v1/quay/phieu-muon/kiem-tra-thiet-bi` (NV) |
| Mô hình tải | 1 kịch bản `ramping-vus`: 100 VU; mỗi VU lặp tra cứu → kiểm thẻ → kiểm thiết bị, nghỉ 1 s sau mỗi request (Q1: Khôi đã xác nhận) |
| Warmup | Ramp 0→100 VU trong 60 s (tag `phase=warmup`), tính vào số đo "tổng", **không loại** |
| Giữ tải | 100 VU trong 300 s (tag `phase=do`) |
| Tổng tối đa | 720 s (access token 15 phút); ngoài ra graceful 30 s |
| Timeout từng request | 30 s (request quá hạn tính là lỗi, thời gian vẫn nằm trong p95) |
| Dữ liệu vào | Tệp `du-lieu-do.json` xuất bằng `xuat-du-lieu-do.sql` trên DB đo; 1 SV + 1 NV đăng nhập ở `setup()`; mã thẻ/thiết bị xoay vòng; 5 dạng truy vấn tra cứu luân phiên |
| Cách đọc p95 | `http_req_duration` (không gồm thiết lập kết nối); tổng: tag `endpoint`; ổn định: metric `do_*` |
| Ngưỡng | 6 ngưỡng p95 < 1500 ms (3 tổng + 3 ổn định); `loi_401` = 0 |
| Cách ghi lỗi | `http_req_failed` (mọi mã ≠ 200); `phan_hoi_2xx/4xx/5xx/khong_co`; log `LOI endpoint=… status=… body=…` (tối đa 3 dòng/VU), ghi `traceId` để đối chiếu log Render |
| Lượt không hợp lệ | setup thất bại; có `loi_401`; có 4xx do dữ liệu/quyền (xem log); chạy sai build/seed/cấu hình đã khóa |
| Ghi "lạnh" | Dòng `KHOI_DONG_HEALTH thoiGianMs=` + số liệu pha warmup. Không loại khỏi kết luận. |
| Ngưỡng tỷ lệ lỗi | Nguồn không quy định; chỉ ghi nhận và giải thích |

Lệnh chạy chuẩn (PowerShell, tại gốc repo; đặt biến môi trường như Phần 3.2 của hướng dẫn, `BASE_URL` = địa chỉ API đo):

    k6 run backend\tests\load\nfr03-tai-100vu.js --summary-export backend\TestResults\<DxxV>\summary.json --log-output=file=backend\TestResults\<DxxV>\k6.log

## 3. Điều kiện đo cần khóa (điền lúc đo, giữ nguyên giữa D26 và D28 trừ build)
| Mục | D26 (baseline K25) | D28 (candidate K27) |
|---|---|---|
| Commit/image build | `OPEN` | `OPEN` |
| Phiên bản k6 | `k6.exe v1.2.3 (commit/e4a5a88f7c, go1.24.6, windows/amd64)` | `k6.exe v1.2.3 (commit/e4a5a88f7c, go1.24.6, windows/amd64)` |
| `schema.sql` SHA256 / cách khởi tạo DB | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| Dự án Supabase | `#2` | `#2` |
| `Maximum Pool Size` (Render) | `10` | `10` |
| Biến Render: `Scheduler__Bat`, `Email__Provider`, `RateLimitAuth__*` | `Scheduler__Bat="true"`, `Email__Provider=Log` (K-114), `RateLimitAuth__SoYeuCau="30"`, `RateLimitAuth__CuaSoGiay="60"`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED="true"` | `Scheduler__Bat="true"`, `Email__Provider=Log` (K-114), `RateLimitAuth__SoYeuCau="30"`, `RateLimitAuth__CuaSoGiay="60"`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED="true"` |
| Gói Render / vùng | `Render free` (`main`, `autoDeployTrigger: checksPass`; vùng: `OPEN`) | `Render free` (`main`, `autoDeployTrigger: checksPass`; vùng: `OPEN`) |
| Dữ liệu (số dòng) | `OPEN (đo lúc chạy D26)` | `OPEN (đo lúc chạy D28)` |
| Máy chạy k6 (CPU/RAM), mạng, vị trí | `OPEN` | `OPEN` |
| `SO_VU`, `THOI_GIAN_NONG_GIAY`, `THOI_LUONG_GIU_GIAY`, `THINK_GIAY` | `100`, `60`, `300`, `1` | `100`, `60`, `300`, `1` |

## 4. Cửa sổ tải
| Lượt | Ngày | Bắt đầu – kết thúc (giờ VN) | Đối tượng |
|---|---|---|---|
| Baseline | D26 | `10:00–10:30` (dự trù ≥ 30 phút cho một lượt ~7 phút + chuẩn bị) | Candidate K25 |
| Đo lại | D28 | `10:00–10:30`, **trước** khi chạy E2E có thay đổi dữ liệu | Candidate K27 |

Quy tắc trong cửa sổ:
- Vương là **người duy nhất** chạy k6; **không** mở thêm lượt 100 VU song song.
- Khôi quan sát log/tài nguyên/pool/job lag của đúng build đang đo; **không** deploy/redeploy giữa lượt.
- Khóa build, seed, cấu hình; không xuất báo cáo nặng (BaoCao) và không chạy E2E trên DB/instance đang đo.
- Người khác làm kiểm thử **cục bộ** (không trỏ vào DB đang đo) hoặc tài liệu.
- Fix sau D26 chỉ kiểm cô lập; không gán số baseline cho fix. Không đạt p95 thì ghi FAIL.

## 5. Kết quả chạy thật (smoke local)
| Hạng mục | Lệnh/bằng chứng | Kết quả |
|---|---|---|
| `k6 inspect` (100 VU, 60 s + 300 s) | `k6 inspect -e BASE_URL=http://localhost:5283 -e DU_LIEU=... nfr03-tai-100vu.js` | Đạt: `stages` `1m0s` → 100 VU, `5m0s` → 100 VU, `setupTimeout` `4m0s`, đủ 7 ngưỡng. |
| Smoke 3 VU, DB #1 | `smoke-summary.json`, `smoke.log` (DB #1: `phong=17, loai=39, thiet_bi=5, thiet_bi_san_sang=3, sinh_vien=11, phieu_muon=1`; chuỗi kết nối `ConnectionStrings__Test` không đặt `Maximum Pool Size`) | `KHOI_DONG_HEALTH status=200 thoiGianMs=3`; `MAU tra_cuu=200 kiem_the=200 kiem_thiet_bi=200`; `http_reqs=60`, `phan_hoi_2xx=54`, `checks=108/108 (100.00%)`, `http_req_failed=0.00%`, `loi_401=0`, 4xx/5xx=0; `do_tra_cuu` p95=`429.76 ms`, `do_kiem_the` p95=`510.26 ms`, `do_kiem_thiet_bi` p95=`450.01 ms`. *Local pass không là NFR-03 pass.* |

## 6. Chưa kiểm chứng / BLOCKED / OPEN
- Chưa chạy 100 VU thật (D26/D28). Local pass không là NFR-03 pass.
- Q1 (tỷ lệ/think time): Khôi đã xác nhận đồng ý (và lưu ý `RateLimitAuth` 30 req/60s chỉ áp dụng cho 4 endpoint auth, script gọi `/dang-nhap` trong `setup()` nên không dính 429).
- Q6 (DB #2 đã có SV/NV/thiết bị, khối lượng dữ liệu): `OPEN` (tin nhắn của Khôi vẫn còn phần chờ kiểm tra/điền trên DB #2).
- Q7 (giờ cửa sổ D26/D28): đã chốt `10:00` giờ VN cho cả D26 và D28 (dự trù ≥ 30 phút/lượt), kèm quy tắc cửa sổ.
- Số liệu Render (pool, biến cấu hình): đã có từ Khôi (`Maximum Pool Size=10`, `Scheduler__Bat="true"`, `Email__Provider=Log`, `RateLimitAuth__SoYeuCau="30"`, `RateLimitAuth__CuaSoGiay="60"`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED="true"`, `Render free`); vùng Render và giờ chốt candidate K25 (D25-K) còn `OPEN`.
- D24-V: đã có trên `develop` (`08f92b5`).
- SQL xuất dữ liệu: đã chạy thành công trên DB #1 (`10 ma the; 3 thiet bi; 39 loai; 17 phong; 9 tu khoa`).
