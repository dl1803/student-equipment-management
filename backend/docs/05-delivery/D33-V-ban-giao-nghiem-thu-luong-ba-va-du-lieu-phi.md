# D33-V — Bàn giao nghiệm thu luồng ba và dữ liệu phí đã lưu

Người lập: Nguyễn Đại Vương · Ngày: 15/12/2026 · Giờ thực tế: 09:14–10:03 (+07) · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Đã làm: Gate 0, dựng dữ liệu namespace `D33V` qua API quản trị, chạy E2E-3 qua API trên Render Live (phiếu `PM-261215-000028`, `PM-261215-000029`, `PM-261215-000030`), đối chiếu SQL chỉ đọc trên Supabase #2, chạy hồi quy tự động phần phí/biên bản/nhận trả, kiểm quyền truy cập (OPEN-5).
- Không đổi: mã production, `openapi.yaml`, `schema.sql`, migration, `Program.cs`, `render.yaml`, frontend.
- Không nhận sở hữu: SinhVien, DanhMuc, QuyDinh, BaoTri, BaoCao, ViPham (kể cả `TinhPhi`).
- Nhánh: `feature/flow-three-acceptance-and-fee-data-fix` (tách từ `origin/develop` tại `759f9e7e5b6a2259ba3ecbf03c425e07ca66dd2a`).

## 2. Bản ứng viên và môi trường
| Mục | Giá trị |
|---|---|
| Commit đã kiểm | `759f9e7e5b6a2259ba3ecbf03c425e07ca66dd2a` |
| Quan hệ với `SHA_RC30` | `git merge-base --is-ancestor 87a83679271340472ee0b45abd233b61f53608dc HEAD` = `0`; `git diff --stat` trên `backend/src`, `backend/docs/03-database`, `backend/docs/04-api` trống |
| API Render (deploy id, nguồn xác nhận) | `https://quan-ly-muon-tra-api.onrender.com`, deploy `dep-dcfn3mq9lscs739gqoj0`, commit `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca`, `Scheduler__Bat=true`, `Email__Provider=Log` (Khôi xác nhận) |
| DB | Supabase #2 (UAT); Supabase #1 (test tự động) |
| Hash `schema.sql` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| Giờ quầy / giữ chỗ / ân hạn | `07:00:00`–`17:00:00` / giữ chỗ `30` phút / ân hạn `15` phút / khóa `3` ngày (đã đổi tạm `gioDongCua` sang `09:41:00` từ `09:35:13` đến `09:35:26` để giao phiếu theo K-151 rồi khôi phục `17:00:00`) |
| Android | BLOCKED — D30-L |
| Web | BLOCKED — D30-T |
| .NET SDK | `9.0.321` |

## 3. Cổng đầu bài (G0.1–G0.10)
| Gate | Điều kiện | Kết quả | Ghi chú |
|---|---|---|---|
| G0.1 | Nhánh/RC30/hash | Đạt | `HEAD = 759f9e7e`, `merge-base = 0`, `diff = 0`, hash `schema.sql` khớp |
| G0.2 | `/health` 200, `/health/ready` 200, `/auth/toi` 401 | Đạt | `200` (340 ms), `200` (400 ms), `401` |
| G0.3 | Render Live = deploy/commit Khôi xác nhận | Đạt | `dep-dcfn3mq9lscs739gqoj0`, `782216fa...` |
| G0.4 | K-136 trả 0 dòng | Đạt | Truy vấn chỉ đọc trên Supabase #2 trả `0` dòng |
| G0.5 | Tham số: `anHanPhut = 15` | Đạt | `gioMoCua=07:00:00`, `gioDongCua=17:00:00`, `thoiGianGiuChoPhut=30`, `anHanPhut=15`, `soNgayKhoa=3` |
| G0.6 | Khung phạt `019c0000-0000-7000-8000-000000000401` = 12,5%, đang dùng | Đạt | `tyLePhanTram=12.50`, `dangSuDung=True` |
| G0.7 | Namespace `D33V` sạch | Đạt | `phong=0`, `loai=0`, `thiet_bi=0`, `nhan_vien=0` trước khi dựng |
| G0.8 | `D33V-SV-1/2` đăng nhập 200, `BINH_THUONG` | Đạt | Cả hai `HTTP 200`, `DAI_HOC`, `BINH_THUONG`, `soThietBiToiDa=2` |
| G0.9 | Android RC30 | BLOCKED | Theo D30-L |
| G0.10 | Web RC30 | BLOCKED | Theo D30-T (tham khảo D33-T) |

