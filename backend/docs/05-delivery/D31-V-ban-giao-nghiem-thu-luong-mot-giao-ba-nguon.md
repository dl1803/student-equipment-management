# D31-V — Bàn giao nghiệm thu luồng một và sửa đường giao

Người lập: Nguyễn Đại Vương · Ngày: 13/12/2026 · Giờ thực tế: 09:10–09:50 (+07) · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Đã làm:
  - Kiểm tra nền, tạo nhánh sạch và đối chiếu mã nguồn/hợp đồng so với `SHA_RC30`.
  - Hoàn thành Gate 0 (smoke API Render Live, hash `schema.sql`, truy vấn chỉ đọc `K-136`, tham số giờ quầy trên Supabase #2, kiểm tra tài liệu `D30-L`/`D30-T`).
  - Chuẩn bị dữ liệu `D31V` trên Supabase #2 qua API quản trị (phòng `D31V-PHONG-1`, loại `D31V-LOAI-1`, 4 thiết bị `D31V-TB-1..4`, tài khoản NV `nvd31v` cấp quyền `D31V-PHONG-1`; 4 SV `D31V-SV-YC`, `D31V-SV-TT`, `D31V-SV-GIU`, `D31V-SV-CHO` do Khôi tạo trong `truong_gia_lap.sinh_vien_truong`).
  - Chạy trọn vẹn kịch bản E2E-1 ba nguồn giao (`S0`–`S15`, `N1`–`N8`) qua API trên Render Live và đối chiếu SQL chỉ đọc trên Supabase #2 (bất biến dữ liệu, khả dụng, giá trị lưu lúc giao, nhật ký, thông báo).
  - Chạy hồi quy tự động (`dotnet format`, `dotnet build -c Release`, unit test và 10 lớp integration test MuonTra) trên DB test (Supabase #1).
- Không đổi: mã production (`backend/src`), `openapi.yaml`, `schema.sql`, migration, `Program.cs`, `render.yaml`, `frontend/`. Không phát hiện lỗi `MuonTra` nên bỏ qua commit `fix`.
- Không nhận sở hữu: SinhVien, DanhMuc, QuyDinh, ThongBao, ViPham (kể cả `TinhPhi`).
- Nhánh: `feature/flow-one-acceptance-and-checkout-fix` (tách từ `HEAD` = `fe5e8b671f7a7ee5ce68d18cd0220fbb76ebdf1f`, khớp `origin/develop`).

## 2. Bản ứng viên và môi trường
| Mục | Giá trị |
|---|---|
| Commit đã kiểm (`git rev-parse HEAD`) | `fe5e8b671f7a7ee5ce68d18cd0220fbb76ebdf1f` |
| Quan hệ với `SHA_RC30` `87a83679271340472ee0b45abd233b61f53608dc` | `git merge-base --is-ancestor` = `0`; `git diff --stat` trên `backend/src`, `backend/docs/03-database`, `backend/docs/04-api` = 0 dòng thay đổi (chỉ có 13 file ở `backend/db/` thuộc D30-N) |
| API Render (commit, deploy id, nguồn thông tin) | Deploy ID `dep-dcej2ll9el5s73au6h2g`, commit `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` (Live từ `2026-12-12 18:35:20 +07:00`, chỉ cập nhật `Cors__AllowedOrigins` trong `render.yaml` và sổ quyết định; `backend/src` không đổi so với `87a83679`), xác nhận từ Khôi |
| DB | Supabase #2 (UAT); Supabase #1 (test tự động) |
| Hash `schema.sql` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| Giờ quầy / giữ chỗ đọc được | `07:00:00` – `17:00:00` · giữ chỗ `30` phút · ân hạn `15` phút |
| Android (build, commit, nguồn) | `BLOCKED` — [D30-L-dong-ban-android-rc30.md](file:///d:/SE100/student-equipment-management/frontend/docs/03-delivery/D30-L-dong-ban-android-rc30.md) (`692773d2`) kết luận **Gate RC30 Android: KHÔNG ĐẠT**; không thao tác trên thiết bị/emulator với Render |
| Web (build, commit, `API_BASE_URL`) | `BLOCKED` — [D30-T-dong-ban-web-rc30.md](file:///d:/SE100/student-equipment-management/frontend/docs/03-delivery/D30-T-dong-ban-web-rc30.md) (`daf9cdf`/`aa937cb`) kết luận **CHƯA KÝ HOÀN THÀNH** (chưa triển khai bản RC30 lên Vercel) |
| .NET SDK | `9.0.321` |

## 3. Cổng đầu bài (G0.1–G0.10)
| Điều kiện | Kết quả | Bằng chứng |
|---|---|---|
| G0.1 Branch/SHA khớp RC30 | ĐẠT | `fe5e8b671f7a7ee5ce68d18cd0220fbb76ebdf1f`, `merge-base` = `0`, `backend/src` và contracts không đổi so với `87a83679` |
| G0.2 `/health`, `/health/ready`, `/auth/toi` | ĐẠT | Render Live trả `200 / 200 / 401` |
| G0.3 Render Live = deploy/commit xác nhận | ĐẠT | `dep-dcej2ll9el5s73au6h2g` / `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` (`backend/src` = `87a83679`), Khôi xác nhận |
| G0.4 Hash `schema.sql` | ĐẠT | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| G0.5 `K-136`: 0 dòng | ĐẠT | Truy vấn chỉ đọc trên Supabase #2 trả `0` dòng |
| G0.6 Giờ quầy 07:00–17:00 và đang trong giờ | ĐẠT | `07:00:00 | 17:00:00 | 30 | 15`; chạy lúc `09:46–09:48 +07` |
| G0.7 Dữ liệu `D31V` đủ, namespace sạch | ĐẠT (sau Phần 4) | Ban đầu thiếu (`0` dòng), đã tạo phòng/loại/4 TB `SAN_SANG`/NV qua API QT và Khôi tạo 4 SV `D31V-SV-*` nhóm `DAI_HOC`; `so_phieu_cu = 0` |
| G0.8 Có tài khoản QT, NV (`D31V-PHONG-1`), mật khẩu 4 SV | ĐẠT | QT (`24520000`), NV (`nvd31v`, `D31V-NV-1`, quyền `D31V-PHONG-1`), 4 SV đều đăng nhập `200 OK` |
| G0.9 Android RC30 | KHÔNG ĐẠT / BLOCKED | `D30-L` ghi Gate RC30 Android KHÔNG ĐẠT; các bước Android chạy qua API |
| G0.10 Web RC30 | KHÔNG ĐẠT / BLOCKED | `D30-T` ghi CHƯA KÝ HOÀN THÀNH; các bước Web chạy qua API |

## 4. Kết quả E2E-1 (namespace `D31V`)
Mốc bắt đầu phiên chạy: `2026-12-13 09:46:11 +07:00` (`02:46:11 UTC`).

| Bước | Kênh | Kỳ vọng | Thực tế (HTTP, mã, giờ) | Kết quả |
|---|---|---|---|---|
| S0 | API + SQL | `so_phieu=0`, `so_chi_tiet=0`, 4 TB `SAN_SANG`, `kha_dung_sql=4` | Khớp `0`, `0`, 4 TB `SAN_SANG`, `kha_dung_sql=4` | PASS |
| S1 | API (Android BLOCKED) | `200`, `soLuongKhaDung=4` | `200`, `soLuongKhaDung=4` (`09:46:23 +07`) | PASS |
| S2 | API (Android BLOCKED) | `201`, `CHO_DUYET`, `KHADUNG=4` | `201`, `YC-261213-000003` (`CHO_DUYET`), `kha_dung_sql=4` | PASS |
| S3a/S3b | API (Web BLOCKED) | `duocDuyet=true`; `200 DA_DUYET`, `hanGiuCho=+30'`, `KHADUNG=2` | `200`, `duocDuyet=True`; `200 DA_DUYET`, `thoiDiemDuyet=02:46:29.718Z`, `hanGiuCho=03:16:29.718Z`, `kha_dung_sql=2` | PASS |
| S4a/S4b | API (Web BLOCKED) | Thẻ `hopLe=true` (`0/2`); nguồn `hopLe=true`, `maSV=D31V-SV-YC`. G1 trên web: không chạy | `200` thẻ `hopLe=True` (`0/2`), `200` nguồn `hopLe=True` (`D31V-SV-YC`). Ca G1 trên giao diện web: `BLOCKED` | PASS (API) / BLOCKED (Web G1) |
| S5 (N1–N4) | API + SQL | N1/N2/N3: `400 DU_LIEU_KHONG_HOP_LE`; N4: `404 KHONG_TIM_THAY`; `SNAP` không đổi | N1 `400 DU_LIEU_KHONG_HOP_LE`; N2 `400 DU_LIEU_KHONG_HOP_LE`; N3 `400 DU_LIEU_KHONG_HOP_LE`; N4 `404 KHONG_TIM_THAY`; `SNAP-AfterS5 == SNAP-A` (`True`) | PASS |
| S6 | API (Web BLOCKED) | `200` cho `TB-1`, `TB-2` | `200` cho cả `D31V-TB-1` và `D31V-TB-2` | PASS |
| S7 / S7b | API (Web BLOCKED) | `201 DANG_MUON`, `soThietBi=2`, `KHADUNG=2`; gửi lặp `409`, `so_phieu=1` | `201` `PM-261213-000005` (`DANG_MUON`, `2`, `phiTreMoiNgay=50000`), `YC→DA_NHAN`, `kha_dung_sql=2`; S7b `409 TRANG_THAI_KHONG_HOP_LE`, `so_phieu=1` | PASS |
| S8a–S8d, N6 | API (Web BLOCKED) | N6 `200 hopLe=false` chứa `VUOT_GIOI_HAN_THIET_BI`; S8d `201`, `maYeuCau/maDangKy` rỗng, `KHADUNG=1` | N6 `200 hopLe=False` (`SO_LUONG_KHA_DUNG_THAY_DOI`, `VUOT_GIOI_HAN_THIET_BI`); S8d `201` `PM-261213-000006` (`1`, `02:47:11Z` → `07:47:11Z`), `kha_dung_sql=1` | PASS |
| S9a/S9b, N7 | API (Android/Web BLOCKED) | `201` → `200 DA_DUYET`, `KHADUNG=0`; N7 `hopLe=false` (`SO_LUONG_KHA_DUNG_THAY_DOI`) | S9a `201` `YC-261213-000004`; S9b `200 DA_DUYET` (`hanGiuCho=03:17:23.498Z`), `kha_dung_sql=0`; N7 `200 hopLe=False` (`SO_LUONG_KHA_DUNG_THAY_DOI`) | PASS |
| S10 | API (Android BLOCKED) | `soLuongKhaDung=0`; `201 DANG_CHO`, `soThuTuCho=1` | `soLuongKhaDung=0`; `201` `DK-261213-000004` (`DANG_CHO`, `soThuTuCho=1`) | PASS |
| S11 | API (Web BLOCKED) | `200`, `PM-06` `DA_TRA`, `TB-3` `SAN_SANG`, `DK` → `DA_THONG_BAO`, `KHADUNG=0` | `200` `DA_TRA`, `DK-261213-000004` → `DA_THONG_BAO` (`hanGiuCho=03:17:37Z`), `kha_dung_sql=0` | PASS |
| S12a/S12b | API (Web BLOCKED) | Nguồn `hopLe=true` (`D31V-SV-CHO`); giao `201`, `DK→DA_NHAN`, `KHADUNG=0` | S12a `200 hopLe=True` (`D31V-SV-CHO`); S12b `201` `PM-261213-000007` (`02:47:44Z` → `07:47:44Z`), `DK→DA_NHAN`, `kha_dung_sql=0` | PASS |
| N8 / S13 | API (Web BLOCKED) | N8 `422 THIET_BI_KHONG_SAN_SANG`; S13 `201`, `YC→DA_NHAN`, `TB-4` `DANG_DUOC_MUON`, `KHADUNG=0` | N8 `422 THIET_BI_KHONG_SAN_SANG`; S13 `201` `PM-261213-000008` (`02:47:51Z` → `03:47:51Z`), `YC-04→DA_NHAN`, `kha_dung_sql=0` | PASS |
| S14a–S14c | API (Web BLOCKED) | `200` mỗi lệnh; 4 phiếu `DA_TRA`, 4 TB `SAN_SANG`, `KHADUNG=4`, `vi_pham=0` | S14a/b/c đều `200`, `4` phiếu `DA_TRA`, `5` dòng chi tiết `NGUYEN_VEN`, `4` TB `SAN_SANG`, `kha_dung_sql=4`, `so_vi_pham=0` | PASS |
| S15 | API (Android BLOCKED) | `200`, thấy `PM-261213-000005` `DA_TRA`, chỉ phiếu của `SV-YC` | `200`, `tongSo=1`, chỉ có `PM-261213-000005` (`DA_TRA`, `soThietBi=2`) | PASS |

## 5. Đối chiếu SQL (chỉ đọc)
- **6.1 Bất biến dữ liệu:**
  - Thiết bị có > 1 dòng `ket_qua_kiem_tra IS NULL`: `0` dòng.
  - Tình trạng cuối 4 thiết bị `D31V-TB-1..4`: đều `SAN_SANG` và `dang_cam = False`.
  - Phiếu có `ma_sv <> sv_nguon`: `0` dòng.
  - Đối chiếu exact-match G2-A trên nguồn YC: `PM-261213-000005` (`YC-261213-000003`) yêu cầu `2` / giao `2`; `PM-261213-000008` (`YC-261213-000004`) yêu cầu `1` / giao `1`.
- **6.2 Giá trị lưu lúc giao (`PHIEU`):**
  - `gio_dong_cua_cung_ngay` đọc được: `2026-12-13 10:00:00 UTC` (`17:00:00 +07:00`).
  - Tất cả 5 dòng `chi_tiet_phieu_muon` lưu `phi_tre_moi_ngay = 50000` (khớp `phi_loai_hien_hanh = 50000`).

| Phiếu | Nguồn | Giờ giao (UTC) | Thời gian mượn áp dụng | Hạn kỳ vọng (UTC) | Hạn thực tế (UTC) |
|---|---|---|---|---|---|
| `PM-261213-000005` (SV-YC) | YC | `02:46:55` | 2 giờ | `04:46:55` | `04:46:55` (`thoi_luong = 02:00:00`) |
| `PM-261213-000006` (SV-TT) | Trực tiếp | `02:47:11` | 5 giờ (tối đa nhóm) | `07:47:11` | `07:47:11` (`thoi_luong = 05:00:00`) |
| `PM-261213-000007` (SV-CHO) | DK | `02:47:44` | 5 giờ (tối đa nhóm) | `07:47:44` | `07:47:44` (`thoi_luong = 05:00:00`) |
| `PM-261213-000008` (SV-GIU) | YC | `02:47:51` | 1 giờ | `03:47:51` | `03:47:51` (`thoi_luong = 01:00:00`) |

- **6.3 Nhật ký (`nhat_ky.nhat_ky_he_thong`, từ mốc `09:46:11 +07`):**
  - Theo truy vấn Phần 6.3 (`LAP_PHIEU_MUON`, `NHAN_YEU_CAU_MUON`, `NHAN_DANG_KY_CHO`, `danh_muc.thiet_bi`): tổng `17` dòng đúng kỳ vọng: `4` dòng `LAP_PHIEU_MUON` (`PM-261213-000005..008`), `2` dòng `NHAN_YEU_CAU_MUON`, `1` dòng `NHAN_DANG_KY_CHO`, và `10` dòng `SUA` trên `danh_muc.thiet_bi` (5 lượt giao + 5 lượt trả trên `D31V-TB-1..4`). Các ca từ chối `N1`–`N4`, `N6` không ghi `LAP_PHIEU_MUON`.
  - Đối chiếu bổ sung toàn bộ thao tác của nhân viên `nvd31v` (`01a26d45-c065-71dd-bb57-d827e1c5989d`) từ mốc `09:46:11 +07` (tổng `24` dòng): đủ thêm `2` dòng `DUYET_YEU_CAU_MUON` (`muon_tra.phieu_yeu_cau_muon`: `YC-261213-000003` lúc `02:46:31 UTC`, `YC-261213-000004` lúc `02:47:25 UTC`) và `5` dòng `GHI_KET_QUA_KIEM_TRA` (`muon_tra.chi_tiet_phieu_muon`: `01a26d4c-1a22-7f55-ac3e-0eb7bd27e09e` của `PM-261213-000006`/`D31V-TB-3`; `01a26d4b-da38-7571-b3d2-d181457d8208` và `01a26d4b-dc4a-7e41-8c6f-b36ed089e088` của `PM-261213-000005`/`D31V-TB-1..2`; `01a26d4c-984e-7ca1-8822-1bf4385c423f` của `PM-261213-000007`/`D31V-TB-3`; `01a26d4c-b2d5-7b6b-adb8-c1656fe5c105` của `PM-261213-000008`/`D31V-TB-4`).
- **6.4 Ảnh và thông báo:**
  - `luu_tru.anh_tai_len`: `0` dòng (ảnh `BAN_DAU` qua Web UI chưa chạy do Web RC30 `BLOCKED`).
  - `thong_bao.thong_bao`: `6` dòng `DA_GUI` (`DUYET_HOAC_TU_CHOI` cho `SV-YC`, `SV-GIU`; `THIET_BI_CHO_SAN_SANG` cho `SV-CHO`, mỗi loại 2 kênh `UNG_DUNG` và `EMAIL`). Do `Email__Provider=Log` (`K-146`), gửi email thật giữ `BLOCKED`.
- **6.5 Tổng kết cuối:** `so_phieu = 4`, `so_chi_tiet = 5`, 4 thiết bị `SAN_SANG`, 2 YC `DA_NHAN`, 1 DK `DA_NHAN`, `kha_dung_sql = 4`, `so_vi_pham = 0`.

## 6. Hồi quy tự động
Chạy trên DB test (Supabase #1):

| Hạng mục | Lệnh | Passed / Failed / Skipped |
|---|---|---|
| Format & Build | `dotnet format --verify-no-changes --no-restore` và `dotnet build -c Release --no-restore` | 0 Warning, 0 Error |
| Unit tests MuonTra | `dotnet test tests\QuanLyMuonTra.UnitTests -c Release --no-build --filter "FullyQualifiedName~QuanLyMuonTra.UnitTests.MuonTra"` | **221 / 0 / 0** (`d31v-unit.trx`) |
| Integration tests giao/giữ chỗ/ảnh | `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "...10 lớp theo plan..."` | **65 / 0 / 0** (`d31v-integration.trx`) |

## 7. Lỗi và sửa
Không phát hiện lỗi `MuonTra` trong kịch bản E2E-1 và bộ hồi quy tự động.

## 8. Chưa kiểm chứng / BLOCKED / OPEN
- Client Android RC30 (`D30-L` kết luận Gate RC30 KHÔNG ĐẠT) và Web RC30 (`D30-T` kết luận CHƯA KÝ HOÀN THÀNH) → `BLOCKED` cho thao tác UI thật.
- Ca `G1` trên giao diện web (quét thẻ SV khác nguồn → nút Tiếp tục vô hiệu) → `BLOCKED`.
- Ảnh `BAN_DAU` tải lên qua Web UI → `Chưa chạy` (cần Web RC30).
- Email thật → `BLOCKED` theo `K-146` (`Email__Provider=Log`).

## 9. Chốt ngày 31
| Mục | Ghi |
|---|---|
| Giờ thực tế | 09:10–09:50 (+07) (~40 phút) |
| PR / CI / review | Đợi push nhánh `feature/flow-one-acceptance-and-checkout-fix`, mở PR vào `develop` (chỉ định Khôi review, chờ CI xanh) |
| Build/test evidence | `backend\TestResults\D31V\` (cục bộ, không đưa vào Git: `ham-goi-api.ps1`, `nhat-ky-chay.txt`, `e2e1-output.txt`, `d31v-unit.trx`, `d31v-integration.trx`) |
| BLOCKED | Thao tác client Android/Web RC30; ca G1 trên web; ảnh `BAN_DAU` qua web; email thật (`K-146`) |
| Dependencies D32-V | D30-V, D30-K, D30-N, D30-L, D30-T; dữ liệu `D32V`, kiểm lại `K-143` trước đợt UAT |
