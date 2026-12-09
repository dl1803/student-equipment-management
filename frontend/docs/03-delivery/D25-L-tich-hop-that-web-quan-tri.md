# D25-L — Tích hợp thật và bàn giao năm màn hình quản trị (SCR-QT-05..09)

Cập nhật: 09/12/2026 · Người lập: Long (FE web) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D25-L; UI-Screens 7.5–7.9; UF-QT-02, UF-QT-03; FC 9.3, 9.4, 10.3; FA 4.7, 4.8; NFR-01.

Quy ước năm mức kết quả: **Đạt**, **Không đạt**, **Chưa chạy**, **Bị chặn**, **Chưa kết luận**. Không ghi **Đạt** nếu chưa có quan sát thật; test fixture không thay cho kết quả API thật. Biên bản không chứa token, mật khẩu, chuỗi kết nối.

## 1. Môi trường

| Thành phần | Giá trị |
|---|---|
| Mã nguồn | nhánh `test/uf-qt-02-tich-hop-that-quan-tri` @ `92cee87` |
| API | `backend/src/QuanLyMuonTra.Api` chạy cục bộ `http://localhost:5283` (Development, Scheduler tắt) |
| CSDL | Supabase môi trường test; chuỗi kết nối đặt bằng `dotnet user-secrets`, không nằm trong tài liệu |
| Web | `next dev` tại `http://localhost:3000` |
| Công cụ | .NET `9.0.320`, Node `v24.14.0`, npm `11.9.0` |
| Trình duyệt | Chromium tích hợp qua browser subagent (kiểm tra tại 1024×768 và 1280×800) |
| Tài khoản thử | QT `admin-e2e-d04k`; NV thử `nvd25l01` (mã `NVD25L01`) |
| Mốc kiểm chứng trước | `gen:api` không lệch `schema.d.ts`; `lint` 0 lỗi; `format:check` đỏ sẵn 38 file ngoài phạm vi D25-L; `typecheck` 0 lỗi; `test` 62 file, 775 test đạt; `build` thành công (lần 2 sau cảnh báo bảo mật Next.js 16.4.3) |

Không dùng mock thay kết quả: mọi dòng "Đạt" ở mục 2–5 là phản hồi HTTP thật và/hoặc chữ quan sát trên trình duyệt.

## 2. Kết quả API thật — SCR-QT-05..08

Chạy bằng script ngoài repo `d25l-cauhinh.mjs chay` (tổng 30 ca, khác kỳ vọng: 0; Q07-05 ghi Chưa chạy do không có tài khoản NV độc lập `D25L_NV_USER`):

