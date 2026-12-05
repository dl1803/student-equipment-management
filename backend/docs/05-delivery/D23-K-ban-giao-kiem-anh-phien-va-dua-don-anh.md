# D23-K — Kiểm ảnh riêng tư, phiên đăng nhập và đua dọn ảnh

Người lập: Đinh Nhật Khôi · Ngày lập: 2026-12-05 · Trạng thái: bàn giao nội bộ nhóm

## 1. Phạm vi và môi trường kiểm chứng

- **Phạm vi:** D23-K (NFR-01, NFR-05, NFR-07; KT mục 7, 11; API-Notes mục 3, 5.5; J9). Bao gồm: kiểm ảnh ngoài quyền, sai người tải/giai đoạn, URL ký hết hạn, đua dọn ảnh J9 với gắn ảnh; kiểm dùng lại refresh token, khóa tài khoản còn JWT, thu hồi quyền phòng có cache; tái hiện và sửa `DF-D23-K-01`.
- **Nhánh / commit nền:** `test/anh-phien` · commit nền `f6fea72` (giữ thay đổi trên working tree để review trước khi commit).
- **Môi trường:** .NET SDK `10.0.401` (target `net9.0`); CSDL kiểm thử: PostgreSQL qua `ConnectionStrings:Test` và Supabase Storage thật qua `Supabase:Url`/`Supabase:ServiceRoleKey` (lưu trong `user-secrets` của `QuanLyMuonTra.IntegrationTests`, không ghi chuỗi kết nối/bí mật vào tài liệu); ngày chạy: `2026-12-05`.

## 2. Kết quả kiểm tra tổng hợp

