# Hướng dẫn dữ liệu và báo cáo (DanhMuc, QuyDinh, BaoTri, BaoCao)

- Người lập: Trần Lê Đức Lợi (D38-N) · Ngày: 2026-12-20
- Bản build đối chiếu: `develop` `58d723f44702036fb763336d98dde419acc4dc60` (xem `D38-N-ban-giao-hoan-thien-huong-dan-du-lieu-va-bao-cao.md` về kết quả chạy)
- Xác minh lại ở D40-N: `develop` `3bb848c3487857661847b1a62f472196cdd32226`; mã nguồn, dữ liệu, lược đồ và hợp đồng không đổi so với bản D39-N `111a9db6ab61cc63a9e6c1aa7e9e3e2106318e85`.
- Phạm vi: dữ liệu khởi tạo, ánh xạ EF, migration và sáu báo cáo của bốn module. Vận hành (cấu hình, sao lưu/phục hồi, job, email, ảnh) do tài liệu vận hành của D38-K phụ trách; kết nối PostgreSQL xem [HUONG-DAN-KET-NOI-POSTGRESQL.md](HUONG-DAN-KET-NOI-POSTGRESQL.md).
- Nguồn thẩm quyền: `BusinessRule.md` (nghiệp vụ), `schema.sql` (DDL), `openapi.yaml` (đường dẫn, DTO, mã lỗi), `API-Notes.md` mục 9 (cột và mốc lọc báo cáo).

## 1. Dữ liệu khởi tạo

### 1.1 Seed bắt buộc

Seed bắt buộc nằm trong `backend/docs/03-database/schema.sql` mục 10 và được chạy cùng lúc dựng lược đồ. Bản chạy lại được (idempotent) là `backend/db/seed-required/quy-dinh-bat-buoc.sql`.

| Bảng | Nội dung | Điều kiện |
|---|---|---|
| `quy_dinh.tham_so_he_thong` | Một dòng `id = 1`, các cột còn lại lấy mặc định của DDL: `so_ngay_khoa` 3, `thoi_gian_giu_cho_phut` 30, `an_han_phut` 15, `so_gio_gia_han_toi_da` 2, `nguong_vi_pham` 3, `so_lan_dang_nhap_sai_toi_da` 5 | `gio_mo_cua`, `gio_dong_cua` **để NULL** (ĐX-03, không có giá trị mặc định); quản trị viên đặt trước khi vận hành |
| `quy_dinh.khung_phat` | Ba khung: Nhẹ 15%, Vừa 40%, Nặng 80% | Chỉ thêm nếu chưa có khung trùng tên |
| `sinh_vien.nhom_sinh_vien` (và `truong_gia_lap.nhom_sinh_vien_truong`) | `DAI_HOC`, `CAO_HOC`, `DO_AN_TOT_NGHIEP` | — |
| `quy_dinh.quy_dinh_muon` | Quy định chung (`ma_loai` rỗng): `DAI_HOC` 2 thiết bị/5 giờ; `CAO_HOC` và `DO_AN_TOT_NGHIEP` 3 thiết bị/10 giờ | Chỉ thêm nếu nhóm đã có trong `sinh_vien.nhom_sinh_vien` và chưa có quy định chung |
| `sinh_vien.dong_bo_trang_thai` | Một dòng `id = 1` | — |

Không có trong seed bắt buộc (không tự thêm): tài khoản quản trị viên đầu tiên (ứng dụng tạo từ biến môi trường `Seed__AdminUser`, `Seed__AdminPassword`; chỉ tạo khi chưa tồn tại, không ghi đè mật khẩu); danh mục thiết bị và mức phí (ĐX-05); giá trị `gio_mo_cua`, `gio_dong_cua`.

### 1.2 Dữ liệu demo/thử (tách riêng, chỉ dùng cho CSDL kiểm thử)