| Ca | Thao tác | Kỳ vọng | Quan sát | Đánh giá |
|---|---|---|---|---|
| Q05-01 | GET quy-dinh-muon | 200, có nhóm | HTTP 200; 4 nhóm | Đạt |
| Q05-02 | PUT nhóm CAO_HOC + 1 ngoại lệ | 200, 1 ngoại lệ | HTTP 200 | Đạt |
| Q05-03 | PUT danh sách ngoại lệ rỗng (thay thế toàn bộ) | 200, GET không còn ngoại lệ | HTTP 200 | Đạt |
| Q05-04 | PUT soThietBiToiDa = 0 (giao diện đã chặn, kiểm hợp đồng) | 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | HTTP 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | Đạt |
| Q05-05 | PUT nhóm không tồn tại | 404 KHONG_TIM_THAY | HTTP 404 KHONG_TIM_THAY | Đạt |
| Q05-06 | PUT hai ngoại lệ cùng loại (giao diện không cho tạo, kiểm hợp đồng) | 400 DU_LIEU_KHONG_HOP_LE | HTTP 400 DU_LIEU_KHONG_HOP_LE | Đạt |
| Q06-01 | GET loai-thiet-bi trang 1, kichThuoc 20 | 200, có tongSo | HTTP 200; tongSo=39 | Đạt |
| Q06-02 | PUT phí trễ loại D18-V Loai E (+1000) | 200, phiTreMoiNgay mới | HTTP 200 | Đạt |
| Q06-03 | GET lại danh sách loại | phí mới hiện ở danh sách | HTTP 200 | Đạt |
| Q06-04 | PUT phí trễ âm (giao diện đã chặn, kiểm hợp đồng) | 4xx, không lưu | HTTP 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE; ghi nhận mã thực tế | Đạt |
| Q06-05 | PUT phí trễ loại không tồn tại | 404 KHONG_TIM_THAY | HTTP 404 KHONG_TIM_THAY | Đạt |
| Q07-01 | POST khung tỷ lệ 15.5 | 201, tyLePhanTram === 15.5 | HTTP 201 | Đạt |
| Q07-02 | PUT sửa tỷ lệ 33.33 | 200, giữ 33.33 | HTTP 200 | Đạt |
| Q07-03 | POST tắt khung | 200, dangSuDung = false | HTTP 200 | Đạt |
| Q07-04 | GET khung-phat (QT) sau khi tắt | khung vẫn có, dangSuDung = false | HTTP 200 | Đạt |
| Q07-05 | GET /quay/khung-phat (NV) | không còn khung đã tắt | Chưa chạy (thiếu D25L_NV_USER) | Chưa chạy |
| Q07-06 | DELETE khung chưa dùng | 204 | HTTP 204 | Đạt |
| Q07-07 | DELETE lần hai | 404 KHONG_TIM_THAY | HTTP 404 KHONG_TIM_THAY | Đạt |
| Q07-08 | POST khung tỷ lệ 0 | 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | HTTP 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | Đạt |
| Q07-09 | POST khung tỷ lệ 101 | 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | HTTP 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | Đạt |
| Q07-10 | POST khung tỷ lệ -5 | 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | HTTP 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | Đạt |
| Q07-11 | POST tỷ lệ 15.555 (chỉ ghi nhận, không phải ca đạt/hỏng) | ghi nhận mã và giá trị trả về | HTTP 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE; tyLePhanTram trả về = undefined | Đạt |
| Q08-01 | PUT nguyên bộ hiện trạng | 200, giá trị không đổi | HTTP 200 | Đạt |
| Q08-02 | PUT giờ 07:30 và 17:00 | 200 | HTTP 200; trả về 07:30:00 / 17:00:00 | Đạt |
| Q08-03 | PUT cả hai giờ null | 200, cả hai null | HTTP 200 | Đạt |
| Q08-04 | PUT giờ mở lớn hơn giờ đóng | 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | HTTP 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | Đạt |
| Q08-05 | PUT chỉ có giờ mở | 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | HTTP 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | Đạt |
| Q08-06 | PUT thoiGianGiuChoPhut = 0 | 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | HTTP 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | Đạt |
| Q08-07 | PUT soNgayKhoa = -1 | 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | HTTP 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | Đạt |
| Q08-08 | PUT soLanDangNhapSaiToiDa = 0 | 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | HTTP 422 GIA_TRI_CAU_HINH_KHONG_HOP_LE | Đạt |
| Q08-09 | GET sau chuỗi PUT lỗi | giá trị không bị lỗi làm đổi (cả hai giờ vẫn null) | HTTP 200 | Đạt |

Ghi nhận mã thực tế: `Q06-04` = `422 GIA_TRI_CAU_HINH_KHONG_HOP_LE`; `Q07-11` (tỷ lệ 15.555) = `422 GIA_TRI_CAU_HINH_KHONG_HOP_LE` (không lưu, `tyLePhanTram` trả về `undefined`).

Ca không dựng được: `XUNG_DOT_CAP_NHAT` (409) cho QT-05..08 — backend không sinh mã này ở các PUT cấu hình; giữ kiểm bằng fixture (ghi nhận ở đây, không phải kết quả API thật). `KHUNG_PHAT_DA_DUNG_KHONG_XOA` — **OPEN** (không có dữ liệu khung phạt chắc chắn đã gắn biên bản/phiếu trong CSDL test; không thử xóa khung seed).

## 3. Kết quả API thật — SCR-QT-09 và hai phiên

Chạy bằng script ngoài repo `d25l-nhanvien.mjs` (tổng 26 ca: 24 Đạt, 2 KHÁC KỲ VỌNG):

