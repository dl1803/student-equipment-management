# D20-V — Bàn giao kiểm chứng đầy đủ luồng mượn trả backend

Người lập: Nguyễn Đại Vương · Ngày: 03/12/2026 · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Chỉ bổ sung kiểm thử và dữ liệu thử; không đổi mã production, OpenAPI, schema, migration, manifest, `Program.cs`.
- Tệp: `D20-V-du-lieu-thu.sql`, `MoiTruongHttpD20V.cs`, `D20VLuongSvNvHttpTests.cs` (1 test), `D20VLuongGiaoTrucTiepBienBanHttpTests.cs` (1 test), `D20VQuanSatG2HttpTests.cs` (1 test), `MuonTraDoiChieuOpenApiTests.cs` (1 test) trong `backend/tests/QuanLyMuonTra.IntegrationTests/MuonTra/` và `backend/tests/QuanLyMuonTra.IntegrationTests/QuanLyMuonTra.IntegrationTests.csproj`.
- Nhánh: `feature/borrow-return-e2e-verification` (tách từ `develop` tại `d2925e3`). Commit: `1fe2370`, `ddf2c9e`, `326d0ca`, `85cc16b` và commit bàn giao này.

## 2. Bằng chứng theo yêu cầu kế hoạch
| Yêu cầu | Test | Mức kiểm chứng |
|---|---|---|
| Tạo yêu cầu → duyệt → giao (YC) → trả → cấp lượt FIFO → giao (ĐK) → trả | `UC02_UC03_UC06_UC07_UC08_UC10_YeuCauDuyetGiaoTraCapLuotFifoQuaApiThat` | HTTP vào Host thật, JWT ký bằng khóa test, PostgreSQL test, đồng hồ giả |
| Giao trực tiếp → trả trễ/hư/mất → biên bản 1.490.000 → khóa → nộp → mở khóa | `UC07_UC08_UC09_GiaoTrucTiepTraTreHuHongMatBienBanNopPhatMoKhoaQuaApiThat` | như trên |
| Nguồn giao theo G2-A (sai loại 422, trùng mã 400) | `UC07_G2A_ChuaDuocNhomXacNhan_GiaoSaiLoaiVaTrungMaBiTuChoiVaKhongGhiGiaoDich` | như trên; **không phải bằng chứng G2 đã duyệt** |
| Nguồn giao theo G2-A đã duyệt (sai loại 422, trùng mã 400) | `UC07_G2A_ChuaDuocNhomXacNhan_GiaoSaiLoaiVaTrungMaBiTuChoiVaKhongGhiGiaoDich` | như trên; **đạt** phần sai loại (`422 THIET_BI_SAI_LOAI`) và trùng mã (`400 DU_LIEU_KHONG_HOP_LE`) theo G2 Phương án A đã chốt (chưa thêm ca riêng cho thiếu/thừa số lượng và `404` tại D20-V) |
| 27 thao tác MuonTra: route + chính sách khớp OpenAPI | `ThaoTacMuonTra_CoDu27ThaoTacVaChinhSachTrongMaKhopOpenApi` | đọc `EndpointDataSource` + `openapi.yaml`, không cần DB |

## 3. Kết quả chạy thật
- `dotnet --version`: `9.0.321`; format (`dotnet format QuanLyMuonTra.sln --verify-no-changes --no-restore`): exit code `0`; build Release: `0 Warning(s), 0 Error(s)`
- Baseline (trước khi thêm test): Unit `619 Passed, 0 Failed, 0 Skipped, Total: 619`; Integration nhóm (`HetHanGiuCho|TraTungPhanBonKetQua|ManifestOperationTests|AppDbContextTests`): lần chạy 1 gặp `NpgsqlException` timeout đọc stream trên DB test chung (13 Passed / 13 Failed), chạy lại lần 2 đạt `26 Passed, 0 Failed, 0 Skipped, Total: 26 (10m 35s)`
- Sau khi xong: Unit `619 Passed, 0 Failed, 0 Skipped, Total: 619`; nhóm `D20V`: `3 Passed, 0 Failed, 0 Skipped, Total: 3`; `MuonTraDoiChieuOpenApiTests|ManifestOperationTests`: `3 Passed, 0 Failed, 0 Skipped, Total: 3`; toàn bộ Integration (bao gồm `MuonTra|ViPham|ManifestOperationTests` qua bộ lọc `FullyQualifiedName~MuonTra`): `986 Passed, 0 Failed, 7 Skipped, Total: 993 (33m 53s)` (7 ca skipped có điều kiện môi trường: Brevo/Supabase Storage/MigrationBundle)
- Chạy lặp 3 lần nhóm `D20V`: lần 1 `3 Passed (50s)`, lần 2 `3 Passed (58s)`, lần 3 `3 Passed (1m 1s)`
- DB: PostgreSQL test (Supabase) qua `ConnectionStrings:Test` (user-secrets)

