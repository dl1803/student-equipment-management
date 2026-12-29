# D40-V — Bàn giao module và bằng chứng kiểm thử MuonTra

Người lập: Nguyễn Đại Vương · Ngày: 22/12/2026 · Giờ thực tế: 13:59–14:03 · Trạng thái: chờ review (Khôi)

## 1. Phiên bản bàn giao

| Hạng mục | Giá trị |
|---|---|
| `HEAD` bàn giao (`develop`) | `3bb848c3487857661847b1a62f472196cdd32226` |
| So mã với build D39 và bản Live | Ba lệnh `diff` không có tệp thay đổi: mã backend/db/tests/docs trùng với build D39-V (`18e93096`), D39-K/D39-N (`111a9db6`) và bản Render Live (`b7e561f2`) |
| Build D39 | D39-V: `18e93096df321d5c14412eb47d38c6807d645b84`; D39-K, D39-N: `111a9db6ab61cc63a9e6c1aa7e9e3e2106318e85` |
| Render Live theo D39-K | `b7e561f20d31d543ac78cb06b05a0908961d6c6d` |
| D39-V đã gộp `develop` | Đã gộp vào `develop` (PR #231, merge commit `3bb848c3487857661847b1a62f472196cdd32226`) |
| `schema.sql` (SHA-256, LF) | `1CAF39D21926629FC91904890CE11C5B09D1BF46C7F59DF6237ED108DFFD5EB3` |
| `openapi.yaml` backend và web (SHA-256, LF) | `AFCB3EC67CDEF9C3E7A9F1687C01D02D40B4F32A1E2CB120512C0DAA9F527419` |

## 2. Gói bàn giao

| Nội dung | Vị trí |
|---|---|
| Mã nghiệp vụ (27 thao tác, J1, J2, J4, J5) | `backend/src/Modules/MuonTra/QuanLyMuonTra.Modules.MuonTra/` |
| Contracts của module | `backend/src/Modules/MuonTra/QuanLyMuonTra.Modules.MuonTra.Contracts/` |
| Cổng khả dụng, khóa, hạn trả | `backend/src/QuanLyMuonTra.SharedKernel/Contracts/`: `IAvailabilityService`, `IAdvisoryLockService`, `IBoTinhHanTra`, `ViTriSanSangDto` |
| Unit test | `backend/tests/QuanLyMuonTra.UnitTests/MuonTra/` |
| Test tích hợp, tương tranh và 18 fixture | `backend/tests/QuanLyMuonTra.IntegrationTests/MuonTra/` |
| Dữ liệu nền | `backend/db/seed-required/quy-dinh-bat-buoc.sql`, `backend/db/seed-demo/C3-du-lieu-thu.sql` |
| Kịch bản tải | `backend/tests/load/nfr03-tai-100vu.js`, `backend/tests/load/xuat-du-lieu-do.sql` |
| Cách tạo dữ liệu, lệnh test, mốc thời gian, tái hiện cạnh tranh | [D38-V](D38-V-ban-giao-huong-dan-nghiep-vu-va-du-lieu-muontra.md) |
| Sơ đồ nghiệp vụ, G1, G2 | [Bản đồ nghiệp vụ](ban-do-nghiep-vu-muon-tra.md) |
| Truy vết UC, FR, BR, thao tác | [D30-V](D30-V-ban-giao-chot-chuc-nang-va-truy-vet-muontra.md) |
| Hợp đồng C2, C5, C9 | [C2-C5-C9](C2-C5-C9-contracts.md) |

### 2.1 Bộ tính phí đã chuyển sở hữu cho Khôi

`backend/src/Modules/ViPham/QuanLyMuonTra.Modules.ViPham/Domain/TinhPhi.cs` do Vương viết ở D04-V. Từ D14, thư mục `ViPham` thuộc Khôi ([D13-K](D13-K-ra-soat-nen-tang-va-ban-giao-vipham.md) mục 8.1). Test `TinhPhi*` nằm ở `backend/tests/QuanLyMuonTra.UnitTests/ViPham/`.

`BoTinhHanTra` (tính hạn trả) vẫn ở `MuonTra/Domain`, thuộc Vương.

### 2.2 Ranh giới sở hữu và phối hợp

| Quan hệ | Nội dung |
|---|---|
| Vương sở hữu | Schema `muon_tra`, handler và job `MuonTra`, khả dụng, khóa, FIFO, Contracts của module |
| `MuonTra` dùng module khác | Qua Contracts của `DanhMuc`, `SinhVien`, `QuyDinh`, `TaiKhoan`, `ThongBao`; đổi trạng thái thiết bị qua `IThietBiService` |
| `MuonTra` đọc SQL trực tiếp | Bảng `danh_muc`, `sinh_vien` (có khóa dòng `FOR UPDATE`), `vi_pham` (hiển thị biên bản theo phiếu), `nhat_ky` (thời điểm ghi nhận mất, BR-60); không sở hữu các bảng này |
| Module khác dùng `MuonTra` | `ViPham`, `BaoTri`, `DanhMuc`, `Api` qua reader, port, provider và sự kiện đã công bố |

## 3. Kết quả kiểm thử

| Nhóm | Đạt / Lỗi / Bỏ qua / Tổng | Nguồn | Mức kiểm chứng |
|---|---|---|---|
| Định dạng, build Release | format exit 0; build 0 cảnh báo, 0 lỗi | D40, `HEAD` | Build thực tế |
| Unit toàn bộ | 642 / 0 / 0 / 642 | D40, `HEAD` | Unit |
| Kiến trúc | 7 / 0 / 0 / 7 | D40, `HEAD` | Kiến trúc |
| Unit `MuonTra` | 225 / 0 / 0 / 225 | TRX D39-V | Unit |
| Unit `TinhPhi*` | 53 / 0 / 0 / 53 | TRX D39-V | Unit (sở hữu Khôi) |
| Tích hợp `MuonTra` | 376 / 0 / 0 / 376 | TRX D39-V | PostgreSQL thật, host test |
| Tương tranh NFR-06 | 20 / 0 / 0 / 20; `chongLan=True` 150, `False` 0 | TRX D39-V | PostgreSQL thật, barrier |
| Tích hợp toàn hệ thống | 1118 / 0 / 9 / 1127 | TRX D39-V | PostgreSQL thật, host test |
| Migration | 7 / 0 / 0 / 7 | D39-V | PostgreSQL thật |

9 ca bỏ qua (4 Supabase Storage, 2 email thật, 3 đo hiệu năng) là chưa kiểm chứng. Các kết quả trên không phải nghiệm thu Render Live, Android hay web thật.

Gói bằng chứng ngoài Git: `D40-V-goi-bang-chung.zip`, SHA-256 `2EF7973522E67EA4EE63520AF6429D10BE8104199AB7BBFFE623B3031BF53D30`. Quét bí mật: 0 hit (không phát hiện bí mật). Chi tiết môi trường D39: [D39-V](D39-V-ban-giao-kiem-ban-dung-sach-va-dien-tap-du-lieu.md).

## 4. Truy vết 17 UC

Số ca lấy từ D39-V mục 4 (đạt / lỗi / bỏ qua). "Sở hữu" là phần mã do người đó phụ trách.

| UC | Vai trò của Vương | Task lõi | Đạt / Lỗi / Bỏ qua | Giới hạn còn lại |
|---|---|---|---|---|
| UC-01 | Sở hữu | D05-V | 10 / 0 / 1 | NFR-03 không đạt |
| UC-02 | Sở hữu | D06-V | 41 / 0 / 0 | K-136 |
| UC-03 | Sở hữu | D12-V | 47 / 0 / 0 | E2E-2 Live chưa kiểm chứng |
| UC-05 | Sở hữu lịch sử mượn; biên bản thuộc Khôi | D11-V, D14-K | 8 / 0 / 0 | |
| UC-06 | Sở hữu | D07-V, D10-V | 49 / 0 / 0 | K-136 |
| UC-07 | Sở hữu | D08-V, D09-V, D10-V | 105 / 0 / 0 | K-136, QĐ-35V-3 |
| UC-08 | Sở hữu | D14-V, D15-V, D16-V | 49 / 0 / 0 | |
| UC-09 | Phối hợp: reader, port MAT; bộ tính phí đã chuyển | D04-V, D14-K đến D19-K | 133 / 0 / 0 | |
| UC-10 | Sở hữu | D12-V, D13-V, D18-V, D19-V | 27 / 0 / 0 | E2E-2 Live chưa kiểm chứng |
| UC-11 | Phối hợp: khóa khả dụng, FIFO | D13-N đến D15-N, D24-N | 86 / 0 / 0 | G3 chưa nối ở web |
| UC-12 | Phối hợp: provider tham chiếu, khóa khả dụng | D02-N đến D11-N, D22-N | 237 / 0 / 1 | |
| UC-13 | Phối hợp: đọc quy định | D03-N, D06-N, D11-N, D22-N | 120 / 0 / 0 | |
| UC-14 | Không sở hữu (dùng kiểm quyền phòng) | D06-K | 41 / 0 / 0 | |
| UC-15 | Phối hợp: khóa khả dụng | D16-N | 20 / 0 / 0 | |
| UC-16 | Không sở hữu | D17-N đến D21-N, D26-N | 90 / 0 / 0 | |
| UC-17 | Sở hữu J1, J2, J4, J5; job khác thuộc Khôi, Lợi | D17-V, D18-V, D10-K đến D12-K, D17-K, D16-N, D24-K | 121 / 0 / 2 | Email thật, Render ngủ, hai instance chưa kiểm |
| UC-19 | Không sở hữu | D04-K, D05-K, D07-K | 53 / 0 / 0 | |

Ngoài phạm vi giai đoạn 1, không ghi hoàn thành: UC-04, UC-18, UC-20, UC-21, UC-22, UC-23, UC-24.

## 5. Điểm còn mở

### 5.1 Thuộc hoặc liên quan `MuonTra`

| Mã | Nội dung | Trạng thái | Chủ |
|---|---|---|---|
| K-136 / K-143 | 5 handler trả HTTP 500 nếu nhóm SV chưa có quy định mượn chung. Trước mỗi đợt dùng phải kiểm không nhóm nào thiếu | Ràng buộc vận hành | Vương, Khôi |
| QĐ-35V-1 | Mã đã áp dụng phương án A cho BR-36; sổ `C0` chưa ghi | Chờ ghi sổ | Khôi |
| QĐ-35V-2 | Tài liệu viết `han_giu_cho < now`, mã dùng `<=` | OPEN | Nhóm |
| QĐ-35V-3 | Lượt thua giao cùng thiết bị: tài liệu 409 `THIET_BI_DA_DUOC_GIAO`, test ghi nhận 422 `THIET_BI_KHONG_SAN_SANG` | OPEN | Nhóm |
| O4–O7, O9 | Quyết định đang áp dụng, xem bản đồ nghiệp vụ mục 4 | Chờ nhóm xác nhận | Nhóm |
| OPEN-5 | Chưa đủ ca 403 riêng theo chủ dữ liệu hoặc phòng cho 17 thao tác; D33-V đã kiểm một phần trên Live | Chưa xác minh đủ | Vương |
| NFR-03 | p95 vượt 1500 ms trên Render free (D28-V), chưa đo lại | Không đạt | Nhóm |
| E2E-2 Live | Mới đạt trên host test (D37-V, 70/70) | Chưa kiểm chứng | Vương, Khôi |
| NFR-08 | Email thật, dịch vụ ngủ, hai instance | Chưa kiểm chứng | Khôi, nhóm |
| K-113 | Chưa xuất `openapi.json` từ mã làm artifact | OPEN | Nhóm |

### 5.2 Ngoài `MuonTra`, ảnh hưởng GO/NO-GO

| Mã | Nội dung | Chủ | Nguồn |
|---|---|---|---|
| K38T-01 | Vercel phục vụ bản dựng cũ | Thịnh | D39-K, D38-T |
| G3 | Màn NV-14 chưa gọi `GET /quay/bao-tri/dang-mo` | Thịnh | D39-K, mã web |
| F-2 | `openapi.yaml` Android thiếu `dang-mo`, `409 DA_DANG_KY_CHO` | Long | Đối chiếu tệp, D38-L |
| D39-L, D39-T | Chưa có trong nhánh `origin/develop` | Long, Thịnh | `develop` |
| G35-A03 đến A09 | Lỗi và hạn chế Android | Long, nhóm | D38-L |
| Seed QT | `Seed__AdminUser`, `Seed__AdminPassword` còn trên Render | Khôi | D39-K |
| K-114 | Live gửi email thật trong khi dữ liệu còn địa chỉ mẫu | Khôi, nhóm | D38-K, D39-K |
| K-129 | Chưa tự động hóa migrator trên pipeline | Khôi | D38-K |
| NuGet | Không có lock file, gói bàn giao yêu cầu khóa phiên bản phụ thuộc | Khôi | D39-V R8 |

## 6. Đánh giá GO/NO-GO theo tiêu chí kế hoạch mục 5

| Tiêu chí | Bằng chứng | Đánh giá |
|---|---|---|
| Đủ 17 UC và ma trận trong phạm vi trên bản ứng viên | Backend: mục 3, 4. Client: còn G3, thiếu nghiệm thu thật D39 | Chưa đạt |
| Không còn lỗi chặn mất dữ liệu, sai quyền, sai tiền, không hoàn thành luồng | BR-36, BR-60 đã có mã sửa; còn G3, K38T-01, OPEN-5 | Chưa đạt |
| CI, build sạch | Backend đạt (D39-K, D39-V, D39-N); Android, web xem mục 5.2 | Đạt phần backend |
| Hướng dẫn, migration, seed, sao lưu, artefact đồng bộ | D38-K, D38-V, D38-N, D39; Android lệch hợp đồng | Đạt một phần |
| Giới hạn hạ tầng được ghi và nhóm quyết định | NFR-03, Render free đã ghi; chưa thấy quyết định | Chưa đạt |

Theo quy định "thiếu điều kiện thì NO-GO", bằng chứng hiện có chưa đủ để ghi GO cho toàn hệ thống. Riêng backend `MuonTra` đạt test trên PostgreSQL thật qua host test, với giới hạn ở mục 5.1.

Kết luận chung của nhóm: xem mục 7. Thời điểm và kênh nộp không quyết định trong biên bản này.

## 7. Kết quả review nhóm

Chưa họp.