| Ca | Thao tác | Kỳ vọng | Quan sát | Đánh giá |
|---|---|---|---|---|
| N09-01 | POST tạo nvd25l01 | 201, HOAT_DONG, dsPhong rỗng, không có mật khẩu trong phản hồi | HTTP 201 | Đạt |
| N09-02 | POST trùng tên đăng nhập | 409 TEN_DANG_NHAP_TRUNG | HTTP 409 TEN_DANG_NHAP_TRUNG | Đạt |
| N09-03 | POST trùng mã nhân viên | 409 MA_NV_TRUNG | HTTP 409 MA_NV_TRUNG | Đạt |
| N09-04 | POST mật khẩu 7 ký tự (giao diện đã chặn, kiểm hợp đồng) | 400 DU_LIEU_KHONG_HOP_LE, errors có khóa matKhau | HTTP 400 DU_LIEU_KHONG_HOP_LE; khóa lỗi: matKhau | Đạt |
| N09-05 | PUT sửa họ tên, email | 200, tên đăng nhập và mã NV không đổi | HTTP 200 | Đạt |
| N09-06 | Phiên B đăng nhập NV | 200, vai trò NHAN_VIEN | HTTP 200 | Đạt |
| N09-07 | B gọi API quầy khi chưa có quyền phòng | 403 PHONG_CHUA_CAP_QUYEN | HTTP 200 | KHÁC KỲ VỌNG |
| N09-08 | A cấp phòng thứ nhất | 200, dsPhong có 1 phòng | HTTP 200 | Đạt |
| N09-09 | B gọi lại, cùng token (yêu cầu kế tiếp) | 200 | HTTP 200 | Đạt |
| N09-10 | A thu hồi toàn bộ (danh sách rỗng) | 200, dsPhong rỗng | HTTP 200 | Đạt |
| N09-11 | B gọi lại, cùng token, ngay sau thu hồi | 403 PHONG_CHUA_CAP_QUYEN | HTTP 200 | KHÁC KỲ VỌNG |
| N09-12 | A khóa tài khoản | 200, BI_KHOA | HTTP 200 | Đạt |
| N09-13 | B gọi API quầy với token còn hạn sau khi bị khóa | 403 TAI_KHOAN_BI_KHOA | HTTP 403 TAI_KHOAN_BI_KHOA | Đạt |
| N09-14 | B làm mới token sau khi bị khóa | bị từ chối (4xx) | HTTP 401 CHUA_XAC_THUC; ghi nhận mã thực tế | Đạt |
| N09-15 | B đăng nhập lại khi bị khóa | 403 TAI_KHOAN_BI_KHOA | HTTP 403 TAI_KHOAN_BI_KHOA | Đạt |
| N09-16 | A khóa lần hai (trạng thái đã đổi) | 409 TRANG_THAI_KHONG_HOP_LE | HTTP 409 TRANG_THAI_KHONG_HOP_LE | Đạt |
| N09-17 | A mở khóa | 200, HOAT_DONG | HTTP 200 | Đạt |
| N09-18 | A mở khóa lần hai (đang Hoạt động) | 409 TRANG_THAI_KHONG_HOP_LE | HTTP 409 TRANG_THAI_KHONG_HOP_LE | Đạt |
| N09-19 | B đăng nhập lại sau mở khóa | 200 | HTTP 200 | Đạt |
| N09-20 | A đặt lại mật khẩu | 204 | HTTP 204 | Đạt |
| N09-21 | B làm mới bằng refresh token cũ sau đặt lại mật khẩu | bị từ chối (4xx) | HTTP 401 CHUA_XAC_THUC; ghi nhận mã thực tế | Đạt |
| N09-22 | B đăng nhập bằng mật khẩu cũ | 401 DANG_NHAP_SAI | HTTP 401 DANG_NHAP_SAI | Đạt |
| N09-23 | B đăng nhập bằng mật khẩu mới | 200 | HTTP 200 | Đạt |
| N09-24 | A đặt lại mật khẩu 7 ký tự (giao diện đã chặn) | 400 DU_LIEU_KHONG_HOP_LE | HTTP 400 DU_LIEU_KHONG_HOP_LE | Đạt |
| N09-25 | B nhập sai mật khẩu 5 lần | TAM_KHOA_DANG_NHAP | HTTP 401 DANG_NHAP_SAI; trạng thái trong danh sách: TAM_KHOA_DANG_NHAP | Đạt |
| N09-26 | A mở khóa từ Tạm khóa đăng nhập | 200, HOAT_DONG | HTTP 200 | Đạt |

Ghi nhận mã thực tế: `N09-14` = `401 CHUA_XAC_THUC`; `N09-21` = `401 CHUA_XAC_THUC`.

