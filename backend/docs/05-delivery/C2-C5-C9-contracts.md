# Gói hợp đồng C2, C5, C9

Cập nhật lần đầu: 13/11/2026 · Chủ sở hữu: Nguyễn Đại Vương · Trạng thái: **hợp đồng đã khai báo trong `*.Contracts` và `SharedKernel`; C2 đã có bản hiện thực (D03-V); IBoTinhHanTra và bộ tính phí đã có bản hiện thực (D04-V); C5 đã có `IMuonTraReader`, `IThamChieuMuonTraProvider`, `IPhieuMuonReader`, `IPortGhiNhanMat` (bản hiện thực `PortGhiNhanMat`, D15-V); C9 `IFifoService` đã có bản hiện thực `FifoService` (D13-V)**

Quy ước: "Đã có trong nguồn" là điều tài liệu dự án nêu. Mọi bản giả chỉ dùng trong `tests/`, không đăng ký trên runtime. Mã C2, C5, C9 là mã artifact của kế hoạch. Mọi phương thức bất đồng bộ có hậu tố `Async` và tham số cuối `CancellationToken ct` (CV 19.1). Toàn bộ port chạy trong giao dịch và `AppDbContext` của bên gọi.

## C2 — Availability, advisory lock và thứ tự khóa chung

Để loại bỏ nguy cơ phụ thuộc vòng giữa `DanhMuc` và `MuonTra` (vì `MuonTra` đã phụ thuộc `DanhMuc`, nếu `DanhMuc` gọi C2 qua `MuonTra.Contracts` sẽ gây chu trình `DanhMuc ↔ MuonTra`), toàn bộ hợp đồng C2 được đặt tại `QuanLyMuonTra.SharedKernel.Contracts`.

| Cổng | Vị trí | Đầu vào → Đầu ra | Ranh giới giao dịch | Lỗi | Bên dùng |
|---|---|---|---|---|---|
| `IAvailabilityService.TinhKhaDungAsync` | `SharedKernel.Contracts` | `(Guid maPhong, Guid maLoai)` → `Task<int>`: `khaDung(phong, loai)` = số `thiet_bi` `SAN_SANG` và `ngung_su_dung = false`, trừ tổng `so_luong` của phiếu yêu cầu `DA_DUYET` có `han_giu_cho > now`, trừ số `dang_ky_cho` `DA_THONG_BAO` có `han_giu_cho > now`. Bất biến `khaDung ≥ 0` | Trong giao dịch, sau khi đã giữ khóa tư vấn, tính lại ngay trước khi ghi | `SO_LUONG_KHA_DUNG_THAY_DOI` (409) khi duyệt/gửi; `THIET_BI_DA_DUOC_GIAO` (409) | MuonTra, DanhMuc, BaoTri |
| `IAvailabilityService.DsViTriSanSangAsync` | `SharedKernel.Contracts` | `(Guid maPhong, Guid maLoai)` → `Task<IReadOnlyList<ViTriSanSangDto>>`: số `thiet_bi` `SAN_SANG` và `ngung_su_dung = false` nhóm theo `(vi_tri_ke, vi_tri_tu)`, sắp theo kệ rồi tủ (thứ tự ký tự thông thường, giá trị rỗng trước); chỉ đọc, không trừ giữ chỗ | Chỉ đọc, không cần giao dịch | Không | MuonTra |
| `IAdvisoryLockService.LockPhongLoaiAsync` | `SharedKernel.Contracts` | `(Guid maPhong, Guid maLoai)` → `Task`: Lấy `pg_advisory_xact_lock` theo cặp (phòng, loại) | Sau `BEGIN` và sau khóa dòng `sinh_vien` (nếu có), trước bước kiểm tra điều kiện | Lỗi giao dịch làm hoàn tác | MuonTra, DanhMuc, BaoTri |
| `IAdvisoryLockService.LockDanhSachPhongLoaiAsync` | `SharedKernel.Contracts` | `IEnumerable<(Guid, Guid)>` → `Task`: Sắp xếp tăng dần theo cặp `(MaPhong, MaLoai)` trước khi lấy khóa để chống deadlock | Cùng giao dịch | Lỗi giao dịch làm hoàn tác | MuonTra, DanhMuc |
| `IBoTinhHanTra.TinhHanTra` | `SharedKernel.Contracts` | `(DateTimeOffset gioGiao, int thoiGianMuonGio, TimeOnly? gioDongCua)` → `DateTimeOffset`: `min(gioGiao + thoiGianMuon, gioDongCuaCungNgay)`. Tách độc lập khỏi Fee Engine của ViPham vì MuonTra không tham chiếu ViPham | Hàm thuần, không giao dịch | `GIAO_SAU_GIO_DONG_CUA` (422), `CHUA_CAU_HINH_GIO_QUAY` (409), `DU_LIEU_KHONG_HOP_LE` (400) | MuonTra |