## 4. Đối chiếu thao tác, trạng thái, DTO, nguồn giao
- Bảng 27 thao tác MuonTra:

| # | Method path | Chính sách | Chạy ở D20-V |
|---|---|---|---|
| 1 | GET `/sv/tra-cuu/thiet-bi` | SinhVien | Đạt (Luồng 1, 200) |
| 2 | GET `/sv/tra-cuu/thiet-bi/{maLoai}` | SinhVien | Đạt (Luồng 1, 200) |
| 3 | POST `/sv/phieu-yeu-cau-muon` | SinhVien | Đạt (Luồng 1, G2, 201) |
| 4 | GET `/sv/phieu-yeu-cau-muon` | SinhVien | Đạt (Luồng 1, 200) |
| 5 | GET `/sv/phieu-yeu-cau-muon/{ma}` | SinhVien | Đạt (Luồng 1, 200 và 403) |
| 6 | POST `/sv/dang-ky-cho` | SinhVien | Đạt (Luồng 1, 201) |
| 7 | GET `/sv/dang-ky-cho` | SinhVien | Đạt (Luồng 1, 200) |
| 8 | POST `/sv/dang-ky-cho/{ma}/roi` | SinhVien | **Không** (D12-V, D13-V) |
| 9 | GET `/sv/phieu-muon` | SinhVien | Đạt (Luồng 1, 200) |
| 10 | GET `/sv/phieu-muon/{ma}` | SinhVien | Đạt (Luồng 1, 200 và 403) |
| 11 | GET `/sv/phong-thiet-bi` | SinhVien | Đạt (Luồng 1, 200) |
| 12 | GET `/sv/loai-thiet-bi` | SinhVien | Đạt (Luồng 1, 200) |
| 13 | GET `/quay/loai-thiet-bi` | NhanVien | Đạt (Luồng 1, 200) |
| 14 | GET `/quay/phieu-yeu-cau-muon` | NhanVien | Đạt (Luồng 1, 200) |
| 15 | GET `/quay/phieu-yeu-cau-muon/{ma}/kiem-tra` | NhanVien | Đạt (Luồng 1, 200) |
| 16 | POST `/quay/phieu-yeu-cau-muon/{ma}/duyet` | NhanVien | Đạt (Luồng 1, G2, 200) |
| 17 | POST `/quay/phieu-yeu-cau-muon/{ma}/tu-choi` | NhanVien | **Không** (D07-V, D10-V) |
| 18 | POST `/quay/phieu-muon/kiem-tra-thiet-bi` | NhanVien | Đạt (Luồng 1, 2, 200) |
| 19 | POST `/quay/phieu-muon/kiem-tra-nguon` | NhanVien | Đạt (Luồng 1, 2, 200) |
| 20 | POST `/quay/phieu-muon` | NhanVien | Đạt (Luồng 1, 2, G2 — 3 nguồn, 201/400/422) |
| 21 | GET `/quay/phieu-muon` | NhanVien | Đạt (Luồng 2, 200) |
| 22 | GET `/quay/phieu-muon/qua-han-30-ngay` | NhanVien | **Không** (D11-V) |
| 23 | GET `/quay/phieu-muon/{ma}` | NhanVien | Đạt (Luồng 1, 200) |
| 24 | GET `/quay/thiet-bi/{maThietBi}/ban-giao` | NhanVien | Đạt (Luồng 1, 200) |
| 25 | POST `/quay/phieu-muon/{ma}/ket-qua-kiem-tra` | NhanVien | Đạt (Luồng 1, 2, 200) |
| 26 | GET `/quay/danh-sach-cho` | NhanVien | Đạt (Luồng 1, 200) |
| 27 | POST `/quay/danh-sach-cho/{ma}/chuyen-luot` | NhanVien | **Không** (D13-V) |

