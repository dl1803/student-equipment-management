# D35-V — Bàn giao kiểm lại bắt buộc và chốt cổng nghiệm thu

Người lập: Nguyễn Đại Vương · Ngày: 17/12/2026 · Giờ thực tế: 10:20–11:43 · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Đã làm: kiểm tra candidate và môi trường an toàn (Gate 0), build/format Release, chạy lại toàn bộ UnitTests (toàn bộ, nhóm phí, `VnTime`), ma trận NFR-06, ca đồng hồ/job và phí tích hợp, kiểm chủ sở hữu/403 (Phần 5.1), toàn bộ `MuonTra` (Phần 5.3 do candidate runtime đã thay đổi so với RC30), đối chiếu SQL chỉ đọc trên Supabase #2 (Q1–Q10), xác nhận mã nguồn BR-36 và BR-60, tổng hợp danh sách lỗi chặn và quyết định OPEN.
- Không đổi: mã production (`backend/src`), `openapi.yaml`, `schema.sql`, migration, `Program.cs`, `render.yaml`, `frontend/`.
- Không nhận sở hữu: `ViPham` (kể cả `TinhPhi`), `DanhMuc`, `QuyDinh`, `BaoTri`, `BaoCao`, `SinhVien`.
- Nhánh: `feature/mandatory-recheck-and-acceptance-gate` (tách từ `1515659aedee2bc97b48f46d246d3307f7611394`).

## 2. Candidate và môi trường

| Hạng mục | Giá trị thực tế |
|---|---|
| Commit đã kiểm | `1515659aedee2bc97b48f46d246d3307f7611394` (`origin/develop`) |
| Quan hệ với `SHA_RC30` (`87a8367`) | `git diff --stat 87a83679271340472ee0b45abd233b61f53608dc HEAD -- backend/src` **không trống** (`DangKyChoHandler.cs`, `MaLoi.cs`, `MaLoiNghiepVu.cs`) → không đánh dấu là RC30; đã chạy thêm Phần 5.3 |
| Hash `schema.sql` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| .NET SDK / `psql` | `9.0.321` / `psql (PostgreSQL) 17.12` |
| Build & Format | `dotnet format --verify-no-changes --no-restore` exit `0`; `dotnet build -c Release --no-restore` `0 Warning(s), 0 Error(s)` |
| DB test | Supabase #1 (bước 0.4 in `OK: ConnectionStrings:Test co cau hinh va khong tro vao Supabase #2`) |
| DB UAT chỉ đọc | Supabase #2 (`BEGIN READ ONLY ... ROLLBACK`, `chi_doc = on` lúc `2026-12-17 10:41:15` giờ VN) |
| API Render | Không gọi trong D35-V |

## 3. Kết quả chạy lại

