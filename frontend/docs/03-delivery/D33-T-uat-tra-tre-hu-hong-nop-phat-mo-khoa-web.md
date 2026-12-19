# D33-T — UAT trả trễ, hư hỏng, nộp phạt và mở khóa — phía web

Cập nhật: 13/12/2026 · Người lập: Thịnh (FE web)

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D33-T; `User-Flows.md` (luồng nhận trả, lập biên bản, thu phạt); `UI-Screens.md` SCR-NV-08…11; BR về trả trễ, hư hỏng, biên bản, khóa và mở khóa quyền mượn. Bằng chứng thô (JSON API) ở `%TEMP%\d33t`, ngoài repo.

Quy ước kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn · Chưa kết luận**. Mọi dòng **Đạt** là quan sát thật trên web và API, không dùng fixture hay mock, không sửa seed.

**Kết luận: 14 ca đã chạy, Đạt 12 và Không đạt 2 (đều là lỗi hiển thị web, mức Vừa, owner Thịnh). Nhánh QT hủy/điều chỉnh biên bản Bị chặn vì chưa có mật khẩu tài khoản QT thử nghiệm.** Nghiệp vụ phía máy chủ (tính tiền, khóa, mở khóa, vi phạm, thông báo) đúng ở mọi ca.

---

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh / commit | `test/web-uat-d33t` trên `origin/develop` `e8185df` |
| Web | `next dev` cục bộ `http://localhost:3000`, khung nhìn 1440 × 900 |
| Backend | Cục bộ `http://localhost:5283`; **bộ lập lịch tắt** (`Scheduler:Bat` không bật), nên job đánh dấu quá hạn và khóa do quá hạn không chạy |
| CSDL | Supabase môi trường test (`mpmm…`), dùng chung với nhóm |
| Ngày chạy | 13/12/2026, 14:58–15:05 (hư hỏng) và 20:57–21:02 (trả trễ) |
| Cấu hình | Giờ quầy 07:00–17:00, `anHanPhut=15`; khung phạt Nhẹ 15%, Vừa 40%, Nặng 80%; Máy chiếu phí trễ 30.000 VNĐ/ngày; Laptop giá trị 15.000.000 VNĐ |
| Vai trò NV | Web RC30, tài khoản `nvthu01` (Phòng Thiết bị A) |
| Vai trò SV đối ứng | API SV (`24520001`), cùng endpoint Android RC30 dùng |
| Thiết bị | `TEST-LAP-002` (Laptop thử 002), `TEST-MC-001` (Máy chiếu thử 001) |

---

## 2. Chứng từ và dòng thời gian

| Mốc | Thời điểm API (UTC) | Giờ VN | Ghi chú |
|---|---|---|---|
| Nền U33T-01 | — | 14:58 | SV `BINH_THUONG`, `0/2`; `vp=5`, `bb=2`, `tb=20`; NV biên bản `tongSo=3`; `qua-han-30-ngay` `tongSo=0` |
| Mượn `PM-261213-001494` (`TEST-MC-001`) bằng API NV | `07:59:33Z` | 14:59 | Hẹn trả `10:00:00Z` (17:00, máy chủ tính) |
| Mượn `PM-261213-001495` (`TEST-LAP-002`) bằng API NV | `07:59:49Z` | 14:59 | Hẹn trả `10:00:00Z` |
| Web nhận trả `PM-…1495` Hư hỏng, khung Nhẹ | `08:00:21Z` | 15:00 | Phiếu `DA_TRA`; Laptop vào bảo trì |
| Web lập `BB-261213-001119` (đổi sang khung Vừa) | `08:00:53Z` | 15:00 | 6.000.000 VNĐ, `CHUA_NOP`; SV `TAM_KHOA` |
| Web xác nhận đã nhận đủ khi chưa nộp | — | 15:02 | `daMoKhoa=false`, lý do "còn 1 biên bản chưa nộp" |
| Web ghi nhận đã nộp `BB-…1119` | `08:03:04Z` | 15:03 | `DA_NOP`; SV về `BINH_THUONG` |
| Web nhận trả `PM-…1494` Nguyên vẹn, quá hạn | `13:58:24Z` | 20:58 | Trễ ~3 giờ 58 phút sau hạn (quá ân hạn 15 phút) |
| Web lập `BB-261213-001120` (trả trễ) | `13:58:49Z` | 20:58 | 1 ngày × 30.000 = 30.000 VNĐ, `CHUA_NOP`; SV `TAM_KHOA` |
| Web ghi nhận đã nộp `BB-…1120` | `14:01:46Z` | 21:01 | `DA_NOP`; SV về `BINH_THUONG` |
| Web xác nhận đã nhận đủ khi đã bình thường | — | 21:02 | `daMoKhoa=false`, `dsLyDoConKhoa=[]` (xem D-D33T-02) |

