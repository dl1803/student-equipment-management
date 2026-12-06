# D24-N — Kiểm hồ sơ bảo trì sau tải lại và nhắc đến hạn

Người lập: Trần Lê Đức Lợi (N) · Ngày chạy: 06/12/2026 10:04 · Môi trường: Windows 11, PowerShell, .NET SDK 9.0.321

## 1. Định danh lần chạy và phạm vi

| Mục | Giá trị |
|---|---|
| Phạm vi | Phần độc lập của D24-N: bổ sung test J6 (lần sửa chữa không đổi mốc định kỳ, bảo trì định kỳ gần nhất đổi mốc); kiểm HTTP `BaoTri` (quyền phòng, xung đột 409, hoàn thành hồ sơ) trên host thật và DB test |
| Nhánh | `feature/verify-maintenance-and-reminders` |
| Commit | `c6b7eb1` (trước commit tài liệu bàn giao) |
| CSDL test | PostgreSQL qua `ConnectionStrings:Test` (không ghi chuỗi kết nối) |
| `dotnet build -c Release` | Thành công (`0 Warning(s), 0 Error(s)`) |
| `dotnet test` UnitTests | `Passed: 619, Failed: 0, Skipped: 0, Total: 619` |
| `dotnet test` IntegrationTests (lọc `BaoTri`) | `Passed: 67, Failed: 0, Skipped: 0, Total: 67` (log cục bộ `TestResults/D24-N-bao-tri.trx`) |
| `dotnet format --verify-no-changes` | `0` (đạt) |

## 2. Yêu cầu → Test → Kết quả thực tế

| Yêu cầu | Test | Kết quả | Trạng thái chứng minh |
|---|---|---|---|
| J6: sửa chữa gần đây không đặt lại mốc định kỳ, vẫn nhắc theo ngày nhập kho | `NhacBaoTriJobCsdlTests.UC17_J6_SuaChuaHoanThanhGanDay_KhongDoiMocDinhKy_VanNhacTheoNgayNhapKho` | Passed | Đã kiểm chứng (mức J6 trên DB thật) |
| J6: bảo trì định kỳ gần đây hoàn thành thì đổi mốc, không nhắc thiết bị đó nữa | `NhacBaoTriJobCsdlTests.UC17_J6_DinhKyHoanThanhGanDay_DoiMoc_KhongNhacThietBiDoNua` | Passed | Đã kiểm chứng (mức J6 trên DB thật) |
| J6: chạy lại không trùng, NV thiếu email, ngày nhập kho + chu kỳ, 2 instance, khóa job | `NhacBaoTriJobTests`, `NhacBaoTriJobCsdlTests`, `NhacBaoTriJobThatTests` (9 test cũ) | Passed (9/9) | Đã kiểm chứng (mức J6/job) |
| Sửa chữa không đổi mốc ở mức handler, lập/hoàn thành/thanh lý | Các test `BaoTri` còn lại trong `QuanLyMuonTra.IntegrationTests.BaoTri` (53 test cũ) | Passed (53/53) | Kiểm ở mức handler |
| HTTP: lập bảo trì lần hai trả 409 `TRANG_THAI_KHONG_HOP_LE` và không tạo hồ sơ mở thứ hai | `BaoTriHttpTests.UC11_Http_LapDinhKy_GoiLanHai_Tra409VaKhongTaoHoSoMoThuHai` | Passed | Đã kiểm chứng (mức HTTP; không chứng minh G3) |
| HTTP: NV chưa cấp quyền phòng bị chặn 403 `PHONG_CHUA_CAP_QUYEN` (lập, hoàn thành), `den-han` rỗng; dữ liệu không đổi | `BaoTriHttpTests.UC11_Http_PhamViQuyen_NhanVienChuaCapPhong_BiChanVaDuLieuKhongDoi` | Passed | Đã kiểm chứng (mức HTTP) |
| HTTP: phiên đăng nhập mới hoàn thành hồ sơ (`200`), mã lạ `404`, ngày sớm/thiếu nội dung `400`, gọi lại `409` | `BaoTriHttpTests.UC11_Http_PhienDangNhapMoi_HoanThanhHoSo_ThanhCongRoiLanHai409_MaLa404_NgaySom400` | Passed | Đã kiểm chứng (mức HTTP; `maBaoTri` lấy từ phản hồi `POST` cùng test, không chứng minh G3) |

## 3. Lỗi tái hiện và ghi nhận

- Không phát hiện lỗi tái hiện ở mã sản xuất.
- Ghi nhận fixture trong `BaoTriHttpTests`: PostgreSQL kiểm tra ràng buộc `23514` (`lich_su_gia_tri`) ở cuối mỗi transaction nên trong `TaoThietBiAsync` phải gộp `INSERT INTO danh_muc.thiet_bi` và `INSERT INTO danh_muc.lich_su_gia_tri` vào cùng một lệnh `ThucThiAsync` (và tương tự gộp các lệnh `DELETE` trong `DonDepAsync`).

## 4. Phần chưa kiểm chứng / bị chặn

- G3 OPEN: chưa có API đọc hồ sơ mở; chưa thực hiện kiểm "đọc lại `maBaoTri` bằng REST client phiên mới".
- Kiểm HTTP trong D24-N dùng `maBaoTri` từ phản hồi `POST` cùng test, không chứng minh G3.
- D23-V: chưa có biên bản; nghiệm thu tích hợp thật liên quan vẫn OPEN. D22-V cũng chưa có.
- Q2 (`den-han` không lọc `ngung_su_dung` còn J6 có lọc), Q3 (khóa chống trùng J6 có `maNv`), Q4 (mã 409 OpenAPI): chờ nhóm chốt.
- Chưa chạy toàn bộ `QuanLyMuonTra.IntegrationTests` (lần chạy này chỉ lọc `QuanLyMuonTra.IntegrationTests.BaoTri`).
- D24-T và UAT luồng 4 (tải lại UI thật) chưa thực hiện ở phía BE.
