# D16-V — Bàn giao tích hợp trả từng phần với bốn kết quả

Người lập: Nguyễn Đại Vương · Ngày: 29/11/2026 · Giờ thực tế: ~1 giờ · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Chỉ bổ sung kiểm thử, không đổi mã production, không đổi `C0-manifest-operation.csv`, `.csproj` hay dữ liệu thử.
- File: `backend/tests/QuanLyMuonTra.IntegrationTests/MuonTra/TraTungPhanBonKetQuaTests.cs` (5 test).
- Nhánh: `feature/partial-return-four-outcomes` (tách từ `develop` tại `14e7d91`); commit:
  - `15b7909` `test(muontra): kiểm chứng trả từng phần phiếu quá hạn, sinh viên bị khóa và gửi lặp lô`
  - `5f6a20b` `test(muontra): kiểm chứng đề xuất phí theo thời điểm trả thực tế từng thiết bị`
  - `3d8d873` `test(muontra): kiểm chứng hoàn tác cả lô khi lỗi sau cấp lượt chờ`
  - (commit 4) `docs(muontra): bàn giao D16-V trả từng phần với bốn kết quả`

## 2. Bằng chứng theo yêu cầu kế hoạch
| Yêu cầu | Test | Mức kiểm chứng |
|---|---|---|
| Phiếu `QUA_HAN` trả thiếu giữ nguyên; đóng phiếu khi MAT có kết quả | `UC08_PhieuQuaHanTraTungPhan_GiuQuaHanCapLuotNgayVaChiDongKhiMatCungCoKetQua` | PostgreSQL thật, handler (không qua HTTP) |
| SV TAM_KHOA / CAM_MUON_DAI_HAN vẫn trả, quyền không đổi | `UC08_SinhVienBiKhoaQuyenMuon_VanTraDuocVaKhongDoiTrangThaiQuyenMuon` | PostgreSQL thật, handler |
| Gửi lặp cùng lô → 422, không ghi/cấp lượt thêm | `UC08_GuiLapCungLo_Tra422VaKhongGhiHayCapLuotThemLan` | PostgreSQL thật, handler (D15-Q3 mặc định) |
| Phí theo giờ trả từng thiết bị | `UC09_PhiTheoThoiDiemTraThucTeTungThietBi_DeXuatTinhDungTungKhoan` | PostgreSQL thật, handler + `DeXuatBienBanHandler` |
| Cấp lượt cùng giao dịch; lỗi hoàn tác cả lô | `UC08_LoiSauKhiCapLuotCho_HoanTacKetQuaTrangThaiThietBiGiuChoVaThongBao` | PostgreSQL thật, fault injection trên `IFifoService` thật |
| Lô 4 kết quả một lần; lỗi một dòng hoàn tác | Test D15 có sẵn | PostgreSQL thật, handler |

## 3. Kết quả chạy thật
- `dotnet --version`: `9.0.321`
- `dotnet format --verify-no-changes`: đạt (exit code 0)
- `dotnet build -c Release`: thành công, `0 Warning(s)`, `0 Error(s)`
- Baseline (trước khi thêm test):
  - UnitTests: `Passed: 619, Failed: 0, Skipped: 0, Total: 619`
  - IntegrationTests: `Passed: 836, Failed: 0, Skipped: 5, Total: 841` (5 skipped: `DonAnhMoCoJobTests` x1, `SupabaseAnhStorageThatTests` x2, `MigrationBundleTests` x2)
- Sau khi hoàn thành (toàn giải pháp):
  - UnitTests: `Passed: 619, Failed: 0, Skipped: 0, Total: 619` (không đổi)
  - IntegrationTests: `Passed: 841, Failed: 0, Skipped: 5, Total: 846` (+5 test mới đạt, 0 Failed mới, Skipped giữ nguyên)
  - Riêng `TraTungPhanBonKetQuaTests`: `Passed: 5, Failed: 0, Skipped: 0, Total: 5`

## 4. Chưa kiểm chứng hoặc bị chặn
- POST 200 qua Host với JWT NV thật + quyền phòng thật: chưa kiểm (dữ liệu commit làm bẩn nhật ký append-only; K-1 OPEN) → D21-K / D28-V.
- Gửi lặp và SV khóa qua HTTP: chưa kiểm (cùng lý do).
- Kiểm đồng thời có barrier (trả + giao trực tiếp, hai POST cùng lúc, đổi phòng/loại lúc trả): D21-V / D22-V.
- `DANG_MUON → QUA_HAN` tự động (J2): D17-V; test chỉ đặt `QUA_HAN` bằng SQL.
- Email thật, ảnh/Storage thật: D10-K / D20-K, chưa kiểm.
- D13-V, D15-V: review/CI chưa xác nhận; quyết định D15-Q1…Q10 chưa được nhóm duyệt; G2 còn OPEN.
