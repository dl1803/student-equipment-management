# D29-N — Bàn giao sửa lỗi nhật ký quy định mượn

Ngày 11/12/2026 · Trần Lê Đức Lợi · Nhánh `feature/borrowing-rule-audit-log`

Commit bản sửa `d5b97da5836abe92f1d317432241a96a89221a41` · Commit nền `6538281` · PR và CI chưa xác minh.

## 1. Phạm vi và căn cứ chọn lỗi

DF-D22-K-01 là lỗi thiếu nhật ký khi quản trị viên cập nhật quy định mượn. D22-K ghi nhận lỗi tại K-98 và giao cho Lợi. Đến D27-N, F-5 vẫn mở và đã có ca tái hiện đang được bỏ qua. Theo NFR-02 và mục 12.1 của kiến trúc backend, nhật ký phải cho phép đối chiếu giá trị quy định trước và sau khi thay đổi. [Quyết định K-98](C0-decision-register.md) · [Bàn giao D27-N, mục 5](D27-N-ban-giao-doi-chieu-hop-dong-bon-module.md)

Theo tổng hợp D28 trong plan D29-N, D28-N và D28-V không ghi nhận lỗi mới thuộc bốn module của Lợi. D28-K ghi nhận K-136 ở luồng đọc hồ sơ sinh viên và mượn trả. D28-L và D28-T chưa có kết quả để đối chiếu. Phạm vi bản sửa D29 gồm thực thể quy định mượn và hai tệp kiểm thử. Hợp đồng API, schema và migration giữ nguyên.

## 2. Tái hiện trước khi sửa

Môi trường kiểm thử là bản build Release (.NET 9) và PostgreSQL qua `ConnectionStrings:Test` của cá nhân. Với quyền quản trị, test gửi hai yêu cầu PUT tới `/api/v1/quan-tri/cau-hinh/quy-dinh-muon` cho nhóm `KT22-NHOM-QDM`. Lần đầu đặt giới hạn 3 thiết bị, lần sau đổi thành 4. Cả hai lần đều đặt thời hạn 8 giờ, danh sách ngoại lệ rỗng và đều trả HTTP 200.

Mong đợi sau hai lần PUT là nhật ký của `quy_dinh.quy_dinh_muon` cho nhóm thử tăng 2 dòng `THEM` và 1 dòng `XOA`. Dòng xóa phải lưu `SoThietBiToiDa = 3` trong `gia_tri_truoc`, dòng thêm mới nhất phải lưu `SoThietBiToiDa = 4` trong `gia_tri_sau`.

Trước khi gắn `IAuditable`, ca kiểm thử dừng tại phép đếm `THEM`, dòng 28 của `QuyDinhMuonNhatKyTests.cs`. Kết quả là 1 ca lỗi.

```text
Assert.Equal() Failure: Values differ
Expected: 2
Actual:   0
```

## 3. Bản sửa và kiểm thử hồi quy

- [QuyDinhMuon.cs](../../src/Modules/QuyDinh/QuanLyMuonTra.Modules.QuyDinh/Domain/QuyDinhMuon.cs) triển khai `IAuditable`. Theo cơ chế ở mục 12.2 của kiến trúc backend, `NhatKyInterceptor` nhận diện thực thể này khi EF Core lưu thay đổi. Handler đã xóa dòng cũ rồi thêm dòng mới trong cùng giao dịch, nên nhật ký ghi được cả giá trị bị xóa và giá trị thay thế.
- [QuyDinhMuonNhatKyTests.cs](../../tests/QuanLyMuonTra.IntegrationTests/QuyDinh/QuyDinhMuonNhatKyTests.cs) bỏ `Skip`, lọc nhật ký theo đúng bảng và mã nhóm, so mức tăng với số đếm trước lần PUT đầu tiên, rồi đọc hai giá trị trong JSON. Cách đếm này dùng được cả khi DB đã có nhật ký từ lần chạy trước.
- [CauHinhNhatKyTests.cs](../../tests/QuanLyMuonTra.UnitTests/QuyDinh/CauHinhNhatKyTests.cs) thêm một ca kiểm tra thực thể tạo bằng `QuyDinhMuon.TaoChung` triển khai `IAuditable`.

## 4. Kết quả kiểm chứng tại máy phát triển