Ghi chú `N09-07`, `N09-11`: script kiểm tra gọi endpoint danh sách `GET /api/v1/quay/phieu-yeu-cau-muon` nên API trả `HTTP 200` danh sách rỗng (`{ tongSo: 0, ... }`). Vương (BE) đã xác nhận đây là hành vi đúng thiết kế theo `Backend-Conventions.md` và được khóa bởi test `UC06_DsQuay_MaPhongNgoaiQuyenHoacNvChuaCapPhong_TraRong` (`DuyetTuChoiYeuCauTests.cs`); mã `403 PHONG_CHUA_CAP_QUYEN` chỉ áp dụng cho các endpoint thao tác/chi tiết theo mã đối tượng (như `GET .../kiem-tra`, `POST .../duyet`).

## 4. Kết quả trên giao diện

| Ca | Màn hình | Quan sát | Đánh giá |
|---|---|---|---|
| U05-1 | SCR-QT-05 | Hiển thị 4 thẻ nhóm (`Nhóm: Học viên cao học`, `Nhóm: Nhóm D20-V`, `Nhóm: Sinh viên đại học`, `Nhóm: Sinh viên làm đồ án tốt nghiệp`), đủ số thiết bị, thời gian (`<n> giờ`), ngoại lệ, nút `Sửa`; không có nút thêm/xóa nhóm | Đạt |
| U05-2 | SCR-QT-05 | Thêm ngoại lệ `Laptop · 6 giờ` -> hộp xác nhận `Lưu cấu hình` (focus ở `Hủy`, nêu không hồi tố) -> banner `Đã lưu quy định mượn của nhóm Học viên cao học`; thẻ hiện ngoại lệ mới | Đạt |
| U05-3 | SCR-QT-05 | Xóa ngoại lệ vừa thêm -> Lưu -> xác nhận -> banner thành công, ngoại lệ biến mất (`Không có ngoại lệ`) | Đạt |
| U05-4 | SCR-QT-05 | Nhập `0` vào số thiết bị tối đa -> lỗi tại trường `Nhập số nguyên lớn hơn 0`, không mở hộp xác nhận | Đạt |
| U05-5 | SCR-QT-05 | Chưa kiểm tra kịch bản thêm hết toàn bộ loại thiết bị | Chưa chạy |
| U05-6 | SCR-QT-05 | Nhóm `Học viên cao học` đã khôi phục về `3` thiết bị, `10 giờ`, `Không có ngoại lệ` | Đạt |
| U06-1 | SCR-QT-06 | Bảng cột `Tên loại`, `Phí trả trễ mỗi ngày (VNĐ)`, định dạng `20.000 VNĐ`, phân trang `Hiển thị 1 – 20 trên tổng 39 · Trang 1 / 2` | Đạt |
| U06-2 | SCR-QT-06 | Nhập `12a` -> lỗi `Nhập số nguyên không âm`, không gọi API | Đạt |
| U06-3 | SCR-QT-06 | Nhập `21000` -> Lưu -> xác nhận -> banner `Đã lưu phí trả trễ của loại D18-V Loai E: 21.000 VNĐ mỗi ngày`, bảng cập nhật | Đạt |
| U06-4 | SCR-QT-06 | Đã khôi phục phí `D18-V Loai E` về `20.000 VNĐ` | Đạt |
| U07-1 | SCR-QT-07 | Bảng cột `Tên khung`, `Tỷ lệ (%)`, `Trạng thái`; khung đang dùng có nút `Thao tác` | Đạt |
| U07-2 | SCR-QT-07 | Thêm `D25L thử UI`, tỷ lệ `15,5` -> banner `Đã thêm khung phạt D25L thử UI: 15,5%`, bảng hiện `15,5%` | Đạt |
| U07-3 | SCR-QT-07 | Chưa lặp lại với chuỗi `15.5` trên UI (đã kiểm `15.5` qua API thật ở Q07-01) | Chưa chạy |
| U07-4 | SCR-QT-07 | Nhập `15.5abc` -> lỗi `Nhập tỷ lệ là số, ví dụ 15 hoặc 15,5`, không gọi API (chưa kiểm thêm `1.234,5`, `NaN`, `Infinity` trên UI) | Chưa chạy |
| U07-5 | SCR-QT-07 | Nhập `0` -> Lưu -> xác nhận -> API trả 422, hiện `Giá trị không hợp lệ nên chưa được lưu. Tỷ lệ phần trăm phải lớn hơn 0 và không vượt quá 100.` | Đạt |
| U07-6 | SCR-QT-07 | Tắt khung `D25L thử UI` -> xác nhận -> nhãn `Đã tắt`, dòng còn 2 nút `Sửa`, `Xóa` | Đạt |
| U07-7 | SCR-QT-07 | Xóa khung `D25L thử UI` -> xác nhận -> banner `Đã xóa khung phạt D25L thử UI` | Đạt |
| U07-8 | SCR-QT-07 | Nhánh 409 `KHUNG_PHAT_DA_DUNG_KHONG_XOA`: chưa có dữ liệu khung gắn biên bản/phiếu | Bị chặn |
| U08-1 | SCR-QT-08 | Đủ 8 trường trong một biểu mẫu, chỉ có một nút `Lưu` chung | Đạt |
| U08-2 | SCR-QT-08 | Khi tải ban đầu giờ mở/đóng đang có giá trị `07:00`/`17:00`; trạng thái cả hai giờ `null` được quan sát ở U08-7 (banner `Chưa thiết lập giờ quầy`) | Chưa chạy |
| U08-3 | SCR-QT-08 | Nhập `17:00` / `07:30` -> lỗi `Giờ mở cửa phải nhỏ hơn giờ đóng cửa` | Đạt |
| U08-4 | SCR-QT-08 | Chỉ nhập giờ mở `07:30` -> lỗi `Nhập giờ đóng cửa, hoặc để trống cả giờ mở cửa` | Đạt |
| U08-5 | SCR-QT-08 | Nhập `07:30` / `17:00` -> Lưu -> xác nhận -> banner `Đã lưu tham số hệ thống`; reload giữ `07:30` / `17:00`, mất banner cảnh báo | Đạt |
| U08-6 | SCR-QT-08 | Đặt `Thời gian giữ chỗ` = `0` -> xác nhận -> API 422, hiện `Giá trị không hợp lệ nên chưa được lưu. …`, reload giữ nguyên `30` | Đạt |
| U08-7 | SCR-QT-08 | Xóa cả hai giờ -> Lưu -> xác nhận -> banner cảnh báo `Chưa thiết lập giờ quầy` hiện lại | Đạt |
| U08-8 | SCR-QT-08 | Khôi phục đúng 8 giá trị ban đầu (`3, 30, 15, 2, 3, 5, 07:00, 17:00`) và xác minh lại sau script | Đạt |
| U09-1 | SCR-QT-09 | Đủ cột `Mã NV`, `Tên đăng nhập`, `Họ tên`, `Email` (`—` khi trống), `Trạng thái`, `Phòng` (`Chưa cấp phòng` khi rỗng) | Đạt |
| U09-2 | SCR-QT-09 | Tạo với mật khẩu `1234567` -> lỗi `Mật khẩu tối thiểu 8 ký tự` | Đạt |
| U09-3 | SCR-QT-09 | Tạo với `nvd25l01` -> API 409, lỗi `Tên đăng nhập đã tồn tại`, ô mật khẩu được xóa | Đạt |
| U09-4 | SCR-QT-09 | Chưa chạy ca trùng mã NV trên UI (đã kiểm API thật ở N09-03) | Chưa chạy |
| U09-5 | SCR-QT-09 | Sửa họ tên `nvd25l01` -> tên đăng nhập và mã NV chỉ đọc, banner `Đã lưu thông tin nhân viên nvd25l01` | Đạt |
| U09-6 | SCR-QT-09 | Cấp `Phòng Thiết bị A Cơ sở 1` -> hộp `Lưu quyền phòng` -> banner `Đã cập nhật quyền phòng của nhân viên nvd25l01`, cột Phòng cập nhật | Đạt |
| U09-7 | SCR-QT-09 | Bỏ chọn hết -> hộp xác nhận nêu `Danh sách phòng trống: nhân viên không còn thấy phòng nào.` -> cột Phòng `Chưa cấp phòng` | Đạt |
| U09-8 | SCR-QT-09 | Khóa `nvd25l01` -> xác nhận -> trạng thái `Bị khóa`, banner `Đã khóa tài khoản nhân viên nvd25l01` (quan sát ở S-3) | Đạt |
| U09-9 | SCR-QT-09 | Mở khóa `nvd25l01` -> xác nhận -> trạng thái `Hoạt động` | Đạt |
| U09-10 | SCR-QT-09 | Đặt lại mật khẩu: 7 ký tự báo lỗi; hợp lệ -> banner `Đã đặt lại mật khẩu cho nhân viên nvd25l01`; mở lại hộp thì ô mật khẩu rỗng | Đạt |
| U09-11 | SCR-QT-09 | Chưa kiểm tra trạng thái `Tạm khóa đăng nhập` trên UI (đã kiểm API thật ở N09-25, N09-26) | Chưa chạy |
| U09-12 | SCR-QT-09 | Chưa kiểm tra đầy đủ đối chiếu phạm vi QT/SV trên UI | Chưa chạy |
| S-1 | Hai phiên | Tab A cấp `Phòng Thiết bị A`; Tab B tải lại `/nv` hiển thị `Phòng Thiết bị A Cơ sở 1` | Đạt |
| S-2 | Hai phiên | Tab A thu hồi hết phòng; Tab B tải lại `/nv` và vào `/nv/phieu-yeu-cau` hiện `Bạn chưa được cấp quyền phòng thiết bị nào; liên hệ quản trị viên` | Đạt |
| S-3 | Hai phiên | Tab A khóa `nvd25l01`; Tab B tải lại `/nv` gặp 401 (khi làm mới phiên), xóa phiên và về `/dang-nhap` với thông điệp `Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại` | Đạt |
| S-4 | Hai phiên | Tab A mở khóa `nvd25l01`; Tab B đăng nhập lại vào được `/nv` | Đạt |
| S-5 | Hai phiên (3 tab) | Chưa chạy ca xung đột 409 `TRANG_THAI_KHONG_HOP_LE` giữa 2 tab QT | Chưa chạy |