| Hạng mục | Bằng chứng (test / lệnh / kết quả thật) | Trạng thái |
|---|---|---|
| Baseline (Phần 1) | `dotnet test backend\QuanLyMuonTra.sln -c Release --disable-build-servers --filter "..."` → `Passed! - Failed: 0, Passed: 80, Skipped: 1, Total: 81` (skip `UC12_J9_XoaObjectThatTrenSupabaseStorage` do thiếu cấu hình Supabase) | ĐÃ KIỂM CHỨNG |
| Ảnh ngoài quyền (đọc) | `DocPhieuMuonSvTests` (`UC05_ChiTiet_PhieuCuaNguoiKhac_Tra403VaKhongKyAnh`), `DocPhieuMuonQuayTests` (`UC09_ChiTiet_PhongChuaCapQuyen_Tra403VaKhongKyAnh`), `MaTranPhanQuyenHttpTests` trong lượt chạy Phần 4 (`0 Failed`) | ĐÃ KIỂM CHỨNG |
| Tải ảnh khi tài khoản bị khóa (3A) | `KhoaTaiKhoanTrenTaiAnhHttpTests.NFR01_NhanVienBiKhoaConJwt_TaiAnhBiTuChoi403VaKhongGhiDongAnh` · `dotnet test ... --filter "FullyQualifiedName~KhoaTaiKhoanTrenTaiAnh"` → `Passed! - Failed: 0, Passed: 1, Skipped: 0, Total: 1` | ĐÃ KIỂM CHỨNG |
| Gắn ảnh sai người / sai giai đoạn (3B & `AnhServiceTests`) | `HoanTacThatTests` (`NFR01_Giao_AnhDoNhanVienKhacTai_HoanTacVaAnhVanChuaGan`, `NFR01_Giao_AnhSaiGiaiDoanKhiTra_HoanTacVaAnhVanChuaGan`) · `dotnet test ... --filter "FullyQualifiedName~HoanTacThatTests"` → `Passed! - Failed: 0, Passed: 4, Skipped: 0, Total: 4`; `AnhServiceTests` trong Phần 1 & Phần 4 (`0 Failed`) | ĐÃ KIỂM CHỨNG |
| URL ký hết hạn thật trên Supabase (3C) | `SupabaseAnhStorageThatTests.NFR01_UrlKyHetHan_KhongDocDuocConUrlKyMoiVanDocDuoc` · `dotnet test backend\QuanLyMuonTra.sln -c Release --disable-build-servers --filter "FullyQualifiedName~SupabaseAnhStorageThat\|FullyQualifiedName~UC12_J9_XoaObjectThatTrenSupabaseStorage"` → `Passed! - Failed: 0, Passed: 4, Skipped: 0, Total: 4` (sau khi sửa `SupabaseAnhStorage.XoaAsync` xử lý HTTP `400 NoSuchKey` khi xóa lặp) | ĐÃ KIỂM CHỨNG |
| J9 đua gắn ảnh | `DonAnhMoCoJobTests` (`NFR06_J9_AnhDangDuocGanChuaCommit_JobBoQuaDongVaAnhKhongBiXoa`, `NFR06_J9_JobDangXoaChuaCommit_GanAnhPhaiDoiRoiBiTuChoi`, `NFR07_J9_ChiXoaAnhChuaGanQuaHan_GiuAnhConHanVaAnhDaGan`) trong Phần 1 & Phần 4 (`0 Failed`), và `UC12_J9_XoaObjectThatTrenSupabaseStorage` chạy trên Storage thật đạt `Passed` | ĐÃ KIỂM CHỨNG |
| Dùng lại refresh token | `PhienDangNhapEndToEndTests` trong Phần 1, Phần 2B (`26 Passed`) và Phần 4 (`0 Failed`) | ĐÃ KIỂM CHỨNG |
| Khóa tài khoản còn JWT | `KhoaMoKhoaDatLaiMatKhauNhanVienEndToEndTests`, `ThuHoiQuyenTrenThaoTacQuayHttpTests` trong Phần 1 & Phần 4 (`0 Failed`) | ĐÃ KIỂM CHỨNG |
| Thu hồi quyền phòng có cache | `ThuHoiQuyenTrenThaoTacQuayHttpTests`, `QuyenPhongNhanVienEndToEndTests` trong Phần 1 & Phần 4 (`0 Failed`) | ĐÃ KIỂM CHỨNG |
| `DF-D23-K-01` (tạm khóa tự động → QT mở khóa → refresh token cũ) | Trước sửa: `PhienSauTamKhoaTuDongEndToEndTests` `Failed` (`Expected: 0, Actual: 1` tại `soTokenConHieuLuc`). Sau sửa `MoKhoaNhanVienHandler` (K-100): `dotnet test ... --filter "FullyQualifiedName~PhienSauTamKhoaTuDong\|FullyQualifiedName~KhoaMoKhoaDatLaiMatKhauNhanVien\|FullyQualifiedName~PhienDangNhapEndToEnd"` → `Passed! - Failed: 0, Passed: 26, Skipped: 0, Total: 26` | ĐÃ KIỂM CHỨNG |
| Build & hồi quy diện rộng (Phần 4) | `dotnet build backend\QuanLyMuonTra.sln -c Release --disable-build-servers` → `0 Warning(s), 0 Error(s)`. `UnitTests`: `Passed! - Failed: 0, Passed: 619, Skipped: 0, Total: 619`. Chạy toàn bộ `IntegrationTests` bị crash test host sau 133 test (`0 Failed`, `132 Passed`, `1 Skipped`); chạy tuần tự nhóm hồi quy tối thiểu Phần 4 (`-- xUnit.ParallelizeTestCollections=false`) → `Passed! - Failed: 0, Passed: 95, Skipped: 4, Total: 99` (4 skip thuộc `[CanStorageThatFact]`). Các nhóm `IntegrationTests` ngoài bộ lọc tối thiểu chưa chạy lại hết sau sửa đổi | ĐÃ KIỂM CHỨNG (nhóm trọng tâm Phần 4) |

## 3. Phát hiện và xử lý (`DF-D23-K-01` & xóa lặp Storage thật)

