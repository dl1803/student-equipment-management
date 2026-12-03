# D21-K — Kiểm quyền cho toàn bộ 88 thao tác API

Người lập: Đinh Nhật Khôi · Ngày lập: 2026-12-03 · Trạng thái: bàn giao nội bộ nhóm

## 1. Phạm vi và môi trường kiểm chứng

- **Phạm vi:** D21-K (NFR-01, NFR-05; `Authorization.md` mục 4–9; KT mục 7, 17; toàn bộ `openapi.yaml`). Sau khi Lợi bổ sung 33 endpoint trên `origin/feature/map-33-endpoints`, Khôi đã merge (`--no-commit`), nối vào `Program.cs`, sửa route `POST /api/v1/quay/bao-tri` và kiểm tra phủ toàn bộ 88/88 thao tác.
- **Nhánh / baseline commit:** `test/nfr-01-ma-tran-quyen-88` · commit nền `d2925e3` + merge `origin/feature/map-33-endpoints` (đang giữ trên working tree để kiểm tra trước khi commit).
- **Môi trường:** .NET SDK `10.0.401` (target `net9.0` theo `global.json`); CSDL kiểm thử: PostgreSQL qua `ConnectionStrings:Test` (lưu trong `user-secrets`, không ghi chuỗi kết nối/token/mật khẩu vào tài liệu); ngày chạy: `2026-12-03`.

## 2. Kết quả kiểm tra tổng hợp

| Hạng mục | Lệnh / Bộ test | Kết quả thực tế |
|---|---|---|
| Định dạng mã | `dotnet format backend\QuanLyMuonTra.sln --verify-no-changes --no-restore` | Exit code 0 (không lỗi định dạng) |
| Build Release | `dotnet build backend\QuanLyMuonTra.sln -c Release --nologo` | 0 Warning, 0 Error |
| Ma trận tĩnh OpenAPI | `MaTranPhanQuyenOpenApiTests` | 1 Passed / 0 Failed / 0 Skipped (88 thao tác: 88 `DA_CAI` `KHOP`, 0 `CHUA_CAI`, 0 `LECH`) |
| Ma trận HTTP (4 kiểu) | `MaTranPhanQuyenHttpTests` | 2 Passed / 0 Failed / 0 Skipped (82 thao tác có chính sách × 4 probe: 0 lỗi; 6 thao tác công khai: 0 lỗi; 0 phản hồi `5xx`) |
| Thu hồi phòng, xóa cache, khóa tài khoản | `ThuHoiQuyenTrenThaoTacQuayHttpTests` | 1 Passed / 0 Failed / 0 Skipped (trên `POST /api/v1/quay/phieu-muon/kiem-tra-thiet-bi` với 1 JWT duy nhất) |
| Chủ dữ liệu / phòng qua HTTP | `PhamViDuLieuHttpTests` | 1 Passed / 0 Failed / 0 Skipped (SV chủ 200, SV khác 403 `KHONG_DU_QUYEN`, NV phòng A 200, NV phòng B 403 `PHONG_CHUA_CAP_QUYEN`) |
| Đối chiếu Manifest ↔ OpenAPI/Code | `ManifestOperationTests` | 2 Passed / 0 Failed / 0 Skipped (88/88 `DA_CAI`) |
| Hồi quy `UnitTests` & nhóm liên quan (trước merge 33 endpoint) | `UnitTests`; `--filter "FullyQualifiedName~Contracts\|FullyQualifiedName~IntegrationTests.Api\|FullyQualifiedName~IntegrationTests.TaiKhoan\|FullyQualifiedName~IntegrationTests.SinhVien\|FullyQualifiedName~IntegrationTests.ViPham"` | `UnitTests`: 619 Passed / 0 Failed / 0 Skipped; `IntegrationTests` (5 nhóm trên): 278 Passed / 0 Failed / 0 Skipped (11m 21s) |

