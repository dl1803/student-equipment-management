# D36-L — Sửa lỗi sau Gate 35: vùng chạm liên kết Android

Cập nhật: 16/12/2026 · Người lập: Nguyễn Phi Long · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D36-L; `D35-L-gate-35-android-qt05-09.md`; `D32-L` mục 6.

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh / HEAD nền | `fix/android-vung-cham-lien-ket-d36l` / `a53baaf` (`docs/gate-35-android-qt05-09`) |
| Commit sửa lỗi | `8941ddc` |
| Emulator / API / density | `emulator-5554` (`Pixel_4`, API 29, `1080x2280`, density `440 dpi`) |
| SHA-256 APK sau sửa | `9190FE97E13BB5E575A499CD4E38BBDDBB0204665DBDA55D513A33A71802040A` |
| Bằng chứng thô (ngoài repo) | `%TEMP%\d36l` |

## 2. Lỗi và nguyên nhân

`G35-A01`, `G35-A02`: hai `TextLinkView` không khai báo `Widget.Ds.Link` nên không có vùng chạm tối thiểu 48 dp. Sửa: thêm style ở `item_dang_ky_cho.xml` và `fragment_chi_tiet_phieu_yeu_cau.xml`.

## 3. Repro trước / sau

| ID lỗi | Liên kết | Trước (rộng × cao, dp) | Sau (rộng × cao, dp) | Kết quả |
|---|---|---|---|---|
| G35-A01 | `tlv_lien_ket` (Đã nhận) | `136,7 × 19,3` | `154,9 × 48,0` | Đạt (TC-06 / CMP-03 cho liên kết này) |
| G35-A01 | `tlv_lien_ket` (Hết hạn) | `81,8 × 19,3` | `92,7 × 48,0` | Đạt (TC-06 / CMP-03 cho liên kết này) |
| G35-A02 | `tlv_lich_su` | `136,7 × 19,3` | `154,9 × 48,0` | Đạt (TC-06 / CMP-03 cho liên kết này) |

Test JVM: trước sửa `2/18` trượt (`UI58_Layout_DauDanhSachVaItemCoDuThanhPhan`, `UI57_Layout_ChiTietCoDuKhoiVaKhongCoNutHuyPhieu`); sau sửa `18/18` đạt (`BUILD SUCCESSFUL`).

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
- PR/build/test evidence: nhánh `fix/android-vung-cham-lien-ket-d36l`, commit `8941ddc`, biên bản `frontend/docs/03-delivery/D36-L-sua-loi-sau-gate-35-android.md`
