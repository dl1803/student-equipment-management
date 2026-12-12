# D30-N — Bàn giao chốt bốn module và bộ dữ liệu nghiệm thu

Người lập: Trần Lê Đức Lợi · Ngày: 12/12/2026 · Nhánh: `feature/finalize-four-modules-acceptance-data` · Trạng thái: chờ review

Commit 1 (`4c29f7c`): `backend/db/nap-du-lieu-nghiem-thu-bao-cao.ps1` · Commit 2 (`11502f9`): `backend/db/so-sanh-bao-cao-nghiem-thu.ps1` và 11 tệp kết quả chuẩn.

## 1. Phạm vi đã làm

- Đối chiếu 33 thao tác của bốn module (Danh mục, Quy định, Bảo trì, Báo cáo) giữa mã endpoint, `openapi.yaml`, `C0-manifest-operation.csv` và ma trận phân quyền.
- Kiểm tra `dotnet format --verify-no-changes --no-restore` (mã thoát `0`), build toàn bộ solution ở cấu hình `Release` (`0 Warning(s)`, `0 Error(s)`), và chạy bộ kiểm hồi quy unit + integration của bốn module.
- Ghi nhận trạng thái **BLOCKED** cho mục **G3** (chưa có quyết định chốt của nhóm, không tự thêm GET mới hay sửa `openapi.yaml`).
- Tạo CSDL nghiệm thu riêng, trống (`d30n_nghiem_thu`) từ `schema.sql`, viết script nạp bộ dữ liệu nghiệm thu từ 5 fixture D17–D19-N (`nap-du-lieu-nghiem-thu-bao-cao.ps1`), tạo 11 tệp CSV kết quả chuẩn và script đối chiếu HTTP (`so-sanh-bao-cao-nghiem-thu.ps1`) cho 6 báo cáo ở 3 định dạng (`json`, `csv`, `xlsx`).

## 2. Đối chiếu 33 thao tác

Đếm trực tiếp số `.Map(Get|Post|Put|Delete)(` trong các tệp endpoint của `QuanLyMuonTra.Api`:

| Module | Tệp endpoint | Số thao tác |
|---|---|---|
| Danh mục | `backend/src/QuanLyMuonTra.Api/DanhMuc/DanhMucEndpoints.cs` | 15 |
| Cấu hình (Quy định) | `backend/src/QuanLyMuonTra.Api/QuyDinh/QuyDinhEndpoints.cs` | 11 |
| Bảo trì + thanh lý | `backend/src/QuanLyMuonTra.Api/BaoTri/BaoTriEndpoints.cs` | 6 |
| Báo cáo | `backend/src/QuanLyMuonTra.Api/BaoCao/BaoCaoEndpoints.cs` | 1 |
| **Tổng** | | **33** |

Kết quả chạy test hợp đồng:

| Lệnh / Bộ lọc | Đạt | Lỗi | Bỏ qua | Tổng |
|---|---|---|---|---|
| `QuanLyMuonTra.IntegrationTests` (`BonModuleDoiChieuOpenApiTests`, `ManifestOperationTests`, `MaTranPhanQuyenOpenApiTests`, `LuocDoOpenApiTests`, `BaoCaoOpenApiSchemaTests`) | 11 | 0 | 0 | 11 |
| `QuanLyMuonTra.UnitTests` (`BonModuleEnumOpenApiTests`) | 3 | 0 | 0 | 3 |

## 3. Hồi quy bốn module

| Bộ kiểm thử | Phạm vi lọc | Đạt | Lỗi | Bỏ qua | Tổng |
|---|---|---|---|---|---|
| `QuanLyMuonTra.UnitTests` (`-c Release --no-build`) | `DanhMuc`, `QuyDinh`, `BaoTri`, `BonModuleEnumOpenApiTests` | 268 | 0 | 0 | 268 |
| `QuanLyMuonTra.IntegrationTests` (`-c Release --no-build`) | `DanhMuc`, `QuyDinh`, `BaoTri`, `BaoCao`, `Contracts` | 274 | 3 | 3 | 280 |