| Tệp | Nội dung |
|---|---|
| `backend/db/seed-demo/C3-du-lieu-thu.sql` | 2 phòng, 2 loại, 10 thiết bị `TEST-*` (đủ năm tình trạng), 10 dòng lịch sử giá trị, 1 quy định mượn riêng theo loại, 2 khung phạt thử. Dùng `ON CONFLICT DO NOTHING` |
| `backend/db/seed-demo/C3-du-lieu-thu-ncc.sql` | 3 nhà cung cấp thử và liên kết với thiết bị `TEST-*` |
| `backend/db/seed-demo/C3-oracle-tinh-trang-kho.csv` | Kết quả mong đợi của báo cáo tình trạng kho trên bộ `C3` (4 dòng) |

Không nạp các tệp này vào CSDL triển khai thật (KT mục 5.7: seed demo chỉ để kiểm thử).

### 1.3 Bộ dữ liệu nghiệm thu sáu báo cáo (D30-N)

Năm fixture SQL (thư mục `backend/tests/QuanLyMuonTra.IntegrationTests/BaoCao/`), nạp theo thứ tự:

1. `D17-N-du-lieu-thu-kho.sql`
2. `D17-N-du-lieu-thu-qua-han.sql`
3. `D18-N-du-lieu-thu.sql`
4. `D19-N-du-lieu-thu-vi-pham.sql`
5. `D19-N-du-lieu-thu-bao-tri.sql`

Script `backend/db/nap-du-lieu-nghiem-thu-bao-cao.ps1` nạp cả năm tệp và thêm một dòng `lich_su_gia_tri` (giá trị 1.000.000) cho thiết bị `D17-TB-%`, `D18-TB-%`, trong **một giao dịch**; **từ chối** nếu CSDL đích đã có thiết bị hoặc phiếu mượn. Chỉ nạp vào CSDL nghiệm thu riêng, chưa có dữ liệu.

Số dòng chuẩn sau khi nạp, thứ tự `thiet_bi|phieu_muon|chi_tiet_phieu_muon|bien_ban_vi_pham|vi_pham|bao_tri_sua_chua|quyet_dinh_thanh_ly|chi_tiet_thanh_ly|lich_su_gia_tri|sinh_vien`: **`33|18|28|8|9|5|2|3|39|8`**. Câu lệnh đếm:

```sql
SELECT (SELECT count(*) FROM danh_muc.thiet_bi) || '|' || (SELECT count(*) FROM muon_tra.phieu_muon) || '|' || (SELECT count(*) FROM muon_tra.chi_tiet_phieu_muon) || '|' || (SELECT count(*) FROM vi_pham.bien_ban_vi_pham) || '|' || (SELECT count(*) FROM vi_pham.vi_pham) || '|' || (SELECT count(*) FROM bao_tri.bao_tri_sua_chua) || '|' || (SELECT count(*) FROM bao_tri.quyet_dinh_thanh_ly) || '|' || (SELECT count(*) FROM bao_tri.chi_tiet_thanh_ly) || '|' || (SELECT count(*) FROM danh_muc.lich_su_gia_tri) || '|' || (SELECT count(*) FROM sinh_vien.sinh_vien)
```

### 1.4 Dựng CSDL nghiệm thu từ đầu (PowerShell, thư mục gốc repo)

Yêu cầu: PostgreSQL có quyền tạo CSDL và tạo role (`schema.sql` tạo role `app_backend` nếu chưa có); công cụ `psql` có trong `PATH`. Trên Windows, nếu `psql` chưa có trong `PATH`, chạy `$env:Path += ';C:\Program Files\PostgreSQL\17\bin'` trong phiên PowerShell đó (đổi số phiên bản cho đúng bản đã cài). Cũng cần `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass -Force` trong phiên đó để chạy các tệp `.ps1` của repo.

```powershell
$env:PGCLIENTENCODING = 'UTF8'
psql -X -v ON_ERROR_STOP=1 "--dbname=<uri-toi-csdl-postgres-cua-may-chu>" -c "CREATE DATABASE <ten_csdl_nghiem_thu>"
$env:URI_NGHIEM_THU = '<postgresql://nguoi-dung:mat-khau@may-chu:cong/ten_csdl_nghiem_thu>'
psql -X -q -v ON_ERROR_STOP=1 "--dbname=$env:URI_NGHIEM_THU" -f backend\docs\03-database\schema.sql
.\backend\db\nap-du-lieu-nghiem-thu-bao-cao.ps1 -TenBienUri URI_NGHIEM_THU
```

