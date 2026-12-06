# D23-V — Bàn giao kiểm ảnh, xóa/ngưng sử dụng và lịch sử liên module

Người lập: Nguyễn Đại Vương · Ngày: 06/12/2026 · Giờ thực tế: ~0.5 giờ · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Chỉ bổ sung kiểm thử; không đổi mã production.
- Tệp: `D23VAnhSupport.cs`, `D23VAnhKhiTraTests.cs`, `D23VAnhChungTuLuongThatTests.cs`, `D23VLichSuPhiTests.cs`.
- Nhánh: `feature/image-decommission-history-verification` (tách từ `develop`). Commit: `e30ecdd`, `19ecc95`, `e6a58ce` (và commit tài liệu bàn giao này).

## 2. Yêu cầu → Test → Kết quả thực tế
| Yêu cầu | Test | Kết quả |
|---|---|---|
| Gắn ảnh `KHI_TRA` sai người tải / sai giai đoạn / đã gắn chi tiết khác → hoàn tác cả lô; nhiều thiết bị → gắn đúng chi tiết | `D23VAnhKhiTraTests` (4 test) | 4/4 Passed × 3 lần lặp (0 Failed, 0 Skipped), đã kiểm chứng trên PostgreSQL thật (Storage giả `AnhStorageGia`) |
| Luồng thật giao (`BAN_DAU`) → trả (`KHI_TRA`) → J9 chỉ dọn ảnh mồ côi >24h, giữ ảnh <24h và mọi ảnh chứng từ; đọc lại phiếu giữ đủ ảnh | `D23VAnhChungTuLuongThatTests.NFR07_GiaoRoiTra_AnhChungTuGanDungChiTietVaJ9ChiDonAnhMoCoQuaHan` | Passed × 3 lần lặp (0 Failed, 0 Skipped), đã kiểm chứng trên PostgreSQL thật (Storage giả `AnhStorageGia`) |
| Thử xóa thiết bị đã có phiếu (`409 DA_CO_LICH_SU_CHI_NGUNG_SU_DUNG`), ngưng thiết bị, đổi giá trị, đổi phí, ngưng loại → chứng từ, ảnh và lịch sử đọc lại của phiếu không đổi, J9 vẫn giữ ảnh | `D23VAnhChungTuLuongThatTests.NFR07_BR18_XoaNgungThietBiDaCoPhieuRoiDoiGiaTriPhiVaNgungLoai_AnhVaLichSuPhieuKhongDoi` | Passed × 3 lần lặp (0 Failed, 0 Skipped), đã kiểm chứng trên PostgreSQL thật (Storage giả `AnhStorageGia`) |
| Đổi phí loại, đổi giá trị thiết bị, ngưng loại → trả trễ & bộ tính phí dùng phí đã lưu lúc giao + giá trị hiện hành; biên bản đã lập không đổi dù đổi giá trị/phí tiếp | `D23VLichSuPhiTests` (1 test) | Passed × 3 lần lặp (0 Failed, 0 Skipped); hồi quy `TraThietBiLapBienBanThatTests` 8/8 Passed |
| Gắn `THIET_BI` và kiểm service ảnh | `ThietBiAnhCsdlTests`, `AnhServiceTests` | 30/30 Passed (0 Failed, 0 Skipped) |
| Giao có ảnh `BAN_DAU`, hoàn tác giao, trả có ảnh `KHI_TRA`, giao dịch trả | `HoanTacThatTests`, `TichHopThatDuyetGiaoTests`, `GhiKetQuaKiemTraTests`, `GhiKetQuaKiemTraGiaoDichTests` | 25/25 Passed (0 Failed, 0 Skipped) |
| J9 dọn ảnh mồ côi, xóa thiết bị có chứng từ, lịch sử/ảnh/báo cáo liên module | `DonAnhMoCoJobTests`, `D23NAnhJ9ChungTuThatTests`, `D23NLichSuAnhBaoCaoThatTests`, `XoaThietBiChungTuThatTests`, `ThietBiAnhCsdlTests` | 19/20 Passed, 1 Skipped (`UC12_J9_XoaObjectThatTrenSupabaseStorage` do không cấu hình `Supabase:*`) |

## 3. Kết quả chạy thật
- `dotnet --version`: `9.0.321`
- `dotnet build backend\QuanLyMuonTra.sln -c Release --nologo`: `0 Warning(s), 0 Error(s)`
- `dotnet format backend\QuanLyMuonTra.sln --verify-no-changes --no-restore`: exit code `0`
- `QuanLyMuonTra.UnitTests`: `Passed: 619, Failed: 0, Skipped: 0, Total: 619` (1 s)
- Lặp từng bộ mới (mỗi bộ 3 lần):
  - `D23VAnhKhiTraTests`: 3/3 lần `Passed: 4, Failed: 0, Skipped: 0` (22 s, 22 s, 24 s)
  - `D23VAnhChungTuLuongThatTests`: 3/3 lần `Passed: 2, Failed: 0, Skipped: 0` (41 s, 39 s, 39 s)
  - `D23VLichSuPhiTests`: 3/3 lần `Passed: 1, Failed: 0, Skipped: 0` (13 s, 14 s, 12 s) + `TraThietBiLapBienBanThatTests`: `Passed: 8, Failed: 0, Skipped: 0` (1 m 30 s)
- Chạy lại toàn bộ nhóm liên quan (sau Commit 3):
  - `FullyQualifiedName~D23V`: `Passed: 7, Failed: 0, Skipped: 0, Total: 7` (1 m 21 s)
  - `HoanTacThatTests|TichHopThatDuyetGiaoTests|GhiKetQuaKiemTraTests|GhiKetQuaKiemTraGiaoDichTests`: `Passed: 25, Failed: 0, Skipped: 0, Total: 25` (1 m 43 s)
  - `DonAnhMoCoJobTests|D23NAnhJ9ChungTuThatTests|D23NLichSuAnhBaoCaoThatTests|XoaThietBiChungTuThatTests|ThietBiAnhCsdlTests`: `Passed: 19, Failed: 0, Skipped: 1, Total: 20` (3 m 2 s)
- DB: PostgreSQL test thật qua `ConnectionStrings:Test`.

## 4. Lỗi phát hiện
Không phát hiện lỗi mới.

## 5. Chưa kiểm chứng / BLOCKED / OPEN
- Storage thật: các test mới dùng Storage giả (`AnhStorageGia`); Storage thật đã có ở D23-K (4 test) — dẫn chiếu, không tự xác nhận lại.
- Xóa/ngưng thiết bị có biên bản, bảo trì, thanh lý: dẫn chiếu D22-N (`XoaThietBiChungTuThatTests`) và D23-N; D23-V chỉ bổ sung nhóm phiếu mượn và bộ tính phí.
- Kiểm qua HTTP: chưa (handler mức tích hợp).
- Toàn bộ IntegrationTests: chưa chạy toàn bộ (chỉ các nhóm liên quan).
- OPEN: NFR-07 còn "Bản nháp" trong SRS (thuộc quyết định của nhóm/G7); các OPEN kế thừa (mã lỗi `THIET_BI_DA_DUOC_GIAO`, `DF-D22-K-01`).
