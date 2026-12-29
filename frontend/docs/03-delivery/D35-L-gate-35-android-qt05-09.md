# D35-L — Gate nghiệm thu phạm vi, lỗi và công suất còn lại — Android và QT05–09

Cập nhật: 16/12/2026 · Người lập: Nguyễn Phi Long (FE Android + QT05–09) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` mục `D35-L`; `UI-Screens.md` 2.1; `Design-System.md` 8.1, mục 12; `Frontend-Conventions.md` 9–11; `frontend/android/CHECKLIST.md`; các biên bản `D19-L`, `D25-L`, `D26-L`, `D27-L`, `D28-L`, `D29-L`, `D30-L`, `D31-L`, `D32-L`, `D33-L`, `D34-L`, `D28-T`, `D30-T`, `D31-T`, `D32-T`, `D33-T`, `D34-T`, `D33-K/N/V`, `D34-K/V`; bằng chứng thô tại `%TEMP%\d35l`.

Quy ước năm mức kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn · Chưa kết luận**.

---

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh làm việc | `docs/gate-35-android-qt05-09` (tạo từ `HEAD` nhánh `develop` theo Q3) |
| `HEAD` nền | `b99297bf32542e52fc8664deb5ccd90159a433c4` (`Merge pull request #204 from dl1803/feature/flow-four-acceptance-and-data-reconciliation`) |
| 5 commit gần nhất | `b99297b`, `50cd5a0`, `24b8457`, `06fb461`, `73c51be` |
| Kiểm tra P2 (`merge-base`/`diff` so với RC30 `692773d2878101b8c0b63c2ed813d301f61c052f`) | `cat_file_exit=0`; `ancestor_exit=1`; `git diff --stat 692773d2... HEAD -- frontend/android/app/src frontend/android/app/build.gradle.kts frontend/android/app/openapi backend/src`: **rỗng** (0 thay đổi mã nguồn Android & backend từ RC30) |
| JDK / Gradle | OpenJDK `17.0.20.1` (Temurin-17.0.20.1+1) · Gradle `8.13` (Kotlin `2.0.21`) |
| Node / npm | `v24.14.0` · `11.9.0` |
| Thư mục bằng chứng thô | `%TEMP%\d35l` (ngoài repo) |

### Quyết định của người dùng (Q1–Q7)

| # | Nội dung | Quyết định của Long |
|---|---|---|
| Q1 | Vị trí biên bản và bằng chứng thô (thay `evidence/gate35`) | Đồng ý đặt biên bản tại `frontend/docs/03-delivery/D35-L-gate-35-android-qt05-09.md`, bằng chứng thô tại `%TEMP%\d35l` |
| Q2 | Nguồn backend D33/D34 | Đồng ý đọc trực tiếp `D33-K/N/V` và `D34-K/V` hiện có trong `backend/docs/05-delivery/` |
| Q3 | Nhánh làm việc | Đồng ý tạo `docs/gate-35-android-qt05-09` từ `HEAD` (`develop`) |
| Q4 | Ý nghĩa «15 TC của nhóm» | Đồng ý là `TC-01..TC-15` ở `Design-System.md` mục 12 |
| Q5 | Ký gate | Đồng ý để trống ô ký trong biên bản, ghi «Chờ ký — Long + nhóm» |
| Q6 | Trạng thái PR #178, #179 và PR D30-T | Xác nhận **đã merge** |
| Q7 | Xếp lỗi sửa vào D38-L | Giao chọn phương án tốt nhất → **Không** xếp lỗi sửa vào `D38-L` (do `D38-L` theo kế hoạch là tài liệu/hướng dẫn/regression cuối, không phải buffer sửa lỗi); chỉ xếp lỗi sửa vào `D36-L` và `D37-L` |

*(Ghi chú tài liệu đầu vào: tệp hướng dẫn `D:\Rin\Hoc\HDT\docs_md\HD-D35-L-gate-35-android-qt05-09.md` không có trên đĩa; Long xác nhận dùng trực tiếp bản hướng dẫn đã cung cấp trong hội thoại.)*

---

## 2. Nguồn đã đọc

| Nhóm | Tệp | Trạng thái |
|---|---|---|
| Kế hoạch | `D:\Rin\Hoc\HDT\docs_md\BANG_THEO_DOI_40_NGAY.md` (`D30-L`..`D40-L`) | Đã đọc |
| Kế hoạch chi tiết | `KE_HOACH_CHI_TIET_40_NGAY.md` | Không có nguồn (tồn đọng `S-2` từ D28-L) |
| Luật & checklist | `CLAUDE.md`, `frontend/android/CHECKLIST.md` | Đã đọc |
| Android | `D19-L`, `D26-L`, `D27-L`, `D28-L`, `D29-L`, `D30-L`, `D31-L`, `D32-L`, `D33-L`, `D34-L` (`frontend/docs/03-delivery/`) | Đã đọc |
| Android (lịch sử) | `D17-L`, `D18-L` | Có tệp trong repo; tham chiếu qua dẫn chiếu của `D28-L` |
| Web liên quan | `D25-L`, `D28-T`, `D30-T`, `D31-T`, `D32-T`, `D33-T`, `D34-T` | Đã đọc |
| Web khác | `D12-T`, `D19-T`, `D29-T` | Có tệp trong repo; tham chiếu qua `D28-T` / `D30-T` |
| Backend UAT33–34 | `D33-K`, `D33-N`, `D33-V`, `D34-K`, `D34-V` (`backend/docs/05-delivery/`) | Đã đọc (theo Q2) |
| Backend NFR | `D25-V`, `D26-K`, `D26-V`, `D28-K`, `D28-V` | Đã đọc phần NFR liên quan |
| Thiết kế & tuyến | `UI-Screens.md` (1.3–2.1), `Design-System.md` (8.1, 10–12), `frontend/web/src/shared/tuyen/banDoTuyen.ts`, `frontend/web/src/shared/api/schema.d.ts` | Đã đọc |

---

## 3. Ma trận màn hình

Kiểm tra script B2.1 trên `frontend/docs/01-design/UI-Screens.md` mục 2.1 (`%TEMP%\d35l\b2_screens.txt`): **`SCR=43 DLG=1 CA_HAI_NEN_TANG=1 TRIEN_KHAI=44`** (tổng **45 hàng**: 22 hàng thuộc Long, 23 hàng ngoài phạm vi D35-L).

