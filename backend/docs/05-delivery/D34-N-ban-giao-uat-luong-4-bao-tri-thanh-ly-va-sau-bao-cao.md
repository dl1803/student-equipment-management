# Bàn giao D34-N — UAT luồng 4 (hư → tiếp nhận → sẵn sàng/thanh lý) và sáu báo cáo

## 1. Phạm vi và môi trường

- **Task:** D34-N — UAT bảo trì, thanh lý và sáu báo cáo (`UC-11`, `UC-15`, `UC-16`, `API-Notes` mục 5.4, 6, 7, 9, `NFR-02`, `NFR-06`, `NFR-07`, `G3`, kịch bản `E2E4`).
- **Người thực hiện:** Trần Lê Đức Lợi (BE).
- **Ngày & giờ thực tế:**
  - Ngày 16/12/2026 (`20:25–20:36` giờ VN): chuẩn bị bộ script ngoài repo, kiểm tra `health`, `K-136`, `D33N0001`, chạy trước G1 (`48/48 DAT`), `dotnet format`, `dotnet build` Release và `UnitTests` (`638/638`). Tạm dừng Phần B–F do ngoài giờ quầy (`17:00:00`).
  - Ngày 17/12/2026 (`07:38–07:48` giờ VN): chạy trọn bộ UAT Phần A4–G, Phần J trên Render Live + Supabase #2, và Phần I (`IntegrationTests` bộ lọc).
- **Môi trường:**
  - API Live: `https://quan-ly-muon-tra-api.onrender.com` (`/health = 200`, `/health/ready = 200`, cùng candidate RC30 theo tham chiếu D32-N/D33-N; lưu ý đồng hồ máy chủ Render nhanh hơn đồng hồ máy chạy khoảng 2 phút 30 giây).
  - DB đối chiếu: Supabase #2 qua role chỉ đọc (`BEGIN READ ONLY ... ROLLBACK`).
  - Tham số hệ thống giữ nguyên (`gioMoCua = 07:00:00`, `gioDongCua = 17:00:00`, `anHanPhut = 15`, `thoiGianGiuChoPhut = 30`).
- **Nhánh & SHA HEAD:** `feature/uat-maintenance-disposal-reports`, SHA `b99297bf32542e52fc8664deb5ccd90159a433c4` (tách từ `develop`).

## 2. Dữ liệu D34N

| Thành phần | Giá trị thực tế |
|---|---|
| Phòng thiết bị (`D34N-PHONG`) | `01a28171-d60e-7721-9f09-9dd7564acdae` (cơ sở `D34N-CO-SO`) |
| Loại thiết bị (`D34N-LOAI`) | `01a28171-d978-7fe4-87b8-a2df5ad0caec` (`chuKyBaoTri = 30`, `phiTreMoiNgay = 20000`) |
| Thiết bị 1 (`D34N-A1`) | `D34N Laptop A1`, giá trị `8000000`, trạng thái cuối `SAN_SANG`, `ngung_su_dung = true` (sau Phần J) |
| Thiết bị 2 (`D34N-A2`) | `D34N Laptop A2`, giá trị `8000000`, gắn 1 ảnh `THIET_BI`, trạng thái cuối `DA_THANH_LY`, `ngung_su_dung = false` |
| Nhân viên (`d34n-nv`) | `01a28171-f37c-72b7-8331-217cb9e7c1be` (`maNV = D34ND01`), cấp quyền phòng `D34N-PHONG`, đã khóa ở Phần J |
| Sinh viên tái sử dụng | `D33N0001` (`DAI_HOC`, `BINH_THUONG`, `hanThe = 2028-12-31`, `DANG_HOC`, vi phạm trước và sau `n0 = 0`) |
| Phiếu mượn trực tiếp | `PM-261217-000040` (gồm `D34N-A1` và `D34N-A2`, trả `HU_HONG` với `maKhungPhat = a8ea3ff2-61cd-46cb-acbc-25fef15d653a`) |
| Hồ sơ sửa chữa `D34N-A1` (`maBaoTri1`) | `01a28175-0465-7451-a0d5-3339663a06fb` (`ngayLap = 2026-12-17T00:44:19.4296871+00:00`, hoàn thành `DUA_VE_SAN_SANG`) |
| Hồ sơ sửa chữa `D34N-A2` (`maBaoTri2`) | `01a28175-0cd4-71f8-8b9f-a4a9b9f01ae6` (`ngayLap = 2026-12-17T00:44:21.5884509+00:00`, hoàn thành `DE_XUAT_THANH_LY`) |
| Quyết định thanh lý (`D34N-A2`) | `QD-261217-000006` (`ngayThanhLy = 2026-12-17`) |

