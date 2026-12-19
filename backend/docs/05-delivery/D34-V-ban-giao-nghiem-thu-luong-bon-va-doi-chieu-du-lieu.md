# D34-V — Bàn giao nghiệm thu luồng bốn và đối chiếu dữ liệu

Người lập: Nguyễn Đại Vương · Ngày: 16/12/2026 · Giờ thực tế: 08:05–08:24 (+07) · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Đã làm: Gate 0, dựng dữ liệu namespace `D34V` qua API quản trị, chạy E2E-4 phần V qua API trên Render Live (bảo trì định kỳ, đăng ký chờ, đề xuất thanh lý không cấp lượt, hoàn thành về sẵn sàng cấp lượt cùng giao dịch, từ chối thanh lý thiết bị đang giữ chỗ, quyết định thanh lý `QD-261216-000005`, nhận lượt `DK-261216-000024`, giao `PM-261216-000038` và trả `NGUYEN_VEN`), đối chiếu SQL chỉ đọc trên Supabase #2 (`kiem-chung.sql`), đối chiếu sáu báo cáo bằng SQL độc lập, chạy hồi quy tự động phần `MuonTra`, khả dụng, bảo trì/thanh lý và báo cáo liên quan trên DB test.
- Không đổi: mã production, `openapi.yaml`, `schema.sql`, migration, `Program.cs`, `render.yaml`, `frontend/`.
- Không nhận sở hữu: SinhVien, DanhMuc, QuyDinh, BaoTri, BaoCao, ViPham.
- Nhánh: `feature/flow-four-acceptance-and-data-reconciliation` (tách từ `origin/develop` tại `4c11a76b8b06a2f2f9804feab80a68b5dc2a62ec`).

