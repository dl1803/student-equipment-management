# Bàn giao D39-N — Dựng từ bản sao sạch và diễn tập phần quản trị

## 1. Phạm vi và môi trường
- Task: D39-N (UC-11–13, 15, 16). Người thực hiện: Trần Lê Đức Lợi (BE).
- Ngày kiểm chứng: 2026-12-21 (+07:00).
- Nhánh bàn giao: `feature/clean-build-and-admin-rehearsal`.
- HEAD `develop` đã kiểm chứng (bản sao sạch `C:\d39n\sach`): `111a9db6ab61cc63a9e6c1aa7e9e3e2106318e85` (`Merge pull request #217 from dl1803/docs/chung-huong-dan-d38l`).
- Môi trường: Windows 11, PowerShell `5.1.26100.9444`, Git `2.51.0.windows.2`, .NET SDK `9.0.321`, Node `v22.22.1`, npm `10.9.4`, `psql 17.12` (`C:\Program Files\PostgreSQL\17\bin`).
- CSDL: `d39n_kiem_thu` (chỉ `schema.sql`) và `d39n_nghiem_thu` (schema + fixture D30-N), đều mới tạo sau khi kiểm tra trước không có `d39n_*` (`0`), cùng máy chủ với `ConnectionStrings:Test` của người thực hiện (không ghi chuỗi kết nối). Cả hai đạt `11|35` (11 schema, 35 bảng) và seed `1|3|3|3`. Scheduler tắt (`Scheduler__Bat=false`).
- Cách ly bí mật: `APPDATA` trỏ sang thư mục rỗng; `dotnet user-secrets list` ở hai project (`QuanLyMuonTra.IntegrationTests`, `QuanLyMuonTra.Api`) đều in `No secrets configured for this application.`

## 2. Bản build
- `git rev-parse HEAD` (bản sao sạch): `111a9db6ab61cc63a9e6c1aa7e9e3e2106318e85`.
- `git rev-parse HEAD:backend/docs/03-database/schema.sql`: `456bd1685b964fec5be26ebd01e48ffa8dca739f`.
- `git rev-parse HEAD:backend/docs/04-api/openapi.yaml`: `f443f402c682ac3ea0f9530dea334daaf9c2331d`.
- `git rev-parse HEAD:frontend/web/openapi/openapi.yaml`: `f443f402c682ac3ea0f9530dea334daaf9c2331d`.
- Số `operationId` backend / web / dòng `DA_CAI`: `89` / `89` / `89`.
- Tệp D38-N trong bản sao sạch `develop`: có đủ cả `HUONG-DAN-DU-LIEU-VA-BAO-CAO.md` và `D38-N-ban-giao-hoan-thien-huong-dan-du-lieu-va-bao-cao.md`.
- So với D38-N (`58d723f44702036fb763336d98dde419acc4dc60`) trong `backend/src`, `backend/db`, `backend/docs/03-database`, `backend/docs/04-api`, `frontend/web`: giống hoàn toàn (không có tệp thay đổi).

## 3. Kết quả chạy tự động
| Hạng mục | Kết quả | Trạng thái |
|---|---|---|
| `dotnet format --verify-no-changes` | `exit=0` | Đã kiểm chứng |
| `dotnet build -c Release` | `0 Warning(s)`, `0 Error(s)` (12,14s) | Đã kiểm chứng |
| UnitTests | `642 Passed / 0 Failed / 0 Skipped / 642 Total` (1s) | Đã kiểm chứng |
| ArchitectureTests | `7 Passed / 0 Failed / 0 Skipped / 7 Total` (1s) | Đã kiểm chứng |
| IntegrationTests (`DanhMuc`, `QuyDinh`, `BaoTri`, `BaoCao`, `Contracts`) trên CSDL sạch `d39n_kiem_thu` | `278 Passed / 0 Failed / 3 Skipped / 281 Total` (10m 19s); so với D37-N `274/4/3/281`. Ba ca `Skipped` đúng là ba ca đo hiệu năng `D25N`/`D26N`. | Đã kiểm chứng |
| `DanhMucReaderCsdlTests.UC12_LayThietBi_NamTinhTrangTrongDuLieuThu_TraDungMaTinhTrang` | `Passed` | Đã kiểm chứng |
| `DsQuanTriCsdlTests.UC12_DsThietBi_ChiTietNhaCungCapVaGiaTriHienHanh` | `Passed` | Đã kiểm chứng |
| `DsQuanTriCsdlTests.UC12_DsThietBi_LocTheoTinhTrangVaTenKhongPhanBietHoaThuong` | `Passed` | Đã kiểm chứng |
| `D23NLichSuAnhBaoCaoThatTests.NFR07_UC12_UC13_DoiGiaTriPhiVaNgungSuDung_LichSuAnhChungTuVaSauBaoCaoKhongDoi` | `Passed` | Đã kiểm chứng |

## 4. Sáu báo cáo × ba định dạng
- API cục bộ: `/health` = `Healthy`, `/health/ready` = `Healthy`.
- Bộ đếm trước diễn tập (`d39n_nghiem_thu`): `33|18|28|8|9|5|2|3|39|8` (khớp chuẩn).
- `so-sanh-bao-cao-nghiem-thu.ps1`: `Tong: 48 phep kiem, 0 khong dat.`
- 18 tệp tải về (lưu SHA-256 tại `%TEMP%\d39n\tep-bao-cao-sha256.csv`):
  - `tinh-trang-kho`: `json=16`, `csv=16`, `xlsx=16`
  - `qua-han`: `json=9`, `csv=9`, `xlsx=9`
  - `hu-hong-mat`: `json=12`, `csv=12`, `xlsx=12`
  - `tan-suat-muon`: `json=6`, `csv=6`, `xlsx=6`
  - `vi-pham-sinh-vien`: `json=3`, `csv=3`, `xlsx=3`
  - `bao-tri-thanh-ly`: `json=8`, `csv=8`, `xlsx=8`
