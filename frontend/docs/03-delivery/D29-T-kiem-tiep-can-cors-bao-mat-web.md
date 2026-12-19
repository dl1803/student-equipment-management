# D29-T — Kiểm tra tiếp cận, CORS, bảo mật và trình duyệt web

Cập nhật: 12/12/2026 · Người kiểm: Thịnh (FE web)

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D29-T; Design-System 4.5, 5.4, 12 (TC); Frontend-Architecture 4.13, 4.14, 6.2; Frontend-Conventions 9.4.

Quy ước kết quả: **Đạt**, **Không đạt**, **Đạt sau sửa**, **Chưa chạy** (kèm lý do). Không ghi Đạt cho trình duyệt hay cài đặt chưa chạy thật.

---

## 1. Môi trường

| Thành phần | Giá trị |
|---|---|
| Mã web | nhánh `feat/web-kiem-tiep-can-d29t` tách từ `develop` @ `81323f8` |
| Web | `next dev` tại `http://localhost:3000` |
| API cục bộ | `http://localhost:5283`, bản build 12/12/2026 từ `develop`; CSDL Supabase môi trường test |
| API triển khai | Render `https://quan-ly-muon-tra-api.onrender.com` (`GET /health/ready` → 200 trong 2,9 s) |
| Trình duyệt đã chạy | Chromium nhúng trong ứng dụng Claude desktop (Windows 11), khung nhìn 1024 × 768 và 1280 × 800 |
| Tài khoản thử | NV `nvthu01` (Phòng Thiết bị A); SV `24520001` để quét thẻ |

Tất cả phép thử chỉ đọc; không gửi thao tác ghi nào lên CSDL test hay API triển khai.

---

## 2. Trình duyệt

| Trình duyệt | Kết quả | Ghi chú |
|---|---|---|
| Chromium (nhúng) | Đạt | Mọi mục ở phần 3 và 4 chạy trên trình duyệt này |
| Chrome bản phát hành | Chưa chạy | Cùng nhân Chromium, nhưng chưa chạy riêng |
| Edge | Chưa chạy | Công cụ kiểm không điều khiển được Edge; cần chạy tay |
| Firefox | Chưa chạy | Không có trên máy kiểm |
| Safari | Chưa chạy | Không có thiết bị macOS/iOS |

---

## 3. Tiêu chí giao diện (DS 12)