| Kiểm tra | Kết quả thực tế |
|---|---|
| Build toàn bộ solution ở Release | Trước và sau sửa đều có 0 cảnh báo, 0 lỗi |
| Unit test toàn bộ | Trước sửa 637 đạt, 0 lỗi, 0 bỏ qua. Sau sửa 638 đạt, 0 lỗi, 0 bỏ qua |
| Unit test lọc `QuyDinh` | 100 đạt, 0 lỗi, 0 bỏ qua |
| `QuyDinhMuonNhatKyTests` sau sửa | 1 đạt, 0 lỗi, 0 bỏ qua. Đã kiểm tra đủ số dòng và giá trị 3 → 4 |
| Integration lọc `QuyDinh`, `XoaLoaiKhungChungTuThatTests` và `ThamChieu` | 37 đạt, 0 lỗi, 0 bỏ qua. Nhóm này bao gồm ca nhật ký nêu trên |
| ArchitectureTests | Đã chạy lệnh. Project chỉ có tệp `.csproj`, trình chạy tìm thấy 0 ca |
| `dotnet format --verify-no-changes --no-restore` | Đạt, mã thoát 0 |
| CI của PR | Chưa xác minh |

Mỗi lượt chạy đạt của ca nhật ký để lại 2 dòng `THEM` và 1 dòng `XOA` cho nhóm thử trên DB Test. Khối `finally` dọn quy định và nhóm thử bằng SQL. Các dòng nhật ký được giữ lại.

## 5. Review PR D28 của Khôi

Một thành viên khác phụ trách review PR D28 của Khôi. Tại thời điểm bàn giao, Lợi chưa có thông tin về số PR, nhận xét hoặc kết luận review.

## 6. Báo cáo và đường dẫn bàn giao

Plan D29-N dẫn kết quả D28-N trên bản K27 (`ab55c19`): dữ liệu JSON, CSV và XLSX của sáu báo cáo khớp kết quả SQL. D29-N chỉ sửa module QuyDinh. Sáu báo cáo chưa được chạy lại trong D29-N.

Trước khi thêm tài liệu này, phép rà ở mục 6.5 của plan tìm thấy **18 tài liệu bàn giao N** từ D09 đến D27 trên nhánh hiện tại. Có **4 lượt dẫn đường dẫn** bắt đầu bằng `backend/` hoặc `frontend/` trong dấu nháy ngược khớp bộ lọc, **0 đường dẫn thiếu**. Tài liệu D28-N không có trong thư mục bàn giao của nhánh tại thời điểm rà.

## 7. Các mục còn mở

| Mục | Trạng thái khi bàn giao |
|---|---|
| K-136 | OPEN — chờ nhóm chốt cách xử lý khi nhóm sinh viên chưa có quy định mượn chung. `QuyDinhReader` trả `null` theo hợp đồng. Luồng đọc hồ sơ thuộc Khôi, luồng mượn trả thuộc Vương |
| F-4 | OPEN — chờ nhóm chốt khai báo HTTP 404 cho cập nhật quy định mượn trong OpenAPI |
| F-6 | OPEN — chờ nhóm chốt HTTP 409 `XUNG_DOT_CAP_NHAT` đã khai báo nhưng chưa phát sinh |
| F-7 | OPEN — chờ nhóm chốt cách xử lý PUT thiết bị khi thiếu `dsMaNCC` hoặc `dsMaAnh` |
| F-9 | OPEN — Khôi phụ trách trường hợp JSON sai ngoài Development trả HTTP 400 thiếu ProblemDetails |
| G3 | OPEN / BLOCKED — chờ quyết định về cách tìm lại hồ sơ bảo trì mở |
| D28-N, mục 7 | OPEN — chưa xác minh trên môi trường triển khai rằng mức phí trong `chi_tiet_phieu_muon` và số tiền trong `vi_pham` của chứng từ cũ được giữ nguyên sau khi đổi phí |
| D28-L, D28-T | Chưa có tài liệu bàn giao trên nhánh để xác minh kết quả |

DF-D22-K-01 (F-5) đã được tái hiện và kiểm chứng sau sửa trên DB Test cá nhân. Việc cập nhật K-98 trong sổ quyết định thuộc Khôi sau khi PR được gộp.
