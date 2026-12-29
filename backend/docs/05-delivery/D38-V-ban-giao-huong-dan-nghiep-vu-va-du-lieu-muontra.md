# D38-V — Bàn giao hướng dẫn nghiệp vụ và dữ liệu MuonTra

Người lập: Nguyễn Đại Vương · Ngày: 20/12/2026 · Giờ thực tế: 15:36–16:10 · Trạng thái: chờ review (Khôi)

## 1. Phạm vi

- Đã làm: cập nhật `ban-do-nghiep-vu-muon-tra.md` (sơ đồ module, hợp đồng, quy trình theo G1, G2); tài liệu này (dữ liệu, kết quả mong đợi, lệnh kiểm thử, mốc thời gian, tái hiện cạnh tranh); rà tài liệu backend theo mã cuối.
- Không đổi: mã production, `openapi.yaml`, `schema.sql`, migration, `Program.cs`, `render.yaml`, `frontend/`, module `ViPham` (kể cả `TinhPhi`), seed, fixture.
- Không nhận sở hữu: `ViPham`, `DanhMuc`, `QuyDinh`, `BaoTri`, `BaoCao`, `SinhVien`. Công thức của các module này chỉ được mô tả khi MuonTra phụ thuộc.
- Nhánh: `feature/complete-borrowing-business-and-data-docs` (tách từ `develop` `58d723f44702036fb763336d98dde419acc4dc60`).
- Tài liệu liên quan: `ban-do-nghiep-vu-muon-tra.md` (kết quả chuẩn, G1, G2, hợp đồng), `D30-V` (truy vết), `D35-V` đến `D37-K` (kiểm tra và candidate).

## 2. Bộ dữ liệu và cách tạo dữ liệu ban đầu

### 2.1 Ba tầng dữ liệu

| Tầng | Vị trí | Nội dung | Ai nạp |
|---|---|---|---|
| Seed bắt buộc | `backend/db/seed-required/quy-dinh-bat-buoc.sql` | Dòng `quy_dinh.tham_so_he_thong` (`so_ngay_khoa` 3, `thoi_gian_giu_cho_phut` 30, `an_han_phut` 15, `so_gio_gia_han_toi_da` 2, `nguong_vi_pham` 3, `so_lan_dang_nhap_sai_toi_da` 5, `gio_mo_cua` và `gio_dong_cua` **rỗng**); ba khung phạt Nhẹ 15%, Vừa 40%, Nặng 80%; quy định mượn chung cho `DAI_HOC` (2 thiết bị, 5 giờ), `CAO_HOC` và `DO_AN_TOT_NGHIEP` (3 thiết bị, 10 giờ) | Người dựng CSDL (`psql -f`) |
| Seed demo | `backend/db/seed-demo/C3-du-lieu-thu.sql` (và `C3-du-lieu-thu-ncc.sql`) | 2 phòng, 2 loại (Laptop, Máy chiếu), 10 thiết bị `TEST-*`, khung phạt thử, quy định ngoại lệ máy chiếu 3 giờ cho `DAI_HOC`. Kết quả chuẩn: `C3-oracle-tinh-trang-kho.csv` | Người dựng CSDL (`psql -f`) |
| Fixture kiểm thử tích hợp | `backend/tests/QuanLyMuonTra.IntegrationTests/MuonTra/D*-V-*.sql` (18 tệp) | Dữ liệu riêng cho từng nhóm ca, mã có tiền tố riêng (`D02-`, `D21V-`, …) | **Chính bài test** tự nạp và tự dọn; không nạp tay |

Cả seed bắt buộc và seed demo **chạy lại được nhiều lần** (đã thử: chạy lần hai, số thiết bị vẫn là 10).

### 2.2 Cách tạo dữ liệu ban đầu trên một CSDL trống hoặc tạm

Chỉ dùng cho CSDL tạm hoặc CSDL kiểm thử của riêng bạn. **Không** chạy trên Supabase #2 (DB thật). Cần `psql` (PostgreSQL 16 trở lên).

1. Tạo lược đồ từ `backend/docs/03-database/schema.sql` (CI dùng đúng cách này với PostgreSQL 16). Việc dựng DB sạch bằng bundle migration thuộc hướng dẫn vận hành của Khôi (D38-K), không lặp lại ở đây.
2. Đặt URI CSDL **không lưu vào lịch sử lệnh**:

```powershell
$env:PGCLIENTENCODING = "UTF8"
$env:DB_URI = Read-Host "Nhập URI CSDL kiểm thử"
$psql = "C:\Program Files\PostgreSQL\17\bin\psql.exe"
```

(Sửa `$psql` theo phiên bản PostgreSQL đã cài.)

3. Nạp lược đồ, seed bắt buộc, seed demo (từ thư mục gốc repo):

```powershell
& $psql $env:DB_URI -v ON_ERROR_STOP=1 -q -f backend\docs\03-database\schema.sql
& $psql $env:DB_URI -v ON_ERROR_STOP=1 -q -f backend\db\seed-required\quy-dinh-bat-buoc.sql
& $psql $env:DB_URI -v ON_ERROR_STOP=1 -q -f backend\db\seed-demo\C3-du-lieu-thu.sql
```

`schema.sql` đã tạo sẵn ba nhóm sinh viên `DAI_HOC`, `CAO_HOC`, `DO_AN_TOT_NGHIEP`; seed bắt buộc tạo quy định mượn chung cho cả ba.