## 4. Dữ liệu và kết quả E2E-3 (namespace `D33V`)
Dữ liệu đầu vào dựng qua API quản trị:
- Phòng: `D33V-PHONG-1` (`01a2778c-faf2-75f4-bba6-bc077313d62d`), `D33V-PHONG-2` (`01a2778d-00e2-75a4-8f3d-cc138f6aedd1`).
- Loại: `D33V-LOAI-1` (`01a2778d-06ff-7ec3-bdd0-d14a1609059e`), phí trễ ban đầu `50.000` VNĐ/ngày.
- Thiết bị: `D33V-TB-1` (Phòng 1, giá đầu `10.000.000`), `D33V-TB-2` (Phòng 1, giá đầu `6.000.000`), `D33V-TB-3` (Phòng 2, giá đầu `4.000.000`).
- Nhân viên: `nvd33v` (`01a2778d-2ce2-7620-8d01-89bf2d06be5f`, quyền cả 2 phòng), `nvd33v-p1` (`01a2778d-429a-7d95-98ae-d45caa9a4a7a`, chỉ quyền Phòng 1).
- Chứng từ: Phiếu A `PM-261215-000028` (`BB-1`: `BB-261215-000008`), Phiếu B `PM-261215-000029` (`BB-2`: `BB-261215-000009`), Phiếu C `PM-261215-000030` (`BB-3`: `BB-261215-000010`).

| Bước | Kênh | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|---|
| P1 dựng dữ liệu `D33V` | API QT | Tạo 2 phòng, 1 loại, 3 TB `SAN_SANG`, 2 NV + phân quyền | `PASS=10 FAIL=0` | PASS |
| P2 giao 3 phiếu (`-DoiGioDongCua`) | API NV/QT | `PM-261215-000028/29/30` tạo lúc `09:35:13–09:35:25`, `phiTreMoiNgay=50000`, hạn `09:41:00`, khôi phục `gioDongCua=17:00:00` | `PASS=11 FAIL=0` | PASS |
| P3 đổi phí và giá trị sau giao | API QT/NV | Phí loại `50000 -> 80000`, giá TB-1/2/3 `12M/7M/4.8M`; 3 phiếu vẫn giữ `phiTreMoiNgay=50000` | `PASS=10 FAIL=0` | PASS |
| P4 chờ job J2 đánh dấu `QUA_HAN` | API SV | Sau `09:57:30` (+07), cả 3 phiếu chuyển `QUA_HAN` | `PASS=3 FAIL=0` | PASS |
| P6 trả phiếu A (`HU_HONG` + trễ), lập BB-1, nợ phòng 1 chặn phòng 2 | API NV/SV | `TB-1` `HU_HONG`, `soNgayTre=1`, đề xuất `50.000 + 1.500.000 = 1.550.000`; gửi kèm `soTien=1` server vẫn lưu `1.550.000`; `SV-1` `TAM_KHOA`, giao phòng 2 bị `422 SV_BI_KHOA_QUYEN_MUON`; sau nộp `BB-1` vẫn `TAM_KHOA` (còn `PM-261215-000029` quá hạn) | `PASS=13 FAIL=1` (bước 6.2 ghi lại kết quả lần 2 trả `409 TRANG_THAI_KHONG_HOP_LE`; lần chạy đầu `p6` có lỗi script `$s.bb1` rỗng gây `404` đã sửa script và chạy tiếp 3 bước cuối `PASS=3 FAIL=0`) | Có 1 dòng FAIL khác kỳ vọng ở 6.2 |
| P7 trả phiếu B (`THIEU_PHU_KIEN` + trễ), lập BB-2, mở khóa SV-1 | API NV/SV | `TB-3` `THIEU_PHU_KIEN`, `soNgayTre=1`, `BB-2 = 50.000 + 600.000 = 650.000`; sau nộp `BB-2` `SV-1` tự mở khóa `BINH_THUONG`, tổng `4` vi phạm | `PASS=11 FAIL=0` | PASS |
| P8 SV-2 mất TB-2, lập BB-3 | API NV/QT/SV | Phiếu C `DA_TRA` (`ngayGioTraThucTe` rỗng), `TB-2` `DA_BAO_MAT`; đổi giá `7M -> 8M` sau `MAT` trước lập biên bản, `BB-3 = 8.000.000`; sau nộp `BB-3` `SV-2` `BINH_THUONG` | Script ghi `PASS=10 FAIL=0` (kèm quan sát `OPEN-D33V-1`); **theo review của Khôi: tính dư `1.000.000` đồng so với giá `7.000.000` lúc ghi `MAT` (vi phạm BR-60)** | **FAIL (P1 · Ca P8 · BR-60)** |
| P9 không hồi tố sau lập biên bản | API QT/NV | Đổi tiếp phí `80000 -> 90000`, giá `15M/9M/5M`; `BB-1/2/3` giữ nguyên `1.550.000 / 650.000 / 8.000.000`; 3 phiếu giữ `phiTreMoiNgay=50000`; `gioDongCua=17:00:00` | `PASS=11 FAIL=0` | PASS |