---

## 3. Bảng ca U33T-01…U33T-15

| Ca | Màn hình / cách | Expected | Actual | Đối chiếu API | Kết quả |
|---|---|---|---|---|---|
| U33T-01 | API SV, NV | Nền sạch, ghi mốc đếm | SV `BINH_THUONG`, `0/2`; `vp=5`, `bb=2`, `tb=20`, `pm=9`; NV biên bản `tongSo=3`; Laptop, Máy chiếu phòng A khả dụng `1`; quá hạn 30 ngày rỗng | `U33T-01_*.json` | Đạt |
| U33T-02 | Web SCR-NV-09, kết quả Hư hỏng | Bắt buộc mô tả và khung phạt; hộp xác nhận nêu hệ quả | Bấm "Ghi kết quả" khi trống: "Nhập mô tả tình trạng lúc trả", "Chọn khung phạt". Ảnh không bắt buộc (tối đa 5). Hộp xác nhận: "Kết quả không thể đổi sau khi ghi… Hư hỏng, Thiếu phụ kiện: thiết bị vào bảo trì." Ghi xong: phiếu `Đã trả`, thiết bị `Hư hỏng` lúc 15:00 | `U33T-06_pm1495.json`: `HU_HONG`, `ngayGioTraThucTe=08:00:21Z`; Laptop khả dụng `1→0` | Đạt |
| U33T-03 | Web SCR-NV-10, đổi khung phạt | Khoản đề xuất do máy chủ trả; client không tự tính lại tiền | Đề xuất: Hư hỏng, khung Nhẹ, 2.250.000 VNĐ. Đổi sang Vừa 40%: số tiền giữ nguyên, nhãn "Tạm tính" và ghi chú số tiền chính thức do hệ thống tính khi lập | — | Đạt |
| U33T-04 | Web SCR-NV-10, lập biên bản | Máy chủ tính tiền theo khung đã chọn; biên bản `Chưa nộp`; SV tạm khóa và được thông báo | Hộp xác nhận nêu: Chưa nộp, SV chuyển Tạm khóa và được thông báo, số tiền không đổi sau khi lập, chỉ QT điều chỉnh/hủy. Kết quả: `BB-261213-001119`, 6.000.000 VNĐ (40% × 15.000.000), `Chưa nộp` | `U33T-04_*.json`: SV `TAM_KHOA`; `maKhungPhat`=Vừa; thông báo `VI_PHAM_PHI_PHAT` "…6.000.000 đồng. Vui lòng nộp tiền trực tiếp tại quầy." (`tb` 20→21); vi phạm `HU_HONG` (`vp` 5→6) | Đạt |
| U33T-05 | Web SCR-NV-11, "Xác nhận đã nhận đủ thiết bị" khi biên bản chưa nộp | Chưa đủ điều kiện → không mở khóa, nêu lý do do máy chủ trả | `POST …/xac-nhan-nhan-du-thiet-bi` `200`. Banner "Quyền mượn vẫn bị khóa — Trạng thái: Tạm khóa — Còn 1 biên bản vi phạm chưa nộp." | `daMoKhoa=false`, `dsLyDoConKhoa` 1 dòng | Đạt |
| U33T-06 | Web SCR-NV-11, "Ghi nhận đã nộp" `BB-…1119` | Ghi nhận nộp trực tiếp, máy chủ xét mở khóa | Hộp xác nhận: "Xác nhận sinh viên đã nộp tiền trực tiếp tại quầy; hệ thống chỉ ghi nhận rồi xét mở khóa." Banner "Đã ghi nhận nộp tiền biên bản BB-261213-001119. Hệ thống đã xét mở khóa; hồ sơ được tải lại." Hồ sơ: `Bình thường`; danh sách Chưa nộp rỗng | `U33T-06_*.json`: `DA_NOP`, `thoiDiemNop=08:03:04Z`; SV `BINH_THUONG`; không có thông báo mở khóa (`tb` giữ 21) | Đạt |
| U33T-07 | Web SCR-NV-11 sau U33T-06 | Không còn thông tin mâu thuẫn với hồ sơ | Banner cũ của U33T-05 "Quyền mượn vẫn bị khóa / Tạm khóa / Còn 1 biên bản chưa nộp" **vẫn hiện** ngay dưới hồ sơ `Bình thường` (D-D33T-01) | API: SV `BINH_THUONG` | Không đạt |
| U33T-08 | Web SCR-NV-08 → 09, nhận trả quá hạn Nguyên vẹn | Ghi kết quả được; thiết bị về sẵn sàng | Phiếu hiện hẹn trả 17:00, trạng thái `Đang mượn` (job quá hạn tắt, mục 7). Ghi Nguyên vẹn → `Đã trả`, trả lúc 20:58. Lần gửi đầu gặp `401` do hết hạn access token, web tự làm mới phiên và hoàn tất, người dùng không phải thao tác lại | `U33T-08_pm1494.json`: `NGUYEN_VEN`, `ngayGioTraThucTe=13:58:24Z`; Máy chiếu khả dụng `0→1` | Đạt |
| U33T-09 | Web SCR-NV-10, biên bản trả trễ | Máy chủ đề xuất Trả trễ, số ngày trễ và tiền; lập được | Đề xuất: Trả trễ, số ngày trễ `1`, khung `—`, 30.000 VNĐ. Lập: `BB-261213-001120`, 30.000 VNĐ, `Chưa nộp` | `U33T-09_*.json`: vi phạm `TRA_TRE` (`vp` 6→7); thông báo `VI_PHAM_PHI_PHAT` 30.000 đồng (`tb` 21→22); SV `TAM_KHOA`; `soNgayTre=1` | Đạt |
| U33T-10 | Web SCR-NV-11, "Ghi nhận đã nộp" `BB-…1120` (không xác nhận trước) | Ghi nhận nộp, máy chủ mở khóa | Banner "Đã ghi nhận nộp tiền biên bản BB-261213-001120…"; hồ sơ `Bình thường`; Chưa nộp rỗng | `U33T-10_*.json`: `DA_NOP`, `thoiDiemNop=14:01:46Z`; SV `BINH_THUONG` | Đạt |
| U33T-11 | Web SCR-NV-11, "Xác nhận đã nhận đủ" khi SV đã `Bình thường` | Thông điệp không mâu thuẫn trạng thái | Banner cảnh báo "**Quyền mượn vẫn bị khóa** — Trạng thái quyền mượn: Bình thường", không có lý do (D-D33T-02) | `U33T-11_xacnhan.json`: `BINH_THUONG`, `daMoKhoa=false`, `dsLyDoConKhoa=[]` | Không đạt |
| U33T-12 | Web SCR-NV-11, API, mã | Không có mở khóa quyền mượn SV thủ công | Màn hình chỉ có "Ghi nhận đã nộp" và "Xác nhận đã nhận đủ thiết bị". `openapi.yaml` chỉ có `mo-khoa` cho tài khoản nhân viên (`/quan-tri/nhan-vien/{ma}/mo-khoa`), không có endpoint mở khóa SV | — | Đạt |
| U33T-13 | Hồi quy Vitest | Nhánh "quá 30 ngày báo mất" có trong hồi quy và xanh | `npx vitest run` cho `qua-han-30-ngay`, `bien-ban`, `nhan-tra`: 4 tệp, 60/60 ca qua. `QuaHan30Ngay.test.tsx` (15 ca) gồm lập biên bản mất gửi khoản `MAT` không kèm tiền | — | Đạt |
| U33T-14 | API NV `GET /quay/bien-ban-vi-pham?trangThai=DA_NOP` (cùng endpoint web gọi khi lọc "Đã nộp") | Biên bản đã nộp có giờ nộp, chi tiết khoản đúng | `BB-…1120`: `TRA_TRE`, `soNgayTre=1`, 30.000; `BB-…1119`: `HU_HONG`, 6.000.000; cả hai có `thoiDiemNop`. Chưa mở bộ lọc "Đã nộp" trên web | `U33T-10_bb.json` | Đạt |
| U33T-15 | Web QT SCR-QT (hủy, điều chỉnh biên bản) | QT hủy biên bản → máy chủ xét mở khóa | Không đăng nhập được QT: chưa có mật khẩu tài khoản QT thử nghiệm | — | Bị chặn |