| TC | Kết quả | Bằng chứng |
|---|---|---|
| TC-02 Tương phản | Đạt | Script đo trên DOM thật: lấy màu chữ và nền hiệu dụng của mọi nút văn bản đang hiển thị, tính theo WCAG 2.x. Tám màn NV-01, 02, 04, 08, 11, 12, 13, 14 có tỷ lệ nhỏ nhất **5,20:1** (chữ phụ trên nền phụ, mục menu bên chưa chọn; khớp DS 5.4). Chữ của nút đang vô hiệu (4,33:1, NV-12) được miễn theo WCAG 1.4.3. Vòng tiêu điểm là `outline` 2 px màu `--ds-color-focus-ring` (DS 5.4: 4,95:1) |
| TC-04 Thang xám | Đạt | Áp `filter: grayscale(1)` lên NV-11 có dòng mở rộng: nhãn trạng thái có biểu tượng và chữ ("Đã nộp", "Trả trễ"), mục menu đang chọn phân biệt bằng nền, không thông tin nào chỉ dựa vào màu |
| TC-07 1024 px trở lên | Đạt | Ở 1024 px, `documentElement.scrollWidth = 1024` trên tám màn NV. Ở 1280 px, NV-02, 13, 14 vừa khung. Bảng NV-11 cuộn trong khung (đã sửa ở PR #178, D28-T) |
| TC-08 Bàn phím | Đạt sau sửa | Thứ tự Tab: logo → 8 mục menu → Đăng xuất → thẻ số liệu; vòng tiêu điểm luôn hiện. Tabs NV-14 chuyển bằng phím mũi tên (tab không chọn có `tabIndex=-1`), Tab tiếp theo vào `tabpanel`. Enter ở hàng mở hộp; hộp `<dialog>` modal, tiêu điểm đầu ở nút Hủy (Enter không xác nhận); Tab ×3 vẫn trong hộp; Esc đóng. NV-04: ô mã nhận tiêu điểm, Enter xử lý mã, ra hồ sơ. **Lỗi đã sửa:** Esc đóng hộp gắn có điều kiện (mục 5 #1) |
| TC-09 Hộp xác nhận | Đạt | NV-14 "Lập lịch bảo trì": tiêu đề, tóm tắt (mã, tên thiết bị, loại thực hiện), hệ quả, nút Hủy và nút xác nhận đúng kiểu; không bấm xác nhận. Các hộp còn lại có test ở từng tính năng |
| TC-10 Trạng thái vùng dữ liệu | Đạt một phần | Đang tải và rỗng quan sát thật (NV-12, 13; NV-11 khi lọc Chưa nộp). Mạng chậm, mất mạng, 500 và "ngủ dậy" chỉ có test fixture (`giaLapHttp`); chưa chạy thật |
| TC-11 Định dạng | Đạt | Quan sát thật: ngày giờ `09/12/2026 20:09`, ngày `14/07/2026`, tiền `150.000 VNĐ`, giá trị thiếu `—` (NV-11 Nộp lúc, NV-05 hãng sản xuất) |
| TC-12 Lý do vô hiệu | Đạt sau sửa | NV-12: nút "Lập biên bản mất" vô hiệu có lý do hiển thị cạnh nút. Lý do trước đây chỉ là chữ cạnh nút, nay gắn thêm `aria-describedby` (mục 5 #2) |
| TC-13 Đính ảnh | Chưa chạy | Cần luồng ghi kiểm tra nhận trả (NV-09) có ảnh; có test fixture `AnhUploader`, `AnhGallery`; gate thật ở UAT |
| TC-14 Chữ có dấu | Đạt | `<html lang="vi">`; Roboto và Roboto Mono nạp tập con `vietnamese`. `document.fonts.check` với "Nguyễn Thị Hương · Thiếu phụ kiện · Đã báo mất · ơ ư ă â ê ô đ" trên Roboto: đúng; dữ liệu thật hiển thị đúng "Sinh viên Kiểm thử", "Phòng Thiết bị A", "Tạm khóa" |
| TC-15 Giảm chuyển động | Đạt (rà mã) / Chưa chạy (cài đặt OS) | Mọi chuyển tiếp dùng `--default-transition-duration: var(--ds-motion-duration-fast)`; `@media (prefers-reduced-motion: reduce)` đưa cả hai thời lượng về 0. Chỉ báo đang tải vẫn quay (DS 4.5 cho phép). Chưa bật cài đặt hệ điều hành để quan sát thật |

CodeInput (bước 2 của task): web giai đoạn 1 không có ô nhập mã nhiều ô; không có trong DS 8.1 nên không kiểm.

---

## 4. CORS và bảo mật

### 4.1 CORS (FA 6.2, KT 7.5, 16.3)

Preflight `OPTIONS /api/v1/auth/dang-nhap`, `Access-Control-Request-Method: POST`, `Access-Control-Request-Headers: authorization,content-type`:

| API | Origin | Phản hồi | Kết luận |
|---|---|---|---|
| Cục bộ `:5283` | `http://localhost:3000` | 204, cho phép origin, `Authorization` và `Content-Type` | Đạt (web gọi được mọi trang đã smoke) |
| Render | `http://localhost:3000` | 204, `access-control-allow-origin: http://localhost:3000` | **Lệch KT 16.3**: API production cho phép origin localhost. Chuyển BE xác nhận (mục 6) |
| Render | `https://evil.example.com` | 204, **không** có `access-control-allow-origin` | Đạt: origin lạ bị chặn ở trình duyệt |
| Render | `https://quan-ly-muon-tra-web.vercel.app` (Vercel production, dự án `quan-ly-muon-tra-web`) | 204, **không** có `access-control-allow-origin` | **Không đạt**: web production không gọi được API |

Kiểm trên trình duyệt thật tại `https://quan-ly-muon-tra-web.vercel.app/dang-nhap`: gọi `GET /api/v1/auth/toi` tới API Render bị chặn. Console báo "blocked by CORS policy: Response to preflight request doesn't pass access control check: No 'Access-Control-Allow-Origin' header". Hệ quả: không đăng nhập được trên web production.

Nguyên nhân: `render.yaml` (Blueprint, Render đồng bộ theo `develop`) đặt `Cors__AllowedOrigins` = `http://localhost:3000`. Theo FA 4.14 và KT 16.3, giá trị đúng cho production là miền Vercel production, không có localhost. Sửa thuộc phần hạ tầng backend (mục 6). Miền preview của Vercel chưa kiểm vì API production không được phép nhận preview (KT 16.3).

### 4.2 Tiêu đề bảo mật của web (FA 4.13)

`curl -D - http://localhost:3000/dang-nhap`: `X-Content-Type-Options: nosniff`, `Referrer-Policy: strict-origin-when-cross-origin`, `X-Frame-Options: DENY`. **Đạt.** Trên Vercel production (`https://quan-ly-muon-tra-web.vercel.app/dang-nhap`, `Server: Vercel`): đủ ba tiêu đề trên. **Đạt**; trang không ghi `localStorage` hay cookie. Có thêm `X-Powered-By: Next.js`: FA không yêu cầu bỏ, nên ghi nhận và không sửa.

### 4.3 Token, mật khẩu và URL ký

| Kiểm | Kết quả | Bằng chứng |
|---|---|---|
| `localStorage` | Đạt | Rỗng sau đăng nhập |
| Cookie | Đạt | `document.cookie` rỗng |
| `sessionStorage` | Đạt | Chỉ khóa `refreshToken` (FA ĐX-FA-02) |
| URL | Đạt | Thanh địa chỉ và mọi yêu cầu tới API (`/auth/lam-moi`, `/auth/toi`, `/quay/*` kèm `trang`, `kichThuoc`, `trangThai`) không chứa token |
| Console | Đạt | Không có log trong phiên kiểm. Mã chỉ có hai `console.error`, ghi lỗi lập trình không phải Axios (`chuanHoaLoi`) và lỗi của bộ lắng nghe phiên (`phien.ts`), nên không ghi cấu hình yêu cầu hay tiêu đề `Authorization` |
| `dangerouslySetInnerHTML` | Đạt | Không có trong `src` |
| Phân quyền | Đạt | NV mở `/qt` bị chuyển về `/nv`. Quyền thực vẫn do API quyết định (FA 2.2); D29-T không suy quyền từ việc ẩn menu |

---

## 5. Lỗi phát hiện và đã sửa

| # | Phạm vi | Lỗi | Sửa | Kiểm chứng |
|---|---|---|---|---|
| 1 | `shared/components/Dialog.tsx` (mọi hộp gắn có điều kiện, ví dụ NV-12, NV-14) | Đóng hộp bằng Esc hoặc Hủy khi màn hình gắn hộp kiểu `{x ? <ConfirmDialog open/> : null}` làm tiêu điểm rơi về `<body>`, không quay về nút đã mở hộp: hộp bị gỡ khi vẫn modal nên `focus()` vào phần trang inert bị bỏ qua | Dọn bằng `useLayoutEffect`: đóng hộp trước rồi mới trả tiêu điểm | Test mới `Dialog.test.tsx` "gắn có điều kiện rồi gỡ khi đang mở…" (thất bại trên mã cũ, đạt trên mã mới); trên trình duyệt NV-14: sau Esc `document.activeElement` là nút "Lập lịch bảo trì" |
| 2 | SCR-NV-12 | Lý do vô hiệu của "Lập biên bản mất" chỉ là chữ cạnh nút, trình đọc màn hình không đọc kèm | `aria-describedby` trỏ tới dòng lý do | `QuaHan30Ngay.test.tsx` |

---

## 6. Việc còn OPEN

| Việc | Cần ai |
|---|---|
| API Render (production) cho phép origin `http://localhost:3000`, trái KT 16.3 ("API production chỉ cho phép miền production"). Cần xác nhận `Cors__AllowedOrigins` trên Render là chủ ý tạm thời hay cần gỡ | Khôi (BE/hạ tầng) |
| **Chặn production:** đổi `Cors__AllowedOrigins` trong `render.yaml` thành `https://quan-ly-muon-tra-web.vercel.app` (bỏ `http://localhost:3000`), triển khai lại rồi chạy lại preflight mục 4.1 và đăng nhập trên web production | Khôi (BE/hạ tầng); Thịnh kiểm lại |
| Chạy lại TC-07, TC-08 trên Edge, Firefox, Safari | Thịnh hoặc UAT D31–D34 |
| TC-10 thật (mạng chậm, mất mạng, 500, ngủ dậy), TC-13 (ảnh), TC-15 (bật cài đặt OS) | UAT |
| Kiểm phần QT (QT-01..12) bằng bàn phím và tương phản | Cần mật khẩu tài khoản QT thử |
