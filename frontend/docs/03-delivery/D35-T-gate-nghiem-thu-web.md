# D35-T — Gate nghiệm thu phạm vi, lỗi và công suất còn lại — web NV/QT và shared

Cập nhật: 16/12/2026 · Người lập: Thịnh (FE web)

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D35-T; `UI-Screens.md` mục 2 (danh mục màn hình); `Design-System.md` 8.1 (31 CMP) và 12 (15 TC); `Frontend-Conventions.md` 9–11; biên bản `D28-T`, `D29-T`, `D30-T`, `D31-T`…`D34-T`.

Phạm vi của gate này: phần web do Thịnh sở hữu theo `CLAUDE.md`, gồm shared core, SCR-CM-02, SCR-CM-03, SCR-NV-01…14, SCR-QT-01…04 và SCR-QT-10…12 (23 màn hình). SCR-QT-05…09 thuộc Long và có gate riêng (D35-L). Các màn Android và DLG-SV-01 (chỉ Android) không thuộc gate này.

Quy ước kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn**.

**Kết luận gate 35 phía web: CHƯA ĐẠT.** Luồng NV đã UAT trên API thật và không có lỗi sai dữ liệu. Tối 16/12 đã có tài khoản QT thử nghiệm; bảy màn QT đã chạy phần đọc trên web với API thật (mục 2a). Ba lý do chưa ký:
1. Hai thao tác ghi của QT chưa chạy: hủy biên bản (U33T-15, cần biên bản `CHUA_NOP` tạo trong giờ quầy) và lập quyết định thanh lý (U34T-10, không hoàn tác được, cần nhóm đồng ý bỏ một thiết bị thử).
2. `next` 16.4.3 dính lỗ hổng bảo mật đã công bố và có lần làm `next build` thất bại (B-01).
3. Bản web RC30 trên Vercel chưa được kiểm đăng nhập production.

Kế hoạch lại ở mục 6.

---

## 1. Trạng thái mã tại thời điểm gate

| Hạng mục | Kết quả | Ghi chú |
|---|---|---|
| Commit | `origin/develop` `a04bfaf` | Đã chứa D31-T…D34-T |
| Hợp đồng API | Đạt | `frontend/web/openapi/openapi.yaml` và `backend/docs/04-api/openapi.yaml` cùng blob `35d7a24` trong git. Khác biệt trên đĩa Windows chỉ do `core.autocrlf` |
| `npm run lint` | Đạt | Không lỗi |
| `npm run typecheck` | Đạt | Không lỗi |
| `npx vitest run` | Đạt | 886/886 test |
| `npm run build` | **Rủi ro (B-01)** | Lần 1: `SecurityFatalError` ("Your version of Next.js is affected by a known security vulnerability"), exit 1. Lần 2: exit 0, 30/30 trang. `npm audit --omit=dev` (chạy lại 16/12): `next` 16.0.0–16.4.4 có 7 advisory mức moderate, trùng danh sách D30-T mục 2 (GHSA-mfr8-8qww-v76h, GHSA-vc7v-qv4w-wrv8, GHSA-7qx7-33qx-rqx2, GHSA-f3mh-rxg3-f5g2, GHSA-pc58-hwjq-p385, GHSA-rhh4-g77r-r9qj, GHSA-vvgp-ww4w-46vf). Bản trước của D35-T chỉ chép 3 mã, đã bổ sung đủ. Cả 7 đều có cận trên `<=16.4.4`, nên 16.4.5 trở lên vá đủ. Lý do chọn bản vá: xem B-01 mục 5 |
| Rà mã TC-01 và luật dự án | Đạt | 0 giá trị thô `[#…]`/`[…px]`, 0 lớp màu mặc định Tailwind, 0 `style` có giá trị thô; `localStorage`, `document.cookie`, `dangerouslySetInnerHTML` chỉ xuất hiện trong chú thích |
| CORS production | Đã sửa cấu hình, chưa kiểm lại | `render.yaml`: `Cors__AllowedOrigins` chỉ còn `https://quan-ly-muon-tra-web.vercel.app` (mục OPEN của D29-T). Chưa chạy lại preflight và đăng nhập trên web production |