**Bản hiện thực C2 (D03-V, 14/11/2026):** `AvailabilityService` và `AdvisoryLockService` nằm ở `QuanLyMuonTra.Modules.MuonTra.Infrastructure`, đăng ký Scoped trong `AddMuonTraModule`; `IBoTinhHanTra` có bản hiện thực `BoTinhHanTra` ở `MuonTra/Domain` (D04-V, 15/11/2026), đăng ký Scoped trong `AddMuonTraModule`.

Quy tắc dùng cho bên gọi (MuonTra, DanhMuc, BaoTri):

1. Chỉ gọi `LockPhongLoaiAsync` và `LockDanhSachPhongLoaiAsync` sau khi đã mở giao dịch; nếu không có giao dịch, hai phương thức ném `InvalidOperationException`.
2. Thứ tự lấy khóa: khóa dòng `sinh_vien` trước (chưa có cổng, thuộc C4), sau đó khóa các cặp (phòng, loại). Cần nhiều cặp thì gọi một lần `LockDanhSachPhongLoaiAsync`, không tự sắp xếp riêng.
3. Lấy khóa trước, rồi mới gọi `TinhKhaDungAsync` và kiểm tra điều kiện trong cùng giao dịch.
4. Khóa là `pg_advisory_xact_lock`: tự nhả khi giao dịch kết thúc; không dùng khóa mức phiên.
5. `TinhKhaDungAsync` dùng `IClock.UtcNow` và điều kiện `han_giu_cho > now`; luôn bảo đảm bất biến `khaDung ≥ 0` bằng `GREATEST(0, ...)` để không làm sai lệch điều kiện xét danh sách chờ (`khaDung == 0`).

Thao tác bắt buộc đi qua C2 (danh sách của ĐX-KT-13, KT 8.2):

| Thao tác làm giảm khả dụng | UC | Module gọi | Người cài |
|---|---|---|---|
| Duyệt phiếu yêu cầu | UC-06 | MuonTra | Vương (D07) |
| Giao trực tiếp; giao từ giữ chỗ của phiếu; giao từ giữ chỗ của đăng ký chờ | UC-07, UC-10 | MuonTra | Vương (D09) |
| Giữ chỗ cho SV đứng đầu danh sách chờ khi thiết bị về `SAN_SANG` và chuyển lượt kế tiếp | UC-10 | MuonTra | Vương (D13, D18) |
| Lập lịch bảo trì | UC-11 | BaoTri | Lợi (D13-N) |
| Ngưng sử dụng, thanh lý, xóa cứng thiết bị đang `SAN_SANG` | UC-12, UC-15 | DanhMuc, BaoTri | Lợi (D08-N, D16-N) |
| Sửa thiết bị làm đổi phòng hoặc loại | UC-12 | DanhMuc | Lợi |

## C5 — MuonTra reader tối thiểu, reader phiếu đầy đủ, provider tham chiếu và port MAT

| Cổng | Vị trí | Đầu vào → Đầu ra | Ranh giới giao dịch | Lỗi | Bên dùng |
|---|---|---|---|---|---|
| `IMuonTraReader.DemThietBiDangCamAsync` | `MuonTra.Contracts` | `string maSv` → `Task<int>`: Đếm số thiết bị đang cầm (`ket_qua_kiem_tra IS NULL`). Module `SinhVien` không tham chiếu trực tiếp `MuonTra.Contracts` để tránh chu trình; việc ghép thông tin thẻ SV do tầng Host/Api thực hiện | Chỉ đọc | Không ném; trả 0 nếu không có | Host, MuonTra |
| `IThamChieuMuonTraProvider` | `MuonTra.Contracts` | `CoThamChieuPhongAsync`, `CoThamChieuLoaiAsync`, `CoThamChieuThietBiAsync`, `CoThamChieuKhungPhatAsync` → `Task<bool>`: Hiện thực cổng kiểm tra tham chiếu cho `DanhMuc` và `QuyDinh` | Chỉ đọc | `DA_CO_LICH_SU_CHI_NGUNG_SU_DUNG` (409), `KHUNG_PHAT_DA_DUNG_KHONG_XOA` (409) | DanhMuc, QuyDinh |
| `IPhieuMuonReader.LayPhieuMuonAsync`, `LayChiTietAsync`, `LayChiTietTheoPhieuAsync`, `LayDsQuaHan30NgayAsync` | `MuonTra.Contracts` | Đọc phiếu mượn, chi tiết phiếu mượn và danh sách phiếu quá hạn 30 ngày (UC-09 bước 1) | Chỉ đọc | `KHONG_TIM_THAY` (404), `KHONG_DU_QUYEN` (403) | ViPham, MuonTra |
| `IPortGhiNhanMat.GhiNhanMatAsync` | `MuonTra.Contracts` | `(Guid maChiTietPhieu, Guid maNvNhanTra)` → `Task<bool>`: Đánh dấu `ket_qua_kiem_tra = 'MAT'`, chuyển thiết bị sang `DA_BAO_MAT` | Cùng giao dịch lập biên bản mất | `TRANG_THAI_KHONG_HOP_LE` (409) | ViPham |
| Bộ tính phí (Fee Engine) | `ViPham/Domain` | `SoNgayTre(hanTra, thoiDiem, anHanPhut)` → `int`; `PhiTre(soNgayTre, phiMoiNgay, giaTriHienHanh)` → `decimal`. `BoiThuongHuHong(giaTriHienHanh, tyLePhanTram)` → `decimal`; `BoiThuongMat(giaTriHienHanh)` → `decimal`. Đã có bản hiện thực `TinhPhi` (D04-V, 15/11/2026) | Hàm thuần | Không ném lỗi | ViPham (Vương bàn giao Khôi D14) |