| Nhóm | Lệnh (rút gọn) | Passed / Failed / Skipped / Total | Mức kiểm chứng | Kết luận |
|---|---|---:|---|---|
| Unit toàn bộ | `QuanLyMuonTra.UnitTests` | `638 / 0 / 0 / 638` | Hàm thuần | ĐẠT (khớp mốc 638/0/0) |
| Unit phí | `TinhPhi\|BoTinhHanTra\|QuyTacNhanTra` | `83 / 0 / 0 / 83` | Hàm thuần | ĐẠT (khớp mốc 83/0/0; chỉ kiểm hàm thuần với giá đầu vào cho trước) |
| Unit `VnTime` | `FullyQualifiedName~VnTime` | `3 / 0 / 0 / 3` | Hàm thuần | ĐẠT (ghi nhận số thực tế) |
| NFR-06 (20 ca) | `D21V*\|D22V*\|HetHanGiuChoDongThoi*\|HetHanGiuChoDoiChieuViPham*` | `20 / 0 / 0 / 20` | PostgreSQL thật + barrier | ĐẠT (`chongLan=False`: `0`) |
| Đồng hồ/job | `DanhDauQuaHan*\|NhacHanTra*\|HetHanGiuCho*\|HetHieuLuc*\|D24V*\|D32V*\|KhoaQuyenMuon*` | `49 / 0 / 0 / 49` | Đồng hồ giả + PostgreSQL thật (không gồm Render/dịch vụ ngủ/hai instance/email thật) | ĐẠT |
| Phí tích hợp | `PhieuQuaHan30Ngay*\|TraTungPhan*\|D23VLichSuPhi*\|PortGhiNhanMat*\|TraThietBiLapBienBanThat*` | `25 / 0 / 0 / 25` | Đồng hồ giả + PostgreSQL thật | ĐẠT phần test chạy (không thay thế BR-60) |
| Chủ sở hữu (5.1) | 13 lớp HTTP/handler 403 | `78 / 0 / 0 / 78` | PostgreSQL thật / HTTP host test | ĐẠT phần đã có ca; phần OPEN-5 chưa có ca 403 riêng ghi là **CHƯA XÁC MINH** |
| Toàn bộ `MuonTra` (5.3) | `QuanLyMuonTra.IntegrationTests.MuonTra` | `369 / 1 / 0 / 370` | PostgreSQL thật / HTTP host test | KHÔNG ĐẠT (1 ca `FAILED`: `D27VHopDongJsonHttpTests.MuonTra_27ThaoTac_JsonVaMaPhanHoiKhopOpenApi`) |
| Chạy lại `D27VHopDongJsonHttpTests` (lần 2) | `FullyQualifiedName~D27VHopDongJsonHttpTests` | `1 / 1 / 0 / 2` | PostgreSQL thật / HTTP host test | KHÔNG ĐẠT (vẫn vướng bản ghi dư `YC-261217-000577`) |
| Chạy lại `D27VHopDongJsonHttpTests` (lần 3) | Sau khi xóa bản ghi dư `YC-261217-000577` trên DB test | `1 / 1 / 0 / 2` | PostgreSQL thật / HTTP host test | KHÔNG ĐẠT (`409 TRANG_THAI_KHONG_HOP_LE` trên `YC-261217-000610`) |
| Chạy lại `D27VHopDongJsonHttpTests` (lần 4) | `FullyQualifiedName~D27VHopDongJsonHttpTests` | `1 / 1 / 0 / 2` | PostgreSQL thật / HTTP host test | KHÔNG ĐẠT (27 thao tác qua, nhưng cleanup lỗi `23503` `fk_vp_yeu_cau` trên `vi_pham`) |

## 4. Đối chiếu SQL (Supabase #2, chỉ đọc)
Chạy lúc `2026-12-17 10:41:15` (giờ VN), `transaction_read_only = on` (`TestResults\D35V\ket-qua-sql.txt`).

| Truy vấn | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|
| Q1. Khả dụng thô âm | `0` dòng | `0` dòng | ĐẠT |
| Q2. Thiết bị lệch trạng thái ↔ chi tiết chưa trả | Đúng 2 dòng seed `TEST-LAP-003`, `TEST-MC-102` | `2` dòng (`TEST-MC-102`, `TEST-LAP-003`, `DANG_DUOC_MUON`, `chi_tiet_chua_tra = 0`) | ĐẠT (khớp baseline seed) |
| Q3. SV đang cầm vượt giới hạn nhóm | `0` dòng | `0` dòng | ĐẠT |
| Q4. Phiếu mượn sai chủ sở hữu so với nguồn | `0` dòng | `0` dòng | ĐẠT |
| Q5. Phiếu `DA_TRA` ↔ chi tiết chưa trả | `0` dòng | `0` dòng | ĐẠT |
| Q6. Đăng ký `HET_HAN` thiếu vi phạm `KHONG_DEN_NHAN` | `0` dòng | `0` dòng | ĐẠT |
| Q7. Phiếu yêu cầu `HET_HAN` thiếu vi phạm `KHONG_DEN_NHAN` | `0` dòng | `0` dòng | ĐẠT |
| Q8. Giữ chỗ quá hạn > 5 phút chưa xử lý | `0` dòng | `0` dòng | ĐẠT (quan sát NFR-08) |
| Q9. Tổng biên bản ≠ tổng khoản | `0` dòng | `0` dòng | ĐẠT |
| Q10. Khoản `MAT` | Liệt kê đối chiếu BR-60 | 3 dòng: `BB-261215-000003` (`D33K-TB-13`, `so_tien=10000000`); `BB-261215-000010` (`D33V-TB-2`, `so_tien=8000000`, lịch sử giá `6000000 @ 09:34:24 \| 7000000 @ 09:35:43 \| 8000000 @ 10:00:32 \| 9000000 @ 10:00:54`, `thoi_diem_ghi_ket_qua_vn = 2026-12-15 10:00:28`); `BB-261215-000013` (`D33N-A4`, `so_tien=5000000`) | Tái hiện BR-60 trên dữ liệu thật (`BB-261215-000010`) |

## 5. Trạng thái cổng nghiệm thu D35-V