---

## 4. Khớp với Android

SV dùng cùng endpoint Android RC30 (`sv/toi`, `sv/vi-pham`, `sv/thong-bao`, `sv/tra-cuu/thiet-bi/{maLoai}`). Trạng thái quyền mượn, biên bản chưa nộp, vi phạm và nội dung thông báo web/API trùng nhau ở mọi mốc.

Trong phiên này **chưa mở app Android** để chụp màn Tạm khóa, biên bản và thông báo của SV (Chưa chạy).

---

## 5. Lỗi và quan sát

| ID | Ca | Nội dung | Mức | Owner | Kết quả |
|---|---|---|---|---|---|
| D-D33T-01 | U33T-07 | Màn Biên bản và thu phạt: sau "Ghi nhận đã nộp", hồ sơ tải lại thành `Bình thường` nhưng banner kết quả của lần "Xác nhận đã nhận đủ" trước đó ("Quyền mượn vẫn bị khóa… Còn 1 biên bản chưa nộp") vẫn hiện. Nguyên nhân: `HoSoSV` trong `features/quay/bien-ban/BienBanThuPhatScreen.tsx` giữ `ketQua` trong state cục bộ, chỉ xóa khi bấm lại nút xác nhận; luồng ghi nhận đã nộp không xóa. Đề xuất: xóa `ketQua` khi hồ sơ tải lại hoặc khi ghi nhận nộp thành công | Vừa | Thịnh | Không đạt, sửa ở D36-T |
| D-D33T-02 | U33T-11 | Cùng màn: khi SV đã `BINH_THUONG`, máy chủ trả `daMoKhoa=false` (không có gì để mở) và `dsLyDoConKhoa=[]`; web dựa riêng vào `daMoKhoa` nên hiện cảnh báo "Quyền mượn vẫn bị khóa" kèm "Trạng thái: Bình thường". Đề xuất: khi `trangThaiQuyenMuon=BINH_THUONG` hiện thông điệp thành công/thông tin "Quyền mượn đang bình thường", chỉ hiện "vẫn bị khóa" khi trạng thái khác `BINH_THUONG` | Vừa | Thịnh | Không đạt, sửa ở D36-T |
| O-D33T-01 | U33T-08 | Phiếu quá hạn ~4 giờ vẫn `DANG_MUON` vì backend cục bộ tắt bộ lập lịch (`DanhDauQuaHanJob` chu kỳ 1 phút). Không phải lỗi; trạng thái `QUA_HAN` và khóa do quá hạn chưa kiểm được trên web trong phiên này | Ghi chú | — | Giới hạn môi trường |
| O-D33T-02 | U33T-06, U33T-10 | Mở khóa sau nộp phạt không sinh thông báo cho SV. Cần BA xác nhận đây là hành vi mong muốn | Hỏi | Khôi (BE) | Chưa kết luận |

