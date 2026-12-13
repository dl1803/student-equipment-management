# Bàn giao D31-K — UAT luồng 1: đặt trước → duyệt → giao → trả nguyên vẹn (RC30)

- **Ngày thực hiện:** 2026-12-13 (UTC+7)
- **Người thực hiện:** Đinh Nhật Khôi (Backend)
- **Căn cứ:** `KE_HOACH_CHI_TIET_40_NGAY.md` (D31-K, mục 3–5), `HUONG_DAN_THUC_HIEN_NGAY_31_D31-K.md`, `C0-decision-register.md` (`K-148`–`K-153`)

---

## 1. Manifest

| Hạng mục | Giá trị thực tế |
|---|---|
| Nhánh thực hiện | `test/uat-luong-1` (từ `develop` `fe5e8b671f7a7ee5ce68d18cd0220fbb76ebdf1f`) |
| `SHA_RC30` (K-140) | `87a83679271340472ee0b45abd233b61f53608dc` (tổ tiên của `origin/main`, 0 thay đổi trong `backend/src`) |
| `origin/main` hiện tại | `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` (sau PR #183 chỉ cập nhật `render.yaml` `Cors__AllowedOrigins` sang Vercel và `K-147`) |
| Render Live | `https://quan-ly-muon-tra-api.onrender.com` · Deploy ID: `dep-dcej2ll9el5s73au6h2g` (Live từ `2026-12-12T18:35:20+07:00`) |
| CSDL UAT | Supabase #2 (`BEGIN READ ONLY … ROLLBACK` cho mọi truy vấn đối chiếu; 1 lệnh `INSERT` duy nhất cho `D31K0001` vào `truong_gia_lap.sinh_vien_truong`) |
| Giờ chạy thực tế (UTC+7) | `2026-12-13 09:08` – `09:12` (cách giờ đóng cửa hơn 7 giờ 45 phút, cùng ngày lịch) |
| Giờ quầy lúc chạy (`tham_so_he_thong`) | `gio_mo_cua = 07:00:00`, `gio_dong_cua = 17:00:00`, `thoi_gian_giu_cho_phut = 30`, `an_han_phut = 15`, `so_ngay_khoa = 3` |
| Quy định nhóm `DAI_HOC` (`ma_loai IS NULL`) | `so_thiet_bi_toi_da = 2`, `thoi_gian_muon_toi_da_gio = 5` |
| Kiểm tra K-136 trước UAT (K-143) | `0` nhóm sinh viên thiếu quy định mượn chung |

---

## 2. Dữ liệu đầu vào (`D31K`)

- **Phòng:** `D31K-PHONG` (`maPhong = 01a26d29-e0ba-7479-a61c-e1157a634c6e`, `coSo = D31K`)
- **Loại thiết bị A:** `D31K-LOAI-A` (`maLoai = 01a26d29-e575-7834-9f5e-374f63caa3de`, `phiTreMoiNgay = 20000`)
- **Loại thiết bị B:** `D31K-LOAI-B` (`maLoai = 01a26d29-e96c-7ee7-ba98-973174dea136`, `phiTreMoiNgay = 30000`)
- **Thiết bị (`SAN_SANG`, `ngung_su_dung = false`):** `D31K-A-TB-1`, `D31K-A-TB-2` (loại A), `D31K-B-TB-1`, `D31K-B-TB-2` (loại B)
- **Nhân viên quầy:** `d31k-nv` (`maNV = D31K-NV`, `maNguoiDung = 01a26d2a-191e-7cea-b0f5-adb618a5fca9`, được cấp quyền `D31K-PHONG`)
- **Sinh viên UAT:** `D31K0001` (`DAI_HOC`, `han_the = 2028-12-31`, `DANG_HOC`), sao chép hash mật khẩu từ SV mẫu `24520001` trong `truong_gia_lap.sinh_vien_truong`
- **Chứng từ phát sinh:**
  - Phiếu yêu cầu: `YC-261213-000002`
  - Phiếu mượn: `PM-261213-000004`
  - 4 mã ảnh:
    - `BAN_DAU` (loại A): `01a26d2a-c043-77ec-8d62-c20a7b3edab7`
    - `BAN_DAU` (loại B): `01a26d2a-c79b-7015-a417-f9e785794b04`
    - `KHI_TRA` (loại A): `01a26d2b-0fec-778d-9d50-0ce1e0d9eba4`
    - `KHI_TRA` (loại B): `01a26d2b-1430-7dde-bcb2-d3bccaa9bf16`
  - Mốc lọc nhật ký (`$tu` UTC): `2026-12-13T02:10:07.526Z`

---

## 3. Kết quả chạy luồng E2E-1 qua API (B0–B12)

Toàn bộ các bước chuẩn bị 6.1 (tạo phòng, 2 loại, 4 thiết bị, NV, cấp quyền phòng, kiểm `/auth/toi`, `/sv/toi`) và luồng B0–B12 đều `PASS` (`failCount = 0`), log lưu ngoài Git tại `backend/TestResults/D31K/`.

| Bước | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|
| 6.0 Smoke & K-136 | `/health` 200, `/health/ready` 200, `/auth/toi` 401; K-136 = 0 | `200`, `200`, `401`; 0 nhóm thiếu quy định; `gio_viet_nam = 2026-12-13 09:09:03` | PASS |
| 6.1 Dựng dữ liệu `D31K` | Tạo đủ phòng/loại/4 thiết bị/NV/SV; `/sv/toi` = 200 `BINH_THUONG` | Mọi API trả `201`/`200`; `/sv/toi` = `200` (`DANG_HOC`, `BINH_THUONG`) | PASS |
| B0–B1 Tra cứu ban đầu | `soLuongKhaDung` loại A = 2, loại B = 2 | `HTTP 200`, A = `2`, B = `2` | PASS |
| B2 Gửi phiếu yêu cầu | `201`, `CHO_DUYET`, `hanGiuCho` rỗng; khả dụng vẫn 2/2 | `HTTP 201`, `YC-261213-000002`, `CHO_DUYET`, khả dụng A = `2`, B = `2` | PASS |
| B3 NV xem & kiểm tra duyệt | Có trong danh sách `CHO_DUYET`; `duocDuyet = true` | `HTTP 200`, thấy `YC-261213-000002`, `duocDuyet = true` | PASS |
| B4 NV duyệt phiếu | `200`, `DA_DUYET`, có `hanGiuCho` | `HTTP 200`, `DA_DUYET` | PASS |
| B5 SV thấy duyệt & giữ chỗ | `DA_DUYET`, có thông báo, khả dụng giảm còn 1/1 | `HTTP 200`, có thông báo chứa `YC-261213-000002`, khả dụng A = `1`, B = `1` | PASS |
| B6 Quét thẻ & kiểm tra nguồn/TB (G1) | Thẻ hợp lệ, nguồn hợp lệ, `maSV` khớp `D31K0001`, 2 loại, 2 thiết bị hợp lệ | Tất cả `HTTP 200`, `hopLe = true`, `nguon = D31K0001 = the` | PASS |
| B7 Tải 2 ảnh `BAN_DAU` | 2 lần `201`, trả 2 `maAnh` | `201`, nhận đủ 2 `maAnh` của NV `d31k-nv` | PASS |
| B8 NV lập phiếu giao | `201`, `DANG_MUON`, 2 chi tiết kèm ảnh ban đầu | `HTTP 201`, `PM-261213-000004`, `DANG_MUON` | PASS |
| B9 Đối chiếu bàn giao & khả dụng | `ban-giao` đúng `PM`/`D31K0001`; SV thấy `DANG_MUON`; YC `DA_NHAN`; khả dụng 1/1 | Tất cả `HTTP 200`, `DA_NHAN`, khả dụng A = `1`, B = `1` | PASS |
| B10 Tải 2 ảnh `KHI_TRA` & nhận trả | 2 lần `201`, ghi kết quả `NGUYEN_VEN` trả `200` `DA_TRA` | `201` × 2, `POST ket-qua-kiem-tra` trả `200` `DA_TRA` | PASS |
| B11 SV thấy `DA_TRA` & hồi khả dụng | `DA_TRA`, khả dụng quay về 2/2, `vi-pham` `tongSo = 0` | `HTTP 200`, `DA_TRA`, A = `2`, B = `2`, `tongSo = 0` | PASS |
| B12 URL ký ảnh Storage thật | Cả 4 URL `BAN_DAU` và `KHI_TRA` (2 ảnh loại A, 2 ảnh loại B) đều `200 image/jpeg` | `01a26d2a-c043-77ec-8d62-c20a7b3edab7` (`D31K-A-TB-1`, `BAN_DAU`): `200 image/jpeg 692`; `01a26d2b-0fec-778d-9d50-0ce1e0d9eba4` (`D31K-A-TB-1`, `KHI_TRA`): `200 image/jpeg 692`; `01a26d2a-c79b-7015-a417-f9e785794b04` (`D31K-B-TB-1`, `BAN_DAU`): `200 image/jpeg 693`; `01a26d2b-1430-7dde-bcb2-d3bccaa9bf16` (`D31K-B-TB-1`, `KHI_TRA`): `200 image/jpeg 693` | PASS |

---

## 4. Đối chiếu DB (`BEGIN READ ONLY … ROLLBACK`)

| Nhóm kiểm tra | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|
| **6.3.1 Chứng từ & trạng thái** | `phieu_yeu_cau_muon`: `DA_NHAN`, `duyet_boi_nv = t`, `thoi_gian_giu = 00:30:00`; `chi_tiet_yeu_cau_muon`: 2 dòng (`so_luong = 1`); `phieu_muon`: `DA_TRA`, `lap_boi_nv = t`, `khoang_han = 02:00:00`; `chi_tiet_phieu_muon`: 2 dòng `phi_tre_moi_ngay` `20000`/`30000`, `NGUYEN_VEN`, `nhan_tra_boi_nv = t`, `ma_khung` rỗng; 4 thiết bị `SAN_SANG`; `vi_pham = 0` | `YC-261213-000002` `DA_NHAN`, `duyet_boi_nv = t`, `thoi_gian_giu = 00:30:00`; 2 dòng chi tiết YC; `PM-261213-000004` `DA_TRA`, `lap_boi_nv = t`, `khoang_han = 02:00:00`; 2 chi tiết `20000`/`30000`, `NGUYEN_VEN`, `nhan_tra_boi_nv = t`, `ma_khung` rỗng; 4 TB `SAN_SANG`, `ngung_su_dung = f`; `so_vi_pham = 0` | PASS |
| **6.3.2 Nhật ký (`nhat_ky_he_thong`)** | Tổng 9 dòng (`DUYET_YEU_CAU_MUON`: 1, `SUA` TB: 4, `NHAN_YEU_CAU_MUON`: 1, `LAP_PHIEU_MUON`: 1, `GHI_KET_QUA_KIEM_TRA`: 2); `tat_ca_la_nv = t`, `la_sv = f` | Đúng **9 dòng** khớp từng loại (`1 + 4 + 1 + 1 + 2`), `tat_ca_la_nv = t`, `la_sv = f` ở mọi dòng; 4 dòng `SUA` đổi đúng chiều `SanSang → DangDuocMuon` và `DangDuocMuon → SanSang` | PASS |
| **6.3.3 Outbox (`thong_bao`)** | Đúng 2 dòng (`UNG_DUNG` `DA_GUI`, `EMAIL` `DA_GUI` sau J7), `khoa_trung_lap = DUYET:YC-261213-000002`, không có dòng cho NV | Đúng **2 dòng**: `UNG_DUNG` (`DA_GUI`, `so_lan_thu = 0`) và `EMAIL` (`DA_GUI`, `so_lan_thu = 1`), `ma_sv_nhan = D31K0001`, `co_nv = f`, `khoa_trung_lap = DUYET:YC-261213-000002` | PASS |
| **6.3.4 Ảnh (`anh_tai_len`)** | 4 dòng gắn `CHI_TIET_PHIEU_MUON` (`BAN_DAU` + `KHI_TRA` cho 2 TB), `bucket = tinh-trang-anh`, `image/jpeg`, `tai_boi_nv = t`, `anh_chua_gan = 0` | Đúng **4 dòng** (`D31K-A-TB-1`: `BAN_DAU` 692B, `KHI_TRA` 692B; `D31K-B-TB-1`: `BAN_DAU` 693B, `KHI_TRA` 693B), `bucket = tinh-trang-anh`, `tai_boi_nv = t`, `anh_chua_gan = 0` | PASS |
| **6.3.5 Nguyên tử / bất biến** | `dong_chi_tiet_dang_mo = 0`, `thiet_bi_con_dang_duoc_muon = 0` | `dong_chi_tiet_dang_mo = 0`, `thiet_bi_con_dang_duoc_muon = 0` | PASS |

**Nhận xét đối chiếu (theo KT 12.1 và K-114/K-146):**
- Việc đóng phiếu (`DANG_MUON → DA_TRA`) không có dòng nhật ký riêng và việc SV gửi phiếu yêu cầu (B2) không có dòng nhật ký: đúng theo KT 12.1 hiện hành, không coi là lỗi.
- Trạng thái `DA_GUI` của dòng `EMAIL` được ghi nhận dưới cấu hình `Email__Provider=Log` (K-114/K-146) — **không chứng minh thư đã đến hộp thư thật**.

---

## 5. Quan sát client RC30 (mục 6.5, K-149)

| Client | Build / Môi trường | Kết quả | Trạng thái |
|---|---|---|---|
| Web (`https://quan-ly-muon-tra-web.vercel.app`) | Vercel production (Render CORS đặt `https://quan-ly-muon-tra-web.vercel.app` theo `K-147`; **chưa có deployment ID / commit của Web để đối chiếu với RC30**, trong repo chưa có `D30-T`) | Đã đăng nhập `d31k-nv` qua Playwright Chromium (`v1259`), không lỗi CORS; `/nv` hiển thị `NV D31K` và phòng `D31K-PHONG`; `/nv/nhan-tra` tìm `D31K0001` → tab **Đã trả** hiển thị đúng `PM-261213-000004`, `D31K0001 · SV D31K E1`, mượn `13/12/2026 09:10`, hẹn trả `13/12/2026 11:10`, trạng thái `Đã trả`, số thiết bị `2` (UI tab Đã trả chỉ hiển thị dòng tổng hợp, không mở chi tiết ảnh; 4 ảnh đã xác minh ở B12). Chưa đối chiếu được deployment Vercel với bản Web RC30 nên chưa chốt PASS cho Web RC30 | **CHƯA XÁC MINH RC30** |
| Android | Chưa có bàn giao APK / tài liệu `D30-L` hoặc `D31-L` từ Long | Không có bản dựng trỏ Render để đối chiếu phiếu `PM-261213-000004` (K-137) | **BLOCKED** |

---

## 6. Lỗi và các mục OPEN

- Không phát hiện lỗi mới nào trong phạm vi backend/API/DB ở luồng E2E-1 (6.0–6.3 đạt 100%, không cần phát sinh ticket mới cho Vương/Lợi và không cần sửa mã runtime).
- Các mục OPEN kế thừa giữ nguyên theo `C0-decision-register.md` (như `K-114` email thật, `K-136` nhóm thiếu quy định dùng Phương án A cho UAT theo `K-143`, `F-2` đồng bộ `openapi.yaml` phía FE theo `K-145`).

---

## 7. Chưa kiểm chứng / BLOCKED

- **D30-L, D30-T:** chưa có tài liệu bàn giao trong repo (đã có `D30-K`, `D30-N` và `D30-V`).
- **Xác nhận Web RC30 (6.5):** đã quan sát được dữ liệu phiếu trên `https://quan-ly-muon-tra-web.vercel.app`, nhưng thiếu deployment ID/commit của Vercel để đối chiếu với RC30 (chờ xác nhận/bàn giao từ Thịnh).
- **Quan sát client Android (6.5):** `BLOCKED` như bảng mục 5.
- **Chi tiết thiết bị & ảnh trên giao diện Web:** tab `Đã trả` ở `/nv/nhan-tra` chỉ hiển thị dòng tổng hợp của phiếu `PM-261213-000004`; cả 4 ảnh thực tế đã được kiểm chứng từng `maAnh` ở bước B12 (`200 image/jpeg`, 692B và 693B).
- **Nhận email thật (D32):** `BLOCKED` do `Email__Provider=Log` (K-114/K-146/K-147).
- **E5 (URL ký trên Android với Storage thật):** `BLOCKED` (thuộc Long; D31-K chỉ chứng minh Storage thật qua `curl` ở B12).
- **Các job J1–J6/J9 trên Render:** chưa kiểm chứng trong phạm vi D31-K (chỉ xác nhận J7 xử lý dòng `EMAIL` outbox).

---

## 8. Kết luận D31-K (theo K-153)

- **Phần cốt lõi backend / API / DB của UAT luồng 1 (6.0–6.3, gồm đủ 4/4 URL ký ảnh ở B12):** **PASS** (100% các bước B0–B12 và 5 nhóm truy vấn DB 6.3.1–6.3.5 khớp).
- **Phần quan sát client RC30 (6.5) và các hạng mục ngoài backend:** **CHƯA ĐỦ ĐIỀU KIỆN CHỐT PASS** — Web trên Vercel đã hiển thị đúng dữ liệu nhưng **CHƯA XÁC MINH RC30** (thiếu deployment ID/commit của Web để đối chiếu RC30); Android **BLOCKED** (chưa có APK RC30 từ Long, `K-137`); nhận email thật ở D32 **BLOCKED** (`Email__Provider=Log`, `K-146`); E5 trên Android **BLOCKED**. Không có lỗi backend cần sửa lại.