---

## 2. Đối chiếu 23 màn hình thuộc phần của Thịnh

Kết quả tổng hợp từ smoke D28-T và UAT D31-T…D34-T (đều chạy trên API thật, CSDL test).

| Mã | Tuyến | Bằng chứng thật | Test tự động | Kết quả gate | Ghi chú |
|---|---|---|---|---|---|
| SCR-CM-03 | `/` | D28-T | Có | Đạt | |
| SCR-CM-02 | `/dang-nhap` | D28-T, D31-T…D34-T, mục 2a | Có | Đạt | NV và QT (QT vào `/qt` sau đăng nhập) |
| SCR-NV-01 | `/nv` | D28-T, D34-T | Có | Đạt | |
| SCR-NV-02 | `/nv/phieu-yeu-cau` | D31-T U31T-03 | Có | Đạt | |
| SCR-NV-03 | `/nv/phieu-yeu-cau/duyet` | D31-T U31T-04 | Có | Đạt | Nhánh Từ chối chưa chạy thật |
| SCR-NV-04 | `/nv/giao-thiet-bi/the` | D31-T, D32-T | Có | Đạt | |
| SCR-NV-05 | `/nv/giao-thiet-bi/nguon` | D31-T (Phiếu yêu cầu), D32-T (Trực tiếp, Danh sách chờ) | Có | Đạt | Cả ba nguồn |
| SCR-NV-06 | `/nv/giao-thiet-bi/thiet-bi` | D31-T U31T-07 | Có | Đạt | |
| SCR-NV-07 | `/nv/giao-thiet-bi/phieu` | D31-T U31T-08 | Có | Đạt | O-D31T-01 chưa kết luận |
| SCR-NV-08 | `/nv/nhan-tra` | D31-T…D33-T | Có | Đạt | |
| SCR-NV-09 | `/nv/nhan-tra/kiem-tra` | D31-T, D33-T (Nguyên vẹn, Hư hỏng, trả trễ) | Có | Đạt | Chưa đính ảnh thật (TC-13); Thiếu phụ kiện và Mất chưa chạy thật |
| SCR-NV-10 | `/nv/bien-ban/lap` | D31-T, D33-T | Có | Đạt | |
| SCR-NV-11 | `/nv/bien-ban` | D33-T | Có | **Không đạt** | D-D33T-01, D-D33T-02 |
| SCR-NV-12 | `/nv/qua-han-30-ngay` | D28-T (rỗng) | Có (15 test) | Đạt phần đọc / Chưa chạy nhánh ghi | Lập biên bản mất chỉ có test, không dựng được phiếu quá 30 ngày mà không sửa dữ liệu |
| SCR-NV-13 | `/nv/danh-sach-cho` | D32-T | Có | Đạt | O-D32T-01 |
| SCR-NV-14 | `/nv/bao-tri` | D34-T | Có | Đạt | Hạn chế G3; O-D34T-01 |
| SCR-QT-01 | `/qt` | Mục 2a | Có | Đạt | |
| SCR-QT-02 | `/qt/danh-muc/phong` | D12-T (ghi, bản cũ), mục 2a (đọc) | Có | Đạt phần đọc | Thêm/sửa chưa chạy lại trên RC30 |
| SCR-QT-03 | `/qt/danh-muc/loai-thiet-bi` | D12-T (ghi, bản cũ), mục 2a (đọc) | Có | Đạt phần đọc | Như trên |
| SCR-QT-04 | `/qt/danh-muc/thiet-bi` | D12-T (ghi, bản cũ), mục 2a (đọc) | Có | Đạt phần đọc | Như trên |
| SCR-QT-10 | `/qt/bien-ban` | Mục 2a | Có (PR #154) | Đạt phần đọc | U33T-15: chưa xác nhận hủy thật |
| SCR-QT-11 | `/qt/thanh-ly` | Mục 2a | Có (PR #169) | Đạt phần đọc | U34T-10: chưa lập quyết định thật |
| SCR-QT-12 | `/qt/bao-cao` | Mục 2a | Có (PR #170) | Đạt | U34T-11; đối chiếu JSON/xlsx/csv |

Tổng: 23 màn hình. Đạt 16, Không đạt 1 (NV-11), Đạt phần đọc 6 (NV-12, QT-02, 03, 04, 10, 11), Bị chặn 0. Bản 16/12 trước đó ghi "Đạt 15" là đếm nhầm; số đúng lúc đó là 14. Không có tuyến ngoài giai đoạn 1: `banDoTuyen.test.ts` xanh; `next build` liệt kê đúng 28 tuyến của bản đồ cộng `/_not-found`.

### 2a. Bổ sung QT trên API thật (16/12/2026, 21:55–22:10)

Môi trường: web `next dev` cổng 3000 trên nhánh này, API cục bộ cổng 5283, CSDL test dùng chung, cửa sổ 1366×900, tài khoản `admin-e2e-d04k` (mật khẩu không ghi trong repo). Bằng chứng JSON/xlsx/csv lưu ở máy người chạy, thư mục `%TEMP%\d35t`, tiền tố theo mã ca.

| Ca | Màn hình / cách | Expected | Actual | Đối chiếu API | Kết quả |
|---|---|---|---|---|---|
| Q35-01 | Web SCR-CM-02 → SCR-QT-01 | QT đăng nhập vào trang chủ QT, thấy đủ mục menu QT | Vào `/qt`, "Xin chào, admin-e2e-d04k"; menu Danh mục (3), Cấu hình (4), Tài khoản nhân viên, Biên bản vi phạm, Thanh lý, Báo cáo | `GET /auth/toi`: `QUAN_TRI` | Đạt |
| Q35-02 | Web SCR-QT-02…04 | Danh sách tải từ API, phân trang | Phòng: "1–20 trên tổng 31". Loại: "1–20 trên tổng 44", có lọc trạng thái sử dụng. Thiết bị: bộ lọc loại (đánh dấu loại đã ngưng) và phòng | API: 31 phòng, 44 loại, 24 thiết bị | Đạt |
| Q35-03 | Web SCR-QT-10, lọc | Lọc theo MSSV và trạng thái do máy chủ thực hiện | Không lọc: 8 biên bản. `24520001` + Chưa nộp: "Không có biên bản phù hợp bộ lọc". `24520001` + Đã nộp: 6 biên bản | `U33T-15_01_ds-bien-ban.json`: 8 biên bản, đều `DA_NOP` | Đạt |
| Q35-04 | Web SCR-QT-10, chi tiết `BB-261213-001120` | Chi tiết khớp; nút theo trạng thái đúng hợp đồng | Chi tiết: Trả trễ, 1 ngày trễ, 30.000 VNĐ, nộp lúc 13/12 21:01. `Đã nộp`: "Điều chỉnh" bị vô hiệu (hợp đồng chỉ cho `CHUA_NOP`), "Hủy biên bản" bật (hợp đồng cho `CHUA_NOP`, `DA_NOP`) | Khớp D33-T U33T-10 | Đạt |
| Q35-05 | Web SCR-QT-10, mở hộp hủy rồi bấm Esc | Hộp xác nhận nêu tóm tắt và hệ quả; đóng không gửi yêu cầu | Hộp nêu mã biên bản, SV, số tiền và hệ quả ("chuyển Đã hủy… xét lại việc mở khóa… nhật ký ghi giá trị trước và sau"). Esc đóng hộp, focus về nút "Hủy biên bản", không có yêu cầu `…/huy` | Mạng: không có `POST …/huy` | Đạt |
| U33T-15 | QT hủy biên bản `CHUA_NOP` → máy chủ xét mở khóa | — | Không tạo được biên bản `CHUA_NOP` mới: `POST /quay/phieu-muon` trả `422 GIAO_SAU_GIO_DONG_CUA` (22:00, sau giờ đóng quầy). Không hủy biên bản `DA_NOP` cũ để giữ lịch sử D31–D34 | `U33T-15_02_sv-truoc.json` (`BINH_THUONG`, 0 biên bản chưa nộp), `U33T-15_03_lap-phieu.json` | Chưa chạy |
| Q35-06 | Web SCR-QT-11 | Danh sách chờ tải từ API; không lập quyết định khi chưa chọn | "Không có thiết bị chờ quyết định thanh lý"; "Danh sách đã chọn (0)"; nút "Lập quyết định thanh lý" vô hiệu | `thanh-ly/cho-quyet-dinh`: 0 | Đạt |
| U34T-10 | QT lập quyết định thanh lý | — | Không chạy: thao tác không hoàn tác, phòng A chỉ còn thiết bị thử dùng chung | — | Chưa chạy |
| U34T-11 | Web SCR-QT-12 + API | Báo cáo do máy chủ tính; xuất đúng cột | Web "Tình trạng thiết bị trong kho": 16 dòng, cột Sẵn sàng/Đang mượn/Bảo trì/Đã thanh lý/Đã báo mất/Tổng. "Lịch sử bảo trì và thanh lý": 12 dòng (9 bảo trì, 3 thanh lý), có bản ghi D34-T của `TEST-LAP-002`. Từ ngày 10/12 > đến ngày 01/12: báo "Đến ngày không được sớm hơn từ ngày.", không gửi yêu cầu. API: 6 loại báo cáo `200`; xlsx/csv đúng `Content-Type`, tên tệp `bao-cao-{loai}.{xlsx,csv}`, csv UTF-8 có BOM, hàng tiêu đề tiếng Việt, số dòng bằng JSON (16, 12). Khoảng ngày ngược qua API: `400 DU_LIEU_KHONG_HOP_LE` | `U34T-11_*.json`, `*.xlsx`, `*.csv` | Đạt |

Console trình duyệt không có lỗi trong cả phiên. Nút "Xuất Excel/CSV" trên web không bấm để tránh tải tệp trong trình duyệt kiểm thử; nội dung xuất đã đối chiếu qua API cùng endpoint.

Quan sát **O-D35T-01 (SCR-QT-12)**: web tự chặn khoảng ngày ngược trước khi gọi API. Thông điệp trùng quy tắc máy chủ và máy chủ vẫn trả 400 nếu nhận được. Cần Long/nhóm xác nhận đây là kiểm tra định dạng được phép hay nên để máy chủ quyết theo luật "client không tự kiểm tra ngoài `openapi.yaml`". Không chặn gate.

**Thành phần (Design-System 8.1):** đủ 25 CMP dành cho web, không có CMP chỉ dành Android trên web, CMP-21 Countdown đúng là không viết (D28-T mục 4). Không đổi từ D28-T.

---

## 3. Tiêu chí giao diện (Design-System 12) phía web

TC-05, TC-06 chỉ áp dụng Android.

| TC | Kết quả | Bằng chứng / còn thiếu |
|---|---|---|
| TC-01 Token | Đạt | Rà mã ở mục 1 |
| TC-02 Tương phản | Đạt (NV) / Chưa chạy (QT) | D29-T: tám màn NV, nhỏ nhất 5,20:1. Màn QT chưa đo (đã có tài khoản) |
| TC-03 Mã trạng thái lạ | Đạt | `StatusBadge.test.tsx` "TC-03: mã lạ từ backend…" |
| TC-04 Thang xám | Đạt | D29-T |
| TC-07 ≥ 1024 px | Đạt (Chrome, NV) | D29-T; Edge, Firefox, Safari chưa chạy |
| TC-08 Bàn phím | Đạt (NV) / Chưa chạy (QT) | D29-T. QT mới kiểm Esc đóng hộp hủy biên bản, focus trả về nút mở (Q35-05) |
| TC-09 Hộp xác nhận | Đạt (NV), Đạt (QT hủy biên bản, Q35-05) | D31-T…D34-T: mọi thao tác ghi đã chạy có hộp xác nhận đủ tiêu đề, tóm tắt, hệ quả. Riêng Ghi hoàn thành bảo trì hiện hệ quả trong hộp nhập, không có bước xác nhận riêng (O-D34T-01, cần nhóm quyết) |
| TC-10 Trạng thái vùng dữ liệu | Đạt một phần | Đang tải, rỗng: thật. Mạng chậm, mất mạng, 500: chỉ test fixture. 401 hết hạn token tự làm mới: quan sát thật ở D33-T U33T-08 |
| TC-11 Định dạng | Đạt | D29-T và UAT (tiền `6.000.000 VNĐ`, ngày giờ, `—`) |
| TC-12 Lý do vô hiệu | Đạt | D29-T |
| TC-13 Đính ảnh | Chưa chạy | Chưa đính ảnh thật ở NV-09 |
| TC-14 Chữ có dấu | Đạt | D29-T; dữ liệu UAT hiển thị đúng |
| TC-15 Giảm chuyển động | Đạt (rà mã) / Chưa chạy (cài đặt OS) | D29-T |

---

## 4. Tổng hợp kết quả UAT D31–D34 phía web

| Gói | Đạt | Không đạt | Chưa chạy | Bị chặn | Ghi chú |
|---|---|---|---|---|---|
| D31-T đặt trước, duyệt, giao, trả đúng hạn | 12 | 0 | 0 | 0 | O-D31T-01 chưa kết luận |
| D32-T hết hàng, chờ FIFO, nhận lượt | 14 | 0 | 1 (hết hạn giữ chỗ) | 0 | O-D32T-01, O-D32T-02 |
| D33-T trả trễ, hư hỏng, nộp phạt, mở khóa | 12 | 2 | 1 (QT hủy biên bản) | 0 | D-D33T-01, D-D33T-02, O-D33T-01 (bộ lập lịch tắt), O-D33T-02 |
| D34-T sửa chữa, sẵn sàng, thanh lý | 9 | 0 | 2 (G3 tải lại, QT thanh lý) | 0 | O-D34T-01…03 |
| **Cộng** | **47** | **2** | **4** | **0** | Cập nhật 16/12 tối theo mục 2a: U34T-11 Đạt; U33T-15, U34T-10 chuyển từ Bị chặn sang Chưa chạy |

Phân loại phần chưa đạt:
- **Lỗi web:** 2 ca, D-D33T-01 và D-D33T-02.
- **Chưa chạy, cần giờ quầy:** U33T-15 (tạo biên bản `CHUA_NOP` trong 07:00–17:00 rồi để QT hủy).
- **Chưa chạy, cần nhóm đồng ý:** U34T-10 (thanh lý không hoàn tác).
- **Bị chặn do hợp đồng API:** G3, chưa có `GET /quay/bao-tri/dang-mo`.
- **Không chạy để giữ dữ liệu dùng chung:** hết hạn giữ chỗ (ghi vi phạm cho tài khoản SV duy nhất).
- **Giới hạn môi trường:** O-D33T-01, bộ lập lịch tắt ở backend cục bộ nên chưa kiểm luồng tự chuyển `QUA_HAN` (mục 5 #11).

---

## 5. Danh sách lỗi và việc cần sửa (ưu tiên cho D36–D38)

Ước lượng là thời gian dự kiến cho phần sửa cộng test, PR và chạy lại; UAT D31–D34 không ghi giờ thực đo theo từng lỗi.

| # | ID | Màn | Nội dung | Ảnh hưởng | Owner | Ước lượng | Tiêu chí retest | Ngày |
|---|---|---|---|---|---|---|---|---|
| 1 | B-01 | Toàn web | `next` 16.4.3 dính 7 advisory moderate và có lần chặn `next build`. **Đề xuất 16.4.6**, nâng đồng bộ `next` và `eslint-config-next` (cùng ghim 16.4.3 trong `package.json`). Lý do: 16.4.6 là bản vá mới nhất của nhánh 16.4, vá đủ cả 7 advisory (cận trên `<=16.4.4`), không đổi phiên bản minor lúc đã đóng bản RC30. D30-T mục 6 #5 ghi 16.5.1 vì đó là bản `npm audit fix` gợi ý lúc ấy (nay gợi ý 16.5.2); nâng lên 16.5.x là đổi minor, rủi ro hồi quy lớn hơn mà không vá thêm lỗ hổng nào trong danh sách. Nếu nhóm chọn 16.5.x thì sửa D30-T và mục này cùng lúc | Có thể làm hỏng build CI hoặc Vercel; rủi ro bảo mật | Thịnh (cần nhóm đồng ý đổi phiên bản, D30-T mục 6 #5) | 1,5 giờ | `npm ci` sạch; `next` và `eslint-config-next` cùng một phiên bản trong `package.json` và `package-lock.json`; xóa `.next`, chạy `gen:api` → `format:check` → `lint` → `typecheck` → `test` → `build` hai lần đều xanh; `npm audit --omit=dev` không còn cảnh báo `next`; smoke `/dang-nhap`, `/nv`, `/nv/bao-tri`, `/qt/bao-cao` | D36 |
| 2 | D-D33T-01 | NV-11 | Banner "Quyền mượn vẫn bị khóa" của lần xác nhận trước còn hiện sau khi ghi nhận nộp và hồ sơ đã Bình thường | Thông tin sai trên màn thu phạt | Thịnh | 0,75 giờ | Test mới: xác nhận (còn khóa) → ghi nhận nộp → banner cũ biến mất. Chạy lại U33T-05 → U33T-07 trên web | D36 |
| 3 | D-D33T-02 | NV-11 | SV đã `BINH_THUONG`, `daMoKhoa=false` → web vẫn hiện "Quyền mượn vẫn bị khóa — Trạng thái: Bình thường" | Thông điệp mâu thuẫn | Thịnh | 0,5 giờ | Test với phản hồi `BINH_THUONG`/`daMoKhoa=false`/`dsLyDoConKhoa=[]` → thông điệp "đang bình thường". Chạy lại U33T-11 | D36 |
| 4 | O-D32T-01 | NV-13 | Banner "đã tải lại" hiện trước khi bảng tải xong (~3 giây dữ liệu cũ) | Nhẹ, có thể bấm nhầm dòng cũ (được 409 chặn) | Thịnh | 0,5 giờ | Test: banner chỉ hiện sau khi truy vấn tải lại xong. Chạy lại U32T-08 | D37 |
| 5 | O-D31T-01 | NV-07 | Màn trắng 3–7 giây sau "Lập phiếu mượn" trên `next dev` | Chưa kết luận | Thịnh | 0,5 giờ (chỉ đo) | Đo lại trên `next build` + `next start`. Trống > 1 giây thì mở lỗi mới; không thì đóng | D37 |
| 6 | O-D34T-01 | NV-14 | Ghi hoàn thành (kể cả Đề xuất thanh lý) không có bước xác nhận riêng | Cần quyết định, chưa phải lỗi | Thịnh, Long (quyết) | 1 giờ nếu quyết thêm bước | Nếu thêm: test hộp xác nhận cho cả hai kết quả; chạy lại U34T-07/08 | Quyết ở gate; sửa D37 nếu có |
| 7 | G3 | NV-14 | Chưa có `GET /quay/bao-tri/dang-mo` (K-142 hẹn D36) | UC-11 chưa trọn: tải lại trang mất bản ghi đang mở | Khôi/Lợi (BE, hợp đồng); Thịnh (web) | Web 2 giờ sau khi hợp đồng có | Chỉ làm khi hợp đồng đã merge: chép `openapi.yaml`, `gen:api`, danh sách bản ghi mở, chạy lại U34T-09. Hợp đồng không có thì giữ hạn chế đã ghi, không tự thêm | D36–D37, phụ thuộc BE |
| 8 | O-D34T-02 | NV-14 | 400 ngày hoàn thành không kèm `errors` nên lỗi không gắn cạnh trường | Nhẹ | Khôi (BE) | — | BE trả `errors.ngayHoanThanh`; web đã hỗ trợ, chạy lại U34T-06 | Theo BE |
| 9 | O-D32T-02 | NV-13 | Hỏi BA: một SV đăng ký chờ trùng | Chưa kết luận | Khôi (BE)/BA | — | Ghi quyết định vào tài liệu; nếu phải chặn thì BE sửa, web chạy lại ca D32-T liên quan | D36 |
| 10 | O-D33T-02 | NV-11 | Hỏi BA: mở khóa quyền mượn không gửi thông báo cho SV | Chưa kết luận | Khôi (BE)/BA | — | Ghi quyết định vào tài liệu; nếu phải gửi thì BE sửa, chạy lại U33T-06 kiểm `sv/thong-bao` | D36 |
| 11 | O-D33T-01 | NV-08, NV-11 | Backend cục bộ tắt bộ lập lịch (`Scheduler:Bat`), nên chưa kiểm phiếu tự chuyển `QUA_HAN`, thông báo quá hạn và khóa do quá hạn trên web | Giới hạn môi trường, chưa phải lỗi | Thịnh (web); Khôi (cách bật bộ lập lịch cục bộ) | 1 giờ | Bật bộ lập lịch bằng cấu hình cục bộ (không sửa CSDL), tạo phiếu hạn trả sớm và để quá ân hạn: phiếu hiện `Quá hạn` ở NV-08, SV nhận thông báo quá hạn, hồ sơ NV-11 đúng trạng thái khóa | D37 |

**Không đưa vào buffer:** CMP mới, tuyến mới, chức năng ngoài giai đoạn 1 (UC-04, UC-18, UC-24 cấm mượn dài hạn).

**Công suất:** D36-T và D37-T mỗi ngày 3 giờ. Mục 1–3 tổng 2,75 giờ, vừa D36. Mục 4, 5 và 11 (2 giờ) cộng retest liên nền tảng vừa D37. Mục 6–7 chỉ làm khi có quyết định hoặc hợp đồng; nếu vượt công suất thì giữ là hạn chế đã ghi, không kéo dài sang D38 (D38 dành cho hướng dẫn sử dụng).

---

## 6. Blocker và kế hoạch lại

| Blocker | Loại | Ảnh hưởng | Cần ai | Hạn đề xuất |
|---|---|---|---|---|
| ~~Chưa có mật khẩu tài khoản QT thử nghiệm~~ | Hạ tầng/tài khoản | **Đã gỡ 16/12 tối** (mục 2a) | — | — |
| Thao tác ghi QT còn lại | Kiểm thử | U33T-15 (hủy biên bản `CHUA_NOP`, xét mở khóa); U34T-10 (thanh lý); TC-02/08 phần QT; thêm/sửa danh mục QT-02…04 trên RC30 | Thịnh chạy U33T-15 trong giờ quầy; nhóm quyết có thanh lý một thiết bị thử hay tạo thiết bị riêng cho U34T-10 | D36 |
| Web RC30 trên Vercel chưa kiểm đăng nhập production sau khi sửa CORS | Hạ tầng | Không có bằng chứng chạy production | Thịnh (chủ Vercel), Khôi (Render) | D37 |
| G3 `bao-tri/dang-mo` | Hợp đồng | UC-11 chưa trọn | Khôi, Lợi | D36 |
| Chưa chạy Edge, Firefox, Safari; TC-10 thật, TC-13, TC-15 OS | Kiểm thử | Phủ trình duyệt và trạng thái lỗi | Thịnh | D37 |
| Ảnh chụp màn hình không được lưu cho D31–D34 | Quy trình bằng chứng | Lệch D30-T mục 7 | Nhóm chốt nơi lưu chung | D36; áp dụng từ D36 trở đi |

---

## 7. Ký kết quả gate

| Người | Vai trò | Kết quả | Ngày |
|---|---|---|---|
| Thịnh | FE web, người lập | Đề xuất: **Chưa đạt**, theo kế hoạch lại ở mục 5–6 | 16/12/2026 |
| Long | FE Android, QT-05…09, review | | |
| Khôi | BE | | |
| Trưởng nhóm | Quyết định gate | | |

---

## 8. Đề xuất cập nhật cột Theo dõi

- **Trạng thái D35-T:** Gate web **Chưa đạt**, đã có danh sách lỗi, owner, ước lượng, tiêu chí retest và kế hoạch lại; chờ nhóm ký.
- **PR/build/test evidence:** nhánh `test/web-gate-d35t`; `develop` `a04bfaf`: lint, typecheck xanh; Vitest 886/886; build xanh ở lần chạy thứ hai sau `SecurityFatalError` (B-01). QT trên API thật 16/12 tối: 7 màn chạy phần đọc, U34T-11 Đạt; còn U33T-15, U34T-10 chưa chạy.