**Kết luận nghiệm thu E2E-3 (cập nhật theo review của Khôi):**
- **Không phát hiện lỗi P0.**
- **Chưa đạt toàn bộ E2E-3 (có 1 lỗi P1 — Ca P8 · BR-60):** phần không hồi tố phí trễ lúc giao (`50.000`) và biên bản đã lập (`BB-1/2/3`) đạt; nhưng ca bồi thường mất thiết bị (`BB-261215-000010`) tính dư `1.000.000` VNĐ do lấy giá cập nhật lúc đề xuất/lập (`8.000.000`) thay vì giá tại thời điểm ghi nhận mất (`7.000.000`) theo BR-60.

Bảng tiền biên bản đã đối chiếu với Khôi (kèm kết quả review):

| Biên bản | Phiếu | Khoản | Số tiền thực tế (VNĐ) | Đối chiếu |
|---|---|---|---|---|
| `BB-261215-000008` (BB-1) | `PM-261215-000028` | `TRA_TRE` (1 ngày × 50.000) + `HU_HONG` (12,5% × 12.000.000) | `1.550.000` | Khớp |
| `BB-261215-000009` (BB-2) | `PM-261215-000029` | `TRA_TRE` (1 ngày × 50.000) + `HU_HONG` thiếu phụ kiện (12,5% × 4.800.000) | `650.000` | Khớp |
| `BB-261215-000010` (BB-3) | `PM-261215-000030` | `MAT` (100% × 8.000.000) | `8.000.000` | **FAIL (P1 · BR-60):** tính dư `1.000.000` so với giá `7.000.000` lúc ghi `MAT` |

## 5. Đối chiếu SQL (chỉ đọc)
Chạy `kiem-chung.sql` trên Supabase #2 (lưu tại `backend\TestResults\D33V\ket-qua-sql.txt`):

