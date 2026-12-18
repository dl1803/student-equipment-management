# D36-V — Bàn giao sửa lỗi BR-36 và ổn định D27V

Người lập: Nguyễn Đại Vương · Ngày: 18/12/2026 · Trạng thái: chờ review (Khôi)

## 1. Phạm vi
- Đã làm:
  - Kiểm tra môi trường an toàn (Phần 0): `Scheduler__Bat`, `ConnectionStrings:Test` (Supabase #1), baseline format/build/unit.
  - Chẩn đoán nguyên nhân gốc `D27VHopDongJsonHttpTests` / `MoiTruongHttpD20V` (Phần B1–B4) và kiểm chứng ổn định `D27VHopDongJsonHttpTests` 3 lần liên tiếp sau khi dọn bản ghi dư `24520001` trên Supabase #1.
  - Tái hiện lỗi BR-36 trên PostgreSQL thật (Phần A1), sửa BR-36 theo phương án A sau khi chốt QĐ-35V-1 (Phần A2), bổ sung unit test và test tích hợp hồi quy, chạy lại nhóm hồi quy và toàn bộ `MuonTra`.
- Không đổi: `openapi.yaml`, `schema.sql`, migration, `Program.cs`, `render.yaml`, `frontend/`, module `ViPham` (kể cả BR-60).
- Nhánh: `feature/stabilize-http-tests-and-hold-expiry-fix` (tách từ `origin/develop` tại `602bdfd6c1625429cb2ad97377c69d4eac360add`).

## 2. Candidate và môi trường

| Hạng mục | Giá trị thực tế |
|---|---|
| Commit gốc (`origin/develop`) | `602bdfd6c1625429cb2ad97377c69d4eac360add` (`Merge pull request #208 from dl1803/fix/web-nv11-can-hang-bo-loc`) |
| Hash `schema.sql` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| .NET SDK / `psql` | `9.0.321` / `psql (PostgreSQL) 17.12` |
| Biến `Scheduler__Bat` | Không đặt trong Process, User, Machine và `user-secrets` của `QuanLyMuonTra.Api` / `QuanLyMuonTra.IntegrationTests` |
| DB test | Supabase #1 (`ConnectionStrings:Test`, không trỏ vào Supabase #2) |
| Format & Build | `dotnet format --verify-no-changes --no-restore` exit `0`; `dotnet build -c Release --no-restore` `0 Warning(s), 0 Error(s)` |

## 3. Kết quả chạy lại

| Nhóm | Lệnh / phạm vi | Passed / Failed / Skipped / Total | Mức kiểm chứng | Kết luận |
|---|---|---:|---|---|
| Unit baseline (Phần 0.5) | `QuanLyMuonTra.UnitTests` | `638 / 0 / 0 / 638` | Hàm thuần | ĐẠT |
| Tái hiện BR-36 trước sửa (A1) | `D36VGiuChoQuaHanRoiChuyenLuotTests` | `1 / 2 / 0 / 3` | PostgreSQL thật | ĐẠT tái hiện (2 ca sau hạn trả `DA_HUY` thay vì `HET_HAN`) |
| Unit sau sửa BR-36 (A2.6) | `QuanLyMuonTra.UnitTests` | `642 / 0 / 0 / 642` | Hàm thuần | ĐẠT (+4 ca mới cho `KiemTraChuaQuaHanGiuCho`) |
| Tích hợp BR-36 sau sửa (A2.6) | `D36VGiuChoQuaHanRoiChuyenLuotTests` | `5 / 0 / 0 / 5` | PostgreSQL thật | ĐẠT |
| `D27VHopDongJsonHttpTests` lần 1 (B4) | `FullyQualifiedName~D27VHopDongJsonHttpTests` | `2 / 0 / 0 / 2` | PostgreSQL thật / HTTP host test | ĐẠT |
| `D27VHopDongJsonHttpTests` lần 2 (B4) | `FullyQualifiedName~D27VHopDongJsonHttpTests` | `2 / 0 / 0 / 2` | PostgreSQL thật / HTTP host test | ĐẠT |
| `D27VHopDongJsonHttpTests` lần 3 (B4) | `FullyQualifiedName~D27VHopDongJsonHttpTests` | `2 / 0 / 0 / 2` | PostgreSQL thật / HTTP host test | ĐẠT |
| Toàn bộ `MuonTra` (B4 / A2.6) | `QuanLyMuonTra.IntegrationTests.MuonTra` | `374 / 1 / 0 / 375` | PostgreSQL thật / HTTP host test | 374 ĐẠT; 1 ĐỎ ở `D22VBonCapBatBuocTests.UC10_ChuyenLuotSongSongGiaoTrucTiepODonViCuoi_KhongGiuChoVuotKhaDung` (xem mục 5 và 6) |

## 4. Nguyên nhân gốc Phần B (`D27VHopDongJsonHttpTests`)
- **Kết luận: H1 (tiến trình khác chạy đồng hồ thật / dùng chung DB test) + dữ liệu dư trên Supabase #1**, **loại trừ H2** (scheduler chạy trong host test):
  - Kết quả `TestResults\D36V\chan-doan-ket-qua.txt` mục B (`nhat_ky.nhat_ky_he_thong`): 2 bản ghi `GHI_VI_PHAM_KHONG_DEN_NHAN` cho `D20V-SV-*` ghi nhận lúc `2026-12-17 04:35:32+00` và `2026-12-17 04:38:30+00` (giờ thật 17/12/2026, không phải mốc giả `30/11/2026`).
  - Mục A1/A2 ghi nhận bản ghi dư `YC-261217-000620`, `YC-261217-000621` và `DK-261217-000323` (`ma_sv = 24520001`) trong phòng `D20V`; đồng thời Lợi xác nhận đang chạy `dotnet test QuanLyMuonTra.sln -c Release` song song trên Supabase #1.
  - Theo mục B3, không sửa mã `MoiTruongHttpD20V.cs`. Sau khi dọn bản ghi dư `24520001` và chạy trong cửa sổ yên tĩnh, `D27VHopDongJsonHttpTests` đạt `2/2` cả 3 lần liên tiếp.

## 5. Lỗi và sửa
- **BR-36 (Phương án A — đóng ở mức test tích hợp PostgreSQL thật):**
  - `backend/src/Modules/MuonTra/QuanLyMuonTra.Modules.MuonTra/Application/KiemTraDieuKienDangKyCho.cs`: thêm `KiemTraChuaQuaHanGiuCho`, ném `409 TRANG_THAI_KHONG_HOP_LE` khi `TrangThai == DaThongBao && hanGiuCho <= bayGio`.
  - `backend/src/Modules/MuonTra/QuanLyMuonTra.Modules.MuonTra/Application/RoiDangKyChoHandler.cs` và `ChuyenLuotDanhSachChoHandler.cs`: inject `IClock dongHo`, kiểm tra `KiemTraChuaQuaHanGiuCho` sau khi khóa và đọc lại `DangKyCho`.
  - `backend/tests/QuanLyMuonTra.UnitTests/MuonTra/KiemTraDieuKienDangKyChoTests.cs`: thêm 4 ca unit test cho `KiemTraChuaQuaHanGiuCho`.
  - `backend/tests/QuanLyMuonTra.IntegrationTests/MuonTra/D36VGiuChoQuaHanRoiChuyenLuotTests.cs`: thêm 5 ca tích hợp PostgreSQL thật (bao gồm ca trước hạn và sau hạn cho `roi`/`chuyen-luot`).
  - `backend/tests/QuanLyMuonTra.IntegrationTests/MuonTra/DangKyChoSvTests.cs` (dòng 71): truyền `DongHo` vào `new RoiDangKyChoHandler(...)` trong `BoXuLy` do constructor thêm tham số `IClock`.
- **Test cũ bị ảnh hưởng bởi BR-36:**
  - `D22VBonCapBatBuocTests.UC10_ChuyenLuotSongSongGiaoTrucTiepODonViCuoi_KhongGiuChoVuotKhaDung` (`D22VBonCapBatBuocTests.cs` dòng 131–150): seed `D22-V-du-lieu-thu.sql` dòng 145 đặt `DK-261130-922003` (`Dk03A`) với `han_giu_cho = 2026-11-30 02:59:00+00`, trong khi `BayGio = 2026-11-30 03:00:00+00`, nên sau khi sửa BR-36 handler trả `409 TRANG_THAI_KHONG_HOP_LE`. Giữ nguyên chưa sửa test để Khôi và Vương chốt hướng cập nhật kịch bản D22V.

## 6. Còn mở
- **BR-60 (P1):** thuộc `ViPham` (owner Khôi, D36-K).
- **G3 / K-142 (`GET /quay/bao-tri/dang-mo`):** Lợi, Thịnh, Khôi.
- **NFR-03 (p95 > 1500 ms):** hạ tầng, chưa đo lại.
- **Email thật / dịch vụ ngủ / hai instance (NFR-08):** chưa kiểm trên môi trường thật.
- **E2E-2 trên candidate mới:** chưa kiểm chứng — chờ candidate từ Khôi.
- **QĐ-35V-1:** đã chốt phương án A trong phiên làm việc D36-V (cần Khôi cập nhật biên bản `C0-decision-register.md`).
- **QĐ-35V-2 (`<` hay `<=`):** OPEN (mã đang dùng `<=` theo D18-Q1).
- **QĐ-35V-3 (mã lỗi lượt thua cùng thiết bị):** OPEN.
- **`D22VBonCapBatBuocTests.UC10_ChuyenLuotSongSongGiaoTrucTiepODonViCuoi_KhongGiuChoVuotKhaDung`:** OPEN — cần chốt hướng thiết kế lại seed/kịch bản D22V phù hợp BR-36.

## 7. Chưa kiểm chứng / BLOCKED
- **E2E-2 trên candidate mới:** CHƯA KIỂM CHỨNG — chờ Khôi dựng/định danh candidate; BR-36 chỉ mới đóng ở mức test tích hợp PostgreSQL thật.
- **Phần C (diễn tập migration, hoàn tác dữ liệu thử, rà kế hoạch truy vấn):** chưa chạy trong phiên này do toàn bộ `MuonTra` còn 1 ca `D22V` chưa xanh và hết thời lượng thực hiện.

## 8. Chốt ngày 36
- Nhánh: `feature/stabilize-http-tests-and-hold-expiry-fix` (chờ mở PR vào `develop`, CI xanh và Khôi review).
- Dependencies sang D37-V: dùng bản API có từ cuối D36 hoặc RC35 ổn định theo kế hoạch; không chờ bản K37 cùng ngày.
