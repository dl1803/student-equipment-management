# D24-V — Bàn giao kiểm biên thời gian và xử lý khi tác vụ chạy trễ

Người lập: Nguyễn Đại Vương · Ngày: 06/12/2026 · Giờ thực tế: ~0.5 giờ · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Chỉ bổ sung kiểm thử; không đổi mã production, OpenAPI, schema, migration, manifest, `Program.cs`.
- Tệp: `TinhPhiBienThoiGianD24VTests.cs` (UnitTests/ViPham), `D24VDungSchedulerTests.cs` (IntegrationTests/MuonTra).
- Nhánh: `feature/time-boundary-and-late-job-verification` (tách từ `develop` tại `8928419`). Commit: `0c1a3b8`, `64af2f2` (và commit tài liệu này).

## 2. Yêu cầu → Test → Kết quả thực tế
| Yêu cầu | Test | Số ca | Kết quả | Mức kiểm chứng |
|---|---|---|---|---|
| Biên ân hạn 15 phút (mức giây 899/900/901 s và qua nửa đêm VN) | `TinhPhiBienThoiGianD24VTests` (`NFR09_BienAnHan...`, `NFR09_AnHanQuaNuaDem...`) + baseline (`TinhPhiTests`, `DanhDauQuaHanJobTests`) | 5 ca mới (+ baseline) | Passed (0 Failed) | Unit test hàm thuần (+ baseline integration J2) |
| Biên giữ chỗ 30 phút nhất quán giữa khả dụng, kiểm nguồn, giao và J4 | `D24VDungSchedulerTests.UC07_UC10_NFR08_DungSchedulerDungMocHetHan_...` | 1 ca | 3/3 lần Passed | Integration test trên PostgreSQL thật (đồng hồ giả `DongHoDoi`) |
| Nửa đêm Việt Nam (khác ngày UTC) | `TinhPhiBienThoiGianD24VTests` + `D24VDungSchedulerTests.UC06_UC17_NFR08_...` + baseline (`VnTimeTests`, `HetHieuLucPhieuChoDuyetJobTests`, `DuyetTuChoiYeuCauTests`) | 1 ca mới integration (+ unit mới + baseline) | 3/3 lần Passed | Unit + Integration test trên PostgreSQL thật |
| Biên khóa quá 3 ngày (`soNgayTre > 3`) theo ngày lịch VN | `TinhPhiBienThoiGianD24VTests` (`BR66_NguongKhoaBaNgay...`) + baseline (`KhoaQuyenMuonJobTests`) | 4 ca mới | Passed (0 Failed) | Unit test hàm thuần `TinhPhi.SoNgayTre` (+ baseline J3) |
| Biên mất quá 30 ngày (`QuaMocBaoMat`) theo giây ở cả 2 múi giờ | `TinhPhiBienThoiGianD24VTests` (`BR61_MocMatBaMuoiNgay...`) + baseline (`PhieuQuaHan30NgayTests`) | 4 ca mới | Passed (0 Failed) | Unit test hàm thuần (+ baseline integration) |
| Tối thiểu 1 ngày phạt + áp trần giá trị hiện hành | `TinhPhiBienThoiGianD24VTests` (`BR57_BR58_TreVuotAnHanMotPhut...`) | 2 ca mới | Passed (0 Failed) | Unit test hàm thuần `TinhPhi.PhiTre` |
| Dừng scheduler qua mốc → bước chỉ đọc không ghi dữ liệu → hành động bị chặn (409) cùng quy tắc job | `D24VDungSchedulerTests` (cả 3 test, đối chiếu băm `ChupAnhAsync`) | 3 ca | 3/3 lần Passed | Integration test trên PostgreSQL thật (`DongHoDoi` + job từ DI) |
| Khởi động lại (chạy bù J4/J5) → mỗi nguồn đúng 1 vi phạm, không thông báo/vi phạm trùng khi chạy lại | `D24VDungSchedulerTests.UC10_UC17_NFR08_KhoiDongLai...`, `UC06_UC17_NFR08_...` | 2 ca | 3/3 lần Passed | Integration test trên PostgreSQL thật |

