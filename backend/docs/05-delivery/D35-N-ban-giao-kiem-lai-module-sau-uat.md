# Bàn giao D35-N — Kiểm lại các module sau UAT

## 1. Phạm vi và môi trường
- Task: D35-N (UC-11–13, 15, 16; NFR-01, 02, 06, 07).
- Người thực hiện: Trần Lê Đức Lợi (BE). Ngày/giờ thực tế: 2026-12-17 19:07–19:26 (+07:00).
- Nhánh: `feature/reverify-modules-after-uat`; HEAD develop: `f46033ee6c7b3ff20bf7cf31cc574b651c962365`.
- SHA_RC30: `87a83679271340472ee0b45abd233b61f53608dc`. Diff 4 module (`DanhMuc`, `QuyDinh`, `BaoTri`, `BaoCao`) và `schema.sql` so với RC30: không đổi. Danh sách file runtime đổi sau RC30:
  - `backend/src/Modules/MuonTra/QuanLyMuonTra.Modules.MuonTra/Application/DangKyChoHandler.cs`
  - `backend/src/Modules/MuonTra/QuanLyMuonTra.Modules.MuonTra/Domain/MaLoi.cs`
  - `backend/src/QuanLyMuonTra.SharedKernel/MaLoiNghiepVu.cs`
- Live: commit `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` (theo `D35-K` / cấu hình môi trường cục bộ; chưa mở Render Dashboard kiểm trực tiếp trong phiên), Deploy ID `dep-dcfn3mq9lscs739gqoj0`, `/health` `200`, `/health/ready` `200`.

## 2. Kết quả chạy lại tự động (develop)
| Hạng mục | Kết quả | Trạng thái |
|---|---|---|
| dotnet format | `dotnet format --verify-no-changes --no-restore` thoát mã `0` | Đã kiểm chứng |
| Build Release | `0 Warning(s), 0 Error(s)` | Đã kiểm chứng |
| UnitTests | `638 Passed / 0 Failed / 0 Skipped / 638 Total` | Đã kiểm chứng |
| IntegrationTests (DanhMuc, QuyDinh, BaoTri, BaoCao, Contracts) | `274 Passed / 3 Failed / 3 Skipped / 280 Total` | Đã kiểm chứng |

- Test lỗi/bỏ qua và phân loại:
  - `QuanLyMuonTra.IntegrationTests.DanhMuc.DanhMucReaderCsdlTests.UC12_LayThietBi_NamTinhTrangTrongDuLieuThu_TraDungMaTinhTrang`: `Assert.Equal() Failure` (`Expected: "SAN_SANG"`, `Actual: "DANG_BAO_TRI_SUA_CHUA"`). Chạy lại riêng 1 lần vẫn lỗi cùng thông điệp → **Lỗi tái hiện — nguyên nhân chưa xác định** (khớp lỗi cũ từ D30-N liên quan `TEST-LAP-001` trên DB test dùng chung).
  - `QuanLyMuonTra.IntegrationTests.DanhMuc.DsQuanTriCsdlTests.UC12_DsThietBi_ChiTietNhaCungCapVaGiaTriHienHanh`: `Assert.Equal() Failure` (`Expected: "SAN_SANG"`, `Actual: "DANG_BAO_TRI_SUA_CHUA"`). Chạy lại riêng 1 lần vẫn lỗi cùng thông điệp → **Lỗi tái hiện — nguyên nhân chưa xác định** (khớp lỗi cũ từ D30-N trên DB test dùng chung).
  - `QuanLyMuonTra.IntegrationTests.DanhMuc.DsQuanTriCsdlTests.UC12_DsThietBi_LocTheoTinhTrangVaTenKhongPhanBietHoaThuong`: `Assert.Equal() Failure` (`Expected: ["TEST-LAP-001", "TEST-LAP-002", "TEST-MC-001"]`, `Actual: []`). Chạy lại riêng 1 lần vẫn lỗi cùng thông điệp → **Lỗi tái hiện — nguyên nhân chưa xác định** (khớp lỗi cũ từ D30-N trên DB test dùng chung).
  - 3 ca `Skipped` (bỏ qua theo thiết kế benchmark `D25N`/`D26N`):
    - `QuanLyMuonTra.IntegrationTests.BaoCao.D26NDoXuatBaoCaoCsdlTests.NFR03_D26N_DoThoiGianVaBoNhoXuatMuoiTamDauRa`
    - `QuanLyMuonTra.IntegrationTests.BaoCao.D25NDoTruyVanCsdlTests.UC01_D25N_PhanTrangOnDinh_DsThietBiVaDenHanBaoTri`
    - `QuanLyMuonTra.IntegrationTests.BaoCao.D25NDoTruyVanCsdlTests.NFR03_D25N_DoThoiGianSoLenhVaExplain_DocDanhMucVaBaoCao`