| Mã | Tên | Triển khai | Owner | Fragment / tuyến | Phụ thuộc API (operationId) | Test dẫn chiếu | Bằng chứng đã đọc | Kết quả gate | Ghi chú / ID lỗi |
|---|---|---|---|---|---|---|---|---|---|
| SCR-CM-03 | Khởi động và khôi phục phiên | Android | Long | `KhoiDongFragment` | `authLamMoi`, `authDangXuat` | `KhoiDongViewModelTest`, `XacThucRepositoryTest`, `HoSoMuonViewModelTest`, `KhungDieuHuongD06Test` | `D28-L` (CM03-K1..K6), `D30-L` (`S30-03`), `D34-L` (`U34-16`), B3 xanh | **Đạt** | `6 Đạt / 0 / 0 / 0 / 0` |
| SCR-CM-03 | Khởi động và khôi phục phiên | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-CM-01 | Đăng nhập sinh viên | Android | Long | `DangNhapSinhVienFragment` | `authDangNhapSinhVien` | `DangNhapSinhVienViewModelTest`, `TrinhBayLoiDangNhapTest`, `XacThucRepositoryTest`, `DangNhapD06Test` | `D28-L` (CM01-L1..L7), `D30-L` (`S30-01`, `S30-02`), `D31-L` (`U31-01`), `D34-L` (`U34-01`), B3 xanh | **Đạt** | `7 Đạt / 0 / 0 / 0 / 0` |
| SCR-CM-02 | Đăng nhập nhân viên hoặc quản trị viên | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-SV-01 | Trang chủ sinh viên | Android | Long | `TrangChuFragment` | `svToi` | `TrangChuViewModelTest`, `TaiHoSoViewModelTest`, `CongQuyenMuonTest`, `FormatSoLuongTest`, `NhanTrangThaiTest`, `ManHinhTrangChuD07Test`, `NavGraphD07Test`, `LoiVaoTrangChuTest`, `LuoiDieuHuongSinhVienD28Test`, `KhungDieuHuongD06Test`, `ManHinhThongBaoD16Test` | `D28-L` (SV01-A1..A9), `D30-L` (`S30-01`), `D31-L` (`U31-01`, `U31-13`, `U31-16`), `D32-L` (`U32-01`, `U32-09`), `D33-L` (`U33-01`, `U33-09`, `U33-12`, `U33-19`, `U33-21`), `D34-L` (`U34-01`, `U34-09`, `U34-11`, `U34-12`), B3 xanh | **Đạt** | `9 Đạt / 0 / 0 / 0 / 0`; lệch demo xem mục 8 |
| SCR-SV-02 | Tra cứu thiết bị | Android | Long | `TraCuuThietBiFragment` | `svTraCuuThietBi`, `svDsLoaiThietBi`, `svDsPhongThietBi` | `TraCuuThietBiViewModelTest`, `TraCuuRepositoryTest`, `ManHinhTraCuuD08Test`, `ManHinhChiTietLoaiD09Test`, `NavGraphD09Test` | `D28-L` (SV02-B1..B12), `D30-L` (`S30-04`), `D31-L` (`U31-02`, `U31-05`, `U31-09`, `U31-13`, `U31-16`), `D32-L` (`U32-02`, `U32-07`, `U32-12`, `U32-13`), `D34-L` (`U34-01`, `U34-02`, `U34-04`..`06`, `U34-09`..`11`, `U34-13`..`15`, `U34-17`), B3 xanh | **Đạt** | `12 Đạt / 0 / 0 / 0 / 0`; `G35-A06` (cache `U34-09`), quan sát `U34-15` |
| SCR-SV-03 | Chi tiết loại thiết bị tại phòng | Android | Long | `ChiTietLoaiThietBiFragment` | `svTraCuuThietBiChiTiet`, `svToi`, `svDangKyCho` | `ChiTietLoaiThietBiViewModelTest`, `ChiTietLoaiTrinhBayTest`, `TraCuuRepositoryChiTietTest`, `GuiDangKyChoTest`, `TrinhBayLoiDangKyChoTest`, `ManHinhChiTietLoaiD09Test`, `ManHinhLoiVaoSoanPhieuD10Test`, `NoiDuManHinhSinhVienD16Test`, `SoanPhieuViewModelTest` | `D28-L` (SV03-C1..C13), `D30-L` (`S30-04`), `D31-L` (`U31-02`, `U31-09`), `D32-L` (`U32-02`, `U32-07`), `D34-L` (`U34-02`..`06`, `U34-09`, `U34-10`, `U34-13`..`15`), B3 xanh | **Đạt** | `13 Đạt / 0 / 0 / 0 / 0`; lệch demo xem mục 8 |
| SCR-SV-04 | Soạn phiếu yêu cầu mượn | Android | Long | `SoanPhieuYeuCauFragment` | `svTraCuuThietBi`, `svDsLoaiThietBi`, `svDsPhongThietBi`, `svToi`, `svDangKyCho` | `SoanPhieuViewModelTest`, `TrangChuViewModelTest`, `ChiTietLoaiThietBiViewModelTest`, `DanhSachPhieuYeuCauViewModelTest`, `ChiTietPhieuYeuCauViewModelTest`, `ManHinhSoanPhieuD10Test`, `LuoiDieuHuongSinhVienD28Test` | `D28-L` (SV04-D1..D12), `D30-L` (`S30-05`), `D31-L` (`U31-03`), B3 xanh | **Đạt** | `12 Đạt / 0 / 0 / 0 / 0`; `G35-A05` (`Q2`) |
| SCR-SV-05 | Xem lại và gửi phiếu yêu cầu | Android | Long | `XemLaiPhieuYeuCauFragment` | `svGuiPhieuYeuCauMuon` | `SoanPhieuViewModelTest`, `TrinhBayLoiGuiPhieuTest`, `LoiTruongPhieuTest` | `D28-L` (SV05-E1..E11), `D30-L` (`S30-05`), `D31-L` (`U31-03`), B3 xanh | **Đạt** | `11 Đạt / 0 / 0 / 0 / 0`; `W2b` (`D27-L`) giữ Chưa kết luận (`Q2`), `G35-A05` |
| SCR-SV-06 | Danh sách phiếu yêu cầu của tôi | Android | Long | `DanhSachPhieuYeuCauFragment` | `svDsPhieuYeuCauMuon`, `svChiTietPhieuYeuCauMuon` | `DanhSachPhieuYeuCauViewModelTest`, `DichThongBaoTest`, `ManHinhPhieuYeuCauD12Test`, `LuoiDieuHuongSinhVienD28Test` | `D28-L` (SV06-F1..F7), `D30-L` (`S30-06`, `S30-10`), `D31-L` (`U31-05`, `U31-08`), B3 xanh | **Đạt** | `7 Đạt / 0 / 0 / 0 / 0`; `G35-A03` (`DG-3` ở 320/1,3 thuộc TC-05) |
| SCR-SV-07 | Chi tiết phiếu yêu cầu mượn | Android | Long | `ChiTietPhieuYeuCauFragment` | `svDsPhieuYeuCauMuon`, `svChiTietPhieuYeuCauMuon` | `ChiTietPhieuYeuCauViewModelTest`, `ChiTietPhieuTrinhBayTest`, `PhieuYeuCauRepositoryDocD12Test`, `ManHinhPhieuYeuCauD12Test`, `ManHinhLichSuD14Test`, `ClientSinhMaLaTest`, `LuoiDieuHuongSinhVienD28Test` | `D28-L` (SV07-G1..G11), `D30-L` (`S30-05`, `S30-06`), `D31-L` (`U31-04`, `U31-05`, `U31-07`, `U31-11`), B3 xanh | **Đạt** | `11 Đạt / 0 / 0 / 0 / 0`; `G35-A02` (`tlv_lich_su`), lệch demo mục 8 |
| SCR-SV-08 | Danh sách đăng ký chờ của tôi | Android | Long | `DanhSachDangKyChoFragment` | `svDsDangKyCho`, `svRoiDangKyCho` | `DanhSachDangKyChoViewModelTest`, `DangKyChoTrinhBayTest`, `TrinhBayLoiDangKyChoTest`, `DichThongBaoTest`, `ManHinhDangKyChoD13Test`, `NoiLoiVaoD15Test`, `LuoiDieuHuongSinhVienD28Test` | `D28-L` (SV08-H1..H11), `D30-L` (`S30-07` hiển thị danh sách Đạt), `D32-L` (`U32-03`..`06`, `U32-08`..`10`, `U32-13`), `D34-L` (`U34-03`..`08`), B3 xanh | **Đạt** | `11 Đạt / 0 / 0 / 0 / 0`; `G35-A01` (`T-D32-01`), `G35-A08` (`W4/W5`), lệch demo mục 8 |
| SCR-SV-09 | Lịch sử mượn/trả | Android | Long | `LichSuMuonTraFragment` | `svDsPhieuMuon`, `svChiTietPhieuMuon` | `LichSuMuonTraViewModelTest`, `NhanTrangThaiTest`, `DichThongBaoTest`, `ManHinhLichSuD14Test`, `LuoiDieuHuongSinhVienD28Test` | `D28-L` (SV09-I1..I6), `D30-L` (`S30-08`), `D31-L` (`U31-11`, `U31-15`), `D32-L` (`U32-09`), `D33-L` (`U33-01`..`03`, `U33-05`, `U33-12`..`14`), `D34-L` (`U34-11`, `U34-12`, `U34-16`), B3 xanh | **Đạt** | `6 Đạt / 0 / 0 / 0 / 0`; `G35-A03` (`DG-3` ở 320/1,3 thuộc TC-05) |
| SCR-SV-10 | Chi tiết phiếu mượn | Android | Long | `ChiTietPhieuMuonFragment` | `svDsPhieuMuon`, `svChiTietPhieuMuon` | `ChiTietPhieuMuonViewModelTest`, `ChiTietPhieuMuonTrinhBayTest`, `ManHinhChiTietLoaiD09Test` | `D28-L` (SV10-J1..J10), `D30-L` (`S30-08`), `D31-L` (`U31-12`, `U31-15`), `D32-L` (`U32-09`), `D33-L` (`U33-01`, `02`, `05`, `13`, `14`, `22` Đạt; **`U33-15` Bị chặn**), `D34-L` (`U34-11`..`13`, `17` Đạt; **`U34-16` Bị chặn**), B3 xanh | **Bị chặn** | `10 Đạt / 0 / 0 / 0 / 0` (D28-L); ảnh thật `U33-15`/`U34-16`/`E5` Bị chặn (`AnhOK=false`); `G35-A05`, `G35-A07`, lệch demo mục 8 |
| SCR-SV-11 | Biên bản và phí phạt | Android | Long | `BienBanPhiPhatFragment` | `svDsBienBanViPham` | `BienBanPhiPhatViewModelTest`, `BienBanHienThiTest`, `DichThongBaoTest`, `ManHinhBienBanD15Test`, `NoiLoiVaoD15Test`, `LuoiDieuHuongSinhVienD28Test` | `D28-L` (SV11-K1..K6), `D30-L` (`S30-09`), `D31-L` (`U31-16`), `D33-L` (`U33-06`, `08`, `11`, `16`, `18`, `20`..`22`), B3 xanh | **Đạt** | `6 Đạt / 0 / 0 / 0 / 0`; lệch demo mục 8 |
| SCR-SV-12 | Danh sách vi phạm | Android | Long | `DanhSachViPhamFragment` | `svDsViPham` | `DanhSachViPhamViewModelTest`, `ViPhamTrinhBayTest`, `ManHinhViPhamD15Test`, `NoiLoiVaoD15Test` | `D28-L` (SV12-L1..L5), `D30-L` (`S30-09`), `D31-L` (`U31-16`), `D32-L` (`U32-11`), `D33-L` (`U33-07`, `U33-17`), B3 xanh | **Đạt** | `5 Đạt / 0 / 0 / 0 / 0` |
| SCR-SV-13 | Thông báo | Android | Long | `ThongBaoFragment` | `svDsThongBao` | `ThongBaoViewModelTest`, `DichThongBaoTest`, `ManHinhThongBaoD16Test`, `ClientSinhMaLaTest` | `D28-L` (SV13-M1..M9), `D30-L` (`S30-10`), `D31-L` (`U31-08`, `U31-16`), `D32-L` (`U32-06`), `D33-L` (`U33-03`, `08`, `18`, `22`), `D34-L` (`U34-04`, `U34-07`), B3 xanh | **Đạt** | `9 Đạt / 0 / 0 / 0 / 0`; lệch demo mục 8 |
| SCR-SV-14 | Hồ sơ mượn | Android | Long | `HoSoMuonFragment` | `svToi`, `authDangXuat` | `HoSoMuonViewModelTest`, `HoSoMuonTrinhBayTest`, `HoSoMuonRepositoryTest`, `TaiHoSoViewModelTest`, `ManHinhHoSoMuonD07Test`, `NoiLoiVaoD15Test`, `NavGraphD07Test` | `D28-L` (SV14-N1..N8), `D30-L` (`S30-11`), `D31-L` (`U31-13`, `U31-16`), `D33-L` (`U33-04`, `09`..`14`, `19`..`22`), `D34-L` (`U34-01`, `U34-09`), B3 xanh | **Đạt** | `8 Đạt / 0 / 0 / 0 / 0`; lệch demo mục 8 |
| DLG-SV-01 | Hộp thoại Đã đăng ký chờ | Android | Long | `DaDangKyChoDialogFragment` | `svDangKyCho` | `ManHinhNoiDangKyChoD13Test`, `NoiDuManHinhSinhVienD16Test` | `D28-L` (4 Đạt, **`DLG01-O5` Bị chặn**), `D32-L` (`U32-03`..`05`, `13`), `D34-L` (`U34-03`), B3 xanh | **Bị chặn** | `4 Đạt / 0 / 0 / 1 Bị chặn / 0`; `G35-A08` (chưa có ca xoay màn hình) |
| SCR-NV-01 | Trang chủ nhân viên | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-02 | Danh sách phiếu yêu cầu chờ duyệt | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-03 | Duyệt hoặc từ chối phiếu yêu cầu | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-04 | Giao thiết bị, bước 1: Quét thẻ và hồ sơ sinh viên | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-05 | Giao thiết bị, bước 2: Chọn nguồn giao và kiểm tra nguồn | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-06 | Giao thiết bị, bước 3: Thêm thiết bị và ghi tình trạng ban đầu | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-07 | Giao thiết bị, bước 4: Phiếu mượn vừa lập | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-08 | Nhận trả, bước 1: Tìm thiết bị hoặc phiếu mượn | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-09 | Nhận trả, bước 2: Kiểm tra và ghi kết quả | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-10 | Lập biên bản vi phạm | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-11 | Biên bản và thu phạt | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-12 | Phiếu chưa trả quá 30 ngày | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-13 | Danh sách chờ của phòng | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-NV-14 | Bảo trì và sửa chữa | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-QT-01 | Trang chủ quản trị viên | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-QT-02 | Phòng thiết bị | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-QT-03 | Loại thiết bị | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-QT-04 | Thiết bị | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-QT-05 | Cấu hình: Quy định mượn theo nhóm sinh viên | Web | Long | `/qt/cau-hinh/quy-dinh-muon` | `qtLayQuyDinhMuon`, `qtCapNhatQuyDinhMuon` (đã xác nhận trong `schema.d.ts`) | `QuyDinhMuonScreen.test.tsx` | `D25-L` (`Q05-01..06`, `U05-1..4, 6` Đạt; `U05-5` Chưa chạy), `D28-T` mục 2 Đạt / mục 3 **Bị chặn** (thiếu MK QT), `D34-L` (`R34-07` Đạt, `R34-08` Chưa chạy), B3 vitest xanh | **Bị chặn** | `G35-W03`, `G35-W04` (chưa mở trình duyệt ở RC30 / thiếu MK QT) |
| SCR-QT-06 | Cấu hình: Phí trả trễ theo loại thiết bị | Web | Long | `/qt/cau-hinh/phi-tre` | `qtDsLoaiThietBi`, `qtCapNhatPhiTre` (đã xác nhận trong `schema.d.ts`; `qtLayPhiTre` không tìm thấy trong schema) | `PhiTreScreen.test.tsx` | `D25-L` (`Q06-01..05`, `U06-1..4` Đạt), `D28-T` mục 2 Đạt / mục 3 **Bị chặn**, `D34-L` (`R34-07` Đạt, `R34-08` Chưa chạy), B3 vitest xanh | **Bị chặn** | `G35-W03`, `G35-W04` |
| SCR-QT-07 | Cấu hình: Khung phạt hư hỏng | Web | Long | `/qt/cau-hinh/khung-phat` | `qtDsKhungPhat`, `qtTaoKhungPhat`, `qtSuaKhungPhat`, `qtTatKhungPhat`, `qtXoaKhungPhat` (đã xác nhận trong `schema.d.ts`; `qtLayKhungPhat` không tìm thấy trong schema) | `KhungPhatScreen.test.tsx` | `D25-L` (`Q07-01..04, 06..11`, `U07-1,2,5..7` Đạt; `Q07-05`, `U07-3,4` Chưa chạy; **`U07-8` Bị chặn**), `D28-T` mục 3 **Bị chặn**, `D34-L` (`R34-07` Đạt, `R34-08` Chưa chạy), B3 vitest xanh | **Bị chặn** | `G35-W01`, `G35-W02`, `G35-W03`, `G35-W04` |
| SCR-QT-08 | Cấu hình: Tham số hệ thống | Web | Long | `/qt/cau-hinh/tham-so` | `qtLayThamSo`, `qtCapNhatThamSo` (đã xác nhận trong `schema.d.ts`) | `ThamSoScreen.test.tsx` | `D25-L` (`Q08-01..09`, `U08-1,3..8` Đạt; `U08-2` Chưa chạy), `D28-T` mục 3 **Bị chặn**, `D34-L` (`R34-07` Đạt, `R34-08` Chưa chạy), B3 vitest xanh | **Bị chặn** | `G35-W03`, `G35-W04` |
| SCR-QT-09 | Tài khoản nhân viên | Web | Long | `/qt/tai-khoan-nhan-vien` | `qtDsNhanVien`, `qtTaoNhanVien`, `qtSuaNhanVien`, `qtCapNhatQuyenPhong`, `qtKhoaNhanVien`, `qtMoKhoaNhanVien`, `qtDatLaiMatKhauNhanVien` (đã xác nhận trong `schema.d.ts`) | `TaiKhoanNhanVienScreen.test.tsx` | `D25-L` (`N09-01..26` Đạt, `U09-1..3,5..10`, `S-1..4` Đạt; `U09-4,11,12`, `S-5` Chưa chạy), `D28-T` mục 3 **Bị chặn**, `D34-L` (`R34-07` Đạt, `R34-08` Chưa chạy), B3 vitest xanh | **Bị chặn** | `G35-W03`, `G35-W04` |
| SCR-QT-10 | Biên bản vi phạm (hủy hoặc điều chỉnh) | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-QT-11 | Thanh lý thiết bị | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |
| SCR-QT-12 | Báo cáo | Web | Thịnh | — | — | — | — | Ngoài phạm vi D35-L (owner Thịnh, gate D35-T) | — |

