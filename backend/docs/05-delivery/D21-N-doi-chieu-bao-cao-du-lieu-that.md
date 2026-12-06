# D21-N — Đối chiếu báo cáo trên dữ liệu thật và provider tham chiếu

Người lập: Trần Lê Đức Lợi (N) · Ngày chạy: 03/12/2026 11:04 · Môi trường: Windows 11, PowerShell, .NET SDK 9.0.321

## 1. Định danh lần chạy

| Mục | Giá trị |
|---|---|
| Mã dữ liệu thử | `D21-N-bao-cao-du-lieu-that` |
| Dữ liệu nền | `MuonTra/D14-V-du-lieu-thu.sql` + QT `D21-QT` (SQL trong `KichBanBaoCaoThat`) |
| Luồng thật tạo dữ liệu | V16 `GhiKetQuaKiemTraHandler`; K19 `LapBienBanHandler`; N14–N16 `LapBaoTriHandler`, `HoanThanhBaoTriHandler`, `LapQuyetDinhThanhLyHandler` |
| Build (commit) | `e9a2ab9` trên nhánh `feature/verify-reports-and-providers` |
| Kết quả `dotnet build -c Release` | Build succeeded. 0 Warning(s), 0 Error(s) |
| Kết quả `dotnet test` UnitTests | Passed: 619, Failed: 0, Skipped: 0, Total: 619 |
| Kết quả `dotnet test` BaoCao + ProviderThamChieu | Passed: 89, Failed: 0, Skipped: 0, Total: 89 |

## 2. Kết quả 18 đối chiếu (báo cáo × định dạng)

| Báo cáo | JSON | CSV | XLSX | Mốc lọc ngày |
|---|---|---|---|---|
| tinh-trang-kho | Đạt | Đạt | Đạt | không lọc |
| qua-han | Đạt | Đạt | Đạt | ngayGioHenTra |
| hu-hong-mat | Đạt | Đạt | Đạt | ngayGioMuon |
| tan-suat-muon | Đạt | Đạt | Đạt | ngayGioMuon |
| vi-pham-sinh-vien | Đạt | Đạt | Đạt | thoiDiemGhiNhan |
| bao-tri-thanh-ly | Đạt | Đạt | Đạt | ngayLap / ngayThanhLy |

Ghi chú: qua-han ở mốc cuối kịch bản rỗng; được kiểm ở mốc 27/11/2026 (test `UC16_QuaHan_ThietBiChuaTraCuaPhieuQuaHan_KhopSqlKiemTrenDuLieuThat`).

## 3. Provider tham chiếu (UC-12, UC-13)

- Tập provider runtime đúng bằng bản thật của MuonTra, ViPham, BaoTri, QuyDinh: Đạt.
- Chứng từ thật do luồng V/K/N sinh ra được provider nhìn thấy: Đạt.
- Chưa có chứng từ thật nhóm "loại thiết bị" (yêu cầu mượn, đăng ký chờ, quy định ngoại lệ): chuyển cho D22-N.

## 4. Phần chưa kiểm chứng / BLOCKED

- D20-V (Vương) và D19-K (Khôi): chưa xác nhận (chưa có phản hồi xác nhận merge/CI).
- Endpoint HTTP `qtBaoCao` và đăng ký `AddBaoCaoModule()` ở host: chưa có; chưa kiểm báo cáo qua HTTP.
