# D28-V — Bàn giao đo lại NFR-03 trên candidate K27 và kiểm luồng mượn trả với Android/web thật

Người lập: Nguyễn Đại Vương · Ngày: 10/12/2026 · Giờ thực tế: 4 giờ · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Đã làm:
  - Tạo nhánh mới từ `develop` (`6538281`) tại `feature/retest-load-and-borrow-return-e2e`.
  - Kiểm tra công cụ (`k6.exe v1.2.3`, Node `v24.15.0`), SHA-256 `schema.sql` và `du-lieu-do.json`, cấu hình web (`localhost:3000`) và Android debug (sửa cục bộ `API_BASE_URL` không commit, đã `git restore` sau khi xong) trỏ Render.
  - Xác nhận Gate 0 (8/8 điều kiện) và chạy lượt đo lại **100 VU (`nfr03-tai-100vu.js`)** trên candidate K27 (`ab55c19`, `dep-dcd7qts9v7es739aau30`), thu thập quan sát hạ tầng từ Khôi (mục `6.8e`).
  - Xác minh dữ liệu sau cấp (Phần 4) và chạy đầy đủ **E2E-1** (11 bước) và **E2E-2** (12 bước) trên API K27 thật với Android emulator (`Pixel_5`, APK debug từ `6538281`) và Web (`localhost:3000`, commit `6538281`), kèm đối chiếu DB #2 chỉ đọc.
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

- **Quan sát hạ tầng (mục 6.8e, khung 18:10–18:17 UTC+7 / 11:10–11:17Z, Khôi cung cấp):**
  - **Restart / Deploy:** 0 restart trong khung 18:10–18:17 (deploy gần nhất kết thúc lúc `17:24:07 +07:00`).
  - **CPU (cores):** Trước tải (`18:09`) `0.0071` → tăng lên `0.0350` (`18:11`), đỉnh `0.1361` cores lúc `18:13`, giữ quanh `0.0791–0.1206` (`18:14–18:17`) → hạ về `0.0066` (`18:18`).
  - **RAM:** Trước tải (`18:09`) `139.5 MB` → tăng dần từ `140.7 MB` (`18:10`) lên đỉnh `176.4 MB` (`18:14–18:16`), sau tải (`18:17–18:18`) còn `169.8–169.9 MB`.
  - **Log lỗi / Pool:** 0 log lỗi/cảnh báo (`error/fail/exception/timeout/pool/500/502/503`) ngoài log định kỳ của `BoChayLich`.
  - **Job lag (`BoChayLich`):** Ngoài tải (`18:10` & `18:17`): `J7 GuiEmail` `2555 ms / 878 ms`; `J1, J2, J4, J5` khoảng `526–703 ms`. Trong đỉnh tải (`18:12–18:16`): `J7 GuiEmail` tăng lên `6475–6724 ms`; `J3 KhoaQuyenMuon` `2056–2196 ms`; `J1, J2, J4, J5` tăng lên `1673–2033 ms` (tất cả đều xử lý 0 phần tử).
  - **`pg_stat_activity` trên DB #2 (đo sau khi k6 kết thúc):** `idle = 9`, `active = 1`, `<null>` (background) `= 1`.

## 5. Kết quả E2E
Ghi chú vận hành: E2E chạy lúc `19:18–19:38` UTC+7 (sau `17:00:00`), nên đã tạm đổi `gio_dong_cua` từ `17:00` thành `23:00` qua `/qt/cau-hinh/tham-so` trước khi chạy và khôi phục về `17:00` ngay sau khi hoàn tất E2E-2. Ảnh màn hình lưu ngoài Git trong `backend/TestResults/D28V/`.