## 5. Bàn phím, focus, form lỗi, menu, 1024 px

| Mã | SCR-QT-05 | SCR-QT-06 | SCR-QT-07 | SCR-QT-08 | SCR-QT-09 | Ghi chú |
|---|---|---|---|---|---|---|
| K-1..K-4 (bàn phím, menu Thao tác, dialog, ConfirmDialog) | Đạt | Chưa chạy | Đạt | Chưa chạy | Đạt | `Enter`/`Space`/`ArrowDown`/`Esc` ở menu Thao tác; `ConfirmDialog` focus mặc định tại `Hủy` (`Enter` không tự ghi) |
| K-5 (chống gửi đúp) | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | — |
| F-1..F-3 (form lỗi & dọn mật khẩu) | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Đạt (F-3) | U09-3, U09-10 xác nhận ô mật khẩu được xóa; F-1/F-2 đầy đủ chưa kiểm hết 5 màn hình |
| E.3 menu theo trạng thái | — | — | Đạt | — | Đạt | QT-07: Đang dùng có menu, Đã tắt chỉ còn Sửa/Xóa; QT-09: Hoạt động (`Khóa` cuối, không `Mở khóa`), Bị khóa (không `Khóa`) |
| E.4 1024 px (và 1280 px) | Đạt | Đạt | Đạt | Đạt | Đạt | Cả 5 màn hình `scrollWidth <= clientWidth` là `true` ở 1024×768 và 1280×800 (QT-09 bảng cuộn ngang nội bộ, trang không tràn) |
| E.6 TC-14 (chữ có dấu) | Đạt | Đạt | Đạt | Đạt | Đạt | Không lỗi font `\uFFFD` |
| E.6 TC-10 (mất kết nối khi đọc), TC-02/04/15 | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Chưa chạy | Nhánh mất kết nối khi ghi: kiểm bằng fixture, chưa dựng trên API thật |