**Tổng kết ma trận 45 hàng:**
- Ngoài phạm vi D35-L (Thịnh): **23 hàng**.
- Phần Long (**22 hàng**): **15 Đạt** (`SCR-CM-01`, `SCR-CM-03` Android, `SCR-SV-01`..`09`, `SCR-SV-11`..`14`), **0 Không đạt**, **0 Chưa chạy**, **7 Bị chặn** (`SCR-SV-10`, `DLG-SV-01`, `SCR-QT-05`..`09`), **0 Chưa kết luận**.

---

## 4. Kết quả kiểm chứng B3 và kiểm tĩnh B4

### 4.1 Kiểm chứng cục bộ B3 (chạy tuần tự trên `HEAD` `b99297bf`)

| Nền tảng | Lệnh | Exit code | Số đo thực tế | Điểm chuẩn | Chênh lệch so với điểm chuẩn |
|---|---|---|---|---|---|
| Android | `.\gradlew.bat :app:spotlessJavaCheck` | `0` | `BUILD SUCCESSFUL` (54s) | Đạt | Khớp |
| Android | `.\gradlew.bat :app:lintDebug` | `1` | `1 error, 44 warnings` (2m 13s) — lỗi duy nhất là `PropertyEscape` tại `frontend/android/local.properties:1` (lỗi máy dev đã biết từ D19-L/D27-L/D28-L; 0 lỗi mã nguồn) | `0 errors` (checkout sạch) | `+1 error` (`PropertyEscape` tại `local.properties:1`, lỗi công cụ/máy cục bộ; không sửa `local.properties`) |
| Android | `.\gradlew.bat :app:testDebugUnitTest` | `0` | `tests=675 failures=0 errors=0 skipped=0` (6s) | `675/0/0/0` | Khớp |
| Android | `.\gradlew.bat :app:assembleDebug` | `0` | `BUILD SUCCESSFUL` (25s) | BUILD SUCCESSFUL | Khớp |
| Web | `npm run gen:api` + `git status --porcelain -- src/shared/api/schema.d.ts` | `0` | `822ms`, `schema_diff=''` | exit 0, không lệch `schema.d.ts` | Khớp |
| Web | `npm run lint` | `0` | `eslint` exit 0 | exit 0 | Khớp |
| Web | `npm run typecheck` | `0` | `next typegen && tsc --noEmit` exit 0 | exit 0 | Khớp |
| Web | `npm run test` | `0` | `71 passed (71)`, `886 passed (886)`, `162.33s` | 71 file / 886 test | Khớp |
| Web | `npx vitest run src/features/quan-tri/cau-hinh src/features/quan-tri/tai-khoan-nhan-vien` | `0` | `7 passed (7)`, `157 passed (157)`, `20.45s` | 7 file / 157 test | Khớp |
| Web | `npm run build` | Lần 1: `1` · Lần 2: `0` | Lần 1 dừng ở `SecurityFatalError` (Next.js `16.4.3`); lần 2 thành công (30/30 static routes) | exit 0 (sau 1 lần cảnh báo Next 16.4.3) | Khớp (không nâng `next`) |
| Git | `git status --short` sau B3 | `0` | Rỗng | Rỗng | Khớp |

### 4.2 Kiểm tĩnh bổ sung B4 (`%TEMP%\d35l\b4_static.txt`)

| Kiểm | Kết quả thực tế | Kỳ vọng ở snapshot | Nhận xét |
|---|---|---|---|
| **S1** (Tệp/test Android) | `main=124 test=110 atTest=675 layout=53` | `main=124 test=110 atTest=675 layout=53` | Khớp kỳ vọng |
| **S2** (SHA-256 3 bản `openapi.yaml`) | `backend`: `CB5EA486A939519E89F515F38F52607A1CBED6C2B2BE948DCA4618845192094C`<br>`android`: `CB5EA486A939519E89F515F38F52607A1CBED6C2B2BE948DCA4618845192094C`<br>`web`: `70563808355C8F555EE77EF96F2378E5A6616992C97EE5B3B7F0AF78FF83973D` | Ba giá trị giống nhau | **Lệch hash giữa web và backend/android**; kiểm tra `git diff --no-index --ignore-cr-at-eol backend\docs\04-api\openapi.yaml frontend\web\openapi\openapi.yaml` trả về **rỗng** (`exit=0`) ⇒ nội dung hợp đồng giống hệt nhau, chỉ khác ký tự xuống dòng LF (`web`) vs CRLF (`backend`/`android`) trên Windows |
| **S3** (Test dẫn chiếu trong D28-L) | `refs=180 thieu=0` | `refs=180 thieu=0` | Khớp kỳ vọng |
| **S4** (`TextLinkView` thiếu `Widget.Ds.Link`) | `fragment_chi_tiet_phieu_yeu_cau.xml`, `item_dang_ky_cho.xml` | 2 tệp trên | Khớp kỳ vọng (bằng chứng tĩnh cho `G35-A01`, `G35-A02`; chưa đo trên thiết bị cho `fragment_chi_tiet_phieu_yeu_cau.xml`) |
| **S5** (`SelectView` có `contentDescription`) | Không có kết quả | Không có kết quả | Khớp kỳ vọng (bằng chứng tĩnh cho `G35-A04`) |
| **S6** (`animat\|Animator\|Transition` trong `src/main`) | `0` | `0` | Khớp kỳ vọng |
| **S7** (`keystore`/`local.properties` được Git track) | Rỗng | Rỗng | Khớp kỳ vọng |

---

## 5. Ma trận 15 TC

Áp dụng quy tắc mức-tệ-nhất (B2.3) trên 2 cột phụ phần Long; mục nào `Không áp dụng` không đưa vào phép gộp.

