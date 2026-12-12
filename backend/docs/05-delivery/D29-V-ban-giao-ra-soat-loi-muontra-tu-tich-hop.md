# D29-V — Bàn giao rà soát lỗi MuonTra từ tích hợp

Người lập: Nguyễn Đại Vương · Ngày: 11/12/2026 · Giờ thực tế: 2 giờ · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Đã làm:
  - Phân loại lỗi từ D28-V (và rà các bàn giao D26–D28 hiện có trong repo: D28-K, D28-N): ghi nhận NFR-03 (FAIL hạ tầng), K-136 (OPEN chờ nhóm).
  - Build Release, kiểm tra định dạng (`dotnet format --verify-no-changes`) và chạy lại toàn bộ test MuonTra (đơn vị, tích hợp) trên `develop` tại `49aa3be`.
  - Rà truy vết lỗi đã đóng (`V27-1`), mục còn mở (`NFR-03`, `K-136`) và bộ dữ liệu thử MuonTra (`17/17` tệp `.sql`, ca bám quyết định G2/G7).
- Không đổi: mã production, `openapi.yaml`, `schema.sql`, migration, `Program.cs`, `render.yaml`.
- Nhánh: `feature/integration-bug-review-and-traceability` (tách từ `develop` tại `49aa3be`).

## 2. Phân loại lỗi
| Mã | Mô tả | Nhóm | Quyết định | Trạng thái |
|---|---|---|---|---|
| NFR-03 | p95 vượt 1500 ms ở 6/6 ngưỡng (D28-V mục 4) | Hiệu năng/hạ tầng | Không sửa mã (D26-V 4.3, K-120); đề xuất cache hiển thị chưa được duyệt | FAIL |
| K-136 | Nhóm thiếu quy định mượn chung → 500 ở 5 handler MuonTra | Chính sách/hợp đồng | Chờ nhóm quyết định (K-135, K-136; hiện chưa chốt) | OPEN |

E2E-1 (11/11) và E2E-2 (12/12) PASS theo D28-V mục 5; D28-N không phát sinh lỗi thuộc 4 module cần sửa mã; không phát sinh lỗi chức năng MuonTra.

## 3. Kết quả chạy lại
| Hạng mục | Lệnh | Kết quả |
|---|---|---|
| Định dạng | `dotnet format --verify-no-changes --no-restore` | Đạt (0 thay đổi) |
| Build Release | `dotnet build -c Release --no-restore` | Build succeeded (0 Warning(s), 0 Error(s)) |
| Test đơn vị MuonTra | filter `QuanLyMuonTra.UnitTests.MuonTra` | Passed 221 / Failed 0 / Skipped 0 |
| Test tích hợp MuonTra | filter `QuanLyMuonTra.IntegrationTests.MuonTra` | Passed 366 / Failed 0 / Skipped 0 (CSDL test: Supabase #1) |

## 4. Truy vết
| Mã | Mã nguồn | Test | Bằng chứng | Trạng thái |
|---|---|---|---|---|
| V27-1 | `Domain/PhieuMuon.cs` (`GhiKetQuaKiemTra`) | `D27VHopDongJsonHttpTests` | `git log -S` có ở `develop` (`a0ce469`): có; có ở `main` (`a0ce469`): có; 366/366 test tích hợp MuonTra Passed | Đóng |
| NFR-03 | Không đổi | `tests/load/nfr03-tai-100vu.js` | D28-V mục 4 | FAIL |
| K-136 | 5 handler (`GuiYeuCauMuon`, `KiemTraPhieuYeuCauMuon`, `DuyetPhieuYeuCauMuon`, `KiemTraNguonGiao`, `GiaoThietBi`) | Chưa có | D28-K 4.10 | OPEN |

## 5. Bộ dữ liệu
- Tệp `*.sql` MuonTra: 17/17 có trong `csproj` (`TrongCsproj = True`) và được test sử dụng (`SoTepTestDungDen >= 1`).
- Ca bám G2 (exact-match): `D20VQuanSatG2HttpTests.cs`, `D27VHopDongJsonHttpTests.cs`, `GiaoThietBiTests.cs`; ca bám G7 (giờ quầy): `GiaoThietBiTests.cs`.
- Quyết định mới làm đổi kết quả mong đợi: không có.
- `gio_dong_cua` trên Supabase #2: chưa kiểm chứng trực tiếp bằng tài khoản QT ở D29-V (D28-V mục 5 đã ghi nhận khôi phục về `17:00:00` sau E2E-2).

## 6. Chưa kiểm chứng / BLOCKED / OPEN
- K-136: OPEN chờ nhóm (hiện chưa chốt).
- NFR-03: FAIL, cần quyết định nhóm về hạ tầng/đề xuất cache.
- Lỗi từ D28-L / D28-T: chưa nhận được (chưa có tệp bàn giao D28-L/D28-T trong repo).
- `gio_dong_cua` trên Supabase #2: chưa kiểm chứng trực tiếp qua tài khoản QT.
- Test bị Skipped: không có (0 ở cả đơn vị và tích hợp MuonTra).