## 6. Lệnh kiểm chứng

| Lệnh | Mốc đầu | Kết quả cuối | Ghi chú |
|---|---|---|---|
| `npm run gen:api` + `git diff --exit-code` | Đạt (exit 0) | Đạt (exit 0) | `schema.d.ts` không lệch `frontend/web/openapi/openapi.yaml` |
| `npm run lint` | Đạt (exit 0) | Đạt (exit 0) | 0 lỗi |
| `npm run format:check` | Không đạt (38 file) | Không đạt (38 file) | Toàn bộ 38 file đều nằm ngoài `cau-hinh/` và `tai-khoan-nhan-vien/` (không sửa ngoài phạm vi) |
| `npm run typecheck` | Đạt (exit 0) | Đạt (exit 0) | 0 lỗi |
| `npm run test` | Đạt (62 file, 775 test) | Đạt (62 file, 775 test) | Test fixture/đơn vị |
| `npm run build` | Đạt (lần 2, exit 0) | Đạt (lần 2, exit 0) | Next.js 16.4.3 cảnh báo khuyến nghị nâng cấp bảo mật |

Kiểm tra tĩnh FC 10.3 (`route.ts`/`middleware.ts`/`proxy.ts` và class màu/cỡ thô): rỗng (Đạt).

## 7. Sai lệch phát hiện