## 3. Kết quả chạy thật
- `dotnet --version`: `9.0.321`
- `dotnet build QuanLyMuonTra.sln -c Release --nologo`: `0 Warning(s), 0 Error(s)`
- `dotnet format QuanLyMuonTra.sln --verify-no-changes --no-restore`: exit code `0`
- Baseline Phần 1:
  - Unit (`TinhPhi|BoTinhHanTra|VnTime|KiemTraDieuKienGiao|KiemTraDieuKienDuyet|KhungPhat`): `Passed: 128, Failed: 0, Skipped: 0, Total: 128` (3 s)
  - Integration (`DanhDauQuaHanJobTests|HetHieuLucPhieuChoDuyetJobTests|HetHanGiuChoJobTests|KiemTraNguonGiaoTests|KhaDungVaKhoaTests|PhieuQuaHan30NgayTests|KhoaQuyenMuonJobTests|DuyetTuChoiYeuCauTests`): `Passed: 91, Failed: 1, Skipped: 0, Total: 92` (4 m 5 s). Lỗi duy nhất tại `KiemTraNguonGiaoTests.UC07_KiemNguon_KhongGhiCoSoDuLieu` (`Expected: 0, Actual: 1`) do bảng `muon_tra.phieu_muon` trên DB test dùng chung có sẵn bản ghi `PM-261204-000643` (`ma_sv = 24520001`, `trang_thai = DA_TRA`).
- Sau Phần 2:
  - `TinhPhiBienThoiGianD24VTests`: `Passed: 15, Failed: 0, Skipped: 0, Total: 15` (44 ms)
  - Toàn bộ `QuanLyMuonTra.UnitTests`: `Passed: 634, Failed: 0, Skipped: 0, Total: 634` (1 s)
- Sau Phần 3:
  - `D24VDungSchedulerTests` (3 lần liên tiếp):
    - Lần 1: `Passed: 3, Failed: 0, Skipped: 0, Total: 3` (40 s)
    - Lần 2: `Passed: 3, Failed: 0, Skipped: 0, Total: 3` (38 s)
    - Lần 3: `Passed: 3, Failed: 0, Skipped: 0, Total: 3` (41 s)
  - Hồi quy (`HetHanGiuCho|DanhDauQuaHanJobTests|HetHieuLucPhieuChoDuyetJobTests|DuyetTuChoiYeuCauTests|KiemTraNguonGiaoTests`): `Passed: 71, Failed: 1, Skipped: 0, Total: 72` (11 m 29 s). Chỉ có cùng 1 lỗi baseline `KiemTraNguonGiaoTests.UC07_KiemNguon_KhongGhiCoSoDuLieu` như trên; 71/71 ca còn lại Passed.
- DB test: PostgreSQL thật qua `ConnectionStrings:Test` (user-secrets).

## 4. Quan sát
- KT 9.3 (ĐX-KT-12) nói handler "áp dụng lại quy tắc J2/J4/J5"; mã hiện tại từ chối (409) mà không chuyển trạng thái trong handler, chỉ job chuyển trạng thái. Test ghi đúng hành vi này.
- D18-Q1 vẫn OPEN: mã dùng `han_giu_cho <= now`; KT 9.2 / CV 12.2 viết `<`.

## 5. Chưa kiểm chứng / BLOCKED / OPEN
- "Dừng scheduler" được mô phỏng bằng đồng hồ giả + gọi job từ DI; không phải scheduler thật hay hai tiến trình OS (xem D24-K).
- Email thật, Storage thật, đo trên Render: chưa (D20-K, D24-K, D32).
- J3 (khóa 3 ngày) chỉ kiểm biên ở mức hàm `TinhPhi.SoNgayTre`; kiểm job J3 sẵn có ở `KhoaQuyenMuonJobTests`.
- Toàn bộ `IntegrationTests`: chưa chạy toàn bộ (chỉ chạy nhóm liên quan).
- OPEN kế thừa: `D18-Q1`, `THIET_BI_DA_DUOC_GIAO` (G2), `DF-D22-K-01`, dữ liệu sẵn `PM-261204-000643` trên DB test dùng chung làm `KiemTraNguonGiaoTests.UC07_KiemNguon_KhongGhiCoSoDuLieu` đỏ.
