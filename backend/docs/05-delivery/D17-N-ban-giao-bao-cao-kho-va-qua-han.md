# D17-N — Báo cáo tình trạng kho và mượn quá hạn

## 1. Môi trường kiểm chứng
- Ngày chạy: 29/11/2026; .NET SDK: 9.0.321; CSDL: PostgreSQL test; baseline commit: `bd99f26`; giờ thực tế: <bạn điền số giờ thực tế>

## 2. Đã bàn giao
- `XemBaoCaoTinhTrangKhoHandler`, `XemBaoCaoQuaHanHandler`, DTO và `KetQuaBaoCao<T>` (tầng ứng dụng module BaoCao, chưa có endpoint, chưa đăng ký DI)
- Fixture `D17-N-du-lieu-thu-kho.sql`, `D17-N-du-lieu-thu-qua-han.sql`; test `BaoCaoTinhTrangKhoCsdlTests`, `BaoCaoQuaHanCsdlTests`
- Không đổi OpenAPI, schema, migration

## 3. Kết quả kiểm chứng
| Hạng mục | Lệnh/Bộ test | Kết quả |
|---|---|---|
| Build, format | `dotnet build -c Release`, `dotnet format --verify-no-changes` | `0 Warning(s)`, `0 Error(s)`; format đạt |
| Kho | `BaoCaoTinhTrangKhoCsdlTests` | `Passed: 4, Failed: 0, Skipped: 0` |
| Quá hạn | `BaoCaoQuaHanCsdlTests` | `Passed: 4, Failed: 0, Skipped: 0` |
| Oracle D12-N | `OracleBaoCaoTests` | `Passed: 4, Failed: 0, Skipped: 0` |

## 4. Quyết định áp dụng (chờ nhóm xác nhận)
- Đ1 (O4): báo cáo kho tính cả thiết bị `ngung_su_dung = true`
- Đ2: thứ tự dòng — kho: `tenLoai, tenPhong, maLoai, maPhong`; quá hạn: `ngayGioHenTra, maPhieu, maThietBi`
- Đ3: kiểm tra `denNgay < tuNgay` để D20-N

## 5. Chưa kiểm chứng / BLOCKED
| Hạng mục | Lý do | Chờ ai |
|---|---|---|
| `qtBaoCao` qua HTTP (`tinh-trang-kho`, `qua-han`); 400/401/403; policy `QuanTri` | Chưa có endpoint | Khôi |
| Đăng ký DI cho hai handler; nạp assembly BaoCao trong host | Chưa làm | Khôi / D20 |
| Luồng thật D11-V (giao → quá hạn → trả một phần) sinh dữ liệu cho báo cáo | Mới kiểm bằng fixture SQL | Vương, Lợi |
| `denNgay < tuNgay` → 400 | Để D20-N | Lợi |

## 6. OPEN
- O4 (Đ1) và thứ tự dòng (Đ2) cần nhóm xác nhận
