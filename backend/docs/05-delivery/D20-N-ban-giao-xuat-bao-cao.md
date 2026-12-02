# D20-N — Xuất đủ sáu báo cáo ở JSON, XLSX và CSV

## 1. Môi trường kiểm chứng
- Ngày chạy: 02/12/2026; .NET SDK: 9.0.321; CSDL: PostgreSQL test (`ConnectionStrings:Test`); baseline commit: `1c424ee`
- ClosedXML: 0.105.1

## 2. Đã bàn giao
- `XuatBaoCaoHandler.XuLyAsync(string? loai, string? dinhDang, string? tuNgay, string? denNgay, CancellationToken ct)` trả `KetQuaXuatBaoCao(KieuNoiDung, NoiDung)`; lỗi đầu vào ném `LoiNghiepVuException`
- `ThamSoXuatBaoCao`, `LoaiBaoCao`, `DinhDangBaoCao`, `BangCotBaoCao`, `GhiJsonBaoCao`, `GhiCsvBaoCao`, `GhiXlsxBaoCao`, `DinhDangGiaTri`
- `AddBaoCaoModule()` (đăng ký sáu handler `XemBaoCao…` và `XuatBaoCaoHandler`); chưa gọi trong `Program.cs`
- Test: `ThamSoXuatBaoCaoTests`, `XuatBaoCaoDinhDangTests`, `XuatBaoCaoCsdlTests`; không đổi OpenAPI, schema, migration

## 3. Kết quả kiểm chứng
| Hạng mục | Lệnh/Bộ test | Kết quả |
|---|---|---|
| Build, format | `dotnet build -c Release`, `dotnet format --verify-no-changes` | `0 Warning(s)`, `0 Error(s)`, format đạt |
| Tham số | `ThamSoXuatBaoCaoTests` | Passed: 27, Failed: 0, Skipped: 0 (Total: 27) |
| Bộ ghi + bảng cột | `XuatBaoCaoDinhDangTests` | Passed: 8, Failed: 0, Skipped: 0 (Total: 8) |
| 18 kết quả trên PostgreSQL | `XuatBaoCaoCsdlTests` (log `d20n-xuat-bao-cao.trx`) | Passed: 6, Failed: 0, Skipped: 0 (Total: 6) |
| Toàn bộ BaoCao | `FullyQualifiedName~BaoCao` (log `d20n-baocao.trx`) | Passed: 75, Failed: 0, Skipped: 0 (Total: 75) |

## 4. Quyết định áp dụng (Khôi xác nhận)
- Đ1: ngày giờ ISO 8601 UTC `…Z` (giữ phần lẻ giây), ngày `yyyy-MM-dd`, ở cả ba định dạng
- Đ2: CSV UTF-8 có BOM, dấu phẩy, CRLF
- Đ3: `loai` lạ 404 `KHONG_TIM_THAY`; `dinhDang`/ngày sai 400 `DU_LIEU_KHONG_HOP_LE`; thứ tự kiểm loai → dinhDang → tuNgay → denNgay → thứ tự ngày
- Đ4: `tinh-trang-kho` vẫn kiểm ngày (400), bỏ qua lọc, `tuNgay`/`denNgay` JSON là `null`
- Đ5: ClosedXML bản 0.105.1

## 5. Chưa kiểm chứng / BLOCKED
| Hạng mục | Lý do | Chờ ai |
|---|---|---|
| `qtBaoCao` qua HTTP: Content-Type thật, 401/403, policy `QuanTri`, route `{loai}` | Chưa có endpoint | Khôi |
| Gọi `AddBaoCaoModule()` trong `Program.cs`; manifest `CHUA_CAI` → `DA_CAI` | Việc của Khôi | Khôi |
| Báo cáo trên dữ liệu sinh từ luồng thật | Mới kiểm bằng fixture SQL | Lợi (D21-N), Vương, Khôi |
| Hiệu năng, bộ nhớ khi xuất báo cáo lớn | Ngoài phạm vi D20 | D26-N |

## 6. OPEN
- CSV Formula Injection: đã xử lý thêm tiền tố `'` cho chuỗi bắt đầu bằng `=`, `+`, `-`, `@`, `\t`, `\r` trong `GhiCsvBaoCao`; XLSX không bị ảnh hưởng do `ClosedXML` ghi chuỗi dưới dạng `XLDataType.Text`
- Ô văn bản vượt giới hạn Excel làm xuất XLSX thất bại (không cắt dữ liệu)