| Mã | Mô tả | Tái hiện | Owner | Xử lý |
|---|---|---|---|---|
| N09-07, N09-11 | `GET /api/v1/quay/phieu-yeu-cau-muon?maPhong=...` khi NV chưa được cấp quyền phòng trả `HTTP 200` (danh sách rỗng) thay vì `403 PHONG_CHUA_CAP_QUYEN` như kỳ vọng ban đầu của script | Chạy `d25l-nhanvien.mjs` ca N09-07 và N09-11 | Vương (BE — `Modules/MuonTra`, `TraCuuEndpoints.cs`) | Đã đóng — Vương (BE) xác nhận giữ nguyên HTTP 200 rỗng theo `Backend-Conventions.md` (`UC06_DsQuay_MaPhongNgoaiQuyenHoacNvChuaCapPhong_TraRong`); 403 chỉ áp dụng cho API chi tiết/thao tác theo mã đối tượng |

Lệch hợp đồng đã biết: `frontend/web/openapi/openapi.yaml` và `backend/docs/04-api/openapi.yaml` khác nhau một dòng mô tả `SO_LUONG_KHA_DUNG_THAY_DOI` (Thịnh/Khôi xử lý; không thuộc D25-L).

## 8. Việc còn OPEN

| Việc | Cần ai | Điều kiện đóng |
|---|---|---|
| Q07-05: kiểm `GET /quay/khung-phat` bằng tài khoản NV độc lập sau khi tắt khung | Long / QA | Có tài khoản NV hoạt động riêng (`D25L_NV_USER`) |
| U07-8 / `KHUNG_PHAT_DA_DUNG_KHONG_XOA`: kiểm 409 thật khi xóa khung đã gắn biên bản/phiếu | Vương / Khôi (BE) + Long | Có dữ liệu khung phạt đã tham chiếu bởi biên bản/phiếu trong CSDL test |
| Các ca UI/A11y chưa chạy (`U05-5`, `U07-3`, `U09-4`, `U09-11`, `S-5`, `K-5`, `F-1/F-2`, `TC-10`, `TC-02/04/15`) | Long / QA | Chạy bổ sung trên trình duyệt nếu cần phủ 100% |
| `npm run format:check` đỏ sẵn 38 file ngoài phạm vi D25-L | Thịnh / toàn đội | Chạy format riêng ở PR dọn dẹp chung |

## 9. Bàn giao cho Thịnh

- **Mã màn hình:** `SCR-QT-05`, `SCR-QT-06`, `SCR-QT-07`, `SCR-QT-08`, `SCR-QT-09` (đầu mỗi `*Screen.tsx` có chú thích mã).
- **Vùng file:** `frontend/web/src/features/quan-tri/cau-hinh/`, `frontend/web/src/features/quan-tri/tai-khoan-nhan-vien/` (+ test cạnh tệp).
- **PR:** nhánh `test/uf-qt-02-tich-hop-that-quan-tri` (tách từ `feature/uf-qt-03-quyen-phong-khoa-mat-khau`, base commit `92cee87`; chưa push/tạo PR).
- **Payload mẫu (đã đối chiếu với phản hồi API thật ở mục 2–3):**

