# D28-L — Biên bản rà soát đầy đủ màn hình Android và kiểm tra lỗi chức năng còn lại

Cập nhật: 11/12/2026 · Người lập: Long (FE Android) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D28-L; `UI-Screens.md` 2.1–2.2, 3, 4.1, 4.4, 4.6, 5.1–5.15; `Wireframes.md` mục 5; `Frontend-Conventions.md` 9.2–9.4, 11; `frontend/android/CHECKLIST.md`; biên bản `D17-L`, `D18-L`, `D19-L`, `D26-L`, `D27-L`; `demo-ui-android`.

**Quy ước chấm điểm:**
- **Năm mức kết quả:** **Đạt**, **Không đạt**, **Chưa chạy**, **Bị chặn**, **Chưa kết luận**.
- **Bốn loại bằng chứng:**
  - `JVM-hành vi`: test của `ViewModel` / `…TrinhBay` / `Repository` / lớp thuần có `assert` trực tiếp vào nhánh.
  - `JVM-cấu trúc`: test đọc `layout/*.xml`, `nav_graph.xml`, `strings.xml` hoặc mã nguồn; chỉ dùng để đánh **Đạt** cho nhánh thuộc về cấu trúc, không dùng để đánh Đạt cho nhánh hành vi.
  - `Thiết bị`: quan sát trên emulator trong các biên bản `D17-L`, `D18-L`, `D19-L`, `D26-L`, `D27-L` (ghi rõ tên biên bản và mã ca; ghi chú nếu dùng proxy/fixture).
  - Không bao giờ đánh Đạt chỉ vì tồn tại tên tệp.

---

## 1. Môi trường

| Thành phần | Giá trị |
|---|---|
| Mã nguồn | Nhánh `test/ra-soat-day-du-man-hinh-android` (tách từ `test/anh-ky-mat-mang-write-da-phat-android` commit `30372ab`; Commit 1 D28-L: `a9209ab`) |
| Ngày thực hiện | 11/12/2026 |
| Thiết bị / Emulator | emulator `Pixel_4`, API 29 (`emulator-5554`); bản debug trỏ `http://10.0.2.2:5283/` |
| API / Proxy | `backend/src/QuanLyMuonTra.Api` cục bộ (`127.0.0.1:5290` / `5284`, Development); proxy kiểm thử ngoài repo `D27LProxy.java` (`pass`, `phien`) và `proxy_d19l.py` (`thay /sv/toi`, `rong`, `loi500`) trên cổng `5283`; tài khoản `D28K0001` và `24520001` |
| Thư mục bằng chứng ngoài repo | `%TEMP%\d28l` (`r01_*`, `r03_*`, `r04_*`, `r06_*`, `r07_*`, `r09_*`, `r10_*`, `r12_*` `.png`/`.xml`) |
| SHA256 APK (`app-debug.apk`) | `D8989DE60A2E8FEB5871F6D6BC11F4A19C96BD309D9986DA9288F7ED627B665B` (trùng D27-L vì D28-L không sửa `src/main`) |
| Công cụ | OpenJDK `17.0.20.1`, Gradle `8.13`, Kotlin `2.0.21` |
| Mốc JVM trước | `tests=673 failures=0 errors=0 skipped=0` |
| Mốc JVM sau | `tests=675 failures=0 errors=0 skipped=0` (+2 test tại `LuoiDieuHuongSinhVienD28Test`) |
| Dựng APK (`:app:assembleDebug`) | `BUILD SUCCESSFUL` |
| Lint (`:app:lintDebug`) | `1 error, 44 warnings` (`PropertyEscape` tại `frontend/android/local.properties:1` — lỗi máy cục bộ đã biết từ D19-L/D27-L; 0 lỗi mã nguồn, 0 cảnh báo mới ở tệp D28-L) |

---

## 2. Đối chiếu tài liệu (Bước 1)

Đã đối chiếu 16 màn hình (`SCR-CM-01`, `SCR-CM-03`, `SCR-SV-01`…`14`), hộp thoại `DLG-SV-01` và khung điều hướng giữa `frontend/docs/01-design/UI-Screens.md` (mục 3, 4.1, 4.4, 4.6, 5.1–5.15), `frontend/docs/01-design/Wireframes.md` (mục 5) và `frontend/docs/01-design/demo-ui-android/man-hinh.js`:

