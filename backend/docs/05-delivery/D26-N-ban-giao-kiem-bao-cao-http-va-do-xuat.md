# D26-N: Bàn giao kiểm báo cáo qua HTTP và số đo xuất báo cáo

Ngày: 08/12/2026 · Người làm: Trần Lê Đức Lợi · Nhánh: feature/verify-report-export · PR: <cập nhật sau khi tạo PR> · SHA: <cập nhật sau khi push>

## 1. Điều kiện đo
- Nơi đo: ConnectionStrings:Benchmark (tài liệu D25-N ghi Test; mã bộ đo yêu cầu Benchmark)
- Dữ liệu: backend/tests/QuanLyMuonTra.IntegrationTests/BaoCao/D25-N-du-lieu-do.sql (giao dịch rollback)
- 1 lần khởi động + 7 lần đo, lấy trung vị; độ trễ SELECT 1: 99,3 ms
- Giới hạn bộ nhớ: byte cấp phát mỗi lần xuất + đỉnh working set của cả tiến trình, không phải đỉnh riêng một lần xuất

## 2. H1: DsThietBi (trước/sau)
| Mục | Lệnh SQL trước (D25-N) | Lệnh SQL sau | Trung vị trước (ms, D25-N) | Trung vị sau (ms) | Hash trước (D25-N) | Hash sau |
|---|---|---|---|---|---|---|
| Trang 20 dòng | 23 | 4 | 2636.8 | 408.3 (max 432.3) | `F7FF513131E9` | `F7FF513131E9` |
| Trang 100 dòng | 103 | 4 | 12729.5 | 408.5 (max 453.9) | `C994AEE6664A` | `C994AEE6664A` |

## 3. Đo 18 đầu ra
Dữ liệu đo: `D25-N-du-lieu-do.sql`

| Mục | Trung vị (ms) | Cao nhất (ms) | Byte cấp phát (trung vị) | Kích thước tệp (byte) | Số dòng dữ liệu | Hash dòng dữ liệu |
|---|---|---|---|---|---|---|
| `tinh-trang-kho.json` | 112.2 | 127.3 | 169624 | 15603 | 62 | `5E1688BFC5F9` |
| `tinh-trang-kho.xlsx` | 113.0 | 136.0 | 1199944 | 9014 | 62 | `5E1688BFC5F9` |
| `tinh-trang-kho.csv` | 99.3 | 115.7 | 178872 | 7331 | 62 | `5E1688BFC5F9` |
| `qua-han.json` | 103.6 | 205.4 | 265464 | 27360 | 100 | `AEE4FB63158F` |
| `qua-han.xlsx` | 113.3 | 141.1 | 1771968 | 12353 | 100 | `AEE4FB63158F` |
| `qua-han.csv` | 101.9 | 123.9 | 306696 | 14606 | 100 | `AEE4FB63158F` |
| `hu-hong-mat.json` | 348.0 | 414.4 | 11773040 | 1314759 | 3557 | `5153D34C43E8` |
| `hu-hong-mat.xlsx` | 535.0 | 848.0 | 52645304 | 239092 | 3557 | `5153D34C43E8` |
| `hu-hong-mat.csv` | 437.6 | 709.9 | 10675928 | 690795 | 3557 | `5153D34C43E8` |
| `tan-suat-muon.json` | 385.1 | 489.7 | 52656 | 2456 | 21 | `43B2AE196352` |
| `tan-suat-muon.xlsx` | 388.7 | 415.2 | 545512 | 6961 | 21 | `43B2AE196352` |
| `tan-suat-muon.csv` | 393.7 | 404.5 | 59680 | 1358 | 21 | `43B2AE196352` |
| `vi-pham-sinh-vien.json` | 137.0 | 259.3 | 460624 | 47311 | 342 | `0A481E8EDBFB` |
| `vi-pham-sinh-vien.xlsx` | 137.8 | 175.0 | 3637640 | 19220 | 342 | `0A481E8EDBFB` |
| `vi-pham-sinh-vien.csv` | 123.6 | 167.0 | 481336 | 16528 | 342 | `0A481E8EDBFB` |
| `bao-tri-thanh-ly.json` | 150.9 | 236.1 | 6528616 | 769557 | 2282 | `209919C55A52` |
| `bao-tri-thanh-ly.xlsx` | 200.2 | 249.1 | 25241664 | 90594 | 2282 | `209919C55A52` |
| `bao-tri-thanh-ly.csv` | 130.3 | 189.6 | 5942592 | 363220 | 2282 | `209919C55A52` |

Đỉnh bộ nhớ làm việc của tiến trình kiểm thử (MB): `210.6`

## 4. Kết luận
- Bottleneck có repro: H1 (`DsThietBiHandler`) đã sửa theo lô, số lệnh SQL giảm từ 23 → 4 (trang 20) và 103 → 4 (trang 100), trung vị giảm từ 12.729,5 ms xuống 408,5 ms (hash giữ nguyên); không có bottleneck có repro ở đường xuất 18 đầu ra (trung vị cao nhất là `hu-hong-mat.xlsx` 535,0 ms < 1.500 ms, không phát sinh lỗi)
- Hash ba định dạng khớp nhau: Có (`json`, `xlsx`, `csv` cho cùng một hash trên từng trong 6 loại báo cáo)

## 5. Kiểm tra
- Unit: `Passed: 634, Failed: 0, Skipped: 0` (`d26n-unit-sau.trx`)
- Oracle (`BaoCao` + `DanhMuc` + `Anh`): `Passed: 221, Failed: 0, Skipped: 7` (`d26n-oracle-sau.trx`; 7 ca Skipped gồm 4 ca Supabase Storage thật, 2 ca đo D25-N, 1 ca đo D26-N khi không đặt `D25N_CHAY_DO=1`)
- Đo hiệu năng (`D25N_CHAY_DO=1`): `D25NDoTruyVanCsdlTests` Passed 2/2 (`d26n-do-sau-h1.txt`); `D26NDoXuatBaoCaoCsdlTests` Passed 1/1 (`d26n-do-xuat.txt`)
- `dotnet format --verify-no-changes --no-restore`: Đạt (mã thoát `0`)
- CI: Chờ push nhánh và mở PR

## 6. Chưa xác minh / còn OPEN
- Ngưỡng bộ nhớ khi xuất chưa được nhóm chốt
- Chưa kiểm trên deployed (thuộc D28-N)
- G3, Q2/Q3/Q4 (D24-N), ô văn bản vượt giới hạn Excel (D20-N)
