# D37-V — Bàn giao kiểm lại tích hợp cuối

Người lập: Nguyễn Đại Vương · Ngày: 19/12/2026 · Giờ thực tế: 12:11–16:05 · Trạng thái: chờ review (Khôi)

## 1. Phạm vi
- Đã làm: Phần 0 (Gate 0), Phần 1 (format/build/unit), Phần 2 (D22V + D36V), Phần 3 (NFR-06), Phần 4 (mốc thời gian đặc biệt), Phần 5 (E2E-2 host test, hợp đồng/manifest, toàn bộ `MuonTra`, đối chiếu migration/OpenAPI), Phần 6 (lưu bằng chứng + `manifest-sha256.txt`), Phần 7 (`CauTrucCsdlTests` + đối chiếu SQL chỉ đọc trên Supabase #2), Phần 8 (biên bản này).
- Không đổi: `openapi.yaml`, `schema.sql`, migration, `Program.cs`, `render.yaml`, `frontend/`, module `ViPham`, seed `D22-V-du-lieu-thu.sql`.
- Không làm: bản K37 trên môi trường thực tế (chỉ dùng từ D38), diễn tập migration (D36-V Phần C).
- Nhánh: `feature/final-integration-recheck` (tách từ `3ce9970b77141d60080c1b4fe40bc44538ec8efe`)

## 2. Candidate và môi trường
| Hạng mục | Giá trị thực tế |
|---|---|
| Candidate | `3ce9970b77141d60080c1b4fe40bc44538ec8efe` (`Merge pull request #222 from dl1803/docs/d37-k-kiem-lai-va-trien-khai-ung-vien`) — xử lý theo `D37-K` |
| Chứa fix D36-V (BR-36) | Có (`RoiDangKyChoHandler.cs` dòng 38, `ChuyenLuotDanhSachChoHandler.cs` dòng 37) |
| Bàn giao D36-K / D37-K | Không có `D36-K-*.md`; có `D37-K-ban-giao-kiem-lai-va-trien-khai-ung-vien.md` (`main` @ `b7e561f20d31d543ac78cb06b05a0908961d6c6d`) |
| Hash `schema.sql` | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` (khớp D36-V: Có) |
| .NET SDK / psql | `9.0.321` / `17.x` (`C:\Program Files\PostgreSQL\17\bin\psql.exe`) |
| `Scheduler__Bat` | Rỗng ở cả `Process`/`User`/`Machine` và `user-secrets` |
| DB test / DB chỉ đọc | Supabase #1 / Supabase #2 (`qkymogudgoeqhuwpvnbj`) |
| Render | Không gọi E2E-2 trực tiếp từ phiên này (`D37-K` ghi nhận `b7e561f2` live `dep-dciv3ruq1p3s73eo5pdg`, mới smoke endpoint) |

## 3. Kết quả chạy lại
| Nhóm | Lệnh / phạm vi | Passed / Failed / Skipped / Total | Mức kiểm chứng | Kết luận |
|---|---|---:|---|---|
| Build/format | `dotnet format --verify-no-changes` (exit `0`), `dotnet build -c Release` (`0` warning, `0` error) | — | Build tĩnh | Đã kiểm chứng |
| Unit toàn bộ | `unit-toan-bo` (`QuanLyMuonTra.UnitTests`) | `642 / 0 / 0 / 642` | Hàm thuần | Đã kiểm chứng |
| D22V + D36V | `d22v-d36v` (`D22V\|D36VGiuChoQuaHanRoiChuyenLuotTests`) | `16 / 0 / 0 / 16` | PostgreSQL thật | Đã kiểm chứng |
| NFR-06 | `nfr06` (`chongLan=False`: `0`) | `20 / 0 / 0 / 20` | PostgreSQL thật + barrier | Đã kiểm chứng |
| Unit thời gian/phí | `unit-thoi-gian-phi` | `129 / 0 / 0 / 129` | Hàm thuần | Đã kiểm chứng (cô lập) |
| Đồng hồ/job | `dong-ho-job` | `61 / 0 / 0 / 61` | Đồng hồ giả + PostgreSQL thật | Đã kiểm chứng (đồng hồ giả) |
| Phí tích hợp | `phi-tich-hop` | `27 / 0 / 0 / 27` | Đồng hồ giả + PostgreSQL thật | Đã kiểm chứng (đồng hồ giả) |
| E2E-2 host test | `e2e2-hang-cho` | `70 / 0 / 0 / 70` | PostgreSQL thật / HTTP host test | Đã kiểm chứng (host test) |
| Hợp đồng/manifest | `hop-dong` (`19/19`), `unit-openapi` (`13/13`), manifest `89` dòng | `32 / 0 / 0 / 32` | HTTP host test + OpenAPI | Đã kiểm chứng |
| Toàn bộ `MuonTra` | `muontra-toan-bo` (`QuanLyMuonTra.IntegrationTests.MuonTra`) | `376 / 0 / 0 / 376` | PostgreSQL thật | Đã kiểm chứng |
| CauTrucCsdl | `csdl-cau-truc-quyen` (`CauTrucCsdlTests`) | `25 / 0 / 0 / 25` | PostgreSQL thật | Đã kiểm chứng |

## 4. Đối chiếu SQL (Supabase #2, chỉ đọc)
Chạy lúc `2026-12-19 15:26:56` giờ VN bằng tài khoản `app_backend.qkymogudgoeqhuwpvnbj`, `chi_doc = on` (`TestResults\D37V\ket-qua-sql.txt`). (Lần thử trước đó bằng URI `postgres.qkymogudgoeqhuwpvnbj` báo lỗi xác thực `FATAL: password authentication failed for user "postgres"`.)

| Mã | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|
| S1 | 5 sequence, `bigint`, `vong_lai = f` | 5 dòng (`seq_ma_quyet_dinh` last=`6`, `seq_ma_dang_ky`=`24`, `seq_ma_phieu`=`40`, `seq_ma_yeu_cau`=`9`, `seq_ma_bien_ban`=`14`), `bigint`, `f` | Đạt |
| S2 | `usage=t`, `xem=t`, `sua=f` cả 5 sequence | Khớp cả 5 sequence | Đạt |
| S3 | `muon_tra`: `xem/them/sua/xoa=t`, `xoa_het=f`, `rls=t`, `so_policy>=1`; `nhat_ky`: `sua=f`, `xoa=f` | 6 bảng `muon_tra` (`t/t/t/t/f`, `rls=t`, `1` policy); `nhat_ky_he_thong` (`t/t/f/f/f`, `rls=t`, `2` policy) | Đạt |
| I1 | Đúng 2 dòng `TEST-LAP-003`, `TEST-MC-102` | Đúng 2 dòng `TEST-LAP-003`, `TEST-MC-102` | Đạt |
| I2–I5 | `0 rows` | `0 rows` ở cả I2, I3, I4, I5 | Đạt |
| I6 | Quan sát NFR-08 | `0 rows` | Đạt |

## 5. Lỗi và sửa
- Không có lỗi test mới. Ca `D22VBonCapBatBuocTests.UC10_ChuyenLuotSongSongGiaoTrucTiepODonViCuoi_KhongGiuChoVuotKhaDung` đã xanh (`16/16` ở `d22v-d36v`) với seed `DK-261130-922003` (`han_giu_cho = 2026-11-30 03:10:00+00`, từ commit `5845f6c`), nên không cần sửa seed.
- Đối chiếu chéo từ D37-N (Lợi): xác nhận toàn bộ `12/12` ca trong `D23VLichSuPhiTests`, `D36VGiuChoQuaHanRoiChuyenLuotTests` và `D22VBonCapBatBuocTests` (gồm cả `UC10_ChuyenLuotSongSongGiaoTrucTiepODonViCuoi_KhongGiuChoVuotKhaDung`) đều Passed trên candidate `3ce9970b`.
- Đối chiếu Phần 5.4: `git diff --stat 602bdfd6c1625429cb2ad97377c69d4eac360add HEAD -- docs/03-database db/migrations src/QuanLyMuonTra.Migrator` trống; `db\migrations` chỉ có `README.md` (lược đồ và migration đồng bộ).

## 6. Còn mở
- `frontend/web/openapi/openapi.yaml` (SHA-256 `70563808355C8F555EE77EF96F2378E5A6616992C97EE5B3B7F0AF78FF83973D`) lệch với `backend/docs/04-api/openapi.yaml` (SHA-256 `0F858DC34DD02BE18AF64EABC0EC68B0BD736D462AB46551AF42E8A75A6AA8D6`) — thuộc F-2/K-145 (Thịnh/Khôi).
- `GiaTriHienHanh` trong `DeXuatBienBanHandler.cs` (dòng 59, 76), G3 phía FE, QĐ-35V-1 (cập nhật `C0-decision-register.md`), QĐ-35V-2, QĐ-35V-3, NFR-03, email thật (`K-114` / `J7`), dịch vụ ngủ trên Render, hai instance (NFR-08).

## 7. Chưa kiểm chứng / BLOCKED
- E2E-2 trên Render (live): `CHƯA KIỂM CHỨNG` / `BLOCKED` từ phiên kiểm này (chỉ chạy E2E-2 trên host test).
- Giới hạn kiểm chứng Phần 4: các mốc dừng/khởi động lại scheduler chỉ kiểm chứng bằng đồng hồ giả, không thay thế kiểm chứng trên Render nhiều instance / ngủ dịch vụ / email thật.

## 8. Chốt ngày 37
| Mục | Nội dung |
|---|---|
| Giờ thực tế | 12:11–16:05 (UTC+7, ngày 19/12/2026) |
| PR / CI / review | Chờ mở PR từ `feature/final-integration-recheck` vào `develop`, chờ CI và Khôi review |
| Build/test evidence | `backend\TestResults\D37V\` + `manifest-sha256.txt` (cục bộ, không đưa vào Git) |
| BLOCKED | E2E-2 trực tiếp trên Render live |
| Dependencies D38-V | D37-V (biên bản này); D37-K (bản K37, chỉ dùng từ D38) |