> **Ghi chú lần chạy lại C3:** Lần chạy B1 đầu tiên dùng tài khoản `QT` tải ảnh `BAN_DAU`/`KHI_TRA` nên khi `NV` gọi C2 bị `400` (*không do bạn tải lên*), dẫn tới bước D2 kế tiếp tạo 1 hồ sơ `BAO_TRI_DINH_KY` (`01a28172-4b01-7469-bcaf-21b36589cdae`) trên `D34N-A1`; hồ sơ này đã được đóng bằng `DUA_VE_SAN_SANG` trước khi chạy lại C1–F. Lần chạy C3 đầu tiên bị `422 THIEU_MO_TA_HOAC_KHUNG_PHAT` do script mẫu thiếu `maKhungPhat`; sau khi bổ sung `maKhungPhat`, toàn bộ C3–J chạy thông suốt và đạt 100%.

## 3. Kết quả ca E2E4 (Phần B–F & J)

- **Kết luận tổng thể E2E4:** **BLOCKED** — các ca nghiệp vụ phía BE và ảnh đều `DAT`, nhưng ca bắt buộc tải lại hồ sơ bảo trì đang mở phía client vẫn bị chặn do chưa có `GET /api/v1/quay/bao-tri/dang-mo` (`G3`/`K-142`, làm ở D36-N).

| Ca | Kết quả | Mong đợi | Thực tế |
|---|---|---|---|
| B2.phong | DAT | 201 | 201 |
| B2.loai | DAT | 201 | 201 |
| B2.A1 | DAT | 201 SAN_SANG | 201 SAN_SANG |
| B2.A2 | DAT | 201 SAN_SANG | 201 SAN_SANG |
| B3.tao-nv | DAT | 201 | 201 |
| B3.quyen-phong | DAT | 200, 1 phong | 200, 1 phong |
| C1.sv | DAT | hopLe, BINH_THUONG, 0 dang muon | 200 hopLe=True BINH_THUONG dang muon 0 |
| C1.kha-dung-dau | DAT | 2 | 2 |
| C2.giao | DAT | 201 DANG_MUON 2 thiet bi | 201 DANG_MUON 2 |
| C2.kha-dung-sau-giao | DAT | 0 | 0 |
| C3.tra | DAT | 200 DA_TRA | 200 DA_TRA |
| C3.kha-dung | DAT | 0 | 0 |
| C3.sv-khong-vi-pham | DAT | BINH_THUONG, 0 | BINH_THUONG, 0 |
| D1.cho-tiep-nhan | DAT | 200, 2: D34N-A1,D34N-A2, dung phieu | 200, 2: D34N-A1,D34N-A2, dungPhieu=True |
| D2.dinh-ky-khi-dang-hu | DAT | 409 TRANG_THAI_KHONG_HOP_LE | 409 TRANG_THAI_KHONG_HOP_LE |
| D3.tiep-nhan-A1 | DAT | 201, ho so mo, dung phieu | 201, ketQua= |
| D3.tiep-nhan-A2 | DAT | 201, ho so mo, dung phieu | 201, ketQua= |
| D4.roi-danh-sach-cho | DAT | 200, tongSo=0 | 200, 0 |
| D4.khong-nhan-doi | DAT | 409 TRANG_THAI_KHONG_HOP_LE | 409 TRANG_THAI_KHONG_HOP_LE |
| D4.tim-lai-A1-bang-sql | DAT | 01a28175-0465-7451-a0d5-3339663a06fb | 01a28175-0465-7451-a0d5-3339663a06fb |
| D4.tim-lai-A2-bang-sql | DAT | 01a28175-0cd4-71f8-8b9f-a4a9b9f01ae6 | 01a28175-0cd4-71f8-8b9f-a4a9b9f01ae6 |
| D5.ngay-som-bi-tu-choi | DAT | 400 DU_LIEU_KHONG_HOP_LE | 400 DU_LIEU_KHONG_HOP_LE |
| D6.hoan-thanh-A1 | DAT | 200 DUA_VE_SAN_SANG, co ngayHoanThanh | 200 DUA_VE_SAN_SANG |
| D6.kha-dung-tang | DAT | 1 | 1 |
| D6.khong-hoan-thanh-hai-lan | DAT | 409 TRANG_THAI_KHONG_HOP_LE | 409 TRANG_THAI_KHONG_HOP_LE |
| E1.de-xuat-thanh-ly | DAT | 200 DE_XUAT_THANH_LY | 200 DE_XUAT_THANH_LY |
| E1.kha-dung-khong-tang | DAT | 1 (chi A1) | 1 |
| E2.cho-quyet-dinh | DAT | 200, chi D34N-A2, dung maBaoTri, 8000000 | 200, 1 dong |
| E3.lap-quyet-dinh | DAT | 201, QD-*, 1 thiet bi D34N-A2 | 201 QD-261217-000006 |
| E4.kha-dung-khong-tang | DAT | 1 | 1 |
| E4.het-cho-quyet-dinh | DAT | 0 dong D34N-A2 | 0 |
| E4.khong-thanh-ly-hai-lan | DAT | 409 TRANG_THAI_KHONG_HOP_LE | 409 TRANG_THAI_KHONG_HOP_LE |
| E4.khong-tiep-nhan-sau-thanh-ly | DAT | 409 TRANG_THAI_KHONG_HOP_LE | 409 TRANG_THAI_KHONG_HOP_LE |
| F2.anh-ban-dau | DAT | 200, co noi dung | 200 image/jpeg 691 |
| F2.anh-khi-tra | DAT | 200, co noi dung | 200 image/jpeg 691 |
| F2.anh-thiet-bi | DAT | DA_THANH_LY, 1 anh, 200 | DA_THANH_LY, 1 anh, 200 |
| J.ngung-A1 | DAT | 200/204 | 200 |
| J.ngung-loai | DAT | 200/204 | 200 |
| J.khoa-nv | DAT | 200/204 | 200 |

