# D31-T — UAT đặt trước, duyệt, giao và trả đúng hạn — phía web

Cập nhật: 13/12/2026 · Người lập: Thịnh (FE web)

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D31-T; UF-E2E-01 (`User-Flows.md` mục 9); `UI-Screens.md` SCR-CM-02, SCR-NV-02…10; `D30-T-dong-ban-web-rc30.md`; đối ứng Android `D31-L-uat-dat-truoc-duyet-giao-tra-dung-han-android.md`. Bằng chứng thô (JSON API) ở `%TEMP%\d31t`, ngoài repo.

Quy ước kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn · Chưa kết luận**. Mọi dòng **Đạt** là quan sát thật trên web và API, không dùng fixture hay mock.

**Kết luận: Đạt 12/12 ca.** Gate "NV thao tác qua giao diện web" mà D31-L để OPEN được đóng ở luồng UF-E2E-01.

---

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh / commit | `test/web-uat-d31t` trên `origin/develop` `e8185df`. Mã web và backend trùng `39e7b55` (bản đã chạy server), `git diff --stat 39e7b55 e8185df -- backend/src frontend/web` rỗng. Bản này đã chứa RC30 web (#178, #179, #180) |
| Web | `next dev` cục bộ `http://localhost:3000`, khung nhìn 1440 × 900 |
| Backend | Cục bộ `http://localhost:5283` (`dotnet run --launch-profile http`), `/health/ready` HTTP `200` |
| CSDL | Supabase môi trường test (`mpmm…`), dùng chung với D31/D32 của nhóm |
| Ngày chạy | 13/12/2026, 14:20–14:29 (giờ quầy 07:00–17:00, `thoiGianGiuChoPhut=30` theo mốc G5 của D32-L) |
| Vai trò NV | Web RC30, tài khoản `nvthu01` (cấp Phòng Thiết bị A) |
| Vai trò SV đối ứng | API SV (`24520001`), cùng các endpoint Android RC30 dùng; đọc lại kết quả bằng API SV |
| Thiết bị | `TEST-LAP-002` (Laptop thử 002), `TEST-MC-001` (Máy chiếu thử 001) |

Thời điểm bắt đầu: D32-L của Long đang chạy trên cùng CSDL (12:56–14:11) và giữ hết Laptop, Máy chiếu ở phòng A. D31-T chờ D32-L dọn xong (đã kiểm: phòng A khả dụng `1/1`, danh sách chờ `tongSo=0`) rồi mới chạy. Không sửa dữ liệu của D32-L.

---

## 2. Chứng từ và dòng thời gian

| Mốc | Thời điểm API (UTC) | Giờ VN | Ghi chú |
|---|---|---|---|
| SV gửi `YC-261213-000574` (Laptop × 1, Máy chiếu × 1, 2 giờ) | `07:22:43.753948Z` | 14:22 | HTTP `201`, `CHO_DUYET` |
| NV duyệt trên web | `07:23:41.664136Z` | 14:23 | `DA_DUYET` |
| Hạn giữ chỗ | `07:53:41.664136Z` | 14:53 | +30 phút |
| NV lập `PM-261213-001490` trên web | `07:25:59.910215Z` | 14:25 | Giao trước hạn giữ chỗ 27 phút |
| Hẹn trả | `09:25:59.910215Z` | 16:25 | +2 giờ, trước giờ đóng cửa |
| NV ghi trả Nguyên vẹn trên web | `07:27:36.746095Z` | 14:27 | Trả trước hạn ~1 giờ 58 phút |

---

## 3. Bảng ca U31T-01…U31T-12

| Ca | Màn hình / cách | Expected | Actual | Đối chiếu API | Kết quả |
|---|---|---|---|---|---|
| U31T-01 | API SV, NV | Nền sạch: SV `BINH_THUONG`, `0/2`, hợp lệ; Laptop và Máy chiếu phòng A khả dụng `1` | Đúng như expected. Mốc đếm SV: `yc=14`, `pm=5`, `tb=16`, `vp=5`, `bb=2` | `U31T-01_*.json` | Đạt |
| U31T-02 | API SV | Gửi phiếu hai loại một phòng → `CHO_DUYET`, chưa giữ chỗ | `YC-261213-000574`, `CHO_DUYET`, `hanGiuCho=null` | `U31T-02_sv_gui_yc.json` | Đạt |
| U31T-03 | Web SCR-CM-02 → SCR-NV-02 | Đăng nhập NV; danh sách chờ duyệt chỉ có phòng được cấp; hiện đúng SV, phòng, loại × số lượng, 2 giờ, giờ gửi | Đăng nhập vào `/nv`. Bộ lọc phòng chỉ có "Phòng Thiết bị A · Cơ sở 1" (phòng `D28K-A` không hiện). Dòng `YC-261213-000574`, `Sinh viên Kiểm thử · 24520001 · KTPM2024`, `Laptop: 1 / Máy chiếu: 1`, `2 giờ`, `13/12/2026 14:22`, nút `Xử lý` | Khớp U31T-02 | Đạt |
| U31T-04 | Web SCR-NV-03 | Bảng yêu cầu/khả dụng đúng; banner "Được duyệt"; hộp xác nhận nêu hệ quả; sau duyệt hiện hạn giữ chỗ | Bảng `Laptop 1/1`, `Máy chiếu 1/1`, banner `Được duyệt`. Hộp "Duyệt phiếu yêu cầu" nêu giữ chỗ 30 phút và thông báo SV. Sau xác nhận: "Đã duyệt phiếu YC-261213-000574", "Hạn giữ chỗ 13/12/2026 14:53", "Sinh viên đã được thông báo." | SV đọc `DA_DUYET`, `hanGiuCho=07:53:41Z` (14:53); thông báo `DUYET_HOAC_TU_CHOI` mới, `tb` 16→17; khả dụng Laptop, Máy chiếu về `0` | Đạt |
| U31T-05 | Web SCR-NV-04 (Thẻ SV) | Nhập mã thẻ → hồ sơ đúng, "Hợp lệ" | Hồ sơ `24520001`, KTPM2024, Công nghệ Phần mềm, Sinh viên đại học, hạn thẻ 31/12/2028, Đang học, Bình thường, `0 / 2 thiết bị`, "Hợp lệ" | — | Đạt |
| U31T-06 | Web SCR-NV-05 (Nguồn giao, G1) | Nguồn "Phiếu yêu cầu" liệt kê phiếu Đã duyệt của phòng, đánh dấu SV đang giao; kiểm tra nguồn hợp lệ, có vị trí lấy hàng | Dòng `YC-261213-000574 (sinh viên đang giao)`, hạn giữ chỗ 14:53. "Kiểm tra nguồn" → "Hợp lệ", cần giao `Laptop × 1, Máy chiếu × 1`, vị trí lấy hàng mỗi loại sẵn sàng `1` | — | Đạt |
| U31T-07 | Web SCR-NV-06 (Thiết bị) | Quét từng mã theo loại đang nhận; đếm "Đã thêm"; bắt buộc mô tả tình trạng ban đầu | `TEST-LAP-002` gắn vào Laptop (1/1). Đổi loại đang nhận sang Máy chiếu, `TEST-MC-001` vào Máy chiếu (1/1). Khi thiếu mô tả hiện "Còn thiếu mô tả: TEST-LAP-002"; nhập đủ thì hết | — | Đạt |
| U31T-08 | Web SCR-NV-07 (Phiếu mượn) | Hộp xác nhận tóm tắt SV, nguồn, thiết bị, hệ quả; sau lập hiện phiếu `Đang mượn`, hẹn trả do máy chủ tính | Hộp "Lập phiếu mượn" nêu đủ SV, nguồn, 2 thiết bị kèm tình trạng, hệ quả. Kết quả "Đã lập phiếu mượn PM-261213-001490", mượn 14:25, hẹn trả 16:25, `Đang mượn`, bảng 2 thiết bị đúng mô tả | SV đọc `YC` `DA_NHAN`; `PM` `DANG_MUON`, `maYeuCau=YC-261213-000574`, `tinhTrangBanDau` đúng từng chữ; `sv/toi` `2/2`; khả dụng vẫn `0` | Đạt |
| U31T-09 | Web SCR-NV-08 (Nhận trả) | Quét mã thiết bị → thông tin bàn giao đúng phiếu | `TEST-LAP-002` → `PM-261213-001490`, SV, mượn 14:25, hẹn trả 16:25, tình trạng ban đầu | — | Đạt |
| U31T-10 | Web SCR-NV-09 (Kiểm tra khi trả) | Thêm cả hai thiết bị vào một lần ghi, chọn Nguyên vẹn; hộp xác nhận nêu hệ quả không đổi được; phiếu chuyển `Đã trả` | Thêm `TEST-MC-001` bằng quét mã; cả hai `Nguyên vẹn` (`aria-checked=true`). Hộp "Ghi kết quả kiểm tra" nêu "Kết quả không thể đổi sau khi ghi…". Sau ghi: "Đã ghi kết quả kiểm tra", phiếu `Đã trả`, hai dòng `Nguyên vẹn` trả lúc 14:27 | NV, SV đọc `PM` `DA_TRA`, hai `NGUYEN_VEN`, `ngayGioTraThucTe=07:27:36Z`, `dsBienBan=[]` | Đạt |
| U31T-11 | Web SCR-NV-10 (từ "Xem khoản phạt đề xuất") | Trả đúng hạn, Nguyên vẹn → không có khoản vi phạm | "Phiếu này không có khoản vi phạm; không cần lập biên bản." | `sv/bien-ban-vi-pham` `2` (+0), `sv/vi-pham` `5` (+0) (`U31T-12_sv_bien-ban-vi-pham.json`, `U31T-12_sv_vi-pham.json`) | Đạt |
| U31T-12 | API SV + trình duyệt | SV về `0/2`, `BINH_THUONG`; khả dụng về `1`; không lộ token | `0/2`, `BINH_THUONG`, không biên bản chưa nộp; Laptop, Máy chiếu về `1`. Mốc đếm: `yc=15` (+1), `pm=6` (+1), `tb=17` (+1), `vp=5` (+0), `bb=2` (+0). Trình duyệt: `localStorage` 0 khóa, cookie rỗng, `sessionStorage` chỉ có `refreshToken`, URL không chứa token. 26 tệp bằng chứng: 0 tệp chứa `eyJ` hay mật khẩu | `U31T-12_*.json` | Đạt |

---

## 4. Khớp với Android (D31-L)

Android đọc cùng các endpoint SV đã dùng để đối chiếu ở trên (`sv/phieu-yeu-cau-muon/{ma}`, `sv/phieu-muon/{ma}`, `sv/toi`, `sv/tra-cuu/thiet-bi`, `sv/thong-bao`). Các giá trị web hiển thị (mã chứng từ, trạng thái, giờ mượn, hẹn trả, tình trạng ban đầu, kết quả kiểm tra, giờ trả) trùng giá trị API SV trả về.

Trong phiên này **chưa mở app Android** để chụp màn SV-07, SV-09, SV-10 cho chính `YC-261213-000574` và `PM-261213-001490` (Chưa chạy). D31-L đã chứng minh Android hiển thị đúng các trường này với `YC-261212-000571` và `PM-261212-001436`.

---

## 5. Lỗi và quan sát

| ID | Ca | Nội dung | Mức | Owner | Kết quả |
|---|---|---|---|---|---|
| — | — | Không phát hiện lỗi chức năng web trong 12 ca | — | — | — |
| O-D31T-01 | U31T-08 | Sau khi bấm xác nhận "Lập phiếu mượn", vùng nội dung trống khoảng 3–7 giây trước khi chuyển sang `/nv/giao-thiet-bi/phieu`. Chạy trên `next dev` (có biên dịch tuyến lần đầu), console không có lỗi. Cần lặp lại trên bản `next build` trước khi kết luận | Nhẹ | Thịnh | Chưa kết luận. Điều kiện chấp nhận: không chặn gate D31-T vì không sai dữ liệu và console sạch; lặp lại trên bản `next build` trong D36-T, nếu vẫn trống > 1 giây thì chuyển thành lỗi và sửa |

---

## 6. Tác động dữ liệu (CSDL test dùng chung)

- Phiếu yêu cầu mới `YC-261213-000574` (`DA_NHAN`).
- Phiếu mượn mới `PM-261213-001490` (`DA_TRA`, 2 thiết bị `NGUYEN_VEN`).
- 1 thông báo duyệt cho SV `24520001`. Không phát sinh vi phạm, biên bản hay đăng ký chờ.
- `TEST-LAP-002`, `TEST-MC-001` về Sẵn sàng; khả dụng phòng A về `1/1`. Không đổi cấu hình hay seed; không sửa trực tiếp CSDL.

---

## 7. Giới hạn kiểm chứng

1. Web chạy bằng `next dev` cục bộ, chưa chạy trên bản `next build` hay bản Vercel (Vercel còn chặn CORS, xem D30-T mục 4).
2. Vai trò SV thao tác bằng API SV, không qua app Android (mục 4).
3. Không truy vấn trực tiếp CSDL; mọi đối chiếu qua API.
4. Không kiểm ca lỗi (hết hạn giữ chỗ, từ chối, giao sai nguồn): thuộc D32-T đến D34-T.
5. **Không có ảnh chụp màn hình**, lệch quy ước D30-T mục 7 ("mỗi ca ghi số chứng từ, ảnh chụp và kết quả thật"). Phiên đã chạy không lưu ảnh và không thể chụp lại vì chứng từ đã đóng. Phần web được ghi bằng văn bản hiển thị đọc từ trang (cột Actual); bằng chứng máy chủ là 26 tệp JSON. Reviewer cần kiểm chứng có thể tra lại chứng từ `YC-261213-000574`, `PM-261213-001490` qua API trên CSDL test. Từ D32-T trở đi vẫn chưa có ảnh; nhóm cần chốt nơi lưu ảnh chung (repo không có thư mục bằng chứng) để áp dụng cho các phiên sau.
6. Bằng chứng JSON nằm ở `%TEMP%\d31t` trên máy người chạy, ngoài repo. Tiền tố tệp trùng mã ca có lệnh gọi API đối chiếu: `U31T-01_*` (nền), `U31T-02_*` (gửi phiếu), `U31T-04_*` (sau duyệt), `U31T-08_*` (sau giao), `U31T-12_*` (sau trả, dùng cho U31T-10…12). Các ca chỉ quan sát trên web (U31T-03, 05…07, 09) không có tệp riêng.

---

## 8. Đề xuất cập nhật cột Theo dõi

- **Trạng thái D31-T:** Hoàn thành UAT (12/12 Đạt), chờ review.
- **PR/build/test evidence:** nhánh `test/web-uat-d31t`; chứng từ `YC-261213-000574`, `PM-261213-001490`; `%TEMP%\d31t` (26 tệp JSON).
