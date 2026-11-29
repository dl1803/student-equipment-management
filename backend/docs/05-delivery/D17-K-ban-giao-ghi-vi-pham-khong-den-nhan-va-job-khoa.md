# D17-K — Ghi vi phạm không đến nhận và job khóa quyền mượn (J3)

Người lập: Đinh Nhật Khôi · Ngày lập: 29/11/2026 · Trạng thái: bàn giao nội bộ nhóm

## 1. Môi trường kiểm chứng
- Ngày chạy: 2026-11-29; .NET SDK: 9.0.305; CSDL: PostgreSQL (Supabase test instance); baseline commit: bd99f26

## 2. Đã bàn giao
- Cơ chế sự kiện: `IBoPhatSuKien`, `IXuLySuKien<T>` (SharedKernel), `BoPhatSuKien` (Infrastructure)
- Cập nhật hợp đồng `GiuChoHetHanEvent(string MaSv, string? MaYeuCau, string? MaDangKy, DateTimeOffset ThoiDiemHetHan)` (K-60/K-73, đã thống nhất với Vương)
- `GhiViPhamKhongDenNhanHandler` (nhận `GiuChoHetHanEvent`), `MaLoaiViPham.KhongDenNhan`, `KhoaQuyenMuonJob` (J3)
- Quyết định K-72…K-75 trong `C0-decision-register.md`
- Cập nhật dòng `Sự kiện miền` trong `C1-C4-C6-C7-C8-contracts.md`

## 3. Cách phát sự kiện (cho D18-V)
Trong giao dịch của J4, sau khi chuyển `HET_HAN`:
`await boPhatSuKien.PhatAsync(new GiuChoHetHanEvent(maSv, maYeuCau, maDangKy, thoiDiemHetHan), ct);`
Đúng một trong `maYeuCau`/`maDangKy` có giá trị. Phát lại cùng sự kiện không nhân đôi vi phạm.

## 4. Kết quả kiểm chứng
| Hạng mục | Lệnh/Bộ test | Kết quả |
|---|---|---|
| Build, format | `dotnet build QuanLyMuonTra.sln -c Release`, `dotnet format QuanLyMuonTra.sln --verify-no-changes` | 0 Warning(s), 0 Error(s); format đạt |
| Unit tests | `QuanLyMuonTra.UnitTests` | Passed 619/619 (0 Skipped) |
| Cơ chế sự kiện + J3 + Bộ nhận + Manifest | `BoPhatSuKienTests`, `KhoaQuyenMuonJobTests`, `GhiViPhamKhongDenNhanTests`, `ManifestOperationTests` | Passed 35/35 (4 + 16 + 13 + 2, 0 Skipped) |
| Hồi quy D16-K | `NopPhatMoKhoaTests`, `ViPhamHttpTests` | Passed 42/42 (25 + 17, 0 Skipped) |

## 5. Chưa kiểm chứng / BLOCKED
| Hạng mục | Lý do | Chờ ai |
|---|---|---|
| J4 phát `GiuChoHetHan` trên dữ liệu thật | J4 thuộc D18-V | Vương |
| J3 khóa theo phiếu `QUA_HAN` do J2 trên môi trường chạy thật | J2 thuộc D17-V | Vương |
| Nghiệm thu liên module (hết hạn → vi phạm cùng giao dịch, hoàn tác) | Gate D19-V | Vương/Khôi |
| Phát hiện lỗi đồng thời có barrier giữa J3 và thao tác mở khóa | Thuộc D18-K | Khôi |

## 6. OPEN
- K-73 chờ nhóm xác nhận; DF-02: đã sửa `GiuChoHetHanEvent` trên nhánh `feature/khong-den-nhan-va-j3` (đã thống nhất với Vương, chờ merge PR vào `develop`)
- Thông báo cho sinh viên khi bị ghi không đến nhận: chưa làm (K-75)
