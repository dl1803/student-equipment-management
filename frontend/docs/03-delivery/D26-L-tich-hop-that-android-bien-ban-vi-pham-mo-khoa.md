# D26-L — Tích hợp thật Android biên bản, vi phạm và mở khóa

Cập nhật: 09/12/2026 · Người lập: Long (FE Android) · Thực thi: Sol

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D26-L; UF-E2E-03; UI-Screens 5.10–5.14; NFR09; OpenAPI nhóm Sinh viên và Quầy.

Quy ước năm mức kết quả: **Đạt**, **Không đạt**, **Chưa chạy**, **Bị chặn**, **Chưa kết luận**. Mọi dòng **Đạt** là quan sát thật trên API và/hoặc emulator; không dùng fixture thay thế.

---

## 1. Môi trường

| Thành phần | Giá trị |
|---|---|
| Mã nguồn | nhánh `test/uf-e2e-03-android-bien-ban-vi-pham-mo-khoa` (commit gốc `48d3a18`, commit sửa lỗi Android `09baa07`) |
| API | `backend/src/QuanLyMuonTra.Api` chạy cục bộ `http://localhost:5283` (`ASPNETCORE_ENVIRONMENT=Development`, `Scheduler__Bat=true` để job J2 chạy mỗi 1 phút) |
| CSDL | Supabase môi trường thử (đã được người dùng cho phép ghi dữ liệu thật và chạy SQL trong phiên 09/12/2026). Chuỗi kết nối đặt bằng `dotnet user-secrets`, không lưu trong báo cáo |
| Android | emulator `Pixel_4`, API 29 (`emulator-5554`); bản debug, `API_BASE_URL = http://10.0.2.2:5283/` |
| Công cụ | `.NET 9.0.320`, OpenJDK `17.0.20.1`, Gradle wrapper `8.13`, `adb 1.0.41` (`37.0.0-14910828`) |
| Hợp đồng | `frontend/android/app/openapi/openapi.yaml` SHA256 `C9EAE1AE9920E592F742CB7F5BDF07DE88CCC374FA04D4DCEEE70C2678895049`; `backend/docs/04-api/openapi.yaml` SHA256 `CB5EA486A939519E89F515F38F52607A1CBED6C2B2BE948DCA4618845192094C` |
| Mốc test Android trước | `tests=671 failures=0 errors=0 skipped=0`; sau sửa lỗi: `tests=672 failures=0 errors=0 skipped=0` |
| Tài khoản thử | NV `nvthu01`; QT `admin-e2e-d04k`; SV1 `24520001`; SV2 `24520000` |
| Thư mục bằng chứng ngoài repo | `%TEMP%\d26l` (ảnh `.png`, dump `.xml`/`.txt`, JSON thô) |

---

## 2. Kiểm hợp đồng thô

| Thao tác | HTTP | Thiếu trường bắt buộc | Trường ngoài hợp đồng | Định dạng thời gian | Đánh giá |
|---|---|---|---|---|---|
| `GET /sv/bien-ban-vi-pham?trang=1&kichThuoc=100` | 200 | Không | Không | `ngayLap` RFC 3339 UTC (`2026-12-09T13:01:56.594591+00:00`), `thoiDiemNop` `null` khi `CHUA_NOP` và RFC 3339 UTC khi `DA_NOP` | Đạt |
| `GET /sv/vi-pham?trang=1&kichThuoc=100` | 200 | Không | Không | `thoiDiemGhiNhan` RFC 3339 UTC (`2026-12-09T13:01:56.594591+00:00`, `2026-11-30T02:30:01+00:00`) | Đạt |
| `GET /sv/toi` | 200 | Không | Không | `hanThe=2028-12-31`, `ngayLap` trong `dsBienBanChuaNop` RFC 3339 UTC | Đạt |
| `GET /sv/phieu-muon/{ma}` (`PM-261209-001269`) | 200 | Không | Không | `ngayGioMuon`, `ngayGioHenTra`, `thoiDiemTraThucTe`, `dsBienBan[].ngayLap` RFC 3339 UTC | Đạt |
| `GET /sv/phieu-muon?trang=1&kichThuoc=100` | 200 | Không | Không | `ngayGioMuon`, `ngayGioHenTra` RFC 3339 UTC | Đạt |

