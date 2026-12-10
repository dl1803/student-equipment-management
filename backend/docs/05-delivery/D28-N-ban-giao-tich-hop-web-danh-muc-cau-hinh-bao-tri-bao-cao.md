# D28-N: Bàn giao kiểm tích hợp web danh mục, cấu hình, bảo trì và báo cáo

Ngày: 10/12/2026 · Người làm: Trần Lê Đức Lợi · Nhánh: `feature/verify-catalog-config-maintenance-reports` · PR: `<cập nhật sau khi tạo PR>` · SHA: `<cập nhật sau khi push>`

## 1. Phạm vi và giai đoạn đã làm

- **Mức kết luận hiện tại:** **Report parity deployed đạt trên K27** (`ab55c19`, `dep-dcd7qts9v7es739aau30`), sau khi đã kiểm đầy đủ Giai đoạn L (cục bộ) và Giai đoạn D (deployed K27).
- **Giai đoạn L (cục bộ):** Đã thực hiện đầy đủ Bước 0, `1-L` (CI web, chạy API/Web cục bộ, `C1–C9`), `2-L` (bảo trì → sẵn sàng, thanh lý, đổi phí/giá trị không đổi báo cáo, `dotnet test` có lọc) và `3-L` (đối chiếu số dòng xuất `json`/`csv`/`xlsx` cho 6 báo cáo).
- **Giai đoạn D (deployed K27):**
  - `1-D` (`C1–C9` trên web trỏ `https://quan-ly-muon-tra-api.onrender.com`): **Đạt**.
  - `2-D` (bảo trì → sẵn sàng, đề xuất thanh lý → quyết định thanh lý, **FIFO qua HTTP** với SV `24520001`, đổi phí/giá trị không đổi báo cáo): **Đạt**.
  - `3-D` (xuất `Json = Csv = Xlsx` cho 6 báo cáo và đối chiếu SQL trực tiếp qua `psql` với user chỉ đọc có `BYPASSRLS` trên DB #2): **Đạt** (khớp `100%`; trong đó 3 báo cáo có dữ liệu khớp số lượng và 3 báo cáo parity rỗng `0 = 0`).

## 2. Môi trường

- `origin/develop`: `6538281` (`Merge pull request #154 from dl1803/feat/web-qt-bien-ban`)
- Nhánh làm việc: `feature/verify-catalog-config-maintenance-reports`
- Trạng thái bàn giao liên quan ghi nhận ở Bước 0:
  - `backend/docs/05-delivery/D27-N-ban-giao-doi-chieu-hop-dong-bon-module.md` đã có trong `origin/develop`.
  - Nhánh `origin/test/uf-qt-02-tich-hop-that-quan-tri` có tồn tại trên remote.
- **Môi trường deployed (K27):**
  - URL API: `https://quan-ly-muon-tra-api.onrender.com`
  - Commit `main`: `ab55c19ab8b32d38792fd1d6775ad13b7cbd7d8e` (từ `develop` `4da4269f572173600661927f27840ee26bb5acd2`)
  - Render Deploy ID: `dep-dcd7qts9v7es739aau30` (Live lúc `17:24:07 +07:00`)
  - Thời điểm chạy kiểm thử deployed: `10/12/2026` (~20:26–20:53 `+07:00`, sau khi Vương xác nhận xong cửa sổ tải 100 VU)

---

## 3. Kết quả Giai đoạn L (cục bộ)

### 3.1. Bước 0 và CI web cục bộ (`1-L.3`)

| Hạng mục | Kết quả | Chi tiết |
|---|---|---|
| Backend (`dotnet restore`, `dotnet format --verify-no-changes --no-restore`, `dotnet build -c Release --no-restore`) | Đạt | `0 Warning(s)`, `0 Error(s)` |
| Web `npm ci` + `npm run gen:api` | Đạt | `src/shared/api/schema.d.ts` không thay đổi |
| Web `npm run lint` / `typecheck` / `test` / `build` | Đạt | `lint` = 0, `typecheck` = 0, `68` file / `847` tests passed, `build` = 0 |

### 3.2. Checklist giao diện và API quầy cục bộ (`1-L.5`, C1–C9)

| ID | Màn hình / API | Trạng thái | Chi tiết thực tế |
|---|---|---|---|
| C1–C8 | QT-02..QT-09 | Đạt | Tạo `D28N-Phong-UI`, `D28N-Loai-UI`, `D28N-TB-UI` (có kiểm lỗi 409/client), sửa phí trễ `30.000`, đổi & khôi phục quy định mượn, tạo & tắt `D28N-KhungPhat-UI`, kiểm validation tham số (`18:00` > `08:00`), tạo `d28n-nv` cấp quyền phòng. |
| C9 | API quầy (`d28n-nv`) | Đạt (kiểm cục bộ) | `/quay/khung-phat` trả `5` khung đang bật (không có khung đã tắt); `/quay/loai-thiet-bi` có `D28N-Loai-UI` (`soLuongKhaDung: 1`). |

### 3.3. Bảo trì, ready, thanh lý, đổi phí/giá trị và `dotnet test` (`2-L`)

- **Bảo trì → sẵn sàng (`D28N-TB-A`):** Đạt (`SAN_SANG` → `DANG_BAO_TRI_SUA_CHUA` → `SAN_SANG`).
- **Đề xuất thanh lý → quyết định (`D28N-TB-B2`):** Đạt (lập bảo trì → `DE_XUAT_THANH_LY` → xuất hiện trong `/thanh-ly/cho-quyet-dinh` → `QD-261210-000420` → `DA_THANH_LY` và rời danh sách chờ).
- **Đổi phí/giá trị (`2-L.6`):** Đạt (`Compare-Object` giữa 6 báo cáo trước/sau trả `0` khác biệt, đã hoàn tác).
- **Test tích hợp có lọc (`2-L.5`):** `Passed: 17, Failed: 0, Skipped: 1, Total: 18` (`QuanLyMuonTra.IntegrationTests.dll`). Ca skip là `UC12_TaoLoai_BodyThieuTruongJsonRequired_MoiTruongProduction_VanTra400ProblemJson` (gắn `[CanKetNoiTestFact(Skip = "F-9 D27-N: ...")]` sẵn trong mã test).

### 3.4. Xuất 3 định dạng cục bộ (`3-L`)

Khớp cả 6 loại báo cáo (`Json = Csv = Xlsx` với regex đếm `<(?:x:)?row ` cho ClosedXML): `tinh-trang-kho` (`3`), `qua-han` (`0`), `hu-hong-mat` (`1`), `tan-suat-muon` (`2`), `vi-pham-sinh-vien` (`2`), `bao-tri-thanh-ly` (`4`).

---

## 4. Kết quả Giai đoạn D (Deployed K27 — `ab55c19`, `dep-dcd7qts9v7es739aau30`)

### 4.1. Checklist giao diện và API quầy (`1-D`, C1–C9)

| ID | Màn hình / API | Trạng thái | Chi tiết thực tế |
|---|---|---|---|
| C1 | QT-02 Phòng | Đạt | Tạo `D28N-D-Phong-UI` (`POST` 201), còn nguyên sau reload. |
| C2 | QT-03 Loại thiết bị | Đạt | Tạo `D28N-D-Loai-UI` (chu kỳ `30`, phí `20000`, `POST` 201). |
| C3 | QT-04 Thiết bị | Đạt | Nhập `-1000` bị client chặn báo `"Nhập số nguyên không âm"`; tạo `D28N-D-TB-UI` (`POST` 201, `10.000.000 VNĐ`). |
| C4 | QT-06 Phí trễ | Đạt | Đổi phí `D28N-D-Loai-UI` sang `30000` (`PUT` 200), reload vẫn giữ `30.000 VNĐ`. |
| C5 | QT-05 Quy định mượn | Đạt | Đổi `Số thiết bị tối đa` nhóm `Học viên cao học` (`3` → `4`, `PUT` 200), reload giữ `4`, đã khôi phục về `3` (`PUT` 200). |
| C6 | QT-07 Khung phạt | Đạt | Tạo `D28N-D-KhungPhat-UI` (`25%`, `01a26029-0faf-7dfd-ab91-9ac51c024bd1`, `201`), tắt (`/tat` 200) → `Đã tắt`. |
| C7 | QT-08 Tham số | Đạt | Nhập `18:00` / `08:00`, client chặn báo lỗi, reload vẫn giữ `07:00` / `17:00`. |
| C8 | QT-09 Tài khoản NV | Đạt | Tạo `d28n-d-nv` (`D28ND01`) và cấp quyền phòng `D28N-D-Phong-UI` (`PUT` 200). Không sửa `nvthu01`; đã kiểm `nvthu01` gọi `GET /api/v1/quay/bao-tri/den-han` trả `200` (`4` mục). |
| C9 | API quầy (`d28n-d-nv`) | Đạt | `/quay/khung-phat` trả `4` khung đang bật (không có khung đã tắt); `/quay/loai-thiet-bi` có `D28N-D-Loai-UI` (`soLuongKhaDung: 1`). |

### 4.2. Bảo trì, ready, thanh lý, FIFO qua HTTP và đổi phí/giá trị (`2-D`)

| Luồng | Trạng thái | Chi tiết thực tế |
|---|---|---|
| Bảo trì → sẵn sàng (`D28N-D-TB-A4`) | Đạt | Lập `BAO_TRI_DINH_KY` (`01a26032-ab25-761a-adff-77d15307ed05`) → hoàn thành `DUA_VE_SAN_SANG` (`ngayHoanThanh` lấy theo `ngayLap + 5s`) → `SAN_SANG`. |
| Đề xuất thanh lý → quyết định (`D28N-D-TB-B`, `D28N-D-TB-B4`) | Đạt | `D28N-D-TB-B4`: lập bảo trì (`01a26032-d3aa-7af2-8be1-d01fa831856e`) → hoàn thành `DE_XUAT_THANH_LY` → xuất hiện trong `/thanh-ly/cho-quyet-dinh` (`1` dòng) → lập quyết định `QD-261210-000002` → `DA_THANH_LY` và rời danh sách chờ (`0` dòng). *(Trước đó `D28N-D-TB-B` cũng đã thanh lý qua `QD-261210-000001` → `DA_THANH_LY`.)* |
| **FIFO qua HTTP** (`24520001` + `D28N-D-TB-F4`) | Đạt | SV `24520001` đăng ký chờ loại `D28N-D-Loai-FIFO4` (khi `D28N-D-TB-F4` đang bảo trì) → `DK-261210-000003` (`trangThai: DANG_CHO`, `soThuTuCho: 1`, `hanGiuCho: null`). Sau khi NV hoàn thành bảo trì (`DUA_VE_SAN_SANG`), đăng ký chuyển sang `trangThai: DA_THONG_BAO`, `soThuTuCho: null`, `hanGiuCho: 2026-12-10T14:15:08.035159+00:00` (giữ chỗ 30 phút). Đã dọn bằng `/sv/dang-ky-cho/DK-261210-000003/roi` → `DA_HUY`. |
| Đổi phí/giá trị (6 báo cáo và lịch sử giá trị) | Đạt | Đổi `phiTreMoiNgay` của `D28N-D-Loai-1` (`20000` → `30000`) và `giaTri` của `D28N-D-TB-A` (`10000000` → `12000000`), `Compare-Object` 6 báo cáo trước/sau trả `0` khác biệt; `lich_su_gia_tri` giữ đủ 3 mốc (`10000000`, `12000000`, `10000000`); đã hoàn tác về `20000` và `10000000`. |
| Chứng từ cũ trên K27 (`phi_tre_moi_ngay` phiếu mượn, số tiền biên bản vi phạm) | **Chưa xác minh** | 6 báo cáo không chứa mức phí đã lưu trên `chi_tiet_phieu_muon` hoặc số tiền trên `vi_pham`. Trên DB #2 có `3` dòng `chi_tiet_phieu_muon` (không thuộc `D28N-D`, không được phép sửa phí dữ liệu nền) và `0` dòng `vi_pham`, nên chưa đối chiếu trực tiếp hai khoản này trước và sau khi đổi phí trên deployed. Bằng chứng bất biến chứng từ cũ hiện có ở mức kiểm cục bộ qua `D23NLichSuAnhBaoCaoThatTests`. |

### 4.3. Đối chiếu xuất 3 định dạng và SQL trên deployed (`3-D`)

| Loại báo cáo | Json | Csv | Xlsx | SQL (`psql`) | Ghi chú |
|---|---:|---:|---:|---:|---|
| `tinh-trang-kho` | 13 | 13 | 13 | 13 | Tổng `soSanSang\|soDangDuocMuon\|soDangBaoTriSuaChua\|soDaThanhLy\|soDaBaoMat\|tong`: API `13\|2\|3\|3\|1\|22` = SQL `13\|2\|3\|3\|1\|22` (khớp) |
| `qua-han` | 0 | 0 | 0 | 0 | Parity rỗng (`0 = 0`) |
| `hu-hong-mat` | 0 | 0 | 0 | 0 | Parity rỗng (`0 = 0`) |
| `tan-suat-muon` | 2 | 2 | 2 | 2 | Parity có dữ liệu (`2 = 2`) |
| `vi-pham-sinh-vien` | 0 | 0 | 0 | 0 | Parity rỗng (`0 = 0`) |
| `bao-tri-thanh-ly` | 8 | 8 | 8 | 8 | Parity có dữ liệu (`8 = 8`) |

- **Lịch sử giá trị trên DB #2 (`D28N-D-TB-A`):** `SELECT gia_tri FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = 'D28N-D-TB-A' ORDER BY ngay_cap_nhat` trả đúng 3 mốc `10000000`, `12000000`, `10000000`.
- **Chi tiết phiếu mượn trên DB #2:** `SELECT count(*) FROM muon_tra.chi_tiet_phieu_muon` trả `3` dòng (thuộc dữ liệu không phải `D28N-D`, chưa đối chiếu trực tiếp `phi_tre_moi_ngay` trước/sau khi đổi phí trên deployed).

---

## 5. Bảng bug có repro

Không phát sinh bug thuộc 4 module cần tạo commit sửa lỗi (`C2`).

---

## 6. Dữ liệu thử đã tạo và tình trạng dọn

- **Cục bộ (`ConnectionStrings:Test`):** đã dọn qua API (`D28N-TB-A`, `D28N-TB-UI`, `D28N-Loai-1`, `D28N-Loai-TL`, `D28N-Loai-UI`, `d28n-nv-api`, `D28N-KhungPhat-UI`). Còn lại trong DB test (không có API xóa): `D28N-Phong-BT`, `D28N-Phong-UI`, `D28N-TB-B`, `D28N-TB-B2` (`DA_THANH_LY`), các bản ghi bảo trì và quyết định thanh lý.
- **Deployed K27:**
  - **Đã dọn qua API:** ngừng sử dụng `D28N-D-TB-A`, `D28N-D-TB-A4`, `D28N-D-TB-F`, `D28N-D-TB-F4`, `D28N-D-TB-UI`; ngừng sử dụng 6 loại `D28N-D-Loai-*`; khóa `d28n-d-nv`, `d28n-d-nv-api`, `d28n-d-nv-retest`; tắt `D28N-D-KhungPhat-UI`; hủy đăng ký chờ `DK-261210-000003`.
  - **Còn lại trên DB #2 (không có API xóa, đã báo Khôi dọn):** 2 phòng `D28N-D-Phong-UI`, `D28N-D-Phong-BT`; 2 thiết bị đã thanh lý `D28N-D-TB-B` (`QD-261210-000001`), `D28N-D-TB-B4` (`QD-261210-000002`); các bản ghi bảo trì của `D28N-D-TB-*`; lịch sử giá trị `D28N-D-TB-A`.

## 7. Mục còn OPEN

- **Chưa xác minh trên deployed K27:** tính bất biến của mức phí lưu trên `muon_tra.chi_tiet_phieu_muon` và số tiền trên `vi_pham.vi_pham` trước/sau khi đổi phí trễ/giá trị thiết bị (mới xác minh được 6 báo cáo và `danh_muc.lich_su_gia_tri`; bằng chứng chứng từ cũ hiện có ở mức kiểm cục bộ qua `D23NLichSuAnhBaoCaoThatTests`).
- `UC12_TaoLoai_BodyThieuTruongJsonRequired_MoiTruongProduction_VanTra400ProblemJson` đang bị `Skip` sẵn trong mã test từ `F-9 D27-N`.
- Ba báo cáo `qua-han`, `hu-hong-mat`, `vi-pham-sinh-vien` trên DB #2 hiện có `0` dòng (parity rỗng `0 = 0`), sẽ có dữ liệu đối chiếu đầy đủ khi chạy fullweb regression/UAT.