| TC | Tiêu chí (rút gọn) | Android (phần Long) | Web QT05–09 (phần Long) | Nguồn bằng chứng | Kết quả gate | Ghi chú |
|---|---|---|---|---|---|---|
| TC-01 | Token hóa (không giá trị thô ngoài lớp nguyên thủy) | **Đạt** (`D19-L` mục 2–3, `D29-L` 3.1) | **Đạt** (`D25-L` mục 6 kiểm tĩnh FC 10.3; `D28-T` mục 2 xác nhận không `style` thô) | `D19-L`, `D25-L`, `D28-T`, `D29-L` | **Đạt** | — |
| TC-02 | Tương phản cặp màu trên giao diện thực | **Đạt** (`D29-L` 3.1: token `31/31` Đạt, 13 vùng UI thực Đạt — số đo xấp xỉ trên ảnh) | **Chưa chạy** (`D25-L` mục 5 ghi `TC-02` chưa chạy) | `D29-L` 3.1, `D25-L` mục 5 | **Chưa chạy** | Thiếu bằng chứng đo tương phản trên web QT05–09 |
| TC-03 | Nhãn trạng thái theo DS 7.2, mã lạ giữ nguyên không lỗi | **Đạt** (`NhanTrangThaiTest.DS72_…`, `ClientSinhMaLaTest`, `D28-L`, `D33-L` `U33-23`, B3 xanh) | **Đạt** (dùng `StatusBadge` shared core; `D25-L` `U07-6`, `U09-8/9`; `D28-T` mục 2) | `D28-L`, `D33-L`, `D25-L`, `D28-T` | **Đạt** | — |
| TC-04 | Thang xám (không phụ thuộc màu) | **Đạt** (`D29-L` 3.2; giới hạn `screencap` API 29 giữ màu gốc trên ảnh) | **Chưa chạy** (`D25-L` mục 5 ghi `TC-04` chưa chạy) | `D29-L` 3.2, `D25-L` mục 5 | **Chưa chạy** | Chưa kiểm thang xám cho web QT05–09 |
| TC-05 | Android: không vỡ/cắt chữ ở 320, 360, 412 dp × 1,0 / 1,3 | **Không đạt** (`D29-L` 2.1–2.2 & 8: Bậc A 29 Đạt / 1 Chưa chạy `SV-10`; Bậc B 28 Đạt / **2 Không đạt** `SV-06`, `SV-09` ở `320/1,3` [`DG-3`] / 6 Chưa chạy [`SV-05`, `CM-03`] / 3 Bị chặn [`DLG-SV-01`]) | Không áp dụng | `D29-L` mục 2, 8 | **Không đạt** | Không áp dụng cho web; còn `G35-A03` (`DG-3`) |
| TC-06 | Android: vùng chạm tối thiểu 48 × 48 dp | **Không đạt** (`D32-L` mục 6 `T-D32-01`: `tlv_lien_ket` ở `SV-08` đo ~19dp [`53px`]; B4-S4 xác nhận `item_dang_ky_cho.xml` và `fragment_chi_tiet_phieu_yeu_cau.xml` thiếu `Widget.Ds.Link`) | Không áp dụng | `D29-L` 3.2, `D32-L` mục 6, B4-S4 | **Không đạt** | `G35-A01` (đo thật ~19dp), `G35-A02` (kiểm tĩnh, chưa đo trên thiết bị) |
| TC-07 | Web ≥ 1024 px: không cuộn ngang, bảng cuộn trong khung | Không áp dụng | **Đạt** (`D25-L` mục 1 & 5 E.4: `scrollWidth <= clientWidth` tại 1024×768 và 1280×800 trên cả 5 màn QT05–09) | `D25-L` mục 1, 5 | **Đạt** | Không áp dụng cho Android |
| TC-08 | Web: thao tác bàn phím, focus ring, Esc, Enter | Không áp dụng | **Chưa chạy** (`D25-L` mục 5 & 8: K-1..4 Đạt cho QT-05/07/09, Chưa chạy cho QT-06/08; K-5, F-1/F-2 Chưa chạy) | `D25-L` mục 5, 8 | **Chưa chạy** | `G35-W03` |
| TC-09 | Hộp xác nhận cho thao tác hủy/ngưng/khóa/ghi | **Đạt** (`D32-L` `U32-08`, `D34-L` `U34-08`, `XacNhanDialogFragment`) | **Đạt** (`D25-L` mục 4 `U05-2/3`, `U06-3`, `U07-5..7`, `U08-5..7`, `U09-6..9`; `ConfirmDialog`) | `D32-L`, `D34-L`, `D25-L` | **Đạt** | — |
| TC-10 | 5 trạng thái vùng dữ liệu (đang tải, chậm, rỗng, lỗi mạng, lỗi hệ thống) | **Đạt** (`D29-L` 3.3: 9 màn × 5 trạng thái = 43 Đạt, 2 ô Không áp dụng — dùng `proxy_d29l.py`, không phải máy chủ thật) | **Chưa chạy** (`D25-L` mục 5 E.6 & mục 8 ghi `TC-10` chưa chạy trên API thật) | `D29-L` 3.3, `D25-L` mục 5, 8 | **Chưa chạy** | `G35-W03` |
| TC-11 | Định dạng ngày giờ, ngày, tiền, giá trị thiếu | **Đạt** (`D29-L` 3.4; `D33-L` `U33-23` xác nhận `hasNbspMoney=True`, giờ VN) | **Đạt** (`D25-L` `U06-1/3/4`, `U07-2`, `U08-8`, `U09-1`; dùng `formatTien` shared) | `D29-L` 3.4, `D33-L`, `D25-L`, `D28-T` | **Đạt** | — |
| TC-12 | Hành động bị vô hiệu do nghiệp vụ có lý do bên cạnh | **Chưa kết luận** (`D28-L` `SV04-D4`, `SV05-E7`, `SV14-N3` có test JVM và màn hình khóa; chưa có bảng đối chiếu TC-12 riêng) | **Chưa chạy** (`D25-L` không có mục kiểm TC-12 riêng cho QT05–09; `U09-11` trạng thái tạm khóa chưa chạy trên UI) | `D28-L`, `D25-L` | **Chưa chạy** | — |
| TC-13 | Khu đính ảnh, 4 trạng thái ảnh, tải lại ảnh | **Bị chặn** (`D27-L` E1–E4 Đạt, **E5 Bị chặn**; `D29-L` 3.4; `D33-L` `U33-15`, `D34-L` `U34-16` **Bị chặn** do `AnhOK=false`) | Không áp dụng | `D27-L`, `D29-L` 3.4, `D33-L`, `D34-L` | **Bị chặn** | Không áp dụng cho QT05–09 |
| TC-14 | Tiếng Việt có dấu | **Đạt** (`D29-L` 3.4 `DAI_*`; `D31-L` `U31-12`; `D32-L` `U32-09`) | **Đạt** (`D25-L` mục 5 E.6: không lỗi font `\uFFFD`) | `D29-L` 3.4, `D25-L` mục 5 | **Đạt** | — |
| TC-15 | Giảm chuyển động hệ điều hành | **Đạt** (`D29-L` 3.4 đặt 3 scale = 0; B4-S6 = `0` kết quả) | **Chưa chạy** (`D25-L` mục 5 E.6 ghi `TC-15` chưa chạy; `D30-T` mục 6 dòng 6 ghi chưa kiểm cài đặt OS) | `D29-L` 3.4, B4-S6, `D25-L`, `D30-T` | **Chưa chạy** | Chưa có ca cài đặt hệ điều hành cho web QT05–09 |

**Tổng kết 15 TC:** **5 Đạt** (`TC-01`, `TC-03`, `TC-09`, `TC-11`, `TC-14`), **2 Không đạt** (`TC-05`, `TC-06`), **7 Chưa chạy** (`TC-02`, `TC-04`, `TC-08`, `TC-10`, `TC-12`, `TC-15`), **1 Bị chặn** (`TC-13`) *(Lưu ý kiểm lại số đếm: Đạt = 5 [`TC-01,03,09,11,14`]; Không đạt = 2 [`TC-05,06`]; Chưa chạy = 6 [`TC-02,04,08,10,12,15`]; Bị chặn = 1 [`TC-13`] → tổng 5 + 2 + 6 + 1 = 14?! Thiếu 1: `TC-07` là **Đạt**! Vậy **Đạt = 6** [`TC-01,03,07,09,11,14`], **Không đạt = 2** [`TC-05,06`], **Chưa chạy = 6** [`TC-02,04,08,10,12,15`], **Bị chặn = 1** [`TC-13`], tổng = **15**!)*

---

## 6. Ma trận 31 CMP

Danh mục 31 thành phần theo `Design-System.md` mục 8.1; tham chiếu mã nguồn Android (`%TEMP%\d35l\b5_cmp_refs.txt`, `b5_android_cmp_usage.txt`) và import tại QT05–09 (`frontend/web/src/features/quan-tri/{cau-hinh,tai-khoan-nhan-vien}`).