4. **Cấu hình giờ quầy** (bắt buộc nếu muốn giao thiết bị): `gio_mo_cua`, `gio_dong_cua` mặc định rỗng nên giao thiết bị trả 409 `CHUA_CAU_HINH_GIO_QUAY`. Dùng `GET` rồi `PUT /api/v1/quan-tri/cau-hinh/tham-so` (chính sách `QuanTri`, **thay thế toàn bộ** bộ tham số): đặt `gioMoCua` 07:00 và `gioDongCua` 17:00 (G7); hai trường phải cùng rỗng hoặc cùng có giá trị và `gioMoCua < gioDongCua`.
5. Xóa biến sau khi dùng:

```powershell
Remove-Item Env:DB_URI
```

Dọn sạch CSDL tạm: `backend/db/reset-csdl-kiem-thu.sql` **xóa toàn bộ lược đồ ứng dụng** (`DROP SCHEMA … CASCADE`); chỉ dùng trên CSDL tạm, sau đó phải nạp lại `schema.sql`. Tuyệt đối không dùng trên Supabase #1 hoặc #2.

### 2.3 Cách các bài test dùng fixture

- **Chế độ hoàn tác:** `GiaoDichTestRollback` mở giao dịch, nạp tệp `.sql` rồi **ROLLBACK** khi kết thúc. Không để lại dữ liệu. Dùng bởi phần lớn test tích hợp (ví dụ `KhaDungVaKhoaTests`, `GiaoThietBiTests`, `DangKyChoSvTests`, các job `DanhDauQuaHanJobTests`, `NhacHanTraJobTests`).
- **Chế độ commit rồi dọn:** các test cần nhiều kết nối/máy chủ thật (đồng thời, HTTP thật, job thật) nạp dữ liệu bằng kết nối riêng, chạy, rồi xóa bằng `XoaTatCa` (ví dụ `MoiTruongDongThoiD21V`, `MoiTruongHttpD20V`, `D22VDongThoiSupport`, `D18VTestSupport`). Nếu test bị ngắt giữa chừng, lần chạy sau tự dọn trước khi nạp; vẫn nên chạy lại đầy đủ để dọn.
- Chuỗi kết nối test: user-secrets `ConnectionStrings:Test` của dự án `QuanLyMuonTra.IntegrationTests` (hoặc biến môi trường `ConnectionStrings__Test`). Nếu không có chuỗi kết nối, các test tích hợp bị **bỏ qua (Skipped)**: Skipped không phải Passed.
- Mỗi bài test đọc tệp `.sql` từ thư mục `MuonTra` sao chép cạnh tệp thực thi (cấu hình trong `QuanLyMuonTra.IntegrationTests.csproj`).

### 2.4 Danh mục 18 fixture MuonTra

Số bản ghi **fixture thêm vào** (đo bằng cách nạp trong giao dịch rồi hoàn tác trên PostgreSQL 16 dựng từ `schema.sql`; cột: SV, thiết bị, phiếu yêu cầu, đăng ký chờ, phiếu mượn, chi tiết phiếu mượn):

| Tệp | Tiền tố mã | SV | TB | YC | ĐK | PM | CT | Lớp nạp tệp (test hoặc lớp hỗ trợ) |
|---|---|---|---|---|---|---|---|---|
| `D02-V-du-lieu-thu.sql` | `D02-` | 4 | 8 | 1 | 1 | 4 | 7 | `MuonTraTestSupport`, `HoSoSinhVienTestSupport`, `XoaNgungTestSupport`, `CapNhatPhiTreCsdlTests`, `KhungPhatCsdlTests` |
| `D03-V-du-lieu-thu.sql` | `D03-` | 1 | 17 | 5 | 4 | 0 | 0 | `KhaDungVaKhoaTests` |
| `D05-V-du-lieu-thu.sql` | `D05-` | 1 | 13 | 3 | 1 | 3 | 3 | `TraCuuThietBiTests` |
| `D06-V-du-lieu-thu.sql` | `D06-` | 7 | 9 | 1 | 0 | 1 | 1 | `YeuCauMuonSvTests` |
| `D07-V-du-lieu-thu.sql` | `D07-` | 6 | 7 | 10 | 0 | 1 | 2 | `DuyetTuChoiYeuCauTests`, `TichHopThatDuyetGiaoTests`, `HoanTacThatTests`, `GiuChoGiamKhaDungThatTests` |
| `D08-V-du-lieu-thu.sql` | `D08-` | 0 | 6 | 0 | 0 | 0 | 0 | `KiemTraNguonGiaoTests`, `ViTriSanSangTests` |
| `D08-V-nguon-du-lieu-thu.sql` (nạp **sau** D08) | `D08-` | 4 | +5 | 7 | 3 | 0 | 0 | `KiemTraNguonGiaoTests`, `ViTriSanSangTests` |
| `D09-V-du-lieu-thu.sql` | `D09-` | 6 | 14 | 7 | 2 | 0 | 0 | `GiaoThietBiTests`, `TichHopThatDuyetGiaoTests`, `HoanTacThatTests`, `D23VAnhChungTuLuongThatTests` |
| `D11-V-du-lieu-thu.sql` | `D11-` | 3 | 8 | 0 | 0 | 6 | 8 | `DocPhieuMuonTestSupport` |
| `D12-V-du-lieu-thu.sql` | `D12-` | 11 | 6 | 0 | 10 | 0 | 0 | `DangKyChoSvTests` |
| `D13-V-du-lieu-thu.sql` | `D13-` | 9 | 7 | 0 | 10 | 0 | 0 | `D13VTestSupport` |
| `D14-V-du-lieu-thu.sql` | `D14-` | 2 | 8 | 0 | 0 | 3 | 7 | `BanGiaoTestSupport` |
| `D17-V-du-lieu-thu.sql` | `D17V-` | 2 | 13 | 6 | 0 | 13 | 13 | `JobMuonTraTestSupport` |
| `D18-V-du-lieu-thu.sql` | `D18V-` | 17 | 13 | 8 | 18 | 0 | 0 | `D18VTestSupport` |
| `D20-V-du-lieu-thu.sql` | `D20V-` | 3 | 4 | 0 | 0 | 0 | 0 | `MoiTruongHttpD20V` |
| `D21-V-du-lieu-thu.sql` | `D21V-` | 8 | 7 | 3 | 0 | 0 | 0 | `D21VDongThoiSupport` |
| `D22-V-du-lieu-thu.sql` | `D22V-` | 16 | 16 | 9 | 3 | 0 | 0 | `D22VDongThoiSupport` |
| `D32-V-du-lieu-thu.sql` | `D32V-` | 10 | 4 | 1 | 9 | 0 | 0 | `D32VHaiPhongHaiLoaiTests` |

