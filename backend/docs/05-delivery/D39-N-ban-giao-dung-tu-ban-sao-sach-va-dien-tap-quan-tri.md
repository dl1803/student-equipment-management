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
- **Build web (B-01):** `npm ci` thành công (`467` packages). `npm run build` **lần 1** thoát `exitCode: 1` với `Error [SecurityFatalError]` (Next.js `16.4.3` nhắc nâng cấp bảo mật). `npm run build` **lần 2** thành công (`exit=0`, `30/30` static pages).
- **Bảng Q1–Q8, N1–N4** (`http://localhost:3000` -> `http://localhost:5283`, viewport `1280×800`):

| Mã | Màn / thao tác | Kết quả | Ghi nhận thực tế |
|---|---|---|---|
| Q1 | `/qt/danh-muc/phong` | Đạt | Hiện đủ 8 phòng (`Phòng D17 P1`, `Phòng D17 P2`, `Phòng D18 P1`, `Phòng D18 P2`, `Phòng D19 BT1`, `Phòng D19 BT2`, `Phòng D19 P1`, `Phòng D19 P2`). |
| Q2 | `/qt/danh-muc/thiet-bi` | Đạt | Lọc `Tình trạng = Đang bảo trì/sửa chữa` giảm `33 -> 8`. Thêm `D39N-TB-01` (`Loại D17 A`, `Phòng D17 P1`, ngày `2026-01-01`). Lưu giá trị **2 lần** (`1.500.000` khi nhập kho, sửa lên `1.600.000`). |
| Q3 | `/qt/cau-hinh/*` (lần kiểm chứng đầu) | Đạt (có ghi chú UI) | `quy-dinh-muon` đủ 3 nhóm (Cao học 3/10h, Đại học 2/5h, Đồ án 3/10h); `phi-tre` 10 loại (A 50k, B 30k, C 10k); `khung-phat` đủ Nhẹ 15%, Vừa 40%, Nặng 80%. `tham-so` đặt `gioMoCua=07:00`, `gioDongCua=17:00`, tải lại vẫn giữ nguyên. Ghi chú UI: trước khi tải lại trang, banner `"Chưa thiết lập giờ quầy"` chưa tự ẩn ngay sau khi lưu. |
| Q4 | `/qt/tai-khoan-nhan-vien` (lần kiểm chứng đầu) | Đạt (có ghi chú UI) | Tạo `nv-d39n` (HTTP `201`), cấp quyền `Phòng D17 P1` thành công và bảng cập nhật đúng. Ghi chú UI: danh sách chọn phòng trong modal **Cấp quyền phòng** bị cắt chiều cao (~1 dòng hiển thị, vẫn cuộn/chọn bằng bàn phím được). |
| N1 | `/nv/bao-tri` (lập lịch) | Đạt | Lập lịch **Bảo trì định kỳ** cho `D17-TB-01`, không gặp 409 (`01a2971b-43fb-7b24-adea-a09b78a3609f`). |
| N2 | `/nv/bao-tri` (không tải lại trang) | Đạt | Ghi hoàn thành kết quả **Đưa về Sẵn sàng** (`Bảo trì định kỳ D39N`). |
| N3 | `/nv/bao-tri` (tiếp nhận sửa chữa) | Đạt | Tiếp nhận `D17-TB-06` (`01a2971b-aa12-7bca-b0b9-1212dc0c17ca`). |
| N4 | `/nv/bao-tri` (hoàn thành sửa chữa) | Đạt | Ghi hoàn thành kết quả **Đề xuất thanh lý**. `D17-TB-06` vẫn hiện ở tab chờ tiếp nhận sửa chữa cho đến khi thanh lý ở Q6 (khớp mục mở `O-D34N-01`). |
| Q5 | `/qt/thanh-ly` | Đạt | Hiện `D17-TB-06 · Thiết bị D17 06` (`1.000.000 VNĐ`). |
| Q6 | `/qt/thanh-ly` (quyết định) | Đạt | Lập quyết định sinh mã **`QD-261221-000001`**, danh sách chờ chuyển về rỗng. |
| Q7 | `/qt/bao-cao` | Đạt | Cả 6 báo cáo trả HTTP `200` (`tinh-trang-kho` 16, `qua-han` 9, `hu-hong-mat` 12, `tan-suat-muon` 6, `vi-pham-sinh-vien` 3, `bao-tri-thanh-ly` 11). **Xuất Excel** và **Xuất CSV** `bao-tri-thanh-ly` trả HTTP `200`. |
| Q8 | `/qt/bao-cao` (`Tình trạng kho`) | Đạt | Cặp `Loại D17 A` / `Phòng D17 P1`: `Sẵn sàng: 4`, `Đang mượn: 3`, `Bảo trì/sửa chữa: 0`, **`Đã thanh lý: 2`**, `Đã báo mất: 1`, `Tổng: 10`. |