| Tiêu chí | Bằng chứng | Trạng thái |
|---|---|---|
| Âm tồn kho | NFR-06 (`20/0/0`) + Q1 (`0` dòng) | **ĐẠT** |
| Giao trùng | NFR-06 (`20/0/0`) + Q2 (đúng 2 dòng seed) + ràng buộc `ux_ctpm_thiet_bi_dang_muon` | **ĐẠT** |
| Sai chủ sở hữu | Phần 5.1 (`78/0/0`) + Q4 (`0` dòng) + D33-V live (`7/7` ca Q1–Q6) | **ĐẠT cho phần đã có ca**; các thao tác thuộc OPEN-5 chưa có ca 403 riêng là **CHƯA XÁC MINH** |
| Sai tiền | Phần 2 (`83/0/0`), Phần 4.2 (`25/0/0`), Q9 (`0` dòng), Q10 (`BB-261215-000010`), xác nhận mã nguồn `DeXuatBienBanHandler.cs` & `LapBienBanHandler.cs` dùng `GiaTriHienHanh` | **KHÔNG THÔNG QUA** (BR-60 còn mở trong `ViPham` của Khôi; test phí xanh chỉ kiểm hàm thuần/giá đầu vào nên không thay thế được) |

**Kết luận phần `MuonTra`:** **KHÔNG THÔNG QUA** — cổng "sai tiền" chưa đạt vì BR-60 còn mở; ngoài ra BR-36 còn mở trong `MuonTra` (chờ QĐ-35V-1) và `D27VHopDongJsonHttpTests.MuonTra_27ThaoTac_JsonVaMaPhanHoiKhopOpenApi` đỏ trên candidate `1515659`.

## 6. Lỗi và sửa
- Xác nhận từ mã nguồn (chỉ đọc):
  - **BR-36** còn mở: `RoiDangKyChoHandler.cs` và `ChuyenLuotDanhSachChoHandler.cs` không kiểm `HanGiuCho`/`UtcNow`/`IClock`.
  - **BR-60** còn mở: `DeXuatBienBanHandler.cs` (dòng 59, 76, 87) và `LapBienBanHandler.cs` (dòng 303, 328, 355) vẫn dùng `thietBi.GiaTriHienHanh`.