Mã chứng từ trong fixture theo dạng `XX-yymmdd-nnnnnn` (`YC`, `DK`, `PM`, `BB`) với số thứ tự trong dải `9xxxxx` để không trùng dải sinh tự động.

Kiểm lại số liệu bảng trên bằng chính lệnh sau (chỉ đọc; nạp rồi hoàn tác; đổi `$tep` để thử tệp khác). Cần `$psql` và `$env:DB_URI` như mục 2.2:

```powershell
$bang = "sinh_vien.sinh_vien","danh_muc.thiet_bi","muon_tra.phieu_yeu_cau_muon","muon_tra.dang_ky_cho","muon_tra.phieu_muon","muon_tra.chi_tiet_phieu_muon"
$dem = "SELECT " + ((0..5 | ForEach-Object { "(SELECT count(*) FROM $($bang[$_])) AS c$_" }) -join ", ")
$hieu = "SELECT " + ((0..5 | ForEach-Object { "sau.c$_ - truoc.c$_" }) -join ", ") + " FROM sau, truoc;"
$tep = "backend\tests\QuanLyMuonTra.IntegrationTests\MuonTra\D21-V-du-lieu-thu.sql"
$noiDung = Get-Content -Raw -Encoding UTF8 $tep
$sql = "BEGIN;`nCREATE TEMP TABLE truoc AS $dem;`n" + $noiDung + "`nCREATE TEMP TABLE sau AS $dem;`n$hieu`nROLLBACK;`n"
$tam = Join-Path $env:TEMP "d38v-fixture.sql"
[System.IO.File]::WriteAllText($tam, $sql, (New-Object System.Text.UTF8Encoding $false))
& $psql $env:DB_URI -v ON_ERROR_STOP=1 -A -t -F "," -q -f $tam
Remove-Item $tam
```

Mong đợi với `D21-V-du-lieu-thu.sql`: `8,7,3,0,0,0`. Với `D08-V-nguon-du-lieu-thu.sql` phải nạp `D08-V-du-lieu-thu.sql` trước (ghép nội dung hai tệp vào `$noiDung`).

## 3. Kết quả mong đợi

### 3.1 Kết quả chuẩn theo ca

Toàn bộ kết quả chuẩn nằm ở `ban-do-nghiep-vu-muon-tra.md` mục 2 (trạng thái `TT-*`, thời gian `TG-*`, giữ chỗ và khả dụng `GC-*`, tiền `TI-*`) và mục 3 (G1, G2). Ánh xạ **mức lớp kiểm thử** (chưa đối chiếu từng ca; ca nào không tìm được test riêng thì ghi rõ khi rà):

| Nhóm ca | Kiểm bằng |
|---|---|
| `TT-*` miền trạng thái | Unit: `PhieuYeuCauMuonTests`, `DangKyChoTests`, `PhieuMuonTests`, `GhiKetQuaKiemTraMienTests`, `TuChoiValidatorTests`; tích hợp: `DuyetTuChoiYeuCauTests`, `GhiKetQuaKiemTraTests`, `D36VGiuChoQuaHanRoiChuyenLuotTests` |
| `TT-11` cạnh tranh giao | `D21VTuongTranhGiuChoVaGiaoTests` |
| `TG-*` thời gian | Unit: `TinhPhiBienThoiGianD24VTests`, `TinhPhiMocBaoMatTests`, `BoTinhHanTraTests`, `QuyTacNhanTraTests`, `VnTimeTests`; tích hợp: `D24VDungSchedulerTests` |
| `GC-*` giữ chỗ, FIFO | `KhaDungVaKhoaTests`, `FifoServiceTests`, `HetHanGiuChoJobTests`, `RoiDangKyChoThatTests`, `DanhSachChoQuayThatTests`, `D21V*`, `D22V*` |
| `TI-*` tiền | Unit: `TinhPhiTests`; tích hợp: `D23VLichSuPhiTests`, `TraTungPhanBonKetQuaTests` |
| G1, G2 | `KiemTraGiaoThietBiTests`, `GiaoThietBiTests`, `D20VQuanSatG2HttpTests`, `KiemTraNguonGiaoTests` |

