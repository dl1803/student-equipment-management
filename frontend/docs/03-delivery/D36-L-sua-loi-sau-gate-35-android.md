# D36-L — Sửa lỗi sau Gate 35: vùng chạm liên kết Android

Cập nhật: 16/12/2026 · Người lập: Nguyễn Phi Long · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D36-L; `D35-L-gate-35-android-qt05-09.md`; `D32-L` mục 6.

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh / HEAD nền | `fix/android-vung-cham-lien-ket-d36l` / `a53baaf` (`docs/gate-35-android-qt05-09`) |
| Commit sửa lỗi | `8941ddc` (`G35-A01`/`G35-A02`), `360d600` (điều hướng tab Trang chủ) |
| Emulator / API / density | `emulator-5554` (`Pixel_4`, API 29, `1080x2280`, density `440 dpi`) |
| SHA-256 APK sau sửa (`8941ddc`) | `9190FE97E13BB5E575A499CD4E38BBDDBB0204665DBDA55D513A33A71802040A` |
| Bằng chứng thô (ngoài repo) | `%TEMP%\d36l` |

## 2. Lỗi và nguyên nhân

- `G35-A01`, `G35-A02`: hai `TextLinkView` không khai báo `Widget.Ds.Link` nên không có vùng chạm tối thiểu 48 dp. Sửa: thêm style ở `item_dang_ky_cho.xml` và `fragment_chi_tiet_phieu_yeu_cau.xml` (`8941ddc`).
- Điều hướng tab Trang chủ (`360d600`, phát sinh khi kiểm tra lại sau D36-L): khi mở `TraCuuThietBiFragment` hoặc `HoSoMuonFragment` từ ô lối vào trên Trang chủ (mở chồng trên ngăn xếp của `trangChuFragment`) rồi chạm tab Trang chủ ở thanh dưới, `taoTuyChonTab(true)` (`restoreState = true`) khôi phục lại chính màn hình vừa pop, khiến lần chạm 1 vẫn đứng ở Tra cứu/Hồ sơ và phải chạm lần 2 (`onItemReselected` gọi `popBackStack`) mới về Trang chủ. Sửa: trong `MainActivity.caiThanhDieuHuong()`, tab `R.id.trangChuFragment` dùng `taoTuyChonTab(false)` (`restoreState = false`).

## 3. Repro trước / sau

| ID lỗi | Liên kết | Trước (rộng × cao, dp) | Sau (rộng × cao, dp) | Kết quả |
|---|---|---|---|---|
| G35-A01 | `tlv_lien_ket` (Đã nhận) | `136,7 × 19,3` | `154,9 × 48,0` | Đạt (TC-06 / CMP-03 cho liên kết này) |
| G35-A01 | `tlv_lien_ket` (Hết hạn) | `81,8 × 19,3` | `92,7 × 48,0` | Đạt (TC-06 / CMP-03 cho liên kết này) |
| G35-A02 | `tlv_lich_su` | `136,7 × 19,3` | `154,9 × 48,0` | Đạt (TC-06 / CMP-03 cho liên kết này) |

Repro điều hướng tab Trang chủ (`360d600`, `emulator-5554`):

| Kịch bản | Trước sửa | Sau sửa (`360d600`) | Kết quả |
|---|---|---|---|
| K1: Trang chủ → ô Tra cứu thiết bị → chạm tab Trang chủ | Lần 1 vẫn ở `TraCuuThietBiFragment`, lần 2 mới về `TrangChuFragment` | Lần 1 về ngay `TrangChuFragment` | Đạt |
| K2: Trang chủ → ô Hồ sơ mượn (`nav_back_count=1`) → chạm tab Trang chủ | Lần 1 vẫn ở `HoSoMuonFragment`, lần 2 mới về `TrangChuFragment` | Lần 1 về ngay `TrangChuFragment` | Đạt |
| K3: Trang chủ → tab Hồ sơ dưới (`nav_back_count=0`, giữ D07-L) → chạm tab Trang chủ | — | Mở không có nút Quay lại; lần 1 về `TrangChuFragment` | Đạt |
| K4: Trang chủ → tab Tra cứu dưới → chạm tab Trang chủ | — | Về `TrangChuFragment` trong 1 lần chạm | Đạt |
| K5: Trang chủ → tab Thông báo dưới → chạm tab Trang chủ | — | Về `TrangChuFragment` trong 1 lần chạm | Đạt |

Test JVM:
- `G35-A01`/`G35-A02`: trước sửa `2/18` trượt (`UI58_Layout_DauDanhSachVaItemCoDuThanhPhan`, `UI57_Layout_ChiTietCoDuKhoiVaKhongCoNutHuyPhieu`); sau sửa `18/18` đạt (`BUILD SUCCESSFUL`).
- `360d600`: bổ sung kiểm tra cấu trúc chuỗi trong `KhungDieuHuongD06Test.UI41_MainActivity_CungDanhSachTabGocVoiMenu` (`maMuc == R.id.trangChuFragment`); hành vi điều hướng kiểm chứng tay trên emulator (`K1–K5` ở bảng trên).

## 4. Hồi quy

| Kiểm | Kết quả |
|---|---|
| spotlessJavaCheck | Đạt (`BUILD SUCCESSFUL`, exit `0`) |
| testDebugUnitTest | `675/0/0/0` (`BUILD SUCCESSFUL`, exit `0`) |
| assembleDebug | Đạt (`BUILD SUCCESSFUL`, exit `0`) |
| lintDebug | Exit `1` (`1 error, 44 warnings` — lỗi duy nhất `PropertyEscape` ở `local.properties:1` của môi trường cục bộ; 0 lỗi/cảnh báo mới ở 2 layout vừa sửa) |
| R1–R8 | R1: Đạt (`154,9 × 48,0 dp`); R2: Đạt (chạm sát mép trên `y=1244` mở `SCR-SV-09`); R3: Đạt (`92,7 × 48,0 dp` và `154,9 × 48,0 dp`); R4: Đạt (mở `SCR-SV-09`); R5: Đạt (mở `SCR-SV-12`); R6: Đạt (`Đã hủy` không có liên kết, không khoảng trống); R7: Đạt (`Hết hạn` không có liên kết, không khoảng trống); R8 (`320 dp`, `font_scale 1.3`): Đạt (`SV-07` `200,6 × 48,0 dp`, `SV-08` `119,4 × 48,0 dp`, không cắt chữ, không đè nội dung) |

## 5. Còn mở

`G35-A03`..`A10`, `W01`..`W05`, `W07` không xử lý ở D36-L.

## 6. Giới hạn kiểm chứng

Các ca đo trước/sau và hồi quy R1–R8 thực hiện trên emulator `Pixel_4` (API 29) kết nối backend cục bộ (`http://10.0.2.2:5283`); chưa kiểm trên thiết bị thật, API ≥ 31 hoặc TalkBack.

## 7. Trạng thái

Đã sửa, đã đo trên emulator, chờ retest D37-L và review

Người review diff: Chờ review

## 8. Đề xuất cập nhật cột Theo dõi (không sửa tệp kế hoạch trong PR này)

- Trạng thái: Chờ review
- Giờ thực tế: Chưa đo
- PR/build/test evidence: nhánh `fix/android-vung-cham-lien-ket-d36l`, commit `8941ddc`, `360d600`, biên bản `frontend/docs/03-delivery/D36-L-sua-loi-sau-gate-35-android.md`