**Bản hiện thực port MAT (D15-V):** `PortGhiNhanMat` nằm ở `QuanLyMuonTra.Modules.MuonTra.Infrastructure`, đăng ký Scoped trong `AddMuonTraModule`. `GhiNhanMatAsync(maChiTietPhieu, maNvNhanTra)` phải chạy trong giao dịch của bên gọi (không có giao dịch thì ném `InvalidOperationException`); bên gọi tự khóa dòng `sinh_vien` trước. Trả `true` khi đã ghi `MAT` (ngày trả `NULL`, thiết bị `DA_BAO_MAT`, xét đóng phiếu), `false` khi không có chi tiết; ném `409 TRANG_THAI_KHONG_HOP_LE` khi chi tiết đã có kết quả hoặc thiết bị không còn `DANG_DUOC_MUON`.

## C9 — Cấp lượt FIFO cùng giao dịch

| Cổng | Vị trí | Đầu vào → Đầu ra | Ranh giới giao dịch | Lỗi | Bên dùng |
|---|---|---|---|---|---|
| `IFifoService.CapLuotChoAsync` | `MuonTra.Contracts` | `(Guid maPhong, Guid maLoai)` → `Task<DangKyChoDto?>`: Khi thiết bị về `SAN_SANG`, cấp giữ chỗ 30 phút cho SV đứng đầu hàng chờ `DANG_CHO`, chuyển sang `DA_THONG_BAO` | Cùng giao dịch của thao tác kích hoạt, sau khóa tư vấn C2 | Lỗi làm hoàn tác toàn bộ giao dịch kích hoạt | MuonTra, BaoTri |
| Ranh giới J4 | `MuonTra` | Job J4 (`HetHanGiuChoJob`, D18-V) quét định kỳ yêu cầu `DA_DUYET` và đăng ký `DA_THONG_BAO` có `han_giu_cho <= now`, chuyển `HET_HAN`, phát sự kiện `GiuChoHetHanEvent` và gọi `IFifoService` chuyển lượt | Giao dịch riêng của job | Không ném | Job nền J4 |
| `GiuChoHetHanEvent` | `MuonTra.Contracts` | Record: `(string MaSv, string? MaYeuCau, string? MaDangKy, DateTimeOffset ThoiDiemHetHan)` (K-73; đúng một trong `MaYeuCau`/`MaDangKy` có giá trị). Phát trước khi commit cùng giao dịch để `ViPham` ghi vi phạm `KHONG_DEN_NHAN` | Cùng giao dịch | Không ném | ViPham (gói C10) |

**Bản hiện thực C9 (D13-V, 26/11/2026):** `FifoService` nằm ở `QuanLyMuonTra.Modules.MuonTra.Infrastructure`, đăng ký Scoped trong `AddMuonTraModule`. `DangKyChoDto.MaDangKy` là `string`. Bên gọi phải gọi `IFifoService.CapLuotChoAsync(maPhong, maLoai, ct)` trong giao dịch của thao tác kích hoạt, sau khi thiết bị đã `SAN_SANG` (hoặc giữ chỗ cũ đã nhả) và đã `SaveChanges`; trước đó đã khóa dòng SV (nếu có) rồi khóa cặp `(maPhong, maLoai)`. Mỗi lần gọi cấp tối đa một giữ chỗ; trả `null` khi không có khả dụng hoặc không có người chờ; không có giao dịch thì ném `InvalidOperationException`.

**Bản hiện thực J4 (D18-V):** `HetHanGiuChoJob` nằm ở `QuanLyMuonTra.Modules.MuonTra.Application`, đăng ký `IJob` Scoped trong `AddMuonTraModule`; nguồn hết hạn được xử lý từng phần tử trong savepoint (khóa dòng SV → kiểm lại nguồn → khóa cặp phòng-loại → `HetHan()` → phát `GiuChoHetHanEvent` → `CapLuotChoAsync`). Biên: `han_giu_cho <= now` (đề xuất D18-Q1, chờ nhóm xác nhận).

## Ngoài phạm vi D01-V

`IThietBiService`, `IThamChieuDanhMucProvider`, `IThamChieuKhungPhatProvider` thuộc gói C3 (Lợi). Reader và quyền phòng, reader nợ, `IQuyenMuonService` thuộc gói C4 (Khôi). Outbox, runner job, bộ nhận `GiuChoHetHan` thuộc C7, C8, C10 (Khôi).
