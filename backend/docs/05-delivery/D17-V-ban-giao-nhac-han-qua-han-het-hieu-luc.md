# D17-V — Bàn giao nhắc hạn, đánh dấu quá hạn và hết hiệu lực phiếu yêu cầu

Người lập: Nguyễn Đại Vương · Ngày: 30/11/2026 · Giờ thực tế: ~1 giờ (tự động hóa theo hướng dẫn) · Trạng thái: chờ review

## 1. Phạm vi đã làm
- J1 `NhacHanTraJob`, J2 `DanhDauQuaHanJob`, J5 `HetHieuLucPhieuChoDuyetJob` (MuonTra/Application), đăng ký trong `AddMuonTraModule`.
- Lớp dùng chung nội bộ: `XuLyTungPhanTuTrongJob` (savepoint từng phần tử), `DongPhieuTheoDoiHan`, `DinhDangThoiDiemThongBao`.
- Không đổi OpenAPI, schema, migration, manifest, Program.cs.
- Nhánh: `feature/loan-due-and-request-expiry-jobs`; commit:
  - `0763f26` `feat(muontra): bổ sung job nhắc hạn trả J1 với khóa chống trùng theo hạn trả`
  - `651f4a7` `feat(muontra): bổ sung job đánh dấu quá hạn J2 theo ân hạn cấu hình`
  - `31539e4` `feat(muontra): bổ sung job hết hiệu lực phiếu yêu cầu chờ duyệt J5 theo ngày lịch Việt Nam`
  - `44c66d3` `test(muontra): kiểm chứng phiếu yêu cầu sang ngày bị từ chối và các thao tác kiểm tra, đọc không ghi dữ liệu`
  - Commit bàn giao này (`docs(muontra): bàn giao D17-V nhắc hạn, đánh dấu quá hạn và hết hiệu lực phiếu yêu cầu`).

## 2. Đề xuất áp dụng (chờ nhóm xác nhận)
- Q1 định dạng khóa J1: `NHAC_HAN:{maPhieu}:{hanTra UTC yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'}`.
- Q2 `doi_tuong_loai = PHIEU_MUON`. Q3 J2/J5 không ghi nhật ký (không thuộc danh sách KT 12.1).
- Q4 GET không đổi hiển thị trước khi J5 chạy. Q5 J1 chọn lại phiếu trong cả cửa sổ 1 giờ, chống trùng bằng `ON CONFLICT`.

## 3. Kết quả chạy thật
- `dotnet --version`: `9.0.321`; `dotnet format --verify-no-changes --no-restore`: đạt; `dotnet build -c Release --no-restore`: `0 Warning(s), 0 Error(s)`.
- Baseline: Unit `619 passed, 0 failed, 0 skipped`, Integration `859 passed, 0 failed, 5 skipped`. Sau khi xong: Unit `619 passed, 0 failed, 0 skipped`, Integration `879 passed, 0 failed, 5 skipped` (5 skipped giữ nguyên baseline: `DonAnhMoCoJobTests`×1, `MigrationBundleTests`×2, `SupabaseAnhStorageThatTests`×2).
- `NhacHanTraJobTests` `6/6` passed, `DanhDauQuaHanJobTests` `7/7` passed, `HetHieuLucPhieuChoDuyetJobTests` `4/4` passed, 3 test truy cập trong `DuyetTuChoiYeuCauTests` passed (`24/24` toàn lớp).

## 4. Chưa kiểm chứng / BLOCKED
- Scheduler thật tick liên tục, khởi động lại tiến trình thật, hai instance: chưa (NFR-08, UAT D32).
- Email thật gửi đi (J7/D10-K), Storage thật: chưa.
- Đo độ trễ job trên Render/gói ngủ: chưa.
- Kiểm thử đồng thời có barrier giữa J2 và nhận trả cùng phiếu: chưa (D21/D22-V).
- J4 và gate liên module hết hạn → vi phạm: D18-V/D19-V.
- D16-V, D13-V, D15-V còn chờ review/CI; G2 và D15-Q1…Q10 còn OPEN.
- Mốc "ân hạn" và "00:00 giờ VN" kiểm bằng đồng hồ giả + PostgreSQL thật, không kiểm bằng thời gian thực.
