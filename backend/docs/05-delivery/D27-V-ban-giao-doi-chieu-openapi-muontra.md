# D27-V — Bàn giao đối chiếu OpenAPI module MuonTra

Người lập: Nguyễn Đại Vương · Ngày: 09/12/2026 · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Đã làm: bộ đọc lược đồ `openapi.yaml` (Regex, K-54); đối chiếu DTO ↔ YAML bằng reflection; chạy 27 thao tác `MuonTra` qua HTTP + PostgreSQL test và đối chiếu JSON, mã `400/403/409/422`, `200` cờ `false`, phân trang, thứ tự; sửa 1 lỗi lệch mã trạng thái ở `PhieuMuon.GhiKetQuaKiemTra` (Commit 4).
- Quyết định phạm vi: hướng B do Khôi xác nhận. K-113 giữ OPEN: xuất `openapi.json` trong CI chưa làm, tách PR riêng nếu nhóm chốt.
- Không đổi: `openapi.yaml`, `schema.sql`, `Program.cs`, `.csproj`, CI, hạ tầng test `D20-V`.
- Nhánh: `feature/muontra-openapi-contract-verification` (tách từ `develop` tại `e53e1c4`).

## 2. Kết quả
| Hạng mục | Kết quả | Trạng thái |
|---|---|---|
| Bộ đọc lược đồ `LuocDoOpenApiTests` | 5/5 `Passed` (`793a10a`) | Đạt |
| Đối chiếu DTO ↔ YAML (`MuonTraHopDongDtoTests`) | 7/7 `Passed` (`ae467b7`) | Đạt |
| JSON thật 27 thao tác (`D27VHopDongJsonHttpTests`) | 2/2 `Passed`, `0` Skipped (`e6d6570`) | Đạt |
| `400/409/422` phủ đủ theo YAML | Đủ 100% các mã `400/409/422` YAML khai báo cho 27 thao tác | Đạt |
| `403` đã chạy / chưa chạy | Đã chạy 10 thao tác; 17 thao tác chưa chạy (liệt kê ở mục 5) | Một phần |
| `200` cờ `false` (`duocDuyet`, `hopLe`) | Đạt trên `kiem-tra` và `kiem-tra-nguon` | Đạt |
| Phân trang & thứ tự | `kichThuoc=2` khớp `kichThuoc=100`, `tongSo` ổn định, thứ tự các danh sách khớp | Đạt |
| Hồi quy `D20VLuongSvNvHttpTests` & `MuonTra` UnitTests | 1/1 `Passed` (D20-V), 634/634 `Passed` (UnitTests) | Đạt |
| Client Web (`gen:api`, `typecheck`, so với YAML backend) | `gen:api` không lệch `schema.d.ts` (`git diff` = 0), `typecheck` đạt, 0 khác biệt với YAML backend | Đã kiểm chứng |
| Client Android (`:app:assembleDebug`) | Tải `gradle-8.13-bin.zip` bị `SocketTimeoutException: Connect timed out` | Chưa kiểm chứng |

## 3. Phát hiện lệch và xử lý
- **Thao tác:** `POST /api/v1/quay/phieu-muon/{ma}/ket-qua-kiem-tra`
  - **Trường/mã:** mã HTTP `409` (`TRANG_THAI_KHONG_HOP_LE`) khi ghi kết quả kiểm tra lại trên phiếu đã trả.
  - **YAML:** khai báo `409` (`TRANG_THAI_KHONG_HOP_LE`: *"Chuyển trạng thái trái máy trạng thái"*).
  - **Code cũ:** `PhieuMuon.GhiKetQuaKiemTra` (`backend/src/Modules/MuonTra/QuanLyMuonTra.Modules.MuonTra/Domain/PhieuMuon.cs`) không gọi `YeuCauTrangThai(TrangThaiPhieuMuon.DangMuon, TrangThaiPhieuMuon.QuaHan)` ở đầu hàm, nên khi phiếu đã `DA_TRA` thì lọc `_chiTiet.SingleOrDefault(c => c.MaThietBi == maThietBi && !c.KetQuaKiemTra.HasValue)` trả về `null` và ném `422 THIET_BI_KHONG_THUOC_PHIEU`.
  - **Xử lý:** bổ sung `YeuCauTrangThai(TrangThaiPhieuMuon.DangMuon, TrangThaiPhieuMuon.QuaHan);` ở đầu `PhieuMuon.GhiKetQuaKiemTra` (Commit `a0ce469`).

## 4. Ghi nhận cho người khác
- Ba bản `openapi.yaml` lệch nhau (web thiếu 1 dòng mô tả PUT thiết bị; Android thiếu thêm `404` của `quayLapPhieuMuon`): báo chủ frontend/Khôi, D27-V không sửa. Riêng web đã xác minh kiểu sinh `schema.d.ts` từ YAML web và YAML backend không có khác biệt.
- Mọi trường `date-time` trong JSON thật đều đạt kiểm tra UTC (`Offset == TimeSpan.Zero`).
- Trạng thái K-113 trong `C0-decision-register.md` ở bản repo cần đồng bộ theo xác nhận của Khôi.

## 5. Chưa kiểm chứng / BLOCKED / OPEN
- OpenAPI sinh từ mã (generator, `openapi.json`): **OPEN** theo K-113.
- Client Android (`:app:assembleDebug`): **chưa kiểm chứng** do tải `gradle-8.13-bin.zip` bị timeout mạng; nhờ chủ frontend chạy lại.
- Các mã `403` chưa chạy trong kịch bản HTTP:
  - `GET /api/v1/sv/tra-cuu/thiet-bi`
  - `GET /api/v1/sv/tra-cuu/thiet-bi/{maLoai}`
  - `POST /api/v1/sv/phieu-yeu-cau-muon`
  - `GET /api/v1/sv/phieu-yeu-cau-muon`
  - `POST /api/v1/sv/dang-ky-cho`
  - `GET /api/v1/sv/dang-ky-cho`
  - `GET /api/v1/sv/phieu-muon`
  - `GET /api/v1/sv/phong-thiet-bi`
  - `GET /api/v1/sv/loai-thiet-bi`
  - `GET /api/v1/quay/loai-thiet-bi`
  - `GET /api/v1/quay/phieu-yeu-cau-muon`
  - `POST /api/v1/quay/phieu-yeu-cau-muon/{ma}/tu-choi`
  - `POST /api/v1/quay/phieu-muon`
  - `GET /api/v1/quay/phieu-muon`
  - `GET /api/v1/quay/phieu-muon/qua-han-30-ngay`
  - `POST /api/v1/quay/phieu-muon/{ma}/ket-qua-kiem-tra`
  - `GET /api/v1/quay/danh-sach-cho`
- `404`, `401`, `403` theo vai trò, `de-xuat-bien-ban`: ngoài phạm vi D27-V.