### 3.2 Kết quả mong đợi của seed demo

Khả dụng sau khi nạp seed bắt buộc và seed demo (khớp `C3-oracle-tinh-trang-kho.csv`; đã kiểm trên PostgreSQL 16):

| Phòng | Loại | Sẵn sàng |
|---|---|---|
| Phòng Thiết bị A | Laptop | 2 |
| Phòng Thiết bị A | Máy chiếu | 1 |
| Phòng Thiết bị B | Laptop | 1 |
| Phòng Thiết bị B | Máy chiếu | 1 |

Truy vấn tính lại:

```sql
SELECT p.ten_phong, l.ten_loai,
       count(*) FILTER (WHERE t.tinh_trang = 'SAN_SANG' AND NOT t.ngung_su_dung) AS kha_dung
FROM danh_muc.thiet_bi t
JOIN danh_muc.phong_thiet_bi p USING (ma_phong)
JOIN danh_muc.loai_thiet_bi l USING (ma_loai)
GROUP BY 1, 2
ORDER BY 1, 2;
```

### 3.3 Truy vấn bất biến (chỉ đọc) và kết quả mong đợi

Chạy trên CSDL kiểm thử sau một đợt chạy test hoặc sau khi nạp seed (đã kiểm cú pháp và kết quả trên PostgreSQL 16 với seed bắt buộc và seed demo):

```sql
SELECT * FROM (
  SELECT g.ma_phong, g.ma_loai,
         g.san_sang
         - COALESCE((SELECT sum(c.so_luong)
                     FROM muon_tra.phieu_yeu_cau_muon y
                     JOIN muon_tra.chi_tiet_yeu_cau_muon c ON c.ma_yeu_cau = y.ma_yeu_cau
                     WHERE y.ma_phong = g.ma_phong AND c.ma_loai = g.ma_loai
                       AND y.trang_thai = 'DA_DUYET' AND y.han_giu_cho > now()), 0)
         - (SELECT count(*)
            FROM muon_tra.dang_ky_cho d
            WHERE d.ma_phong = g.ma_phong AND d.ma_loai = g.ma_loai
              AND d.trang_thai = 'DA_THONG_BAO' AND d.han_giu_cho > now()) AS kha_dung_tho
  FROM (SELECT ma_phong, ma_loai,
               count(*) FILTER (WHERE tinh_trang = 'SAN_SANG' AND ngung_su_dung = false) AS san_sang
        FROM danh_muc.thiet_bi
        GROUP BY ma_phong, ma_loai) g
) x
WHERE x.kha_dung_tho < 0;

SELECT c.ma_thiet_bi, count(*) AS so_chi_tiet_hieu_luc
FROM muon_tra.chi_tiet_phieu_muon c
WHERE c.ket_qua_kiem_tra IS NULL
GROUP BY c.ma_thiet_bi
HAVING count(*) > 1;

SELECT p.ma_sv, q.so_thiet_bi_toi_da, count(*) AS dang_cam
FROM muon_tra.phieu_muon p
JOIN muon_tra.chi_tiet_phieu_muon c ON c.ma_phieu = p.ma_phieu
JOIN sinh_vien.sinh_vien s ON s.ma_sv = p.ma_sv
JOIN quy_dinh.quy_dinh_muon q ON q.ma_nhom = s.ma_nhom AND q.ma_loai IS NULL
WHERE p.trang_thai <> 'DA_TRA' AND c.ket_qua_kiem_tra IS NULL
GROUP BY p.ma_sv, q.so_thiet_bi_toi_da
HAVING count(*) > q.so_thiet_bi_toi_da;

SELECT t.ma_thiet_bi, t.tinh_trang,
       count(c.ma_chi_tiet) FILTER (WHERE c.ket_qua_kiem_tra IS NULL) AS chi_tiet_chua_tra
FROM danh_muc.thiet_bi t
LEFT JOIN muon_tra.chi_tiet_phieu_muon c ON c.ma_thiet_bi = t.ma_thiet_bi
GROUP BY t.ma_thiet_bi, t.tinh_trang
HAVING (t.tinh_trang = 'DANG_DUOC_MUON')
    <> (count(c.ma_chi_tiet) FILTER (WHERE c.ket_qua_kiem_tra IS NULL) > 0);
```

| Truy vấn | Ý nghĩa | Mong đợi |
|---|---|---|
| 1 | Khả dụng thô âm theo (phòng, loại) | **0 dòng** (không bán quá số lượng) |
| 2 | Thiết bị có nhiều hơn một chi tiết phiếu đang hiệu lực | **0 dòng** |
| 3 | SV vượt giới hạn thiết bị của nhóm (quy định chung) | **0 dòng** |
| 4 | Lệch giữa tình trạng thiết bị và chi tiết chưa trả | Trên CSDL có seed demo: **đúng 2 dòng** `TEST-LAP-003`, `TEST-MC-102` (tình trạng `DANG_DUOC_MUON`, 0 chi tiết chưa trả); mọi dòng khác là lỗi dữ liệu |

Giới hạn: truy vấn 1 chỉ xét cặp (phòng, loại) đã có thiết bị. Truy vấn 4 phản ánh dữ liệu seed hiện tại; trên CSDL có seed khác thì dòng seed có thể khác.

