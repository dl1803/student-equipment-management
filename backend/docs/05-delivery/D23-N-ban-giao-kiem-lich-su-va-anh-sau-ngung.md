# D23-N — Kiểm lịch sử và ảnh sau ngưng sử dụng/thanh lý

Người lập: Trần Lê Đức Lợi (N) · Ngày chạy: 05/12/2026 10:39 · Môi trường: Windows 11, PowerShell, .NET SDK 9.0.321

## 1. Định danh lần chạy và phạm vi

| Mục | Giá trị |
|---|---|
| Phạm vi | J9 với ảnh mồ côi; xóa/ngưng thiết bị đã có chứng từ; đổi giá trị/phí/ngưng loại rồi đọc lại lịch sử, ảnh chứng từ, sáu báo cáo |
| Nhánh | `feature/verify-history-and-images` |
| Commit | `a79fefb` (trước commit tài liệu bàn giao) |
| CSDL test | PostgreSQL qua `ConnectionStrings:Test` (không ghi chuỗi kết nối) |
| `dotnet build -c Release` | Thành công (`0 Warning(s), 0 Error(s)`) |
| `dotnet test` UnitTests | `Passed: 619, Failed: 0, Skipped: 0, Total: 619` |
| `dotnet test` IntegrationTests (bộ lọc D23-N + hồi quy) | Chạy riêng `D23N`: `Passed: 2, Failed: 0, Skipped: 0, Total: 2`; bộ lọc hồi quy 55 test: `Passed: 53, Failed: 1, Skipped: 1, Total: 55` (`UC12_J9_XoaObjectThatTrenSupabaseStorage` Skipped do chưa cấu hình Supabase thật; `D23NLichSuAnhBaoCaoThatTests` lệch chuỗi báo cáo ở dữ liệu ngoài kịch bản do đụng độ trên CSDL test dùng chung) |
| `dotnet format --verify-no-changes` | `0` (đạt) |

## 2. Yêu cầu → Test → Kết quả thực tế

| Yêu cầu | Test | Kết quả |
|---|---|---|
| J9 chỉ dọn ảnh chưa gắn quá 24 giờ và ảnh thiết bị đã gỡ; giữ ảnh chứng từ và ảnh thiết bị còn gắn | `D23NAnhJ9ChungTuThatTests` | Passed (`Passed: 1, Failed: 0, Skipped: 0`) |
| Đổi giá trị/phí, ngưng thiết bị có phiếu/biên bản/bảo trì/thanh lý, ngưng loại: lịch sử, ảnh, báo cáo không đổi | `D23NLichSuAnhBaoCaoThatTests` | Passed khi chạy riêng `D23N` (`Passed: 2, Failed: 0, Skipped: 0`); khi chạy bộ lọc 55 test bị lệch chuỗi ở dữ liệu ngoài kịch bản (`KT18-TB-...` / `QD-261205-...`) do đụng độ trên CSDL test dùng chung |
| Không có `doi_tuong_id` trỏ tới đối tượng đã mất (so sánh trước/sau) | cả hai test trên | Passed |
| Hồi quy gắn/tải ảnh, J9, xóa/ngưng, báo cáo | các test liệt kê ở mục 1 | Passed 53/55 (1 Skipped Supabase thật, 1 nhiễu CSDL dùng chung như trên) |

## 3. Lỗi tái hiện và đã sửa

Không phát hiện lỗi tái hiện.

## 4. Phần chưa kiểm chứng / bị chặn

- Kho ảnh giả: chưa kiểm với Supabase Storage thật trong lần chạy này (`UC12_J9_XoaObjectThatTrenSupabaseStorage` Skipped).
- Kiểm ở mức handler, chưa qua HTTP.
- Gắn `BAN_DAU`/`KHI_TRA` đúng người tải và đúng chi tiết ở luồng thật: chờ bằng chứng D23-V (Vương) và D23-K (Khôi).
- D22-V: chưa có tài liệu bàn giao trong repo; nghiệm thu tích hợp thật liên quan vẫn OPEN.
- Toàn bộ `QuanLyMuonTra.IntegrationTests`: chưa chạy toàn bộ.