- **Kiểm tra phân quyền trên web:**
  - `nv-d39n` mở `/qt/bao-cao`: chuyển hướng về `/nv` kèm banner `"Bạn không có quyền thực hiện thao tác này"` (Đạt).
  - `qt-d39n-ui` mở `/nv/bao-tri`: chuyển hướng về `/qt` kèm banner `"Bạn không có quyền thực hiện thao tác này"` (Đạt).
- **Kiểm tra phân quyền qua API (`vai-tro.txt`):**
  - NV gọi báo cáo QT (`/api/v1/quan-tri/bao-cao/qua-han`): `403` (`KHONG_DU_QUYEN`).
  - QT gọi bảo trì NV (`/api/v1/quay/bao-tri/den-han`): `403` (`KHONG_DU_QUYEN`).
  - NV gọi danh mục QT (`/api/v1/quan-tri/phong-thiet-bi`): `403` (`KHONG_DU_QUYEN`).
  - Không token (`/api/v1/quan-tri/bao-cao/qua-han`): `401` (`CHUA_XAC_THUC`).
- **Bộ đếm sau diễn tập (`bo-dem-sau.txt`):** `34|18|28|8|9|7|3|4|41|8` — **khớp chính xác** kỳ vọng suy ra (`thiet_bi` +1, `bao_tri_sua_chua` +2, `quyet_dinh_thanh_ly` +1, `chi_tiet_thanh_ly` +1, `lich_su_gia_tri` `39 + 2 = 41`).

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
- Gửi yêu cầu xác nhận cho Long (D37-L, kèm 2 ghi chú UI Q3/Q4), Thịnh (commit web ứng viên, Vercel K38T-01, G3 phía web) và Khôi/Vương (review PR).
- Next.js `16.4.3` báo có bản vá bảo mật (gây `SecurityFatalError` lần build đầu — B-01); không tự ý nâng cấp trong phạm vi task.
- D37-L chưa có bằng chứng bàn giao riêng trong repo; Q3/Q4 ở mục 5 là lần kiểm chứng đầu trên web.
- Vercel production lỗi thời (K38T-01) nên không dùng; E2E trên Live không thuộc D39-N.
- Máy chủ PostgreSQL vẫn là Supabase của người thực hiện (CSDL `d39n_kiem_thu` và `d39n_nghiem_thu` là CSDL rỗng mới tạo, không đọc user-secrets khi chạy test/API).
- So sánh từng ô `json`/`xlsx` và SQL oracle trên dữ liệu Live: Chưa kiểm chứng.
- Nguyên nhân lỗi cũ của ba ca `DanhMuc` trên CSDL kiểm thử dùng chung: chưa xác định (trên CSDL sạch đều đã đạt).

## 9. Bằng chứng
- Lưu ngoài repo tại `%TEMP%\d39n\` (đã quét không chứa mật khẩu, token, chuỗi kết nối):
  - `api-stderr.txt`, `api-stdout.txt`, `bo-dem-sau.txt`, `bo-dem-truoc.txt`, `build-sha.txt`, `build.txt`, `dung-bien.ps1`, `duong-dan.txt`, `format.txt`, `kien-truc.txt`, `restore.txt`, `tep-bao-cao-sha256.csv`, `tich-hop.txt`, `unit.txt`, `vai-tro.txt`, `web-build-1.txt`, `web-build-2.txt`.
  - Thư mục `trx/`: `kien-truc.trx`, `tich-hop.trx`, `unit.trx`.
  - Thư mục `bao-cao/`: 18 tệp (6 loại báo cáo × `json`/`csv`/`xlsx`).

## 10. Chốt ngày 39
- Phạm vi đã hoàn tất: Phần 0–7 đều có bằng chứng thật (dựng sạch `develop` `111a9db`, cách ly user-secrets, format/build/unit/architecture/integration 4 module trên DB sạch `278/0/3/281`, nạp nghiệm thu `33|18|28|8|9|5|2|3|39|8`, `48/48` phép kiểm HTTP, 18 tệp báo cáo, build web 2 lần B-01, diễn tập QT/NV Q1–Q8/N1–N4, phân quyền web + API 3×`403` + 1×`401`, bộ đếm sau `34|18|28|8|9|7|3|4|41|8`, đối chiếu đường dẫn/artefact, cập nhật hướng dẫn và lập bàn giao D39-N).
- Còn chờ thao tác nhóm: gửi tin nhắn Long/Thịnh/Khôi–Vương, mở PR và chờ CI xanh + review.
- Cho D40: các tệp bàn giao, bộ dữ liệu chuẩn D30-N, hướng dẫn dữ liệu & báo cáo đã đồng bộ cùng phiên bản `develop` `111a9db`.