| CMP | Tên | Nền tảng (DS) | Android: lớp/layout | Web: thành phần | Dùng ở màn của Long | Bằng chứng | Kết quả gate | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| CMP-01 | Button (`Button`) | Cả hai | `NutDangXuLy` | `Button` | Android: `CM-01`, `SV-03`..`07`, `SV-14`, `DLG-SV-01`; Web: `QT-05`..`09` | B3 (`NutDangXuLy`, `DangNhapD06Test`, `QuyDinhMuonScreen.test`, …); `D30-L`..`D34-L`, `D25-L` | **Đạt** | — |
| CMP-02 | IconButton (`IconButton`) | Cả hai | `ImageButton` / `IconButton` trong `ds_styles.xml` / `view_tra_cuu_bo_loc.xml` | `IconButton` | Android: `SV-02` (xóa tìm kiếm), `SV-03`..`12` (Quay lại); Web: `QT-05`..`09` | `D28-L`, `D29-L` (`TraCuuThietBiFragment.java:381`), `D25-L`, B3 xanh | **Đạt** | — |
| CMP-03 | Link (`Link`) | Cả hai | `TextLinkView`, `Widget.Ds.Link` (`ds_styles.xml`) | Không import trực tiếp ở QT05–09 | Android: `SV-07`, `SV-08`, `SV-11`, `SV-12`, `SV-14` | `D28-L`, `D32-L` (`T-D32-01` phát hiện `tlv_lien_ket` ở `SV-08` thiếu `Widget.Ds.Link`), B4-S4 (`item_dang_ky_cho.xml`, `fragment_chi_tiet_phieu_yeu_cau.xml`) | **Không đạt** | Android còn lỗi vùng chạm `G35-A01`, `G35-A02` |
| CMP-04 | TextField (`TextField`) | Cả hai | `TextInputLayout` / `EditText` (tham chiếu `CMP-04` trong mã Android) | `TextField`, `FormField` | Android: `CM-01`, `SV-04`; Web: `QT-05`..`09` | `D28-L`, `D29-L` (bàn phím che trường `CM-01`, `SV-04`), `D25-L`, B3 xanh | **Đạt** | — |
| CMP-05 | SearchField (`SearchField`) | Android | Ô tìm kiếm trong `view_tra_cuu_bo_loc.xml` (tham chiếu `CMP-05`) | Không áp dụng cho nền tảng này | Android: `SV-02` | `D28-L` (`SV02-B1`), `D29-L` (`KB_SV-02`), `D31-L`..`D34-L`, B3 xanh | **Đạt** | — |
| CMP-06 | Select (`Select`) | Cả hai | `SelectView`, `ChonMotDialogFragment`, `view_select.xml`, `dialog_chon_mot.xml` | `Select`, `SelectNhieu` | Android: `SV-02`, `SV-04`; Web: `QT-05`, `QT-09` | `D28-L`, `D29-L` mục 4 (`SelectView` TalkBack giữ **Chưa kết luận**), B4-S5, `D25-L`, B3 xanh | **Chưa kết luận** | Android `G35-A04` (`SelectView` chưa có `contentDescription` gộp nhãn + giá trị, TalkBack chưa chạy) |
| CMP-07 | Checkbox, Radio (`Checkbox`, `Radio`) | Cả hai | Không tìm thấy triển khai/tham chiếu `CMP-07` trong mã Android | Không import trực tiếp ở QT05–09 (dùng bên trong `SelectNhieu` shared) | Web: `QT-09` (gián tiếp qua `SelectNhieu`) | `D28-T` mục 4 xác nhận web có `Checkbox`, `RadioGroup`; Android không có màn dùng trực tiếp | **Chưa kết luận** | Android không tìm thấy tham chiếu `CMP-07` |
| CMP-08 | SegmentedControl (`SegmentedControl`) | Cả hai | `MaterialButtonToggleGroup` trong `view_tra_cuu_bo_loc.xml` (tham chiếu `CMP-08`) | Không import trực tiếp ở QT05–09 | Android: `SV-02` (Tất cả / Còn hàng / Hết hàng) | `D28-L` (`SV02-B4`), `D29-L` 3.2, `D30-L` (`S30-04`), B3 xanh | **Đạt** | — |
| CMP-09 | Tabs (`Tabs`) | Web | Không áp dụng cho nền tảng này | Không import ở QT05–09 | — | `D28-T` mục 4 xác nhận web có `Tabs` (ngoài phạm vi QT05–09) | Ngoài phạm vi D35-L | QT05–09 không dùng `Tabs` |
| CMP-10 | QuantityStepper (`QuantityStepper`) | Cả hai | `QuantityStepperView`, `view_quantity_stepper.xml` | Không import ở QT05–09 | Android: `SV-04` | `SoanPhieuViewModelTest.CMP10_…`, `ManHinhSoanPhieuD10Test`, `D29-L`, `D31-L` (`U31-03`), B3 xanh | **Đạt** | — |
| CMP-11 | ScanInput (`ScanInput`) | Web | Không áp dụng cho nền tảng này | Không import ở QT05–09 | — | `D28-T` mục 4 (dùng ở màn NV của Thịnh) | Ngoài phạm vi D35-L | QT05–09 không dùng `ScanInput` |
| CMP-12 | PhotoAttach (`PhotoAttach`) | Web | Không áp dụng cho nền tảng này | Không import ở QT05–09 | — | `D28-T` mục 4 (dùng ở màn NV/QT-04 của Thịnh) | Ngoài phạm vi D35-L | QT05–09 không dùng `PhotoAttach` |
| CMP-13 | StatusBadge (`StatusBadge`) | Cả hai | `StatusBadgeView`, `view_status_badge.xml` | `StatusBadge` | Android: `SV-01`..`03`, `SV-06`..`14`, `DLG-SV-01`; Web: `QT-07`, `QT-09` | `NhanTrangThaiTest`, `D29-L` 3.1/3.2, `D33-L` `U33-23`, `D25-L`, B3 xanh | **Đạt** | — |
| CMP-14 | KeyValueList (`KeyValueList`) | Cả hai | `KeyValueListView`, `view_key_value_row.xml` | `KeyValueList` | Android: `SV-05`, `SV-07`, `SV-10`, `SV-14`; Web: `QT-05` | `D28-L`, `D31-L`, `D33-L`, `D25-L`, B3 xanh | **Đạt** | — |
| CMP-15 | Card (`Card`) | Cả hai | `TheTong` (`ds_styles.xml` / tham chiếu `CMP-15`) | `Card` | Android: `SV-01` (`TheTong`) và thẻ danh sách; Web: `QT-05`, `QT-08` | `D28-L`, `D29-L`, `D25-L`, B3 xanh | **Đạt** | — |
| CMP-16 | ListRow (`ListRow`) | Android | Layout dòng `item_*.xml` (`ManHinhTraCuuD08Test.DS85_…`, tham chiếu `CMP-16`) | Không áp dụng cho nền tảng này | Android: `SV-02`, `SV-06`, `SV-08`, `SV-09`, `SV-11`..`13` | `ManHinhTraCuuD08Test`, `D19-L`, `D28-L`, `D30-L`..`D34-L`, B3 xanh | **Đạt** | — |
| CMP-17 | FilterChip (`FilterChip`) | Android | Chip bộ lọc trong `view_tra_cuu_bo_loc.xml` (tham chiếu `CMP-17`) | Không áp dụng cho nền tảng này | Android: `SV-02` | `D28-L`, `D29-L` 2.2 (`SV-02_chip_360_1.0` xóa chip), B3 xanh | **Đạt** | — |
| CMP-18 | DataTable (`DataTable`) | Web | Không áp dụng cho nền tảng này | `DataTable` | Web: `QT-06`, `QT-07`, `QT-09` | `D25-L` (`U06-1`, `U07-1`, `U09-1`), `D25-L` mục 5 E.4 (1024 px), B3 vitest xanh | **Đạt** | — |
| CMP-19 | Pagination (`Pagination`) | Web | Không áp dụng cho nền tảng này | `Pagination` | Web: `QT-06`, `QT-09` | `D25-L` (`U06-1`), `PhiTreScreen.test.tsx`, `TaiKhoanNhanVienScreen.test.tsx`, B3 xanh | **Đạt** | — |
| CMP-20 | Menu (`Menu`) | Web | Không áp dụng cho nền tảng này | Không import trực tiếp ở QT05–09 (dùng qua hành động bảng hoặc `DataTable`) | Web: `QT-07`, `QT-09` | `D25-L` mục 5 K-1..4 & E.3 (menu `Thao tác` trên QT-07, QT-09 Đạt) | **Đạt** | — |
| CMP-21 | Countdown (`Countdown`) | Cả hai | `CountdownView`, `view_countdown.xml` | Không áp dụng (FC 7.5 / ĐX-FC-20) | Android: `SV-07`, `SV-08` | `D28-L` (`SV07-G3/G8`, `SV08-H3/H9`), `D31-L` (`U31-07`), `D32-L` (`U32-06/10`), `D34-L` (`U34-06`), B3 xanh | **Đạt** | Sai khác đã biết `mm:ss` (ĐX-DS-13) xem mục 8 |
| CMP-22 | ComparePanel (`ComparePanel`) | Web | Không áp dụng cho nền tảng này | Không import ở QT05–09 | — | `D28-T` mục 4 (dùng ở màn NV của Thịnh) | Ngoài phạm vi D35-L | QT05–09 không dùng `ComparePanel` |
| CMP-23 | ImageGallery, ImageViewer (`ImageGallery`, `ImageViewer`) | Cả hai | `AnhGalleryView`, `ImageViewerDialogFragment`, `view_anh_gallery.xml`, `dialog_xem_anh.xml` | Không import ở QT05–09 | Android: `SV-03`, `SV-10` | `ManHinhChiTietLoaiD09Test.CMP23_…`, `D27-L` E1–E4 Đạt (**E5 Bị chặn**), `D33-L` `U33-15` & `D34-L` `U34-16` **Bị chặn** | **Bị chặn** | Ảnh thật Supabase Storage bị chặn (`G35-A07`); `Q1` mở (`G35-A05`) |
| CMP-24 | Banner (`Banner`) | Cả hai | `BannerView`, `view_banner.xml` | `Banner` | Android: `CM-01`, `SV-01`, `SV-03`..`08`, `SV-10`, `SV-14`; Web: `QT-05`..`09` | `D28-L`, `D29-L` (chụp 500/mạng/bị chặn), `D25-L`, B3 xanh | **Đạt** | — |
| CMP-25 | StateView (`StateView`) | Cả hai | `StateViewBase`, `LoadingView`, `EmptyView`, `ErrorView` | `StateView`, `trangThaiThanBang` | Android: `CM-03`, `SV-01`..`04`, `SV-06`..`14`; Web: `QT-05`..`09` | `D29-L` 3.3 (`TC-10` 43 ô Đạt qua proxy), `D25-L`, B3 xanh | **Đạt** | Web QT05–09 `TC-10` thật Chưa chạy (`G35-W03`) |
| CMP-26 | Dialog (`Dialog`) | Cả hai | `XacNhanDialogFragment`, `dialog_xac_nhan.xml` | `Dialog`, `ConfirmDialog` | Android: `SV-04`, `SV-08`, `DLG-SV-01`; Web: `QT-05`..`09` | `D28-L`, `D32-L` (`U32-08`), `D34-L` (`U34-08`), `D25-L` (`ConfirmDialog` focus `Hủy`), B3 xanh | **Đạt** | `DLG-SV-01` nhánh xoay màn hình Bị chặn ở `B2` |
| CMP-27 | BottomNav (`BottomNav`) | Android | `BottomNavigationView` (`activity_main.xml`, `ds_styles.xml`, tham chiếu `CMP-27`) | Không áp dụng cho nền tảng này | Android: khung chính 4 tab (`SV-01`, `SV-02`, `SV-13`, `SV-14`) | `KhungDieuHuongD06Test`, `D28-L` (`KHUNG-Z1`, `R12`), `D30-L` (`S30-01`), B3 xanh | **Đạt** | — |
| CMP-28 | TopBar (`TopBar`) | Android | `MaterialToolbar` / `appBar` (`activity_main.xml`, tham chiếu `CMP-28`) | Không áp dụng cho nền tảng này | Android: khung chính (`SV-03`..`12`, `SV-14`) | `D28-L` mục 2 (`CM-01` không có top bar đúng CMP-28), `D29-L`, B3 xanh | **Đạt** | — |
| CMP-29 | Sidebar (`Sidebar`) | Web | Không áp dụng cho nền tảng này | Shared layout (`Thịnh`) | Dùng chung cho toàn bộ `/qt/*` | `D28-T` mục 4 | Ngoài phạm vi D35-L | Shared core (Thịnh) |
| CMP-30 | Header (`Header`) | Web | Không áp dụng cho nền tảng này | Shared layout (`Thịnh`) | Dùng chung cho toàn bộ `/qt/*` | `D28-T` mục 4 | Ngoài phạm vi D35-L | Shared core (Thịnh) |
| CMP-31 | Stepper (`Stepper`) | Web | Không áp dụng cho nền tảng này | Không import ở QT05–09 | — | `D28-T` mục 4 (dùng ở màn NV-04..07 của Thịnh) | Ngoài phạm vi D35-L | QT05–09 không dùng `Stepper` |

**Tổng kết 31 CMP:**
- Ngoài phạm vi D35-L: **6 CMP** (`CMP-09`, `CMP-11`, `CMP-12`, `CMP-22`, `CMP-29`, `CMP-30`, `CMP-31` → thực tế **7 CMP** nếu đếm riêng từng mã: `CMP-09, 11, 12, 22, 29, 30, 31`).
- Phần thuộc phạm vi D35-L (**24 CMP**): **20 Đạt**, **1 Không đạt** (`CMP-03` — vùng chạm `TextLinkView` `G35-A01`, `G35-A02`), **1 Bị chặn** (`CMP-23` — ảnh thật `AnhOK=false`), **2 Chưa kết luận** (`CMP-06` `SelectView` TalkBack chưa chạy; `CMP-07` không tìm thấy tham chiếu trong mã Android).

---

## 7. Tổng hợp UAT31–34 và NFR

### 7.1 Bảng tổng hợp UAT (đếm lại từng hàng từ biên bản nguồn)