---

## 3. Ca trên ứng dụng

*(Lưu ý: các thao tác thu phạt `da-nop` và xác nhận nhận đủ `xac-nhan-nhan-du-thiet-bi` của phía nhân viên được thực hiện **qua API NV**.)*

| Ca | Màn hình | Thao tác | Kỳ vọng | Quan sát (API và màn hình) | Đánh giá |
|---|---|---|---|---|---|
| X1 | SCR-SV-14, SCR-SV-11, SCR-SV-12, SCR-SV-10 | Sau S1.5 (SV1 `24520001` có BB1 và BB2 chưa nộp), mở lần lượt 4 màn hình trên app | SV-14 `Tạm khóa`, 2 biên bản chưa nộp; SV-11 2 thẻ `Chưa nộp` khớp khoản/ngày/tiền; SV-12 hiện `Hư hỏng`, `Trả trễ` liên kết đúng BB; SV-10 phiếu A hiện khối BB1 | API: `quyen=TAM_KHOA`, `hopLe=false`, `BB1=BB-261209-001016` (`2400000`), `BB2=BB-261209-001015` (`150000`). App: SV-14 (`X1_SV14*`) hiện `Tạm khóa`, `0/2`, `BB-261209-001015 · 150.000 VNĐ`, `BB-261209-001016 · 2.400.000 VNĐ`; SV-11 (`X1_SV11*`) hiện 2 thẻ `Chưa nộp`, mở khoản thấy `TEST-LAP-001 · Hư hỏng · 2.250.000 VNĐ`, `TEST-LAP-001 · Trả trễ · 3 ngày · 150.000 VNĐ` và `TEST-LAP-002 · Trả trễ · 3 ngày · 150.000 VNĐ`; SV-10 (`X1_SV10*`) hiện khối `Biên bản vi phạm` của BB1; SV-12 (`X1_SV12`) hiện `Hư hỏng`, `Trả trễ` gắn đúng mã BB. *(Ghi nhận lỗi loại (a) ở thẻ `Lý do không được mượn` trên SV-14 bị trống nội dung — đã sửa ở `09baa07` và kiểm chứng lại bên dưới.)* | Đạt *(sau sửa lỗi `09baa07`)* |
| X2 | SCR-SV-14, SCR-SV-11 | Sau S1.7 (nộp BB1 **qua API**), làm mới SV-14 và mở SV-11 | Vẫn `Tạm khóa`; SV-14 chỉ còn BB2; SV-11 có BB1 `Đã nộp` kèm `Nộp: …` giờ VN | API: `quyen=TAM_KHOA`, `bbChuaNop=1`, BB1 `DA_NOP` (`thoiDiemNop=13:05:22Z`). App: SV-14 (`X2_SV14`) chỉ còn `BB-261209-001015`; SV-11 (`X2_SV11`) hiện BB1 `Đã nộp`, `Nộp: 09/12/2026 20:05`, BB2 `Chưa nộp` | Đạt |
| X3 | SCR-SV-14, SCR-SV-11 | Sau S1.9 (nộp BB2 và gọi `xac-nhan-nhan-du-thiet-bi` **qua API**), làm mới SV-14 và SV-11 | `Bình thường`; ẩn khối biên bản chưa nộp và lý do; SV-11 cả 2 biên bản `Đã nộp` | API: `quyen=BINH_THUONG`, `hopLe=true`, `bbChuaNop=0`. App: SV-14 (`X3_SV14`) hiện `Bình thường`, `0/2`, ẩn `card_bien_ban` và `card_ly_do`; SV-11 (`X3_SV11`) hiện BB1 `Nộp: 09/12/2026 20:05` và BB2 `Nộp: 09/12/2026 20:06` | Đạt |
| X4 | SCR-SV-14 | Sau S2.5 (SV2 `24520000` còn L2 quá hạn chưa trả, có C chưa đến hạn, BB3 chưa nộp), mở SV-14 | `Tạm khóa`, đang mượn `2/2`, BB3 chưa nộp | API (`X4_sv14_api`): `TAM_KHOA`, `2/2`, `BB-261209-001017` (`150000`). App (`X4_SV14`): hiện `BB-261209-001017 · 150.000 VNĐ · 09/12/2026 20:09` | Đạt |
| X5 | SCR-SV-14 | Sau S2.7 (nộp BB3 **qua API** khi L2 vẫn chưa trả), làm mới SV-14 | Vẫn `Tạm khóa`, ẩn `Biên bản chưa nộp`, hiện `Lý do không được mượn` theo thông điệp chung `/sv/toi` | API (`X5_sv14_api`): `TAM_KHOA`, `bbChuaNop=0`, `dsLyDoKhongHopLe=[SV_BI_KHOA_QUYEN_MUON: "Quyền mượn của sinh viên đang bị khóa."]`. App (`X5_SV14`): `Tạm khóa`, `2/2`, ẩn `card_bien_ban`, hiện `card_ly_do` | Đạt *(nội dung `card_ly_do` xác nhận hiển thị đúng sau sửa `09baa07`)* |
| X6 | SCR-SV-14 | Sau S2.10 (trả L2 và gọi `xac-nhan-nhan-du-thiet-bi` **qua API**, phiếu C vẫn `DANG_MUON`), làm mới SV-14 | `Bình thường`, đang mượn `1/2` (C không giữ khóa) | API (`X6_sv14_api`): `BINH_THUONG`, `hopLe=true`, `1/2`. App (`X6_SV14`): hiện `Bình thường`, `1/2`, ẩn `card_bien_ban` và `card_ly_do` | Đạt |
| X7 | SCR-SV-14 | S3.1–S3.4 (đặt `CAM_MUON_DAI_HAN` qua SQL, gọi `xac-nhan-nhan-du-thiet-bi` **qua API**), làm mới SV-14 | `Cấm mượn dài hạn`, hướng dẫn "Chỉ quản trị viên gỡ cấm mượn dài hạn", không tự mở | API: `daMoKhoa=false`, `CAM_MUON_DAI_HAN`. App (`X7_SV14`, `X7_SV14_after_confirm`): `Cấm mượn dài hạn`, `Chỉ quản trị viên gỡ cấm mượn dài hạn`. Kiểm chứng lại sau sửa `09baa07` (`after_fix_lydo.png`/`.xml` trên `24520000` tạm đặt `CAM_MUON_DAI_HAN`): hiện đầy đủ `• Quyền mượn của sinh viên đang bị khóa.` | Đạt |
| X8 | SCR-SV-12 | S4 (kiểm vi phạm `KHONG_DEN_NHAN` có sẵn trên SV1) | Nhãn `Không đến nhận`, `Không có biên bản`, `Tham chiếu: <maYeuCau>` | API (`X1_sv12_api`): 2 bản ghi `KHONG_DEN_NHAN`, `maBienBan=null`, `YC-261127-000257`, `YC-261127-000259`. App (`X1_SV12`): hiện `Không đến nhận`, `30/11/2026 09:30`, `Học kỳ: HK1-2026`, `Không có biên bản`, `Tham chiếu: YC-261127-000257` và `YC-261127-000259` | Đạt |

