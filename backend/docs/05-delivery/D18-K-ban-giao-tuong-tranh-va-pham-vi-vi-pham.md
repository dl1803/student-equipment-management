# D18-K — Kiểm tương tranh và phạm vi quyền của ViPham

Người lập: Đinh Nhật Khôi · Ngày lập: 2026-11-30 · Trạng thái: bàn giao nội bộ nhóm

## 1. Môi trường kiểm chứng
- Ngày chạy: 2026-11-30; .NET SDK: `9.0.305`; CSDL: PostgreSQL thật qua `ConnectionStrings:Test` (user secrets); baseline commit: `af88ad3`

## 2. Đã bàn giao
- `ViPhamTichHopDuLieu`, `ViPhamTichHopMoiTruong` (dữ liệu commit thật, host thật, barrier)
- `ViPhamTuongTranhTests` (7 test), `ViPhamPhamViHttpTests` (6 test)
- Quyết định K-76…K-78 trong `C0-decision-register.md`

## 3. Kết quả kiểm chứng
| Hạng mục | Lệnh/Bộ test | Kết quả |
|---|---|---|
| Build, format | `dotnet build QuanLyMuonTra.sln -c Release`, `dotnet format QuanLyMuonTra.sln --verify-no-changes` | 0 Warning, 0 Error; format sạch (exit code 0) |
| Unit / Architecture tests | `QuanLyMuonTra.UnitTests`, `QuanLyMuonTra.ArchitectureTests` | UnitTests: 619 Passed, 0 Failed, 0 Skipped; ArchitectureTests: `No test is available` |
| Tương tranh ViPham | `ViPhamTuongTranhTests` (5 vòng/ca) | 7 Passed, 0 Failed, 0 Skipped |
| Phạm vi + hợp đồng HTTP | `ViPhamPhamViHttpTests` | 6 Passed, 0 Failed, 0 Skipped |
| Hồi quy D16-K/D17-K + Manifest | `QuanLyMuonTra.IntegrationTests.ViPham` + `ManifestOperationTests` | 121 Passed, 0 Failed, 0 Skipped (gồm 106 test ViPham nền, 7 tương tranh, 6 HTTP phạm vi, 2 Manifest) |
| Baseline D16-V | `GhiKetQuaKiemTra*` | 34 Passed, 0 Failed, 0 Skipped (chạy ở baseline; chưa có file bàn giao D16-V) |

## 4. Chưa kiểm chứng / BLOCKED
| Hạng mục | Lý do | Chờ ai |
|---|---|---|
| Tương tranh trên phiếu do luồng nhận trả thật (V16) tạo ra | D18-K dùng phiếu seed; tích hợp thật thuộc D19-K | Vương/Khôi (D19-K) |
| Báo mất quá 30 ngày, ca chuẩn 240.000 đ, MAT qua port | Thuộc D19-K | Khôi |
| J2 (QUA_HAN) thật phối hợp J3 | J2 thuộc D17-V, chưa có | Vương |

## 5. OPEN
- K-76…K-78 chờ nhóm xác nhận
- D16-V chưa có file bàn giao nghiệm thu trong `backend/docs/05-delivery/`