- So sánh với tệp D38-N: trên máy không có thư mục `%TEMP%\d38n\bao-cao` (`khong co ban D38-N de so`).

## 5. Diễn tập web (cùng bản sao sạch)
- Bảng Q1–Q8, N1–N4 và ảnh chụp: Chưa kiểm chứng (cần thao tác tương tác trên trình duyệt với `frontend/web`).
- Lần build web đầu/lần hai (B-01): Chưa kiểm chứng.
- Ca không token gọi `/api/v1/quan-tri/bao-cao/qua-han`: `401` (Đã kiểm chứng).
- Ba ca vai trò `403` (NV gọi báo cáo QT, QT gọi bảo trì NV, NV gọi danh mục QT): Chưa kiểm chứng (phụ thuộc tạo tài khoản `nv-d39n` ở Q4).
- Bộ đếm sau diễn tập: Chưa kiểm chứng.

## 6. Đối chiếu tài liệu và artefact
- Đường dẫn trong hướng dẫn D38-N (`duong-dan.txt`): `Tong THIEU: 0`.
- Liên kết tương đối trong `HUONG-DAN-DU-LIEU-VA-BAO-CAO.md`: `CO HUONG-DAN-KET-NOI-POSTGRESQL.md`.
- Danh mục artefact của N (trước khi thêm tệp D39-N này): `ket_qua_chuan=11`, `fixtures_sql=5`, `oracle_csv=3`, `ban_giao_N=28`.

## 7. Thay đổi tài liệu
- Cập nhật `backend/docs/05-delivery/HUONG-DAN-DU-LIEU-VA-BAO-CAO.md`:
  - Sửa 1 (mục 1.4): bổ sung hướng dẫn thêm `PATH` cho `psql` và `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass -Force` trên Windows.
  - Sửa 2 (mục 3): bổ sung biến `$env:Cors__AllowedOrigins = 'http://localhost:3000'` và giải thích bắt buộc khi chạy web cục bộ (đối chiếu `Program.cs` chỉ bật CORS khi biến này có giá trị).
  - Sửa 3 (mục 6): cập nhật trạng thái ba ca `DanhMuc` thành `Đạt trên CSDL sạch ở D39-N (278/0/3/281); nguyên nhân lỗi trên CSDL dùng chung chưa xác định`.

## 8. Việc còn mở / bị chặn / chưa kiểm chứng
- Diễn tập web tương tác Q1–Q8, N1–N4, kiểm tra build web (B-01), bộ đếm sau diễn tập và 3 ca vai trò `403`: Chưa kiểm chứng.
- D37-L chưa có bằng chứng bàn giao riêng trong repo; phần màn QT-05…08 cần kiểm chứng khi chạy Phần 5.
- Vercel production lỗi thời (K38T-01) nên không dùng; E2E trên Live không thuộc D39-N.
- Máy chủ PostgreSQL vẫn là Supabase của người thực hiện (không phải hạ tầng hoàn toàn tách biệt; CSDL `d39n_kiem_thu` và `d39n_nghiem_thu` là CSDL rỗng mới tạo, không đọc user-secrets khi chạy test/API).
- So sánh từng ô `json`/`xlsx` và SQL oracle trên dữ liệu Live: Chưa kiểm chứng.
- Nguyên nhân lỗi cũ của ba ca `DanhMuc` trên CSDL kiểm thử dùng chung: chưa xác định (trên CSDL sạch đều đã đạt).

## 9. Bằng chứng
- Lưu ngoài repo tại `%TEMP%\d39n\` (đã quét không chứa mật khẩu, token, chuỗi kết nối):
  - `api-stderr.txt`, `api-stdout.txt`, `bo-dem-truoc.txt`, `build-sha.txt`, `build.txt`, `dung-bien.ps1`, `duong-dan.txt`, `format.txt`, `kien-truc.txt`, `restore.txt`, `tep-bao-cao-sha256.csv`, `tich-hop.txt`, `unit.txt`.
  - Thư mục `trx/`: `kien-truc.trx`, `tich-hop.trx`, `unit.trx`.
  - Thư mục `bao-cao/`: 18 tệp (6 loại báo cáo × `json`/`csv`/`xlsx`).

## 10. Chốt ngày 39
- Phạm vi đã hoàn tất: dựng sạch `develop`, cách ly user-secrets, format/build/unit/architecture/integration (4 module trên DB sạch 278/0/3/281), nạp nghiệm thu, 48/48 phép kiểm HTTP, 18 tệp báo cáo, đối chiếu đường dẫn/artefact, cập nhật hướng dẫn và lập bàn giao D39-N.
- Phần còn mở chuyển bước tiếp: diễn tập web QT/NV + 3 ca `403`, chờ review PR và xác nhận từ Long/Thịnh/Khôi–Vương.
- Cho D40: các tệp bàn giao, bộ dữ liệu chuẩn D30-N, hướng dẫn dữ liệu & báo cáo đã đồng bộ cùng phiên bản `develop` `111a9db`.