| Ngày | Luồng | Số ca | Đạt | Không đạt | Chưa chạy | Bị chặn | Chưa kết luận | Build/dữ liệu | Ca không Đạt (mã + lý do) | Loại blocker (hợp đồng / hạ tầng / dữ liệu / công cụ) |
|---|---|---:|---:|---:|---:|---:|---:|---|---|---|---|
| D30-L | RC30 smoke Android (`S30-01`..`11`) | 11 | 10 | 0 | 0 | 1 | 0 | APK RC30 (`5B20A876`, commit `692773d2`), BE cục bộ | `S30-07` Bị chặn (thiếu loại `soLuongKhaDung = 0`) | Dữ liệu |
| D31-L | UF-E2E-01 Android (`U31-01`..`17`) | 17 | 17 | 0 | 0 | 0 | 0 | APK RC30 (`5B20A876`), Cách A (API NV), `gioDongCua=23:30` | — | — |
| D32-L | UF-E2E-02 Android (`U32-01`..`14`) | 14 | 14 | 0 | 0 | 0 | 0 | APK RC30 (`5B20A876`), Cách A (API NV) | — | — |
| D33-L | UF-E2E-03 Android (`U33-01`..`25`) | 25 | 24 | 0 | 0 | 1 | 0 | APK RC30 (`5B20A876`), Cách A (API NV/QT), `AnhOK=false` | `U33-15` Bị chặn (ảnh lúc trả không tải được) | Hạ tầng (`Supabase:Url`/`ServiceRoleKey` chưa cấu hình local) |
| D34-L (Android) | UF-E2E-04 Android (`U34-01`..`18`) | 18 | 17 | 0 | 0 | 1 | 0 | APK RC30 (`5B20A876`), Cách A (API NV/QT), `AnhOK=false` | `U34-16` Bị chặn (phần ảnh sau thanh lý không kiểm được; chữ Đạt) | Hạ tầng (`AnhOK=false`) |
| D34-L (Web) | Hồi quy QT05–09 (`R34-01`..`09`) | 9 | 8 | 0 | 1 | 0 | 0 | `develop` + API cục bộ | `R34-08` Chưa chạy (chưa mở 5 tuyến QT05–09 trên trình duyệt) | Quy trình / công cụ (thiếu MK QT hoặc chưa mở trình duyệt) |
| D31-T *(tham khảo)* | UF-E2E-01 Web NV (`U31T-01`..`12`) | 12 | 12 | 0 | 0 | 0 | 0 | `next dev` + API cục bộ (`e8185df`) | — | — |
| D32-T *(tham khảo)* | UF-E2E-02 Web NV (`U32T-01`..`15`) | 15 | 14 | 0 | 1 | 0 | 0 | `next dev` + API cục bộ (`e8185df`) | `U32T-15` Chưa chạy (hết hạn giữ chỗ) | Thời gian / dữ liệu |
| D33-T *(tham khảo)* | UF-E2E-03 Web NV/QT (`U33T-01`..`15`) | 15 | 12 | 2 | 0 | 1 | 0 | `next dev` + API cục bộ (`Scheduler` tắt) | `U33T-07` (`D-D33T-01`), `U33T-11` (`D-D33T-02`) Không đạt (owner Thịnh); `U33T-15` Bị chặn | Hạ tầng / tài khoản (`U33T-15` thiếu MK QT) |
| D34-T *(tham khảo)* | UF-E2E-04 Web NV/QT (`U34T-01`..`11`) | 11 | 8 | 0 | 1 | 2 | 0 | `next dev` + API cục bộ (`3196173`) | `U34T-09` Chưa chạy (G3 `bao-tri/dang-mo`); `U34T-10`, `U34T-11` Bị chặn (thiếu MK QT); ghi nhận `O-D34T-01` | Hợp đồng (`G3`), tài khoản (thiếu MK QT) |
| D33-K/N/V *(theo Q2)* | E2E-3 Backend (Render Live + Supabase #2) | — | — | — | — | — | — | Render `dep-dcfn3mq9lscs739gqoj0`, `SHA_RC30` `87a83679` | `D33-K` 3/3 PASS; `D33-N` B1–B5 PASS; `D33-V` có **1 lỗi P1** (Ca P8 · `BR-60` tính dư 1.000.000đ khi mất TB đổi giá sau ghi `MAT`) | Nghiệp vụ / mã BE (owner BE) |
| D34-K/V *(theo Q2)* | E2E-4 Backend (Render Live + Supabase #2) | — | — | — | — | — | — | Render `dep-dcfn3mq9lscs739gqoj0`, `SHA_RC30` `87a83679` | `D34-K` Luồng A/B/C & 6 báo cáo PASS (riêng `qua-han` chỉ kiểm kỳ rỗng trên Live); `G3` OPEN (`K-142` D36); `D34-V` P1–P3 PASS | Hợp đồng (`G3` hẹn D36) |

*(Tổng hợp riêng phần Long từ D30-L đến D34-L: `11 + 17 + 14 + 25 + 18 + 9 = 94` ca: **90 Đạt**, **0 Không đạt**, **1 Chưa chạy** [`R34-08`], **3 Bị chặn** [`S30-07`, `U33-15`, `U34-16`], **0 Chưa kết luận**.)*

### 7.2 NFR liên quan

| NFR | Phạm vi | Bằng chứng trong tài liệu đã đọc | Kết quả ghi nhận |
|---|---|---|---|
| NFR-01 (Phiên, quyền, bảo mật token) | Web + Android | `D25-L` (mục 3 `N09-12..26`, mục 4 `S-1..S-4`), `D29-L` (`KS-01..11` Đạt, `KS-12/13` Chưa chạy), `D27-L` (`L01`, `S1`, `S2a/b`), `D31-L`..`D34-L` (`Test-Leak` = 0) | Có bằng chứng Đạt trên phiên/token; riêng `KS-12/13` Android Chưa chạy |
| NFR-02 (Nhật ký hệ thống) | Backend | `D33-K` mục 4, `D34-K` mục 4 (`173/173` IntegrationTests) | Có bằng chứng bên BE (`D34-K`) |
| NFR-03 (Đo tải 100 VU, p95 < 1500 ms) | Backend | `D25-V`, `D26-K`, `D26-V`, `D28-V` | **Không đạt** trên Render free (`D28-V` exit 99); ngoài phạm vi FE |
| NFR-06 (Tính toàn vẹn giao dịch, khóa/giữ chỗ) | Backend | `D34-V` mục 6–8 (lưu ý `O2 · BR-36` và `P1 · BR-60`) | Theo dõi ở D35-V; ngoài phạm vi FE |
| NFR-07 (Lưu trữ ảnh/lịch sử) | Backend + Android | `D27-L` E1–E4 Đạt (proxy), `E5` Bị chặn; `D34-K` báo `HTTP 200` trên Live nhưng Android local `AnhOK=false` | **Bị chặn** phía Android local (`U33-15`, `U34-16`, `E5`) |
| NFR-09 (Định dạng tiền/ngày giờ VN, tính nhất quán) | Android + Backend | `D26-L`, `D33-L` (`U33-22`, `U33-23` Đạt) | Có bằng chứng Đạt ở `D26-L`, `D33-L` |

---

## 8. Đối chiếu với UI demo

Tổng hợp từ bằng chứng các biên bản đã có (`D26-L` mục 5, `D28-L` mục 2, `D31-L` mục 5, `D32-L` mục 5, `D33-L` mục 5, `D34-L` mục 5); không mở lại emulator trong D35-L:

| Màn hình | Thành phần đối chiếu | Demo (`man-hinh.js` / `app.html`) | Android thật (theo biên bản đã đọc) | Phân loại (theo nguồn) |
|---|---|---|---|---|
| `SCR-CM-03` | Màn chờ khởi động | Không có trong demo (demo bắt đầu từ `SCR-CM-01`) | Có màn chờ `KhoiDongFragment` | Đã biết (`D28-L` mục 2) |
| `SCR-CM-01` | Thanh tiêu đề | Wireframes vẽ tiêu đề | Không có thanh tiêu đề theo DS CMP-28 | Đã biết (`D28-L` mục 2; `CHECKLIST` 11 #13) |
| `SCR-SV-03` | Ô ảnh đại diện | Ô ảnh thay thế rộng hơn | Dùng `ds_size_photo_thumb` | Đã biết (`D28-L` mục 2; `CHECKLIST` 14 #10) |
| `SCR-SV-07` | Đếm ngược & khối Lưu ý | Đếm ngược trong khối `success`, đánh số lưu ý | Dùng khối `warning` theo DS CMP-21 và `BannerView` đầu dòng; câu chữ theo `strings.xml` | Đã biết (`D28-L` mục 2; `D31-L` mục 5; `CHECKLIST` 16 #7, #9) |
| `SCR-SV-08` | Đếm ngược `< 1 giờ` & vùng chạm link | `HH:mm:ss` | Dùng `mm:ss` khi `< 1 giờ` (ĐX-DS-13); `tlv_lien_ket` vùng chạm ~19dp (`T-D32-01`) | Đã biết / Quan sát (`D32-L` mục 5–6; `D34-L` mục 5) |
| `SCR-SV-10` | Dòng khoản biên bản | Tên rút gọn | Dùng tên thiết bị đầy đủ | Đã biết (`D26-L` mục 5 #3; `D33-L` mục 5) |
| `SCR-SV-11` | Dòng khoản biên bản | Ghi tên thiết bị | Ghi mã thiết bị (`TEST-LAP-001 · …`) do `ChiTietBienBan` chỉ có `maThietBi` | Đã biết (`D26-L` #3; `D28-L` mục 2; `D33-L` mục 5) |
| `SCR-SV-13` | Thẻ thông báo & điều hướng | Không vẽ chevron; `Duyệt hoặc từ chối` mở `SV-07` | Có chevron theo DS CMP-16; chạm `Duyệt hoặc từ chối` mở `SV-06` theo `UI-Screens` 5.13; chuỗi thông báo BE dùng `đồng` | Đã biết (`D28-L` mục 2; `D31-L` mục 5; `D33-L` mục 5) |
| `SCR-SV-14` | Nhãn quyền mượn & lý do | `Đang mượn`/`Quyền mượn`, chuỗi ngắn | `Số thiết bị đang mượn`/`Trạng thái quyền mượn`, chuỗi hướng dẫn đầy đủ hơn | Đã biết (`D26-L` #2; `D33-L` mục 5; `D34-L` mục 5) |

---

## 9. Sổ lỗi và tồn đọng

### 9.1 Phần thuộc Long (Android và web QT05–09)

| ID | Mức | Phạm vi (màn/CMP/TC) | Mô tả (kỳ vọng vs thực tế) | Bằng chứng | Owner | Ước lượng (giờ) + căn cứ | Tiêu chí retest | Ngày đề xuất | Trạng thái |
|---|---|---|---|---|---|---|---|---|---|
| `G35-A01` | Nhẹ | `SCR-SV-08` / `CMP-03` / `TC-06` | Kỳ vọng: `@+id/tlv_lien_ket` đạt vùng chạm tối thiểu `48dp` (`Widget.Ds.Link`). Thực tế: `item_dang_ky_cho.xml` chưa gắn `style="@style/Widget.Ds.Link"` ⇒ chiều cao vùng chạm đo được `53px` (~`19dp`) | `D32-L` mục 6 (`T-D32-01`, `U32-10_final.xml`), B4-S4 (`item_dang_ky_cho.xml`) | Long | `Chưa có số đo` (chưa có biên bản sửa layout tương đương kèm đo giờ) | `uiautomator dump` ở ca tương đương `U32-09`: chiều cao `tlv_lien_ket` ≥ 48dp; `:app:testDebugUnitTest` giữ `675/0/0` | `D36-L` | Mở |
| `G35-A02` | Nhẹ | `SCR-SV-07` / `CMP-03` / `TC-06` | Kỳ vọng: `@+id/tlv_lich_su` đạt vùng chạm tối thiểu `48dp` (`Widget.Ds.Link`). Thực tế: `fragment_chi_tiet_phieu_yeu_cau.xml` chưa gắn `style="@style/Widget.Ds.Link"` (**chưa đo trên thiết bị**, mới xác nhận tĩnh) | `CHECKLIST.md` mục 16 #15, B4-S4 (`fragment_chi_tiet_phieu_yeu_cau.xml`) | Long | `Chưa có số đo` | `uiautomator dump` tại `SCR-SV-07` trạng thái `Đã nhận`: chiều cao `tlv_lich_su` ≥ 48dp; `:app:testDebugUnitTest` giữ `675/0/0` | `D36-L` | Mở |
| `G35-A03` | Hỏi | `SCR-SV-06`, `SCR-SV-09` / `TC-05` | Kỳ vọng: không cắt chữ/gãy dòng ở `320dp` hệ số `1,3`. Thực tế: `DG-3` (`P-1`, `C-01`) — tiêu đề `Phiếu yêu cầu của…` rút gọn và mã `YC`/`PM` gãy dòng ở chữ số cuối (`D29-L` 2.2) | `D29-L` mục 2.2, 7, 8 (`SV-06_320_1.3_1/2`, `SV-09_320_1.3_1/2`) | Nhóm / Architect + Long | — | Chụp & dump `320/1,3` trên `SV-06`, `SV-09` sau khi nhóm chốt phương án bố cục | Chờ quyết định nhóm | Mở (cần quyết định thiết kế) |
| `G35-A04` | Hỏi | `SelectView` / `CMP-06` | Kỳ vọng: trình đọc màn hình đọc gộp nhãn + giá trị. Thực tế: `ll_o_chon` chưa đặt `contentDescription` gộp nhãn + giá trị; TalkBack thật chưa chạy vì emulator API 29 không có TalkBack | `D29-L` mục 4, B4-S5 | Long | — | Chạy TalkBack trên AVD Google Play / máy thật khi chạm `SelectView` tại `SV-02`, `SV-04` | Chờ quyết định nhóm / công cụ | Mở (thiếu TalkBack) |
| `G35-A05` | Hỏi | `SCR-SV-04/05/06/10` / `CMP-23` | `Q1` (ảnh xem lớn lấy RAM cache Glide khi URL hết hạn), `Q2` (rời hẳn `soanPhieuGraph` mất cảnh báo «chưa xác định» — `D27-L` `W2b`), `Q3` (cơ chế ẩn cảnh báo khi ảnh thử lại thành công) | `D27-L` mục 6, `D28-L` mục 7, `D30-L` mục 7 | Nhóm / Long | — | Theo quyết định nghiệp vụ/thiết kế của nhóm | Chờ quyết định nhóm | Mở |
| `G35-A06` | Hỏi | `SCR-SV-02` | Quan sát `U34-09`: khi chuyển tab sang Tra cứu mà chưa kéo làm mới, thẻ `Laptop` vẫn hiện cache `Hết hàng` cho tới khi vào `SV-03` hoặc kéo làm mới | `D34-L` mục 4.2 (`U34-09`) và 6.2 #2 | Nhóm / Long | — | Xác nhận của nhóm (lỗi hay thiết kế làm mới thủ công theo FC 6.6) | Chờ quyết định nhóm | Mở |
| `G35-A07` | Ghi nhận (blocker hạ tầng) | `SCR-SV-10` / `CMP-23` / `TC-13` | `E5`, `U33-15`, `U34-16`: không kiểm được tải/đọc ảnh ký thật trên Android local do `user-secrets` chưa có `Supabase:Url` và `Supabase:ServiceRoleKey` (`AnhOK=false`) | `D27-L`, `D30-L`, `D33-L`, `D34-L` | Khôi / Hạ tầng + Long | — | Cấu hình Supabase local (`AnhOK=true`) và chạy lại `U33-15`, `U34-16`, `E5` | Chờ hạ tầng | Bị chặn |
| `G35-A08` | Ghi nhận (thiếu dữ liệu/ca) | `SCR-SV-08`, `DLG-SV-01` | `W4/W5` (`D27-L` rời hàng chờ khi mất mạng) và `DLG01-O5` (`D28-L` xoay màn hình khi `DLG-SV-01` mở) chưa có quan sát thật trên thiết bị | `D27-L` mục 4, `D28-L` mục 3–4, `D30-L` mục 7 | Long / QA | — | Tạo bối cảnh hết hàng, thực hiện xoay màn hình khi `DLG-SV-01` mở và mất mạng khi rời hàng chờ | `D37-L` | Mở (thiếu ca thực nghiệm) |
| `G35-A09` | Ghi nhận | Keystore (`FC 9.4`) | `KS-12` (nhánh `dataExtractionRules` API ≥ 31) và `KS-13` (sao lưu đám mây / chuyển máy thật) chưa chạy do chỉ có emulator API 29 | `D29-L` mục 5 | Long | — | Chạy trên AVD API ≥ 31 / thiết bị thật | Chờ thiết bị/AVD | Chưa chạy |
| `G35-A10` | Ghi nhận | Cổng RC30 Android | `D30-L` mục 8 kết luận **KHÔNG ĐẠT** do `S30-07` và các tồn đọng `D29-L`. Bằng chứng bổ sung sau D30-L: `S30-07` (đăng ký chờ `DLG-SV-01`) đã được quan sát Đạt ở `U32-03..05`, `U34-03` (trừ xoay màn hình `DLG01-O5`); `DG-1` đã đóng từ RC30 (`4422d599`); các mục `G35-A03..A09` vẫn mở | `D30-L` mục 7–8, `D32-L`, `D34-L` | Long | — | Toàn bộ blocker mở của cổng RC30 được đóng hoặc nhóm chốt chuyển Phase 2 | Theo từng mục trên | Theo dõi |
| `G35-W01` | Ghi nhận | `SCR-QT-07` | `Q07-05` (`GET /quay/khung-phat` bằng tài khoản NV độc lập sau khi tắt khung) **Chưa chạy** | `D25-L` mục 2, 8 | Long / QA | — | Có tài khoản `D25L_NV_USER` và chạy lại `Q07-05` | Chờ tài khoản | Chưa chạy |
| `G35-W02` | Ghi nhận | `SCR-QT-07` | `U07-8` / `KHUNG_PHAT_DA_DUNG_KHONG_XOA` (409 thật khi xóa khung đã gắn biên bản/phiếu) **Chưa chạy / Bị chặn** | `D25-L` mục 2, 4, 8 | Vương / Khôi + Long | — | Có dữ liệu khung phạt tham chiếu trên CSDL test và thử xóa | Chờ dữ liệu | Bị chặn |
| `G35-W03` | Ghi nhận | `SCR-QT-05..09` / `TC-02,04,08,10,12,15` | Các ca UI/A11y chưa chạy của QT05–09: `U05-5`, `U07-3`, `U07-4`, `U08-2`, `U09-4`, `U09-11`, `U09-12`, `S-5`, `K-5`, `F-1/F-2`, `TC-10`, `TC-02/04/15` | `D25-L` mục 4, 5, 8 | Long / QA | — | Chạy bổ sung trên trình duyệt thật | `D37-L` (nếu có MK QT) | Chưa chạy |
| `G35-W04` | Ghi nhận (blocker tài khoản) | `SCR-QT-05..09` | `R34-08`: 5 tuyến `/qt/cau-hinh/*` và `/qt/tai-khoan-nhan-vien` chưa mở trên trình duyệt ở RC30; `D28-T` mục 3 ghi smoke trình duyệt `SCR-QT-05..09` **Bị chặn** do thiếu mật khẩu QT | `D28-T` mục 3, `D34-L` mục 4.3 (`R34-08`) | Long / Nhóm | — | Có mật khẩu QT thử và mở 5 tuyến trên trình duyệt, console sạch | `D37-L` (khi có MK QT) | Chưa chạy / Bị chặn |
| `G35-W05` | Hỏi | `SCR-NV-14` (`D34-T`) | `O-D34T-01`: Hộp «Ghi hoàn thành» không có bước xác nhận thứ hai khi chọn «Đề xuất thanh lý» (khó đảo ngược); `D34-T` gắn «Thịnh, Long», «Chưa kết luận, đưa gate D35» | `D34-T` mục 5 | Thịnh, Long | — | Nhóm xác nhận đủ theo ĐX-UF-05 hay cần thêm bước xác nhận | Chờ quyết định nhóm | Mở |
| `G35-W06` | Ghi nhận (quy trình) | PR #178, #179, PR D30-T | Theo `D30-T` mục 6 dòng 7 ghi «chưa review/merge — Long review». Theo xác nhận Q6 của Long: **đã merge** | `D30-T` mục 6 dòng 7, Q6 | Long | — | — | — | **Đã đóng (Q6)** |
| `G35-W07` | Ghi nhận (lệch CRLF/LF) | `frontend/web/openapi/openapi.yaml` | `S2`: SHA-256 `frontend/web/openapi/openapi.yaml` (`70563808…`) khác `backend` và `android` (`CB5EA486…`), nhưng `git diff --ignore-cr-at-eol` = rỗng ⇒ chỉ khác line ending LF vs CRLF trên Windows, nội dung hợp đồng trùng khớp | B4-S2, `git diff --ignore-cr-at-eol` | Thịnh / Khôi (nếu chuẩn hóa line ending) | — | Chuẩn hóa LF/CRLF để 3 file trùng SHA-256 tuyệt đối (nếu cần) | — | Ghi nhận |

### 9.2 Mục không thuộc Long (chép lại từ tài liệu đã đọc để nhóm theo dõi; không đánh giá thay)

| ID / Nguồn | Mức (theo nguồn) | Nội dung tóm tắt | Owner (theo nguồn) |
|---|---|---|---|
| `D-D33T-01` (`D33-T`) | Vừa | Màn `SCR-NV-11`: sau «Ghi nhận đã nộp», banner «Quyền mượn vẫn bị khóa…» của lần xác nhận trước vẫn hiện dù hồ sơ đã `Bình thường` | Thịnh (đã hẹn `D36-T`) |
| `D-D33T-02` (`D33-T`) | Vừa | Màn `SCR-NV-11`: khi SV đã `BINH_THUONG`, `daMoKhoa=false` khiến web hiện «Quyền mượn vẫn bị khóa — Trạng thái: Bình thường» | Thịnh (đã hẹn `D36-T`) |
| `O-D31T-01` (`D31-T`) | Nhẹ | Trống nội dung 3–7s sau «Lập phiếu mượn» trên `next dev` (cần kiểm lại trên `next build`) | Thịnh (hẹn `D36-T`) |
| `O-D32T-01` (`D32-T`) | Nhẹ | Bảng `SCR-NV-13` giữ dòng cũ ~3s trong khi banner chuyển lượt đã hiện | Thịnh (hẹn gói sửa lỗi) |
| `O-D32T-02` (`D32-T`) | Hỏi | Một SV đăng ký chờ cùng loại, cùng phòng 2 lần | Khôi (BE) |
| `O-D33T-02` (`D33-T`) | Hỏi | Mở khóa sau nộp phạt không sinh thông báo cho SV | Khôi (BE) |
| `O-D34T-02` (`D34-T`, `D34-K`) | Nhẹ | `POST /hoan-thanh` trả 400 khi `ngayHoanThanh < ngayLap` nhưng không kèm `errors.ngayHoanThanh` | Khôi (BE) |
| Quan sát `U34-15` (`D34-L`) | Hỏi | Loại chỉ còn thiết bị `DA_THANH_LY` vẫn hiện ở `SV-02`/`SV-03` | Vương (BE — `MuonTra`) |
| `P1 · BR-60` (`D33-V`) | Cao (P1) | Ca P8 mất thiết bị: tính dư `1.000.000` VNĐ do lấy giá sau lúc ghi `MAT` thay vì giá lúc ghi `MAT` | BE (theo `D33-V`) |
| `G3` (`D30-T`, `D34-T`, `D34-K`) | Trung bình | Thiếu `GET /quay/bao-tri/dang-mo` (`HTTP 404` trên RC30, `K-142` hẹn D36) | Lợi, Thịnh, Khôi |
| `D30-T` mục 6 | Chặn / Cao / TB | CORS production chặn Vercel (Khôi); thiếu mật khẩu QT cho QT-01..12 (Thịnh); deploy RC30 lên Vercel (Thịnh); nâng `next` 16.4.3 → 16.5.1 (Thịnh/nhóm) | Khôi / Thịnh |

---

## 10. Công suất 36–38

Dữ liệu thực đo từ các biên bản trước (chỉ dùng số có ghi trong biên bản):
- `D31-L` mục 9: `~1 giờ` (17 ca UAT).
- `D33-L` mục 1: `02:56:16`–`03:54:07` (~`58 phút`, trong đó ~`38 phút` chờ Quá hạn).
- `D34-L` mục 1: `16:54:57`–`17:44:20` (~`49 phút`, 18 ca Android + 9 ca hồi quy web).
- `D32-L` mục 1: chỉ ghi giờ bắt đầu `12:56:05`, không ghi giờ kết thúc → `Chưa có số đo`. `D30-L`: không ghi giờ thực tế.

| Ngày | Gói | Giờ dự toán | Nội dung theo kế hoạch | Có dùng để sửa lỗi không | Giờ đã phân cho mục sổ lỗi | Còn lại |
|---|---|---:|---|---|---|---|
| D36-L | Buffer sửa lỗi UAT đã được gate 35 ưu tiên | 3 | Sửa lỗi ưu tiên cao nhất đã ghi tại Gate35, chạy lại ca lỗi và regression | **Có** | `G35-A01`, `G35-A02`: `Chưa có số đo` | Không đủ căn cứ kết luận công suất |
| D37-L | Buffer retest liên nền tảng và hoàn tất lỗi còn lại | 3 | Retest bản sửa D36 trên build mới, kiểm tra thay đổi BE/FE khác, xử lý phần còn lại trong hạn mức | **Có** (ưu tiên retest bản sửa D36 và chạy bù `G35-A08`, `G35-W03`/`W04` nếu có dữ liệu/MK QT) | `Chưa có số đo` | Không đủ căn cứ kết luận công suất |
| D38-L | Hướng dẫn sử dụng, cài đặt và chốt bằng chứng | 3 | Hướng dẫn sử dụng, cấu hình mẫu, rà ma trận, regression cuối | **Không** (theo Q7 và kế hoạch) | 0 | 3 (dành cho tài liệu & regression cuối) |

**Kết luận công suất:** Tổng giờ dự toán dùng để sửa lỗi và retest (D36-L + D37-L) là **6 giờ** (D38-L không dùng để sửa lỗi). Tuy nhiên, do `G35-A01`, `G35-A02` hiện `Chưa có số đo` và các mục `G35-A03`..`G35-A06`, `G35-W05` đang ở mức **Hỏi** (chờ nhóm quyết định), kết luận là: **Không đủ căn cứ kết luận công suất cho các mục: `G35-A01`, `G35-A02`, `G35-A03`, `G35-A04`, `G35-A05`, `G35-A06`, `G35-W05`**.

---

## 11. Kết luận Gate35

**Kết luận: Gate35 phần Long: CHƯA ĐẠT.**

Lý do (đối chiếu quy tắc B9):
1. **Ma trận 45 hàng (22 hàng của Long):** còn **7 hàng Bị chặn** (`SCR-SV-10` ảnh thật `U33-15`/`U34-16` `AnhOK=false`; `DLG-SV-01` ca xoay màn hình `DLG01-O5` Bị chặn; `SCR-QT-05..09` smoke trình duyệt Bị chặn thiếu MK QT / `R34-08` Chưa chạy).
2. **Ma trận 15 TC:** còn **2 Không đạt** (`TC-05` `DG-3` ở 320/1,3; `TC-06` vùng chạm `tlv_lien_ket` ~19dp), **6 Chưa chạy** (`TC-02, 04, 08, 10, 12, 15` phía QT05–09), **1 Bị chặn** (`TC-13` ảnh thật `E5`/`U33-15`/`U34-16`).
3. **Ma trận 31 CMP:** còn **1 Không đạt** (`CMP-03`), **1 Bị chặn** (`CMP-23`), **2 Chưa kết luận** (`CMP-06`, `CMP-07`).
4. **Kiểm chứng B3:** `lintDebug` còn `1 error` (`PropertyEscape` tại `local.properties:1` — lỗi máy cục bộ đã biết; mã nguồn 0 lỗi).
5. **Cổng RC30 Android (`D30-L`):** đang ghi nhận **KHÔNG ĐẠT** với các tồn đọng/Hỏi chưa đóng (`G35-A03`..`G35-A10`).

**Kế hoạch tiếp theo (Replan):**
- **Nhóm cần chốt trước D36:** quyết định cho các mục **Hỏi** (`G35-A03` `DG-3`, `G35-A04` `SelectView`, `G35-A05` `Q1–Q3`, `G35-A06` cache `SV-02`, `G35-W05` `O-D34T-01`).
- **Hạ tầng / người khác hỗ trợ:** cấu hình `Supabase:Url` + `Supabase:ServiceRoleKey` cho local (`G35-A07`); cung cấp tài khoản/mật khẩu QT thử cho web (`G35-W04`) và dữ liệu hết hàng/khung phạt tham chiếu (`G35-A08`, `G35-W02`).
- **D36-L (3h):** ưu tiên sửa `G35-A01`, `G35-A02` (bổ sung `Widget.Ds.Link`) và các mục đã được nhóm chốt từ danh sách **Hỏi**.
- **D37-L (3h):** retest bản sửa D36 trên build mới; chạy bổ sung `R34-08` (5 tuyến QT05–09 trên trình duyệt) và các ca `G35-A08`/`G35-W03` nếu đủ điều kiện môi trường.

**Ký xác nhận gate:**
Long: ____ · Thịnh: ____ · Khôi: ____ · Vương: ____ · Lợi: ____ — *Chờ ký (Q5)*

---

## 12. Giới hạn kiểm chứng

1. D35-L là gate nghiệm thu tài liệu/kiểm tĩnh/unit-test/build cục bộ; **không** chạy UAT mới trên emulator hoặc backend để tránh tạo thêm chứng từ trên CSDL dùng chung.
2. Toàn bộ kết quả UAT31–34 phía Android được dẫn chiếu từ `D30-L`–`D34-L`, chạy trên APK RC30 (`692773d2`, SHA-256 `5B20A8760BC6CED84F12DB423465D09947658DFB3CBD4A45562ED1E77426B5E6`) với emulator `Pixel_4` API 29 (`Asia/Bangkok`), không phải thiết bị vật lý.
3. Thao tác NV/QT trong UAT Android (`D31-L`–`D34-L`) chạy qua API (**Cách A**), chưa mở giao diện web; gate thao tác NV/QT qua web trong các phiên đó giữ OPEN.
4. `AnhOK=false` (`Supabase:Url` và `Supabase:ServiceRoleKey` chưa cấu hình trong `user-secrets` local) khiến các ca kiểm ảnh thật (`E5`, `U33-15`, `U34-16`) Bị chặn.
5. Không truy vấn SQL trực tiếp từ phía FE; các đối chiếu SQL độc lập cho E2E-3/E2E-4 đọc từ biên bản `D33-K/N/V` và `D34-K/V` (theo Q2).
6. Emulator API 29 không có gói TalkBack và không có AVD API ≥ 31 nên TalkBack thật và `KS-12`/`KS-13` chưa chạy.
7. Tệp `KE_HOACH_CHI_TIET_40_NGAY.md` không có trong gói tài liệu (`S-2`).
8. Ước lượng giờ sửa lỗi của `G35-A01`, `G35-A02` hiện là `Chưa có số đo`; trạng thái PR #178, #179, PR D30-T ghi nhận **đã merge** theo xác nhận Q6 của người dùng; ô ký gate để trống theo Q5.

---

## 13. Đề xuất cập nhật cột Theo dõi (`BANG_THEO_DOI_40_NGAY.md`)

*(Chỉ đề xuất; không sửa `BANG_THEO_DOI_40_NGAY.md` trong nhánh/PR này)*:

- **Trạng thái:** `Hoàn thành biên bản Gate35 (Kết luận Gate35 phần Long: CHƯA ĐẠT)`
- **Giờ thực tế:** `Chưa đo` *(hoặc điền giờ thực tế khi Long chốt)*
- **PR/build/test evidence:** Nhánh `docs/gate-35-android-qt05-09`; biên bản `frontend/docs/03-delivery/D35-L-gate-35-android-qt05-09.md`; Android B3: `spotlessJavaCheck` exit 0, `testDebugUnitTest` 675/0/0/0, `assembleDebug` exit 0, `lintDebug` exit 1 (`PropertyEscape` tại `local.properties:1`); Web B3: `gen:api` (0 diff), `lint`, `typecheck`, `test` (71 file/886 test), `vitest` QT05–09 (7 file/157 test), `build` (lần 2 exit 0, 30 routes); ma trận 45 hàng (22 Long: 15 Đạt, 7 Bị chặn), 15 TC (6 Đạt, 2 Không đạt, 6 Chưa chạy, 1 Bị chặn), 31 CMP (20 Đạt, 1 Không đạt, 1 Bị chặn, 2 Chưa kết luận, 7 ngoài phạm vi).
