# D22-V — Bàn giao kiểm mọi thao tác làm giảm số lượng khả dụng

Người lập: Nguyễn Đại Vương · Ngày: 05/12/2026 · Giờ thực tế: ~1.5 giờ · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Chỉ bổ sung kiểm thử và dữ liệu thử; không đổi mã production.
- Tệp: `D22-V-du-lieu-thu.sql`, `D22VDongThoiSupport.cs`, `D22VBonCapBatBuocTests.cs`, `D22VCaBoSungTests.cs`, `D22VDoiPhongLoaiTests.cs`, `QuanLyMuonTra.IntegrationTests.csproj`.
- Nhánh: `feature/concurrent-availability-reduction-verification` (tách từ `develop`, đã bao gồm PR D21-V). Commit: `98e2c3d`, `b9d2924`, `9e14d9a` (và commit tài liệu bàn giao này).

## 2. Danh mục bảy ca bắt buộc (KT 17)
| # | Ca | Test | Lượt | Mong đợi | Thực tế (10 vòng × 3 lần chạy) | Trạng thái |
|---|---|---|---|---|---|---|
| 1 | cùng thiết bị | `UC07_HaiNvGiaoCungThietBiChoHaiSvKhacNhau_ChiMotThanhCong` (D21-V) | NV1/NV2 giao A1 cho SV-A1/A2 | 1 thành công; thua `422 THIET_BI_KHONG_SAN_SANG` | 30/30 vòng đạt (10/10 `chongLan=True` ở cả 3 lần chạy + nền D21-V) | đã kiểm chứng (D21-V đã merge vào `develop`) |
| 2 | duyệt + duyệt | `UC06_HaiNvDuyetHaiPhieuChoSuatCuoi_ChiMotDuocDuyetNguoiConLaiNhan409` (D21-V) | NV1/NV2 duyệt YC-B1/B2 | 1 thành công; thua `409 SO_LUONG_KHA_DUNG_THAY_DOI` | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần) | đã kiểm chứng (D21-V đã merge vào `develop`) |
| 3 | trực tiếp + trực tiếp | `UC07_HaiGiaoTrucTiepHaiThietBiKhacNhauTranhMotSuatKhaDung_ChiMotThanhCong` (D21-V) | NV1/NV2 giao C1/C2 cho SV-C1/C2 | 1 thành công; thua `409 SO_LUONG_KHA_DUNG_THAY_DOI` | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần) | đã kiểm chứng (D21-V đã merge vào `develop`) |
| 4 | duyệt + giao trực tiếp | `UC06_DuyetSongSongGiaoTrucTiepODonViCuoi_ChiMotThanhCong` | NV1 duyệt YC-01 / NV2 giao 01A cho SV-01B | 1 thành công; thua `409 SO_LUONG_KHA_DUNG_THAY_DOI`; không tăng nhật ký/thong_bao/gắn ảnh ở lượt thua | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần; thêm 2 lần chạy riêng D22VBonCapBatBuocTests đều 10/10) | đã kiểm chứng |
| 5 | duyệt + lập bảo trì | `UC06_DuyetSongSongLapBaoTriODonViCuoi_ChiMotThanhCong` | NV1 duyệt YC-02 / NV2 lập bảo trì 02A | 1 thành công; thua `409 SO_LUONG_KHA_DUNG_THAY_DOI` | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần; thêm 2 lần chạy riêng đều 10/10) | đã kiểm chứng |
| 6a | chuyển lượt + giao trực tiếp | `UC10_ChuyenLuotSongSongGiaoTrucTiepODonViCuoi_KhongGiuChoVuotKhaDung` | NV1 chuyển lượt DK-03A / NV2 giao 03A cho SV-03C | Chuyển lượt luôn thành công; giao hoặc thắng hoặc thua `409 SO_LUONG_KHA_DUNG_THAY_DOI`; khả dụng cuối = 0 | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần; thêm 2 lần chạy riêng đều 10/10) | đã kiểm chứng |
| 6b | cấp lượt FIFO + giao trực tiếp | `UC10_CapLuotFifoSongSongGiaoTrucTiepODonViCuoi_KhongGiuChoVuotKhaDung` | Cấp lượt FIFO DK-04B / NV2 giao 04A cho SV-04C | Cấp lượt luôn thành công; giao hoặc thắng hoặc thua `409 SO_LUONG_KHA_DUNG_THAY_DOI`; khả dụng cuối = 0 | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần; thêm 2 lần chạy riêng đều 10/10) | đã kiểm chứng |
| 7 | duyệt + xóa | `UC06_DuyetSongSongXoaCungThietBiODonViCuoi_ChiMotThanhCong` | NV1 duyệt YC-05 / QT xóa cứng 05A | 1 thành công; thua `409 SO_LUONG_KHA_DUNG_THAY_DOI` | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần; thêm 2 lần chạy riêng đều 10/10) | đã kiểm chứng |

