# D33-N — Bàn giao UAT luồng 3: trả trễ, hư, thiếu, mất, biên bản và báo cáo vi phạm

Người lập: Trần Lê Đức Lợi · Ngày: 15/12/2026 · Giờ thực tế: 10:32–11:24 (UTC+7) · Nhánh: `feature/uat-return-violation-report`

## 1. Phạm vi và môi trường
- **Môi trường:** UAT HTTP trên Render Live (`https://quan-ly-muon-tra-api.onrender.com`) + SQL chỉ đọc trên Supabase #2.
- **Bản đang chạy trên Render Live:** Deploy ID `dep-dcfn3mq9lscs739gqoj0` (theo D32-N, commit `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca`, 0 thay đổi mã nguồn C# so với RC30 `87a83679271340472ee0b45abd233b61f53608dc`).
- **Phần 7 (Sửa JOIN / cấu hình):** Không tái hiện lỗi JOIN hay cấu hình nào → **không sửa mã nguồn** (không có Commit 1).
- **Ngoài phạm vi:** giao ba nguồn (D31), hàng chờ / cấp lượt (D32), cứng hóa mở khóa (phần của Khôi), client web / Android, đổi nghiệp vụ / schema / API contract.

## 2. Cửa sổ đổi tạm tham số hệ thống (C1)
- **Đã báo nhóm** trước khi chạy Phần 3 và được Khôi xác nhận.
- **Giờ bắt đầu:** `2026-12-15 10:57:39` (UTC+7) — đặt tạm `gioDongCua = 11:03:00` để 4 phiếu có cùng hạn trả `H = 11:03:00`.
- **Giờ kết thúc:** `2026-12-15 10:58:03` (UTC+7) — khôi phục về giá trị gốc `gioDongCua = 17:00:00` (`HTTP 200`) và gọi `GET /api/v1/quan-tri/cau-hinh/tham-so` xác nhận lại `17:00:00` (`DAT`).
- **Tham số gốc giữ nguyên:** `gioMoCua = 07:00:00`, `gioDongCua = 17:00:00`, `anHanPhut = 15`, `thoiGianGiuChoPhut = 30`, `nguongViPham = 3`, `soNgayKhoa = 3`, `soGioGiaHanToiDa = 2`, `soLanDangNhapSaiToiDa = 5`.
- **Khung phạt 12,5% sử dụng:** `019c0000-0000-7000-8000-000000000401`.

## 3. Dữ liệu thử nghiệm D33N (để lại trên Supabase #2, không dọn)
- **Sinh viên (`DAI_HOC`):** `D33N0001`, `D33N0002`, `D33N0003`, `D33N0004` (Khôi tạo từ mẫu `D33K0001` trên Supabase #2, `K-136` đạt `co_quy_dinh_chung = t`).
- **Phòng thiết bị:** `D33N-PHONG` (`01a277ce-4f5b-717a-a1ed-b337fdca4bd3`).
- **Loại thiết bị:**
  - `D33N-LOAI-A` (`01a277ce-5281-76c2-8d24-6aae757697e2`): phí trễ `50.000` VNĐ/ngày.
  - `D33N-LOAI-B` (`01a277ce-56b3-76a0-8bbd-9257dbaccf27`): phí trễ lúc giao `30.000` VNĐ/ngày (đổi lên `70.000` ở Phần 5 để kiểm chứng không hồi tố).
- **Thiết bị (8 thiết bị):** `D33N-A1..A4` (giá trị lúc giao `8.000.000`; riêng `D33N-A4` đổi lên `9.000.000` ở Phần 5), `D33N-B1, B2, B4` (`6.000.000`), `D33N-B3` (`100`).
- **Nhân viên quầy:** `d33n-nv` (đã gán quyền phòng `D33N-PHONG`).
- **Phiếu mượn & biên bản:**
  - `P0` (`PM-261215-000031`, `D33N0001`): trả trong ân hạn, không lập biên bản.
  - `P1` (`PM-261215-000032`, `D33N0002`) → `B1` (`BB-261215-000011`, `80.000` VNĐ → nộp → hủy `DA_HUY`).
  - `P2` (`PM-261215-000033`, `D33N0003`) → `B2` (`BB-261215-000012`, `1.050.113` VNĐ → hủy `DA_HUY` từ `CHUA_NOP`).
  - `P3` (`PM-261215-000034`, `D33N0004`) → `B3` (`BB-261215-000013`, `8.030.000` VNĐ → điều chỉnh `5.030.000` → nộp `DA_NOP`).

## 4. Kết quả chạy UAT HTTP (Phần 1–6)

### 4.1. Chuẩn bị, dựng dữ liệu và giao phiếu (B1–B3)
- **B1 (`b1-chuan-bi.ps1`):** `DAT=4, KHONG DAT=0` (`B1.health`, `B1.tham-so`, `B1.khung-phat`, `B1.khung-phat-12,5`).
- **B2 (`b2-dung-du-lieu.ps1`):** `DAT=25, KHONG DAT=0` (tạo phòng, 2 loại, 8 thiết bị, NV, đăng nhập & đồng bộ `/api/v1/sv/toi`, quét thẻ 4 SV đều `hopLe=True`, `BINH_THUONG`, `toiDa=2`).
- **B3 (`b3-giao-phieu.ps1`):** `DAT=8, KHONG DAT=0` (4 phiếu `HTTP 201 hen=11:03:00`, khôi phục và xác nhận `gioDongCua=17:00:00`).

### 4.2. Trả thiết bị, đề xuất, lập biên bản và vòng đời (B4a, B4b, B5)

| Ca | Kết quả | Mong đợi | Thực tế |
|---|---|---|---|
| `B4a.ghi-ket-qua-P0` | DAT | HTTP 200, DA_TRA | `HTTP 200 trangThai=DA_TRA` |
| `B4a.de-xuat-rong-P0` | DAT | HTTP 200, 0 khoan, tong 0 | `HTTP 200 khoan=0 tong=0` |
| `B4a.sv1-binh-thuong-het-no` | DAT | BINH_THUONG, dang muon 0 | `quyen=BINH_THUONG dangMuon=0` |
| `B4b.ghi-ket-qua-P1` | DAT | HTTP 200, DA_TRA | `HTTP 200 trangThai=DA_TRA` |
| `B4b.de-xuat-P1` | DAT | tong=80000 (`A2|TRA_TRE|1|50000`, `B2|TRA_TRE|1|30000`) | Khớp 100% |
| `B4b.lap-bien-ban-P1` | DAT | CHUA_NOP, tong=80000, khoan khop de xuat | `BB-261215-000011 CHUA_NOP tong=80000` |
| `B4b.sv-thay-bien-ban-chua-nop-P1` | DAT | 1 bien ban chua nop, tong=80000 | `HTTP 200 so=1` |
| `B4b.ghi-ket-qua-P2` | DAT | HTTP 200, DA_TRA | `HTTP 200 trangThai=DA_TRA` |
| `B4b.de-xuat-P2` | DAT | tong=1050113 (`A3|HU_HONG||1000000;A3|TRA_TRE|1|50000;B3|HU_HONG||13;B3|TRA_TRE|1|100`) | Khớp 100% |
| `B4b.lap-bien-ban-P2` | DAT | CHUA_NOP, tong=1050113, khoan khop de xuat | `BB-261215-000012 CHUA_NOP tong=1050113` |
| `B4b.sv-thay-bien-ban-chua-nop-P2` | DAT | 1 bien ban chua nop, tong=1050113 | `HTTP 200 so=1` |
| `B4b.ghi-ket-qua-P3` | DAT | HTTP 200, DA_TRA | `HTTP 200 trangThai=DA_TRA` |
| `B4b.de-xuat-P3` | DAT | tong=8030000 (`A4|MAT||8000000;B4|TRA_TRE|1|30000`) | Khớp 100% |
| `B4b.lap-bien-ban-P3` | DAT | CHUA_NOP, tong=8030000, khoan khop de xuat | `BB-261215-000013 CHUA_NOP tong=8030000` |
| `B4b.sv-thay-bien-ban-chua-nop-P3` | DAT | 1 bien ban chua nop, tong=8030000 | `HTTP 200 so=1` |
| `B5.nop-B1` | DAT | HTTP 200, DA_NOP, co thoiDiemNop | `HTTP 200 DA_NOP` |
| `B5.huy-B1-tu-DA_NOP` | DAT | HTTP 200, DA_HUY | `HTTP 200 DA_HUY` |
| `B5.huy-B2-tu-CHUA_NOP` | DAT | HTTP 200, DA_HUY | `HTTP 200 DA_HUY` |
| `B5.dieu-chinh-B2-da-huy-bi-chan` | DAT | HTTP 409 | `HTTP 409` |
| `B5.B3-truoc-khi-doi-gia-tri` | DAT | tong=8030000 | `tong=8030000` |
| `B5.doi-gia-tri-A4` | DAT | HTTP 200 | `HTTP 200` |
| `B5.doi-phi-loai-B` | DAT | HTTP 200 | `HTTP 200` |
| `B5.B3-khong-hoi-to-sau-khi-doi` | DAT | tong=8030000, khoan khong doi | `tong=8030000 khoan=D33N-A4|MAT||8000000;D33N-B4|TRA_TRE|1|30000` |
| `B5.dieu-chinh-B3` | DAT | HTTP 200, CHUA_NOP, tong=5030000 | `HTTP 200 tong=5030000` |
| `B5.nop-B3` | DAT | HTTP 200, DA_NOP, tong=5030000 | `HTTP 200 DA_NOP` |

### 4.3. Báo cáo mốc R1 và R2 (B6)

| Ca | R1 | R2 | Ghi chú |
|---|---|---|---|
| `*.vi-pham-http` | DAT (`HTTP 200`) | DAT (`HTTP 200`) | — |
| `*.vi-pham-so-dong-D33N` | DAT (`3`) | DAT (`3`) | `D33N0002..0004` |
| `*.vi-pham-D33N0001` | DAT (`0`) | DAT (`0`) | Trả trong ân hạn |
| `*.vi-pham-D33N0002` | DAT (`1/0/0/0/1`) | DAT (`1/0/0/0/1`) | Vẫn đếm sau khi hủy `B1` (Đ4) |
| `*.vi-pham-D33N0003` | DAT (`1/1/0/0/2`) | DAT (`1/1/0/0/2`) | **4 khoản thiết bị nhưng chỉ 2 vi phạm**; vẫn đếm sau khi hủy `B2` (Đ4) |
| `*.vi-pham-D33N0004` | DAT (`1/0/1/0/2`) | DAT (`1/0/1/0/2`) | — |
| `*.vi-pham-ngoai-ky` | DAT (`HTTP 200, so dong D33N=0`) | DAT (`HTTP 200, so dong D33N=0`) | Lọc theo `thoi_diem_ghi_nhan` giờ VN |
| `*.hu-hong-mat-http` | DAT (`HTTP 200`) | DAT (`HTTP 200`) | — |
| `*.hu-hong-mat-khong-nhan-dong` | DAT (`dong=3, thiet bi=3`) | DAT (`dong=3, thiet bi=3`) | Không nhân dòng |
| `*.hu-hong-mat-D33N-A3` | DAT (`BB-261215-000012`) | DAT (`[]`) | R2 bỏ gắn mã biên bản vì `B2` đã `DA_HUY` |
| `*.hu-hong-mat-D33N-B3` | DAT (`BB-261215-000012`) | DAT (`[]`) | `THIEU_PHU_KIEN` gắn đúng biên bản `HU_HONG` ở R1 |
| `*.hu-hong-mat-D33N-A4` | DAT (`BB-261215-000013`) | DAT (`BB-261215-000013`) | — |
| `R2.csv-so-dong` & `R2.csv-D33N0002..0004` | — | DAT (`8` dòng, khớp JSON) | — |
| `R2.xlsx-so-dong` | — | Script báo `so hang=0` (lệch regex) | Kiểm tra trực tiếp `xl/worksheets/sheet1.xml` trong `vi-pham-r2.xlsx`: `<x:dimension ref="A1:H9" />`, có đúng **9** thẻ `<x:row>` (1 tiêu đề + 8 dữ liệu, khớp JSON). Script dùng regex `<row\b` không bắt tiền tố `x:`. |

## 5. Kết quả SQL đối chiếu chứng từ (R2 — chỉ đọc trên Supabase #2)

| Truy vấn | Kết quả thực tế | Đối chiếu kỳ vọng |
|---|---|---|
| **Q1** (cặp `(biên bản, loại)`) | `D33N0002`: `1/0/0/1`; `D33N0003`: `1/1/0/2`; `D33N0004`: `1/0/1/2` | Khớp 100% báo cáo HTTP R1/R2 |
| **Q2** (`vi_pham` + trạng thái biên bản) | 5 dòng: `D33N0002` (`TRA_TRE`, `DA_HUY`), `D33N0003` (`HU_HONG`, `TRA_TRE`, `DA_HUY`), `D33N0004` (`MAT`, `TRA_TRE`, `DA_NOP`), giờ ghi nhận `2026-12-15 11:23:*` | Khớp |
| **Q3** (số dòng `vi_pham` vs cặp vs khoản) | `so_dong_vi_pham = 5 \| so_cap_bien_ban_loai = 5 \| so_khoan_thiet_bi = 8` | Đạt (không đếm thiết bị thay số vi phạm) |
| **Q4** (tổng tiền & cờ hủy) | `BB-261215-000011` (`DA_HUY`, `80000 = 80000`, `2` khoản, `t`); `BB-261215-000012` (`DA_HUY`, `1050113 = 1050113`, `4` khoản, `t`); `BB-261215-000013` (`DA_NOP`, `5030000 = 5030000`, `2` khoản, `t`) | Khớp 100% |
| **Q5** (giá trị mốc lập vs hiện hành) | `D33N-A3` (`1000000`, mốc `8000000` / hiện hành `8000000`); `D33N-B3` (`13`, `100` / `100`); `D33N-A4` (`5000000` sau điều chỉnh, mốc `8000000` / hiện hành `9000000`) | Khớp |
| **Q6** (phí lưu lúc giao vs hiện hành) | `D33N-A1..A4`: `50000` / `50000`; `D33N-B1..B4`: `30000` / `70000` | Khớp |
| **Q7** (nhật ký theo `doi_tuong = 'BIEN_BAN_VI_PHAM'`) | `0 rows` với điều kiện `doi_tuong_id IN (ma_bien_ban)` | Ghi nhận lệch theo lưu ý plan (không chặn) |
| **Q8** (trạng thái quyền mượn D33N) | `D33N0001..D33N0004`: `BINH_THUONG` | Chỉ ghi nhận cho Khôi, không là tiêu chí D33-N |

## 6. Kết quả hồi quy cô lập (Phần 8) và phản hồi của Khôi
Chạy tại `backend/`:
- `dotnet build QuanLyMuonTra.sln -c Release`: `Build succeeded. 0 Warning(s), 0 Error(s)`.
- `dotnet format --verify-no-changes --no-restore`: `exit 0`.
- `dotnet test tests\QuanLyMuonTra.UnitTests -c Release --no-build`: `Passed! - Failed: 0, Passed: 638, Skipped: 0, Total: 638, Duration: 2 s`.
- `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~UC08_UC09_TraTre3Ngay_CaChuan240000"`: `Passed! - Failed: 0, Passed: 1, Skipped: 0, Total: 1, Duration: 13 s` *(kiểm chứng cô lập ca chuẩn 240.000 VNĐ bằng đồng hồ giả)*.
- `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~BaoCaoViPhamSinhVienCsdlTests|FullyQualifiedName~BaoCaoHuHongMatCsdlTests|FullyQualifiedName~BaoCaoDoiChieuDuLieuThatTests"`: `Passed! - Failed: 0, Passed: 16, Skipped: 0, Total: 16, Duration: 1 m 28 s`.

**Phản hồi nguyên văn từ Khôi (ca chuẩn 240.000 VNĐ phía nhận trả → nộp phạt → mở khóa):**
> Lệnh: `dotnet test backend/tests/QuanLyMuonTra.IntegrationTests/QuanLyMuonTra.IntegrationTests.csproj -c Release --no-build --filter "FullyQualifiedName~TraThietBiLapBienBanThatTests|FullyQualifiedName~QuanLyMuonTra.IntegrationTests.ViPham" -- xUnit.ParallelizeTestCollections=false`
> Kết quả: ĐẠT (PASSED) (129/129 Passed, 0 Failed, 0 Skipped trên PostgreSQL thật Supabase #1).
> Chi tiết ca chuẩn:
> Nhận trả: `DA_TRA`, đề xuất biên bản T5 (`3 ngày × 50.000 = 150.000`) + T6 (`3 ngày × 30.000 = 90.000`) = `240.000` VNĐ.
> Lập biên bản: `CHUA_NOP`, `TongTien = 240.000` VNĐ, 1 vi phạm (`TRA_TRE`), SV chuyển `TAM_KHOA`. Xác nhận nhận đủ trước khi nộp: `DaMoKhoa = false` (`TAM_KHOA`).
> Ghi nhận đã nộp: `DA_NOP`, `TongTien = 240.000` VNĐ, SV tự động mở khóa về `BINH_THUONG`.

## 7. Quan sát phụ (không tính vào tiêu chí D33-N)
- **J2 (`DanhDauQuaHan`):** Trước khi trả `P1, P2, P3` lúc `11:20`, cả 3 phiếu đều đã chuyển sang `QUA_HAN`.

## 8. Điểm mở (OPEN)
1. **C3 / Đ4 — Biên bản `DA_HUY` có tính vào số vi phạm của sinh viên không?** Hiện trạng hệ thống vẫn đếm (`B1`, `B2` đều `DA_HUY` ở R2 nhưng số vi phạm giữ nguyên như R1), trong khi `ĐX-PQ-09` ghi *tác động lên số vi phạm chưa được quy định thêm*. Đưa vào OPEN để nhóm quyết định nếu muốn đổi ở task riêng sau UAT.
2. **Ca trễ nhiều ngày (`240.000` VNĐ):** Không dựng được trên đồng hồ thật trong một ngày; chỉ có bằng chứng cô lập bằng đồng hồ giả (và phía mở khóa của Khôi đạt `129/129` trên Supabase #1).
3. **Nhật ký hệ thống `Q7`:** Truy vấn theo `doi_tuong = 'BIEN_BAN_VI_PHAM'` và `doi_tuong_id IN (ma_bien_ban)` trả `0` dòng (cần rà lại khóa `doi_tuong_id` nếu cần truy vết theo mã biên bản ở kỳ sau).
4. **BR-60 (bồi thường mất theo giá trị tại thời điểm mất):** D33-N chỉ thử đổi giá trị thiết bị *sau khi lập biên bản* (`B3`, BR-62). Trên cùng bản Render, ca `P8` đổi giá sau khi ghi nhận mất và trước khi lập biên bản khiến sinh viên bị tính `8.000.000` thay vì `7.000.000` VNĐ → **BR-60 vẫn FAIL**, cần xử lý ở task sửa lỗi riêng.

## 9. Trạng thái từng mục
- Luồng trả trong ân hạn (`P0`), trả trễ / hư / thiếu phụ kiện / mất trong kịch bản giá không đổi trước khi lập (`P1..P3`), đề xuất & lập biên bản, nộp / hủy / điều chỉnh, không hồi tố giá trị & phí **sau khi lập biên bản** (`B3`, BR-62), báo cáo `vi-pham-sinh-vien` & `hu-hong-mat` (JSON/CSV/XLSX) và SQL đối chiếu Q1–Q6: **Đã kiểm chứng trên Render** *(giới hạn đúng phạm vi các ca đã chạy trong D33-N)*.
- **BR-60 (đổi giá trị thiết bị sau khi ghi nhận mất và trước khi lập biên bản):** **FAIL** *(chưa kiểm chứng trong D33-N; theo bằng chứng ca `P8` trên cùng bản Render, hệ thống vẫn lấy giá trị mới `8.000.000` thay vì `7.000.000` VNĐ tại thời điểm mất)*.
- Ca chuẩn trễ 3 ngày `240.000` VNĐ và hồi quy module `BaoCao`: **Kiểm chứng cô lập**.
- Luồng mở khóa theo sự kiện phía Khôi trên Render Live bằng ca 3 ngày: **Chưa kiểm chứng** *(đã có kết quả kiểm thử tích hợp của Khôi trên Supabase #1)*.
- Client Web / Android RC30: **BLOCKED** *(ngoài phạm vi D33-N)*.
