# Bàn giao D38-N — Hoàn thiện hướng dẫn dữ liệu và báo cáo

## 1. Phạm vi và môi trường
- Task: D38-N (UC-11–13, 15, 16; API-Notes mục 9; G3). Người thực hiện: Trần Lê Đức Lợi (BE).
- Ngày/giờ thực tế: 2026-12-20 16:03–16:09 +07:00.
- Nhánh: `feature/data-and-report-guide`; HEAD `develop` nền: `58d723f44702036fb763336d98dde419acc4dc60`; HEAD khi chạy kiểm chứng (sau Commit 1): `9ba519ae75de989378a4927d864176ba50a25fa2`.
- Môi trường: Windows 11, PowerShell `5.1.26100.9444`, .NET SDK `9.0.321`, CSDL nghiệm thu `d30n_nghiem_thu` (cùng máy chủ PostgreSQL với `ConnectionStrings:Test`, không ghi URI; `psql` 17 nằm tại `C:\Program Files\PostgreSQL\17\bin\psql.exe`, không có trong `PATH`), scheduler tắt (`Scheduler__Bat=false`).
- Tệp tài liệu: `HUONG-DAN-DU-LIEU-VA-BAO-CAO.md` (hướng dẫn); tệp này (bàn giao).

## 2. Bản build
- So với bản ứng viên D37-K (`develop` `64f397761ab1d07098acd809b4c83eea5e6ffd7b`) trên `backend/src`, `backend/db`, `backend/docs/03-database`, `backend/docs/04-api`: không khác biệt.
- Git blob id: `schema.sql` `456bd1685b964fec5be26ebd01e48ffa8dca739f`; `openapi.yaml` `f443f402c682ac3ea0f9530dea334daaf9c2331d`.
- SHA-256 (cuối dòng LF): `schema.sql` `1CAF39D21926629FC91904890CE11C5B09D1BF46C7F59DF6237ED108DFFD5EB3`; `openapi.yaml` `AFCB3EC67CDEF9C3E7A9F1687C01D02D40B4F32A1E2CB120512C0DAA9F527419`.
- `operationId` trong `openapi.yaml`: `89`; dòng `DA_CAI` trong `C0-manifest-operation.csv`: `89` (`frontend/web/openapi/openapi.yaml`: `89`, F-2 đã đóng qua PR #224 `717448f`).

## 3. Kết quả chạy tự động
| Hạng mục | Kết quả | Trạng thái |
|---|---|---|
| `dotnet format QuanLyMuonTra.sln --verify-no-changes --no-restore` | mã thoát `0` | Đã kiểm chứng |
| `dotnet build QuanLyMuonTra.sln -c Release --no-restore` | `0 Warning(s), 0 Error(s)` (`13.01 s`) | Đã kiểm chứng |
| `QuanLyMuonTra.UnitTests` | `642 Passed / 0 Failed / 0 Skipped / 642 Total` (`3 s`) | Đã kiểm chứng |
| `IntegrationTests` (bộ lọc `BaoCao`, `BaoTriHttpTests`, `ManifestOperationTests`, `MaTranPhanQuyenOpenApiTests`, `BonModuleDoiChieuOpenApiTests`) | `101 Passed / 0 Failed / 3 Skipped / 104 Total` (`3 m 52 s`) | Đã kiểm chứng |
- Ca `Failed` (nếu có): không.
- Ca `Skipped`: 3 ca benchmark theo thiết kế (chỉ chạy khi đặt `D25N_CHAY_DO=1`):
  - `QuanLyMuonTra.IntegrationTests.BaoCao.D25NDoTruyVanCsdlTests.UC01_D25N_PhanTrangOnDinh_DsThietBiVaDenHanBaoTri`
  - `QuanLyMuonTra.IntegrationTests.BaoCao.D25NDoTruyVanCsdlTests.NFR03_D25N_DoThoiGianSoLenhVaExplain_DocDanhMucVaBaoCao`
  - `QuanLyMuonTra.IntegrationTests.BaoCao.D26NDoXuatBaoCaoCsdlTests.NFR03_D26N_DoThoiGianVaBoNhoXuatMuoiTamDauRa`

## 4. Sáu báo cáo × ba định dạng
- Bộ đếm CSDL nghiệm thu: `33|18|28|8|9|5|2|3|39|8` (chuẩn `33|18|28|8|9|5|2|3|39|8`).
- `so-sanh-bao-cao-nghiem-thu.ps1`: `Tong: 48 phep kiem, 0 khong dat.`; ca không đạt: không.
- Số dòng 18 tệp (V0), json/csv: kho `16`; quá hạn `9`; hư hỏng–mất `12`; tần suất `6`; vi phạm `3`; bảo trì–thanh lý `8`.

## 5. Ca lỗi và biên ngày qua HTTP (API cục bộ)
| # | Gọi | Kết quả thực tế |
|---|---|---|
| 1 | `GET /api/v1/quan-tri/bao-cao/qua-han` (không token) | `401 \| /api/v1/quan-tri/bao-cao/qua-han \| maLoi=CHUA_XAC_THUC \| soDong=` |
| 2 | `GET /api/v1/quan-tri/bao-cao/khong-co-loai-nay` | `404 \| /api/v1/quan-tri/bao-cao/khong-co-loai-nay \| maLoi=KHONG_TIM_THAY \| soDong=` |
| 3 | `GET /api/v1/quan-tri/bao-cao/qua-han?dinhDang=pdf` | `400 \| /api/v1/quan-tri/bao-cao/qua-han?dinhDang=pdf \| maLoi=DU_LIEU_KHONG_HOP_LE \| soDong=` |
| 4 | `GET /api/v1/quan-tri/bao-cao/qua-han?tuNgay=2026-13-45` | `400 \| /api/v1/quan-tri/bao-cao/qua-han?tuNgay=2026-13-45 \| maLoi=DU_LIEU_KHONG_HOP_LE \| soDong=` |
| 5 | `GET /api/v1/quan-tri/bao-cao/qua-han?tuNgay=2026-11-10&denNgay=2026-11-01` | `400 \| /api/v1/quan-tri/bao-cao/qua-han?tuNgay=2026-11-10&denNgay=2026-11-01 \| maLoi=DU_LIEU_KHONG_HOP_LE \| soDong=` |
| 6 | `GET /api/v1/quan-tri/bao-cao/tinh-trang-kho?tuNgay=2026-11-10&denNgay=2026-11-01` | `400 \| /api/v1/quan-tri/bao-cao/tinh-trang-kho?tuNgay=2026-11-10&denNgay=2026-11-01 \| maLoi=DU_LIEU_KHONG_HOP_LE \| soDong=` |
| 7 | `GET /api/v1/quan-tri/bao-cao/qua-han?denNgay=2026-11-15` | `200 \| /api/v1/quan-tri/bao-cao/qua-han?denNgay=2026-11-15 \| maLoi= \| soDong=3` |
| 8 | `GET /api/v1/quan-tri/bao-cao/qua-han?tuNgay=2026-11-25` | `200 \| /api/v1/quan-tri/bao-cao/qua-han?tuNgay=2026-11-25 \| maLoi= \| soDong=6` |
| 9 | `GET /api/v1/quan-tri/bao-cao/qua-han?tuNgay=2026-11-14&denNgay=2026-11-15` | `200 \| /api/v1/quan-tri/bao-cao/qua-han?tuNgay=2026-11-14&denNgay=2026-11-15 \| maLoi= \| soDong=2` |
- Ca 403: dẫn chứng D21-K, không chạy lại — `Chưa kiểm chứng` trong D38-N.

## 6. Thay đổi G3
- Hợp đồng: `GET /api/v1/quay/bao-tri/dang-mo` (89 thao tác); kiểm chứng bằng `BaoTriHttpTests` (`4/4 Passed`), `ManifestOperationTests` (`2/2 Passed`), `MaTranPhanQuyenOpenApiTests` (`1/1 Passed`), `BonModuleDoiChieuOpenApiTests` (`1/1 Passed`).
- F-2 (`frontend/web/openapi/openapi.yaml` thiếu thao tác): đã đóng qua PR #224 (`717448f`, 89 `operationId`).

## 7. Việc còn mở (chỉ ghi nhận)
- K-136; Q6/`O-D34N-01`; F-2 (đã đóng qua PR #224); ô văn bản vượt giới hạn Excel; ngưỡng bộ nhớ xuất báo cáo; ba ca `DanhMuc` trên CSDL kiểm thử dùng chung (không nằm trong bộ lọc A4 — chưa kiểm chứng lại trong D38-N).

## 8. Bị chặn / chưa kiểm chứng
- Đối chiếu SQL oracle trên dữ liệu Live: Chưa kiểm chứng.
- Dựng lại CSDL nghiệm thu từ đầu (A5b): Chưa kiểm chứng (dùng lại `d30n_nghiem_thu` đã có sẵn đúng bộ đếm `33|18|28|8|9|5|2|3|39|8`; `psql` 17 chưa thêm vào `PATH`).
- Ca 403 (SV/NV gọi báo cáo): Chưa kiểm chứng trong D38-N (dẫn chứng D21-K).
- Ghi nhận sự cố môi trường ở lượt chạy thử đầu (đã sửa trước lượt đạt): PowerShell 5.1 không có `[Security.Cryptography.RandomNumberGenerator]::GetBytes(n)` (cần `::Create().GetBytes(...)`), và gán `$builder.ConnectionString = ...` tạo key từ điển `ConnectionString` khiến lượt nháp đầu kết nối sang `postgres` (làm tạo tài khoản đọc thử `qt-nghiem-thu` trên `postgres`, không sửa dữ liệu nghiệp vụ); lượt chính thức dùng `set_ConnectionString`/`get_ConnectionString`, kiểm chặt `database=d30n_nghiem_thu` và đạt `48/48`.

## 9. Bằng chứng
- Lưu ngoài repo tại `%TEMP%\d38n\` (đã quét không chứa mật khẩu, token, chuỗi kết nối): `build-sha.txt`, `build.txt`, `unit-console.txt`, `tich-hop-console.txt`, `d38n-unit.trx`, `d38n-tich-hop.trx`, `ca-loi-va-bien-ngay.txt`, `tep-bao-cao-sha256.csv`, thư mục `bao-cao\` (18 tệp).
- Lưu ý: `format.txt` không sinh do `dotnet format` không in dòng nào; `so-sanh-bao-cao.txt` không được `Tee-Object` ghi do `so-sanh-bao-cao-nghiem-thu.ps1` dùng `Write-Host` (kết quả 48/48 đã ghi nhận đầy đủ từ stdout của lượt chạy).

## 10. Chốt ngày 38
- Giờ thực tế: 2026-12-20 16:03–16:09 +07:00 (≈ 6 phút chạy tự động sau Commit 1).
- Cho D39-N: hướng dẫn `HUONG-DAN-DU-LIEU-VA-BAO-CAO.md` đã có trên nhánh `feature/data-and-report-guide` (commit `9ba519a`, chưa gộp vào `develop`); D39-N dựng lại từ checkout sạch theo đúng hướng dẫn này.
- Nguy cơ ảnh hưởng ngày sau: không có thay đổi code/DB/hợp đồng. Lưu ý cho D39-N: cần thêm `C:\Program Files\PostgreSQL\17\bin` vào `PATH` nếu dùng `psql` trực tiếp; trên PowerShell 5.1 dùng `RandomNumberGenerator::Create().GetBytes(...)` thay vì `::GetBytes(...)`; cân nhắc dọn tài khoản đọc thử `qt-nghiem-thu` trên CSDL `postgres` nếu nhóm không cần.