---

## 4. Phía nhân viên (API thật)

| Kịch bản | Thao tác | HTTP | Mã sinh ra / Kết quả |
|---|---|---|---|
| S1.1 | `POST /quay/phieu-muon` giao `TEST-LAP-001` (A) và `TEST-LAP-002` (D) cho SV1 | 201 | `PM-261209-001269` (`DANG_MUON`), `PM-261209-001270` (`DANG_MUON`) |
| S1.2 | SQL dịch lùi 3 ngày cho A và D (2 câu riêng) | — | `UPDATE 1` mỗi câu |
| S1.3 | `POST /quay/phieu-muon/{ma}/ket-qua-kiem-tra`: A `HU_HONG` (`d51ca9ed-9aef-4d34-b5ff-e98d2f50f259`), D `NGUYEN_VEN` | 200 | A `DA_TRA`, D `DA_TRA` |
| S1.4–S1.5 | `GET .../de-xuat-bien-ban` + `POST /quay/bien-ban-vi-pham` cho A (BB1) và D (BB2) | 201 | `BB-261209-001016` (`2.400.000`), `BB-261209-001015` (`150.000`); SV1 → `TAM_KHOA` |
| S1.7, S1.9 | `POST /quay/bien-ban-vi-pham/{ma}/da-nop` (BB1 rồi BB2) + `xac-nhan-nhan-du-thiet-bi` | 200 | BB1 `DA_NOP` (SV1 giữ `TAM_KHOA`); BB2 `DA_NOP` (tự mở `BINH_THUONG`); `xac-nhan` trả `daMoKhoa=false`, `dsLyDoConKhoa=[]` |
| S2.1–S2.2 | `POST /quay/phieu-muon` giao `TEST-LAP-002` (L1) và `TEST-MC-001` (L2) cho SV2; SQL dịch lùi 3 ngày; chờ J2 | 201 / — | `PM-261209-001271` (L1), `PM-261209-001272` (L2); `UPDATE 1` mỗi câu; J2 chuyển L2 → `QUA_HAN` |
| S2.3–S2.5 | Trả L1 `NGUYEN_VEN`; giao lại `TEST-LAP-002` (C, không dịch ngày); lập BB3 cho L1 | 200 / 201 | L1 `DA_TRA`; C=`PM-261209-001273` (`DANG_MUON`, SV2 giữ `BINH_THUONG`); `BB-261209-001017` (`150.000`, SV2 → `TAM_KHOA`) |
| S2.7, S2.9 | Nộp BB3 (`da-nop`); gọi `xac-nhan-nhan-du-thiet-bi` khi L2 chưa trả | 200 | BB3 `DA_NOP` (SV2 vẫn `TAM_KHOA`); `xac-nhan` trả `daMoKhoa=false`, `dsLyDoConKhoa=["Còn 1 thiết bị chưa trả của phiếu quá hạn."]` |
| S2.10 | Trả L2 `NGUYEN_VEN`; đọc `/sv/toi`; gọi `xac-nhan-nhan-du-thiet-bi` | 200 | Trả L2 → L2 `DA_TRA` (SV2 vẫn `TAM_KHOA`); `xac-nhan` trả `daMoKhoa=true`, SV2 → `BINH_THUONG` dù C còn `DANG_MUON` |
| S3.1–S3.5 | SQL đặt `CAM_MUON_DAI_HAN` cho SV1; gọi `xac-nhan-nhan-du-thiet-bi`; SQL khôi phục `BINH_THUONG` | — / 200 | `UPDATE 1`; `xac-nhan` trả `daMoKhoa=false`, `CAM_MUON_DAI_HAN`; khôi phục `UPDATE 1`, `/sv/toi` → `BINH_THUONG` |