Kiểm tra bằng câu lệnh đếm ở mục 1.3. Xong thì xóa biến: `Remove-Item Env:URI_NGHIEM_THU`. Không ghi URI vào tệp nào trong repo.

## 2. Ánh xạ dữ liệu và migration của bốn module

### 2.1 Ánh xạ EF Core

| Module | Schema | Bảng được ánh xạ EF (`Infrastructure/*Configuration.cs`) | Ghi chú |
|---|---|---|---|
| DanhMuc | `danh_muc` | `phong_thiet_bi`, `loai_thiet_bi`, `nha_cung_cap`, `thiet_bi`, `lich_su_gia_tri`, `thiet_bi_nha_cung_cap`, `loai_thiet_bi_nha_cung_cap` | `thiet_bi`: cột `xmin` làm concurrency token; `tinh_trang` chuyển đổi chuỗi mã ↔ enum |
| QuyDinh | `quy_dinh` | `tham_so_he_thong`, `khung_phat`, `quy_dinh_muon` | `tham_so_he_thong` chỉ một dòng (`id = 1`) |
| BaoTri | `bao_tri` | `bao_tri_sua_chua` | `quyet_dinh_thanh_ly`, `chi_tiet_thanh_ly` **không** có cấu hình EF; handler thanh lý truy cập bằng SQL |
| BaoCao | — | Không có | Chỉ đọc bằng SQL (`Database.SqlQuery`) trên bảng của module khác |

Cơ chế nạp: `AppDbContext.OnModelCreating` gọi `ApplyConfigurationsFromAssembly` cho từng assembly được khai báo trong `backend/src/QuanLyMuonTra.Api/Program.cs` (DanhMuc, QuyDinh, MuonTra, ViPham, BaoTri, TaiKhoan). Quy ước: tên cột `snake_case` khai báo bằng `HasColumnName`; trạng thái lưu `text` có `CHECK` (KT mục 5.4).

### 2.2 Migration

- Bản nền `0001_nen` chính là `backend/docs/03-database/schema.sql`, được bundle `QuanLyMuonTra.Migrator` nhúng sẵn. Đến bản build ghi ở đầu tài liệu, bốn module **không có migration riêng**: `backend/db/migrations/` chỉ có `README.md`. Thay đổi G3 (endpoint đọc) **không đổi lược đồ**.
- Thay đổi lược đồ sau này: thêm tệp `backend/db/migrations/NNNN_mo-ta.sql` (bắt đầu `0002`, 4 chữ số), SQL tiến thẳng, **không** chứa lệnh điều khiển giao dịch; bảng mới phải `GRANT` cho `app_backend`, bật RLS, có policy; không sửa tệp đã gộp vào `develop`/`main` (CV 7.4, 18.3; `migrations/README.md`).
- Áp dụng bằng bundle trước khi triển khai, sau khi sao lưu: `dotnet run --project backend\src\QuanLyMuonTra.Migrator -- --connection "<chuoi-ket-noi-npgsql>"` (tùy chọn thêm tên phiên bản đích). Không chạy migration lúc ứng dụng khởi động. Tự động hóa trong pipeline: OPEN (K-129). Quy trình sao lưu/phục hồi: xem tài liệu vận hành của D38-K.

## 3. Chạy API cục bộ để đối chiếu báo cáo