| Thao tác | Yêu cầu | Thân | Phản hồi thành công thật |
|---|---|---|---|
| `qtLayQuyDinhMuon` | `GET /quan-tri/cau-hinh/quy-dinh-muon` | — | `200` `{ "dsNhom": [ { "maNhom", "tenNhom", "soThietBiToiDa", "thoiGianMuonToiDaGio", "dsNgoaiLeTheoLoai": [...] } ] }` (4 nhóm) |
| `qtCapNhatQuyDinhMuon` | `PUT /quan-tri/cau-hinh/quy-dinh-muon` | `{ "maNhom", "soThietBiToiDa", "thoiGianMuonToiDaGio", "dsNgoaiLeTheoLoai": [ { "maLoai", "thoiGianMuonToiDaGio" } ] }` | `200` một nhóm |
| `qtCapNhatPhiTre` | `PUT /quan-tri/cau-hinh/phi-tre/{maLoai}` | `{ "phiTreMoiNgay": 50000 }` | `200` `{ "maLoai", "phiTreMoiNgay": 50000 }` |
| `qtTaoKhungPhat` | `POST /quan-tri/cau-hinh/khung-phat` | `{ "tenKhung": "D25L thử", "tyLePhanTram": 15.5 }` | `201` `{ "maKhung", "tenKhung", "tyLePhanTram": 15.5, "dangSuDung": true }` |
| `qtSuaKhungPhat` | `PUT /quan-tri/cau-hinh/khung-phat/{ma}` | `{ "tenKhung", "tyLePhanTram": 33.33 }` | `200` |
| `qtTatKhungPhat` | `POST /quan-tri/cau-hinh/khung-phat/{ma}/tat` | — | `200` `dangSuDung: false` |
| `qtXoaKhungPhat` | `DELETE /quan-tri/cau-hinh/khung-phat/{ma}` | — | `204` |
| `qtLayThamSo` / `qtCapNhatThamSo` | `GET`/`PUT /quan-tri/cau-hinh/tham-so` | 8 trường (hai giờ `HH:mm` hoặc `null`) | `200`, giờ trả về `HH:mm:ss` (vd `07:30:00` / `17:00:00`) hoặc `null` |
| `qtTaoNhanVien` | `POST /quan-tri/nhan-vien` | `{ "tenDangNhap": "nvd25l01", "matKhau": "<>=8 ký tự>", "hoTen", "maNV": "NVD25L01", "email": null }` | `201` `{ "maNguoiDung", "maNV", "tenDangNhap", "hoTen", "email", "trangThaiKhoa": "HOAT_DONG", "dsPhong": [] }` |
| `qtSuaNhanVien` | `PUT /quan-tri/nhan-vien/{ma}` | `{ "hoTen", "email" }` | `200` |
| `qtCapNhatQuyenPhong` | `PUT /quan-tri/nhan-vien/{ma}/quyen-phong` | `{ "dsMaPhong": [ "{maPhong}" ] }` (`[]` = thu hồi hết) | `200` |
| `qtKhoaNhanVien` / `qtMoKhoaNhanVien` | `POST .../khoa`, `.../mo-khoa` | — | `200` (`BI_KHOA` / `HOAT_DONG`) |
| `qtDatLaiMatKhauNhanVien` | `POST .../dat-lai-mat-khau` | `{ "matKhauMoi": "<>=8 ký tự>" }` | `204` |

- **Bằng chứng:** mục 2–6 của biên bản này.
- **Lỗi thuộc shared core/hợp đồng chuyển Thịnh:** Không có lỗi mới thuộc shared core; chỉ có lệch hợp đồng đã biết từ trước (`openapi.yaml` web/backend lệch một dòng mô tả `SO_LUONG_KHA_DUNG_THAY_DOI`) và 38 file ngoài phạm vi chưa format Prettier.
- **Điều cần Thịnh review ở D28-T:** rà soát các ca OPEN còn lại (`Q07-05`, `U07-8`, các ca UI phụ) và cảnh báo format 38 file chung; mục `N09-07`/`N09-11` đã được Vương (BE) xác nhận đóng.

## 10. Dữ liệu thử còn lại

| Dữ liệu | Trạng thái cuối | Ghi chú |
|---|---|---|
| Tài khoản `nvd25l01` | `BI_KHOA`, không phòng | Hệ thống không có thao tác xóa tài khoản |
| Tham số hệ thống | Đã khôi phục: khớp | Giờ quầy ban đầu: `07:00` / `17:00` |
| Quy định mượn, phí trả trễ | Đã khôi phục | Khớp ảnh chụp ban đầu |
| Khung phạt thử | Đã xóa | Cả khung tạo bởi script lẫn khung `D25L thử UI` |