## 3. Ma trận phân quyền 88 thao tác OpenAPI
| # | Method path | Chính sách | Trạng thái cài | Không token | SV | NV | QT | Kết quả |
|---:|---|---|---|---|---|---|---|---|
| 1 | `GET /health` | `CONG_KHAI` | `DA_CAI` | `200/` | — | — | — | PASS |
| 2 | `GET /health/ready` | `CONG_KHAI` | `DA_CAI` | `200/` | — | — | — | PASS |
| 3 | `POST /api/v1/auth/sinh-vien/dang-nhap` | `CONG_KHAI` | `DA_CAI` | `400/DU_LIEU_KHONG_HOP_LE` | — | — | — | PASS |
| 4 | `POST /api/v1/auth/nhan-vien/dang-nhap` | `CONG_KHAI` | `DA_CAI` | `400/DU_LIEU_KHONG_HOP_LE` | — | — | — | PASS |
| 5 | `POST /api/v1/auth/lam-moi` | `CONG_KHAI` | `DA_CAI` | `400/DU_LIEU_KHONG_HOP_LE` | — | — | — | PASS |
| 6 | `POST /api/v1/auth/dang-xuat` | `CONG_KHAI` | `DA_CAI` | `400/DU_LIEU_KHONG_HOP_LE` | — | — | — | PASS |
| 7 | `GET /api/v1/auth/toi` | `NhanVienQuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `200/` | `200/` | PASS |
| 8 | `POST /api/v1/anh` | `NhanVienQuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 9 | `GET /api/v1/sv/tra-cuu/thiet-bi` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `200/` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 10 | `GET /api/v1/sv/tra-cuu/thiet-bi/{maLoai}` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 11 | `POST /api/v1/sv/phieu-yeu-cau-muon` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 12 | `GET /api/v1/sv/phieu-yeu-cau-muon` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `200/` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 13 | `GET /api/v1/sv/phieu-yeu-cau-muon/{ma}` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 14 | `POST /api/v1/sv/dang-ky-cho` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 15 | `GET /api/v1/sv/dang-ky-cho` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `200/` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 16 | `POST /api/v1/sv/dang-ky-cho/{ma}/roi` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 17 | `GET /api/v1/sv/phieu-muon` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `200/` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 18 | `GET /api/v1/sv/phieu-muon/{ma}` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 19 | `GET /api/v1/sv/bien-ban-vi-pham` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `200/` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 20 | `GET /api/v1/sv/thong-bao` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `200/` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 21 | `GET /api/v1/sv/toi` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `200/` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 22 | `GET /api/v1/sv/vi-pham` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `200/` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 23 | `GET /api/v1/sv/phong-thiet-bi` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `200/` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 24 | `GET /api/v1/sv/loai-thiet-bi` | `SinhVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `200/` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | PASS |
| 25 | `GET /api/v1/quay/phieu-yeu-cau-muon` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `200/` | `403/KHONG_DU_QUYEN` | PASS |
| 26 | `GET /api/v1/quay/phieu-yeu-cau-muon/{ma}/kiem-tra` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 27 | `POST /api/v1/quay/phieu-yeu-cau-muon/{ma}/duyet` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 28 | `POST /api/v1/quay/phieu-yeu-cau-muon/{ma}/tu-choi` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 29 | `GET /api/v1/quay/khung-phat` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `200/` | `403/KHONG_DU_QUYEN` | PASS |
| 30 | `GET /api/v1/quay/loai-thiet-bi` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `200/` | `403/KHONG_DU_QUYEN` | PASS |
| 31 | `GET /api/v1/quay/phieu-muon` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `200/` | `403/KHONG_DU_QUYEN` | PASS |
| 32 | `POST /api/v1/quay/phieu-muon` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 33 | `GET /api/v1/quay/phieu-muon/{ma}` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 34 | `GET /api/v1/quay/bien-ban-vi-pham` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `200/` | `403/KHONG_DU_QUYEN` | PASS |
| 35 | `POST /api/v1/quay/bien-ban-vi-pham` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 36 | `GET /api/v1/quay/sinh-vien/the/{maThe}` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | `403/KHONG_DU_QUYEN` | PASS |
| 37 | `POST /api/v1/quay/phieu-muon/kiem-tra-nguon` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 38 | `POST /api/v1/quay/phieu-muon/kiem-tra-thiet-bi` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 39 | `GET /api/v1/quay/thiet-bi/{maThietBi}/ban-giao` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | `403/KHONG_DU_QUYEN` | PASS |
| 40 | `POST /api/v1/quay/phieu-muon/{ma}/ket-qua-kiem-tra` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 41 | `GET /api/v1/quay/phieu-muon/{ma}/de-xuat-bien-ban` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 42 | `POST /api/v1/quay/bien-ban-vi-pham/{ma}/da-nop` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 43 | `POST /api/v1/quay/sinh-vien/{maSV}/xac-nhan-nhan-du-thiet-bi` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | `403/KHONG_DU_QUYEN` | PASS |
| 44 | `GET /api/v1/quay/phieu-muon/qua-han-30-ngay` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `200/` | `403/KHONG_DU_QUYEN` | PASS |
| 45 | `GET /api/v1/quay/danh-sach-cho` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `200/` | `403/KHONG_DU_QUYEN` | PASS |
| 46 | `POST /api/v1/quay/danh-sach-cho/{ma}/chuyen-luot` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 47 | `GET /api/v1/quay/bao-tri/den-han` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `200/` | `403/KHONG_DU_QUYEN` | PASS |
| 48 | `GET /api/v1/quay/bao-tri/cho-tiep-nhan-sua-chua` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `200/` | `403/KHONG_DU_QUYEN` | PASS |
| 49 | `POST /api/v1/quay/bao-tri` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 50 | `POST /api/v1/quay/bao-tri/{ma}/hoan-thanh` | `NhanVien` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | `403/KHONG_DU_QUYEN` | PASS |
| 51 | `GET /api/v1/quan-tri/phong-thiet-bi` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `200/` | PASS |
| 52 | `POST /api/v1/quan-tri/phong-thiet-bi` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 53 | `PUT /api/v1/quan-tri/phong-thiet-bi/{ma}` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 54 | `GET /api/v1/quan-tri/loai-thiet-bi` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `200/` | PASS |
| 55 | `POST /api/v1/quan-tri/loai-thiet-bi` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 56 | `PUT /api/v1/quan-tri/loai-thiet-bi/{ma}` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 57 | `DELETE /api/v1/quan-tri/loai-thiet-bi/{ma}` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | PASS |
| 58 | `POST /api/v1/quan-tri/loai-thiet-bi/{ma}/ngung-su-dung` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | PASS |
| 59 | `GET /api/v1/quan-tri/thiet-bi` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `200/` | PASS |
| 60 | `POST /api/v1/quan-tri/thiet-bi` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 61 | `PUT /api/v1/quan-tri/thiet-bi/{ma}` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 62 | `DELETE /api/v1/quan-tri/thiet-bi/{ma}` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | PASS |
| 63 | `POST /api/v1/quan-tri/thiet-bi/{ma}/ngung-su-dung` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | PASS |
| 64 | `PUT /api/v1/quan-tri/thiet-bi/{ma}/gia-tri` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 65 | `GET /api/v1/quan-tri/nha-cung-cap` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `200/` | PASS |
| 66 | `GET /api/v1/quan-tri/cau-hinh/quy-dinh-muon` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `200/` | PASS |
| 67 | `PUT /api/v1/quan-tri/cau-hinh/quy-dinh-muon` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 68 | `GET /api/v1/quan-tri/cau-hinh/tham-so` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `200/` | PASS |
| 69 | `PUT /api/v1/quan-tri/cau-hinh/tham-so` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 70 | `GET /api/v1/quan-tri/cau-hinh/khung-phat` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `200/` | PASS |
| 71 | `POST /api/v1/quan-tri/cau-hinh/khung-phat` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 72 | `PUT /api/v1/quan-tri/cau-hinh/khung-phat/{ma}` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 73 | `DELETE /api/v1/quan-tri/cau-hinh/khung-phat/{ma}` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | PASS |
| 74 | `POST /api/v1/quan-tri/cau-hinh/khung-phat/{ma}/tat` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | PASS |
| 75 | `PUT /api/v1/quan-tri/cau-hinh/phi-tre/{maLoai}` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 76 | `GET /api/v1/quan-tri/nhan-vien` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `200/` | PASS |
| 77 | `POST /api/v1/quan-tri/nhan-vien` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 78 | `PUT /api/v1/quan-tri/nhan-vien/{ma}` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 79 | `POST /api/v1/quan-tri/nhan-vien/{ma}/khoa` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | PASS |
| 80 | `POST /api/v1/quan-tri/nhan-vien/{ma}/mo-khoa` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | PASS |
| 81 | `PUT /api/v1/quan-tri/nhan-vien/{ma}/quyen-phong` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 82 | `POST /api/v1/quan-tri/nhan-vien/{ma}/dat-lai-mat-khau` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 83 | `GET /api/v1/quan-tri/bien-ban-vi-pham` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `200/` | PASS |
| 84 | `POST /api/v1/quan-tri/bien-ban-vi-pham/{ma}/huy` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 85 | `PUT /api/v1/quan-tri/bien-ban-vi-pham/{ma}/dieu-chinh` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 86 | `GET /api/v1/quan-tri/thanh-ly/cho-quyet-dinh` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `200/` | PASS |
| 87 | `POST /api/v1/quan-tri/quyet-dinh-thanh-ly` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `400/DU_LIEU_KHONG_HOP_LE` | PASS |
| 88 | `GET /api/v1/quan-tri/bao-cao/{loai}` | `QuanTri` | `DA_CAI` | `401/CHUA_XAC_THUC` | `403/KHONG_DU_QUYEN` | `403/KHONG_DU_QUYEN` | `404/KHONG_TIM_THAY` | PASS |

## 4. Bảng kiểm tra chủ dữ liệu (BR-06) và phạm vi phòng (BR-05)

| Nhóm / Thao tác | Chiều kiểm quyền | Bằng chứng HTTP | Bằng chứng mức handler |
|---|---|---|---|
| `GET /api/v1/sv/phieu-muon/{ma}` | Chủ phiếu (SV khác trả `403 KHONG_DU_QUYEN`) | `PhamViDuLieuHttpTests` (Passed) | `DocPhieuMuonSvTests` |
| `GET /api/v1/sv/phieu-yeu-cau-muon/{ma}` | Chủ phiếu (SV) | Chưa kiểm HTTP | Đã tìm chuỗi trong bộ test `MuonTra` (chưa đọc từng ca) |
| `POST /api/v1/sv/dang-ky-cho/{ma}/roi` | Chủ đăng ký chờ (SV) | Chưa kiểm HTTP | Đã tìm chuỗi trong bộ test `MuonTra` (chưa đọc từng ca) |
| Danh sách của SV (`/sv/phieu-yeu-cau-muon`, `/sv/dang-ky-cho`, `/sv/phieu-muon`, `/sv/bien-ban-vi-pham`, `/sv/thong-bao`, `/sv/vi-pham`) | Lọc theo `sub` của token | Chưa kiểm HTTP (ma trận mới kiểm `200` với SV thử) | `DocPhieuMuonSvTests.UC05_DanhSach_ChiPhieuCuaMinhMoiNhatTruocVaPhanTrangOnDinh` (cho `/sv/phieu-muon`) |
| `GET /api/v1/quay/phieu-muon/{ma}` | Phạm vi phòng NV (NV khác phòng trả `403 PHONG_CHUA_CAP_QUYEN`) | `PhamViDuLieuHttpTests` (Passed) | `DocPhieuMuonQuayTests` |
| `POST /api/v1/quay/phieu-muon/kiem-tra-thiet-bi` | Phạm vi phòng NV + thu hồi/cấp phòng tức thì | `ThuHoiQuyenTrenThaoTacQuayHttpTests` (Passed) | — |
| Các thao tác `/quay/bien-ban-vi-pham*`, `/quay/phieu-muon/{ma}/de-xuat-bien-ban` | Phạm vi phòng NV (`IQuyenPhongService`) | `ViPhamPhamViHttpTests` (đã có sẵn; đã đọc phần setup/fixture) | Đã tìm chuỗi `PHONG_CHUA_CAP_QUYEN` trong bộ `ViPham` |
| Các thao tác `/quay` khác của `MuonTra` (duyệt, từ chối, giao, kiểm tra, danh sách chờ) | Phạm vi phòng NV (`IQuyenPhongService`) | Chưa kiểm HTTP | `DocPhieuMuonQuayTests` (cho danh sách/chi tiết); các ca ghi mới tìm chuỗi `PHONG_CHUA_CAP_QUYEN` trong `MuonTra\*Tests.cs` |

## 5. Thu hồi phòng, xóa cache và khóa tài khoản khi JWT còn hạn

- **Thao tác kiểm:** `POST /api/v1/quay/phieu-muon/kiem-tra-thiet-bi` trong `ThuHoiQuyenTrenThaoTacQuayHttpTests` dùng **một JWT duy nhất** của nhân viên mới tạo:
  1. Chưa cấp phòng → `403 PHONG_CHUA_CAP_QUYEN` (nạp cache quyền phòng).
  2. Quản trị cấp phòng qua `PUT /api/v1/quan-tri/nhan-vien/{ma}/quyen-phong` → gọi lại ngay bằng JWT cũ → `404 KHONG_TIM_THAY` (chứng minh cache 30 giây đã bị xóa ngay).
  3. Quản trị thu hồi phòng → gọi lại ngay bằng JWT cũ → `403 PHONG_CHUA_CAP_QUYEN`.
  4. Quản trị khóa nhân viên qua `POST /api/v1/quan-tri/nhan-vien/{ma}/khoa` → gọi lại ngay bằng JWT cũ → `403 TAI_KHOAN_BI_KHOA`.
- **Ghi chú:** Cơ chế kiểm tra tương tự trên `GET /api/v1/auth/toi` đã có sẵn từ D06-K/D07-K (`QuyenPhongNhanVienEndToEndTests`, `KhoaMoKhoaNhanVienEndToEndTests`).

## 6. Lỗi phát hiện và trạng thái V-1

### 6.1 Vấn đề V-1 — Đã đóng

- 33 thao tác thuộc DanhMuc/QuyDinh/BaoTri/BaoCao đã được Lợi ánh xạ trong 4 file `*Endpoints.cs` trên `feature/map-33-endpoints`, Khôi nối vào `Program.cs`, sửa route `POST /api/v1/quay/bao-tri` trong `BaoTriEndpoints.cs` (bỏ dấu `/` cuối sinh bởi `MapGroup` + `MapPost("")`), và cập nhật `C0-manifest-operation.csv` sang `DA_CAI` (88/88 `PASS`).

### 6.2 Lỗi và ghi nhận kỹ thuật

1. **`DF-D21-K-01` — 8 test HTTP MuonTra tự bỏ qua/lỗi khi thiếu biến môi trường `ConnectionStrings__Test`**
   - **Tái hiện:** Chạy `dotnet test backend\QuanLyMuonTra.sln -c Release --filter "FullyQualifiedName~GiaoThietBiHttpTests"` khi chưa đặt `$env:ConnectionStrings__Test`.
   - **Request / Nguyên nhân:** Các file `MuonTra\*HttpTests.cs` (ví dụ `GiaoThietBiHttpTests.cs`) đọc `Environment.GetEnvironmentVariable("ConnectionStrings__Test")` thay vì `KetNoiKiemThu`/`user-secrets`.
   - **Mong đợi:** Dùng cùng cơ chế `CanKetNoiTestFact` / `KetNoiKiemThu` như các bộ test tích hợp khác.
   - **Module:** MuonTra — **Owner:** Vương — **Trạng thái:** đã giao Vương (chưa sửa hộ theo phạm vi D21-K).
2. **Ghi nhận probe `GET /api/v1/sv/toi` (không phải lỗi chính sách):**
   - Khi probe bằng JWT sinh viên không có bản ghi trong `sinh_vien.sinh_vien`, endpoint trả `401 CHUA_XAC_THUC` ("Hồ sơ sinh viên không tồn tại.") đúng theo `openapi.yaml` (chỉ định nghĩa `200/401/403/500`, không có `404`). Đã xử lý trong `MaTranPhanQuyenHttpTests.cs` bằng cách seed và dọn bản ghi `KT21-SV-MATRAN` trong test, giữ nguyên mã production.

## 7. Giới hạn của đợt kiểm D21-K

1. Probe "đúng vai trò" trong `MaTranPhanQuyenHttpTests` dùng GUID ngẫu nhiên và body `{}`, chỉ khẳng định không bị cổng phân quyền chặn (không chứng minh luồng nghiệp vụ đầy đủ).
2. Mã `5xx` (nếu có) chỉ ghi nhận, không assert; trong lần chạy HTTP ma trận 88 thao tác có **0** phản hồi `5xx`.
3. Kiểm tra bí mật/nhật ký (D22-K), ảnh riêng tư/refresh token (D23-K), và gate NFR-01 cuối kỳ (D35/D40) không thuộc ngày 21.
4. Chủ dữ liệu/phòng ngoài 2 thao tác chi tiết phiếu (`PhamViDuLieuHttpTests`), `kiem-tra-thiet-bi` (`ThuHoiQuyenTrenThaoTacQuayHttpTests`) và nhóm ViPham (`ViPhamPhamViHttpTests`) hiện chỉ có bằng chứng mức handler (đã ghi rõ "chưa kiểm HTTP").