### 5.1 E2E-1 (namespace E1)
| Bước | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|
| 1. SV `D28V-E1` tra cứu `D28V-E1-LOAI` (SCR-SV-02/03) | Còn hàng, `khaDung = 2` | Hiển thị `D28V-E1-LOAI`, `D28V-E1-PHONG · D28V`, `Số lượng khả dụng: 2` (`e2e1-step1.png`) | PASS |
| 2. SV gửi phiếu phòng E1, loại E1 × 1, 2 giờ (SCR-SV-04/05) | Phiếu `CHO_DUYET`, chưa giữ chỗ, mã `YC-…` | Tạo `YC-261210-000001`, trạng thái `Chờ duyệt`, chưa giữ chỗ (`e2e1-step2.png`) | PASS |
| 3. NV duyệt phiếu trên web (`/nv/phieu-yeu-cau/duyet`) | `DA_DUYET`, `hanGiuCho = duyệt + 30p`, `khaDung = 1` | HTTP 200, `thoiDiemDuyet = 19:23:28`, `hanGiuCho = 19:53:28` (+30 phút) | PASS |
| 4. SV kiểm tra SCR-SV-07/SV-13 và `khaDung` | `DA_DUYET`, có thông báo duyệt, `khaDung = 1` | `Đã duyệt` (`Đã giữ chỗ lúc 10/12/2026 19:23`), `Tra cứu` còn `1`, `SCR-SV-13` có thông báo duyệt (`e2e1-step4.png`) | PASS |
| 5. NV kiểm tra thẻ `D28V-E1` (`/nv/giao-thiet-bi/the`) | Hồ sơ SV, `hopLe = true` | HTTP 200, `SV D28V E1`, `Hợp lệ`, đang mượn `0/2` | PASS |
| 6. NV chọn nguồn Phiếu yêu cầu (`/nv/giao-thiet-bi/nguon`) | Nguồn hợp lệ | HTTP 200, `hopLe = true` cho `YC-261210-000001` | PASS |
| 7. NV kiểm tra `D28V-E1-TB-1` (`/nv/giao-thiet-bi/thiet-bi`) | `hopLe = true` | HTTP 200, hợp lệ, mô tả ban đầu `Nguyên vẹn` | PASS |
| 8. NV lập phiếu mượn (`/nv/giao-thiet-bi/phieu`) | `DANG_MUON`, có `PM-…` và hạn trả | HTTP 201, `PM-261210-000001`, `DANG_MUON`, giao `19:26:05`, hạn trả `21:26:05` (`min(19:26 + 2h, 23:00)`) | PASS |
| 9. SV xem lịch sử/chi tiết (SCR-SV-09/10) | `DANG_MUON`, đúng thiết bị, hạn trả khớp | Hiển thị `PM-261210-000001`, `Đang mượn`, `D28V-E1-TB-1`, hẹn trả `21:26` (`e2e1-step9.png`) | PASS |
| 10. NV nhận trả **Nguyên vẹn** (`/nv/nhan-tra/kiem-tra`) | `DA_TRA`, `SAN_SANG`, không biên bản | HTTP 200, trả thực tế `19:27:34`, phiếu `DA_TRA`, không biên bản | PASS |
| 11. SV làm mới SCR-SV-09/10 và tra cứu lại | `DA_TRA`, `khaDung = 2` | Phiếu `Đã trả` (`Nguyên vẹn`, trả `19:27`), `D28V-E1-LOAI` trở lại `Còn: 2` (`e2e1-step11.png`) | PASS |

### 5.2 E2E-2 (namespace E2)
| Bước | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|
| 1. NV giao `D28V-E2-TB-1` trực tiếp cho `D28V-E2-P` | `DANG_MUON`, `khaDung = 0` | HTTP 201, `PM-261210-000002`, `DANG_MUON`, giao `19:29:46`, hạn trả `23:00:00` | PASS |
| 2. SV `W1` tra cứu `D28V-E2-LOAI` | Hết hàng, có nút đăng ký chờ | `Số lượng khả dụng: 0`, `Hết hàng`, có nút `Đăng ký chờ` (`e2e2-step2.png`) | PASS |
| 3. `W1` đăng ký chờ | `DANG_CHO`, STT 1, có mã `DK-…` | `DK-261210-000001`, `Đang chờ`, `Số thứ tự chờ: 1` (19:30) | PASS |
| 4. `W2` đăng ký chờ sau `W1` | `DANG_CHO`, STT 2 | `DK-261210-000002`, `Đang chờ`, `Số thứ tự chờ: 2` (19:30) (`e2e2-step4.png`) | PASS |
| 5. NV xem `/nv/danh-sach-cho` phòng E2 | `W1` trước, `W2` sau | `DK-261210-000001` (STT 1) trước, `DK-261210-000002` (STT 2) sau, đều `DANG_CHO` | PASS |
| 6. NV nhận trả `PM-261210-000002` của `P`, Nguyên vẹn | `P` `DA_TRA`; `W1` `DA_THONG_BAO` (+30p); `W2` `DANG_CHO` | HTTP 200, trả `19:32:00`; `W1` → `DA_THONG_BAO` (`hanGiuCho = 20:02:02`), `W2` vẫn `DANG_CHO` | PASS |
| 7. `W1` xem SCR-SV-08 và SCR-SV-13 | `DA_THONG_BAO` + hạn giữ chỗ; có thông báo | `SCR-SV-08` hiện `Hạn giữ chỗ: 10/12/2026 20:02`, `SCR-SV-13` có thông báo sẵn sàng (`e2e2-step7.png`, `e2e2-step7-notif.png`) | PASS |
| 8. `W2` xem SCR-SV-08 | Vẫn `DANG_CHO` | Hiển thị `Đang chờ`, `Số thứ tự chờ: 1` (`e2e2-step8.png`) | PASS |
| 9. NV giao cho `W1` nguồn Danh sách chờ trước hạn | `W1` `DA_NHAN`, phiếu `DANG_MUON` mới | HTTP 201, `PM-261210-000003`, `DANG_MUON`, giao `19:35:16`, hạn trả `23:00:00` | PASS |
| 10. NV nhận trả từ `W1`, Nguyên vẹn | `W1` `DA_TRA`; `W2` `DA_THONG_BAO` | HTTP 200, trả `19:36:02`, `W2` (`DK-261210-000002`) → `DA_THONG_BAO` (`hanGiuCho = 20:06:04`) | PASS |
| 11. `W2` rời / từ chối nhận trên SCR-SV-08 | `DA_HUY`, không vi phạm | Bấm `Từ chối nhận` → `Đã hủy`, `Đã hủy, không tính vi phạm.` (`e2e2-step11.png`) | PASS |
| 12. `W2` tra cứu lại `D28V-E2-LOAI` | `khaDung = 1`, `SAN_SANG` | Hiển thị `D28V-E2-LOAI`, `D28V-E2-PHONG · D28V`, `Còn: 1` (`e2e2-step12.png`) | PASS |