### Đối chiếu lịch sử và nhật ký (Phần F1 & F3)

- **F1.1 (`danh_muc.thiet_bi` trước Phần J):** `D34N-A1|SAN_SANG|false`, `D34N-A2|DA_THANH_LY|false`.
- **F1.2 (`bao_tri.bao_tri_sua_chua`):** `D34N-A1|BAO_TRI_DINH_KY|DUA_VE_SAN_SANG|`, `D34N-A1|SUA_CHUA|DUA_VE_SAN_SANG|PM-261217-000040`, `D34N-A2|SUA_CHUA|DE_XUAT_THANH_LY|PM-261217-000040` (không còn hồ sơ mở).
- **F1.3 (`muon_tra.chi_tiet_phieu_muon`):** `D34N-A1|HU_HONG|PM-261217-000040`, `D34N-A2|HU_HONG|PM-261217-000040`.
- **F1.4 (`danh_muc.lich_su_gia_tri`):** `D34N-A1|1|8000000`, `D34N-A2|1|8000000`.
- **F1.5 (`bao_tri.chi_tiet_thanh_ly`):** `QD-261217-000006|2026-12-17|D34N-A2` (1 dòng, không sinh trùng khi lập lại lần hai).
- **F1.6 (`vi_pham.vi_pham` của `D33N0001`):** `0` (bằng `n0`).
- **F2 (`luu_tru.anh_tai_len` cho `D34N-A2`):** `CHI_TIET_PHIEU_MUON|BAN_DAU|1`, `CHI_TIET_PHIEU_MUON|KHI_TRA|1`, `THIET_BI|THIET_BI|1`.
- **F3 (`nhat_ky.nhat_ky_he_thong`):** `bao_tri.bao_tri_sua_chua` (`THEM: 2`, `SUA: 2`), `bao_tri.quyet_dinh_thanh_ly` (`THEM: 1`), `danh_muc.thiet_bi` (`THEM: 2`, `SUA: 8`).

## 4. G3