---

## 5. Sai lệch phát hiện

1. **Loại (a) — Đã sửa (`09baa07`):** Trên `SCR-SV-14`, `fragment_ho_so_muon.xml` dùng `@+id/ll_ly_do` trùng với `@+id/ll_ly_do` bên trong `view_banner.xml` (`banner_bi_chan`). Khi ViewBinding tìm view theo chiều sâu, `b.llLyDo` bị gắn vào `LinearLayout` ẩn của `BannerView`, khiến thẻ `Lý do không được mượn` hiện tiêu đề nhưng trống nội dung ở mọi mốc khóa (`X1`, `X2`, `X4`, `X5`, `X7`).
   - **Khắc phục:** Đổi id trong `fragment_ho_so_muon.xml` thành `ll_ly_do_khong_duoc_muon`, cập nhật `HoSoMuonFragment.java`, thêm test hồi quy `UI514_Layout_KhongTrungIdVoiBannerView` trong `ManHinhHoSoMuonD07Test.java`, build và kiểm chứng lại trên `Pixel_4` (`after_fix_lydo.png`/`.xml`).
2. **Loại (c) — Hành vi backend đã biết (không sửa Android):** `/sv/toi` trả thông điệp khóa chung `"Quyền mượn của sinh viên đang bị khóa."` (`SV_BI_KHOA_QUYEN_MUON`) cho cả `TAM_KHOA` và `CAM_MUON_DAI_HAN`; lý do chi tiết (`"Còn 1 thiết bị chưa trả của phiếu quá hạn."`) chỉ có ở `dsLyDoConKhoa` của API NV.
3. **Loại (b/c) — Thiết kế hợp đồng đã biết (không sửa):** `ChiTietBienBan` chỉ có `maThietBi` (không có tên thiết bị); `SCR-SV-11` hiển thị `TEST-LAP-001 · …`, còn `SCR-SV-10` tra tên theo danh sách thiết bị của phiếu nên hiển thị `Laptop thử 001 · …`.
4. **Loại (d) — Dữ liệu thử / cấu hình phiên:**
   - Tham số `gio_dong_cua` gốc là `17:00:00` nên `POST /quay/phieu-muon` lúc ~19:47 trả `422 GIAO_SAU_GIO_DONG_CUA`; đã tạm đổi `gioDongCua` thành `23:59` qua API quản trị và khôi phục về `17:00:00` sau khi test xong.
   - Khung phạt `019c0000-0000-7000-8000-000000000401` không có trên CSDL thử (`400 DU_LIEU_KHONG_HOP_LE`); đã dùng khung phạt đang hoạt động `"Nhẹ"` (`d51ca9ed-9aef-4d34-b5ff-e98d2f50f259`).

