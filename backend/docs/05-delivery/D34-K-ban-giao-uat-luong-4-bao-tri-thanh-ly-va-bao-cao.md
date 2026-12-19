# Bàn giao D34-K — UAT bảo trì, thanh lý và báo cáo liên module (RC30)

- **Ngày thực hiện:** 2026-12-16 (UTC+7)
- **Người thực hiện:** Đinh Nhật Khôi (Backend)
- **Căn cứ:** `KE_HOACH_CHI_TIET_40_NGAY.md` (D34-K, mục Ngày 34), `UC-11`, `UC-15`, `UC-16`, `NFR-02`, `NFR-06`, `NFR-07`, `G3`, `API-Notes.md` (mục 9), `C0-decision-register.md` (`K-140`, `K-142`, `K-143`, `K-146`–`K-153`)

---

## 1. Manifest

| Hạng mục | Giá trị thực tế |
|---|---|
| Nhánh thực hiện | `test/uat-luong-4-d34k` (tách từ `develop` `4c11a76`) |
| `SHA_RC30` (K-140) | `87a83679271340472ee0b45abd233b61f53608dc` (0 thay đổi runtime C#) |
| `origin/main` | `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` |
| Render Live | `https://quan-ly-muon-tra-api.onrender.com` · Deploy ID: `dep-dcfn3mq9lscs739gqoj0` (`Scheduler__Bat=true`, `Email__Provider=Log`) |
| CSDL UAT | Supabase #2 (`BEGIN READ ONLY … ROLLBACK` cho đối chiếu; chỉ ghi tạo `d34k-qt` và 2 SV `D34K0001`–`D34K0002` qua admin) |
| Kiểm tra K-136 trước UAT (`K-143`) | `0` nhóm sinh viên thiếu quy định mượn chung (`ma_loai IS NULL`) |
| Tham số hệ thống (`tham_so_he_thong`) | Giữ nguyên suốt phiên: `gio_mo_cua=07:00:00`, `gio_dong_cua=17:00:00`, `thoi_gian_giu_cho_phut=30`, `an_han_phut=15`, `so_ngay_khoa=3` |

---

## 2. Dữ liệu đầu vào (`D34K`)

- **Quản trị & Nhân viên quầy:** `d34k-qt` (`D34K-QT`, `01a28000-0000-7000-8000-000000000001`), `d34k-nv` (`D34K-NV`, `01a27c45-a1ea-7631-b471-4045bc6c8db2`, cấp quyền `D34K-PHONG`).
- **Phòng:** `D34K-PHONG` (`01a27c45-7d96-71dd-99b0-f4467d6f4511`, `coSo = D34K`).
- **Loại thiết bị:** `D34K-LOAI-1` (`01a27c45-80aa-7fb0-84ea-948653c6164f`, `phiTreMoiNgay = 40000`, `chuKyBaoTri = 180`), `D34K-LOAI-2` (`01a27c45-83ad-7cf5-9bc3-11036c0aaf4c`, `phiTreMoiNgay = 25000`, `chuKyBaoTri = 180`).
- **Thiết bị (4):** `D34K-TB-1` (`D34K-LOAI-1`, `5.000.000`), `D34K-TB-2` (`D34K-LOAI-1`, `8.000.000`), `D34K-TB-3` (`D34K-LOAI-2`, `3.000.000`, `ngayNhapKho = 2026-05-30` để đến hạn định kỳ), `D34K-TB-4` (`D34K-LOAI-2`, `4.000.000`).
- **Sinh viên UAT (`DAI_HOC`, `han_the = 2028-12-31`, `DANG_HOC`):** `D34K0001` (mượn & trả hư hỏng), `D34K0002` (đăng ký chờ FIFO).
- **Chứng từ phát sinh:**
  - Phiếu mượn: `PM-261216-000035` (`D34K-TB-1`), `PM-261216-000036` (`D34K-TB-2`), `PM-261216-000037` (`D34K-TB-4`) — cả 3 trả `HU_HONG` (khung `Nhẹ` `a8ea3ff2-61cd-46cb-acbc-25fef15d653a`).
  - Đăng ký chờ: `DK-261216-000023` (`D34K0002`, `D34K-LOAI-1`).
  - Hồ sơ bảo trì: `01a27c49-3fe9-732d-8406-7e7e845c10c7` (`D34K-TB-1`, `SUA_CHUA` → `DUA_VE_SAN_SANG`), `01a27c49-7821-7c03-9fa1-fe342503ce10` (`D34K-TB-2`, `SUA_CHUA`), `01a27c49-a5d7-7bb9-99ec-b11799eeb2f0` (`D34K-TB-3`, `BAO_TRI_DINH_KY` → `DUA_VE_SAN_SANG`), `01a27c4b-83d0-778d-905b-dc43a850fa57` (`D34K-TB-4`, `SUA_CHUA` → `DE_XUAT_THANH_LY`).
  - Quyết định thanh lý: `QD-261216-000003` (`D34K-TB-2`), `QD-261216-000004` (`D34K-TB-4`).
  - Biên bản vi phạm: `BB-261216-000014` (`PM-261216-000035`, `750.000` VNĐ `HU_HONG` → `DA_NOP`) để tạo dữ liệu thật cho báo cáo `vi-pham-sinh-vien`.

---

## 3. Kết quả chạy luồng E2E-4 trên Render Live + Supabase #2

| Ca | Kịch bản | Kết quả thực tế | Trạng thái |
|---|---|---|---|
| **Luồng A (`D34K-TB-1`)** | Giao `PM-261216-000035` → `D34K0002` chờ `DK-261216-000023` → trả `HU_HONG` → tiếp nhận `SUA_CHUA` → hoàn thành `DUA_VE_SAN_SANG` → cấp lượt FIFO | Sau trả `HU_HONG`, `DK-261216-000023` giữ `DANG_CHO`; sau `hoan-thanh` `DUA_VE_SAN_SANG` (`2026-12-16T00:39:46Z`), `DK-261216-000023` tự chuyển `DA_THONG_BAO` (`hanGiuCho = 01:10:02Z`), rời lượt (`DA_HUY`) → khả dụng `D34K-LOAI-1` về `1` | **PASS** |
| **G3 (tải lại hồ sơ mở)** | Thử tìm lại hồ sơ mở trên RC30 sau tiếp nhận | `D34K-TB-1` rời `cho-tiep-nhan-sua-chua`; `GET /api/v1/quay/bao-tri/dang-mo` trả `HTTP 404` trên RC30 (đúng trạng thái `K-142` hẹn buffer D36) | **OPEN (`K-142` — D36)** |
| **Kiểm tra `ngayHoanThanh < ngayLap`** | Gửi `hoan-thanh` với ngày sớm hơn lúc lập | Trả `HTTP 400`, `maLoi = DU_LIEU_KHONG_HOP_LE`, không kèm trường `errors` (xác nhận `O-D34T-02` từ `D34-T`) | **PASS (kèm ghi nhận `O-D34T-02`)** |
| **Luồng B (`D34K-TB-4` & `D34K-TB-2`)** | Trả `HU_HONG` → `SUA_CHUA` → `DE_XUAT_THANH_LY` → `cho-quyet-dinh` → `quyet-dinh-thanh-ly` → kiểm khả dụng & lịch sử/ảnh | `HT4` (`DE_XUAT_THANH_LY`) đưa `D34K-TB-4` vào `cho-quyet-dinh`; `QD-261216-000004` xóa khỏi `cho-quyet-dinh`, `D34K-TB-4` sang `DA_THANH_LY`, khả dụng không tăng; `GET /sv/phieu-muon/PM-261216-000037` và `PM-261216-000036` vẫn trả đủ chi tiết và cả 2 URL ký ảnh `BAN_DAU`/`KHI_TRA` trả `HTTP 200` | **PASS** |
| **Luồng C (`D34K-TB-3`)** | Bảo trì định kỳ `BAO_TRI_DINH_KY` → `DUA_VE_SAN_SANG` | `D34K-TB-3` (`ngayNhapKho = 2026-05-30`, `chuKyBaoTri = 180`) vào `den-han`, lập `BAO_TRI_DINH_KY` → hoàn thành `DUA_VE_SAN_SANG` (`2026-12-16T00:39:54Z`), khả dụng `D34K-LOAI-2` = `1` | **PASS** |

---

## 4. Đối chiếu 6 báo cáo (18 tệp JSON/XLSX/CSV) & SQL chỉ đọc trên Supabase #2

Tệp xuất lưu tại `backend/TestResults/D34K/reports/` (ngoài Git). Mọi báo cáo xuất cho kỳ `2026-12-16..2026-12-16` (giờ VN) và kỳ rỗng `2030-01-01..2030-01-31` (5 báo cáo lọc theo ngày đều trả `0` dòng):

| Loại báo cáo | Số dòng (`JSON` / `CSV` / `XLSX`) | Kỳ rỗng (`2030-01-01..2030-01-31`) | Đối chiếu dữ liệu & SQL chỉ đọc Supabase #2 | Kết quả |
|---|---|---|---|---|
| `tinh-trang-kho` | `28` / `28` / `28` | — *(ảnh chụp hiện tại)* | `D34K-PHONG`: `D34K-LOAI-1` (`1 SAN_SANG`, `1 DA_THANH_LY`, `tong=2`), `D34K-LOAI-2` (`1 SAN_SANG`, `1 DA_THANH_LY`, `tong=2`) — khớp SQL 100% | **PASS** |
| `qua-han` | `0` / `0` / `0` | `0` | Supabase #2 hiện có `0` phiếu `QUA_HAN` chưa trả (và giữ nguyên `tham_so_he_thong.gio_dong_cua` trong lúc `D34-V` đang chạy). Ca có dữ liệu được kiểm qua `BaoCaoQuaHanCsdlTests` & `BaoCaoDoiChieuDuLieuThatTests` (`173/173` IntegrationTests) | **CHỈ KIỂM KỲ RỖNG TRÊN LIVE** |
| `hu-hong-mat` | `3` / `3` / `3` | `0` | Đúng 3 dòng: `D34K-TB-1` (`PM-261216-000035`, `maBienBan=BB-261216-000014`), `D34K-TB-2` (`PM-261216-000036`, `null`), `D34K-TB-4` (`PM-261216-000037`, `null`), tất cả `HU_HONG` — khớp SQL 100% | **PASS** |
| `tan-suat-muon` | `2` / `2` / `2` | `0` | `D34K-LOAI-1`: `soLuotMuon=2, soPhieuMuon=2`; `D34K-LOAI-2`: `soLuotMuon=1, soPhieuMuon=1` — khớp SQL 100% | **PASS** |
| `vi-pham-sinh-vien` | `1` / `1` / `1` | `0` | `D34K0001` (`SV D34K 01`, `KTPM2024`, `soTraTre=0, soHuHong=1, soMat=0, soKhongDenNhan=0, tongSoViPham=1`) — khớp `vi_pham.vi_pham` (`BB-261216-000014`, `HU_HONG = 1`, `DA_NOP`) 100% | **PASS** |
| `bao-tri-thanh-ly` | `6` / `6` / `6` | `0` | 4 dòng `BAO_TRI` (`D34K-TB-1..4`) + 2 dòng `THANH_LY` (`D34K-TB-2` `QD-261216-000003`, `D34K-TB-4` `QD-261216-000004`) — khớp SQL 100% | **PASS** |

---

## 5. Đối chiếu DB (`nhat_ky`, `thong_bao`, `anh_tai_len`) & Kiểm tra tự động

- **`nhat_ky.nhat_ky_he_thong` (NFR-02):** Đủ toàn bộ sự kiện của `d34k-nv` và `d34k-qt`: `THEM` `phong_thiet_bi` (1), `loai_thiet_bi` (2), `thiet_bi` (4), `lich_su_gia_tri` (4), `nhan_vien_quan_ly` (1), `nhan_vien_phong` (1), `bao_tri.bao_tri_sua_chua` (4), `bao_tri.quyet_dinh_thanh_ly` (2); `SUA` `bao_tri.bao_tri_sua_chua` (3), `danh_muc.thiet_bi` (11); `LAP_PHIEU_MUON` (3); `GHI_KET_QUA_KIEM_TRA` (3).
- **`thong_bao.thong_bao`:** `GIU_CHO:DK-261216-000023` sinh đủ `UNG_DUNG` (`DA_GUI`) và `EMAIL` (`DA_GUI` dưới `Email__Provider=Log`).
- **`luu_tru.anh_tai_len`:** 3 ảnh `BAN_DAU` (`chua_gan = 0`), 3 ảnh `KHI_TRA` (`chua_gan = 0`).

| Kiểm tra tự động | Phạm vi | Kết quả |
|---|---|---|
| `dotnet test backend/tests/QuanLyMuonTra.UnitTests/QuanLyMuonTra.UnitTests.csproj -c Release --disable-build-servers` | Toàn bộ unit test backend | **638/638 PASSED** (`2s`) |
| `dotnet test backend/tests/QuanLyMuonTra.IntegrationTests/QuanLyMuonTra.IntegrationTests.csproj -c Release --disable-build-servers --filter "FullyQualifiedName~QuanLyMuonTra.IntegrationTests.BaoTri\|FullyQualifiedName~QuanLyMuonTra.IntegrationTests.BaoCao\|FullyQualifiedName~NhatKyRoleUngDungTests\|FullyQualifiedName~NhatKyTests\|FullyQualifiedName~D23NLichSuAnhBaoCaoThatTests" -- xUnit.ParallelizeTestCollections=false` | Toàn bộ tích hợp `BaoTri`, `BaoCao`, `NhatKy` (`NFR-02`), `D23NLichSuAnhBaoCaoThatTests` (`NFR-07`) và `NhacBaoTriJob` (`J6`) trên PostgreSQL thật | **173/173 PASSED** (`3` test benchmark `D25N`/`D26N` `[SKIP]` mặc định, `6m24s`) |

---

## 6. Tổng hợp manifest 4 luồng E2E phía Backend (`D31-K`–`D34-K`, chuẩn bị cho gate `D35-K`)

| Luồng | Tài liệu | Candidate | Kết quả UAT | Mục mở / Hạn chế |
|---|---|---|---|---|
| **E2E-1** (Đặt trước → duyệt → giao → trả nguyên vẹn) | `D31-K` | `RC30` (`87a83679`) | **PASS** (API + DB + 4 ảnh Storage; Web chưa đối chiếu commit RC30, Android BLOCKED lúc chạy D31) | `K-114` email thật (`Log`) |
| **E2E-2** (Hàng chờ FIFO, mốc thời gian, outbox/J4/J5/J7) | `D32-K`, `D32-V` | `RC30` (`87a83679`) | **CÓ LỖI MỞ (`BR-36`)** — Phạm vi đã PASS: `D32-K` (FIFO 2 phòng, `J4`/`J7` live, 2 ca Brevo HTTP thật, 43/43 test `J4`/`J5`/`J7`) và `D32-V` (các ca FIFO/giữ chỗ không thuộc nhánh `roi`/`chuyen-luot` quá hạn, 114/114 test tự động) | **Biên bản #194 · BR-36 OPEN** (lượt quá `han_giu_cho` có thể bị hủy qua `roi`/`chuyen-luot` trước khi `J4` quét, làm mất `KHONG_DEN_NHAN`); `K-114` (`Email__Provider=Log`) |
| **E2E-3** (Vi phạm, nộp phạt, mở khóa) | `D33-K`, `D33-V` | `RC30` (`87a83679`) | **FAIL** (`P1 · Ca P8 · BR-60` tại `D33-V`; phạm vi `D33-K` gồm 3 ca live + `J2` + `129/129` test `ViPham` đạt) | **Ca P8 · BR-60** (bồi thường mất thiết bị tính `8.000.000` theo giá cập nhật thay vì `7.000.000` lúc ghi nhận `MAT`) |
| **E2E-4** (Bảo trì, thanh lý, 6 báo cáo) | `D34-K` | `RC30` (`87a83679`) | **PASS** phần chạy được (luồng A/B/C + 5/6 báo cáo có dữ liệu thật & 5/5 kỳ rỗng khớp DB + 173/173 integration test; `qua-han` Live chỉ kiểm kỳ rỗng 0 dòng) | **G3 (`K-142`) OPEN** đến D36 (`GET /quay/bao-tri/dang-mo` trả `404` trên RC30); `O-D34T-02` (`400` thiếu `errors.ngayHoanThanh`) chuyển Lợi |

---

## 7. Ghi chú & Mục mở

- **Không sửa mã nguồn C# runtime** ở `D34-K` (`SHA_RC30` `87a83679` giữ nguyên); không phát sinh lỗi hạ tầng thuộc phạm vi Khôi.
- **`O-D34T-02` (từ `D34-T`, chuyển Lợi - `BaoTri`):** `POST /api/v1/quay/bao-tri/{ma}/hoan-thanh` khi `ngayHoanThanh < ngayLap` trả `400 DU_LIEU_KHONG_HOP_LE` không có trường `errors` (hiện chỉ có `detail`).
- **`G3` (`K-142`):** Giữ trạng thái `OPEN` trên RC30 cho tới buffer D36.

