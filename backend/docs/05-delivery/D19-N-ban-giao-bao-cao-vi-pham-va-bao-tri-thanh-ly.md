# D19-N — Báo cáo vi phạm và lịch sử bảo trì/thanh lý

## 1. Môi trường kiểm chứng
- Ngày chạy: 01/12/2026; .NET SDK: 9.0.321; CSDL: PostgreSQL test; baseline commit: `6a2857b`; giờ thực tế: 3 giờ

## 2. Đã bàn giao
- `XemBaoCaoViPhamSinhVienHandler`, `XemBaoCaoBaoTriThanhLyHandler`, `DongBaoCaoViPhamSinhVienDto`, `DongBaoCaoBaoTriThanhLyDto` (tầng ứng dụng module BaoCao, chưa có endpoint, chưa đăng ký DI)
- Fixture `D19-N-du-lieu-thu-vi-pham.sql`, `D19-N-du-lieu-thu-bao-tri.sql`; test `BaoCaoViPhamSinhVienCsdlTests`, `BaoCaoBaoTriThanhLyCsdlTests`
- Không đổi OpenAPI, schema, migration

## 3. Kết quả kiểm chứng
| Hạng mục | Lệnh/Bộ test | Kết quả |
|---|---|---|
| Build, format | `dotnet build -c Release`, `dotnet format --verify-no-changes` | 0 Warning(s), 0 Error(s); format đạt |
| Vi phạm theo SV | `BaoCaoViPhamSinhVienCsdlTests` | Passed: 6, Failed: 0, Skipped: 0 |
| Bảo trì/thanh lý | `BaoCaoBaoTriThanhLyCsdlTests` | Passed: 6, Failed: 0, Skipped: 0 |
| Toàn bộ BaoCao | `FullyQualifiedName~BaoCao` | Passed: 34, Failed: 0, Skipped: 0 |

## 4. Quyết định áp dụng
- Đ1 (chờ nhóm xác nhận): `vi-pham-sinh-vien` chỉ gồm SV có vi phạm trong kỳ, sắp theo `maSV`
- Đ2 (chờ nhóm xác nhận): `bao-tri-thanh-ly` xếp `BAO_TRI` trước `THANH_LY`; bảo trì theo `ngayLap, maThietBi`; thanh lý theo `ngayThanhLy, maQuyetDinh, maThietBi`
- Đ3: tên thiết bị/phòng/SV/lớp lấy từ danh mục hiện tại
- Đ4: biên bản `DA_HUY` vẫn được đếm vì hủy biên bản không xóa dòng `vi_pham`
- Đ5: lọc theo ngày lịch `Asia/Ho_Chi_Minh`, gồm hai đầu; `ngayThanhLy` so sánh trực tiếp kiểu `date`
- Đ6: `denNgay < tuNgay` → 400 để D20-N
- Đ7: bảo trì của thiết bị về sau bị thanh lý vẫn hiện ở nhóm `BAO_TRI`

## 5. Chưa kiểm chứng / BLOCKED
| Hạng mục | Lý do | Chờ ai |
|---|---|---|
| `qtBaoCao` qua HTTP cho `vi-pham-sinh-vien`, `bao-tri-thanh-ly`; 400/401/403; policy `QuanTri` | Chưa có endpoint | Khôi |
| Đăng ký DI cho hai handler mới | Chưa làm | Khôi / D20 |
| Báo cáo trên dữ liệu sinh từ luồng thật (biên bản, vi phạm không đến nhận, bảo trì, thanh lý) | Chưa có bằng chứng D18-K; hiện chỉ kiểm bằng fixture SQL | Khôi (D18-K), Lợi (D21-N) |
| `denNgay < tuNgay` → 400 | Để D20-N | Lợi |

## 6. OPEN
- Đ1, Đ2 cần nhóm xác nhận thứ tự dòng