### 5.3 Đối chiếu DB (chỉ đọc)
- **E2E-1 (`D28V-E1`):**
  - `phieu_yeu_cau_muon`: `YC-261210-000001` = `DA_NHAN`.
  - `phieu_muon`: `PM-261210-000001` (`ma_yeu_cau = YC-261210-000001`) = `DA_TRA`.
  - `chi_tiet_phieu_muon`: `D28V-E1-TB-1`, `NGUYEN_VEN`, trả lúc `12:27:34 UTC` (`19:27:34 +07:00`).
  - `thiet_bi` (`D28V-E1-PHONG`): `D28V-E1-TB-1` và `D28V-E1-TB-2` đều `SAN_SANG`.
  - `vi_pham`: 0 dòng.
- **E2E-2 (`D28V-E2-P`, `D28V-E2-W1`, `D28V-E2-W2`):**
  - `dang_ky_cho`: `DK-261210-000001` (`W1`) = `DA_NHAN`; `DK-261210-000002` (`W2`) = `DA_HUY`.
  - `phieu_muon`: đúng 2 phiếu — `PM-261210-000002` (`P`, `ma_dang_ky = NULL`) = `DA_TRA`; `PM-261210-000003` (`W1`, `ma_dang_ky = DK-261210-000001`) = `DA_TRA`.
  - `chi_tiet_phieu_muon`: cả hai `D28V-E2-TB-1`, `NGUYEN_VEN`.
  - `thiet_bi` (`D28V-E2-PHONG`): `D28V-E2-TB-1` = `SAN_SANG`.
  - `vi_pham`: 0 dòng.

## 6. Phiên bản từng phần
| Thành phần | Giá trị |
|---|---|
| API (Render) | `ab55c19ab8b32d38792fd1d6775ad13b7cbd7d8e`, `dep-dcd7qts9v7es739aau30`, Live `2026-12-10 17:24:07 (UTC+7)` (bao gồm fix D27-V `a0ce469`) |
| DB #2 | Supabase #2, `schema.sql` SHA-256 `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1`, chỉ có nền `0001_nen` (chưa có migration `0002`) |
| k6 | `k6.exe v1.2.3 (commit/e4a5a88f7c, go1.24.6, windows/amd64)` |
| Web | Commit `6538281`, nhánh `feature/retest-load-and-borrow-return-e2e`, Node `v24.15.0`, `NEXT_PUBLIC_API_BASE_URL=https://quan-ly-muon-tra-api.onrender.com` (`.env.local` gitignored) |
| Android | Commit `6538281`, nhánh `feature/retest-load-and-borrow-return-e2e`, sửa cục bộ `API_BASE_URL` thành `https://quan-ly-muon-tra-api.onrender.com/` (không commit, đã `git restore`), emulator `Pixel_5` (`emulator-5554`) |
| Dữ liệu | Trước k6: `2, 2, 10, 5, 2, 2, 1, 0, 0, 0, 0`; sau cấp dữ liệu E2E: `4, 4, 13, 8, 2, 2, 3, 0, 0, 0, 0`; tham số sau khôi phục: `gio_mo_cua=07:00:00`, `gio_dong_cua=17:00:00`, `thoi_gian_giu_cho_phut=30`, `an_han_phut=15` |

## 7. Ticket lỗi
- **NFR-03 (đo tải 100 VU):** FAIL — cả 6 ngưỡng `p95 < 1500 ms` vẫn vượt ngưỡng trên hạ tầng Render free / Oregon ↔ Singapore / pool 10 (số liệu chi tiết tại mục 4).
- **E2E-1 & E2E-2:** Không phát sinh lỗi (11/11 bước E2E-1 PASS, 12/12 bước E2E-2 PASS).

## 8. Chưa kiểm chứng / BLOCKED / OPEN
- Các nhánh ngoài phạm vi D28-V (hết hạn giữ chỗ/không đến nhận, 3 nguồn giao đầy đủ, trả từng phần, trả trễ/hư hỏng/mất): thuộc phạm vi D31-V đến D33-V.
- Gửi email thật: ngoài phạm vi (`Email__Provider=Log`, K-114); đã kiểm thông báo trong app.
