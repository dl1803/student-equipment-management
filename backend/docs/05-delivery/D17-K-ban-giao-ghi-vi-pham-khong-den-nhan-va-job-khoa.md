# D17-K — Ghi vi phạm không đến nhận và job khóa quyền mượn (J3)

Người lập: Đinh Nhật Khôi · Ngày lập: 29/11/2026 · Trạng thái: bàn giao nội bộ nhóm (Phần 3 đang BLOCKED chờ K-60/K-73)

## 1. Môi trường kiểm chứng
- Ngày chạy: 2026-11-29; .NET SDK: 9.0.305; CSDL: PostgreSQL (Supabase test instance); baseline commit: bd99f26

## 2. Đã bàn giao
- Cơ chế sự kiện: `IBoPhatSuKien`, `IXuLySuKien<T>` (SharedKernel), `BoPhatSuKien` (Infrastructure)
- `KhoaQuyenMuonJob` (J3) trong `QuanLyMuonTra.Modules.ViPham`
- Quyết định K-72…K-75 trong `C0-decision-register.md`
- Cập nhật dòng `Sự kiện miền` trong `C1-C4-C6-C7-C8-contracts.md`
- `GhiViPhamKhongDenNhanHandler` (nhận `GiuChoHetHanEvent`): **chưa triển khai (BLOCKED)** do hợp đồng `GiuChoHetHanEvent` trên `origin/develop` chưa sửa K-60/K-73

## 3. Cách phát sự kiện (cho D18-V)
Trong giao dịch của J4, sau khi chuyển `HET_HAN` (sau khi `GiuChoHetHanEvent` được sửa theo K-73):
`await boPhatSuKien.PhatAsync(new GiuChoHetHanEvent(maSv, maYeuCau, maDangKy, thoiDiemHetHan), ct);`
Đúng một trong `maYeuCau`/`maDangKy` có giá trị. Phát lại cùng sự kiện không nhân đôi vi phạm.

## 4. Kết quả kiểm chứng
| Hạng mục | Lệnh/Bộ test | Kết quả |
|---|---|---|
| Build, format | `dotnet build QuanLyMuonTra.sln -c Release`, `dotnet format QuanLyMuonTra.sln --verify-no-changes` | 0 Warning(s), 0 Error(s); format đạt |
| Unit tests | `QuanLyMuonTra.UnitTests` | Passed 619/619 (0 Skipped) |
| Cơ chế sự kiện + J3 | `BoPhatSuKienTests`, `KhoaQuyenMuonJobTests` | Passed 20/20 (4 + 16, 0 Skipped) |
| Bộ nhận | `GhiViPhamKhongDenNhanTests` | Chưa chạy (BLOCKED — chờ K-60/K-73) |
| Hồi quy D16-K | `NopPhatMoKhoaTests`, `ViPhamHttpTests` | NopPhatMoKhoaTests: Passed 25/25; ViPhamHttpTests: Passed 17/17 (0 Skipped) |
| Manifest | `ManifestOperationTests` | Passed 2/2 (0 Skipped) |

## 5. Chưa kiểm chứng / BLOCKED
| Hạng mục | Lý do | Chờ ai |
|---|---|---|
| Bộ nhận `GhiViPhamKhongDenNhanHandler` + `MaLoaiViPham.KhongDenNhan` + `GhiViPhamKhongDenNhanTests` | `GiuChoHetHanEvent` trên `origin/develop` vẫn là `Guid MaDangKy`, chưa có `MaYeuCau` (K-60/K-73) | Vương |
| J4 phát `GiuChoHetHan` trên dữ liệu thật | J4 thuộc D18-V | Vương |
| J3 khóa theo phiếu `QUA_HAN` do J2 trên môi trường chạy thật | J2 thuộc D17-V | Vương |
| Nghiệm thu liên module (hết hạn → vi phạm cùng giao dịch, hoàn tác) | Gate D19-V | Vương/Khôi |
| Phát hiện lỗi đồng thời có barrier giữa J3 và thao tác mở khóa | Thuộc D18-K | Khôi |

## 6. OPEN
- K-73 chờ Vương/nhóm xác nhận; DF-02: **chưa giải quyết** (`origin/develop` vẫn dùng `Guid MaDangKy`)
- Thông báo cho sinh viên khi bị ghi không đến nhận: chưa làm (K-75)