- **Phía BE:** Hồ sơ mở còn nguyên sau "tải lại", không bị nhân đôi khi tiếp nhận lại (`409`), rời khỏi danh sách chờ tiếp nhận (`tongSo = 0`), và hoàn thành được khi truyền đúng `maBaoTri` tìm từ DB.
- **Phía client:** **Chưa** tự tìm lại được hồ sơ mở vì chưa có `GET /api/v1/quay/bao-tri/dang-mo` (đã chốt làm ở **D36-N**, `K-142`). **UC-11 chưa trọn vẹn ở RC30.**

## 5. Sáu báo cáo

### G1 — So sánh 48 phép kiểm (API Live vs SQL chỉ đọc trên Supabase #2, ngày `2026-12-17`)

**Tổng kết:** `Tong: 48 phep kiem, 0 khong dat.` (lần chạy trước lúc `20:36` ngày `16/12/2026` trên dữ liệu nền cũng đạt `48/48`).

| Báo cáo | V0 (toàn bộ) API / SQL | V1 (2026-12-17) API / SQL | V2 (2030-01-01..31) API / SQL | Định dạng (`json`, `csv`, `xlsx`) |
|---|---|---|---|---|
| `tinh-trang-kho` | `30 / 30` | — | — | 3/3 `DAT` |
| `qua-han` | `0 / 0` | `0 / 0` | `0 / 0` | 9/9 `DAT` |
| `hu-hong-mat` | `16 / 16` | `2 / 2` | `0 / 0` | 9/9 `DAT` |
| `tan-suat-muon` | `20 / 20` | `1 / 1` | `0 / 0` | 9/9 `DAT` |
| `vi-pham-sinh-vien` | `16 / 16` | `0 / 0` | `0 / 0` | 9/9 `DAT` |
| `bao-tri-thanh-ly` | `16 / 16` | `4 / 4` | `0 / 0` | 9/9 `DAT` |

### G2 — Kỳ vọng độc lập cho dữ liệu `D34N-*` (7/7 `DAT`)

- `G2.kho`: `1` dòng `D34N-PHONG` (`soSanSang = 1`, `soDaThanhLy = 1`, `tong = 2`) — `DAT`.
- `G2.hu-hong`: `2` dòng `HU_HONG` đúng `PM-261217-000040`, `D33N0001`, `maBienBan = null`, có `ngayGioTraThucTe` — `DAT`.
- `G2.tan-suat`: `1` dòng `D34N-LOAI` (`soLuotMuon = 2`, `soPhieuMuon = 1`) — `DAT`.
- `G2.bao-tri-sua-chua`: `2` dòng `SUA_CHUA` đã hoàn thành (`D34N-A1:DUA_VE_SAN_SANG`, `D34N-A2:DE_XUAT_THANH_LY`), cộng `1` dòng `BAO_TRI_DINH_KY` đã đóng từ bước khôi phục `D34N-A1` — `DAT`.
- `G2.thanh-ly`: `1` dòng `THANH_LY` của `D34N-A2` với `QD-261217-000006` — `DAT`.
- `G2.vi-pham-khong-co-sv`: `0` dòng cho `D33N0001` — `DAT`.
- `G2.qua-han-khong-co`: `0` dòng cho `D34N-*` — `DAT`.

## 6. Quan sát ngoài phạm vi

- **`O-D34T-02`:** `POST /api/v1/quay/bao-tri/{ma}/hoan-thanh` khi `ngayHoanThanh < ngayLap` trả `400 DU_LIEU_KHONG_HOP_LE` không kèm `errors` (hợp đồng `ValidationProblemDetails` không bắt buộc `errors` cho lỗi nghiệp vụ) — chuyển nhóm quyết định.
- **`O-D34N-01`:** Sau khi `D34N-A2` hoàn thành bảo trì với `DE_XUAT_THANH_LY` (hồ sơ đã đóng, chưa lập quyết định thanh lý), `GET /api/v1/quay/bao-tri/cho-tiep-nhan-sua-chua` trả về `1` dòng là `D34N-A2` (đúng theo chữ hợp đồng `openapi.yaml`, nhưng dễ gây hiểu nhầm trên UI là đang chờ tiếp nhận sửa chữa) — chuyển nhóm quyết định.
- **Khác biệt tham số chạy script UAT:** Bước B1 của hướng dẫn dùng `QT` tải ảnh `BAN_DAU`/`KHI_TRA` nhưng API kiểm tra đúng quyền sở hữu người tải ảnh nên phải tải bằng `NV`; bước C3 trả `HU_HONG` cần truyền `maKhungPhat`.
- **Giới hạn môi trường test:** Oracle SQL đối chiếu trên Supabase #2; hồi quy cô lập chạy trên DB Test dùng chung.