Cửa sổ PowerShell riêng, thư mục `backend`:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:ConnectionStrings__Default = '<chuoi-ket-noi-npgsql-toi-csdl-nghiem-thu>'
$jwtBytes = New-Object byte[] 48
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($jwtBytes)
$rng.Dispose()
$env:Jwt__Secret = [Convert]::ToBase64String($jwtBytes)
$env:Scheduler__Bat = 'false'
$env:Cors__AllowedOrigins = 'http://localhost:3000'
$env:Seed__AdminUser = '<ten-quan-tri-thu>'
$env:Seed__AdminPassword = '<mat-khau-tu-8-ky-tu-tro-len>'
dotnet run --project src\QuanLyMuonTra.Api -c Release --no-launch-profile --urls http://localhost:5283
```

- Bắt buộc tắt scheduler (`Scheduler__Bat=false`): phiếu `PM-261128-917006` đang `DANG_MUON` quá hẹn; nếu job J2 chạy, `qua-han` V0 tăng từ 9 lên 10 dòng.
- `Jwt__Secret` tối thiểu 32 byte. Địa chỉ `http://localhost:5283` trùng `launchSettings.json`.
- Kiểm tra: `GET /health` và `GET /health/ready` đều `Healthy`.
- Dùng web chạy cục bộ (http://localhost:3000) thì phải đặt Cors__AllowedOrigins như trên: thiếu biến này API không bật CORS và trình duyệt chặn mọi lệnh gọi từ web. Chạy script PowerShell ở mục 4.6 không cần biến này.

## 4. Sáu báo cáo

Endpoint: `GET /api/v1/quan-tri/bao-cao/{loai}?tuNgay=&denNgay=&dinhDang=` — chính sách `QuanTri` (`operationId` `qtBaoCao`).
`{loai}`: `tinh-trang-kho`, `qua-han`, `hu-hong-mat`, `tan-suat-muon`, `vi-pham-sinh-vien`, `bao-tri-thanh-ly`. `dinhDang`: `json` (mặc định), `csv`, `xlsx`.

### 4.1 Mốc lọc ngày

- `tuNgay`, `denNgay`: định dạng `yyyy-MM-dd`, là ngày lịch múi giờ Asia/Ho_Chi_Minh, **gồm cả hai đầu**; bỏ trống đầu nào thì không giới hạn đầu đó; không có dữ liệu trong kỳ thì kết quả rỗng.
- Ví dụ biên (nguồn: `D12-N-oracle-bien-ngay.csv`): thời điểm `2026-11-14T16:59:59Z` là 23:59:59 ngày 14/11 giờ Việt Nam → thuộc ngày 14/11; `2026-11-14T17:00:00Z` là 00:00 ngày 15/11 → thuộc ngày 15/11.

| Báo cáo | Mốc lọc (cột nguồn) | Thứ tự dòng |
|---|---|---|
| `tinh-trang-kho` | Không lọc theo ngày (ảnh chụp hiện tại). Vẫn kiểm tra `tuNgay/denNgay` (sai định dạng hoặc đảo ngày → 400); JSON trả `tuNgay`, `denNgay` là `null` | `tenLoai`, `tenPhong`, `maLoai`, `maPhong` |
| `qua-han` | Ngày của `phieu_muon.ngay_gio_hen_tra`; chỉ phiếu `QUA_HAN`, thiết bị chưa trả | `ngayGioHenTra`, `maPhieu`, `maThietBi` |
| `hu-hong-mat` | Ngày của `phieu_muon.ngay_gio_muon` | `ngayGioMuon`, `maPhieu`, `maThietBi` |
| `tan-suat-muon` | Ngày của `phieu_muon.ngay_gio_muon` | `tenLoai`, `maLoai` |
| `vi-pham-sinh-vien` | Ngày của `vi_pham.thoi_diem_ghi_nhan` | `maSV` |
| `bao-tri-thanh-ly` | `BAO_TRI`: ngày của `bao_tri_sua_chua.ngay_lap`; `THANH_LY`: `quyet_dinh_thanh_ly.ngay_thanh_ly` (kiểu ngày) | `loaiBanGhi` (BAO_TRI trước), `ngayLap`, `ngayThanhLy`, `maQuyetDinh`, `maThietBi`, mã bảo trì |

Công thức `soNgayTre` (báo cáo `qua-han`): bằng `0` nếu thời điểm xuất còn trong hạn + ân hạn (`an_han_phut`); ngược lại `max(1, ngày lịch Việt Nam lúc xuất − ngày lịch Việt Nam của hẹn trả)`. Vì tính theo thời điểm xuất nên **giá trị đổi theo ngày chạy**.
`tinh-trang-kho` đếm mọi thiết bị trong `danh_muc.thiet_bi` (kể cả đã ngưng sử dụng), theo từng cặp loại–phòng có thiết bị.

### 4.2 Bảng cột (đúng thứ tự ở cả ba định dạng)

**`tinh-trang-kho`**

| Stt | Khóa JSON | Tiêu đề CSV/XLSX | Rỗng được |
|---|---|---|---|
| 1 | `maLoai` | Mã loại | không |
| 2 | `tenLoai` | Tên loại | không |
| 3 | `maPhong` | Mã phòng | không |
| 4 | `tenPhong` | Phòng | không |
| 5 | `soSanSang` | Sẵn sàng | không |
| 6 | `soDangDuocMuon` | Đang mượn | không |
| 7 | `soDangBaoTriSuaChua` | Bảo trì/sửa chữa | không |
| 8 | `soDaThanhLy` | Đã thanh lý | không |
| 9 | `soDaBaoMat` | Đã báo mất | không |
| 10 | `tong` | Tổng | không |

**`qua-han`**

| Stt | Khóa JSON | Tiêu đề CSV/XLSX | Rỗng được |
|---|---|---|---|
| 1 | `maPhieu` | Mã phiếu mượn | không |
| 2 | `maSV` | MSSV | không |
| 3 | `hoTen` | Họ tên | không |
| 4 | `lop` | Lớp | có |
| 5 | `ngayGioMuon` | Ngày giờ mượn | không |
| 6 | `ngayGioHenTra` | Hẹn trả | không |
| 7 | `soNgayTre` | Số ngày trễ | không |
| 8 | `maThietBi` | Mã thiết bị | không |
| 9 | `tenThietBi` | Tên thiết bị | không |
| 10 | `tenPhong` | Phòng | không |

**`hu-hong-mat`**

| Stt | Khóa JSON | Tiêu đề CSV/XLSX | Rỗng được |
|---|---|---|---|
| 1 | `maThietBi` | Mã thiết bị | không |
| 2 | `tenThietBi` | Tên thiết bị | không |
| 3 | `tenLoai` | Loại | không |
| 4 | `tenPhong` | Phòng | không |
| 5 | `ketQuaKiemTra` | Kết quả kiểm tra (`HU_HONG`, `THIEU_PHU_KIEN`, `MAT`) | không |
| 6 | `tinhTrangKhiTra` | Tình trạng khi trả | có |
| 7 | `maPhieu` | Mã phiếu mượn | không |
| 8 | `maSV` | MSSV | không |
| 9 | `hoTen` | Họ tên | không |
| 10 | `ngayGioMuon` | Ngày giờ mượn | không |
| 11 | `ngayGioTraThucTe` | Ngày giờ trả (rỗng với `MAT`) | có |
| 12 | `maBienBan` | Mã biên bản (rỗng nếu chưa lập) | có |

**`tan-suat-muon`**

| Stt | Khóa JSON | Tiêu đề CSV/XLSX | Rỗng được |
|---|---|---|---|
| 1 | `maLoai` | Mã loại | không |
| 2 | `tenLoai` | Tên loại | không |
| 3 | `soLuotMuon` | Số lượt mượn (mỗi thiết bị trong phiếu một lượt) | không |
| 4 | `soPhieuMuon` | Số phiếu mượn | không |

**`vi-pham-sinh-vien`**

| Stt | Khóa JSON | Tiêu đề CSV/XLSX | Rỗng được |
|---|---|---|---|
| 1 | `maSV` | MSSV | không |
| 2 | `hoTen` | Họ tên | không |
| 3 | `lop` | Lớp | có |
| 4 | `soTraTre` | Trả trễ | không |
| 5 | `soHuHong` | Hư hỏng | không |
| 6 | `soMat` | Mất | không |
| 7 | `soKhongDenNhan` | Không đến nhận | không |
| 8 | `tongSoViPham` | Tổng số vi phạm | không |

**`bao-tri-thanh-ly`**

| Stt | Khóa JSON | Tiêu đề CSV/XLSX | Rỗng được |
|---|---|---|---|
| 1 | `loaiBanGhi` | Loại bản ghi (`BAO_TRI`, `THANH_LY`) | không |
| 2 | `maThietBi` | Mã thiết bị | không |
| 3 | `tenThietBi` | Tên thiết bị | không |
| 4 | `tenPhong` | Phòng | không |
| 5 | `loaiThucHien` | Loại thực hiện (chỉ `BAO_TRI`) | có |
| 6 | `ngayLap` | Ngày lập (chỉ `BAO_TRI`) | có |
| 7 | `ngayHoanThanh` | Ngày hoàn thành (rỗng nếu chưa xong) | có |
| 8 | `ketQuaBaoTri` | Kết quả (`DUA_VE_SAN_SANG`, `DE_XUAT_THANH_LY`) | có |
| 9 | `noiDungThucHien` | Nội dung thực hiện | có |
| 10 | `maQuyetDinh` | Mã quyết định thanh lý (chỉ `THANH_LY`) | có |
| 11 | `ngayThanhLy` | Ngày thanh lý (chỉ `THANH_LY`) | có |

### 4.3 Định dạng đầu ra và UTF-8 (quyết định D20-N, Khôi xác nhận)

| Mục | Quy tắc |
|---|---|
| JSON | `application/json`, UTF-8 không BOM, không escape chữ có dấu. Dạng `{ "loai", "tuNgay", "denNgay", "taoLuc", "dsDong": [...] }`; ô rỗng là `null`; số nguyên là số |
| CSV | `text/csv`, **UTF-8 có BOM**, phân cách dấu phẩy, xuống dòng `CRLF`; ô có dấu phẩy, nháy kép hoặc xuống dòng được bọc nháy kép. Chuỗi bắt đầu bằng `=`, `+`, `-`, `@`, tab hoặc CR được thêm tiền tố `'` (chống chèn công thức) |
| XLSX | `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`; một sheet tên bằng `{loai}`; dòng 1 là tiêu đề, số nguyên lưu dạng số, còn lại dạng văn bản |
| Tên tệp tải về | `bao-cao-{loai}.csv`, `bao-cao-{loai}.xlsx` (header `attachment`); JSON không có `attachment` |
| Thời điểm | ISO 8601 UTC kết thúc `Z`, giữ phần lẻ giây; ngày `yyyy-MM-dd` — giống nhau ở cả ba định dạng |

Khi xem trên Windows: mở CSV bằng Excel hiển thị đúng tiếng Việt nhờ BOM. Trong PowerShell đọc tệp bằng `-Encoding UTF8` (`Get-Content`, `Import-Csv`); với Windows PowerShell 5.1, không in thẳng thân phản hồi của `Invoke-RestMethod` vì có thể sai dấu khi phản hồi không khai báo charset; tải bằng `-OutFile` rồi đọc `-Encoding UTF8`.

### 4.4 Ca lỗi

| Tình huống | Kết quả |
|---|---|
| Không có token | `401` (`CHUA_XAC_THUC`) |
| Vai trò SV hoặc NV | `403` (`KHONG_DU_QUYEN`) — dẫn chứng ma trận quyền D21-K, thao tác 88 |
| `{loai}` không tồn tại | `404` `KHONG_TIM_THAY` |
| `dinhDang` khác `json`/`xlsx`/`csv` | `400` `DU_LIEU_KHONG_HOP_LE` |
| `tuNgay`/`denNgay` không đúng `yyyy-MM-dd` hoặc ngày không tồn tại | `400` `DU_LIEU_KHONG_HOP_LE` |
| `denNgay` sớm hơn `tuNgay` (kể cả `tinh-trang-kho`) | `400` `DU_LIEU_KHONG_HOP_LE` |

Thứ tự kiểm tra tham số: loại → định dạng → `tuNgay` → `denNgay` → thứ tự hai ngày.

Giới hạn đã biết: ô văn bản vượt giới hạn của Excel làm xuất XLSX thất bại, không cắt dữ liệu (D20-N, OPEN).

### 4.5 Kết quả chuẩn

Thư mục `backend/db/seed-demo/D30-N-ket-qua-chuan/`, 11 tệp CSV (UTF-8, không BOM, xuống dòng LF; tiêu đề trùng tiêu đề CSV xuất ra). Chuẩn so sánh ở **mức từng ô**, không so byte với tệp API trả về (API có BOM và CRLF).

| Báo cáo | V0 (không lọc) | V1 (`2026-11-14`..`2026-11-15`) | V2 (`2030-01-01`..`2030-01-31`) |
|---|---|---|---|
| `tinh-trang-kho` | 16 dòng | — (không lọc ngày) | — |
| `qua-han` | 9 | 2 | 0 |
| `hu-hong-mat` | 12 | 3 | 0 |
| `tan-suat-muon` | 6 | 2 | 0 |
| `vi-pham-sinh-vien` | 3 | 2 | 0 |
| `bao-tri-thanh-ly` | 8 | 2 | 0 |

Lưu ý: cột `Số ngày trễ` của `qua-han` trong CSV chuẩn là giá trị tại lúc tạo; khi so sánh phải tính lại theo giờ Việt Nam lúc gọi (script đã xử lý).

### 4.6 Cách đối chiếu

1. **Script HTTP** (48 phép kiểm: 6 báo cáo × V0/V1/V2 × 3 định dạng; `tinh-trang-kho` chỉ V0). API đang chạy theo mục 3:

```powershell
$env:MAT_KHAU_QT = '<mat-khau-Seed__AdminPassword>'
.\backend\db\so-sanh-bao-cao-nghiem-thu.ps1 -UrlApi http://localhost:5283 -TenDangNhap <ten-quan-tri-thu> -TenBienMatKhau MAT_KHAU_QT
Remove-Item Env:MAT_KHAU_QT
```

   Kết quả mong đợi: `Tong: 48 phep kiem, 0 khong dat.` JSON/XLSX chỉ so số dòng; CSV so từng ô.

2. **Kiểm thử tự động** (cần `ConnectionStrings:Test`): từ thư mục `backend`:

```powershell
dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --filter "FullyQualifiedName~BaoCao"
```

   Các lớp chính: `BaoCaoDoiChieuDuLieuThatTests` (đối chiếu với SQL oracle trong `OracleSqlBaoCao.cs`), `XuatBaoCaoCsdlTests` (18 đầu ra), `BaoCaoHttpTests` (kiểu nội dung, tên tệp, ca lỗi), `OracleBaoCaoTests`. Ba ca đo hiệu năng `D25N`/`D26N` bị `Skipped` theo thiết kế (chỉ chạy khi đặt `D25N_CHAY_DO=1`).

## 5. Thay đổi G3 đã được duyệt

- Quyết định: G3 **đã chốt 2026-12-12 (K-142)** — `C0-decision-register.md`.
- Thêm một thao tác **chỉ đọc**, tổng thao tác OpenAPI từ 88 lên **89**:

| Mục | Giá trị |
|---|---|
| Đường dẫn | `GET /api/v1/quay/bao-tri/dang-mo` |
| `operationId` | `quayDsBaoTriDangMo` |
| Chính sách | `NhanVien`; chỉ các phòng được cấp quyền |
| Tham số | `maPhong` (lọc, tùy chọn), `trang` (mặc định 1), `kichThuoc` (mặc định 20) |
| Phản hồi `200` | `BaoTriSuaChuaPage` (hồ sơ có `ket_qua IS NULL`, tương đương `ngay_hoan_thanh IS NULL` nhờ ràng buộc `ck_bt_hoan_thanh_dong_bo`) |
| Thứ tự | `ngay_lap` tăng dần, rồi `ma_bao_tri` tăng dần |
| Lỗi | `400`, `401`, `403`, `500` |
| Lược đồ | Không đổi (không có migration) |
| Dùng để | Tìm lại `maBaoTri` sau khi tải lại trang rồi gọi `POST /api/v1/quay/bao-tri/{ma}/hoan-thanh` (UC-11) |

- Thay đổi hợp đồng kèm theo (cộng thêm, theo D37-N mục 2): mã lỗi `409 DA_DANG_KY_CHO`; lỗi `400` của `hoan-thanh` khi `ngayHoanThanh` sớm hơn `ngayLap` có `errors.ngayHoanThanh`.
- Đồng bộ: `API-Notes.md` dòng 151 (thao tác 89) và `C0-manifest-operation.csv` (89 dòng `DA_CAI`) đã khớp.
- Đồng bộ phía web: `frontend/web/openapi/openapi.yaml` đã có thao tác này (F-2 đã đóng qua PR #224, `717448f`; 89 `operationId`).
- Kiểm chứng: `BaoTriHttpTests`, `ManifestOperationTests`, `MaTranPhanQuyenOpenApiTests` (kết quả theo bản build ở bàn giao D38-N).
- Giới hạn phía web: màn NV-14 chưa gọi thao tác này (D37-T), nên tải lại trang vẫn mất bản ghi đang mở trên màn hình.

## 6. Việc còn mở liên quan dữ liệu và báo cáo

| Mục | Trạng thái | Nguồn |
|---|---|---|
| K-136: nhóm sinh viên chưa có quy định mượn chung (`ma_loai` rỗng) | OPEN | D30-N mục 4 |
| Q6/`O-D34N-01`: thiết bị `DE_XUAT_THANH_LY` đã đóng hồ sơ vẫn xuất hiện ở `cho-tiep-nhan-sua-chua` | Chờ nhóm quyết định | D34-N mục 6, D35-N |
| F-2: bản `openapi.yaml` phía web chưa có `dang-mo` | Đã đóng (PR #224, `717448f`; 89 `operationId`) | D37-N, K-145 |
| Ô văn bản quá giới hạn Excel làm XLSX lỗi | OPEN | D20-N mục 6 |
| Ngưỡng bộ nhớ khi xuất báo cáo | Chưa chốt | D26-N mục 6 |
| Đối chiếu SQL oracle trên dữ liệu Live | Chưa kiểm chứng | D37-N mục 4 |
| Ba ca `DanhMuc` lỗi trên CSDL kiểm thử dùng chung (`TEST-LAP-001` đang `DANG_BAO_TRI_SUA_CHUA`) | Đạt trên CSDL sạch ở D39-N (278/0/3/281); nguyên nhân lỗi trên CSDL dùng chung chưa xác định | D30-N, D35-N, D37-N, D39-N |

## 7. Phục hồi dữ liệu của bốn module

Quy trình sao lưu, phục hồi CSDL, ảnh và quay lui: [D38-K mục 4](D38-K-huong-dan-van-hanh-va-minh-chung-backend.md). Lần diễn tập phục hồi đã có bằng chứng: [D27-K mục 2](D27-K-ban-giao-kiem-nang-cap-migration-va-phuc-hoi-csdl.md) (09/12/2026, CSDL kiểm thử); chưa diễn tập lại sau đó trong phạm vi D39-N, D40-N.

Sau khi phục hồi vào CSDL trống, kiểm thêm các điểm sau (PowerShell, thư mục gốc repo, `psql` có trong `PATH`, hai biến `URI_NGUON`, `URI_DICH` chỉ đặt trong phiên):

```powershell
$env:PGCLIENTENCODING = 'UTF8'
psql -X -A -t -v ON_ERROR_STOP=1 "--dbname=$env:URI_NGUON" -f backend\db\doi-chieu-csdl.sql -o "$env:TEMP\doi-chieu-nguon.txt"
psql -X -A -t -v ON_ERROR_STOP=1 "--dbname=$env:URI_DICH" -f backend\db\doi-chieu-csdl.sql -o "$env:TEMP\doi-chieu-dich.txt"
Compare-Object (Get-Content "$env:TEMP\doi-chieu-nguon.txt" -Encoding UTF8) (Get-Content "$env:TEMP\doi-chieu-dich.txt" -Encoding UTF8)
```

Không có khác biệt là đạt, với điều kiện CSDL nguồn không ghi thêm dữ liệu sau lúc sao lưu.

```sql
SELECT id, gio_mo_cua, gio_dong_cua FROM quy_dinh.tham_so_he_thong;
SELECT n.ma_nhom FROM sinh_vien.nhom_sinh_vien n
WHERE NOT EXISTS (SELECT 1 FROM quy_dinh.quy_dinh_muon q WHERE q.ma_nhom = n.ma_nhom AND q.ma_loai IS NULL);
```

Câu đầu phải ra một dòng `id = 1` với giờ quầy giống nguồn. Câu sau phải rỗng (K-136, ràng buộc vận hành K-143).

Cuối cùng gọi sáu báo cáo (mục 4) bằng tài khoản quản trị, mỗi báo cáo trả `200`. Không so với kết quả chuẩn D30-N trên dữ liệu thật.