Chi tiết 3 ca bỏ qua và 3 ca lỗi trong `IntegrationTests`:
- **3 ca bỏ qua (có chủ đích):** `D25NDoTruyVanCsdlTests` (2 ca) và `D26NDoXuatBaoCaoCsdlTests` (1 ca) — các ca đo hiệu năng chỉ chạy khi bật cấu hình benchmark.
- **3 ca lỗi do dữ liệu trong DB Test dùng chung (`ConnectionStrings:Test`), không phải lỗi mã bốn module:**
  - `DanhMucReaderCsdlTests.UC12_LayThietBi_NamTinhTrangTrongDuLieuThu_TraDungMaTinhTrang`
  - `DsQuanTriCsdlTests.UC12_DsThietBi_ChiTietNhaCungCapVaGiaTriHienHanh`
  - `DsQuanTriCsdlTests.UC12_DsThietBi_LocTheoTinhTrangVaTenKhongPhanBietHoaThuong`
  - Nguyên nhân quan sát từ thông báo lỗi: bản ghi `TEST-LAP-001` trên DB Test dùng chung đang có `tinh_trang = DANG_BAO_TRI_SUA_CHUA` thay vì `SAN_SANG` như kỳ vọng ban đầu của dữ liệu mẫu. Không sửa mã nguồn hay test của bốn module.

## 4. G3 và các mục còn mở

