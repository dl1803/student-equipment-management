# D32-N — Bàn giao UAT khả dụng và cấp lượt chờ

Người lập: Trần Lê Đức Lợi · Ngày: 14/12/2026 · Giờ thực tế: 11:19–11:56 (UTC+7) · Nhánh: `feature/uat-availability-waitlist-grant` · PR: #193

## 1. Phạm vi
UAT HTTP trên Render Live (cùng commit `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca`, 0 thay đổi mã nguồn C# so với RC30 `87a83679271340472ee0b45abd233b61f53608dc`, đối chiếu qua danh sách deploys của service `srv-dc2gd7mk1f9s73fu12i0` trên Render API):
- **Phần 1–3 (`11:20–11:23` UTC+7):** chạy trên `dep-dcfmdat6e07s73d9n6j0` (lên Live lúc `10:47:21` UTC+7 ngày 14/12 với `Email__Provider=Http`).
- **Phần 4 (`11:54–11:55` UTC+7, ca hết giữ chỗ J4 `P4.1`–`P4.2`) và dọn dữ liệu:** chạy trên `dep-dcfn3mq9lscs739gqoj0` (bắt đầu deploy `11:34:35` UTC+7 / `04:34:35Z`, hoàn tất lên Live `11:35:10` UTC+7 / `04:35:10Z` để khôi phục `Email__Provider=Log`, `Scheduler__Bat=true`; là bản live duy nhất từ `11:35:10` trở đi).

Kết hợp SQL chỉ đọc trên Supabase #2 (`K-136` = 0 nhóm thiếu quy định chung; giờ quầy `07:00:00–17:00:00`, giữ chỗ `30` phút, ân hạn `15` phút, ngưỡng vi phạm `3`) + hồi quy cục bộ các ca cạnh tranh trên PostgreSQL test. Không qua client Android/web. Không đổi mã production, `openapi.yaml`, `schema.sql`, tham số dùng chung. Namespace `D32N-*`, SV `D32N-SV-1..4`.

## 2. Kết quả ca

Trạng thái chung các ca HTTP + SQL trên Render Live + Supabase #2: **Đã kiểm chứng (HTTP+SQL trên RC30)**.

| Ca | Kết quả | Mong đợi | Thực tế |
|---|---|---|---|
| P1.1-phong-1 | DAT | 201 | HTTP 201 (`01a272c9-fc17-70a2-b9e2-1684ff4f7f54`) |
| P1.1-phong-2 | DAT | 201 | HTTP 201 (`01a272c9-ff5d-779f-89ab-ba8e6c573f3d`) |
| P1.2-loai-1 | DAT | 201 | HTTP 201 (`01a272ca-025e-7454-ab86-26a02b296a43`) |
| P1.2-loai-2 | DAT | 201 | HTTP 201 (`01a272ca-05b2-71a9-bdc4-7d693a5b0ec4`) |
| P1.3-tb-A1 | DAT | 201 SAN_SANG | HTTP 201 SAN_SANG |
| P1.3-tb-B1 | DAT | 201 SAN_SANG | HTTP 201 SAN_SANG |
| P1.3-tb-F1 | DAT | 201 SAN_SANG | HTTP 201 SAN_SANG |
| P1.4-tao-nv | DAT | 201 | HTTP 201 (`01a272ca-26c1-7b53-86c8-6891c7e17175`) |
| P1.4-quyen-phong | DAT | 200, 2 phong | HTTP 200 |
| P1.4-nv-dang-nhap | DAT | 200 | HTTP 200 |
| P2.1-sv1..sv4 | DAT | 200 BINH_THUONG | HTTP 200 BINH_THUONG (cả 4 SV) |
| P2.1-kha-dung-co-so | DAT | C1=1 C2=1 C3=1 | C1=1 C2=1 C3=1 |
| P2.2-con-hang | DAT | 422 CON_HANG_KHONG_DANG_KY_CHO | HTTP 422 CON_HANG_KHONG_DANG_KY_CHO |
| P2.3a-giao-A1 | DAT | 201 DANG_MUON | HTTP 201 DANG_MUON (`PM-261214-000014`) |
| P2.3b-lap-bao-tri-B1 | DAT | 201 | HTTP 201 |
| P2.3-trang-thai | DAT | B1 DANG_BAO_TRI_SUA_CHUA | DANG_BAO_TRI_SUA_CHUA |
| P2.4-SV1-C1 | DAT | 201 DANG_CHO stt=1 | HTTP 201 DANG_CHO stt=1 (`DK-261214-000010`) |
| P2.4-SV2-C1 | DAT | 201 DANG_CHO stt=2 | HTTP 201 stt=2 (`DK-261214-000011`) |
| P2.4-SV3-C2 | DAT | 201 DANG_CHO stt=1 | HTTP 201 stt=1 (`DK-261214-000012`) |
| P2.4-SV4-C2 | DAT | 201 DANG_CHO stt=2 | HTTP 201 stt=2 (`DK-261214-000013`) |
| P2.5-hoan-thanh-B1 | DAT | 200 DUA_VE_SAN_SANG | HTTP 200 |
| P2.5-cap-luot-dung-phong | DAT | SV3 DA_THONG_BAO; phong 1 khong doi | SV3 DA_THONG_BAO (`han=11:54:33`); SV4 stt=1; P1 vẫn DANG_CHO stt 1–2 |
| P2.6-tra-A1 | DAT | 200 DA_TRA | HTTP 200 DA_TRA; SV1 DA_THONG_BAO (`han=11:54:44`); SV2 stt=1 |
| P2.7-chuyen-luot-SV3 | DAT | 200 DA_HUY | HTTP 200 DA_HUY; SV4 DA_THONG_BAO (`han=11:54:51`) |
| P2.7-chuyen-luot-lan-2 | DAT | 409 TRANG_THAI_KHONG_HOP_LE | HTTP 409 TRANG_THAI_KHONG_HOP_LE |
| P2.7-chuyen-luot-dang-cho | DAT | 409 TRANG_THAI_KHONG_HOP_LE | HTTP 409 TRANG_THAI_KHONG_HOP_LE |
| P2.7-khong-vi-pham-SV3 | DAT | tongSo=0 | HTTP 200 tongSo=0 |
| P3.1a-lap-bao-tri-bi-chan | DAT | 409 SO_LUONG_KHA_DUNG_THAY_DOI | HTTP 409 SO_LUONG_KHA_DUNG_THAY_DOI |
| P3.1b-ngung-bi-chan | DAT | 409 SO_LUONG_KHA_DUNG_THAY_DOI | HTTP 409 SO_LUONG_KHA_DUNG_THAY_DOI |
| P3.1c-xoa-bi-chan-do-lich-su | DAT | 409 DA_CO_LICH_SU_CHI_NGUNG_SU_DUNG | HTTP 409 DA_CO_LICH_SU_CHI_NGUNG_SU_DUNG |
| P3.1-B1-khong-doi | DAT | SAN_SANG, ngungSuDung=false | SAN_SANG ngung=False |
| P2.8-SV4-roi | DAT | 200 DA_HUY | HTTP 200 DA_HUY |
| P2.8-kha-dung-C2 | DAT | C2=1 | C2=1 |
| P3.2a-gui-phieu | DAT | 201 CHO_DUYET | HTTP 201 CHO_DUYET (`YC-261214-000008`) |
| P3.2a-chua-giu-cho | DAT | C3=1 | C3=1 |
| P3.2b-duyet | DAT | 200 DA_DUYET, co hanGiuCho | HTTP 200 DA_DUYET `han=2026-12-14 11:55:13` |
| P3.2b-C3-sau-duyet | DAT | C3=0 | C3=0 |
| P3.3a-lap-bao-tri | DAT | 409 SO_LUONG_KHA_DUNG_THAY_DOI | HTTP 409 SO_LUONG_KHA_DUNG_THAY_DOI |
| P3.3b-ngung | DAT | 409 SO_LUONG_KHA_DUNG_THAY_DOI | HTTP 409 SO_LUONG_KHA_DUNG_THAY_DOI |
| P3.3c-xoa | DAT | 409 SO_LUONG_KHA_DUNG_THAY_DOI | HTTP 409 SO_LUONG_KHA_DUNG_THAY_DOI |
| P3.3-F1-khong-doi | DAT | F1 SAN_SANG, ngungSuDung=false | `SAN_SANG`, `ngungSuDung=False` (lỗi script PowerShell 5.1 unwrap mảng 1 phần tử ở `$tb.Count`; kiểm chứng `C3=1` ở P3.3d và SQL 9.3) |
| P3.3d-them-F2 | DAT | 201 | HTTP 201 |
| P3.3d-C3-co-du | DAT | C3=1 | C3=1 |
| P3.3e-lap-bao-tri-F2 | DAT | 201 | HTTP 201 |
| P3.3e-C3-sau-bao-tri | DAT | C3=0 | C3=0 |
| P3.3f-F1-van-bi-chan | DAT | 409 SO_LUONG_KHA_DUNG_THAY_DOI | HTTP 409 SO_LUONG_KHA_DUNG_THAY_DOI |
| P3.3g-hoan-thanh-F2 | DAT | 200 | HTTP 200 |
| P3.3g-C3-sau-hoan-thanh | DAT | C3=1 (khong co hang cho nen khong cap luot) | C3=1 |
| P3.3h-ngung-F2 | DAT | 200 ngungSuDung=true | HTTP 200 |
| P3.3h-C3-sau-ngung | DAT | C3=0 | C3=0 |
| P3.3i-F1-van-bi-chan | DAT | 409 SO_LUONG_KHA_DUNG_THAY_DOI | HTTP 409 SO_LUONG_KHA_DUNG_THAY_DOI |
| P4.1-het-han-SV1 | DAT | SV1 HET_HAN, SV2 DA_THONG_BAO | SV1 rời DS lúc `11:54:55` (trễ J4 ~`11.2s`, trên `dep-dcfn3mq9lscs739gqoj0`); SV2 `DA_THONG_BAO` (`han=12:25:07`) |
| P4.1-vi-pham-SV1 | DAT | ghi nhan: tongSo=1 (thuoc D32-K) | HTTP 200 `tongSo=1` |
| P4.1-chuyen-luot-SV2 | DAT | 200 DA_HUY | HTTP 200 DA_HUY |
| P4.1-C1-sau-chuyen-luot | DAT | C1=1 | C1=1 |
| P4.2-het-han-phieu | DAT | phieu HET_HAN, C3=1 | `trangThai=HET_HAN`, `C3=1` (trễ J4 ~`14.8s`, trên `dep-dcfn3mq9lscs739gqoj0`) |
| P4.2-xoa-F1-sau-het-han | DAT | 204 | HTTP 204 |

## 3. Đối chiếu SQL cuối (`%TEMP%\d32n\sql-doi-chieu.txt` ngoài repo)

| Truy vấn | Mong đợi | Thực tế | Kết luận |
|---|---|---|---|
| `kha_dung_am` | `so_dong = 0` | `0` dòng | Đạt |
| `dang_ky_cho` | SV1 `HET_HAN` (C1); SV2 `DA_HUY` (C1); SV3 `DA_HUY` (C2); SV4 `DA_HUY` (C2); đúng phòng | Khớp 4 dòng: `DK-261214-000010` (`HET_HAN`), `000011` (`DA_HUY`), `000012` (`DA_HUY`), `000013` (`DA_HUY`); không còn `DANG_CHO`/`DA_THONG_BAO` | Đạt |
| `thiet_bi` | `D32N-A1`, `D32N-B1` `SAN_SANG` không ngưng; `D32N-F2` `SAN_SANG` + ngưng; `D32N-F1` đã xóa | Khớp 3 dòng: `A1` (`SAN_SANG`, `f`), `B1` (`SAN_SANG`, `f`), `F2` (`SAN_SANG`, `t`); `F1` không còn | Đạt |
| `bao_tri_sua_chua` | B1 và F2 mỗi thiết bị 1 dòng `BAO_TRI_DINH_KY`/`DUA_VE_SAN_SANG`; không có F1; không có dòng mở | Khớp 2 dòng của `D32N-B1` và `D32N-F2` đều `BAO_TRI_DINH_KY`/`DUA_VE_SAN_SANG` | Đạt |
| `phieu_muon` | 1 phiếu SV4 `DA_TRA`, `D32N-A1` `NGUYEN_VEN` | Khớp: `PM-261214-000014`, `D32N-SV-4`, `DA_TRA`, `D32N-A1`, `NGUYEN_VEN` | Đạt |
| `phieu_yeu_cau_muon` | 1 phiếu SV3 `HET_HAN` | Khớp: `YC-261214-000008`, `D32N-SV-3`, `HET_HAN` | Đạt |
| `thong_bao` | `THIET_BI_CHO_SAN_SANG` cho SV1..SV4 (mỗi người 2 kênh `UNG_DUNG`, `EMAIL`) | Khớp 10 dòng: 8 dòng `THIET_BI_CHO_SAN_SANG` (`GIU_CHO:DK-…`, 2 kênh/SV) + 2 dòng `DUYET_HOAC_TU_CHOI` (`DUYET:YC-261214-000008`) | Đạt |
| `vi_pham` | `KHONG_DEN_NHAN` cho SV1 (`ma_dang_ky`) và SV3 (`ma_yeu_cau`) | Khớp 2 dòng: `D32N-SV-1` (`DK-261214-000010`) và `D32N-SV-3` (`YC-261214-000008`) | Đạt |
| `nhat_ky_he_thong` | Không có dòng thay đổi B1/F1 từ các lần bị chặn 409 | Khớp 12 dòng (`THEM`, `SUA`, `XOA`); không có bản ghi phát sinh từ các lần 409 | Đạt |

## 4. Kết quả hồi quy các ca cạnh tranh (**Chỉ kiểm thử cô lập** trên PostgreSQL test)
Lệnh chạy tại `backend/`:
- `dotnet format --verify-no-changes --no-restore`: Đạt (`exit 0`).
- `dotnet build -c Release`: Đạt (`0 Warning(s)`, `0 Error(s)`).
- `dotnet test tests\QuanLyMuonTra.IntegrationTests -c Release --no-build --filter "FullyQualifiedName~GiuChoGiamKhaDungThatTests|FullyQualifiedName~HoanThanhBaoTriThatTests|FullyQualifiedName~HoanThanhBaoTriCsdlTests|FullyQualifiedName~LapBaoTriCsdlTests|FullyQualifiedName~NgungSuDungCsdlTests|FullyQualifiedName~XoaThietBiCsdlTests|FullyQualifiedName~D22VBonCapBatBuocTests|FullyQualifiedName~D22VCaBoSungTests|FullyQualifiedName~D22VDoiPhongLoaiTests|FullyQualifiedName~FifoServiceTests|FullyQualifiedName~KhaDungVaKhoaTests"`:
  **`Passed! - Failed: 0, Passed: 67, Skipped: 0, Total: 67`** (thời gian: `13 m 16 s`).

## 5. Lỗi
Không phát sinh lỗi thuộc bốn module (`DanhMuc`, `QuyDinh`, `BaoTri`, `BaoCao`).

## 6. Dữ liệu còn lại trên DB #2 (K-133, đã dọn cuối buổi)
- 2 phòng: `D32N-PHONG-1` (`01a272c9-fc17-70a2-b9e2-1684ff4f7f54`), `D32N-PHONG-2` (`01a272c9-ff5d-779f-89ab-ba8e6c573f3d`).
- 2 loại thiết bị (đã ngưng sử dụng, `200`): `D32N-LOAI-1` (`01a272ca-025e-7454-ab86-26a02b296a43`), `D32N-LOAI-2` (`01a272ca-05b2-71a9-bdc4-7d693a5b0ec4`).
- 3 thiết bị (đều đã ngưng sử dụng, `200`): `D32N-A1` (`SAN_SANG`), `D32N-B1` (`SAN_SANG`), `D32N-F2` (`SAN_SANG`); `D32N-F1` đã xóa (`204`).
- Chứng từ/hàng chờ: 4 đăng ký chờ (`DK-261214-000010..13`), 1 phiếu mượn (`PM-261214-000014`, `DA_TRA`), 1 phiếu yêu cầu (`YC-261214-000008`, `HET_HAN`), 2 hồ sơ bảo trì (`D32N-B1`, `D32N-F2`), 10 dòng thông báo, 2 vi phạm `KHONG_DEN_NHAN` (`D32N-SV-1`, `D32N-SV-3`), 12 dòng nhật ký.
- Nhân viên `d32n-nv` (`01a272ca-26c1-7b53-86c8-6891c7e17175`) đã khóa (`200`).

## 7. Chưa kiểm chứng / BLOCKED
- Client Android/web RC30: **BLOCKED** (`D30-L` chưa đạt, `D30-T` chưa ký bàn giao).
- Email thật: **Chưa kiểm chứng** trong D32-N (mục tiêu kiểm email/outbox thuộc D32-K; trạng thái `DA_GUI` trên DB không dùng để kết luận thư đến hộp thư thật).
- Ca giao trực tiếp sau giờ đóng cửa (`GIAO_SAU_GIO_DONG_CUA`): **Chưa kiểm chứng** trên deployed (UAT chạy trong giờ quầy `07:00–17:00`).
- G3 (`GET /quay/bao-tri/dang-mo`): **OPEN** (làm ở D36-N, `K-142`).
- Nghiệp vụ FIFO đến nhận/từ chối của Vương (D32-V) và vi phạm `KHONG_DEN_NHAN` của Khôi (D32-K): thuộc phạm vi đồng đội.

## 8. Chốt ngày 32
| Mục | Ghi |
|---|---|
| Giờ thực tế | 11:19–11:56 (UTC+7) ngày 14/12/2026 |
| PR / CI / review | #193; người review: Khôi |
| Build/test evidence | `%TEMP%\d32n` (`nhat-ky-chay.txt`, `sql-doi-chieu.txt`, ngoài repo) + bảng mục 2, 3, 4 |
| BLOCKED | Client Android/web RC30; giao sau giờ đóng cửa; G3 |
| Dependencies ngày 33 | D33-N (UAT dữ liệu phí và báo cáo vi phạm) cần RC30 và seed báo cáo D30-N; thiết bị/loại `D32N-*` đã ngưng không dùng lại |
