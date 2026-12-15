# Bàn giao D33-K — UAT luồng 3: vi phạm, nộp phạt và mở khóa (RC30)

- **Ngày thực hiện:** 2026-12-15 (UTC+7)
- **Người thực hiện:** Đinh Nhật Khôi (Backend)
- **Căn cứ:** `KE_HOACH_CHI_TIET_40_NGAY.md` (D33-K, mục Ngày 33), `UC-08`, `UC-09`, `ĐX-KT-14`, `NFR-09`, `C0-decision-register.md` (`K-140`, `K-143`, `K-146`–`K-153`)

---

## 1. Manifest

| Hạng mục | Giá trị thực tế |
|---|---|
| Nhánh thực hiện | `test/uat-luong-3-d33k` (tách từ `develop` `e2f31e9`) |
| `SHA_RC30` (K-140) | `87a83679271340472ee0b45abd233b61f53608dc` (0 thay đổi runtime C#) |
| `origin/main` | `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` |
| Render Live | `https://quan-ly-muon-tra-api.onrender.com` · Deploy ID: `dep-dcfn3mq9lscs739gqoj0` (`Scheduler__Bat=true`, `Email__Provider=Log`) |
| CSDL UAT | Supabase #2 (`BEGIN READ ONLY … ROLLBACK` cho đối chiếu; 1 lệnh `INSERT` cho 3 SV `D33K0001`–`D33K0003` vào `truong_gia_lap.sinh_vien_truong`) |
| Kiểm tra K-136 trước UAT (`K-143`) | `0` nhóm sinh viên thiếu quy định mượn chung (`ma_loai IS NULL`) |
| Tham số cuối phiên (`tham_so_he_thong`) | `gio_mo_cua=07:00:00`, `gio_dong_cua=17:00:00`, `thoi_gian_giu_cho_phut=30`, `an_han_phut=15`, `so_ngay_khoa=3` |

---

## 2. Dữ liệu đầu vào (`D33K`)

- **Phòng 1:** `D33K-PHONG-1` (`01a27761-7711-7f2e-957b-903347a3caab`, `coSo = D33K`), **Loại 1:** `D33K-LOAI-1` (`01a27761-7d4b-76e2-8e3c-38118ee49060`, `phiTreMoiNgay = 50000`)
- **Phòng 2:** `D33K-PHONG-2` (`01a27761-7a42-704c-b15e-e325ea0bc6c0`, `coSo = D33K`), **Loại 2:** `D33K-LOAI-2` (`01a27761-805f-7af0-85b1-4c4ead23ba7f`, `phiTreMoiNgay = 30000`)
- **Thiết bị:** `D33K-TB-11` (`10.000.000`), `D33K-TB-12` (`100` — ca làm tròn `12,5%`), `D33K-TB-13` (`10.000.000`) thuộc Phòng 1; `D33K-TB-21`, `D33K-TB-22`, `D33K-TB-23` (`10.000.000`) thuộc Phòng 2
- **Nhân viên quầy (cấp quyền cả 2 phòng):** `d33k-nv` (`D33K-NV`, `01a27761-bf95-7214-89c5-531e52a96bcf`)
- **3 Sinh viên UAT (`DAI_HOC`, `han_the = 2028-12-31`, `DANG_HOC`):** `D33K0001`, `D33K0002`, `D33K0003`

---

## 3. Kết quả chạy luồng E2E-3 trên Render Live + Supabase #2

| Ca | Kịch bản | Chứng từ & Kết quả thực tế | Trạng thái |
|---|---|---|---|
| **Ca 1 (`D33K0001`)** | Trả một phần (`HU_HONG` khung Nhẹ 15%), đề xuất & lập biên bản, **QT điều chỉnh** & **QT hủy**, kiểm **phiếu chưa đến hạn không cản mở khóa**, trả phần còn lại (`MAT`) & nộp phạt mở khóa | `PM-261215-000023`: trả `D33K-TB-11` `HU_HONG` → phiếu giữ `DANG_MUON`; `BB-261215-000002` `1.500.000` → `TAM_KHOA`; QT điều chỉnh `1.000.000` (`CHUA_NOP`) → QT hủy `DA_HUY` → SV tự mở `BINH_THUONG` dù `PM-261215-000023` còn `D33K-TB-13` `DANG_MUON`; trả `D33K-TB-13` `MAT` → `PM` `DA_TRA`, `BB-261215-000003` `10.000.000` → `xac-nhan-nhan-du-thiet-bi` trước nộp `daMoKhoa=false` → `da-nop` `DA_NOP` → `BINH_THUONG` | **PASS** |
| **Ca 2 (`D33K0002`)** | `THIEU_PHU_KIEN` + làm tròn `12,5%` (`100 × 12,5% = 12,5 → 13` AwayFromZero) + **Nợ qua 2 phòng** | `PM-261215-000024` (P1, `D33K-TB-12`) & `PM-261215-000025` (P2, `D33K-TB-21`); `BB-261215-000004` (`THIEU_PHU_KIEN` khung `12,5%`) = `13` VNĐ; `BB-261215-000005` (`HU_HONG` 15%) = `1.500.000` VNĐ; nộp `BB-261215-000004` → `TAM_KHOA`, `xac-nhan` `daMoKhoa=false`; nộp `BB-261215-000005` → `BINH_THUONG` | **PASS** |
| **Ca 3 (`D33K0003`)** | **Trả trễ** + `J2` (`DanhDauQuaHanJob`) + **Phiếu quá hạn còn thiết bị chưa trả không mở khóa** | Tạm đặt `gio_dong_cua` và `an_han_phut=0`, khôi phục ngay sau khi lập biên bản: `PM-261215-000026` (`han_tra=01:54:36Z`) & `PM-261215-000027` (`han_tra=01:57:44Z`) đều được `J2` đánh dấu `QUA_HAN` (sau 55s và 45s). `BB-261215-000006` (`60.000`, 2 TB × 1 ngày × `30.000`) → `DA_NOP` → `BINH_THUONG`. Trên `PM-261215-000027`: trả `D33K-TB-22` lúc `01:58:13.95Z` (`an_han_phut=0`), lập & nộp `BB-261215-000007` (`30.000`) → `xac-nhan-nhan-du-thiet-bi` trả `daMoKhoa=false`, SV giữ `TAM_KHOA` vì còn `D33K-TB-23` quá hạn chưa trả; sau khi khôi phục `an_han_phut=15` (`01:58:21.64Z`), trả nốt `D33K-TB-23` lúc `01:58:27.83Z` (trong ân hạn `15 phút`, `GET /de-xuat-bien-ban` trả `dsKhoan=[]`, `tongTien=0`) → `PM` `DA_TRA` → `xac-nhan` trả `daMoKhoa=true`, SV về `BINH_THUONG` | **PASS** |

---

## 4. Đối chiếu DB (`BEGIN READ ONLY … ROLLBACK`) trên Supabase #2

- **`sinh_vien.sinh_vien` (`D33K%`):** 3/3 SV (`D33K0001`–`D33K0003`) kết thúc ở trạng thái `BINH_THUONG`.
- **`muon_tra.phieu_muon` (`D33K%`):** 5/5 phiếu (`PM-261215-000023`..`000027`) đều `DA_TRA`.
- **`vi_pham.bien_ban_vi_pham` (`D33K%`):** 6/6 biên bản khớp (`BB-261215-000002` `DA_HUY` `1.000.000`; `000003` `DA_NOP` `10.000.000`; `000004` `DA_NOP` `13`; `000005` `DA_NOP` `1.500.000`; `000006` `DA_NOP` `60.000`; `000007` `DA_NOP` `30.000`).
- **`vi_pham.vi_pham` (`D33K%`):** 6 dòng (`HU_HONG` × 3, `MAT` × 1, `TRA_TRE` × 2).
- **`thong_bao.thong_bao` (`D33K%`):** `VI_PHAM_PHI_PHAT` (6 `UNG_DUNG` `DA_GUI`, 5 `EMAIL` `DA_GUI` + 1 `CHO_GUI`), `QUA_HAN` (2 `UNG_DUNG` `DA_GUI`, 1 `EMAIL` `DA_GUI` + 1 `CHO_GUI`), `NHAC_HAN_TRA` (2 `UNG_DUNG` `DA_GUI`, 2 `EMAIL` `DA_GUI`).
- **`nhat_ky.nhat_ky_he_thong`:** Đủ `DIEU_CHINH_BIEN_BAN_VI_PHAM` (1), `HUY_BIEN_BAN_VI_PHAM` (1), `LAP_BIEN_BAN_VI_PHAM` (6), `GHI_NHAN_NOP_BIEN_BAN_VI_PHAM` (5), `LAP_PHIEU_MUON` (5), `SUA` `sinh_vien` (10), `SUA` `thiet_bi` (16), `THEM` `thiet_bi` (6).
- **Đối chiếu phí thiết bị trả cuối (`D33K-TB-23` trên `PM-261215-000027`):** `ngay_gio_hen_tra = 2026-12-15T01:57:44Z`, `ngay_gio_tra_thuc_te = 2026-12-15T01:58:27.830543Z` (sau khi `an_han_phut` đã khôi phục về `15` lúc `01:58:21.640142Z`), `GET /api/v1/quay/phieu-muon/PM-261215-000027/de-xuat-bien-ban` trả `dsKhoan = []`, `tongTien = 0` → không còn khoản phí trễ nào cần thu thêm cho `D33K-TB-23`.
- **Mốc đổi/khôi phục `tham_so_he_thong` & rà soát ngoài `D33K` (`2026-12-15T01:53:00Z`–`02:00:00Z`):**
  - Khoảng thay đổi cấu hình từ `nhat_ky.nhat_ky_he_thong`: mở đầu `01:53:49.819156Z` (`AnHanPhut: 15→0`, `GioDongCua: 17:00:00→08:54:36`), các lần khôi phục về `15`/`17:00:00` lần lượt lúc `01:55:12.39Z`, `01:55:56.42Z`, `01:56:31.52Z`, `01:56:41.57Z` và khôi phục cuối cùng lúc `01:58:21.640142Z`.
  - Rà ngoài `D33K%`: `thong_bao.thong_bao` (`ma_sv_nhan NOT LIKE 'D33K%'` trong `01:53:00Z`–`02:00:00Z`) = **`0` dòng**; `muon_tra.phieu_muon` (`ma_sv NOT LIKE 'D33K%'`, `trang_thai = 'QUA_HAN'` từ `2026-12-15T00:00:00Z`) = **`0` phiếu** → không có phiếu hay thông báo nào ngoài `D33K` bị ảnh hưởng bởi đợt thử.

---

## 5. Kiểm tra tự động (Ca chuẩn 240.000 VNĐ, mốc 30 ngày & cấm dài hạn)

Các nhánh phụ thuộc mốc thời gian nhiều ngày (trả trễ 3 ngày `240.000 VNĐ`, báo mất quá 30 ngày) và `CAM_MUON_DAI_HAN` (không có endpoint QT đặt trực tiếp qua API) được kiểm chứng bằng bộ test tự động trên PostgreSQL thật (Supabase #1):

| Kiểm tra | Phạm vi | Kết quả |
|---|---|---|
| `dotnet test backend/tests/QuanLyMuonTra.UnitTests/QuanLyMuonTra.UnitTests.csproj -c Release --no-build` | Toàn bộ unit test backend (gồm `TinhPhiTests` ca chuẩn 240.000 VNĐ & biên thời gian) | **638/638 PASSED** (`2s`) |
| `dotnet test backend/tests/QuanLyMuonTra.IntegrationTests/QuanLyMuonTra.IntegrationTests.csproj -c Release --no-build --filter "FullyQualifiedName~TraThietBiLapBienBanThatTests\|FullyQualifiedName~QuanLyMuonTra.IntegrationTests.ViPham" -- xUnit.ParallelizeTestCollections=false` | Toàn bộ tích hợp `ViPham` & `TraThietBiLapBienBanThatTests` (ca chuẩn `240.000 VNĐ`, báo mất quá 30 ngày, điều chỉnh/hủy, nợ 2 phòng, quá hạn còn thiếu, chưa đến hạn, `CAM_MUON_DAI_HAN`) | **129/129 PASSED** (`8m25s`) |

---

## 6. Ghi chú & Mục mở

- **Không phát sinh lỗi runtime:** Không cần sửa mã C# (`SHA_RC30` `87a83679` giữ nguyên).
- **Xác nhận `O-D33T-02` (từ `D33-T`):** Theo đặc tả `UC-09` (bước 3), hệ thống chỉ sinh thông báo `VI_PHAM_PHI_PHAT` khi lập biên bản; việc mở khóa tự động sau nộp phạt không sinh thông báo là đúng thiết kế hiện hành.
- **Email thật (`K-114`/`K-146`):** `Email__Provider=Log` giữ nguyên trên Render Live.