---

## 6. Dữ liệu thử còn lại

- **SV1 (`24520001`):** `trangThaiQuyenMuon = BINH_THUONG`, `hopLe = true`, `soThietBiDangMuon = 0/2`, `dsBienBanChuaNop = []` (đã khôi phục `CAM_MUON_DAI_HAN` → `BINH_THUONG` bằng SQL `UPDATE 1`).
  - Phiếu đã dịch ngày bằng SQL (`-3 days`): `PM-261209-001269` (`DA_TRA`, `HU_HONG`), `PM-261209-001270` (`DA_TRA`, `NGUYEN_VEN`).
  - Biên bản: `BB-261209-001016` (`DA_NOP`, `2.400.000`), `BB-261209-001015` (`DA_NOP`, `150.000`).
- **SV2 (`24520000`):** `trangThaiQuyenMuon = BINH_THUONG`, `hopLe = true`, `soThietBiDangMuon = 0/2`, `dsBienBanChuaNop = []` (phiếu `C = PM-261209-001273` đã được trả `NGUYEN_VEN` sau X6; lần kiểm tra lại UI sau `09baa07` có tạm đặt `CAM_MUON_DAI_HAN` và đã khôi phục `BINH_THUONG` bằng SQL `UPDATE 1`).
  - Phiếu đã dịch ngày bằng SQL (`-3 days`): `PM-261209-001271` (`DA_TRA`, `NGUYEN_VEN`), `PM-261209-001272` (`DA_TRA`, `NGUYEN_VEN`).
  - Biên bản: `BB-261209-001017` (`DA_NOP`, `150.000`).
- **Tham số hệ thống:** đã khôi phục `gioMoCua = 07:00:00`, `gioDongCua = 17:00:00`.

---

## 7. Việc còn OPEN

| Việc | Cần ai / Ngày |
|---|---|
| E2E hai giao diện trên RC30 | D30-L (Long, Thịnh) |
| Thao tác thu phạt / xác nhận trên giao diện web (`SCR-NV-11`) — trong D26-L thực hiện qua API NV | D30-L / kiểm tra web |
| Ảnh ký / URL hết hạn, mất mạng, write đã phát | D27-L (Long) |
| Rà đủ màn hình và ma trận coverage toàn app | D28-L (Long) |
| Tiếp cận (TalkBack, 320 dp / cỡ chữ 1,3) | D29-L (Long) |
