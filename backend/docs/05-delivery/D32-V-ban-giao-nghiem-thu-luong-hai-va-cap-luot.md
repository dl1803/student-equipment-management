# D32-V — Bàn giao nghiệm thu luồng hai và sửa cấp lượt

Người lập: Nguyễn Đại Vương · Ngày: 14/12/2026 · Giờ thực tế: 09:12–12:25 (+07) · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Đã làm: Gate 0 (G0.1–G0.10), dựng dữ liệu namespace `D32V` qua API quản trị, chạy E2E-2 qua API (Pha A–I, 147/147 PASS), đối chiếu SQL chỉ đọc trên Supabase #2, chạy hồi quy tự động Unit/Integration MuonTra và bổ sung test `D32VHaiPhongHaiLoaiTests` (2/2 PASS).
- Không đổi: mã production (`backend/src`), `openapi.yaml`, `schema.sql`, migration, `Program.cs`, `render.yaml`, `frontend/`.
- Không nhận sở hữu: SinhVien, DanhMuc, QuyDinh, BaoTri, BaoCao, ViPham.
- Nhánh: `feature/flow-two-acceptance-and-queue-grant-fix` (tách từ `origin/develop` tại `08933d74c2808b18c0e3eb8241b360f5e2ff29d2`).

## 2. Bản ứng viên và môi trường
| Mục | Giá trị |
|---|---|
| Commit đã kiểm (`git rev-parse HEAD`) | `89d3acef2233ebc39e6e7987826110a23b5d8de6` |
| Quan hệ với `SHA_RC30` `87a83679271340472ee0b45abd233b61f53608dc` | `merge-base --is-ancestor` = `0`; `git diff --stat ... -- backend/src backend/docs/03-database backend/docs/04-api` trống (0 thay đổi) |
| API Render (deploy id, nguồn xác nhận) | `dep-dcfn3mq9lscs739gqoj0` (commit `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca`, Khôi xác nhận `Scheduler__Bat=true`, `Email__Provider=Log`) |
| DB | Supabase #2 (UAT); Supabase #1 (test tự động) |
| Hash `schema.sql` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` |
| Giờ quầy / giữ chỗ / ân hạn | `07:00:00`–`17:00:00` / `30` phút / `15` phút |
| Android (build, nguồn) | BLOCKED — `D30-L`: Gate RC30 Android KHÔNG ĐẠT |
| Web (build, nguồn) | BLOCKED — `D30-T`: CHƯA KÝ HOÀN THÀNH |
| .NET SDK | `9.0.321` |

## 3. Cổng đầu bài (G0.1–G0.10)
| Điều kiện | Trạng thái | Ghi chú thực tế |
|---|---|---|
| G0.1 Nhánh/RC30/hash | ĐẠT | `merge-base` = `0`, `git diff` trống, hash `schema.sql` khớp |
| G0.2 Smoke | ĐẠT | `/health` 200, `/health/ready` 200, `/api/v1/auth/toi` 401; lệch đồng hồ `-0.9s`..`-1.1s` |
| G0.3 Render Live | ĐẠT | Khôi xác nhận `dep-dcfn3mq9lscs739gqoj0` (`782216fa...`), không deploy/đổi cấu hình trong lúc chạy |
| G0.4 K-136 | ĐẠT | Truy vấn chỉ đọc trên Supabase #2 trả về `0` dòng |
| G0.5 Tham số | ĐẠT | `gioMoCua=07:00:00`, `gioDongCua=17:00:00`, `thoiGianGiuChoPhut=30`, `anHanPhut=15` |
| G0.6 Giờ VN | ĐẠT | Bắt đầu 09:12, chạy Phần 4 lúc 11:46 (trước mốc 13:30) |
| G0.7 Namespace `D32V` sạch | ĐẠT | Cả 6 bảng đều `0` dòng trước Phần 3; dựng xong 2 phòng, 2 loại, 4 TB, 1 NV (`nvd32v`) |
| G0.8 8 SV `D32V` | ĐẠT | Khôi tạo 8 SV nhóm `DAI_HOC`; cả 8 đăng nhập `200`, `/sv/toi` `BINH_THUONG` |
| G0.9 Android RC30 | BLOCKED | Theo `D30-L` (Gate RC30 Android KHÔNG ĐẠT) |
| G0.10 Web RC30 | BLOCKED | Theo `D30-T` (Web RC30 CHƯA KÝ HOÀN THÀNH) |

## 4. Kết quả E2E-2 (namespace `D32V`)
Tổng hợp từ `backend\TestResults\D32V\ket-qua.txt` và `nhat-ky-chay.txt`: **147/147 PASS, 0 FAIL**.

| Pha | Kênh | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|---|
| Phần 3 (Dựng dữ liệu) | API QT + SV | Tạo 2 phòng, 2 loại, 4 TB, `nvd32v` quyền 2 phòng; 8 SV đăng nhập 200 | Tất cả 201/200; `/sv/toi` `D32V-SV-GIU-1` `BINH_THUONG` | PASS |
| Pha A (Trạng thái đầu) | API SV + NV | Khả dụng 1/1/1/1 → giao trực tiếp 4 TB (`PM-261214-000016..19`) → 0/0/0/0; 4 ĐK chờ (`DK-261214-000016..19`) STT 1,2,1,2 | Đúng 201, khả dụng và STT khớp | PASS |
| Pha B (Q11: đến nhận, từ chối, replay) | API SV + NV | `G1` trả `TB-11` → `CHO-1` `DA_THONG_BAO` (~30′); chặn mượn trực tiếp (409 `SO_LUONG_KHA_DUNG_THAY_DOI`); `CHO-1` nhận (`PM-261214-000020`) và trả → `CHO-2` `DA_THONG_BAO` → `CHO-2` rời (`DA_HUY`, 0 vi phạm, khả dụng 1); replay nhận/rời/chuyển lượt bị 409 `TRANG_THAI_KHONG_HOP_LE` | Đúng toàn bộ | PASS |
| Pha C (Q12: rời khi chờ, chuyển lượt) | API SV + NV | `G2` trả `TB-12` → `CHO-3` `DA_THONG_BAO`; `CHO-4` rời khi `DANG_CHO` (`DA_HUY`, không tiêu thụ giữ chỗ `CHO-3`); NV chuyển lượt `CHO-3` (`DA_HUY`, 0 vi phạm, khả dụng 1); replay bị 409 `TRANG_THAI_KHONG_HOP_LE` | Đúng toàn bộ | PASS |
| Pha D (Đặt 2 đồng hồ hết hạn) | API SV + NV | `GIU-1`, `GIU-2` ĐK Q21; `G3` trả `TB-21` → `GIU-1` `DA_THONG_BAO` (`han_g1 = 12:19:15`); `G4` trả `TB-22` → `GIU-3` gửi & duyệt YC `YC-261214-000009` (`han_yc = 12:19:34`); `GIU-4` ĐK Q22 STT 1 | Đúng toàn bộ (`DK-261214-000020..22`, `YC-261214-000009`) | PASS |
| Pha E (Ảnh chụp trước hạn) | API NV | Danh sách chờ và `kiem-tra-nguon` `DK-261214-000020`, `YC-261214-000009` `hopLe = true` | Đúng (`hopLe = True`) | PASS |
| Pha F (Hết hạn ĐK `GIU-1`, O1, replay) | API NV + SV | Sau `12:19:15`: F1 ghi nhận O1 (`12:19:28` `hopLe=True`); F2 giao DK cũ bị 409 `GIU_CHO_HET_HAN` (`12:19:30`), `kiem-tra-nguon` `hopLe=False`; F4 J4 chuyển `GIU-1` `HET_HAN` (sau 59s), 1 vi phạm `KHONG_DEN_NHAN`, `GIU-2` lên `DA_THONG_BAO` (`han=12:50:11`); F5 replay bị 409 `TRANG_THAI_KHONG_HOP_LE`, vẫn 1 vi phạm | Đúng toàn bộ | PASS |
| Pha F2 (Hết hạn YC `GIU-3`) | API NV + SV | Sau `12:19:34`: F6 giao YC cũ bị 409 `TRANG_THAI_KHONG_HOP_LE`; `YC-261214-000009` `HET_HAN`, 1 vi phạm `KHONG_DEN_NHAN`; `GIU-4` lên `DA_THONG_BAO` (`han=12:50:07`); F7 giao lại YC bị 409 | Đúng toàn bộ | PASS |
| Pha G & H (Nhận và trả hết) | API NV + SV | `GIU-2` (`PM-261214-000021`), `GIU-4` (`PM-261214-000022`) nhận đúng nguồn và trả `NGUYEN_VEN`; khả dụng 4 cặp về `1/1/1/1` | Đúng toàn bộ | PASS |
| Pha I (Chờ 2 nhịp J4) | API SV | Sau 150s: `GIU-1` đúng 1 vi phạm, `GIU-3` đúng 1 vi phạm, 6 SV còn lại `0` vi phạm | Đúng toàn bộ | PASS |

## 5. Đối chiếu SQL (chỉ đọc)
Chạy `backend\TestResults\D32V\kiem-chung.sql` trên Supabase #2 (`BEGIN READ ONLY ... ROLLBACK`):

| Nhóm kết quả | Kỳ vọng | Thực tế |
|---|---|---|
| `dang_ky_cho` | 7 dòng (`c1` `DA_NHAN`, `c2..c4` `DA_HUY`, `g1` `HET_HAN`, `g2` `DA_NHAN`, `g4` `DA_NHAN`) | Khớp 7/7 dòng |
| `phieu_yeu_cau_muon` | 1 dòng `YC-261214-000009` (`D32V-SV-GIU-3`) `HET_HAN` | Khớp 1/1 dòng |
| Khả dụng 4 cặp | `kha_dung = 1` cả 4 (`san_sang = 1`, giữ chỗ = 0) | Khớp 4/4 cặp (`1/1/1/1`) |
| Truy vấn STT lệch (HAVING) | 0 dòng | 0 dòng |
| Không phải `DANG_CHO` mà còn STT | 0 dòng | 0 dòng |
| `vi_pham` | 2 dòng `KHONG_DEN_NHAN` (`GIU-1` `DK-261214-000020`, `GIU-3` `YC-261214-000009`) | Khớp 2/2 dòng |
| Vi phạm trùng nguồn (HAVING) | 0 dòng | 0 dòng |
| `phieu_muon` + chi tiết | 7 phiếu (`PM-261214-000016..22`), tất cả `DA_TRA`, `NGUYEN_VEN` | Khớp 7/7 phiếu |
| Thiết bị có > 1 dòng mở | 0 dòng | 0 dòng |
| `thiet_bi` | 4 TB `SAN_SANG`, `ngung_su_dung = false` | Khớp 4/4 TB |
| `thong_bao` | 7 khóa (`DUYET:YC-261214-000009` + 6 khóa `GIU_CHO:DK-...`), mỗi khóa 2 dòng (`EMAIL:DA_GUI,UNG_DUNG:DA_GUI`) | Khớp 7/7 khóa (2 dòng/khóa) |
| `nhat_ky_he_thong` | `GHI_VI_PHAM_KHONG_DEN_NHAN`: 2 dòng, `he_thong = true` | Khớp 2 dòng, `he_thong = True` |

## 6. Hồi quy tự động
| Hạng mục | Lệnh | Passed / Failed / Skipped |
|---|---|---|
| Format & build | `dotnet format --verify-no-changes --no-restore; dotnet build -c Release --no-restore` | `0 Warning(s), 0 Error(s)` |
| Unit MuonTra | `dotnet test tests\QuanLyMuonTra.UnitTests -c Release --no-build --filter "FullyQualifiedName~QuanLyMuonTra.UnitTests.MuonTra" --logger "trx;LogFileName=d32v-unit.trx" --results-directory TestResults\D32V` | `221 / 0 / 0` |
| Integration FIFO/giữ chỗ | `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~FifoService|FullyQualifiedName~RoiDangKyCho|FullyQualifiedName~DanhSachChoQuay|FullyQualifiedName~DangKyCho|FullyQualifiedName~HetHanGiuCho|FullyQualifiedName~D21VTuongTranh|FullyQualifiedName~D22VBonCap|FullyQualifiedName~D24VDungScheduler|FullyQualifiedName~GhiViPhamKhongDenNhan|FullyQualifiedName~KhaDungVaKhoa|FullyQualifiedName~TichHopThatDuyetGiao" --logger "trx;LogFileName=d32v-integration.trx" --results-directory TestResults\D32V` | `114 / 0 / 0` |
| `D32VHaiPhongHaiLoaiTests` | `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~D32VHaiPhongHaiLoaiTests" --logger "trx;LogFileName=d32v-new-test.trx" --results-directory TestResults\D32V` | `2 / 0 / 0` |