---

## 6. Tác động dữ liệu (CSDL test dùng chung)

- Phiếu mượn mới: `PM-261213-001494` (`DA_TRA`, `TEST-MC-001` `NGUYEN_VEN`, trả trễ), `PM-261213-001495` (`DA_TRA`, `TEST-LAP-002` `HU_HONG`).
- Biên bản mới: `BB-261213-001119` (6.000.000 VNĐ, `DA_NOP`), `BB-261213-001120` (30.000 VNĐ, `DA_NOP`).
- 2 vi phạm mới cho SV `24520001` (`HU_HONG`, `TRA_TRE`; `vp` 5→7); 2 thông báo `VI_PHAM_PHI_PHAT` (`tb` 20→22). SV cuối phiên `BINH_THUONG`, `0/2`.
- **`TEST-LAP-002` đang ở bảo trì** sau ca hư hỏng → Laptop phòng A khả dụng `0`. Để nguyên làm đầu vào cho D34-T (sửa chữa, đưa về sẵn sàng); ai cần Laptop trước thì báo Thịnh. `TEST-MC-001` về Sẵn sàng (khả dụng `1`).
- Không đổi cấu hình hay seed; không sửa trực tiếp CSDL.

---

## 7. Giới hạn kiểm chứng

1. **QT hủy/điều chỉnh biên bản (U33T-15) Bị chặn**: chưa có mật khẩu tài khoản QT thử nghiệm. Chạy lại khi có.
2. Bộ lập lịch tắt ở backend cục bộ (O-D33T-01): chưa kiểm phiếu chuyển `QUA_HAN`, thông báo quá hạn và khóa do quá hạn trên web. Ca trả trễ vẫn kiểm đủ phần tính ngày trễ, biên bản, khóa và mở khóa.
3. Nhánh "quá 30 ngày báo mất" chỉ kiểm bằng hồi quy Vitest (U33T-13), không dựng phiếu thật quá 30 ngày (không thể trong một ngày mà không sửa dữ liệu).
4. Bối cảnh mượn dựng bằng API NV (cùng endpoint web gọi); các thao tác cần kiểm (nhận trả, lập biên bản, thu phạt, xác nhận) chạy trên web.
5. Web chạy bằng `next dev` cục bộ, chưa chạy trên bản `next build` hay Vercel. Vai trò SV qua API, không qua app Android. Không truy vấn trực tiếp CSDL.
6. Kiểm vệ sinh bằng chứng: `%TEMP%\d33t` (28 tệp) không chứa token (`eyJ`) hay mật khẩu.

---

## 8. Đề xuất cập nhật cột Theo dõi

- **Trạng thái D33-T:** Hoàn thành UAT có lỗi (12 Đạt, 2 Không đạt, 1 Bị chặn), chờ review. D-D33T-01, D-D33T-02 chuyển D36-T.
- **PR/build/test evidence:** nhánh `test/web-uat-d33t`; chứng từ `PM-261213-001494…1495`, `BB-261213-001119…1120`; `%TEMP%\d33t` (28 tệp JSON); Vitest 60/60.
