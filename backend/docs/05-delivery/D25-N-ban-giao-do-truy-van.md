# D25-N — Tối ưu truy vấn dựa trên số đo

Người lập: Trần Lê Đức Lợi (N) · Ngày chạy: 07/12/2026 09:46 · Môi trường: Windows 11, PowerShell, .NET SDK 9.0.321

## 1. Định danh lần chạy và phạm vi

| Mục | Giá trị |
|---|---|
| Phạm vi | Đo thời gian, số lệnh SQL, EXPLAIN các truy vấn đọc DanhMuc/QuyDinh/BaoTri/BaoCao; không sửa mã sản xuất (H1 thuộc SharedKernel/Infrastructure của Khôi; các mục còn lại dưới ngưỡng C1) |
| Nhánh / commit | `feature/optimize-queries` / `59d85eb` |
| Nơi đo | DB kiểm thử (`ConnectionStrings:Test`), giao dịch rollback — test tự in: DB kiểm thử từ xa |
| Độ trễ một lệnh `SELECT 1` (trung vị) | 96.4 ms |
| Bộ dữ liệu | `D25-N-du-lieu-do.sql`: 2.000 thiết bị, 20.000 phiếu mượn, 1.000 SV (dữ liệu đo, không phải dữ liệu nghiệp vụ) |
| `dotnet build -c Release` | `Build succeeded. 0 Warning(s), 0 Error(s)` |
| `dotnet format --verify-no-changes` | Mã thoát `0` |

## 2. Số đo (trung vị của 7 lần, sau 1 lần khởi động)

| Mục | Trước: ms | Trước: số lệnh | Sau: ms | Sau: số lệnh | Hash kết quả (trước = sau?) |
|---|---|---|---|---|---|
| `DanhMuc.DsThietBi trang 1 x 20` | 2636.8 (max 3371.6) | 23 | không sửa (chờ Khôi H1) | — | `F7FF513131E9` |
| `DanhMuc.DsThietBi trang 1 x 100` | 12729.5 (max 16234.9) | 103 | không sửa (chờ Khôi H1) | — | `C994AEE6664A` |
| `DanhMuc.DsLoaiThietBi` | 294.3 (max 408.8) | 2 | không sửa | — | `D7AF6B1B150C` |
| `DanhMuc.DsPhongThietBi` | 212.1 (max 420.6) | 2 | không sửa | — | `A1B807B90D01` |
| `DanhMuc.DsNhaCungCap` | 207.9 (max 283.8) | 2 | không sửa | — | `8E4E3773FCF7` |
| `QuyDinh.DsKhungPhat` | 223.0 (max 285.3) | 2 | không sửa | — | `B9B732F5F8BD` |
| `QuyDinh.LayQuyDinhMuon` | 297.2 (max 323.5) | 3 | không sửa | — | `94EA2B7B4C89` |
| `BaoTri.DsThietBiDenHan x 100` | 222.2 (max 318.0) | 2 | không sửa | — | `18EB68A81036` |
| `BaoTri.DsChoTiepNhanSuaChua x 100` | 197.3 (max 214.2) | 2 | không sửa | — | `234F9446EF98` |
| `BaoTri.DsChoQuyetDinhThanhLy x 100` | 201.6 (max 213.6) | 2 | không sửa | — | `15C60ABE72E7` |
| `BaoCao.tinh-trang-kho` | 101.5 (max 300.7) | 1 | không sửa | — | `9DB95D796FC4` |
| `BaoCao.qua-han (không lọc ngày)` | 196.4 (max 210.6) | 1 | không sửa | — | `43E31E24A424` |
| `BaoCao.qua-han (tháng 06)` | 102.4 (max 124.2) | 1 | không sửa | — | `2E70E380BBF4` |
| `BaoCao.hu-hong-mat (không lọc ngày)` | 1395.1 (max 1865.3) | 1 | không sửa | — | `B2A44ECFA6FA` |
| `BaoCao.hu-hong-mat (tháng 06)` | 133.4 (max 145.1) | 1 | không sửa | — | `79D79D6A814B` |
| `BaoCao.tan-suat-muon (không lọc ngày)` | 382.5 (max 544.1) | 1 | không sửa | — | `0122A6660A26` |
| `BaoCao.tan-suat-muon (tháng 06)` | 135.2 (max 170.3) | 1 | không sửa | — | `E86CFDBB4FB7` |
| `BaoCao.vi-pham-sinh-vien (không lọc ngày)` | 138.8 (max 262.4) | 1 | không sửa | — | `C2197743EBF8` |
| `BaoCao.vi-pham-sinh-vien (tháng 06)` | 121.0 (max 125.7) | 1 | không sửa | — | `A308EEDE4080` |
| `BaoCao.bao-tri-thanh-ly (không lọc ngày)` | 478.2 (max 975.2) | 1 | không sửa | — | `6B855D947F27` |
| `BaoCao.bao-tri-thanh-ly (tháng 06)` | 114.8 (max 190.7) | 1 | không sửa | — | `ACB1454950AD` |

## 3. EXPLAIN đáng chú ý

