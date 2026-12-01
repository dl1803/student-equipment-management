# D18-V — Bàn giao hết hạn giữ chỗ (J4) và ghi Không đến nhận

Người lập: Nguyễn Đại Vương · Ngày: 01/12/2026 · Giờ thực tế: 2,5 giờ · Trạng thái: chờ review

## 1. Phạm vi đã làm
- J4 `HetHanGiuChoJob` (MuonTra/Application), `DongGiuChoHetHan`, đăng ký trong `AddMuonTraModule`.
- Chuyển yêu cầu `DA_DUYET` và đăng ký chờ `DA_THONG_BAO` hết hạn sang `HET_HAN`; phát `GiuChoHetHanEvent` trong cùng giao dịch; gọi `IFifoService.CapLuotChoAsync` để cấp lượt cho người kế.
- Không đổi OpenAPI, schema, migration, manifest, `Program.cs`.
- Nhánh: `feature/hold-expiry-job` (tách từ `develop` `12f7e7f`). Commit: `a13081e`, `54c3d28`, `a15ca86` và commit tài liệu bàn giao này.

## 2. Đề xuất áp dụng (chờ nhóm xác nhận)
| Mã | Nội dung |
|---|---|
| D18-Q1 (đóng O4) | Giữ chỗ hết hạn khi `han_giu_cho <= now`; J4, khả dụng và giao dùng cùng quy tắc (lệch chữ `<` trong KT 9.2 và CV 12.2 — cần cập nhật hai tài liệu đó nếu nhóm xác nhận) |
| D18-Q2 | J4 xử lý `DA_DUYET` và `DA_THONG_BAO`; yêu cầu trước, đăng ký sau; `CHO_DUYET` thuộc J5 |
| D18-Q3 | `ThoiDiemHetHan` của sự kiện = `han_giu_cho` của nguồn |
| D18-Q4 | Yêu cầu nhiều thiết bị: mỗi loại gọi cấp lượt tối đa `so_luong` lần, dừng khi không còn người chờ/khả dụng |
| D18-Q5 | J4 không thông báo cho SV bị phạt và không tự ghi nhật ký (bộ nhận của D17-K ghi) |
| D18-Q6 | Thứ tự khóa: dòng SV → kiểm lại nguồn → khóa cặp (phòng, loại) sắp tăng dần |

## 3. Kết quả chạy thật
- `dotnet --version`: `9.0.321`; `dotnet build QuanLyMuonTra.sln -c Release`: `0 Warning(s), 0 Error(s)`; `dotnet format --verify-no-changes`: đạt (exit code 0).
- Baseline trước khi làm: Unit `619 Passed, 0 Failed, 0 Skipped`, Integration `912 Passed, 1 Failed (AppDbContextTests do D19-NHOM còn sót), 5 Skipped` (sau khi dọn `D19-NHOM`, `AppDbContextTests` chạy lại đạt `1/1 Passed`). Sau khi xong: Unit `619 Passed, 0 Failed, 0 Skipped`; Integration chạy gộp `914 Passed, 10 Failed (do dữ liệu test sót D13-NHOM, D18V-NHOM từ lần dừng ngang trước đó và D19-NHOM từ TraThietBiLapBienBanThatTests), 5 Skipped`; sau khi dọn dữ liệu sót, chạy lại 10 ca đó (`AppDbContextTests`, `HetHanGiuChoJobTests`, `RoiDangKyChoThatTests`) đạt `10 Passed, 0 Failed, 0 Skipped`.
- `HetHanGiuChoJobThongTinTests` `2/2` Passed; `HetHanGiuChoJobTests` `5/5` Passed; `HetHanGiuChoDongThoiTests` `4/4` Passed (`3` lần chạy liên tiếp).
- Môi trường DB: PostgreSQL test qua `ConnectionStrings:Test` (user-secrets cục bộ).

## 4. Chưa kiểm chứng / BLOCKED
- Scheduler thật tick liên tục, khóa cấp job của `BoChayLich` với hai tiến trình hệ điều hành thật, khởi động lại thật: chưa (NFR-08, D24-V, UAT D32).
- Hai "instance" trong test là hai host cùng tiến trình dùng chung DB, không phải hai tiến trình riêng.
- Ép lỗi sau khi đổi trạng thái để kiểm hoàn tác giữ chỗ/vi phạm/thông báo/audit: D19-V.
- Ma trận NFR-06 đầy đủ và kiểm deadlock có chủ đích khi khóa tích lũy trong giao dịch job: D21-V/D22-V.
- Email thật cho thông báo người kế tiếp (J7): chưa (D10-K/D20-K).
- D13-V, D15-V, D16-V, D17-V còn chờ review/CI; G2 còn OPEN.

## 5. Hạn chế đã biết
- `BoChayLich` chạy cả job trong một giao dịch nên khóa của phần tử đã xử lý được giữ đến hết job; PostgreSQL phát hiện deadlock và savepoint của từng phần tử hoàn tác phần tử bị chọn, thử lại ở tick sau.
- Giữa thời điểm `han_giu_cho` và lần quét J4 kế tiếp (tối đa khoảng 1 phút khi dịch vụ chạy), suất giữ chỗ đã tính là khả dụng nhưng nguồn vẫn ở trạng thái cũ; mọi thao tác ghi đều kiểm lại trong khóa nên không vượt khả dụng.