- Phát hiện mới khi chạy Phần 5.3 trên candidate `1515659`:
  - `D27VHopDongJsonHttpTests.MuonTra_27ThaoTac_JsonVaMaPhanHoiKhopOpenApi` thất bại ở lần chạy toàn bộ `MuonTra` (`thoiGianGui` dính bản ghi dư `YC-261217-000577` trên DB test Supabase #1) và ở 3 lần chạy lại riêng lớp: lần 2 vẫn dính `YC-261217-000577`; sau khi xóa `YC-261217-000577` trên DB test, lần 3 lỗi `409 TRANG_THAI_KHONG_HOP_LE` trên `YC-261217-000610` và lần 4 lỗi cleanup `23503` `fk_vp_yeu_cau` trên bảng `vi_pham` (nghi vấn job nền hết hạn giữ chỗ chạy xen và cleanup của `MoiTruongHttpD20V` chưa xóa `vi_pham`). Chưa sửa mã nguồn/test trong D35-V.

## 7. Lỗi chặn còn mở, thứ tự sửa, đầu việc D36–38

| Ưu tiên | Mã | Lỗi / việc | Chủ | Ngày đề xuất | Tiêu chí retest |
|---:|---|---|---|---|---|
| 1 | BR-60 (P1) | Bồi thường mất tính theo giá lúc lập thay vì lúc mất (**sai tiền**) | Khôi (`ViPham`) | Sớm nhất trong D36–38; chặn cổng "sai tiền" | Ca P8: đổi giá `7M→8M` sau khi ghi `MAT` → biên bản = `7.000.000`; Q10 đối chiếu |
| 2 | BR-36 (#194) | Rời/chuyển lượt sau hạn giữ chỗ làm mất vi phạm `KHONG_DEN_NHAN` | Vương (`MuonTra`) | D36-V, sau khi chốt QĐ-35V-1 | Ca mới tái hiện trên PostgreSQL thật: đăng ký quá `han_giu_cho` rồi gọi `roi`/`chuyen-luot` trước J4 → hành vi theo quyết định; kiểm tra tổng cộng đúng 1 vi phạm `KHONG_DEN_NHAN` bất kể thành phần ghi (handler hoặc J4); Q6 = 0; chạy lại E2E-2 trên candidate mới `RC36` |
| 3 | `D27VHopDongJsonHttpTests` | Chập chờn/cleanup `fk_vp_yeu_cau` và `409` khi job nền chạy xen trên `MoiTruongHttpD20V` | Vương | D36-V | Chạy lại `D27VHopDongJsonHttpTests` và `MuonTra` ổn định `Failed: 0` |
| 4 | K-142 / G3 | Thiếu `GET /quay/bao-tri/dang-mo` (UC-11 chưa trọn) | Lợi, Thịnh, Khôi | D36 (đã chốt K-142) | Tải lại tìm được hồ sơ mở; manifest 89 thao tác |
| 5 | NFR-03 | p95 > 1500 ms (FAIL, hạ tầng) | Nhóm | Theo quyết định nhóm | Đo lại sau thay đổi — không ghi đạt khi chưa đo |
| 6 | K-136 / K-143 | 5 vị trí `{hoSo.MaNhom}` ném `InvalidOperationException` | Khôi | D38-K | Ghi quy trình vận hành và chạy truy vấn chỉ đọc trước mỗi đợt UAT để xác nhận `K-136 = 0` (không sửa mã theo K-143) |
| 7 | NFR-08 / email | Dịch vụ ngủ, hai instance, email thật chưa kiểm | Nhóm / Khôi | Theo môi trường | Có bằng chứng thật hoặc ghi giới hạn hạ tầng |

**Đầu việc dùng ngày dự phòng D36-V:** (1) sửa BR-36 theo QĐ-35V-1 + ca hồi quy; (2) xử lý ổn định `D27VHopDongJsonHttpTests` / `MoiTruongHttpD20V`; (3) nếu hết lỗi chặn: diễn tập nâng cấp migration, hoàn tác trên dữ liệu kiểm thử, rà kế hoạch truy vấn (không phát triển chức năng mới).

## 8. Quyết định cần chốt (OPEN)

| Mã đề xuất | Nội dung | Phương án | Trạng thái | Người quyết |
|---|---|---|---|---|
| **QĐ-35V-1** | Xử lý `POST /sv/dang-ky-cho/{ma}/roi` và `POST /quay/danh-sach-cho/{ma}/chuyen-luot` khi `han_giu_cho <= now` (BR-36) | **A.** Trả `409 TRANG_THAI_KHONG_HOP_LE`, giữ `DA_THONG_BAO`, để J4 ghi vi phạm. **B.** Trả `409 GIU_CHO_HET_HAN` (cần sửa `openapi.yaml`). **C.** Handler tự chuyển `HET_HAN` và ghi vi phạm cùng giao dịch. | **OPEN** | Nhóm (Vương đề xuất, Khôi duyệt) |
| **QĐ-35V-2** | D18-Q1: mã dùng `han_giu_cho <= now`; KT 9.2/CV 12.2 viết `<` | Chốt giữ chỗ hiệu lực khi `han > now` và sửa chữ trong KT/CV | **OPEN** | Nhóm |
| **QĐ-35V-3** | Mã lỗi lượt thua ca cùng thiết bị: tài liệu `THIET_BI_DA_DUOC_GIAO`, mã `THIET_BI_KHONG_SAN_SANG` | Chờ nhóm xác nhận | **OPEN** | Nhóm |

## 9. Chưa kiểm chứng / BLOCKED / OPEN
- Render dịch vụ ngủ / hai instance (NFR-08): **CHƯA KIỂM CHỨNG** trong D35-V.
- Email thật: **BLOCKED** (`Email__Provider=Log`, K-146).
- Android/Web trên candidate hiện tại: **BLOCKED** (`D30-L`, `D30-T`).
- 17 thao tác `MuonTra` thuộc OPEN-5 chưa có ca 403 theo chủ dữ liệu/phòng riêng (trừ 7 ca Q1–Q6 đã kiểm trên live ở D33-V): **CHƯA XÁC MINH**.
- NFR-03: chưa đo lại trong D35-V (đang FAIL từ D30-V).

## 10. Chốt ngày 35

| Mục | Nội dung |
|---|---|
| Giờ thực tế | 10:20–11:43 (17/12/2026) |
| PR / CI / review | PR #212 — Khôi review ghi nhận 0 P0, 2 P1 (tiêu chí đóng K-136/K-143 và tiêu chí đóng BR-36); đã cập nhật sửa 2 P1, chờ Khôi xác nhận lại cùng SHA candidate (`1515659` / `RC36`), BR-60 ("sai tiền" thuộc `ViPham`), QĐ-35V-1, 2 dòng seed Q2 |
| Build/test evidence | `backend\TestResults\D35V\` (cục bộ, không đưa vào Git) |
| BLOCKED | Email thật (`Email__Provider=Log`), Android/Web |
| Dependencies D36-V | Biên bản D35-V này, QĐ-35V-1 |