- Không có mục nào trong 9 truy vấn EXPLAIN (6 báo cáo và 3 danh sách bảo trì) vượt ngưỡng C1 (trung vị ≥ 1.500 ms hoặc > 5 lệnh SQL).
- Thời gian thực thi trên PostgreSQL (`Execution Time` trong `EXPLAIN (ANALYZE, BUFFERS)`):
  - `Kho`: 2.173 ms
  - `QuaHan`: 1.465 ms
  - `HuHongMat`: 170.478 ms (3.557 dòng, 132.343 shared hit buffers; trung vị qua mạng là 1395.1 ms < 1.500 ms)
  - `TanSuatMuon`: 311.138 ms (external merge Disk: 2224 kB cho 39.752 dòng chi tiết; trung vị qua mạng là 382.5 ms)
  - `ViPhamSinhVien`: 23.301 ms
  - `BaoTriThanhLy`: 15.809 ms
  - `DsDenHanBaoTri`: 9.068 ms
  - `DsChoTiepNhanSuaChua`: 3.474 ms
  - `DsChoQuyetDinhThanhLy`: 3.773 ms
- `DsThietBi` vượt ngưỡng do N+1 ảnh (H1: 23 lệnh với trang 20, 103 lệnh với trang 100; độ trễ 1 lệnh `SELECT 1` là 96.4 ms nên ~100 lệnh phát sinh thêm ~10 s chờ mạng).

## 4. Quyết định và việc đã bàn giao

- **19 mục ngoài `DsThietBi`**: Không sửa mã sản xuất (đều < 1.500 ms và 1–3 lệnh SQL, đạt ngưỡng C1).
- **`DanhMuc.DsThietBi` (H1 — N+1 ảnh)**: Không tự sửa trong `DanhMuc` vì `IAnhService` / `AnhService` thuộc nền tảng ảnh (SharedKernel/Infrastructure, Khôi sở hữu). Đã chuẩn bị nội dung yêu cầu gửi Khôi (ngày 07/12/2026):

```text
Khôi ơi, D25-N đo thấy N+1 ảnh ở danh sách thiết bị quản trị:
- GET danh sách thiết bị, trang 1 × 100 thiết bị = 103 lệnh SQL mỗi lần gọi, trung vị 12729.5 ms (DB kiểm thử từ xa, độ trễ một lệnh SELECT 1 là 96.4 ms).
- Nguyên nhân: DsThietBiHandler gọi IAnhService.LayDsAnhCongKhaiAsync cho từng thiết bị (1 lệnh/thiết bị).
- Đề nghị: thêm hàm lấy ảnh công khai theo lô (nhiều doiTuongId, một lệnh) vào IAnhService và AnhService. Tên và chữ ký do bạn quyết định.
- Lưu ý ảnh hưởng: interface IAnhService có 1 bản thật (AnhService) và 5 bản giả trong test (UnitTests/DanhMuc/AnhServiceGia; IntegrationTests: AnhGoLoi trong XoaThietBiHoanTacTests, AnhServiceRong, AnhGia trong GiaoThietBiTests, AnhServiceGhiNhan trong DocPhieuMuonTestSupport). Hai bản cuối thuộc Vương.
- Sau khi bạn merge, mình sẽ sửa DsThietBiHandler để gọi một lần (task D26-N hoặc ngay khi có), và chạy lại số đo trước/sau bằng bộ đo D25-N (hash kết quả phải không đổi).
- Mình không sửa SharedKernel/Infrastructure vì thuộc vùng của bạn.
```

## 5. Kiểm chứng kết quả không đổi

| Bộ test | Kết quả |
|---|---|
| `FullyQualifiedName~QuanLyMuonTra.IntegrationTests.BaoCao` | `Passed: 87, Failed: 0, Skipped: 2` (2 ca Skipped là 2 test đo D25-N khi không đặt `D25N_CHAY_DO=1`) |
| `DsQuanTri`, `BaoTriDs`, `DsChoQuyetDinhThanhLy`, `QuyDinhReader`, `KhungPhatCsdl` | `Passed: 26, Failed: 0, Skipped: 0` |
| `UC01_D25N_PhanTrangOnDinh_DsThietBiVaDenHanBaoTri` (`D25N_CHAY_DO=1`) | `Passed` |

## 6. Chưa kiểm chứng / BLOCKED

- Số đo này **không phải** bằng chứng NFR-03 (NFR-03 đo bằng k6 trên API triển khai, Vương thực hiện từ D26).
- Số đo trên DB kiểm thử từ xa trong giao dịch rollback; chưa đo trên bản triển khai (Render/Supabase) — D26-N/D28-N.
- N+1 ảnh ở danh sách thiết bị (`DsThietBi`): chờ Khôi bổ sung hàm lấy ảnh theo lô vào `IAnhService`/`AnhService`.
- Chỉ mục: chưa đổi lược đồ (`schema.sql`); chưa cần đề xuất chỉ mục mới vì không có mục nào ngoài H1 vượt ngưỡng C1.
- Export XLSX/CSV/JSON (bộ nhớ, tốc độ): D26-N.
- G3 vẫn OPEN (không thuộc D25-N).
