# D19-V — Bàn giao tích hợp hết hạn giữ chỗ và vi phạm trong cùng giao dịch

Người lập: Nguyễn Đại Vương · Ngày: 02/12/2026 · Giờ thực tế: ~1 giờ 50 phút · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Chỉ bổ sung kiểm thử; không đổi mã production, OpenAPI, schema, migration, manifest, `Program.cs`, dữ liệu thử D18-V.
- Ngoài ra có sửa đồng bộ 3 tệp HTTP test `MuonTra` (`GiaoThietBiHttpTests.cs`, `DuyetTuChoiYeuCauHttpTests.cs`, `KiemTraThietBiGiaoHttpTests.cs`) sang dùng `KetNoiKiemThu.LayChuoiKetNoi()` thay cho kiểm tra biến môi trường `ConnectionStrings__Test` để chạy được với `user-secrets`.
- Tệp mới: `HetHanGiuChoRuntimeThatTests.cs` (1 test), `HetHanGiuChoHoanTacTests.cs` (3 test), `HetHanGiuChoDoiChieuViPhamTests.cs` (1 test) trong `backend/tests/QuanLyMuonTra.IntegrationTests/MuonTra/`.
- Nhánh: `feature/hold-expiry-violation-integration` (tách từ `develop` tại `28b7ef2`). Commit: `e22d509`, `888ddf6`, `f5f62b7`, `fdac7f6` và commit bàn giao này.

## 2. Bằng chứng theo yêu cầu kế hoạch
| Yêu cầu | Test | Mức kiểm chứng |
|---|---|---|
| J4 nối bộ phát/bộ nhận vi phạm/outbox/C9 thật | `UC10_UC17_J4_RuntimeDungBoPhatBoNhanViPhamVaCapLuotThat` | Host thật, kiểm kiểu đăng ký DI (không cần DB) |
| Ép lỗi sau khi ghi vi phạm | `UC17_J4_LoiSauKhiGhiViPham_HoanTacNguonViPhamNhatKyVaChayLaiChiMotViPham` | PostgreSQL thật, fault-injection thêm bộ nhận |
| Ép lỗi sau cấp lượt (đã ghi thông báo) | `UC10_J4_LoiSauKhiCapLuot_HoanTacNguoiKeSoThuTuThongBaoViPhamVaNhatKy` | PostgreSQL thật, bọc `FifoService` thật |
| Ép lỗi outbox | `UC10_J4_OutboxLoiKhiGhiThongBaoNguoiKe_HoanTacNguonNguoiKeViPhamVaNhatKy` | PostgreSQL thật, bọc `ThongBaoOutbox` thật |
| Đồng thời với giao, rời, chuyển lượt, hai J4; một vi phạm/nguồn | `UC10_UC17_J4CungGiaoRoiChuyenLuotThuCong_MoiNguonDungMotViPhamHoacKhongCo` | PostgreSQL thật, barrier 5 bên, 3 vòng |
| `DA_NHAN`/`DA_HUY` không bị phạt; không cần J6 | phép đối chiếu `DemNguonSaiQuyTacAsync`; J4 không tham chiếu BaoTri | PostgreSQL thật / đọc code |

## 3. Kết quả chạy thật
- `dotnet --version`: `9.0.321`; format: `dotnet format --verify-no-changes --no-restore` exit code `0`; build Release: `0 Warning(s), 0 Error(s)`.
- Baseline (trước khi thêm 5 test D19-V, sau khi sửa 3 tệp HTTP test):
  - Unit: `Failed: 0, Passed: 619, Skipped: 0, Total: 619, Duration: 3 s`
  - Integration: `Failed: 1, Passed: 929, Skipped: 7, Total: 937, Duration: 32 m 31 s` (1 ca fail pre-existing ngoài phạm vi: `AppDbContextTests.AppDbContext_NapCauHinhTuAssemblyVaDocDuocSeedThat`, `Expected: 3, Actual: 4`; 7 ca Skipped: `SupabaseAnhStorageThatTests` ×2, `GuiEmailJobTests.UC17_J7_EmailThat_*` ×2, `DonAnhMoCoJobTests.UC12_J9_XoaObjectThatTrenSupabaseStorage` ×1, `MigrationBundleTests` ×2)
  - Nhóm `HetHanGiuCho`: `Failed: 0, Passed: 13, Skipped: 0, Total: 13, Duration: 7 m 48 s`
- Sau khi xong:
  - Unit: `Failed: 0, Passed: 619, Skipped: 0, Total: 619, Duration: 1 s`
  - Integration: `Failed: 1, Passed: 934, Skipped: 7, Total: 942, Duration: 34 m 25 s` (tăng đúng `+5 Passed`; vẫn chỉ 1 ca fail pre-existing `AppDbContextTests.AppDbContext_NapCauHinhTuAssemblyVaDocDuocSeedThat` và 7 ca Skipped như baseline)
  - Nhóm `HetHanGiuCho`: `Failed: 0, Passed: 18, Skipped: 0, Total: 18, Duration: 10 m 11 s`
- Test đồng thời chạy `3` lần liên tiếp: `3/3` Passed (`Duration: 50 s`, `50 s`, `49 s`; `0` fail).
- DB: PostgreSQL test (Supabase) qua `ConnectionStrings:Test` (`dotnet user-secrets`).

## 4. Chưa kiểm chứng / BLOCKED
- Scheduler thật (`BoChayLich` tick liên tục, khóa cấp job), hai tiến trình OS thật, khởi động lại thật: chưa (NFR-08, D24-V, UAT D32). "Hai instance" trong test là hai Host cùng tiến trình dùng chung DB.
- Email thật cho thông báo người kế (J7): chưa (D20-K). D19-V chỉ kiểm dòng outbox được ghi/hoàn tác.
- HTTP với JWT thật: chưa (D21-K/D28-V).
- Ma trận NFR-06 đầy đủ và deadlock có chủ đích: D21-V/D22-V.
- Test đồng thời để lại dòng `nhat_ky_he_thong` (append-only, K-1 OPEN).
- D13-V, D15-V, D16-V, D17-V, D18-V: đã merge vào `develop` (baseline `28b7ef2`).
- OPEN: D18-Q1 (`<=` vs `<`), D18-Q5/K-75, K-73/K-74, G1, G2.

## 5. Hạn chế đã biết
- Baseline lần chạy đầu tiên trước khi dọn DB test bị fail 9/13 ca `HetHanGiuCho` (`pk_nhom_sinh_vien` trùng khóa và `40P01: deadlock detected`) do đụng trên DB test dùng chung; sau khi kiểm tra lại sạch dữ liệu `D18V-*` và chạy tuần tự không có tiến trình khác xen vào thì đạt `13/13` và sau D19-V đạt `18/18`.
- `AppDbContextTests.AppDbContext_NapCauHinhTuAssemblyVaDocDuocSeedThat` fail pre-existing (`Expected: 3, Actual: 4`) trên DB test dùng chung, không thuộc phạm vi D19-V.