## 4. Lệnh kiểm thử

Chạy từ thư mục `backend` trên PowerShell. Điều kiện chung trước khi chạy test tích hợp:

- `Scheduler__Bat` **không được đặt** (kiểm ở cả ba phạm vi Process, User, Machine).
- `ConnectionStrings:Test` trỏ **Supabase #1** khi chạy trên CSDL test dùng chung (không bao giờ là Supabase #2). **Riêng lượt dựng sạch từ checkout mới (như D39-V)** sau khi tạo CSDL riêng ở mục 2.2, đặt biến môi trường `$env:ConnectionStrings__Test` trỏ tới **CSDL riêng đó** (xóa biến sau khi chạy xong).
- Chỉ một phiên `dotnet test` chạy một lúc; báo nhóm trước khi chạy nếu dùng CSDL test chung (Supabase #1).
- Test tích hợp có `Skipped` khác 0 nghĩa là **chưa kiểm chứng** phần bị bỏ qua.

Chuẩn bị từ checkout sạch (tạo thư mục kết quả đã nằm trong `.gitignore`, khôi phục gói NuGet để tránh lỗi `NETSDK1004`, và trỏ `ConnectionStrings__Test` nếu chạy trên CSDL riêng):

```powershell
New-Item -ItemType Directory -Force TestResults\D38V | Out-Null
# Chỉ đặt dòng dưới nếu chạy trên CSDL riêng mới dựng ở mục 2.2 (ví dụ lượt D39-V):
# $env:ConnectionStrings__Test = Read-Host "Nhập chuỗi kết nối ADO.NET tới CSDL kiểm thử riêng"
dotnet restore QuanLyMuonTra.sln
dotnet build QuanLyMuonTra.sln -c Release --no-restore
```

| # | Mục đích | Lệnh | Mức kiểm chứng |
|---|---|---|---|
| T1 | Định dạng, build | `dotnet restore QuanLyMuonTra.sln`, `dotnet format QuanLyMuonTra.sln --verify-no-changes --no-restore`, rồi `dotnet build QuanLyMuonTra.sln -c Release --no-restore` | Build thực tế |
| T2 | Unit toàn bộ | `dotnet test tests\QuanLyMuonTra.UnitTests -c Release --no-build` | Unit |
| T3 | Kiến trúc module | `dotnet test tests\QuanLyMuonTra.ArchitectureTests -c Release --no-build` | Kiến trúc |
| T4 | Unit thời gian và phí | `dotnet test tests\QuanLyMuonTra.UnitTests -c Release --no-build --filter "FullyQualifiedName~TinhPhi\|FullyQualifiedName~BoTinhHanTraTests\|FullyQualifiedName~QuyTacNhanTraTests\|FullyQualifiedName~VnTimeTests"` | Unit |
| T5 | Hợp đồng và manifest | `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~ManifestOperationTests\|FullyQualifiedName~MuonTraDoiChieuOpenApiTests\|FullyQualifiedName~MuonTraHopDongDtoTests\|FullyQualifiedName~D27VHopDongJsonHttpTests"` | Tích hợp (CSDL thật cho một phần) |
| T6 | Job và đồng hồ | `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~DanhDauQuaHanJobTests\|FullyQualifiedName~NhacHanTraJobTests\|FullyQualifiedName~HetHieuLucPhieuChoDuyetJobTests\|FullyQualifiedName~HetHanGiuChoJobTests\|FullyQualifiedName~D24VDungSchedulerTests\|FullyQualifiedName~KhoaQuyenMuonJobTests"` | Tích hợp |
| T7 | BR-36 (rời quá hạn) | `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~D36VGiuChoQuaHanRoiChuyenLuotTests"` | Tích hợp thật |
| T8 | **NFR-06 cạnh tranh** | `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~D21V\|FullyQualifiedName~D22V\|FullyQualifiedName~HetHanGiuChoDongThoiTests\|FullyQualifiedName~HetHanGiuChoDoiChieuViPhamTests" --logger "console;verbosity=detailed"` | Tích hợp thật, đồng thời |
| T9 | Toàn bộ MuonTra (dài) | `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~QuanLyMuonTra.IntegrationTests.MuonTra"` | Tích hợp thật |

Ghi kết quả vào tệp để lưu bằng chứng (ví dụ T8):

```powershell
dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~D21V|FullyQualifiedName~D22V|FullyQualifiedName~HetHanGiuChoDongThoiTests|FullyQualifiedName~HetHanGiuChoDoiChieuViPhamTests" --logger "console;verbosity=detailed" --logger "trx;LogFileName=nfr06.trx" --results-directory TestResults\D38V 2>&1 | Tee-Object -FilePath TestResults\D38V\nfr06.txt
```

Trong bảng trên, ký tự `\|` là dấu `|` của bộ lọc (viết trong ô bảng Markdown); khi gõ lệnh PowerShell dùng dấu `|` thường bên trong cặp ngoặc kép, như ví dụ T8 ở trên.

Cách đọc kết quả: dòng cuối có dạng `Passed!  - Failed: 0, Passed: N, Skipped: 0, Total: N`. Đạt chỉ khi `Failed: 0` và, với test tích hợp, `Skipped: 0`.

Mốc tham chiếu từ D35-V đến D37-K (không phải bằng chứng của ngày hiện tại): NFR-06 gồm **20 ca**, kết quả `20/20`, thời gian khoảng 7 phút trên Supabase #1; Architecture `7/7`; Unit `642/642`; CI `develop` Integration `1118/1127` (9 skipped, 0 failed).

## 5. Mốc thời gian đặc biệt

Quy ước: thời gian ghi theo giờ Việt Nam (UTC+7); lưu và so sánh bằng UTC; "ngày" tính theo **ngày lịch giờ Việt Nam**. Giá trị mặc định lấy từ `quy_dinh.tham_so_he_thong`.

| Mốc | Quy tắc theo mã | Ca biên đã có test |
|---|---|---|
| Ân hạn trả | `an_han_phut` = 15. Trả `<= hạn + 15 phút` thì 0 ngày trễ; sau đó `max(1, số ngày lịch trễ)` | Hạn 10:00: trả 10:15:00 → 0; 10:15:01 và 10:16 → 1 (`TinhPhiBienThoiGianD24VTests`, `TinhPhiTests`) |
| Qua nửa đêm | Ngày trễ tính theo ngày lịch Việt Nam, không phải ngày UTC | Hạn 23:50: trả 00:05:00 → 0; 00:05:01 → 1. Hạn `16:00Z`, trả `17:30Z` cùng ngày UTC nhưng 1 ngày trễ theo giờ Việt Nam |
| Khóa quyền mượn | Quá hạn `soNgayTre > so_ngay_khoa` (mặc định 3) | Hạn 10/11 23:50: trả 13/11 23:59:59 → 3 ngày, chưa khóa; 14/11 00:00:00 → 4 ngày, khóa (BR-66) |
| Mốc mất (BR-61) | Chênh ngày lịch **> 30** kể từ hạn trả | Hạn 01/10: 31/10 23:59:59 → chưa; 01/11 00:00:00 → thuộc diện mất (`TinhPhiMocBaoMatTests`) |
| Giữ chỗ | `han_giu_cho = thời điểm duyệt/cấp lượt + 30 phút`; còn hiệu lực khi `han_giu_cho > now` | Tại `han_giu_cho = now`: hết hiệu lực; giao trả 409 `GIU_CHO_HET_HAN`; J4 xử lý `<= now` |
| Hạn trả khi giao | `min(giờ giao + thời gian mượn áp dụng, giờ đóng cửa cùng ngày)` | Giờ đóng cửa 21:00: giao 18:00 mượn 5 giờ → 21:00; giao 15:00 → 20:00; giao từ 21:00 → 422 `GIAO_SAU_GIO_DONG_CUA`; chưa cấu hình giờ → 409 `CHUA_CAU_HINH_GIO_QUAY` (`BoTinhHanTraTests`) |
| Nhắc hạn (J1) | Phiếu `DANG_MUON` có hạn trong `(now, now + 1 giờ]`; không nhắc trùng | `NhacHanTraJobTests` |
| Quá hạn (J2) | `DANG_MUON` và `ngay_gio_hen_tra < now − an_han_phut` (bất đẳng thức chặt) | `DanhDauQuaHanJobTests` |
| Hết hiệu lực chờ duyệt (J5) | Phiếu `CHO_DUYET` gửi trước 00:00 giờ Việt Nam hôm nay thành `HET_HAN`, không ghi vi phạm | `HetHieuLucPhieuChoDuyetJobTests`, ca `TG-14` |
| Hết hạn giữ chỗ (J4) | Mỗi phút quét `han_giu_cho <= now`; phát `GiuChoHetHanEvent` | `HetHanGiuChoJobTests`, `HetHanGiuChoDongThoiTests` |
| Mốc cố định của test cạnh tranh | Đồng hồ giả `BayGio` = `2026-11-30T03:00:00Z` (10:00 giờ Việt Nam). Đăng ký `DK-261130-922003` trong `D22-V-du-lieu-thu.sql` có `han_giu_cho = 2026-11-30 03:10:00+00` | `D22VDongThoiSupport`, `D36VGiuChoQuaHanRoiChuyenLuotTests` |

Công thức phí (thuộc `ViPham/Domain/TinhPhi.cs`, mô tả để đối chiếu):

- Phí trễ = `số ngày trễ × phí trễ mỗi ngày` (đọc từ `phi_tre_moi_ngay` của chi tiết phiếu tại thời điểm giao), **chặn trên bởi giá trị hiện hành** của thiết bị (BR-43).
- Bồi thường hư hỏng = `giá trị × tỷ lệ phần trăm của khung phạt`, làm tròn tiền (ví dụ 100 × 12,5% → 13 sau làm tròn trong test `TinhPhiTests`).
- Mất: bồi thường 100% giá trị (BR-60; mã dùng `LayGiaTriMatAsync` ở `ViPham`).
- Ví dụ tổng: phí laptop + phí máy chiếu = 240.000 đồng trong `TinhPhiTests`.

## 6. Cách tái hiện cạnh tranh (NFR-06)

### 6.1 Cơ chế bảo vệ

- Mọi thao tác ghi làm thay đổi khả dụng của một (phòng, loại) lấy **khóa tư vấn** `pg_advisory_xact_lock` theo cặp (phòng, loại), qua `IAdvisoryLockService`. Danh sách khóa được loại trùng và sắp theo `MaPhong` rồi `MaLoai` (so sánh `Guid` của .NET) để mọi bên cùng thứ tự, tránh deadlock.
- Khả dụng tính **tại thời điểm giữ khóa**, không dùng giá trị đọc trước đó.
- Ràng buộc cuối cùng ở CSDL: `ux_ctpm_thiet_bi_dang_muon` (một thiết bị chỉ có một chi tiết chưa trả) và cập nhật có điều kiện sang `DANG_DUOC_MUON`.

### 6.2 Cơ chế test

Test đồng thời (`MoiTruongDongThoiD21V`, `D22VDongThoiSupport`) dựng **nhiều máy chủ ứng dụng thật** (`WebApplicationFactory<Program>`) cùng trỏ vào CSDL test. Mỗi lượt chạy trong một tác vụ riêng, mở sẵn kết nối rồi chờ ở `Barrier` (tối đa 30 giây) để **cùng xuất phát**. Đồng hồ ứng dụng cố định ở `BayGio` (mục 5). Mỗi ca lặp nhiều vòng (`D21V`: `SoVong = 10`). Sau mỗi vòng:

1. Kiểm kết quả "một thắng, một thua" với mã lỗi của lượt thua.
2. Kiểm trạng thái dữ liệu (thiết bị, số chi tiết hiệu lực, số phiếu).
3. Kiểm 4 bất biến (`KiemBatBienAsync`): khả dụng thô không âm; không SV vượt giới hạn; không thiết bị có nhiều chi tiết hiệu lực; không lệch trạng thái thiết bị và chi tiết (tương ứng 4 truy vấn ở mục 3.3).
4. Dọn dữ liệu (`XoaTatCa`).

Log mỗi vòng có dạng `[tên ca] vong n/10: <kết quả từng lượt> | chongLan=<True/False>`. `chongLan` cho biết khoảng thời gian chạy của hai lượt có **thật sự chồng lên nhau** hay không; mỗi ca phải có ít nhất một vòng chồng lấn thì mới chứng minh được tương tranh. Vì vậy dùng `--logger "console;verbosity=detailed"` khi chạy T8.

### 6.3 Ma trận ca

| Ca | Lớp test |
|---|---|
| Hai NV giao cùng một thiết bị | `D21VTuongTranhGiuChoVaGiaoTests` (lượt thua: 422 `THIET_BI_KHONG_SAN_SANG`, xem QĐ-35V-3) |
| Hai NV duyệt hai phiếu tranh suất cuối | `D21VTuongTranhGiuChoVaGiaoTests` |
| Hai NV giao trực tiếp hai thiết bị khác nhau, cùng SV | `D21VTuongTranhGiuChoVaGiaoTests` (giới hạn tổng) |
| Bốn cặp bắt buộc: duyệt với giao trực tiếp, duyệt với bảo trì, cấp lượt với giao trực tiếp, duyệt với xóa/ngưng cùng thiết bị | `D22VBonCapBatBuocTests` |
| Ca bổ sung: ngưng, thanh lý | `D22VCaBoSungTests` |
| Đổi phòng/loại thiết bị | `D22VDoiPhongLoaiTests` |
| J4 đồng thời nhiều bên | `HetHanGiuChoDongThoiTests`, `HetHanGiuChoDoiChieuViPhamTests` |
| Hai phòng, hai loại | `D32VHaiPhongHaiLoaiTests` |

### 6.4 Cách tái hiện

1. Thực hiện các điều kiện chung ở mục 4.
2. Chạy lệnh T8; đọc dòng `chongLan=`.
3. Nếu ca báo lỗi: đọc dòng log của vòng lỗi, kiểm các bất biến bằng 4 truy vấn ở mục 3.3 **trước khi** chạy lại (test tự dọn nên có thể phải chạy lại để thấy dữ liệu).
4. Sau khi chạy: chạy 4 truy vấn mục 3.3 trên CSDL test để xác nhận không còn dữ liệu rác (truy vấn 4 chỉ được phép còn 2 dòng seed).

## 7. Candidate và môi trường

| Hạng mục | Giá trị thực tế |
|---|---|
| Candidate | `develop` `58d723f44702036fb763336d98dde419acc4dc60` (chứa PR #220 `64f397761ab1d07098acd809b4c83eea5e6ffd7b`) |
| SHA-256 `schema.sql` (CRLF) | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` (khớp D37-K) |
| SHA-256 `openapi.yaml` (CRLF) | `0F858DC34DD02BE18AF64EABC0EC68B0BD736D462AB46551AF42E8A75A6AA8D6` (khớp D37-K) |
| .NET SDK | `9.0.321` |
| CSDL kiểm thử | Supabase #1 (đã kiểm `ConnectionStrings:Test` không trỏ Supabase #2) |
| `Scheduler__Bat` | Không đặt (Process, User, Machine) |

## 8. Kết quả chạy lại trên candidate

| Lệnh | Kết quả | Trạng thái |
|---|---|---|
| T1 format, build | `dotnet format` 0 thay đổi; `dotnet build -c Release` 0 cảnh báo, 0 lỗi | Đã kiểm chứng |
| T2 unit toàn bộ | `642/0/0/642` (Passed/Failed/Skipped/Total, 4 s) | Đã kiểm chứng |
| T3 kiến trúc | `7/0/0/7` (4 s) | Đã kiểm chứng |
| T4 unit thời gian và phí | `86/0/0/86` (35 ms) | Đã kiểm chứng |
| T5 hợp đồng, manifest | `12/0/0/12` (1 m 17 s) | Đã kiểm chứng |
| T6 job, đồng hồ | `41/0/0/41` (3 m 44 s) | Đã kiểm chứng |
| T7 BR-36 | `5/0/0/5` (47 s) | Đã kiểm chứng |
| T8 NFR-06 | `20/0/0/20` (21 m 18 s; 150/150 vòng `chongLan=True`, 0 `chongLan=False`) | Đã kiểm chứng |
| T9 toàn bộ MuonTra | Chưa chạy trong D38-V (chuyển D39-V) | CHƯA KIỂM CHỨNG |
| 4 truy vấn bất biến mục 3.3 | Q1: 0 dòng; Q2: 0 dòng; Q3: 0 dòng; Q4: 3 dòng (`TEST-MC-001`, `TEST-LAP-002`, `TEST-LAP-003`) | Đã kiểm chứng |
| Số liệu fixture mục 2.4 (D02, D21, D22) | D02: `4,8,1,1,4,7`; D21: `8,7,3,0,0,0`; D22: `16,16,9,3,0,0` | Đã kiểm chứng |

## 9. Rà tài liệu backend theo mã cuối

| # | Phát hiện | Nguồn | Xử lý trong D38-V |
|---|---|---|---|
| 1 | `ban-do-nghiep-vu-muon-tra.md` lỗi thời (G1/G2 OPEN, "chưa có bản hiện thực", TT-11 sai mã, thiếu BR-36) | Tệp này | **Đã sửa ở Commit 1** (tài liệu của bạn) |
| 2 | KT 9.2 và CV bảng J4 ghi `han_giu_cho < now`; mã dùng `<=` | `backend-architecture.md`, `Backend-Conventions.md`; mã | **Không sửa**: QĐ-35V-2 OPEN; chờ nhóm |
| 3 | KT, CV 6.7, API-Notes, OpenAPI ghi 409 `THIET_BI_DA_DUOC_GIAO` cho lượt thua; mã/test ghi 422 `THIET_BI_KHONG_SAN_SANG` | Nhiều nguồn | **Không sửa**: QĐ-35V-3 OPEN; chờ nhóm |
| 4 | `C0-decision-register.md` chưa có QĐ-35V-1/2/3 | Sổ C0 | **Không sửa** (tệp của Khôi); nhờ Khôi cập nhật |
| 5 | 15 tệp bàn giao V có quyết định "đang áp dụng, chờ nhóm xác nhận" | D06–D15, D17, D18, D20, D21, D35 | **Chỉ tổng hợp** (mục 10); không tự duyệt |
| 6 | D30-V ghi 17 fixture; hiện 18 (thêm D32-V) | D30-V | **Không sửa** (bản ghi lịch sử); mục 2.4 đã ghi 18 |
| 7 | D37-V ghi `GiaTriHienHanh` ở `DeXuatBienBanHandler` "còn mở"; D37-K ghi BR-60 (PR #220) đã sửa phần mất | D37-V, D37-K | **Không sửa**: thuộc ViPham; ghi nhận chênh thời điểm |
| 8 | `QuanLyMuonTra.IntegrationTests.csproj` có hai mục `Update` cho `MuonTra\D12-V-du-lieu-thu.sql` | csproj | **Không sửa** (ngoài phạm vi, vô hại); báo Khôi nếu muốn dọn |

## 10. Quyết định đang áp dụng và điểm OPEN

- Đang áp dụng, **chờ nhóm xác nhận**: các mục nêu ở D04-V (O2), D06-V (O5), D13-V (O6), D15-V (Q của ghi nhận trả, port MAT), D18-V (O4), cùng các bàn giao D07–D12, D14, D17, D20, D21, D35 có cụm "chờ nhóm xác nhận" (15 tệp, 44 lần xuất hiện theo lệnh dò). Không có mục nào được D38-V tự duyệt.
- **OPEN:** QĐ-35V-2 (`<` hay `<=` tại `han_giu_cho = now`); QĐ-35V-3 (mã lỗi lượt thua giao cùng thiết bị).
- Cần Khôi cập nhật: `C0-decision-register.md` (thêm QĐ-35V-1/2/3).

## 11. Chưa kiểm chứng hoặc BLOCKED

- T9 (toàn bộ `QuanLyMuonTra.IntegrationTests.MuonTra`) chưa chạy trong D38-V; chuyển cho D39-V dựng sạch và chạy toàn bộ.
- Truy vấn 4 ở mục 3.3 trên Supabase #1 trả về 3 dòng (`TEST-MC-001`, `TEST-LAP-002`, `TEST-LAP-003` đang ở `DANG_DUOC_MUON` với 0 chi tiết chưa trả) do trạng thái dữ liệu hiện có trên CSDL kiểm thử dùng chung.

## 12. Chốt ngày 38

- Kết luận: COMPLETED — Đã hoàn thành cập nhật bản đồ nghiệp vụ theo G1/G2, bổ sung hướng dẫn dữ liệu và kiểm thử, rà tài liệu backend theo mã cuối, và chạy kiểm chứng T1–T8 trên candidate `58d723f4`.
- Đầu ra: `ban-do-nghiep-vu-muon-tra.md` (cập nhật) và tài liệu này.
- Việc chuyển D39-V: dựng lại CSDL và build sạch theo đúng các mục 2.2 và 4; ghi lại chỗ nào tài liệu chưa đủ để người ngoài làm theo.