| Truy vấn | Kỳ vọng | Thực tế |
|---|---|---|
| 1. Phiếu + chi tiết | 3 phiếu `DA_TRA`, `phi_tre_moi_ngay=50000`, `HU_HONG`/`THIEU_PHU_KIEN`/`MAT` (`ngay_gio_tra_thuc_te` NULL) | Khớp (`3` dòng) |
| 2. Biên bản + khoản | 3 biên bản `DA_NOP`, khoản khớp bảng 7.1, `so_ngay_tre=1` | Khớp (`5` dòng) |
| 3. Tổng tiền lệch | `0` dòng | `0` dòng |
| 4. Vi phạm | SV-1: `TRA_TRE` 2 + `HU_HONG` 2; SV-2: `MAT` 1 | Khớp (`3` dòng) |
| 5. Quyền mượn | Cả hai `BINH_THUONG` | Khớp (`2` dòng) |
| 6. Thiết bị + lịch sử giá | TB-1/3 `DANG_BAO_TRI_SUA_CHUA`, TB-2 `DA_BAO_MAT`, giá hiện hành `15M/9M/5M` | Khớp (`3` dòng; số bản ghi giá trị `3 / 4 / 3`) |
| 7. Loại thiết bị | `phi_tre_moi_ngay = 90000` | Khớp (`90000`) |
| 8. Thiết bị > 1 dòng mở | `0` dòng | `0` dòng |
| 9. Tham số hệ thống | `gio_dong_cua = 17:00:00` | Khớp (`07:00:00`, `17:00:00`, `15`, `3`) |
| 10. Thông báo | Có `VI_PHAM_PHI_PHAT` × 2 kênh cho 3 BB | Khớp (`18` dòng gồm `NHAC_HAN_TRA`, `QUA_HAN`, `VI_PHAM_PHI_PHAT`, đều `DA_GUI`) |
| 11. Nhật ký hệ thống | Có `LAP_BIEN_BAN_VI_PHAM`, `GHI_NHAN_NOP_BIEN_BAN_VI_PHAM`, `LAP_PHIEU_MUON`, `SUA`, `THEM` | Khớp (`5` nhóm thao tác: `3 / 3 / 3 / 6 / 3`) |

## 6. Kiểm quyền truy cập (OPEN-5)
Chạy `p5-quyen.ps1`: `PASS=7 FAIL=0`.

| Ca | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|
| Q1 SV-2 xem phiếu của SV-1 | `403 KHONG_DU_QUYEN` | `HTTP 403 maLoi=KHONG_DU_QUYEN` | PASS |
| Q2a NV chỉ phòng 1 xem phiếu phòng 1 | `200` | `HTTP 200` | PASS |
| Q2b NV chỉ phòng 1 xem phiếu phòng 2 | `403 PHONG_CHUA_CAP_QUYEN` | `HTTP 403 maLoi=PHONG_CHUA_CAP_QUYEN` | PASS |
| Q3 NV chỉ phòng 1 đề xuất biên bản phiếu phòng 2 | `403 PHONG_CHUA_CAP_QUYEN` | `HTTP 403 maLoi=PHONG_CHUA_CAP_QUYEN` | PASS |
| Q4 NV chỉ phòng 1 ghi kết quả phiếu phòng 2 | `403 PHONG_CHUA_CAP_QUYEN` | `HTTP 403 maLoi=PHONG_CHUA_CAP_QUYEN` | PASS |
| Q5 NV chỉ phòng 1 lập biên bản phiếu phòng 2 | `403 PHONG_CHUA_CAP_QUYEN` | `HTTP 403 maLoi=PHONG_CHUA_CAP_QUYEN` | PASS |
| Q6 Danh sách phiếu NV chỉ phòng 1 không chứa phiếu phòng 2 | `200`, `thayPhieuB=0` | `HTTP 200 thayPhieuB=0` | PASS |