| Mục | Trạng thái | Ghi chú |
|---|---|---|
| **G3** | **OPEN / BLOCKED** | Chưa có GET trả hồ sơ bảo trì mở của thiết bị (`maBaoTri` chỉ có trong phản hồi `POST /api/v1/quay/bao-tri`). Chờ nhóm (Lợi, Khôi, Thịnh) chốt trước khi sửa YAML, client sinh, dữ liệu thử và test ở một task riêng. |
| **K-136** | **OPEN** | Nhóm sinh viên chưa có quy định mượn chung (`ma_loai IS NULL`); chờ nhóm chốt, không tự sửa. |
| **F-4, F-6, F-7** | **OPEN** | Các mục hợp đồng OpenAPI của bốn module đang chờ nhóm chốt. |
| **F-9** | **Đã đóng (`K-138`)** | Đã xử lý trong D29-K (`D29-K-ban-giao-sua-loi-xac-thuc-ha-tang-vipham.md`, PR #171 đã gộp vào `develop`). |
| **D29-K** | **Đã có bàn giao** | Đã có tệp `backend/docs/05-delivery/D29-K-ban-giao-sua-loi-xac-thuc-ha-tang-vipham.md` trên `develop`. |
| **Lệch OpenAPI frontend** | **Chờ đồng bộ (R2)** | `frontend/web/openapi/openapi.yaml` lệch `backend/docs/04-api/openapi.yaml` 1 dòng mô tả (`SO_LUONG_KHA_DUNG_THAY_DOI`); không sửa trong D30-N. |

## 5. DB nghiệm thu

- **Tên CSDL:** `d30n_nghiem_thu` (tạo mới, tách biệt hoàn toàn với `ConnectionStrings:Test` và DB triển khai).
- **Cách dựng và nạp:**
  1. Dựng cấu trúc bằng [schema.sql](../03-database/schema.sql).
  2. Nạp dữ liệu bằng [nap-du-lieu-nghiem-thu-bao-cao.ps1](../../db/nap-du-lieu-nghiem-thu-bao-cao.ps1) (dùng 5 fixture `D17-N`–`D19-N` và câu bổ sung `lich_su_gia_tri` cho thiết bị `D17-TB-%`, `D18-TB-%` trong `--single-transaction`; từ chối nạp nếu DB đích đã có thiết bị hoặc phiếu mượn).

| Bảng | Số dòng |
|---|---|
| `danh_muc.thiet_bi` | 33 |
| `muon_tra.phieu_muon` | 18 |
| `muon_tra.chi_tiet_phieu_muon` | 28 |
| `vi_pham.bien_ban_vi_pham` | 8 |
| `vi_pham.vi_pham` | 9 |
| `bao_tri.bao_tri_sua_chua` | 5 |
| `bao_tri.quyet_dinh_thanh_ly` | 2 |
| `bao_tri.chi_tiet_thanh_ly` | 3 |
| `danh_muc.lich_su_gia_tri` | 39 |
| `sinh_vien.sinh_vien` | 8 |

Chuỗi kiểm tra tổng hợp: `33|18|28|8|9|5|2|3|39|8`.

## 6. Kết quả chuẩn sáu báo cáo

- **Thư mục kết quả chuẩn:** [D30-N-ket-qua-chuan](../../db/seed-demo/D30-N-ket-qua-chuan) gồm **11 tệp CSV** (`tinh-trang-kho.V0.csv`: 16 dòng; `qua-han.V0.csv`: 9 dòng, `V1`: 2 dòng; `hu-hong-mat.V0.csv`: 12 dòng, `V1`: 3 dòng; `tan-suat-muon.V0.csv`: 6 dòng, `V1`: 2 dòng; `vi-pham-sinh-vien.V0.csv`: 3 dòng, `V1`: 2 dòng; `bao-tri-thanh-ly.V0.csv`: 8 dòng, `V1`: 2 dòng). Biến thể `V2` (`2030-01-01` đến `2030-01-31`) kỳ vọng 0 dòng.
- **Script đối chiếu HTTP:** [so-sanh-bao-cao-nghiem-thu.ps1](../../db/so-sanh-bao-cao-nghiem-thu.ps1), thực hiện **48 phép kiểm** (6 báo cáo, `V0`/`V1`/`V2` với `tinh-trang-kho` chỉ có `V0`, mỗi biến thể 3 định dạng `json`, `csv`, `xlsx`):
  - `json`: kiểm tra trường `dsDong` tồn tại và là mảng, sau đó so số phần tử với tệp chuẩn.
  - `csv`: kiểm tra tệp không rỗng và khớp dòng tiêu đề với tệp chuẩn `V0`, sau đó so từng dòng, từng ô (cột `Số ngày trễ` của `qua-han` tính động theo giờ Việt Nam tại thời điểm gọi API).
  - `xlsx`: so số dòng dữ liệu với tệp chuẩn.
- **Lưu ý vận hành khi chạy nghiệm thu:** Khi khởi chạy API trỏ vào `d30n_nghiem_thu` để đối chiếu, **bắt buộc tắt scheduler** (`$env:Scheduler__Bat = 'false'`), vì fixture `D17-N-du-lieu-thu-qua-han.sql` có phiếu `PM-261128-917006` đang ở trạng thái `DANG_MUON` với `hen_tra` trong quá khứ — nếu scheduler bật, Job J2 sẽ tự động chuyển phiếu này sang `QUA_HAN` làm `qua-han` `V0` tăng từ 9 lên 10 dòng.
- **Kết quả chạy thực tế trên API trỏ vào `d30n_nghiem_thu`:** `Tong: 48 phep kiem, 0 khong dat.` (đạt 48/48, Commit 2 `11502f9`).

## 7. Việc chưa kiểm chứng

- **Cập nhật hợp đồng G3 đã duyệt:** **BLOCKED** do G3 đang ở trạng thái OPEN.
- **3 ca `DanhMuc` trên DB Test dùng chung:** chưa chạy lại trên một DB Test sạch hoàn toàn (đang lỗi do trạng thái `TEST-LAP-001` trên DB dùng chung bị thay đổi).
- **Toàn bộ solution ngoài bốn module:** chưa chạy lệnh `dotnet test -c Release --no-build` không lọc cho các module khác.
- **Đối chiếu từng ô của `json` và `xlsx` qua HTTP:** script D30-N chỉ kiểm tra số dòng cho `json`/`xlsx` (đối chiếu giá trị chi tiết đã do bộ test tích hợp `BaoCaoDoiChieuDuLieuThatTests` và `XuatBaoCaoCsdlTests` kiểm).
- **CI trên GitHub PR:** chưa kiểm chứng (chờ đẩy nhánh và mở PR).