## 3. Ca bổ sung
| Ca | Test | Mong đợi | Thực tế (10 vòng × 3 lần chạy) | Trạng thái |
|---|---|---|---|---|
| Ngưng + duyệt | `UC12_NgungSuDungSongSongDuyetODonViCuoi_ChiMotThanhCong` | 1 thành công; thua `409 SO_LUONG_KHA_DUNG_THAY_DOI`; khả dụng cuối = 0 | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần) | đã kiểm chứng |
| Thanh lý + giao | `UC15_ThanhLySongSongGiaoTrucTiepODonViCuoi_ChiMotThanhCong` | 1 thành công; giao thua `409 SO_LUONG_KHA_DUNG_THAY_DOI` / thanh lý thua `422 TRANG_THAI_KHONG_HOP_LE` | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần) | đã kiểm chứng |
| Cùng SV giao theo phiếu + trực tiếp | `UC07_GiaoTheoPhieuSongSongGiaoTrucTiepCungSvVuotGioiHanTong_ChiMotThanhCong` | 1 thành công; thua `422 VUOT_GIOI_HAN_THIET_BI` | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần) | đã kiểm chứng |
| Hai duyệt hai loại ngược thứ tự | `UC06_HaiDuyetHaiLoaiThuTuDaoNguoc_KhongDeadlockCaHaiThanhCong` | Không deadlock; cả 2 đều thành công; khả dụng cuối = 0 | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần) | đã kiểm chứng |
| Đổi loại + duyệt | `UC12_DoiLoaiThietBiSongSongDuyetODonViCuoi_KhaDungKhongAm` | 1 thành công; duyệt thua `409 SO_LUONG_KHA_DUNG_THAY_DOI`; khả dụng ≥ 0 | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần; `SuaThietBiHandler` đã khóa và giữ bất biến) | đã kiểm chứng |
| Đổi phòng + duyệt | `UC12_DoiPhongThietBiSongSongDuyetODonViCuoi_KhaDungKhongAm` | 1 thành công; duyệt thua `409 SO_LUONG_KHA_DUNG_THAY_DOI`; khả dụng ≥ 0 | 30/30 vòng đạt (`chongLan=True` 10/10 mỗi lần; `SuaThietBiHandler` đã khóa và giữ bất biến) | đã kiểm chứng |

## 4. Bất biến sau mỗi cuộc đua
Khả dụng thô ≥ 0 ở mọi (phòng, loại); ≤ 1 chi tiết hiệu lực/thiết bị; SV ≤ giới hạn nhóm; số thiết bị `DANG_DUOC_MUON` = số chi tiết chưa có kết quả; lượt thua không tăng nhật ký/không có `thong_bao`/ảnh chưa gắn. Không dùng EF InMemory, không suy đạt từ chạy tuần tự.

## 5. Kết quả chạy thật
- `dotnet --version`: `9.0.321`
- `dotnet build backend\QuanLyMuonTra.sln -c Release --nologo`: `0 Warning(s), 0 Error(s)`
- `dotnet format backend\QuanLyMuonTra.sln --verify-no-changes --no-restore`: đạt (exit code 0)
- `QuanLyMuonTra.UnitTests`: `Passed: 619, Failed: 0, Skipped: 0, Total: 619` (Duration: 2 s)
- Nền D21V (`FullyQualifiedName~D21V`, `backend\TestResults\D22V\nen-d21v.log`): `Passed: 4, Failed: 0, Skipped: 0` (3.9963 phút)
- `D22VBonCapBatBuocTests` (2 lần trước commit 1):
  - Lần 1 (`backend\TestResults\D22V\bat-buoc-lan-1.log`): `Passed: 5, Failed: 0` (6.1695 phút)
  - Lần 2 (`backend\TestResults\D22V\bat-buoc-lan-2.log`): `Passed: 5, Failed: 0` (6.1798 phút)
- `D22VCaBoSungTests` (2 lần trước commit 2):
  - Lần 1 (`backend\TestResults\D22V\bo-sung-lan-1.log`): `Passed: 4, Failed: 0` (4.9578 phút)
  - Lần 2 (`backend\TestResults\D22V\bo-sung-lan-2.log`): `Passed: 4, Failed: 0` (4.5991 phút)
- `D22VDoiPhongLoaiTests` (`backend\TestResults\D22V\doi-phong-loai-lan-1.log`): `Passed: 2, Failed: 0` (2.4599 phút)
- Toàn ma trận `D21V|D22V` (3 lần lặp sau cùng):
  - Lần 1 (`backend\TestResults\D22V\ma-tran-day-du-lan-1.log`): `Passed: 15, Failed: 0, Skipped: 0, Total: 15` (16.2435 phút; 150/150 vòng `chongLan=True`)
  - Lần 2 (`backend\TestResults\D22V\ma-tran-day-du-lan-2.log`): `Passed: 15, Failed: 0, Skipped: 0, Total: 15` (15.1436 phút; 150/150 vòng `chongLan=True`)
  - Lần 3 (`backend\TestResults\D22V\ma-tran-day-du-lan-3.log`): `Passed: 15, Failed: 0, Skipped: 0, Total: 15` (15.4743 phút; 150/150 vòng `chongLan=True`)
- DB: PostgreSQL test thật qua `ConnectionStrings:Test`.

## 6. Lỗi phát hiện
Không phát hiện lỗi mới (kể cả `D22VDoiPhongLoaiTests` đều xanh 2/2 ở tất cả các lần chạy).

## 7. Chưa kiểm chứng / BLOCKED / OPEN
- Hoàn tác khi lỗi giữa chừng sau khi đã ghi (SQL/nhật ký): D22-K, D22-N.
- Ảnh/J9/lịch sử liên module: D23-V.
- Tải k6 NFR-03: D25–D28.
- OPEN: mã lỗi lượt thua ca cùng thiết bị (D21); `SO_LUONG_KHA_DUNG_THAY_DOI` ngoài OpenAPI cho các thao tác quản trị/bảo trì; mã lỗi khi sửa thiết bị làm khả dụng âm; số vòng = 10 là giả định; diễn giải "ngưng + giữ chỗ" = ngưng ∥ duyệt.