## 7. Hồi quy tự động
| Lệnh | Passed | Failed | Skipped | Ghi chú |
|---|---|---|---|---|
| `dotnet format --verify-no-changes --no-restore` | — | — | — | Exit `0` |
| `dotnet build -c Release` | — | — | — | `0 Warning(s)`, `0 Error(s)` |
| `dotnet test tests\QuanLyMuonTra.UnitTests -c Release --no-build --filter "FullyQualifiedName~TinhPhi\|FullyQualifiedName~BoTinhHanTra\|FullyQualifiedName~QuyTacNhanTra"` | `83` | `0` | `0` | `d33v-unit.trx` (`620 ms`) |
| `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~D23VLichSuPhiTests\|FullyQualifiedName~TraThietBiLapBienBanThatTests\|FullyQualifiedName~PhieuQuaHan30NgayTests\|FullyQualifiedName~TraTungPhanBonKetQuaTests\|FullyQualifiedName~PortGhiNhanMatTests\|FullyQualifiedName~GhiKetQuaKiemTra\|FullyQualifiedName~D20VLuongGiaoTrucTiepBienBanHttpTests\|FullyQualifiedName~DeXuatBienBanTests\|FullyQualifiedName~LapBienBanTests\|FullyQualifiedName~NopPhatMoKhoaTests"` | `106` | `0` | `0` | `d33v-integration.trx` (`5 m 52 s`) |

## 8. Lỗi và sửa
Không phát hiện lỗi P0; không phát hiện lỗi runtime thuộc `MuonTra`.

| Mã / Nguồn | Mức độ | Mô tả lỗi trên RC30 | Owner | Trạng thái |
|---|---|---|---|---|
| `Ca P8 · BR-60` (`OPEN-D33V-1`) | P1 | Bồi thường mất thiết bị (`BB-261215-000010`, phiếu `PM-261215-000030`, `D33V-TB-2`) tính dư `1.000.000` VNĐ: khi ghi nhận `MAT` thiết bị có giá `7.000.000` VNĐ, nhưng server lấy giá trị hiện hành cập nhật sau đó (`8.000.000` VNĐ) lúc đề xuất/lập biên bản thay vì giá tại thời điểm mất theo BR-60 | ViPham (Khôi — theo C5/D30-V) | OPEN trên RC30 (theo review của Khôi; không tự sửa `ViPham` trong D33-V) |

- Ghi nhận khác kỳ vọng ở bước 6.2 (`p6-tra-sv1-pma.ps1`): `FAIL | Ghi lai ket qua da xac nhan bi tu choi (D15-Q3: 422 THIET_BI_KHONG_THUOC_PHIEU) | HTTP 409 maLoi=TRANG_THAI_KHONG_HOP_LE` trên phiếu 1 thiết bị `PM-261215-000028` (vì phiếu đã chuyển `DA_TRA` sau lần ghi đầu tiên nên server chặn ở trạng thái phiếu `409`). Không đổi mã production và không sửa kỳ vọng trong log gốc.

## 9. Chưa kiểm chứng / BLOCKED / OPEN
- Android/web thật: BLOCKED (`D30-L`, `D30-T`).
- Email thật: BLOCKED (`Email__Provider=Log`, K-146).
- Ca trễ 3 ngày (`240.000` VNĐ) và mất quá 30 ngày: chỉ kiểm bằng test đồng hồ giả (`TraThietBiLapBienBanThatTests`, `PhieuQuaHan30NgayTests`).
- `OPEN-D33V-1` (BR-60 "tại thời điểm mất"): đã chốt thành lỗi **P1 (`Ca P8 · BR-60`)** theo review của Khôi (chuyển Khôi xử lý ở `ViPham`).

## 10. Chốt ngày 33
| Mục | Ghi |
|---|---|
| Giờ thực tế | 09:14–10:21 (+07) |
| PR / CI / review | Đã cập nhật P8 = FAIL (`P1 · Ca P8 · BR-60`) theo review của Khôi; chờ CI xanh |
| Build/test evidence | `backend\TestResults\D33V\` (cục bộ, không đưa vào Git) |
| BLOCKED | Android (D30-L), Web (D30-T), Email thật (K-146) |
| Dependencies D34-V | D30-V–D33-V; dữ liệu `D34V`; chạy lại K-143 trước đợt UAT |
