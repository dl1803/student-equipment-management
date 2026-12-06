# D18-N — Báo cáo hư hỏng/mất và tần suất mượn

## 1. Môi trường kiểm chứng
- Ngày chạy: 29/11/2026; .NET SDK: 9.0.321; CSDL: PostgreSQL test; baseline commit: `6627d6e`; giờ thực tế: 2.0 giờ

## 2. Đã bàn giao
- `XemBaoCaoHuHongMatHandler`, `XemBaoCaoTanSuatMuonHandler`, `DongBaoCaoHuHongMatDto`, `DongBaoCaoTanSuatMuonDto` (tầng ứng dụng module BaoCao, chưa có endpoint, chưa đăng ký DI)
- Fixture `D18-N-du-lieu-thu.sql`; test `BaoCaoHuHongMatCsdlTests`, `BaoCaoTanSuatMuonCsdlTests`
- Không đổi OpenAPI, schema, migration

## 3. Kết quả kiểm chứng
| Hạng mục | Lệnh/Bộ test | Kết quả |
|---|---|---|
| Build, format | `dotnet build -c Release`, `dotnet format --verify-no-changes` | `0 Warning(s)`, `0 Error(s)`; format đạt |
| Hư hỏng/mất | `BaoCaoHuHongMatCsdlTests` | `Passed: 6, Failed: 0, Skipped: 0` |
| Tần suất | `BaoCaoTanSuatMuonCsdlTests` | `Passed: 4, Failed: 0, Skipped: 0` |
| Toàn bộ BaoCao | `FullyQualifiedName~BaoCao` | `Passed: 22, Failed: 0, Skipped: 0` |

## 4. Quyết định áp dụng
- Đ1 (đã chốt): `maBienBan` bỏ qua biên bản `DA_HUY`, rỗng nếu không còn biên bản hiệu lực
- Đ2 (đã chốt): `tan-suat-muon` sắp theo `tenLoai, maLoai`
- Đ3 (chờ nhóm xác nhận): `hu-hong-mat` sắp theo `ngayGioMuon, maPhieu, maThietBi`
- Đ4: nối biên bản theo loại vi phạm (`MAT` → `MAT`; `HU_HONG`/`THIEU_PHU_KIEN` → `HU_HONG`)
- Đ5: tên thiết bị/loại/phòng lấy từ danh mục hiện tại
- Đ6: tần suất đếm mọi chi tiết phiếu trong kỳ, tính cả loại ngưng sử dụng
- Đ7: `denNgay < tuNgay` → 400 để D20-N

## 5. Chưa kiểm chứng / BLOCKED
| Hạng mục | Lý do | Chờ ai |
|---|---|---|
| `qtBaoCao` qua HTTP (`hu-hong-mat`, `tan-suat-muon`); 400/401/403; policy `QuanTri` | Chưa có endpoint | Khôi |
| Đăng ký DI cho các handler BaoCao | Chưa làm | Khôi / D20 |
| Báo cáo trên dữ liệu sinh từ luồng nhận trả thật (bốn kết quả) | Chưa có bằng chứng D16-V; hiện mới kiểm bằng fixture SQL | Vương, Lợi (D21-N) |
| `denNgay < tuNgay` → 400 | Để D20-N | Lợi |

## 6. OPEN
- Đ3 và Đ5, Đ6 cần nhóm xác nhận