## 3. Đối chiếu Live RC30 giữa D34-K, D34-V, D34-N (chỉ đọc)
- Tổng: `25` phép kiểm, `0` không đạt. Từng ca lệch: không có.
- Tham số hệ thống: đạt (`07:00:00|17:00:00|15|30|3|3|2|5`). Định dạng `json`/`csv`/`xlsx`: đạt (cả 6 báo cáo khớp số dòng giữa 3 định dạng).

## 4. Trạng thái các ca (bốn nhãn: Đã kiểm chứng / Chưa kiểm chứng / Bị chặn / Chỉ kiểm cô lập)
| Ca | Candidate/nguồn | Trạng thái |
|---|---|---|
| Danh mục, cấu hình, xóa/ngưng, bảo trì, thanh lý (tự động, DB thật) | develop `f46033ee` | Đã kiểm chứng (còn 3 ca `DanhMuc` lỗi cũ trên DB test dùng chung) |
| 6 báo cáo trên Live | RC30 `782216fa` | Đã kiểm chứng |
| E2E-4 phía client (UC-11 tải lại hồ sơ mở) | — | Bị chặn (G3, D36-N) |

## 5. Lỗi chặn còn mở và thứ tự xử lý dự phòng
| # | Mã | Mô tả | Trạng thái | Nguồn | Ghi chú |
|---|---|---|---|---|---|
| 1 | `G3` / `K-142` | Thiếu `GET /api/v1/quay/bao-tri/dang-mo`, `UC-11` chưa trọn vẹn phía client | **OPEN, P1**, làm ở `D36-N` | `D34-N` mục 4, 9; `D35-K` 5.1 #3 | Phối hợp: Thịnh (`D36-T`), Khôi (`D36-K`: manifest `89` operation, test phân quyền) |
| 2 | Retest 4 module trên `RC36` | Kết quả hôm nay chạy trên `develop`/Live RC30, chưa phải candidate mới | **Chờ Khôi định danh `RC36`** | `D35-K` mục 6 #2 | Chạy lại Phần 1 + 2 trên candidate mới sau khi `G3`, `BR-36`, `BR-60` vào |
| 3 | `O-D34T-02` | `POST .../{ma}/hoan-thanh` với `ngayHoanThanh < ngayLap` trả `400 DU_LIEU_KHONG_HOP_LE` không có `errors.ngayHoanThanh` | **Cần chốt** | `D34-N` mục 6; `D35-K` 5.3 | Hai tài liệu nói khác nhau: `D34-N` ghi "chuyển nhóm quyết định" (hợp đồng không bắt buộc `errors`); `D35-K` ghi giao Lợi sửa ở `D36-N`. Không tự quyết — hỏi nhóm |
| 4 | `O-D34N-01` / `Q6` | Thiết bị `DE_XUAT_THANH_LY` (hồ sơ đã đóng, chưa có quyết định) vẫn nằm trong `cho-tiep-nhan-sua-chua` | **Cần chốt** (đúng chữ `openapi.yaml`) | `D34-N` mục 6; `D35-K` 5.3 | Chỉ ảnh hưởng cách hiển thị; nhóm quyết định giữ hay đổi hợp đồng |
| 5 | Test không ổn định trên DB test dùng chung | 3 ca `DanhMuc` (`DanhMucReaderCsdlTests`, `DsQuanTriCsdlTests`) | **Lỗi tái hiện — nguyên nhân chưa xác định** (`BaoCaoHttpTests` đạt trong lần chạy này) | `D34-N` mục 8; `D30-N` | Mức độ: nghi hạ tầng test dùng chung (`TEST-LAP-001`); chưa xác định nguyên nhân |

## 6. Việc của người khác (chỉ ghi nhận)
- `BR-36` (Vương, `D36-V`)
- `BR-60` (Khôi, `D36-K`; cảnh báo phụ thuộc liên module: contract `DanhMuc` hiện chỉ có `GiaTriHienHanh` trong `DanhMucDtos.cs`, bảng `danh_muc.lich_su_gia_tri` có cột `ngay_cap_nhat` — chờ Khôi trao đổi nếu cần truy vấn giá trị tại thời điểm ở D36)
- `D-D33T-01/02` (Thịnh, `D36-T`)
- Gate Android `D30-L` / Web `D30-T` và `F-2` (Long/Thịnh/Khôi)
- `DF-07` test kiến trúc (Khôi)
- `K-114` / `K-146` email thật, `NFR-03`

## 7. Bị chặn / chưa kiểm chứng
- Retest trên `RC36`: chưa có candidate.
- E2E-4 chưa đạt gate: `G3` còn `OPEN`. Không ghi GO.
- Render Dashboard → **Deploys**: chưa mở đối chiếu trực tiếp trên giao diện web; dùng mốc Deploy ID `dep-dcfn3mq9lscs739gqoj0` và commit `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` đã ghi ở `D35-K`.

## 8. Bằng chứng
- Lưu ngoài repo tại `%TEMP%\d35n\` (không chứa mật khẩu/token/chuỗi kết nối): `d35n-unit.trx`, `d35n-integration.trx`, `integration-console.txt`, `ket-qua-doi-chieu-live.csv`, `doi-chieu-live-console.txt`.
