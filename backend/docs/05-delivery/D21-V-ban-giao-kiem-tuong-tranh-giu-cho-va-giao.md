# D21-V — Bàn giao kiểm cạnh tranh giữ chỗ và giao thiết bị

Người lập: Nguyễn Đại Vương · Ngày: 04/12/2026 · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Chỉ bổ sung kiểm thử và dữ liệu thử; không đổi mã production.
- Tệp: `D21-V-du-lieu-thu.sql`, `D21VDongThoiSupport.cs`, `D21VTuongTranhGiuChoVaGiaoTests.cs` (4 test), `QuanLyMuonTra.IntegrationTests.csproj`.
- Nhánh: `feature/reservation-and-checkout-concurrency`. Commit: `b4b9374` (và commit tài liệu bàn giao này).

## 2. Bằng chứng theo yêu cầu kế hoạch
| Cặp (KT 17) | Test | Lượt | Mong đợi | Kết quả thực tế (10 vòng) |
|---|---|---|---|---|
| 1 cùng thiết bị | `UC07_HaiNvGiaoCungThietBiChoHaiSvKhacNhau_ChiMotThanhCong` | NV1/NV2 giao TB-A1 | 1 thành công; thua `422 THIET_BI_KHONG_SAN_SANG` | 10/10 vòng: 1 `THANH_CONG`, 1 `422 THIET_BI_KHONG_SAN_SANG`; `chongLan=True` 10/10 vòng |
| 2 duyệt+duyệt | `UC06_HaiNvDuyetHaiPhieuChoSuatCuoi_ChiMotDuocDuyetNguoiConLaiNhan409` | NV1/NV2 duyệt YC-B1/B2 | 1 `DA_DUYET`; thua `409 SO_LUONG_KHA_DUNG_THAY_DOI` | 10/10 vòng: 1 `THANH_CONG`, 1 `409 SO_LUONG_KHA_DUNG_THAY_DOI`; `chongLan=True` 10/10 vòng |
| 3 trực tiếp+trực tiếp | `UC07_HaiGiaoTrucTiepHaiThietBiKhacNhauTranhMotSuatKhaDung_ChiMotThanhCong` | NV1/NV2 giao C1/C2 | 1 thành công; thua `409 SO_LUONG_KHA_DUNG_THAY_DOI` | 10/10 vòng: 1 `THANH_CONG`, 1 `409 SO_LUONG_KHA_DUNG_THAY_DOI`; `chongLan=True` 10/10 vòng |
| (việc 2) cùng SV | `UC07_HaiNvGiaoHaiLoaiChoCungSvVuotGioiHanTong_ChiMotThanhCong` | NV1/NV2 giao G1/H1 cho SV-D1 | 1 thành công; thua `422 VUOT_GIOI_HAN_THIET_BI` | 10/10 vòng: 1 `THANH_CONG`, 1 `422 VUOT_GIOI_HAN_THIET_BI`; `chongLan=True` 10/10 vòng |

## 3. Kết quả chạy thật
- `dotnet --version`: `9.0.321`
- `dotnet format backend\QuanLyMuonTra.sln --verify-no-changes --no-restore`: đạt (exit code 0).
- `dotnet build backend\QuanLyMuonTra.sln -c Release --nologo`: `0 Warning(s), 0 Error(s)`.
- UnitTests (`QuanLyMuonTra.UnitTests`): `Passed: 619, Failed: 0, Skipped: 0, Total: 619` (1 s).
- D21V (3 lần lặp vào `backend\TestResults\D21V\lan-1..3.log`):
  - Lần 1: `Passed: 4, Failed: 0, Skipped: 0` (2.4815 phút)
  - Lần 2: `Passed: 4, Failed: 0, Skipped: 0` (2.5381 phút)
  - Lần 3: `Passed: 4, Failed: 0, Skipped: 0` (2.4940 phút) *(chạy lại riêng sau khi lần chạy đầu tiên bị đụng 2 tiến trình song song trên cùng DB/file log)*
- Hồi quy 6b (`GiaoThietBi|DuyetTuChoiYeuCau|KhaDungVaKhoa|HetHanGiuCho`): `Passed: 84, Failed: 0, Skipped: 0, Total: 84` (10 m 12 s).
- Bất biến sau mỗi cuộc đua: khả dụng thô >= 0; SV <= giới hạn; <= 1 phiếu hiệu lực/thiết bị; trạng thái thiết bị khớp chi tiết phiếu.
- Số vòng có chồng thời gian: 10/10 mỗi ca ở cả 3 lần lặp đạt.
- DB: PostgreSQL test (Supabase) qua `ConnectionStrings:Test`.

## 4. Khoảng trống phát hiện và xử lý
- Không phát hiện lỗi mới trong 4 ca đã chạy.
- Chênh lệch tài liệu: KT 8.4/CV 8.2/API-Notes nêu `THIET_BI_DA_DUOC_GIAO` cho giao dịch thua khi cùng thiết bị; code trả `THIET_BI_KHONG_SAN_SANG` do khóa tư vấn tuần tự hóa trước (cả hai mã nằm trong OpenAPI `quayLapPhieuMuon`). Chờ nhóm xác nhận.
- `DF-D21-K-01`: không tái hiện tại commit `b4b9374` (`Select-String GetEnvironmentVariable` trong `backend\tests` không có kết quả).

## 5. Chưa kiểm chứng / BLOCKED
| Hạng mục | Lý do | Chờ ai |
|---|---|---|
| Bốn cặp còn lại (duyệt+giao trực tiếp, duyệt+bảo trì, cấp lượt+giao trực tiếp, duyệt+xóa) | Thuộc D22-V | Vương |
| Ngưng/thanh lý/đổi phòng-loại; hoàn tác nhật ký/outbox/ảnh | D22-V | Vương |
| Tải k6 NFR-03 | D25-D28 | Vương/Khôi |
| Tích hợp giao diện | Ngoài phạm vi | — |

## 6. OPEN
- Xác nhận của nhóm về mã lỗi lượt thua ở ca cùng thiết bị (`THIET_BI_KHONG_SAN_SANG` hiện tại so với `THIET_BI_DA_DUOC_GIAO` trong tài liệu).
- Số vòng = 10 mỗi ca là giả định triển khai (kế hoạch không quy định số vòng cứng).