- **Mô tả (`DF-D23-K-01`):** `DangNhapNhanVienHandler` khi đạt ngưỡng đăng nhập sai chỉ đặt `trang_thai_khoa = 'TAM_KHOA_DANG_NHAP'`, không thu hồi refresh token; `MoKhoaNhanVienHandler` cũng không thu hồi refresh token. Do đó refresh token cấp trước khi bị tạm khóa tự động vẫn dùng lại được sau khi quản trị viên mở khóa, trái với KT 7.3 ("khóa tài khoản làm refresh token của tài khoản đó không dùng được nữa").
- **Tái hiện bằng test:** `PhienSauTamKhoaTuDongEndToEndTests.NFR05_TamKhoaDoSaiMatKhauRoiQuanTriMoKhoa_RefreshTokenCuBiTuChoiVaDangNhapLaiDuoc` chạy trước khi sửa cho kết quả `Failed` tại `Assert.Equal(0, soTokenConHieuLuc)` (`Expected: 0, Actual: 1`).
- **Cách sửa (K-100):** Bổ sung câu lệnh `UPDATE tai_khoan.refresh_token SET da_thu_hoi = true WHERE chu_so_huu_loai = {MaVaiTro.NhanVien} AND chu_so_huu_ma = {ma.ToString()} AND da_thu_hoi = false` trong cùng giao dịch của `MoKhoaNhanVienHandler.XuLyAsync` (ngay sau `await db.SaveChangesAsync(ct);` và trước `await giaoDich.CommitAsync(ct);`).
- **Kết quả sau sửa:** `PhienSauTamKhoaTuDongEndToEndTests`, `KhoaMoKhoaDatLaiMatKhauNhanVienEndToEndTests`, và `PhienDangNhapEndToEndTests` đều `Passed` (`26/26`).
- **Phát hiện bổ sung khi chạy Storage thật (`SupabaseAnhStorage.XoaAsync`):** Khi xóa lặp một object đã xóa trên Supabase Storage thật, API trả HTTP `400` kèm JSON `{"statusCode":"404","error":"not_found","message":"Object not found","code":"NoSuchKey"}` thay vì HTTP `404`. Đã cập nhật `SupabaseAnhStorage.XoaAsync` (theo phê duyệt người dùng) để xem `400` kèm `"NoSuchKey"`/`"not_found"` như đã xóa thành công; chạy lại 4 test Storage thật (`SupabaseAnhStorageThatTests` ×3 và `UC12_J9_XoaObjectThatTrenSupabaseStorage`) đạt `4 Passed / 0 Failed / 0 Skipped`.

## 4. Rủi ro đã biết, không sửa trong D23-K

- **R1 (K-101):** Bộ nhớ đệm quyền phòng (`QuyenPhongService`) có thể giữ quyền cũ tối đa 30 giây nếu một request đọc DB trước lúc đổi quyền rồi ghi cache sau lúc `Xoa`. Giới hạn trên một instance; nhiều instance phụ thuộc cache cục bộ từng nơi.
- **R2:** Access token (JWT) còn hiệu lực đến hết hạn sau khi đăng xuất, vì đăng xuất chỉ thu hồi refresh token (KT 7.3). Với NV/QT bị khóa thì chính sách kiểm trạng thái tài khoản ở mỗi request chặn ngay; với SV không có khóa tài khoản (do trường quản lý).
- **R3:** `DF-D22-K-01` (module QuyDinh thiếu nhật ký ở `CapNhatQuyDinhMuonHandler`, owner Lợi) vẫn mở.

## 5. Prerequisite và giới hạn kiểm chứng

- **D22-K, D22-N:** Đã có tài liệu bàn giao trong repo (`D22-K-ban-giao-bi-mat-va-nhat-ky.md`, `D22-N-ban-giao-kiem-xoa-ngung-va-giu-cho.md`).
- **D22-V:** Chưa có bằng chứng (file bàn giao `D22-V-*.md`) trong repo tại thời điểm thực hiện D23-K.
- **Storage thật (3C):** Đã cấu hình `Supabase:Url`/`Supabase:ServiceRoleKey` và kiểm chứng 4/4 test Storage thật `Passed`.

## 6. Danh sách file đã thêm / sửa

- Sửa: `backend/src/Modules/TaiKhoan/QuanLyMuonTra.Modules.TaiKhoan/Application/MoKhoaNhanVienHandler.cs`
- Sửa: `backend/src/QuanLyMuonTra.Infrastructure/LuuTru/SupabaseAnhStorage.cs`
- Tạo mới: `backend/tests/QuanLyMuonTra.IntegrationTests/TaiKhoan/PhienSauTamKhoaTuDongEndToEndTests.cs`
- Tạo mới: `backend/tests/QuanLyMuonTra.IntegrationTests/Anh/KhoaTaiKhoanTrenTaiAnhHttpTests.cs`
- Sửa: `backend/tests/QuanLyMuonTra.IntegrationTests/MuonTra/HoanTacThatTests.cs`
- Sửa: `backend/tests/QuanLyMuonTra.IntegrationTests/Anh/SupabaseAnhStorageThatTests.cs`
- Sửa: `backend/docs/05-delivery/C0-decision-register.md`
- Tạo mới: `backend/docs/05-delivery/D23-K-ban-giao-kiem-anh-phien-va-dua-don-anh.md`

