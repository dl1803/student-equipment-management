# D19-K — Tích hợp trả thiết bị, lập biên bản và mở khóa

Người lập: Đinh Nhật Khôi · Ngày lập: 2026-12-01 · Trạng thái: bàn giao nội bộ nhóm

## 1. Môi trường kiểm chứng
- Ngày chạy: 2026-12-01; .NET SDK: 10.0.401; CSDL: PostgreSQL thật qua `ConnectionStrings:Test`; baseline commit: `6a2857b`

## 2. Đã bàn giao
- `ViPham/TraThietBiLapBienBanThatTests` (8 test), `ViPham/DiRuntimeViPhamKhongBanGiaTests` (1 test)
- Quyết định K-79…K-83 trong `C0-decision-register.md`
- Không đổi mã production, `openapi.yaml`, `C0-manifest-operation.csv`

## 3. Kết quả kiểm chứng
| Hạng mục | Lệnh/Bộ test | Kết quả |
|---|---|---|
| Build, format | `dotnet build QuanLyMuonTra.sln -c Release`, `dotnet format QuanLyMuonTra.sln --verify-no-changes` | 0 Warning, 0 Error; format exit code 0 |
| Unit tests | `QuanLyMuonTra.UnitTests` | 619 Passed / 0 Failed / 0 Skipped |
| Ca chuẩn 240.000, báo mất quá 30 ngày, điều chỉnh + hủy | `TraThietBiLapBienBanThatTests` (3 test Phần 1) | 3 Passed / 0 Failed / 0 Skipped |
| Điều kiện mở khóa (hai phòng, quá hạn còn thiếu, chưa đến hạn, cấm dài hạn) | 4 test Phần 2 | 4 Passed / 0 Failed / 0 Skipped |
| Hoàn tác đồng bộ | 1 test Phần 3 | 1 Passed / 0 Failed / 0 Skipped |
| Runtime không dùng bản giả | `DiRuntimeViPhamKhongBanGiaTests` | 1 Passed / 0 Failed / 0 Skipped |
| Hồi quy | `ViPham`, `GhiKetQuaKiemTra*`, `TraTungPhanBonKetQua*`, `PortGhiNhanMat*`, `ManifestOperationTests` (`-- xUnit.ParallelizeTestCollections=false`) | 175 Passed / 0 Failed / 0 Skipped (riêng `TraTungPhanBonKetQuaTests`: 5 Passed / 0 Failed / 0 Skipped) |

## 4. Chưa kiểm chứng / BLOCKED
| Hạng mục | Lý do | Chờ ai |
|---|---|---|
| POST 200 qua HTTP với JWT NV thật cho nhận trả và ViPham | Thuộc ma trận quyền D21-K / D28-V | Khôi/Vương |
| Tương tranh có barrier giữa nhận trả và lập biên bản/giao trực tiếp | D21-V / D22-V | Vương |
| J2 (`DANG_MUON → QUA_HAN`) và J2 phối hợp J3 | J2 thuộc D17-V, chưa có; phiếu `QUA_HAN` trong test đặt bằng SQL (K-81) | Vương |
| Email thật cho thông báo biên bản | D20-K | Khôi |
| Review/CI của D13-V, D15-V, D16-V | Chưa xác minh | Vương/nhóm |

## 5. OPEN
- K-79…K-83 chờ nhóm xác nhận
- Dữ liệu commit trong test hoàn tác đã tách riêng sang `D19-SV-HOANTAC` / `D19-TB-T*` / `PM-261126-919001` / `NvD19` và chỉ dọn dữ liệu nghiệp vụ động (giữ nền không xóa `nguoi_dung_he_thong` và `sinh_vien` theo K-76)
- G1, G2 vẫn OPEN theo kế hoạch (không ảnh hưởng D19-K)