## 2. Bản ứng viên và môi trường
| Mục | Giá trị |
|---|---|
| Commit đã kiểm | `4c11a76b8b06a2f2f9804feab80a68b5dc2a62ec` |
| Quan hệ với `SHA_RC30` | `git merge-base --is-ancestor 87a83679271340472ee0b45abd233b61f53608dc HEAD` = `0`; `git diff --stat` trên `backend/src`, `backend/docs/03-database`, `backend/docs/04-api` trống |
| API Render (deploy id, nguồn xác nhận) | `https://quan-ly-muon-tra-api.onrender.com`, deploy `dep-dcfn3mq9lscs739gqoj0`, commit `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` (`SHA_RC30` `87a83679271340472ee0b45abd233b61f53608dc`, 0 thay đổi runtime C#), `Scheduler__Bat=true`, `Email__Provider=Log` (Khôi xác nhận) |
| DB | Supabase #2 (UAT); Supabase #1 (test tự động) |
| Hash `schema.sql` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| Giờ quầy / giữ chỗ / ân hạn | `07:00:00`–`17:00:00` / giữ chỗ `30` phút / ân hạn `15` phút / khóa `3` ngày |
| Android | BLOCKED — D30-L (Gate RC30 Android chưa đạt) |
| Web | BLOCKED — D30-T (D34-T chạy cục bộ với backend cục bộ + DB test, không phải Render/Supabase #2) |
| .NET SDK / Công cụ | `.NET SDK 9.0.321`, `psql (PostgreSQL) 17.12`, `curl 8.13.0` |

## 3. Cổng đầu bài (G0.1–G0.10)
| Gate | Điều kiện | Kết quả | Ghi chú |
|---|---|---|---|
| G0.1 | Nhánh/RC30/hash | Đạt | `HEAD = 4c11a76b`, `merge-base = 0`, `diff = 0`, hash `schema.sql` khớp |
| G0.2 | `/health` 200, `/health/ready` 200, `/auth/toi` 401 | Đạt | `200`, `200`, `401` |
| G0.3 | Render Live = deploy/commit Khôi xác nhận | Đạt | `dep-dcfn3mq9lscs739gqoj0`, `782216fa...` |
| G0.4 | K-136 trả 0 dòng | Đạt | Truy vấn chỉ đọc trên Supabase #2 trả `0` nhóm thiếu quy định chung |
| G0.5 | Đọc tham số hệ thống (QT) | Đạt | `HTTP 200`; `gioMoCua=07:00:00`, `gioDongCua=17:00:00`, `thoiGianGiuChoPhut=30`, `anHanPhut=15`, `soNgayKhoa=3` |
| G0.6 | Giờ VN trong khung chạy | Đạt | Bắt đầu P2 lúc `08:06` (+07), còn `533` phút trước `17:00:00` |
| G0.7 | Namespace `D34V` sạch | Đạt | `phong\|loai\|thiet_bi\|nv = 0\|0\|0\|0` trước khi dựng |
| G0.8 | `D34V-SV-CHO` đăng nhập 200, `DAI_HOC`, `BINH_THUONG` | Đạt | `HTTP 200`, `maNhom=DAI_HOC`, `trangThaiQuyenMuon=BINH_THUONG` |
| G0.9 | Android RC30 | BLOCKED | Theo D30-L / D31-V–D33-V |
| G0.10 | Web RC30 | BLOCKED | Theo D30-T (bản D34-T chạy cục bộ, không phải Render/Supabase #2) |

## 4. Kết quả E2E-4 (namespace `D34V`)
Dữ liệu đầu vào dựng qua API quản trị (`p1-dung-du-lieu.ps1`, `PASS=10 FAIL=0`):
- Phòng: `D34V-PHONG-1` (`01a27c62-27eb-7d7c-a348-3b9d24ff3e59`).
- Loại: `D34V-LOAI-1` (`01a27c62-2ddb-7d7d-8a09-a71af614ebb3`), chu kỳ bảo trì `30`, phí trễ `50.000` VNĐ/ngày.
- Thiết bị: `D34V-TB-BAOTRI` (giá trị `5.000.000`), `D34V-TB-THANHLY` (giá trị `3.000.000`).
- Nhân viên: `nvd34v` (`01a27c62-4739-7203-8319-d31485aa23ad`, cấp quyền phòng `D34V-PHONG-1`).
- Sinh viên: `D34V-SV-CHO` (`DAI_HOC`, `BINH_THUONG`, Khôi tạo trên Supabase #2).
- Chứng từ phát sinh: `maBaoTri1 = 01a27c62-ada0-77dc-b3b6-4fa0edb17d76` (`D34V-TB-BAOTRI`), `maBaoTri2 = 01a27c62-c0ff-78f4-a0da-78c13f97b3d6` (`D34V-TB-THANHLY`), `maDangKy = DK-261216-000024`, `maQuyetDinh = QD-261216-000005`, `maPhieu = PM-261216-000038`.

| Bước | Kênh | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|---|
| P1 (`P1.1–P1.8`) | API QT/SV/NV + SQL | Tạo phòng, loại, 2 TB `SAN_SANG`, NV `nvd34v` + quyền phòng; khả dụng `= 2` ở 3 nguồn | `PASS=10 FAIL=0`; khả dụng SV/NV/SQL `= 2` | PASS |
| P2-A (`A1–A3`) | API SV/NV + SQL | 2 TB `SAN_SANG`, khả dụng `= 2`, lịch sử giá trị `D34V-TB-THANHLY` trước `= 1` | `A1–A2` PASS; `A3 = 1` | PASS |
| P2-B (`B1–B8`) | API NV/SV + SQL | Lập bảo trì định kỳ cho cả 2 TB; khả dụng `1 -> 0`; lập lần 2 `409 TRANG_THAI_KHONG_HOP_LE`; 2 hồ sơ mở; không nằm trong chờ tiếp nhận | `B1–B8` đều PASS (`maBaoTri1`, `maBaoTri2`, khả dụng `1` rồi `0`) | PASS |
| P2-C (`C1–C3`) | API SV/NV | `D34V-SV-CHO` đăng ký chờ (`201`, `DANG_CHO`, stt `1`); NV thấy `tongSo=1` | `C1–C3` đều PASS (`DK-261216-000024`, `DANG_CHO`, stt `1`) | PASS |
| P2-D (`D1–D6`) | API NV/SV/QT | Hoàn thành `maBaoTri2` với `DE_XUAT_THANH_LY` (`200`): TB giữ `DANG_BAO_TRI_SUA_CHUA`, không cấp lượt (`DANG_CHO` stt `1`), khả dụng `= 0`, vào danh sách chờ quyết định (`3.000.000`), hoàn thành lại `409` | `D1–D6` đều PASS; ghi nhận quan sát Q6: `True` | PASS |
| P2-E (`E1–E9`) | API NV/SV/QT + SQL | Hoàn thành `maBaoTri1` với `DUA_VE_SAN_SANG`: TB về `SAN_SANG`, cấp lượt cùng giao dịch (`DA_THONG_BAO`, hạn giữ `29.9` phút ≈ `30`), khả dụng `= 0`, `1` thông báo SV + `2` dòng outbox `GIU_CHO`; hoàn thành lại `409` | `E1–E9` đều PASS; outbox `2:EMAIL=CHO_GUI,UNG_DUNG=DA_GUI`; hạn giữ UTC `2026-12-16T01:36:44.136802+00:00` | PASS |
| P2-F (`F1–F8`) | API QT/SV/NV + SQL | Thanh lý `D34V-TB-BAOTRI` đang giữ chỗ bị `409 SO_LUONG_KHA_DUNG_THAY_DOI`; thanh lý `D34V-TB-THANHLY` (`201`, `QD-261216-000005`), `DA_THANH_LY`, khả dụng `= 0`, thanh lý lại `409`, hết nằm trong chờ quyết định | `F1–F8` đều PASS (`QD-261216-000005`) | PASS |
| P2-G (`G1–G4`) | API QT + SQL | Không mất lịch sử giá trị (`1 -> 1`), đủ `2:2` hồ sơ bảo trì hoàn thành, đọc lại TB `DA_THANH_LY` (`3.000.000`), nhật ký `SUA >= 2` (`2`) | `G1–G4` đều PASS (`PASS=52 FAIL=0` toàn P2) | PASS |
| P3 (`H0–H19`) | API NV/SV/QT + SQL | Quét thẻ trước giao `0` đang mượn; kiểm tra nguồn `DANG_KY_CHO` + giao `PM-261216-000038` (`201`, `DANG_MUON`, `phi_tre_moi_ngay=50000`, `DA_NHAN`); quét thẻ `1 = sqlA = sqlB`; SV xem phiếu `200`; trả `NGUYEN_VEN` (`200`, `DA_TRA`, `SAN_SANG`, khả dụng `= 1`, quét thẻ `0`, `0` vi phạm, outbox giữ `2` dòng) | `H0–H19` đều PASS (`PASS=24 FAIL=0`) | PASS |

## 5. Đối chiếu SQL (chỉ đọc)
Chạy `kiem-chung.sql` trên Supabase #2 (lưu tại `backend\TestResults\D34V\ket-qua-sql.txt`):

| Truy vấn | Kỳ vọng | Thực tế |
|---|---|---|
| 1. Thiết bị `D34V` | `D34V-TB-BAOTRI` `SAN_SANG`, `D34V-TB-THANHLY` `DA_THANH_LY` (`ngung_su_dung=f`) | Khớp (`2` dòng) |
| 2. Hồ sơ bảo trì | `2` bản ghi `BAO_TRI_DINH_KY`, đều đã hoàn thành (`DUA_VE_SAN_SANG`, `DE_XUAT_THANH_LY`) | Khớp (`2` dòng) |
| 3. Quyết định thanh lý | `QD-261216-000005`, `D34V-TB-THANHLY`, `2026-12-16` | Khớp (`1` dòng) |
| 4. Thiết bị > 1 hồ sơ bảo trì mở | `0` dòng | `0` dòng |
| 5. `DA_THANH_LY` thiếu chi tiết (lọc `D34V`) | `0` dòng | `0` dòng |
| 6. Đăng ký chờ | `DK-261216-000024`, `D34V-SV-CHO`, `DA_NHAN` | Khớp (`1` dòng) |
| 7. Phiếu mượn và chi tiết | `PM-261216-000038`, `DA_TRA`, `DK-261216-000024`, `D34V-TB-BAOTRI`, `phi_tre_moi_ngay=50000`, `NGUYEN_VEN` | Khớp (`1` dòng) |
| 8. Thiết bị > 1 chi tiết chưa trả (`D34V`) | `0` dòng | `0` dòng |
| 9. Lịch sử giá trị | `D34V-TB-BAOTRI: 1`, `D34V-TB-THANHLY: 1` | Khớp (`2` dòng) |
| 10. Thông báo `GIU_CHO` | `GIU_CHO:DK-261216-000024` gồm `EMAIL=DA_GUI`, `UNG_DUNG=DA_GUI` | Khớp (`2` dòng) |
| 11. Vi phạm của `D34V-SV-CHO` | `0` dòng | `0` dòng |
| 12. Nhật ký hệ thống `D34V-TB-%` | `D34V-TB-BAOTRI` (`SUA=4`, `THEM=1`), `D34V-TB-THANHLY` (`SUA=2`, `THEM=1`) | Khớp (`4` nhóm) |

## 6. Đối chiếu sáu báo cáo
Chạy `p4-doi-chieu-bao-cao.ps1` (`PASS=17 FAIL=0`) và `p4-bo-sung-3-bao-cao.ps1` (`PASS=9 FAIL=0`) trên Render Live + đối chiếu SQL độc lập trên Supabase #2:

| Mã kiểm | Báo cáo / Kiểm tra | API | SQL độc lập | Kết quả |
|---|---|---|---|---|
| `R1.0–R1.3` | `tinh-trang-kho` (`D34V-PHONG-1`, `D34V-LOAI-1`) | `1` dòng; `1\|0\|0\|1\|0\|2` | `1\|0\|0\|1\|0\|2` | PASS |
| `R2.0–R2.2` | `bao-tri-thanh-ly` (`BAO_TRI`, hôm nay) | `2\|1\|1` (`BAO_TRI_DINH_KY`, đã hoàn thành) | `2\|1\|1` | PASS |
| `R2.3–R2.4` | `bao-tri-thanh-ly` (`THANH_LY`, hôm nay) | `1\|QD-261216-000005` (`D34V-TB-THANHLY`, `2026-12-16`) | `1\|QD-261216-000005` | PASS |
| `R2.5–R2.7` | Lọc ngày (`tuNgay` mai, `denNgay` qua, `denNgay < tuNgay`) | Không có dòng `D34V`; `400 DU_LIEU_KHONG_HOP_LE` | — | PASS |
| `R3.0–R3.1` | `tan-suat-muon` (`D34V-LOAI-1`, hôm nay) | `1` dòng; `1\|1` | `1\|1` | PASS |
| `R4.1.0–R4.1.2` | `qua-han` (`D34V` / toàn cục) | `D34V: 0` / toàn cục: `0` | `D34V: 0` / toàn cục: `0` | PASS |
| `R4.2.0–R4.2.2` | `hu-hong-mat` (`D34V` / toàn cục) | `D34V: 0` / toàn cục: `14` | `D34V: 0` / toàn cục: `14` | PASS |
| `R4.3.0–R4.3.2` | `vi-pham-sinh-vien` (`D34V` / toàn cục: `soSv\|tongViPham`) | `D34V: 0\|0` / toàn cục: `16\|24` | `D34V: 0\|0` / toàn cục: `16\|24` | PASS |

## 7. Hồi quy tự động
Chạy trên DB test (Supabase #1, đồng hồ giả — không tính là kiểm chứng trên bản triển khai):

| Lệnh | Passed | Failed | Skipped | Ghi chú |
|---|---|---|---|---|
| `dotnet format --verify-no-changes --no-restore` | — | — | — | Exit `0` |
| `dotnet build -c Release --no-restore` | — | — | — | `0 Warning(s)`, `0 Error(s)` |
| `dotnet test tests\QuanLyMuonTra.UnitTests -c Release --no-build --filter "FullyQualifiedName~QuanLyMuonTra.UnitTests.MuonTra"` | `221` | `0` | `0` | `d34v-unit.trx` (`590 ms`) |
| `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~HoanThanhBaoTri\|FullyQualifiedName~LapQuyetDinhThanhLy\|FullyQualifiedName~DsChoQuyetDinhThanhLy\|FullyQualifiedName~TiepNhanSuaChua\|FullyQualifiedName~FifoService\|FullyQualifiedName~KhaDungVaKhoa\|FullyQualifiedName~D22VBonCapBatBuoc\|FullyQualifiedName~D22VCaBoSung\|FullyQualifiedName~D22VDoiPhongLoai\|FullyQualifiedName~ViTriSanSang\|FullyQualifiedName~PhieuMuonReader\|FullyQualifiedName~HoSoSinhVienEndToEnd\|FullyQualifiedName~BaoCaoTinhTrangKho\|FullyQualifiedName~BaoCaoBaoTriThanhLy"` | `86` | `0` | `0` | `d34v-integration.trx` (`13 m 33 s`) |

## 8. Lỗi và sửa
- Không phát hiện lỗi P0/P1 mới trong luồng D34-V; toàn bộ kiểm chứng API + SQL + hồi quy tự động đều PASS (`0` lỗi cần sửa ở `MuonTra`), nên không có commit `fix`.

## 9. Chưa kiểm chứng / BLOCKED / OPEN
- G3 `GET /api/v1/quay/bao-tri/dang-mo` chưa có (`K-142`, xếp lịch D36): chưa kiểm tải lại hồ sơ bảo trì mở.
- Android RC30 (`D30-L` / D31-V–D33-V) và Web RC30 (`D30-T` / `D34-T` chạy cục bộ): BLOCKED đối với môi trường Render Live + Supabase #2; xem lại lịch sử chỉ kiểm qua API tương đương.
- Email thật (`Email__Provider=Log`, `K-146`): chưa kiểm thư đến, chỉ kiểm dòng outbox (`EMAIL=DA_GUI`, `UNG_DUNG=DA_GUI`).
- Lỗi mở từ các ngày trước (ngoài phạm vi D34-V): `OPEN-D32V` `O2 · BR-36` (Vương, xếp sửa D36-V) và `P1 · Ca P8 · BR-60` (`ViPham`, Khôi).
- Quan sát `Q6`: `D34V-TB-THANHLY` sau khi hoàn thành bảo trì với kết quả `DE_XUAT_THANH_LY` vẫn xuất hiện trong `GET /api/v1/quay/bao-tri/cho-tiep-nhan-sua-chua` (`True`) trước khi lập quyết định thanh lý. Hợp đồng chưa nêu rõ hành vi mong muốn; ghi nhận để Lợi quyết định.

## 10. Chốt ngày 34
| Mục | Ghi |
|---|---|
| Giờ thực tế | 08:05–08:24 (+07) |
| PR / CI / review | PR #204 (`feature/flow-four-acceptance-and-data-reconciliation` -> `develop`), đã bổ sung đối chiếu SQL độc lập cho 3 báo cáo `qua-han`, `hu-hong-mat`, `vi-pham-sinh-vien` theo review P1 của Khôi |
| Build/test evidence | `backend\TestResults\D34V\` (`nhat-ky-chay.txt`, `ket-qua-sql.txt`, `du-lieu.json`, `d34v-unit.trx`, `d34v-integration.trx` — cục bộ, không đưa vào Git) |
| BLOCKED | G3 `bao-tri/dang-mo` (K-142), Android RC30 (D30-L), Web RC30 (D30-T), Email thật (K-146) |
| Dependencies D35-V | Kết quả D34-V (tài liệu này) và D30-K; hiện không có lỗi chặn từ D34-V ảnh hưởng ma trận NFR-06 ở D35-V (cần lưu ý hai lỗi mở từ trước: `O2 · BR-36` và `P1 · BR-60`) |