| Màn hình | Trạng thái đối chiếu | Chênh lệch ghi nhận (theo UI-Screens khi khác demo/Wireframes) |
|---|---|---|
| SCR-CM-03 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có trong `demo-ui-android` (theo `demo-ui-android/README.md`, demo bắt đầu từ SCR-CM-01). Bảng nhánh đủ |
| SCR-CM-01 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu. Wireframes vẽ tiêu đề, DS CMP-28 không có thanh tiêu đề (đã ghi CHECKLIST mục 11 #13) |
| SCR-SV-01 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |
| SCR-SV-02 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |
| SCR-SV-03 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu; demo dùng ô ảnh thay thế rộng hơn `ds_size_photo_thumb` (CHECKLIST mục 14 #10) |
| SCR-SV-04 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |
| SCR-SV-05 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |
| SCR-SV-06 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |
| SCR-SV-07 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu; demo đặt đếm ngược trong khối `success` và đánh số lưu ý, DS CMP-21 dùng `warning` và `BannerView` đầu dòng (CHECKLIST mục 16 #7, #9) |
| SCR-SV-08 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |
| SCR-SV-09 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |
| SCR-SV-10 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |
| SCR-SV-11 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu; `ChiTietBienBan` chỉ có `maThietBi` (demo minh họa tên thiết bị, CHECKLIST mục 18 #3) |
| SCR-SV-12 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |
| SCR-SV-13 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu; demo không vẽ chevron, app hiện chevron cho dòng có đích theo DS CMP-16 (CHECKLIST mục 19 #4) |
| SCR-SV-14 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |
| DLG-SV-01 | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |
| Khung | Đã đối chiếu UI-Screens/Wireframes/demo | Không có nhánh thiếu |

---

## 3. Ma trận coverage theo màn hình

### SCR-CM-03 Khởi động (UI 4.6)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| CM03-K1 | Còn access token hợp lệ → vào thẳng SCR-SV-01 | Đạt | JVM-hành vi + Thiết bị | `KhoiDongViewModelTest.UFCM03_AccessTokenConHan_VaoTrangChuVaKhongGoiMang`; `D18-L` ca K02 | — |
| CM03-K2 | Hết hạn, còn refresh token → làm mới rồi vào SCR-SV-01 | Đạt | JVM-hành vi + Thiết bị | `KhoiDongViewModelTest.UFCM03_AccessTokenHetHan_LamMoiThanhCongThiVaoTrangChu`; `D18-L` ca S02 | — |
| CM03-K3 | Không còn phiên → SCR-CM-01 | Đạt | JVM-hành vi + Thiết bị | `KhoiDongViewModelTest.UFCM03_KhongCoPhien_VeDangNhapVaKhongGoiMang`; `D18-L` ca K01, K04, K06–K08 | — |
| CM03-K4 | Làm mới thất bại → SCR-CM-01 kèm thông báo phiên hết hạn | Đạt | JVM-hành vi + Thiết bị | `KhoiDongViewModelTest.UFCM03_AccessTokenHetHan_LamMoi401ThiVeDangNhapKemLyDo`, `UFCM03_LamMoi429_...`, `UFCM03_LamMoiMatMang_...`; `D18-L` ca S03, S04, S05 | — |
| CM03-K5 | Màn chờ chỉ có chỉ báo, không flash đăng nhập/chính | Đạt | Thiết bị + JVM-cấu trúc | `D18-L` ca V03-b; `D19-L` mục 3.1 (`fragment_khoi_dong.xml`); `KhungDieuHuongD06Test.UI41_KhungChinh_AnSanThanhTieuDeVaThanhDuoiDeKhongNhayKhiKhoiDong` | Không có test hành vi |
| CM03-K6 | Đăng xuất: xóa phiên cục bộ rồi về đăng nhập kể cả khi yêu cầu đăng xuất lỗi | Đạt | JVM-hành vi + Thiết bị | `XacThucRepositoryTest.UFCM03_DangXuatKhiMatMang_VanXoaPhienCucBoVaBaoChuaThuHoi`, `UFCM03_DangXuatKhiMayChu500_VanXoaPhienCucBo`; `HoSoMuonViewModelTest.UFCM03_DangXuatLoiMang_KhongKhoiPhucPhienVaKhongNemLoi`; `D18-L` ca S06 | — |

### SCR-CM-01 Đăng nhập (UI 4.4)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| CM01-L1 | Nút Đăng nhập vô hiệu khi thiếu trường hoặc đang chờ | Đạt | JVM-hành vi + JVM-cấu trúc | `DangNhapSinhVienViewModelTest.UFCM01_ThieuTruongBatBuoc_KhongGuiYeuCau`, `DXFA22_BamHaiLanKhiDangGui_ChiGuiMotYeuCau`; `DangNhapD06Test.UI44_DangNhap_NutVoHieuMacDinhVaMatKhauDuocChe` | — |
| CM01-L2 | Thành công → lưu phiên → SCR-SV-01 | Đạt | JVM-hành vi + Thiết bị | `DangNhapSinhVienViewModelTest.UFCM01_DangNhapThanhCong_PhatSuKienVaXoaMatKhauVaGhiPhien`; `XacThucRepositoryTest.UFCM01_DangNhapThanhCong_GhiTokenVaGuiDungDuongDanVaThan`; `D17-L` ca C01; `D18-L` ca K01 | — |
| CM01-L3 | `DANG_NHAP_SAI` 401: thông điệp chuẩn, giữ MSSV, xóa mật khẩu, không nêu số lần thử | Đạt | JVM-hành vi + Thiết bị | `DangNhapSinhVienViewModelTest.UFCM01_SaiThongTin_HienLoiXoaMatKhauVaKhongPhatDangNhap`; `TrinhBayLoiDangNhapTest.UFCM01_DangNhapSai_HienDuoiOMatKhau`; `D18-L` ca K11 | — |
| CM01-L4 | `QUA_NHIEU_YEU_CAU` 429: thông báo chờ rồi thử lại | Đạt | JVM-hành vi | `TrinhBayLoiDangNhapTest.FA54_QuaNhieuYeuCau_ChoRoiThuLaiDangWarning`; `XacThucRepositoryTest.UFCM01_QuaNhieuYeuCau_GiuNguyen429` | — |
| CM01-L5 | Lỗi mạng/quá thời gian/tải chậm theo mục 3.1 | Đạt | JVM-hành vi + Thiết bị | `DangNhapSinhVienViewModelTest.UFCM01_MatMang_HienLoiMangVaChoThuLai`; `TrinhBayLoiDangNhapTest.FA33_MatMangVaQuaThoiGian_LoiKetNoiDangDanger`; `D18-L` ca S05 | — |
| CM01-L6 | Thông báo phiên hết hạn khi về từ phiên hết hạn | Đạt | JVM-hành vi + Thiết bị | `DangNhapSinhVienViewModelTest.FA54_LyDoKetThucPhien_HienThiNhuLoiCuaManHinhDangNhap`, `FA54_LyDoKetThucPhien_GiuQuaXoayManHinhVaChiTieuThuMotLan`; `D18-L` ca V03-a, S03 | — |
| CM01-L7 | Không có liên kết đăng ký / quên mật khẩu / đổi mật khẩu | Đạt | JVM-cấu trúc + Thiết bị | `DangNhapD06Test.UI44_DangNhap_KhongCoLienKetDangKyQuenHayDoiMatKhau`; `D19-L` mục 3.1 (`CM-01_360_1.0_1.png`) | Không có test hành vi |

### SCR-SV-01 Trang chủ (UI 5.1)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV01-A1 | Lời chào họ tên | Đạt | Thiết bị + JVM-cấu trúc | `D17-L` ca C01 (`Xin chào, Sinh Viên 24520001`); `ManHinhTrangChuD07Test.UI51_Layout_CoKeoLamMoiVungTheLoiVaDuLieuTheo` | Không có test hành vi |
| SV01-A2 | Thẻ quyền mượn Bình thường: nhãn + số đang mượn trên tối đa | Đạt | Thiết bị + JVM-hành vi | `D17-L` ca C01 (`Bình thường`, `0/2 thiết bị`); `FormatSoLuongTest.DS97_HaiSo_GhepDangNTrenM`; `NhanTrangThaiTest.DS72_MoiMa_DungNhanTongVaMucNhan` | Không có test hành vi |
| SV01-A3 | Quyền khác Bình thường: nhãn nổi bật, dòng "Bạn chưa thể đặt trước hoặc đăng ký chờ", nút Xem lý do → SCR-SV-14 (có nút Quay lại) | Đạt | Thiết bị + JVM-cấu trúc | `D19-L` mục 3.1 (`SV-01_360_1.0_1.png` qua proxy `sv-toi-bi-chan.json`); `NavGraphD07Test.FA53_TrangChu_ChiNoiDichDaCoVaKhongXoaNganXep` | Không có test hành vi |
| SV01-A4 | Lỗi tải hồ sơ: chỉ thẻ quyền mượn lỗi + Thử lại; tám lối vào vẫn dùng được | Đạt | Thiết bị + JVM-hành vi | `D19-L` mục 3.5 & 3.10 (lỗi mạng trên SCR-SV-01); `TaiHoSoViewModelTest.FA33_Loi500_ChuyenSangLoiKemApiError`; `ManHinhTrangChuD07Test.UI51_Layout_CoKeoLamMoiVungTheLoiVaDuLieuTheo` | Không có test hành vi |
| SV01-A5 | Đang tải: chỉ báo ở vùng thẻ, không che lối vào | Đạt | JVM-hành vi + JVM-cấu trúc | `TaiHoSoViewModelTest.FA56_LoadLanDau_DangTaiRoiThanhCong`; `ManHinhTrangChuD07Test.UI51_Layout_CoKeoLamMoiVungTheLoiVaDuLieuTheo` | Không có test hành vi |
| SV01-A6 | Kéo để làm mới | Đạt | JVM-hành vi + JVM-cấu trúc | `TaiHoSoViewModelTest.FC62_Refresh_TaiVoDieuKien`; `ManHinhTrangChuD07Test.UI51_Layout_CoKeoLamMoiVungTheLoiVaDuLieuTheo` | Không có test hành vi |
| SV01-A7 | Tám lối vào mở đúng đích: SV-02, SV-04 (qua cổng), SV-06, SV-08, SV-09, SV-11, SV-12, SV-14 | Đạt | Thiết bị + JVM-cấu trúc | `D28-L` ca R01 trên `D28K0001` (`r01_1_tracuu`..`r01_8_hoso`, Back về Trang chủ); `LoiVaoTrangChuTest`; `LuoiDieuHuongSinhVienD28Test` | Không có test hành vi |
| SV01-A8 | Đặt trước qua cổng quyền mượn: Bình thường → SV-04; khác → SV-14 bị chặn (hành động Đặt trước); lỗi cổng → khối thông báo, không điều hướng | Đạt | JVM-hành vi + Thiết bị | `TrangChuViewModelTest.UFSV02_DatTruocQuyenBinhThuong_DuocPhep`, `DXUF03_DatTruocQuyenBiChan_KhongDuocPhepVaMoiLanGoiSvToiMoi`; `CongQuyenMuonTest.UFSV02_LoiMang_HienLoiVaKhongDiTiep`; `D17-L` ca C05 | — |
| SV01-A9 | Không có huy hiệu thông báo chưa đọc | Đạt | JVM-cấu trúc + Thiết bị | `KhungDieuHuongD06Test.UI41_Menu_BonMucTrungMaBonTabGocTheoThuTu`; `ManHinhThongBaoD16Test.FA10_ChiDoc_KhongDanhDauDaDocXoaHuyHieuHayPush`; `D19-L` mục 3.1 | Không có test hành vi |

### SCR-SV-02 Tra cứu thiết bị (UI 5.2)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV02-B1 | Tìm theo tên (khi xác nhận hoặc ngừng gõ), tải lại từ trang 1 | Đạt | JVM-hành vi + Thiết bị | `TraCuuThietBiViewModelTest.DXFA05_GoLienTiep_ChiMotHenGioConHieuLucVaDoTre400`, `DXFA05_XacNhanBangPhimTim_GuiNgayVaHuyHenGio`; `D17-L` ca C02 | — |
| SV02-B2 | Bộ lọc Loại thiết bị (nguồn `svDsLoaiThietBi`) | Đạt | JVM-hành vi + Thiết bị | `TraCuuThietBiViewModelTest.UISV02_MoManHinh_TaiTrangMotVaHaiNguonBoLoc`, `UISV02_NguonBoLocNhieuTrang_TaiDuTungTrangVoiKichThuocToiDa`; `TraCuuRepositoryTest.UISV02_NguonLoai_DungDuongDanTrangVaGiaiMa`; `D17-L` ca C02 | — |
| SV02-B3 | Bộ lọc Phòng thiết bị (tên phòng + cơ sở) | Đạt | JVM-hành vi + Thiết bị | `TraCuuThietBiViewModelTest.UISV02_MoManHinh_TaiTrangMotVaHaiNguonBoLoc`; `TraCuuRepositoryTest.UISV02_NguonPhong_DungDuongDanTrangVaGiaiMa`; `D17-L` ca C02 | — |
| SV02-B4 | Bộ lọc Tình trạng hàng (Tất cả/Còn hàng/Hết hàng) | Đạt | JVM-hành vi + Thiết bị | `TraCuuThietBiViewModelTest.FA310_DoiBoLoc_VeTrangMotVaHuyYeuCauCu`; `TraCuuRepositoryTest.UISV02_TraCuuDayDuBoLoc_GuiDungDuongDanVaTenThamSo`; `D17-L` ca C02 | — |
| SV02-B5 | Rỗng: "Không tìm thấy thiết bị phù hợp" + Xóa bộ lọc | Đạt | JVM-hành vi + Thiết bị | `TraCuuThietBiViewModelTest.UISV02_TrangDauKhongCoDong_LaRongKhongPhaiLoi`; `ManHinhTraCuuD08Test.UI52_Chu_NguyenVanTaiLieu`; `D17-L` ca C02 | — |
| SV02-B6 | Lỗi tải danh sách bộ lọc: danh sách kết quả vẫn dùng được; **từng bộ lọc** có lỗi riêng + Thử lại | Đạt | JVM-hành vi | `TraCuuThietBiViewModelTest.UISV02_LoiNguonLoai_KhongAnhHuongPhongVaDanhSachRoiThuLaiRieng`, `UISV02_LoiNguonPhong_KhongAnhHuongLoaiVaDanhSach` | — |
| SV02-B7 | Lỗi tải danh sách kết quả + Thử lại; ô tìm kiếm không biến mất | Đạt | JVM-hành vi + Thiết bị | `TraCuuThietBiViewModelTest.UISV02_TrangDauLoi_HienLoiVaKhongGiuDongCu`, `FA51_KeoLamMoiLoi_GiuNguyenDongCuVaHienLoiRoiThuLaiThanhCong`; `D19-L` mục 3.5 & 3.10 (lỗi 500, mạng) | — |
| SV02-B8 | Cuộn tới cuối tải trang kế đến khi đủ `tongSo`; lỗi tải thêm có thử lại | Đạt | JVM-hành vi | `TraCuuThietBiViewModelTest.FA56_TaiThemDenKhiDuTongSo_RoiDung`, `FA56_LoiTaiThem_GiuDongCuVaThuLaiDungTrangDo` | — |
| SV02-B9 | Dòng `soLuongKhaDung` = 0 mang nhãn Hết hàng | Đạt | Thiết bị + JVM-cấu trúc | `D17-L` ca C09 (`Laptop · Hết hàng`); `ManHinhTraCuuD08Test.DS85_DongKetQua_DungStyleListRowVaCacThanhPhan` | Không có test hành vi |
| SV02-B10 | Chọn dòng → SCR-SV-03 với `maLoai`, `maPhong` | Đạt | Thiết bị + JVM-cấu trúc | `D17-L` ca C03; `ManHinhChiTietLoaiD09Test.UI52_DongKetQua_BamDuocVaMoSCRSV03`; `NavGraphD09Test.FA53_TraCuuMoChiTiet_VaChiTietMoHoSo_KhongXoaNganXep` | Không có test hành vi |
| SV02-B11 | Nút Xóa bộ lọc chỉ hiện khi có bộ lọc đang áp dụng | Đạt | JVM-hành vi + Thiết bị | `TraCuuThietBiViewModelTest.UISV02_XoaMotBoLocVaXoaTatCa_VeTrangMotMoiLan`; `D19-L` mục 3.1 (`SV-02_320_1.3_1.png`) | — |
| SV02-B12 | Kéo để làm mới | Đạt | JVM-hành vi + JVM-cấu trúc | `TraCuuThietBiViewModelTest.FA51_KeoLamMoiLoi_GiuNguyenDongCuVaHienLoiRoiThuLaiThanhCong`; `ManHinhTraCuuD08Test.UI52_Layout_CoKeoLamMoiVaDanhSachRecyclerView` | — |

### SCR-SV-03 Chi tiết loại tại phòng (UI 5.3)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV03-C1 | Hiển thị đủ khối; ẩn Mô tả và Thông số khi rỗng | Đạt | JVM-hành vi + Thiết bị | `ChiTietLoaiTrinhBayTest.UISV03_CoChu_AnKhiNullRongHoacChiKhoangTrang`, `UISV03_DsThongSo_BoDongRongGiuThuTu`; `D17-L` ca C03 | — |
| SV03-C2 | Dải ảnh danh mục; không ảnh → hình thay thế | Đạt | JVM-hành vi + JVM-cấu trúc | `ChiTietLoaiTrinhBayTest.UISV03_DsUrlAnh_GiuThuTuVaBoPhanTuNullHoacUrlRong`; `ManHinhChiTietLoaiD09Test.CMP23_ViewAnhGallery_CoDaiAnhVaKhoiLoi`, `CMP23_TaiNguyen_CoBieuTuongVaNenOAnh` | — |
| SV03-C3 | Còn hàng → chỉ nút Đặt trước | Đạt | JVM-hành vi + Thiết bị | `ChiTietLoaiThietBiViewModelTest.UISV03_TaiConHang_GoiDungMaVaThanhCongVoiNutDatTruoc`; `ChiTietLoaiTrinhBayTest.UISV03_SoLuongLonHonKhong_LaNutDatTruoc`; `D17-L` ca C03 | — |
| SV03-C4 | Hết hàng → nhãn Hết hàng, nút Đăng ký chờ, ngày dự kiến hoặc "Chưa có ngày dự kiến" | Đạt | JVM-hành vi + Thiết bị | `ChiTietLoaiThietBiViewModelTest.UISV03_TaiHetHang_NutDangKyChoVaCoNgayDuKien`; `ChiTietLoaiTrinhBayTest.UISV03_NgayDuKien_GioVietNamHoacThongDiepChuaCoNgay`; `D17-L` ca C09 | — |
| SV03-C5 | Đặt trước, quyền Bình thường → SV-04 (số lượng 1, phòng/loại đã chọn) | Đạt | JVM-hành vi + Thiết bị | `ChiTietLoaiThietBiViewModelTest.UISV03_CongBinhThuong_DatTruoc_DuocPhepVaGoiSvToiMoi`; `SoanPhieuViewModelTest.UISV04_KhoiTaoMaPhongVaMaLoai_ChonSanPhongVaLoaiSoLuongMot`; `ManHinhLoiVaoSoanPhieuD10Test.FA53_ChiTietLoai_DatTruocMoSoanPhieuVoiMaPhongVaMaLoai`; `D17-L` ca C05 | — |
| SV03-C6 | Đặt trước hoặc Đăng ký chờ, quyền khác Bình thường → SV-14 bị chặn nêu đúng hành động; **không gửi** `POST /sv/dang-ky-cho` | Đạt | JVM-hành vi | `ChiTietLoaiThietBiViewModelTest.UISV03_CongTamKhoa_DatTruoc_BiChanVaNeuDungHanhDong`, `UISV03_CongCamMuonDaiHan_DangKyCho_BiChanVaKhongGuiDangKyCho` | — |
| SV03-C7 | Đăng ký chờ thành công → DLG-SV-01 | Đạt | JVM-hành vi + Thiết bị | `ChiTietLoaiThietBiViewModelTest.UISV03_D13_GuiDangKyCho_GuiDungPhongVaLoaiRoiPhatDangKyCho`; `NoiDuManHinhSinhVienD16Test.UI53_UI54_HopThoaiDaDangKyChoDuocMoTuChiTietLoaiVaSoanPhieu`; `D17-L` ca C10 | — |
| SV03-C8 | `CON_HANG_KHONG_DANG_KY_CHO` → thông báo còn hàng, tải lại chi tiết, mở SV-04 | Đạt | JVM-hành vi | `GuiDangKyChoTest.UI53_Loi422ConHang_PhanLoaiConHangVaChoGuiLai`; `TrinhBayLoiDangKyChoTest.UI53_Gui_MaLoaiNghiepVuDuocPhanLoaiDung` | — |
| SV03-C9 | `SV_BI_KHOA_QUYEN_MUON` → SV-14 bị chặn | Đạt | JVM-hành vi | `GuiDangKyChoTest.UI53_Loi422BiKhoa_PhanLoaiBiKhoaQuyenMuon`; `TrinhBayLoiDangKyChoTest.UI53_Gui_MaLoaiNghiepVuDuocPhanLoaiDung` | — |
| SV03-C10 | `KHONG_TIM_THAY` → báo không tìm thấy, về SV-02 và tải lại | Đạt | JVM-hành vi | `ChiTietLoaiThietBiViewModelTest.UISV03_MaKhongTonTai404_LoiKhongTimThayVaKhongCoDuLieu`; `ChiTietLoaiTrinhBayTest.UI32_LaKhongTimThay_ChiKhiHttp404`; `TraCuuRepositoryChiTietTest.UISV03_ChiTiet404_ChuanHoaThanhLoiHttpKhongTimThay` | — |
| SV03-C11 | Đang chờ Đăng ký chờ: nút vô hiệu, hiển thị đang xử lý | Đạt | JVM-hành vi | `GuiDangKyChoTest.FA311_DangGui_BamLanHaiBiBoQuaVaChiGoiMotLan` | — |
| SV03-C12 | Lỗi tải chi tiết + Thử lại | Đạt | JVM-hành vi | `ChiTietLoaiThietBiViewModelTest.FA56_RefreshLoiMang_GiuDuLieuCuVaBaoLoi` | — |
| SV03-C13 | Lỗi của bước kiểm tra quyền mượn hiển thị trong khối thông báo, không điều hướng | Đạt | JVM-hành vi | `ChiTietLoaiThietBiViewModelTest.UISV03_CongLoiMang_KhongDiTiepVaKhongPhatSuKien`, `UISV03_CongLoiHeThong500_KhongDiTiepVaGiuMaTheoDoi`, `UISV03_CongLoiRoiChonLai_GoiSvToiMoiVaXoaLoi` | — |

### SCR-SV-04 Soạn phiếu (UI 5.4)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV04-D1 | Cổng quyền mượn ở **mọi lối vào**: SV-01, SV-03, SV-06, SV-07 | Đạt | JVM-hành vi + JVM-cấu trúc | `TrangChuViewModelTest.UFSV02_DatTruocQuyenBinhThuong_DuocPhep`; `ChiTietLoaiThietBiViewModelTest.UISV03_CongBinhThuong_DatTruoc_...`; `DanhSachPhieuYeuCauViewModelTest.FA53_TaoPhieuMoi_MoiLanGoiSvToiMoiVaQuyenBinhThuongDuocPhep`; `ChiTietPhieuYeuCauViewModelTest.FA53_TaoPhieuMoi_MoiLanGoiSvToiMoi`; `LuoiDieuHuongSinhVienD28Test.UFSV03_MoiLoiVaoSoanPhieuVaDangKyChoDeoCongQuyenMuonDuaSangHoSoBiChan` | — |
| SV04-D2 | Chọn phòng → nạp danh sách loại của phòng | Đạt | JVM-hành vi + Thiết bị | `SoanPhieuViewModelTest.UISV04_ChonPhong_GoiTraCuuDungMaPhongTrang1`; `D17-L` ca C05 | — |
| SV04-D3 | Đổi phòng khi đã chọn loại → xác nhận xóa danh sách đã chọn | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.DXUI06_DoiPhongKhiDaChonLoai_ChoXacNhanVaGiuNguyenLuaChon`, `DXUI06_XacNhanDoiPhong_XoaLuaChonVaTaiLoaiPhongMoi`, `DXUI06_HuyDoiPhong_GiuPhongVaLuaChon` | — |
| SV04-D4 | Bộ chọn số lượng 1…`soLuongKhaDung`; 0/bỏ chọn = không đưa vào phiếu; dòng hết hàng vô hiệu + nhãn + liên kết Đăng ký chờ | Đạt | JVM-hành vi + JVM-cấu trúc | `SoanPhieuViewModelTest.CMP10_SoLuong_KepTrongKhoangKhong_DenKhaDungVaKhongGachNgangHetHang`, `CMP10_NhieuLoaiTrongMotPhieu_GiuDungThuTuChon`; `ManHinhSoanPhieuD10Test.UI54_DongLoai_CoBoChonSoLuongNhanHetHangVaLienKetDangKyCho` | — |
| SV04-D5 | Thời gian mượn dự kiến: số nguyên giờ ≥ 1 | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV04_ThoiGian_ChiNhanSoNguyenTu1` | — |
| SV04-D6 | Nút Xem lại chỉ bật khi đủ điều kiện | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV04_XemLai_ChiBatKhiCoPhongLoaiVaThoiGianHopLe` | — |
| SV04-D7 | Phòng không có loại → "Phòng này chưa có thiết bị để đặt…" | Đạt | JVM-hành vi + JVM-cấu trúc | `SoanPhieuViewModelTest.UISV04_PhongKhongCoLoai_TrangThaiRong`; `ManHinhSoanPhieuD10Test.UI54_Chu_NguyenVanTaiLieu` | — |
| SV04-D8 | Danh sách dài tải thêm khi cuộn | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.DXUI13_TaiThemTheoTongSoVaLoiTaiThemGiuDongCu` | — |
| SV04-D9 | Liên kết Đăng ký chờ: qua cổng quyền mượn; thành công → DLG-SV-01; giữ nguyên lựa chọn | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UFSV02_DangKyChoOSoanPhieu_GoiSvToiMoiVaKhongMatLuaChon`, `UFSV02_D13_DangKyCho_CongChoPhepRoiGuiDungPhongVaLoaiVuaBam` | — |
| SV04-D10 | Quay lại từ SV-05 sau lỗi: giữ nội dung, lỗi đặt đúng chỗ | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV05_Loi400_VeSuaGiuNhapVaGanLoiVaoDongLoai`, `UISV05_Loi422VuotGioiHanVaThoiGian_VeSuaGiuNhap` | — |
| SV04-D11 | Sau `SO_LUONG_KHA_DUNG_THAY_DOI`: tải lại số lượng, đưa về mức tối đa, loại hết hàng bị bỏ và hiện liên kết Đăng ký chờ | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV04_MoLai_GiuLuaChonVaKepTheoSoKhaDungMoiBoLoaiHetHang`, `UISV05_Loi409_VeSuaGiuNhapVaBaoSoLuongThayDoi` | — |
| SV04-D12 | Lỗi tải phòng hoặc danh sách loại + Thử lại (từng vùng) | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV04_LoiTaiPhong_HienLoiVaThuLaiTaiLai`, `UISV04_LoiTaiLoai_HienLoiVaThuLaiTaiLai` | — |

### SCR-SV-05 Xem lại và gửi (UI 5.5)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV05-E1 | Tóm tắt phiếu: phòng, từng loại + số lượng, giờ | Đạt | JVM-hành vi + Thiết bị | `SoanPhieuViewModelTest.UISV05_TomTat_CoTenPhongCoSoTenLoaiSoLuongVaGio`; `D19-L` mục 3.1 (`SV-05_320_1.3_1.png`) | — |
| SV05-E2 | Gửi: vô hiệu trong lúc chờ (chống gửi trùng) | Đạt | JVM-hành vi + Thiết bị | `SoanPhieuViewModelTest.UISV05_BamDup_ChiPhatMotYeuCauKhiDangCho`; `D27-L` ca W2a (`btn_xem_lai.enabled=false`) | — |
| SV05-E3 | Sửa → về SV-04 giữ nội dung | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV05_ChuanBiXemLai_BoLoiCuVaSuKienTonDongNhungGiuChuaXacDinh` (giữ `SoanPhieuViewModel` trong `soanPhieuGraph`) | — |
| SV05-E4 | Thành công → SV-07 ở chế độ vừa gửi | Đạt | JVM-hành vi + Thiết bị | `SoanPhieuViewModelTest.UISV05_GuiThanhCong_PhatSuKienMoChiTietVuaGuiMotLan`; `D17-L` ca C05 | — |
| SV05-E5 | `VUOT_GIOI_HAN_THIET_BI` → SV-04, thông báo cạnh ô số lượng | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV05_Loi422VuotGioiHanVaThoiGian_VeSuaGiuNhap`; `TrinhBayLoiGuiPhieuTest.UI55_MaLoiNghiepVu_PhanNhanhTheoMaLoi` | — |
| SV05-E6 | `VUOT_THOI_GIAN_MUON_TOI_DA` → SV-04, thông báo cạnh ô thời gian | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV05_Loi422VuotGioiHanVaThoiGian_VeSuaGiuNhap`; `TrinhBayLoiGuiPhieuTest.UI55_ChiTietThoiGian_ChiKhiMayChuCoTra` | — |
| SV05-E7 | `SV_THE_HET_HAN` / `SV_KHONG_CON_THEO_HOC`: không cho gửi, hiện lý do, không đường gửi lại | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV05_TheHetHanVaKhongConTheoHoc_ChanGuiKhongDieuHuong`; `TrinhBayLoiGuiPhieuTest.UI55_MaLoiNghiepVu_PhanNhanhTheoMaLoi` | — |
| SV05-E8 | `SV_BI_KHOA_QUYEN_MUON` → SV-14 bị chặn | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV05_QuyenBiKhoa_ChanGuiVaMoHoSoBiChan` | — |
| SV05-E9 | `SO_LUONG_KHA_DUNG_THAY_DOI` → SV-04 với số lượng tải lại | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV05_Loi409_VeSuaGiuNhapVaBaoSoLuongThayDoi`, `UISV04_MoLai_GiuLuaChonVaKepTheoSoKhaDungMoiBoLoaiHetHang` | — |
| SV05-E10 | `DU_LIEU_KHONG_HOP_LE` → SV-04, lỗi cạnh từng trường | Đạt | JVM-hành vi | `SoanPhieuViewModelTest.UISV05_Loi400_VeSuaGiuNhapVaGanLoiVaoDongLoai`; `LoiTruongPhieuTest.FC66_KhoaDongLoai_VeDungMaLoaiTheoChiSo`, `FC66_KhoaThoiGian_VeOThoiGian` | — |
| SV05-E11 | Quá thời gian/mất kết nối: báo lỗi, không tự POST lại; dẫn SV-06 để kiểm tra phiếu đã tạo chưa | Đạt | JVM-hành vi + Thiết bị | `SoanPhieuViewModelTest.UISV05_MatKetNoi_ChuaXacDinhKhongTuGuiLaiVaKhoaGui`, `UISV05_QuaThoiGian_ChuaXacDinh`; `D27-L` ca W1, W2a, W3 (lưu ý ca W2b rời hẳn graph đang giữ **Chưa kết luận** theo Q2) | — |

### SCR-SV-06 Danh sách phiếu yêu cầu (UI 5.6)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV06-F1 | Dòng: mã yêu cầu, tên phòng, nhãn trạng thái, thời gian gửi; mới nhất trước | Đạt | JVM-hành vi + Thiết bị | `DanhSachPhieuYeuCauViewModelTest.UI56_TrangDau_TaiTrang1KichThuoc20VaGiuThuTuMayChu`; `D17-L` ca C06 | — |
| SV06-F2 | Rỗng: "Bạn chưa gửi phiếu yêu cầu nào" kèm Tạo phiếu mới | Đạt | JVM-hành vi + JVM-cấu trúc | `DanhSachPhieuYeuCauViewModelTest.UI56_Rong_TrangThaiRongKhongPhaiLoi`; `ManHinhPhieuYeuCauD12Test.UI56_Layout_DanhSachCoNutTaoMoiKhoiCanhBaoVaTrangThai` | — |
| SV06-F3 | Chọn dòng → SV-07 | Đạt | Thiết bị + JVM-cấu trúc | `D17-L` ca C07, C08; `D18-L` ca V02-b; `LuoiDieuHuongSinhVienD28Test.UI22_LuoiDieuHuongSinhVien_KhopTaiLieuVaKhongCoTuyenNgoaiGiaiDoan1` | Không có test hành vi |
| SV06-F4 | Tạo phiếu mới qua cổng quyền mượn (Bình thường → SV-04; khác → SV-14 bị chặn) | Đạt | JVM-hành vi + JVM-cấu trúc | `DanhSachPhieuYeuCauViewModelTest.FA53_TaoPhieuMoi_MoiLanGoiSvToiMoiVaQuyenBinhThuongDuocPhep`; `LuoiDieuHuongSinhVienD28Test.UFSV03_MoiLoiVaoSoanPhieuVaDangKyChoDeoCongQuyenMuonDuaSangHoSoBiChan` | — |
| SV06-F5 | Lỗi tải + Thử lại; đang tải | Đạt | JVM-hành vi | `DanhSachPhieuYeuCauViewModelTest.UI32_LoiTrangDau_TrangThaiLoiKemLoi` | — |
| SV06-F6 | Cảnh báo "Chưa xác định được kết quả" khi đến từ SV-05 timeout | Đạt | Thiết bị + JVM-cấu trúc | `D27-L` ca W1, W2a, W3; `ManHinhPhieuYeuCauD12Test.UI56_Layout_DanhSachCoNutTaoMoiKhoiCanhBaoVaTrangThai` | Không có test hành vi |
| SV06-F7 | Kéo để làm mới; vào từ thông báo Duyệt/từ chối | Đạt | JVM-hành vi + Thiết bị | `DanhSachPhieuYeuCauViewModelTest.FA56_LamMoi_GiuDongCuTrongLucTaiVaVeTrang1`; `DichThongBaoTest.UI513_NamLoaiCoDichDungTheoBang`; `D17-L` ca C07 (làm mới); chưa chạy R07 trên thiết bị cho lối vào từ thông báo | — |

### SCR-SV-07 Chi tiết phiếu yêu cầu (UI 5.7)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV07-G1 | Mã, trạng thái, phòng, loại + số lượng, giờ dự kiến, thời gian gửi | Đạt | JVM-hành vi + Thiết bị | `ChiTietPhieuYeuCauViewModelTest.UI57_Load_GoiChiTietMotLanDungMaVaXoayManHinhKhongTaiLai`; `D17-L` ca C05 | — |
| SV07-G2 | Khối theo trạng thái: Chờ duyệt | Đạt | JVM-hành vi + Thiết bị | `ChiTietPhieuTrinhBayTest.UI57_Khoi_MoiTrangThaiDungKhoi`; `D17-L` ca C05 | — |
| SV07-G3 | Khối theo trạng thái: Đã duyệt (thời điểm duyệt, hạn giữ chỗ, đếm ngược) | Đạt | JVM-hành vi + Thiết bị | `ChiTietPhieuTrinhBayTest.UI57_Khoi_MoiTrangThaiDungKhoi`, `FC75_TrangThaiCu_DaDuyetCoHanDaQua`; `D17-L` ca C07 | — |
| SV07-G4 | Khối theo trạng thái: Từ chối (lý do) + Tạo phiếu mới | Đạt | JVM-hành vi + Thiết bị | `ChiTietPhieuTrinhBayTest.UI57_Khoi_MoiTrangThaiDungKhoi`, `UI57_NutTaoPhieuMoi_ChiOTuChoiVaHetHan`; `D17-L` ca C08 | — |
| SV07-G5 | Khối theo trạng thái: Hết hạn — hai nhánh có/không `thoiDiemDuyet` + Tạo phiếu mới | Đạt | JVM-hành vi | `ChiTietPhieuTrinhBayTest.UI57_HetHan_PhanBietTruocVaSauDuyetBangThoiDiemDuyet`, `UI57_NutTaoPhieuMoi_ChiOTuChoiVaHetHan` | — |
| SV07-G6 | Khối theo trạng thái: Đã nhận → liên kết SV-09; Đã hủy và mã lạ: không khối riêng, không lỗi | Đạt | JVM-hành vi + JVM-cấu trúc | `ChiTietPhieuTrinhBayTest.UI57_Khoi_MoiTrangThaiDungKhoi`; `ManHinhLichSuD14Test.UI59_ChiTietPhieuYeuCauNoiLienKetLichSuNhungKhongNoiXemViPham`; `ClientSinhMaLaTest.DXFC21_MoiTruongMaTrangThai_GiaiMaMaLaVaGiuNguyenMa` | — |
| SV07-G7 | Chế độ "vừa gửi": sáu ý, chỉ ở chế độ này | Đạt | JVM-hành vi + Thiết bị | `ChiTietPhieuTrinhBayTest.UI57_LuuY_DuSauYTheoThuTu`; `ManHinhPhieuYeuCauD12Test.UI57_Chu_DuSauLuuYTheoTaiLieu`; `D17-L` ca C05, C07 | — |
| SV07-G8 | Đếm ngược về 0 → tải lại, không tự đổi trạng thái | Đạt | JVM-hành vi | `ChiTietPhieuYeuCauViewModelTest.DAFA18_VeKhong_SauLanTaiLaiDauTienChayNgayVaDungSauDungSauLan`, `DAFA18_Dung_KhiMayChuTraTrangThaiMoi` | — |
| SV07-G9 | `KHONG_TIM_THAY` → báo, về SV-06 và tải lại | Đạt | JVM-hành vi | `ChiTietPhieuYeuCauViewModelTest.UI32_MaKhongTonTai404_LoiKhongTimThayVaKhongCoDuLieu`; `PhieuYeuCauRepositoryDocD12Test.UI57_MayChuTra404_LoiKhongTimThayGiuNguyenMaLoi` | — |
| SV07-G10 | Lỗi tải khác + Thử lại | Đạt | JVM-hành vi | `ChiTietPhieuYeuCauViewModelTest.DAFA18_LoiTrongChuoi_DungChuoiVaGiuDuLieuCu` | — |
| SV07-G11 | Tạo phiếu mới qua cổng quyền mượn | Đạt | JVM-hành vi + JVM-cấu trúc | `ChiTietPhieuYeuCauViewModelTest.FA53_TaoPhieuMoi_MoiLanGoiSvToiMoi`; `LuoiDieuHuongSinhVienD28Test.UFSV03_MoiLoiVaoSoanPhieuVaDangKyChoDeoCongQuyenMuonDuaSangHoSoBiChan` | — |

### SCR-SV-08 Danh sách đăng ký chờ (UI 5.8)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV08-H1 | Dòng: tên loại, phòng, thời điểm đăng ký, nhãn; mới nhất trước | Đạt | JVM-hành vi + Thiết bị | `DanhSachDangKyChoViewModelTest.UI58_TrangDau_TaiTrang1KichThuoc20VaGiuThuTuMayChu`; `D17-L` ca C10 | — |
| SV08-H2 | Đang chờ: số thứ tự + Rời danh sách | Đạt | JVM-hành vi + Thiết bị | `DangKyChoTrinhBayTest.UI58_Khoi_TheoMaTrangThai`, `UI58_NutHanhDong_ChiDangChoVaDaThongBao`, `UI58_NhanHanhDong_RoiVaTuChoiNhan`; `D17-L` ca C10, C11 | — |
| SV08-H3 | Đã thông báo: "Thiết bị đã sẵn sàng", hạn giữ chỗ + đếm ngược, Từ chối nhận | Đạt | JVM-hành vi + Thiết bị | `DangKyChoTrinhBayTest.UI58_DemNguoc_ChiDaThongBaoCoHan`, `UI58_NhanHanhDong_RoiVaTuChoiNhan`; `D17-L` ca C12, C13 | — |
| SV08-H4 | Đã nhận → liên kết SV-09; Đã hủy: không hành động; Hết hạn → liên kết SV-12 | Đạt | JVM-hành vi + JVM-cấu trúc | `DangKyChoTrinhBayTest.UI58_LienKet_DaNhanXemLichSuHetHanXemViPhamCacTrangThaiKhacKhong`, `UI58_GhiChu_BaTrangThaiKetThucCoGhiChuCacTrangThaiKhacKhong`; `NoiLoiVaoD15Test.UI58_DangKyChoNoiHetHanSangViPhamVaGiuDaNhanSangLichSu` | — |
| SV08-H5 | Hộp xác nhận (hai biến thể) nêu không tính vi phạm; Hủy không đổi dữ liệu | Đạt | JVM-hành vi + Thiết bị | `DanhSachDangKyChoViewModelTest.UI58_YeuCauRoi_DangChoVaDaThongBaoPhatSuKienXacNhan_DongKhacBoQua`; `D17-L` ca C11, C13 | — |
| SV08-H6 | Xác nhận → `POST …/roi`, thành công → tải lại | Đạt | JVM-hành vi + Thiết bị | `DanhSachDangKyChoViewModelTest.UI58_XacNhanRoi_ThanhCong_GoiApiDungMaTaiLaiVaDongHop`, `FA311_BamXacNhanHaiLan_ChiGoiRoiMotLan`; `D17-L` ca C11, C13 | — |
| SV08-H7 | `TRANG_THAI_KHONG_HOP_LE` 409 → tải lại, không tự thử lại | Đạt | JVM-hành vi + Thiết bị | `DanhSachDangKyChoViewModelTest.UI58_Roi409_BaoDaThayDoiVaTaiLaiKhongTuGoiLai`; `TrinhBayLoiDangKyChoTest.UI58_Roi_409Va404_LaDaThayDoi`; `D17-L` ca C14 | — |
| SV08-H8 | Rỗng: "Bạn chưa đăng ký chờ thiết bị nào" + lối vào Tra cứu | Đạt | JVM-hành vi + JVM-cấu trúc | `DanhSachDangKyChoViewModelTest.UI58_Rong_TrangThaiRongKhongPhaiLoi`; `ManHinhDangKyChoD13Test.UI_ChuoiD13_DuCacKhoaMaNguonDung`; `LuoiDieuHuongSinhVienD28Test.UI22_LuoiDieuHuongSinhVien_KhopTaiLieuVaKhongCoTuyenNgoaiGiaiDoan1` | — |
| SV08-H9 | Đếm ngược về 0 → tải lại | Đạt | JVM-hành vi | `DanhSachDangKyChoViewModelTest.DAFA18_VeKhong_LanDauChayNgayCacLanSauCach10GiayVaDungSauSauLan` | — |
| SV08-H10 | Lỗi write quá thời gian/mất kết nối: không tự POST lại, kiểm tra trạng thái | Đạt | JVM-hành vi | `DanhSachDangKyChoViewModelTest.FA311_RoiMatMang_ChuaXacDinhTaiLaiVaChanRoiLaiChoDenKhiTaiXong` *(trên thiết bị ca W4/W5 của D27-L đang Bị chặn do không có loại hết hàng)* | — |
| SV08-H11 | Lỗi tải + Thử lại; vào từ DLG, thông báo, Trang chủ | Đạt | JVM-hành vi + Thiết bị | `DanhSachDangKyChoViewModelTest.UI58_LoiMang_TrangThaiLoi`; `DichThongBaoTest.UI513_NamLoaiCoDichDungTheoBang`; `D17-L` ca C10 (vào từ DLG) | — |

### SCR-SV-09 Lịch sử mượn/trả (UI 5.9)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV09-I1 | Dòng: mã phiếu, giờ mượn, giờ hẹn trả, nhãn, số thiết bị; mới nhất trước | Đạt | JVM-hành vi + Thiết bị | `LichSuMuonTraViewModelTest.UI59_TrangDau_TaiTrang1KichThuoc20VaGiuThuTuMayChu`; `D19-L` mục 3.1 (`SV-09_360_1.0_1.png`) | — |
| SV09-I2 | Phiếu Quá hạn nhấn mạnh bằng nhãn | Đạt | JVM-hành vi + Thiết bị | `NhanTrangThaiTest.DS72_MoiMa_DungNhanTongVaMucNhan`; `D19-L` mục 3.1 (`SV-09_360_1.0_1.png`, nhãn `Quá hạn`) | — |
| SV09-I3 | Rỗng: "Bạn chưa có phiếu mượn nào" | Đạt | JVM-hành vi + JVM-cấu trúc | `LichSuMuonTraViewModelTest.UI59_Rong_TrangThaiRongKhongPhaiLoi`; `ManHinhLichSuD14Test.UI59_Layout_DanhSachCoKeoLamMoiVaDauDanhSach` | — |
| SV09-I4 | Chọn dòng → SV-10 | Đạt | Thiết bị + JVM-cấu trúc | `D26-L` ca X1; `D27-L` ca E1; `LuoiDieuHuongSinhVienD28Test.UI22_LuoiDieuHuongSinhVien_KhopTaiLieuVaKhongCoTuyenNgoaiGiaiDoan1` | Không có test hành vi |
| SV09-I5 | Lỗi tải + Thử lại; tải thêm theo cuộn | Đạt | JVM-hành vi | `LichSuMuonTraViewModelTest.FA56_LoiTrangDau_LaTrangThaiLoiVaThuLaiBangRefresh`, `FA56_TaiThem_ChoDenDuTongSoRoiKhongGoiThem`, `FA56_LoiTaiThem_GiuDongCuVaThuLaiDuoc` | — |
| SV09-I6 | Vào từ thông báo Nhắc hạn/Quá hạn, SV-07 (Đã nhận), SV-08 (Đã nhận), Trang chủ | Đạt | Thiết bị + JVM-hành vi + JVM-cấu trúc | `D28-L` ca R07 trên `24520001` (thông báo `Quá hạn` → `Lịch sử mượn/trả`, `r07_quahan_sv09`), R01 từ Trang chủ (`r01_5_lichsu`); `DichThongBaoTest.UI513_NamLoaiCoDichDungTheoBang`; `ManHinhLichSuD14Test.FA53_BaNoiMoSCRSV09_TrangChuChiTietPhieuYeuCauVaDangKyCho` | Không có test hành vi điều hướng Fragment |

### SCR-SV-10 Chi tiết phiếu mượn (UI 5.10)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV10-J1 | Đầu phiếu: mã, nhãn, giờ mượn, hẹn trả, số lần gia hạn | Đạt | JVM-hành vi + Thiết bị | `ChiTietPhieuMuonViewModelTest.UI510_Tai_GoiDungMaPhieuVaCoDuLieu`; `D19-L` mục 3.1 (`SV-10_320_1.3_1.png`) | — |
| SV10-J2 | Từng thiết bị: tên/mã/loại, tình trạng + ảnh lúc giao, kết quả kiểm tra, tình trạng + ảnh lúc trả, giờ trả | Đạt | JVM-hành vi + Thiết bị | `ChiTietPhieuMuonTrinhBayTest.UI510_DaTra_CoKetQuaKiemTra`, `UI510_TraMotPhan_ThietBiDaTraVaChuaTraTachBietTrongCungPhieuDangMuon`; `D26-L` ca X1 | — |
| SV10-J3 | Thiết bị chưa trả: ghi "Chưa trả", trường lúc trả để trống | Đạt | JVM-hành vi | `ChiTietPhieuMuonTrinhBayTest.UI510_ChuaTra_KetQuaRong` | — |
| SV10-J4 | Kết quả Mất: không có giờ trả thực tế | Đạt | JVM-hành vi | `ChiTietPhieuMuonTrinhBayTest.UF_SV_06_Mat_KhongCoNgayTraVaTuongUngTinhTrangMat` | — |
| SV10-J5 | Khối biên bản của phiếu; Chưa nộp có nhắc nộp tiền tại quầy | Đạt | JVM-hành vi + Thiết bị | `ChiTietPhieuMuonTrinhBayTest.UI510_BienBan_NhacNopChiKhiChuaNopVaThoiDiemNopChiKhiDaNop`; `D26-L` ca X1 | — |
| SV10-J6 | Phiếu không có biên bản → ẩn khối | Đạt | JVM-hành vi | `ChiTietPhieuMuonTrinhBayTest.UI510_KhongCoBienBan_DanhSachRong` | — |
| SV10-J7 | Chạm ảnh xem lớn | Đạt | Thiết bị + JVM-cấu trúc | `D27-L` ca E4 (`E4a`: mở `img_anh_lon`); `ManHinhChiTietLoaiD09Test.CMP23_DialogXemAnh_CoLopPhuNutDongVaAnh` | Không có test hành vi |
| SV10-J8 | Ảnh lỗi do URL hết hạn → tải lại chi tiết đúng một lần; không lưu URL | Đạt | JVM-hành vi + Thiết bị | `ChiTietPhieuMuonViewModelTest.FA57_BaoLoiAnh_TaiLaiDungMotLanRoiDung`, `FA57_TaiLaiVIAnhThatBai_LaLoiVaKhongTuLap`; `D27-L` ca E1, E2, S1 *(ca E5 Storage thật đang Bị chặn)* | — |
| SV10-J9 | 403 `KHONG_DU_QUYEN` / 404 `KHONG_TIM_THAY` → báo lỗi tương ứng, về SV-09 | Đạt | JVM-hành vi | `ChiTietPhieuMuonViewModelTest.UI510_Loi403Va404_GiuStatusVaMaLoi`; `ChiTietPhieuMuonTrinhBayTest.UI510_LaKhongDuQuyen_ChiKhi403VaMaLoiKhongDuQuyen` | — |
| SV10-J10 | Lỗi tải khác + Thử lại | Đạt | JVM-hành vi | `ChiTietPhieuMuonViewModelTest.FA57_LamMoiChuDongCapLaiLuotTaiLaiVIAnh` | — |

### SCR-SV-11 Biên bản và phí phạt (UI 5.11)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV11-K1 | Dòng: mã biên bản, mã phiếu mượn, ngày lập, tổng tiền, nhãn, thời điểm nộp khi Đã nộp; mở rộng xem khoản theo thiết bị | Đạt | JVM-hành vi + Thiết bị | `BienBanHienThiTest.UI511_BienBanDaNop_CoThoiDiemNopVaKhongNhacNopTien`; `BienBanPhiPhatViewModelTest.UI511_DoiMoRong_MoRoiAnTheoMaBienBan`; `D26-L` ca X1, X2, X3 | — |
| SV11-K2 | Mã phiếu mượn là liên kết → SV-10 | Đạt | Thiết bị + JVM-cấu trúc | `D28-L` ca R08 trên `24520001` (`tlv_ma_phieu` `PM-261209-001269` → `Chi tiết phiếu mượn`, `r08_sv11_to_sv10`); `ManHinhBienBanD15Test.FA53_NavGraph_DiemDenMoiVaHanhDongMoSCRSV10KhongXoaNganXep`; `LuoiDieuHuongSinhVienD28Test.UI22_LuoiDieuHuongSinhVien_KhopTaiLieuVaKhongCoTuyenNgoaiGiaiDoan1` | Không có test hành vi |
| SV11-K3 | Biên bản Chưa nộp có nhắc nộp phạt | Đạt | JVM-hành vi + Thiết bị | `BienBanHienThiTest.UI511_BienBanChuaNop_NhacNopTienVaKhongCoThoiDiemNop`; `D26-L` ca X1 | — |
| SV11-K4 | Rỗng: "Bạn chưa có biên bản vi phạm nào" | Đạt | JVM-hành vi + Thiết bị | `BienBanPhiPhatViewModelTest.UI511_Rong_TrangThaiRongKhongPhaiLoi`; `D19-L` mục 3.1 (`SV-11_320_1.3_1.png`) | — |
| SV11-K5 | Lỗi tải + Thử lại; tải thêm theo cuộn | Đạt | JVM-hành vi | `BienBanPhiPhatViewModelTest.FA56_LoiTrangDau_LaTrangThaiLoiVaThuLaiBangRefresh`, `FA56_TaiThem_ChoDenDuTongSoRoiKhongGoiThem`, `FA56_LoiTaiThem_GiuDongCuVaThuLaiDuoc` | — |
| SV11-K6 | Vào từ Trang chủ, thông báo Vi phạm/phí phạt, SV-12, SV-14 | Đạt | Thiết bị + JVM-hành vi + JVM-cấu trúc | `D28-L` ca R07 (thông báo `Vi phạm, phí phạt` → `SV-11`, `r07_vipham_sv11`), ca R08 (`SV-12` `BB-261209-001016` → `SV-11`, `r08_sv12_to_sv11`), R01 từ Trang chủ (`r01_6_bienban`); `DichThongBaoTest`; `NoiLoiVaoD15Test.FA53_BonHanhDongNoiMoiKhongXoaNganXep` | Không có test hành vi điều hướng Fragment |

### SCR-SV-12 Danh sách vi phạm (UI 5.12)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV12-L1 | Dòng: nhãn loại, thời điểm ghi nhận, học kỳ; mới nhất trước | Đạt | JVM-hành vi + Thiết bị | `DanhSachViPhamViewModelTest.UI512_TrangDau_TaiTrang1KichThuoc20VaGiuThuTuMayChu`; `D26-L` ca X1, X8 | — |
| SV12-L2 | Có `maBienBan` → liên kết SV-11; không có → "Không có biên bản" | Đạt | JVM-hành vi + Thiết bị | `ViPhamTrinhBayTest.UI512_ViPhamCoBienBan_CoLienKetVaKhongCoThamChieu`, `UI512_KhongDenNhan_KhongCoBienBanVaCoMaThamChieuYeuCau`; `D26-L` ca X1, X8 | — |
| SV12-L3 | Hiển thị mã tham chiếu `maYeuCau`/`maDangKy` khi có | Đạt | JVM-hành vi + Thiết bị | `ViPhamTrinhBayTest.UI512_KhongDenNhanDoDangKyCho_ThamChieuLaMaDangKy`, `UI512_CaHaiMaThamChieu_NoiBangDauPhay`; `D26-L` ca X8 | — |
| SV12-L4 | Rỗng: "Bạn chưa có vi phạm nào" | Đạt | JVM-hành vi + JVM-cấu trúc | `DanhSachViPhamViewModelTest.UI512_Rong_TrangThaiRongKhongPhaiLoi`; `ManHinhViPhamD15Test.UI512_ChuoiTheoTaiLieuVaWireframes` | — |
| SV12-L5 | Lỗi tải + Thử lại; vào từ Trang chủ và SV-08 (Hết hạn) | Đạt | JVM-hành vi + JVM-cấu trúc | `DanhSachViPhamViewModelTest.FA56_LoiTrangDau_LaTrangThaiLoiVaThuLaiBangRefresh`; `NoiLoiVaoD15Test.UI51_TrangChuNoiHaiLoiVaoBienBanVaViPham`, `UI58_DangKyChoNoiHetHanSangViPhamVaGiuDaNhanSangLichSu` | — |

### SCR-SV-13 Thông báo (UI 5.13)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV13-M1 | Dòng: nhãn loại, nội dung, thời điểm gửi; mới nhất trước | Đạt | JVM-hành vi + Thiết bị | `ThongBaoViewModelTest.UI513_TrangDau_TaiTrang1KichThuoc20VaGiuThuTuMayChu`; `D19-L` mục 3.1 (`SV-13_360_1.0_sau.png`) | — |
| SV13-M2 | `NHAC_HAN_TRA`, `QUA_HAN` → SV-09 | Đạt | JVM-hành vi + JVM-cấu trúc | `DichThongBaoTest.UI513_NamLoaiCoDichDungTheoBang`; `ManHinhThongBaoD16Test.FA53_NavGraph_ThongBaoCoDungBonHanhDongMoChongKhongXoaNganXep` | — |
| SV13-M3 | `THIET_BI_CHO_SAN_SANG` → SV-08 | Đạt | JVM-hành vi + JVM-cấu trúc | `DichThongBaoTest.UI513_NamLoaiCoDichDungTheoBang`; `ManHinhThongBaoD16Test.FA53_NavGraph_ThongBaoCoDungBonHanhDongMoChongKhongXoaNganXep` | — |
| SV13-M4 | `DUYET_HOAC_TU_CHOI` → SV-06 | Đạt | JVM-hành vi + JVM-cấu trúc | `DichThongBaoTest.UI513_NamLoaiCoDichDungTheoBang`; `ManHinhThongBaoD16Test.FA53_NavGraph_ThongBaoCoDungBonHanhDongMoChongKhongXoaNganXep` | — |
| SV13-M5 | `VI_PHAM_PHI_PHAT` → SV-11 | Đạt | JVM-hành vi + JVM-cấu trúc | `DichThongBaoTest.UI513_NamLoaiCoDichDungTheoBang`; `ManHinhThongBaoD16Test.FA53_NavGraph_ThongBaoCoDungBonHanhDongMoChongKhongXoaNganXep` | — |
| SV13-M6 | `NHAC_NHO_NV`, `NHAC_BAO_TRI`, loại lạ, thiếu loại: không điều hướng, không lỗi, không hiện chevron/không bấm được | Đạt | JVM-hành vi + JVM-cấu trúc | `DichThongBaoTest.FA53_NhacNhoNvNhacBaoTriLoaiLaVaThieuLoai_KhongCoDich`; `ManHinhThongBaoD16Test.FA53_AdapterDatClickableTheoDichVaChevronChiKhiCoDich`; `ClientSinhMaLaTest.DXFC21_MoiTruongMaTrangThai_GiaiMaMaLaVaGiuNguyenMa` | — |
| SV13-M7 | Rỗng: "Bạn chưa có thông báo nào" | Đạt | JVM-hành vi + JVM-cấu trúc | `ThongBaoViewModelTest.UI513_Rong_TrangThaiRongKhongPhaiLoi`; `ManHinhThongBaoD16Test.UI513_ChuoiTheoTaiLieuVaWireframes` | — |
| SV13-M8 | Lỗi tải + Thử lại; tải thêm theo cuộn, lỗi tải thêm | Đạt | JVM-hành vi | `ThongBaoViewModelTest.FA56_LoiTrangDau_LaTrangThaiLoiVaThuLaiBangRefresh`, `FA56_TaiThem_ChoDenDuTongSoRoiKhongGoiThem`, `FA56_LoiTaiThem_GiuDongCuVaThuLaiDuoc` | — |
| SV13-M9 | Chỉ đọc: không đánh dấu đã đọc/xóa/huy hiệu | Đạt | JVM-cấu trúc | `ManHinhThongBaoD16Test.FA10_ChiDoc_KhongDanhDauDaDocXoaHuyHieuHayPush` | Không có test hành vi |

### SCR-SV-14 Hồ sơ mượn (UI 5.14)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| SV14-N1 | Thông tin SV: mã, tên, lớp, khoa; nhóm; hạn thẻ + trạng thái học; quyền mượn; số thiết bị | Đạt | Thiết bị + JVM-hành vi | `D17-L` ca C04; `D26-L` ca X1; `HoSoMuonRepositoryTest.UFSV08_ThanhCong_TraVeHoSoDungGiaTri` | — |
| SV14-N2 | Hướng dẫn theo quyền mượn: Bình thường (không), Tạm khóa (văn bản mở khóa), Cấm mượn dài hạn (chỉ hiển thị) | Đạt | JVM-hành vi + Thiết bị | `HoSoMuonTrinhBayTest.UFSV08_HuongDan_TheoBaTrangThaiQuyenMuon`; `D26-L` ca X1, X3, X7 | — |
| SV14-N3 | Chế độ bị chặn: banner nêu đúng hành động đã chọn (Đặt trước / Đăng ký chờ) + lý do; không có nút gửi | Đạt | JVM-hành vi + Thiết bị | `HoSoMuonTrinhBayTest.UI514_TieuDeBiChan_TheoHanhDongVuaChon`; `ManHinhHoSoMuonD07Test.UI514_Layout_KhongCoNutMoKhoaHayGoCam`; `D19-L` mục 3.1 (`SV-14_bichan_320_1.3_1.png` proxy) | — |
| SV14-N4 | Biên bản chưa nộp: mã, tiền, ngày lập + liên kết → SV-11; ẩn khi rỗng | Đạt | Thiết bị + JVM-cấu trúc | `D26-L` ca X1, X2, X3, X4, X5, X6; `NoiLoiVaoD15Test.UI514_HoSoCoLienKetXemBienBanMotLanOCuoiTheBienBan` | Không có test hành vi |
| SV14-N5 | "Lý do không được mượn" chỉ khi `hopLe` = false | Đạt | Thiết bị + JVM-cấu trúc | `D26-L` ca X1, X3, X5, X6, X7 (`09baa07`); `ManHinhHoSoMuonD07Test.UI514_Layout_KhongTrungIdVoiBannerView` | Không có test hành vi |
| SV14-N6 | Đăng xuất: không hộp xác nhận; về đăng nhập kể cả khi gọi đăng xuất lỗi | Đạt | JVM-hành vi + Thiết bị | `HoSoMuonViewModelTest.UFCM03_DangXuat_XoaPhienCucBoVaBatTrangThaiDangXuLy`, `UFCM03_DangXuatLoiMang_KhongKhoiPhucPhienVaKhongNemLoi`; `ManHinhHoSoMuonD07Test.UI41_Fragment_DangXuatKhongHopXacNhan`; `D18-L` ca S06 | — |
| SV14-N7 | Nút Quay lại theo ngữ cảnh: có khi từ Xem lý do/ô Hồ sơ/bị chặn; không có khi từ thanh dưới | Đạt | Thiết bị + JVM-cấu trúc | `D19-L` mục 3.1 (`SV-14_320_1.3_1.png`, `SV-14_bichan_320_1.3_1.png`); `NavGraphD07Test.FA53_HoSoMuon_BaThamSoCheDoCoMacDinh`; `ManHinhHoSoMuonD07Test.FA53_MainActivity_DungThamSoSafeArgsVaTabHoSoKhongKhoiPhuc` | Không có test hành vi |
| SV14-N8 | Lỗi tải + Thử lại; đang tải | Đạt | JVM-hành vi + Thiết bị | `TaiHoSoViewModelTest.FA56_LoadLanDau_DangTaiRoiThanhCong`, `FA51_TaiLai_GiuDuLieuCuTrongKhiChoVaKhiLoi`, `FA33_Loi500_ChuyenSangLoiKemApiError`; `D19-L` mục 3.10 (mạng) | — |

### DLG-SV-01 Đã đăng ký chờ (UI 5.15)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| DLG01-O1 | Nội dung: mã đăng ký, tên loại, phòng, nhãn Đang chờ, số thứ tự, giải thích | Đạt | Thiết bị + JVM-cấu trúc | `D17-L` ca C10 (`DK-261204-000191`, `Đang chờ`, `Số thứ tự chờ: 1`); `ManHinhNoiDangKyChoD13Test.UI_DLGSV01_Layout_CoThongTinGiaiThichVaHaiNutDongTruocXemDanhSach` | Không có test hành vi |
| DLG01-O2 | Xem danh sách chờ → SV-08 | Đạt | Thiết bị + JVM-cấu trúc | `D17-L` ca C10; `ManHinhNoiDangKyChoD13Test.UI_DLGSV01_KhongDongKhiChamLopNenVaTraKetQuaXemDanhSach` | Không có test hành vi |
| DLG01-O3 | Đóng → ở lại màn trước | Đạt | JVM-cấu trúc | `ManHinhNoiDangKyChoD13Test.UI_DLGSV01_Layout_CoThongTinGiaiThichVaHaiNutDongTruocXemDanhSach` | Không có test hành vi |
| DLG01-O4 | Mở được từ SV-03 và SV-04; không đóng khi chạm lớp nền | Đạt | JVM-cấu trúc + Thiết bị | `NoiDuManHinhSinhVienD16Test.UI53_UI54_HopThoaiDaDangKyChoDuocMoTuChiTietLoaiVaSoanPhieu`; `ManHinhNoiDangKyChoD13Test.UI_DLGSV01_KhongDongKhiChamLopNenVaTraKetQuaXemDanhSach`; `D17-L` ca C10 (từ SV-03) | Không có test hành vi |
| DLG01-O5 | Xoay màn hình khi hộp đang mở: không mất/không crash | Bị chặn | — | `D28-L` ca R11 Bị chặn do CSDL thử không có loại thiết bị hết hàng (`soLuongKhaDung = 0`, tương tự W4/W5 D27-L) | Không có test |

### Khung điều hướng chung (UI 4.1)

| ID | Nhánh | Kết quả | Loại bằng chứng | Bằng chứng | Nhánh chưa có test |
|---|---|---|---|---|---|
| KHUNG-Z1 | Bốn tab: Trang chủ, Tra cứu, Thông báo, Hồ sơ; chỉ hiện ở màn gốc; mỗi tab giữ ngăn xếp riêng | Đạt | Thiết bị + JVM-cấu trúc | `D18-L` ca V02-a, V02-b, K10; `KhungDieuHuongD06Test.UI41_Menu_BonMucTrungMaBonTabGocTheoThuTu`, `UI41_MainActivity_CungDanhSachTabGocVoiMenu` | Không có test hành vi |
| KHUNG-Z2 | Màn mở chồng có nút Quay lại; Back từ Trang chủ thoát app | Đạt | Thiết bị | `D18-L` ca V03-b (`Back` từ Trang chủ → `NexusLauncherActivity`); `D27-L` ca S2a (`BACK_THOAT_APP=True`) | Không có test hành vi |
| KHUNG-Z3 | Phiên hết hạn ở bất kỳ màn nào → về đăng nhập, xóa ngăn xếp | Đạt | Thiết bị + JVM-hành vi | `D27-L` ca S2a, S2b; `D18-L` ca S07; `SessionManagerTest.DXFA23_KetThucPhien_XoaPhienVaPhatLyDoGiuNguyenApiErrorDungMotLan` | — |

---

## 4. Ca chạy R01–R12 trên thiết bị (Bước 4)

Chạy trên `emulator-5554` (`Pixel_4`, API 29), bản debug `D8989DE6`, tài khoản `D28K0001` kết nối API cục bộ và proxy `D27LProxy.java` / `proxy_d19l.py` (ngoài repo, ảnh chụp và dump UI lưu tại `%TEMP%\d28l`):

| Ca | Mô tả ngắn | Kết quả | Quan sát / Lý do |
|---|---|---|---|
| R01 | Từ Trang chủ chạm lần lượt 8 lối vào; Back sau mỗi lần | **Đạt** | Cả 8 lối vào mở đúng SCR-SV-02, 04, 06, 08, 09, 11, 12, 14 và Back quay về Trang chủ (`r01_1_tracuu`..`r01_8_hoso`, `r01_3_check`, `r01_4_check`) |
| R02 | Quyền Bình thường: chạm Đặt trước thiết bị → SV-04 | **Đạt** | `D28K0001` (`Bình thường`) chạm `Đặt trước thiết bị` mở thẳng `Đặt trước thiết bị` (`r01_2_dattruoc`) |
| R03 | Quyền bị chặn: Trang chủ → Đặt trước; Xem lý do | **Đạt** | `proxy_d19l.py thay /sv/toi ...sv-toi-bi-chan.json`: Trang chủ hiện `Tạm khóa`, nút `Xem lý do`; `Đặt trước thiết bị` mở SV-14 (`Đặt trước không thực hiện được`, có nút Quay lại); `Xem lý do` mở SV-14 (có nút Quay lại) (`r03_home_bichan`, `r03_bichan_dat`, `r03_xem_ly_do`) |
| R04 | Quyền bị chặn: SV-02 → SV-03 → Đặt trước / Đăng ký chờ (không POST) | **Chưa kết luận** | Nhánh còn hàng **Đạt** qua `proxy_d19l.py` (`r04_chitiet`, `r04_bichan`, nhật ký proxy xác nhận 0 `POST`); nhánh hết hàng (`Đăng ký chờ`) **Bị chặn** do CSDL thử không có loại hết hàng (`soLuongKhaDung = 0`) |
| R05 | Quyền bị chặn: SV-04 Đăng ký chờ; SV-05 Gửi trả 422 `SV_BI_KHOA_QUYEN_MUON` | **Chưa chạy** | Chưa dựng được phản hồi 422 `SV_BI_KHOA_QUYEN_MUON` khi gửi phiếu ở SV-05 và chưa có loại hết hàng ở SV-04 |
| R06 | Quyền bị chặn: SV-06 và SV-07 → Tạo phiếu mới | **Chưa kết luận** | Nhánh từ SCR-SV-06 → `Tạo phiếu mới` **Đạt** qua `proxy_d19l.py` mở SV-14 bị chặn (`r06_phieuyc`, `r06_bichan`); nhánh từ SCR-SV-07 chưa chạy vì chưa mở chi tiết phiếu `Từ chối`/`Hết hạn` |
| R07 | SV-13: chạm từng loại thông báo và loại không điều hướng; Back | **Đạt** | Trên `24520001` chạm đủ 4 loại có điều hướng mở đúng đích (`Duyệt hoặc từ chối` → SV-06, `Vi phạm, phí phạt` → SV-11, `Quá hạn` → SV-09, `Thiết bị chờ sẵn sàng` → SV-08) và Back về Thông báo (`r07_duyet_sv06`, `r07_vipham_sv11`, `r07_quahan_sv09`, `r07_choss_sv08`); loại không điều hướng (`NHAC_NHO_NV`, `NHAC_BAO_TRI`) không có trong dữ liệu thử (đã khóa bởi `DichThongBaoTest` và `ManHinhThongBaoD16Test`) |
| R08 | Liên kết: SV-07 → SV-09; SV-08 → SV-09/SV-12; SV-12 → SV-11 → SV-10; SV-14 → SV-11 | **Chưa kết luận** | Trên `24520001` đã kiểm **Đạt** `SV-11 → SV-10` (`PM-261209-001269`, `r08_sv11_to_sv10`) và `SV-12 → SV-11` (`BB-261209-001016`, `r08_sv12_to_sv11`); liên kết `SV-07/SV-08 Đã nhận → SV-09` và `SV-08 Hết hạn → SV-12` chưa có bản ghi tương ứng trên tài khoản thử |
| R09 | Trạng thái rỗng: SV-02, 06, 08, 09, 11, 12, 13 | **Đạt** | Dữ liệu thật `D28K0001` xác nhận SV-08 (`Bạn chưa đăng ký chờ thiết bị nào` + `Tra cứu thiết bị`), SV-09 (`Bạn chưa có phiếu mượn nào`), SV-11 (`Bạn chưa có biên bản vi phạm nào`), SV-12 (`Bạn chưa có vi phạm nào`), SV-13 (`Bạn chưa có thông báo nào`); SV-02 lọc không khớp hiện `Không tìm thấy thiết bị phù hợp` + `Xóa bộ lọc` (`r09_sv02_rong`, `r04_hethang_list`); SV-06 qua `proxy_d19l.py rong` hiện `Bạn chưa gửi phiếu yêu cầu nào` + `Tạo phiếu mới` (`r09_sv06_retry`) |
| R10 | Lỗi một vùng: SV-01 thẻ quyền mượn; SV-02 lọc loại/phòng; SV-04 phòng/loại | **Đạt** | `proxy_d19l.py loi500`: SV-01 chỉ thẻ quyền mượn lỗi `Đã xảy ra lỗi hệ thống.` + `Thử lại`, 8 lối vào vẫn dùng được (`r10_sv01_loi500`); SV-02 ô tìm kiếm giữ nguyên, từng bộ lọc và danh sách có `Thử lại` riêng (`r10_sv02_loi500`). *(Phần SV-04 có `JVM-hành vi` ở `SoanPhieuViewModelTest`, chưa chụp riêng trên máy ở R10)* |
| R11 | DLG-SV-01: Đăng ký chờ từ SV-03 và SV-04; xoay màn hình | **Bị chặn** | CSDL thử không có loại thiết bị hết hàng (`soLuongKhaDung = 0`, `r04_hethang_list`), tương tự W4/W5 của D27-L |
| R12 | Tab: 4 tab, chạm lại tab đang chọn, Back từ Trang chủ, hết phiên 401 ở màn chồng | **Đạt** | Màn chồng ẩn thanh dưới, Back về Trang chủ, Back từ Trang chủ thoát app về `NexusLauncherActivity` (`r12_stacked`, `r12_home`); `D27LProxy mode=phien` 401 ở màn chồng SV-06 xóa phiên và về `SCR-CM-01` (`r12_401_login`). Chuyển 4 tab giữ ngăn xếp kế thừa `D18-L` ca V02-a, K10 |

---

## 5. Sai lệch tài liệu (Bước 1 & mục 3.4)

| # | Sai lệch | Nguồn | Xử lý |
|---|---|---|---|
| S-1 | `BANG_THEO_DOI_40_NGAY.md` D28-L ghi vùng tệp là `apps/android/app/src/main`, `apps/android/app/src/test`; codebase thực tế là `frontend/android/app/src/...` | `BANG_THEO_DOI_40_NGAY.md` D28-L | Giữ đường dẫn codebase, không đổi cấu trúc thư mục |
| S-2 | Kế hoạch dẫn chiếu `KE_HOACH_CHI_TIET_40_NGAY.md` nhưng tệp này không có trong gói tài liệu | `BANG_THEO_DOI_40_NGAY.md` | Không đối chiếu được phần này (đã ghi ở CHECKLIST mục 7) |
| S-3 | Một số tài liệu ở `docs_md` cũ hơn `frontend/docs/` trong codebase (ví dụ `README.md` gốc ghi "Next.js 14 & Android Native Java") | So sánh `docs_md` và `frontend/docs/` | Lấy `frontend/docs/` trong codebase làm nguồn chuẩn |

---

## 6. Lỗi đã sửa (Bước 5)

Không có lỗi chức năng `F-xx` mới nào tái hiện được qua test JVM (`675/675` PASS, `LuoiDieuHuongSinhVienD28Test` `2/2` PASS khớp 40/40 cạnh `nav_graph.xml`). Không thực hiện sửa đổi mã nguồn `src/main`.

---

## 7. Lỗi còn lại và tồn đọng (OPEN)

Các tồn đọng mang sang từ các ngày trước và các ca chưa kiểm được trong D28-L (giữ nguyên trạng thái OPEN, chờ xác nhận owner từ nhóm):

| ID | Màn hình / Phạm vi | Nhánh | Mô tả | Vì sao chưa sửa | Owner đề xuất (chờ xác nhận) | Tiêu đề ticket đề xuất |
|---|---|---|---|---|---|---|
| Q1 | SCR-SV-10 | SV10-J7 | Ảnh xem lớn (`ImageViewerDialogFragment`) lấy lại từ RAM cache Glide khi mở lại trong cùng phiên nếu URL gốc đã hết hạn | Mang sang từ D27-L (cần quyết định nghiệp vụ/thiết kế) | Long | `[PHASE 2] Android SCR-SV-10: Xử lý cache ảnh xem lớn khi URL hết hạn` |
| Q2 | SCR-SV-04 / SCR-SV-06 | SV05-E11 | Khi người dùng thoát hẳn `soanPhieuGraph` về Trang chủ lúc POST phiếu đang chờ, `SoanPhieuViewModel` bị hủy nên khi quay lại SCR-SV-04 không còn cảnh báo "chưa xác định" (D27-L ca W2b Chưa kết luận) | Mang sang từ D27-L (cần quyết định phạm vi lưu trạng thái cảnh báo) | Long | `[PHASE 2] Android SCR-SV-04/06: Quyết định cảnh báo chưa xác định sau khi rời nav graph con` |
| Q3 | SCR-SV-10 | SV10-J8 | Xem xét bổ sung cơ chế xóa/ẩn cảnh báo khi ảnh tải lại thành công hoặc giữ nguyên thiết kế hiện tại | Mang sang từ D27-L | Long | `[PHASE 2] Android SCR-SV-10: Rà soát hành vi thử lại ảnh ký` |
| DG-1 | Toàn bộ Android | — | `:app:spotlessJavaCheck` còn 196 tệp Java lệch định dạng (chủ yếu wrap Javadoc > 100 ký tự) | Chưa chốt thời điểm chạy `spotlessApply` hàng loạt (tránh diff lớn) | Long | `[PHASE 2] Android: Chạy spotlessApply đồng bộ định dạng 196 tệp Java` |
| DG-3 (P-1, C-01) | SCR-SV-06, SCR-SV-09 | — | Ở `320 dp / 1,3`: tiêu đề `Phiếu yêu cầu của…` rút gọn; mã `YC`/`PM` gãy dòng ở chữ số cuối | Đổi bố cục sẽ khác demo; DS/UI-Screens chưa quy định tiêu đề nhiều dòng | Long | `[PHASE 2] Android SCR-SV-06/09: Chốt bố cục 320 dp cỡ chữ 1,3 cho tiêu đề và mã phiếu` |
| E5 | SCR-SV-10 | SV10-J8 | Chưa kiểm chứng hết hạn URL ký thật trên Supabase Storage (≥ 11 phút) | Bị chặn do môi trường cục bộ chưa cấu hình `Supabase:Url` / `Supabase:ServiceRoleKey` | Khôi / Long | `[PHASE 2] E2E Storage: Kiểm chứng URL ký ảnh tình trạng hết hạn trên Supabase thật` |
| W4, W5 | SCR-SV-08 | SV08-H10 | Chưa kiểm chứng write mất kết nối khi rời hàng chờ trên thiết bị thật | Bị chặn ở D27-L do không có loại hết hàng và API từ chối `GIAO_SAU_GIO_DONG_CUA` | Vương / Long | `[PHASE 2] Android SCR-SV-08: Kiểm chứng mất kết nối khi rời hàng chờ trên thiết bị` |
| R04–R06, R08, R11 | Toàn app | DLG01-O5 | Nhánh `DLG01-O5` (xoay màn hình khi mở DLG-SV-01) bị chặn do không có loại hết hàng trong CSDL thử; một số nhánh phụ của R04 (hết hàng), R05 (422), R06 (từ SV-07), R08 (`SV-07/08 Đã nhận/Hết hạn`) chưa có dữ liệu tương ứng | Thiếu loại thiết bị hết hàng và dữ liệu trạng thái cụ thể trên CSDL thử | Long | `[PHASE 2] Android: Kiểm chứng bổ sung R04/R11 (hết hàng), R05 (422) và R08 (SV-07/08)` |

---

## 8. Tổng kết theo màn

Bảng đếm số hàng ID theo đúng 5 mức kết quả (tổng cộng **151** hàng):

| Màn hình | Tổng hàng | Đạt | Không đạt | Chưa chạy | Bị chặn | Chưa kết luận |
|---|---:|---:|---:|---:|---:|---:|
| SCR-CM-03 | 6 | 6 | 0 | 0 | 0 | 0 |
| SCR-CM-01 | 7 | 7 | 0 | 0 | 0 | 0 |
| SCR-SV-01 | 9 | 9 | 0 | 0 | 0 | 0 |
| SCR-SV-02 | 12 | 12 | 0 | 0 | 0 | 0 |
| SCR-SV-03 | 13 | 13 | 0 | 0 | 0 | 0 |
| SCR-SV-04 | 12 | 12 | 0 | 0 | 0 | 0 |
| SCR-SV-05 | 11 | 11 | 0 | 0 | 0 | 0 |
| SCR-SV-06 | 7 | 7 | 0 | 0 | 0 | 0 |
| SCR-SV-07 | 11 | 11 | 0 | 0 | 0 | 0 |
| SCR-SV-08 | 11 | 11 | 0 | 0 | 0 | 0 |
| SCR-SV-09 | 6 | 6 | 0 | 0 | 0 | 0 |
| SCR-SV-10 | 10 | 10 | 0 | 0 | 0 | 0 |
| SCR-SV-11 | 6 | 6 | 0 | 0 | 0 | 0 |
| SCR-SV-12 | 5 | 5 | 0 | 0 | 0 | 0 |
| SCR-SV-13 | 9 | 9 | 0 | 0 | 0 | 0 |
| SCR-SV-14 | 8 | 8 | 0 | 0 | 0 | 0 |
| DLG-SV-01 | 5 | 4 | 0 | 0 | 1 | 0 |
| Khung điều hướng | 3 | 3 | 0 | 0 | 0 | 0 |
| **Tổng cộng** | **151** | **150** | **0** | **0** | **1** | **0** |

---

## 9. Giới hạn kiểm chứng

1. **Test `JVM-cấu trúc` không chứng minh hành vi chạy thật:** `LuoiDieuHuongSinhVienD28Test` và các test `ManHinh*D0x/D1xTest` đọc XML/`nav_graph.xml`/mã nguồn; chúng xác nhận đủ đường dẫn, ID và chuỗi theo tài liệu nhưng không chạy Fragment trên máy thật.
2. **Các ca còn thiếu dữ liệu trên thiết bị:** đã chạy được R01, R02, R03, R04 (còn hàng), R06 (từ SV-06), R07, R08 (`SV-11 → SV-10`, `SV-12 → SV-11`), R09, R10, R12 trên `emulator-5554` với `D28K0001` và `24520001`; chỉ còn nhánh `DLG01-O5` giữ **Bị chặn** do không có loại thiết bị hết hàng trong CSDL thử (và một số nhánh phụ R04 hết hàng, R05 422, R06 từ SV-07, R08 `SV-07/08 Đã nhận/Hết hạn` chưa có dữ liệu tương ứng).
3. **Bằng chứng kế thừa từ proxy/fixture không phải máy chủ thật:** một số nhánh ở `D19-L`/`D27-L` dùng proxy cục bộ và fixture `sv-toi-bi-chan.json`.
4. **Emulator không phải thiết bị thật:** mọi quan sát thiết bị kế thừa từ `D17-L`–`D27-L` đều chạy trên emulator Pixel 4 API 29.
5. **Phạm vi D28-L không đo tiếp cận/RC30:** kiểm tra TalkBack, vùng chạm 48 dp, rà lại toàn bộ 320 dp thuộc **D29-L**; E2E hai giao diện trên RC30 thuộc **D30-L**.
