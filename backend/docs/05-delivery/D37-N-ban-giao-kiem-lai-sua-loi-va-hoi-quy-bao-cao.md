# Bàn giao D37-N — Kiểm lại sửa lỗi ngày 36 và hồi quy xuất báo cáo

## 1. Phạm vi và môi trường
- Task: D37-N (UC-11–13, 15, 16; API-Notes mục 9). Người thực hiện: Trần Lê Đức Lợi (BE).
- Ngày/giờ thực tế: 2026-12-19 13:09 +07:00.
- Nhánh: `feature/reverify-fixes-and-report-regression`; HEAD `develop`: `3ce9970b77141d60080c1b4fe40bc44538ec8efe`.
- Bản ứng viên (theo D37-K): `develop` `64f397761ab1d07098acd809b4c83eea5e6ffd7b` (`git merge-base --is-ancestor` trả mã `0`); `main` `b7e561f20d31d543ac78cb06b05a0908961d6c6d`; Render `dep-dciv3ruq1p3s73eo5pdg`.
- Đối chiếu mã `main` `b7e561f20d31d543ac78cb06b05a0908961d6c6d` với HEAD trên `backend/src`, `backend/db`, `backend/docs/03-database`, `backend/docs/04-api`, `render.yaml`: không có khác biệt.
- Môi trường chạy: Windows 11, PowerShell, .NET SDK `9.0.321`.

## 2. Thay đổi so với RC30 (`87a83679271340472ee0b45abd233b61f53608dc`)
- DB (`backend/docs/03-database/schema.sql`): không đổi → mục thử nâng cấp DB **không áp dụng**. Trong `backend/db/` chỉ bổ sung script và CSV chuẩn nghiệm thu D30-N (`nap-du-lieu-nghiem-thu-bao-cao.ps1`, `so-sanh-bao-cao-nghiem-thu.ps1`, `backend/db/seed-demo/D30-N-ket-qua-chuan/` gồm 11 tệp CSV).
- Bốn module (8 tệp từ `doi-4-module-so-voi-rc30.txt`):
  - `BaoTri`: `Application/DongTruyVanBaoTri.cs`, `Application/DsBaoTriDangMoHandler.cs`, `DependencyInjection.cs`, `Domain/BaoTriSuaChua.cs`, `QuanLyMuonTra.Modules.BaoTri.csproj`.
  - `DanhMuc`: `QuanLyMuonTra.Modules.DanhMuc.Contracts/IDanhMucReader.cs`, `Application/CapNhatGiaTriThietBiHandler.cs`, `Infrastructure/DanhMucReader.cs`.
  - `QuyDinh`, `BaoCao`: không đổi so với RC30.