- 4 thao tác không chạy lại ở D20-V: `/dang-ky-cho/{ma}/roi` (`DangKyChoHttpTests.cs`), `/tu-choi` (`DuyetTuChoiYeuCauHttpTests.cs`), `/qua-han-30-ngay` (`DocPhieuMuonHttpTests.cs`), `/chuyen-luot` (`DangKyChoHttpTests.cs`).
- Nguồn giao: đã kiểm chứng đủ 3 nguồn `PHIEU_YEU_CAU` (hạn +2h), `DANG_KY_CHO` (hạn +5h), `TRUC_TIEP` (hạn +5h) qua HTTP thật. Chưa kiểm nhánh cắt giờ đóng cửa ở D20-V (đã kiểm ở mức handler tại D09-V).
- DTO: các trường đọc/ghi trong Luồng 1, 2 khớp với phản hồi HTTP thật của `Host`; chưa đối chiếu toàn bộ kiểu/nullable/required và các schema `allOf` (`PhieuMuon`, `PhieuMuonSV`, `PhieuYeuCauMuonQuay`, `PhieuMuonQuayTomTat`, `DangKyChoQuay`).

## 5. Khoảng trống phát hiện và xử lý
- Không phát hiện lỗi mới trong các luồng D20-V đã chạy.

## 6. Chưa kiểm chứng / BLOCKED
| Hạng mục | Lý do | Chờ ai |
|---|---|---|
| Đối chiếu theo G1, G2 **đã duyệt** | G1, G2 vẫn OPEN (sổ C0, K-58) | Nhóm / Khôi |
| Đối chiếu theo G1, G2 đã duyệt (phần còn lại) | Nhóm đã chốt Phương án A (theo phản hồi Khôi ngày 03/12/2026 trên `C0-decision-register.md` & `C0-bien-ban-quyet-dinh.md`): G1 giao FE đối chiếu thẻ, không đổi API (BE đạt theo phạm vi API); G2 exact-match đạt cho sai loại (`422`) và trùng mã (`400`), còn nhánh thiếu/thừa số lượng và `404` chưa có ca riêng tại D20-V | Nhóm / FE (G1) |
| Đăng nhập thật qua `/auth/*/dang-nhap`; ma trận quyền 88 thao tác | D21-K, D28-V | Khôi / Vương |
| Tương tranh có barrier (NFR-06) | D21-V, D22-V (lưu ý: D21-V có thể tái sử dụng `DuLieuD20V`) | Vương |
| Scheduler thật, hai tiến trình, khởi động lại; J1/J2/J5 theo thời gian chạy thật | D24 | Khôi / Vương |
| Email thật cho thông báo duyệt, giữ chỗ, biên bản | D20-K (đối chiếu Brevo/hộp thư do Khôi) | Khôi |
| Ảnh tình trạng/Storage thật trong luồng này | Không dùng ảnh ở D20-V; D10-V đã kiểm | — |
| Tích hợp giao diện web/Android | Giao diện còn kiểm thử cô lập bằng fixture; **không** ghi tích hợp giao diện đã đạt. `GET /quay/khung-phat` (`quayDsKhungPhat`) còn `CHUA_CAI` trong manifest, ảnh hưởng màn lập biên bản NV10 (D20-T) | Khôi / Thịnh |
| Tích hợp giao diện web/Android | Giao diện còn kiểm thử cô lập bằng fixture; **không** ghi tích hợp giao diện đã đạt. Riêng `GET /quay/khung-phat` (`quayDsKhungPhat`), Khôi báo nhánh D21-K (`test/nfr-01-ma-tran-quyen-88`) đã chuyển lên `DA_CAI` (88/88), chờ merge vào `develop` | Khôi / Thịnh |
| Bảo trì/thanh lý sau trả hư (D16-N, E2E4) | Chưa có endpoint, BaoTri chưa nạp vào Host | Khôi / Lợi |
| Giờ quầy thật | Test dùng seed 07:00–17:00 (G7) | Nhóm |
| Giờ quầy thật (G7) | Đã chốt `07:00–17:00` (giờ VN) theo phản hồi của Khôi, khớp với seed `07:00–17:00` trong test D20-V | Đã chốt |
| Test để lại dòng `nhat_ky_he_thong` (append-only, K-1 OPEN) | Quy ước K-76 | Khôi |

## 7. OPEN
- D20-Q1: "hai luồng chéo vai trò" được hiểu là Luồng 1 (SV↔NV, YC + ĐK + FIFO) và Luồng 2 (trực tiếp + biên bản + mở khóa); chờ nhóm xác nhận.
- D20-Q2: G1, G2 chưa được nhóm xác nhận chính thức.
- D20-Q3: Giờ quầy 07:00–17:00 chỉ là dữ liệu thử.
- D20-Q2 (đã chốt ngày 03/12/2026 theo phản hồi Khôi): G1, G2 chốt Phương án A (`C0-decision-register.md` & `C0-bien-ban-quyet-dinh.md`).
- D20-Q3 (đã chốt ngày 03/12/2026 theo phản hồi Khôi): Giờ mở/đóng cửa chính thức `07:00–17:00` (giờ VN), khớp với seed test D20-V.