## 7. Lỗi và sửa
| Mã / Nguồn | Mô tả lỗi trên RC30 | Owner | Trạng thái |
|---|---|---|---|
| Biên bản #194 · BR-36 (trước đây ghi nhận là O2) | Mất vi phạm `KHONG_DEN_NHAN` bắt buộc theo BR-36: sau khi quá `han_giu_cho` và trước khi `HetHanGiuChoJob` (J4) kịp quét, `RoiDangKyChoHandler` (`POST /api/v1/sv/dang-ky-cho/{ma}/roi`) và `ChuyenLuotDanhSachChoHandler` (`POST /api/v1/quay/danh-sach-cho/{ma}/chuyen-luot`) chỉ kiểm `TrangThai == DA_THONG_BAO` mà không kiểm `han_giu_cho <= now`, nên vẫn chuyển đăng ký sang `DA_HUY`. Khi J4 chạy sau đó sẽ bỏ qua đăng ký đã `DA_HUY`, làm mất vi phạm `KHONG_DEN_NHAN`. | MuonTra (Nguyễn Đại Vương) | OPEN trên RC30 (ghi nhận vào kết luận nghiệm thu theo review PR #194; chưa sửa mã runtime trong PR này để giữ nguyên candidate RC30) |

## 8. Chưa kiểm chứng / BLOCKED / OPEN
- Client Android/web thật (D30-L, D30-T): BLOCKED; "client chưa làm mới" chỉ kiểm ở mức API.
- Email thật: BLOCKED (`Email__Provider=Log`, K-146).
- O1: cửa sổ <= 1 phút giữa hết hạn và J4 — ca F1 quan sát `hopLe=True`, `dsLyDo=` lúc `12:19:28` (sau `han_g1 = 12:19:15`, trước khi J4 xử lý `DK-261214-000020`); chưa có quyết định nhóm → OPEN.
- O2 (đã chốt thành lỗi ở mục 7, Biên bản #194 · BR-36): rời/chuyển lượt sau khi quá `han_giu_cho` trước khi J4 quét làm mất vi phạm `KHONG_DEN_NHAN` (suy từ mã và test hiện có, không kiểm ở UAT; ghi nhận OPEN trên RC30).
- Hết hạn đồng thời thực sự (J4 và giao cùng giao dịch): chỉ kiểm bằng test tự động `HetHanGiuCho*`, không kiểm được trên Render.
- Hai instance / dịch vụ ngủ (NFR-08) trên Render: chưa kiểm ở D32-V.

## 9. Chốt ngày 32
| Mục | Ghi |
|---|---|
| Giờ thực tế | 09:12–12:25 (+07) |
| PR / CI / review | PR vào `develop`, chỉ định Khôi review, chờ CI xanh |
| Build/test evidence | `backend\TestResults\D32V\` (cục bộ, không đưa vào Git) |
| BLOCKED | Android RC30 (`D30-L`), Web RC30 (`D30-T`), email thật (`Email__Provider=Log`) |
| Dependencies D33-V | D30-V, D30-K, D30-N, D30-L, D30-T; dữ liệu `D33V` (2 phòng, `D33V-LOAI-1`, `D33V-TB-1..3`, SV `D33V-SV-1..2`, NV quyền cả 2 phòng — theo D30-V mục 5); chạy lại truy vấn K-136 (K-143) |
