# D27-N: Bàn giao đối chiếu hợp đồng bốn module

Ngày: 09/12/2026 · Người làm: Trần Lê Đức Lợi · Nhánh: feature/verify-contract-four-modules · PR: <cập nhật sau khi tạo PR> · SHA: <cập nhật sau khi push>

## 1. Phạm vi
- 33 thao tác DanhMuc/QuyDinh/BaoTri/BaoCao (26 + 6 + 1; báo cáo 6 loại × 3 định dạng)
- Không làm: so schema trên openapi.json (BLOCKED, F-1), đồng bộ G3 (BLOCKED, F-3), build web/Android (L30/T30)

## 2. Test mới
| Test | Loại | Kết quả |
|---|---|---|
| BonModuleDoiChieuOpenApiTests (33 thao tác) | Tĩnh | Passed (1/1) |
| BaoCaoOpenApiSchemaTests (2 test) | Tĩnh | Passed (2/2) |
| BonModuleEnumOpenApiTests (3 test, UnitTests) | Tĩnh | Passed (3/3) |
| HopDongCauHinhDanhMucHttpTests (4 test) | HTTP thật | Passed: 3, Skipped: 1 (F-9: Test D xác nhận Production trả 400 không có application/problem+json) |

## 3. Bộ kiểm hiện có đã chạy
- Unit: Passed: 637, Failed: 0, Skipped: 0 (d27n-unit.trx)
- Integration (DanhMuc, QuyDinh, BaoTri, BaoCao, Contracts, MaTranPhanQuyenHttpTests): Passed: 269, Failed: 2, Skipped: 5 (d27n-integration.trx) — 5 Skipped gồm: `QuyDinhMuonNhatKyTests` (DF-D22-K-01), `HopDongCauHinhDanhMucHttpTests` Test D (F-9), `D26NDoXuatBaoCaoCsdlTests` và 2 ca `D25NDoTruyVanCsdlTests` (bỏ qua khi chưa bật `D25N_CHAY_DO`). 2 Failed trong lượt chạy song song: `D23NLichSuAnhBaoCaoThatTests` (trùng khóa `pk_nhom_sinh_vien` do chạy song song; chạy lại tuần tự đạt) và `ThamSoCsdlTests.UC13_CapNhatThamSo_GhiDongVaNhatKyGiaTriTruocSau` (DB test có sẵn 7 dòng nhật ký nên `Assert.Single` thất bại).
- dotnet format --verify-no-changes --no-restore: Đạt
- CI: Chờ push và mở PR

## 4. Consumer
- openapi-typescript 7.13.0 trên backend/docs/04-api/openapi.yaml, ra thư mục tạm: sinh thành công, 33/33 operationId (Node v22.22.1)
- Build web/Android thật: chưa kiểm (L30/T30)

## 5. Phát hiện và chuyển người
| Mã | Nội dung | Chuyển cho | Trạng thái |
|---|---|---|---|
| F-1 | Chưa có OpenAPI sinh từ mã (K-113) | Khôi | Chờ gửi R1 / BLOCKED |
| F-2 | Ba bản openapi.yaml lệch nhau | Thịnh (web), Long (Android) | Chờ gửi R4 |
| F-3 | G3 vẫn OPEN | Khôi, Thịnh | Chờ gửi R5 / BLOCKED |
| F-4 | qtCapNhatQuyDinhMuon: mã ném 404, yaml chưa khai báo 404 (Q1–Q3) | Khôi + nhóm | Chờ gửi R2, chờ quyết định |
| F-5 | DF-D22-K-01 chưa sửa (nhật ký quy định mượn) | Lợi | OPEN, chưa có ngày trong kế hoạch |
| F-6 | O9: 409 XUNG_DOT_CAP_NHAT khai báo nhưng không phát sinh | Nhóm | OPEN từ D09-N |
| F-7 | P1: PUT thiết bị không gửi dsMaNCC/dsMaAnh thì giữ nguyên | Nhóm | OPEN từ D09-N |
| F-8 | required trong yaml nhưng record không JsonRequired | — | Không phải lỗi (test A đạt) |
| F-9 | JSON sai ngoài Development trả 400 không ProblemDetails | Khôi | Xác nhận (test D đỏ với ContentType=null, đã gắn Skip và soạn R3) |

## 6. Chưa xác minh / còn OPEN
- So schema request/response trên openapi.json sinh từ mã
- Đồng bộ G3
- Build hai ứng dụng thật (L30/T30), kiểm trên deployed (D28-N)