## 7. Lỗi đã tái hiện và xử lý

Không tái hiện lỗi nào trong module `BaoTri` hoặc `BaoCao` trên API Live (không phát sinh Commit 1).

## 8. Hồi quy cô lập (Phần I)

- `dotnet format --verify-no-changes --no-restore`: đạt (`0` lệch).
- `dotnet build QuanLyMuonTra.sln -c Release`: thành công (`0 Warning(s), 0 Error(s)`).
- `dotnet test tests\QuanLyMuonTra.UnitTests -c Release --no-build`: `Passed: 638, Failed: 0, Skipped: 0, Total: 638`.
- `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "..."` (12 lớp kiểm thử `BaoTri`/`BaoCao`): `Passed: 66, Failed: 1, Skipped: 1, Total: 68`.
  - `Skipped: 1`: `D26NDoXuatBaoCaoCsdlTests.NFR03_D26N_DoThoiGianVaBoNhoXuatMuoiTamDauRa`.
  - `Failed: 1`: `BaoCaoHttpTests.UC16_Http_MuoiTamDauRa_DungKieuNoiDungTenTepVaKhopHandlerTrenCungCsdl` — lệch dữ liệu giữa kỳ vọng (`D21-V`) và thực tế (`D28K`/`D28N`) do dữ liệu dùng chung trên DB Test, không phải lỗi nghiệp vụ (trên Live + Supabase #2 đạt `48/48`).

## 9. Bị chặn / chưa kiểm chứng

| Nội dung | Trạng thái | Lý do / điều kiện |
|---|---|---|
| UC-11 phía client (tìm lại hồ sơ mở sau tải lại trang) | **BLOCKED** | Chưa có `GET /api/v1/quay/bao-tri/dang-mo` (`K-142`, làm ở **D36-N**). |
| Ca `E2E4` qua giao diện web/Android | Ngoài phạm vi D34-N | Thuộc `D34-T` / `D34-L`. |
| FIFO cấp lượt sau hoàn thành bảo trì | Ngoài phạm vi D34-N | Thuộc `D32-N` và `D34-V`. |

## 10. Bằng chứng

- Toàn bộ nhật ký thô, kết quả ca (`ket-qua-ca.csv`), kết quả so sánh (`bao-cao/ket-qua-so-sanh.csv`), 54 tệp xuất báo cáo (`json`/`csv`/`xlsx`), và kết quả SQL oracle (`oracle.*.txt`) lưu ngoài repo tại `%TEMP%\d34n\` (không chứa mật khẩu/token/chuỗi kết nối).

## 11. Chốt ngày 34 và dependencies ngày 35

- **Giờ thực tế:** ~1 giờ 15 phút (chia 2 phiên: tối 16/12 chuẩn bị + G1 nền + build/unit test; sáng 17/12 chạy trọn bộ B–G, J, IntegrationTests và hoàn thiện bàn giao).
- **Kết luận E2E4:** **BLOCKED** (ca bắt buộc tải lại hồ sơ bảo trì đang mở bị chặn bởi `G3`/`K-142` đến D36-N; các ca kiểm chứng phía BE và ảnh đều `DAT`).
- **Build/test evidence:** `format` đạt, `Release build` 0 cảnh báo/0 lỗi, `UnitTests` `638/638 Passed`, `G1` `48/48 DAT`, `G2` `7/7 DAT`, phần BE của `E2E4` & ảnh `DAT` (kết luận chung `E2E4 BLOCKED`).
- **Dependencies ngày 35 (D35-N):** Giữ nguyên candidate Live hiện tại; **G3** (`GET /quay/bao-tri/dang-mo`) vẫn `OPEN` đến **D36-N**; chờ nhóm chốt 2 quan sát `O-D34N-01` và `O-D34T-02` nếu cần đưa vào đợt hoàn thiện sau UAT.
