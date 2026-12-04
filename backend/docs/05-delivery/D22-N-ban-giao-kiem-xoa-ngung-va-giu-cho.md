# D22-N — Kiểm xóa/ngưng và giữ chỗ bằng provider thật

Người lập: Trần Lê Đức Lợi (N) · Ngày chạy: 04/12/2026 18:58 · Môi trường: Windows 11, PowerShell, .NET SDK 9.0.321

## 1. Định danh lần chạy và phạm vi

| Mục | Giá trị |
|---|---|
| Phạm vi | Kiểm 4 nhóm chứng từ chặn xóa thiết bị qua provider thật; kiểm xóa loại (thiết bị/yêu cầu/chờ/ngoại lệ) và khung phạt đã dùng; kiểm 5 thao tác giảm khả dụng khi có giữ chỗ thật; kiểm hoàn tác khi lỗi gỡ ảnh/nhật ký |
| Nhánh | `feature/verify-delete-suspend-providers` |
| Các commit đã tạo | `1e5bca1`, `989a5bd`, `a313e34`, `41136e3`, `a16fde9` |
| CSDL test | PostgreSQL test qua `ConnectionStrings:Test` (`dotnet user-secrets`, không ghi chuỗi kết nối) |
| Kết quả `dotnet build -c Release` | Build succeeded. 0 Warning(s), 0 Error(s) |
| Kết quả `dotnet test` UnitTests (toàn bộ) | Passed: 619, Failed: 0, Skipped: 0, Total: 619 |
| Kết quả `dotnet test` IntegrationTests (D22-N + hoàn tác + D21-N) | Passed: 19, Failed: 0, Skipped: 0, Total: 19 |
| Kiểm tra `dotnet format --verify-no-changes` | Exit code 0 |

## 2. Yêu cầu → Test → Kết quả thực tế

| Yêu cầu | Test kiểm chứng | Kết quả thực tế |
|---|---|---|
| Bốn nhóm chứng từ chặn xóa thiết bị qua provider thật (`MuonTra`, `ViPham`, `BaoTri` bảo trì, `BaoTri` thanh lý) + xóa thiết bị sạch kèm nhật ký `XOA` | `XoaThietBiChungTuThatTests` (3 tests) | Passed: 3, Failed: 0, Skipped: 0 |
| Xóa loại còn thiết bị / yêu cầu + đăng ký chờ / ngoại lệ quy định; xóa khung phạt đã dùng theo từng nguồn (`MuonTra`, `ViPham`) + đối chứng xóa sạch | `XoaLoaiKhungChungTuThatTests` (3 tests) | Passed: 3, Failed: 0, Skipped: 0 |
| Ngưng sử dụng, xóa, lập bảo trì, lập quyết định thanh lý, đổi phòng/loại khi có giữ chỗ thật (`khaDung = 0`) | `GiuChoGiamKhaDungThatTests` (4 tests) | Passed: 4, Failed: 0, Skipped: 0 |
| Hoàn tác toàn bộ giao dịch khi lỗi bước gỡ ảnh sau `SaveChanges` xóa thiết bị | `XoaThietBiHoanTacTests` (1 test) | Passed: 1, Failed: 0, Skipped: 0 |
| Hồi quy hoàn tác thanh lý, hoàn thành bảo trì, kịch bản D21-N | `LapQuyetDinhThanhLyThatTests`, `HoanThanhBaoTriThatTests`, `BaoCaoDuLieuThatKichBanTests` | Đều Passed (gộp trong tổng `19/0/0` ở mục 1) |

## 3. Lỗi tái hiện và đã sửa