- Hợp đồng và mã băm SHA-256 (trên working tree):
  - `backend/docs/04-api/openapi.yaml`: `AFCB3EC67CDEF9C3E7A9F1687C01D02D40B4F32A1E2CB120512C0DAA9F527419` (`89` `operationId`).
  - `backend/docs/03-database/schema.sql`: `1CAF39D21926629FC91904890CE11C5B09D1BF46C7F59DF6237ED108DFFD5EB3`.
  - `frontend/web/openapi/openapi.yaml`: `70563808355C8F555EE77EF96F2378E5A6616992C97EE5B3B7F0AF78FF83973D` (`88` `operationId`, thiếu `dang-mo` → `F-2` còn OPEN, chờ PR #216 phía frontend).
  - Thay đổi hợp đồng (additive) xác nhận từ diff với RC30: thêm `GET /api/v1/quay/bao-tri/dang-mo` và mã lỗi `409 DA_DANG_KY_CHO`.

## 3. Kết quả chạy tự động
| Hạng mục | Kết quả | Trạng thái |
|---|---|---|
| `dotnet format QuanLyMuonTra.sln --verify-no-changes --no-restore` | Mã thoát `0` | Đã kiểm chứng |
| `dotnet build QuanLyMuonTra.sln -c Release --no-restore` | `0 Warning(s), 0 Error(s)` | Đã kiểm chứng |
| `QuanLyMuonTra.UnitTests` | `642 Passed / 0 Failed / 0 Skipped / 642 Total` (`2 s`) | Đã kiểm chứng |
| `QuanLyMuonTra.ArchitectureTests` | `7 Passed / 0 Failed / 0 Skipped / 7 Total` (`2 s`) | Đã kiểm chứng |
| `IntegrationTests` (`DanhMuc`, `QuyDinh`, `BaoTri`, `BaoCao`, `Contracts`) | `274 Passed / 4 Failed / 3 Skipped / 281 Total` (`12 m 4 s`) | `Fail` (3 ca lỗi cũ + 1 ca lỗi ở lượt gộp; chạy riêng ca `D23N` đạt `1/1 Passed`) |
| `BaoTri.BaoTriHttpTests` | `4 Passed / 0 Failed / 0 Skipped / 4 Total` (`38.3 s`) | Đã kiểm chứng |
| Ca D36 liên module (`D23VLichSuPhiTests`, `D36VGiuChoQuaHanRoiChuyenLuotTests`, `D22VBonCapBatBuocTests`) | `12 Passed / 0 Failed / 0 Skipped / 12 Total` (`7 m 24 s`) | Đã kiểm chứng |

- Kết quả từng lớp kiểm thử tích hợp trọng tâm trong lượt chạy 4 module:
  - `GiuChoGiamKhaDungThatTests`: `4/4 Passed`.
  - `NgungSuDungCsdlTests`: `7/7 Passed`.
  - `ThietBiGhiCsdlTests`: `8/8 Passed`.
  - `BaoCaoDoiChieuDuLieuThatTests`: `4/4 Passed`.
  - `XuatBaoCaoCsdlTests`: `6 Passed / 0 Failed / 1 Skipped` (tổng `7`, ca bỏ qua là benchmark `D26N`).
  - `ManifestOperationTests`: `2/2 Passed`; `MaTranPhanQuyenOpenApiTests`: `1/1 Passed`; `BonModuleDoiChieuOpenApiTests`: `1/1 Passed`.
- 3 ca `Skipped` (đúng 3 ca benchmark theo thiết kế):
  - `BaoCao.D26NDoXuatBaoCaoCsdlTests.NFR03_D26N_DoThoiGianVaBoNhoXuatMuoiTamDauRa`
  - `BaoCao.D25NDoTruyVanCsdlTests.UC01_D25N_PhanTrangOnDinh_DsThietBiVaDenHanBaoTri`
  - `BaoCao.D25NDoTruyVanCsdlTests.NFR03_D25N_DoThoiGianSoLenhVaExplain_DocDanhMucVaBaoCao`
- 3 ca lỗi cũ tái hiện trên DB test dùng chung (cùng thông điệp D30-N/D35-N — không sửa trong D37-N):
  - `DanhMuc.DanhMucReaderCsdlTests.UC12_LayThietBi_NamTinhTrangTrongDuLieuThu_TraDungMaTinhTrang` (`Expected: "SAN_SANG"`, `Actual: "DANG_BAO_TRI_SUA_CHUA"`).
  - `DanhMuc.DsQuanTriCsdlTests.UC12_DsThietBi_ChiTietNhaCungCapVaGiaTriHienHanh` (`Expected: "SAN_SANG"`, `Actual: "DANG_BAO_TRI_SUA_CHUA"`).
  - `DanhMuc.DsQuanTriCsdlTests.UC12_DsThietBi_LocTheoTinhTrangVaTenKhongPhanBietHoaThuong` (`Expected: ["TEST-LAP-001", "TEST-LAP-002", "TEST-MC-001"]`, `Actual: ["DEMO-MC-001"]`).
- 1 ca lỗi ngoài danh sách 3 ca cũ trong lượt chạy gộp (lượt gộp: `Fail`):
  - `DanhMuc.D23NLichSuAnhBaoCaoThatTests.NFR07_UC12_UC13_DoiGiaTriPhiVaNgungSuDung_LichSuAnhChungTuVaSauBaoCaoKhongDoi` (`34 s`) — lượt chạy gộp bị lệch chuỗi JSON so sánh trước/sau (`Expected: ...{"maLoai":"019c0000-0000-7000-8000"...`, `Actual: ...{"maLoai":"01a25f96-4e7b-7271-a78a"...`).
  - **Chạy lại riêng (`d37n-d23n-rerun.trx`): `1/1 Passed` (`35 s`)** — chưa xác định nguyên nhân gốc khiến lượt chạy gộp thất bại (chưa đủ cơ sở kết luận do nhiễu dữ liệu DB test dùng chung, thứ tự chạy test hay yếu tố khác).

## 4. Sáu báo cáo × ba định dạng
- Local, mã candidate, DB `d30n_nghiem_thu` (bộ đếm `33|18|28|8|9|5|2|3|39|8`, cùng máy chủ PostgreSQL với `ConnectionStrings:Test`), scheduler tắt (`Scheduler__Bat=false`) (Phần 4): **`Tong: 48 phep kiem, 0 khong dat.`** (`so-sanh-bao-cao-nghiem-thu.ps1`, cả 6 báo cáo × `V0/V1/V2` × `json/csv/xlsx`; `tinh-trang-kho` chỉ `V0`).
- Render Live `b7e561f2`:
  - Smoke không đăng nhập (Phần 5.1): `/health` → `Healthy`, `/health/ready` → `Healthy`, `GET /api/v1/quay/bao-tri/dang-mo` → `401`.
  - Đối chiếu số dòng 3 định dạng có xác thực (Phần 5.2–5.3, chỉ đọc, đã xóa thư mục `%TEMP%\d37n\live\` sau khi đối chiếu): `Tong: 6 bao cao, 0 khong dat.`
    | Báo cáo | Json | Csv | Xlsx | Kết quả |
    |---|---:|---:|---:|---|
    | `tinh-trang-kho` | 30 | 30 | 30 | `DAT` |
    | `qua-han` | 0 | 0 | 0 | `DAT` |
    | `hu-hong-mat` | 16 | 16 | 16 | `DAT` |
    | `tan-suat-muon` | 20 | 20 | 20 | `DAT` |
    | `vi-pham-sinh-vien` | 16 | 16 | 16 | `DAT` |
    | `bao-tri-thanh-ly` | 16 | 16 | 16 | `DAT` |
  - Render Dashboard deploy `dep-dciv3ruq1p3s73eo5pdg` (Phần 5.4): theo D37-K, chưa tự đối chiếu.
- Giới hạn: đối chiếu SQL oracle trên dữ liệu Live chưa thực hiện.

## 5. Trạng thái các bản sửa D36
| Bản sửa | Nguồn kiểm | Trạng thái |
|---|---|---|
| G3 `GET /api/v1/quay/bao-tri/dang-mo` | `BaoTriHttpTests.UC11_Http_DsDangMo_...` (`Passed`), `ManifestOperationTests`/`MaTranPhanQuyenOpenApiTests` (`Passed`), smoke Live `401` | Đã kiểm chứng |
| `errors.ngayHoanThanh` | `BaoTriHttpTests.UC11_Http_PhienDangNhapMoi_HoanThanhHoSo_ThanhCongRoiLanHai409_MaLa404_NgaySom400` (`Passed`) | Đã kiểm chứng |
| BR-60 (giá trị tại thời điểm) | `D23VLichSuPhiTests.BR60_GhiNhanMatTruocKhiDoiGia_DeXuatVaLapBienBanDungGiaTri...` (`Passed`) | Đã kiểm chứng |
| `CapNhatGiaTri`: kiểm khoảng giá trị | `ThietBiUngDungTests.UC12_CapNhatGiaTri_NgoaiKhoang_Nem400TruocKhiTruyCapCsdl` (`Passed` trong `UnitTests`) | Đã kiểm chứng |
| Khóa dòng `FOR UPDATE` ở `CapNhatGiaTri` | `ThietBiGhiCsdlTests` (`8/8 Passed`, chỉ kiểm chức năng); không có ca đua | Chưa kiểm chứng ở mức đồng thời |
| Giữ chỗ / xóa / ngưng sử dụng liên quan bốn module | `D22VBonCapBatBuocTests` (gồm `UC06_DuyetSongSongXoaCungThietBiODonViCuoi_ChiMotThanhCong`, `UC06_DuyetSongSongLapBaoTriODonViCuoi_ChiMotThanhCong`, `Passed`), `GiuChoGiamKhaDungThatTests` (`4/4 Passed`), `NgungSuDungCsdlTests` (`7/7 Passed`) | Đã kiểm chứng ở mức hồi quy |

## 6. Mục còn mở / việc của người khác (chỉ ghi nhận)
- 3 ca `DanhMuc` lỗi cũ trên DB test dùng chung: có tái hiện (xem mục 3).
- 1 ca `D23NLichSuAnhBaoCaoThatTests` (`NFR07_UC12_UC13_...`) thất bại ở lượt chạy gộp (`Fail`), chạy lại riêng đạt `1/1 Passed` (`35 s`) — nguyên nhân gốc chưa được xác nhận.
- `Q6/O-D34N-01`: chưa có quyết định. `F-2`: chờ PR #216 (phía frontend). `K-114`/`K-146`: còn mở (phụ trách triển khai/email). BR-36: theo D36-V (cả 5 ca `D36VGiuChoQuaHanRoiChuyenLuotTests` đều `Passed` trong lượt chạy này).

## 7. Bị chặn / chưa kiểm chứng
- Phần 5.4 (xác nhận trực tiếp deploy `dep-dciv3ruq1p3s73eo5pdg` trên Render Dashboard): theo D37-K, chưa tự đối chiếu.
- Đối chiếu SQL oracle trên dữ liệu Live: `Chưa kiểm chứng`.
- Khóa dòng `FOR UPDATE` ở `CapNhatGiaTri` dưới truy cập đồng thời: `Chưa kiểm chứng ở mức đồng thời` (repo chưa có ca đua).

## 8. Bằng chứng
- Lưu ngoài repo tại `%TEMP%\d37n\` (không chứa mật khẩu, token, chuỗi kết nối):
  - `doi-db-so-voi-rc30.txt`
  - `doi-4-module-so-voi-rc30.txt`
  - `doi-openapi-so-voi-rc30.txt`
  - `d37n-unit.trx`
  - `d37n-arch.trx`
  - `d37n-integration-4module.trx`
  - `d37n-baotri-http.trx`
  - `d37n-integration-d36.trx`
  - `d37n-d23n-rerun.trx`
  - `so-sanh-bao-cao-local.txt`
  - `kiem-live-console.txt` (thư mục `%TEMP%\d37n\live\` chứa file xuất thật đã được xóa)