- **Lỗi phát hiện ở `SuaThietBiHandler`:** Khóa cặp `(phòng, loại)` cũ và mới nhưng không kiểm `khaDung` của cặp cũ khi sửa thiết bị làm đổi phòng hoặc loại (lệch ĐX-KT-13 / KT 8.2).
- **Bằng chứng ĐỎ trước khi sửa (`GiuChoGiamKhaDungThatTests`):** `Failed: 1, Passed: 3, Skipped: 0, Total: 4` — test `UC12_SuaThietBi_DoiLoaiKhiKhaDungBangKhong_Nem409VaGiuNguyenCap` thất bại với `Assert.Throws() Failure: No exception was thrown`.
- **Cách sửa (commit `41136e3`):** Inject `IAvailabilityService` vào `SuaThietBiHandler`; khi đổi phòng hoặc loại trên thiết bị `SAN_SANG` và `!NgungSuDung`, kiểm tra `TinhKhaDungAsync(capCu.MaPhong, capCu.MaLoai)` trong khóa; nếu `<= 0` ném `409 SO_LUONG_KHA_DUNG_THAY_DOI` trước `CapNhatThongTin`. Cập nhật đăng ký `IAvailabilityService` ở `ThietBiGhiCsdlTests` và `ThietBiUngDungTests`.
- **Bằng chứng XANH sau khi sửa:** `GiuChoGiamKhaDungThatTests` đạt `4/4 Passed`; hồi quy `GiuChoGiamKhaDungThatTests | ThietBiGhiCsdlTests | ThietBiAnhCsdlTests | NgungSuDungCsdlTests` đạt `Passed: 27, Failed: 0, Skipped: 0`; UnitTests `DanhMuc` đạt `Passed: 152, Failed: 0, Skipped: 0`.
- **Khóa ngoại / chỉ mục:** Không phát hiện lỗi tái hiện nào qua đọc schema và chạy test thật; không sửa schema/DDL.

## 4. Phần chưa kiểm chứng / bị chặn

- **Trạng thái D21-V và gate nghiệm thu:** Tài liệu bàn giao `backend/docs/05-delivery/D21-V-ban-giao-kiem-tuong-tranh-giu-cho-va-giao.md` (commit `f8c8944`) đã hoàn thành và đã được merge vào `develop` (PR #112). Gate nghiệm thu tích hợp thật vẫn chưa đóng hẳn do còn chờ xác nhận merge D21-K và hoàn tất các ca phối hợp thuộc D22-V.
- **Nhánh `dang_ky_cho` riêng lẻ của `ThamChieuMuonTraProvider`:** Không tách riêng được bằng dữ liệu thật vì loại còn đăng ký chờ cũng còn yêu cầu mượn; đã kiểm chung trong `UC12_XoaLoai_YeuCauVaDangKyChoThat_ProviderMuonTraChanSauKhiThietBiDaXoa` (nhánh riêng lẻ do D08-N SQL phủ).
- **Nhóm thanh lý của `ThamChieuBaoTriProvider`:** Thiết bị `DA_THANH_LY` bị chặn bởi cổng tình trạng trước khi tới provider (cùng mã lỗi `409 DA_CO_LICH_SU_CHI_NGUNG_SU_DUNG`); đã khẳng định ở mức provider (`CoThamChieuThietBiAsync == true`) và qua handler 1-provider.
- **Hợp đồng OpenAPI `qtSuaThietBi`:** Chưa bổ sung `409 SO_LUONG_KHA_DUNG_THAY_DOI` vào `backend/docs/04-api/openapi.yaml` (thuộc phạm vi của Khôi, đã gửi yêu cầu cập nhật, không tự sửa).
- **Phối hợp D22-V:** Vương đã ghi nhận cổng `409 SO_LUONG_KHA_DUNG_THAY_DOI` của `SuaThietBiHandler` và sẽ viết + chạy ca kiểm thử đồng thời "đổi phòng/loại + duyệt phiếu" trên nhánh mới nhất khi thực hiện D22-V.
- **Toàn bộ `QuanLyMuonTra.IntegrationTests`:** Lần chạy này chỉ chạy bộ lọc D22-N + hoàn tác + D21-N (`19/0/0`) và toàn bộ `UnitTests` (`619/0/0`), chưa chạy toàn bộ suite `IntegrationTests`.
