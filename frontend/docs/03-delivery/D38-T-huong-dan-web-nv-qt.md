# D38-T — Hướng dẫn cài đặt và sử dụng web Nhân viên, Quản trị viên

Cập nhật: 19/12/2026 · Người lập: Nguyễn Huỳnh Quốc Thịnh

Áp dụng cho bản web tại `origin/develop` `9629e71` (phiên bản, build và kết quả kiểm: [D38-T-bang-chung-va-loi-da-biet.md](D38-T-bang-chung-va-loi-da-biet.md)). Phần cấu hình QT-05…09 do Long viết ở `D38-L-huong-dan-android-qt05-09.md`; tài liệu này chỉ nêu lối vào.

Nguồn: FA 3.11, 4.12, 4.14; FC 9.4, 10.2–10.3; `UI-Screens.md`; Design-System 12.

---

## 1. Cài đặt và chạy

### 1.1 Yêu cầu

| Thành phần | Phiên bản |
|---|---|
| Node.js | 20.9 trở lên (đã kiểm trên 26.13.1) |
| npm | Đi kèm Node.js; cài phụ thuộc bằng `npm ci` theo `package-lock.json` |
| Trình duyệt | Chrome bản hiện hành, cửa sổ rộng từ 1024 px. Không có bố cục điện thoại |
| API | Backend chạy cục bộ (`http://localhost:5283`) hoặc API Render; xem mục 1.3 |

### 1.2 Các bước

Trong `frontend/web/`:

```bash
npm ci
cp .env.example .env.local
npm run build
npm run start            # http://localhost:3000
```

- `npm run dev` dùng khi phát triển; bản kiểm nghiệm thu dùng `build` + `start`.
- `npm run build` lần đầu có thể dừng với `SecurityFatalError` do `next` 16.4.3 (B-01). Chạy lại lệnh lần hai sẽ qua; lỗi này vẫn mở, xem bảng lỗi đã biết.
- Thứ tự kiểm trước khi tạo PR: `npm run gen:api` (không làm lệch `schema.d.ts`) → `npm run format:check` → `npm run lint` → `npm run typecheck` → `npm run test` → `npm run build`.

### 1.3 Cấu hình mẫu

Web có đúng một biến cấu hình. Biến được nhúng vào mã lúc build, đổi giá trị thì phải build lại.

```dotenv
# frontend/web/.env.local — không commit tệp này
# Địa chỉ gốc API, không có /api/v1. Giá trị công khai, không chứa bí mật.
NEXT_PUBLIC_API_BASE_URL=http://localhost:5283
```

| Môi trường | `NEXT_PUBLIC_API_BASE_URL` | Ghi chú |
|---|---|---|
| Cục bộ | `http://localhost:5283` | Backend `--launch-profile http`. API phải cho phép nguồn `http://localhost:3000` |
| Vercel Production | `https://quan-ly-muon-tra-api.onrender.com` | Đặt ở Project Settings → Environment Variables. API Render chỉ cho phép `https://quan-ly-muon-tra-web.vercel.app` |

Web không lưu mật khẩu, token hay khóa nào trong mã nguồn hoặc tệp cấu hình. Tài khoản do quản trị viên cấp; tài liệu này không ghi mật khẩu.

---

## 2. Đăng nhập và phiên làm việc

1. Mở `/dang-nhap`, nhập **Tên đăng nhập** và **Mật khẩu**, bấm **Đăng nhập**.
2. Nhân viên vào `/nv`, quản trị viên vào `/qt`. Tài khoản sinh viên không dùng được web: hệ thống báo không đủ quyền và thu hồi phiên vừa tạo.
3. **Đăng xuất** ở đầu trang.

Phiên chỉ tồn tại trong tab đang mở:

- Đóng tab rồi mở tab mới thì phải đăng nhập lại. Tải lại trang (F5) trong cùng tab vẫn giữ phiên.
- Khi phiên hết hạn, web tự làm mới một lần. Không làm mới được thì nội dung bị gỡ và chuyển về `/dang-nhap` với thông báo "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại".
- Nhập sai mật khẩu quá số lần quy định (tham số QT-08) thì tài khoản bị tạm khóa. Web chỉ hiện thông báo máy chủ trả về, không tự đếm số lần còn lại.
- Mở một trang không thuộc vai trò của mình thì về trang chủ của vai trò, kèm banner "Bạn không có quyền thực hiện thao tác này".

---

## 3. Nhân viên (`/nv`)

Thanh bên trái có các mục dưới đây. Nhân viên chỉ thấy dữ liệu của phòng được quản trị viên cấp quyền.

| Mục | Tuyến | Việc chính |
|---|---|---|
| Trang chủ | `/nv` | Số liệu hôm nay của phòng và lối vào các chức năng |
| Phiếu yêu cầu | `/nv/phieu-yeu-cau` | Danh sách phiếu chờ duyệt; mở một phiếu để duyệt hoặc từ chối |
| Giao thiết bị | `/nv/giao-thiet-bi/the` | Bốn bước giao thiết bị cho sinh viên |
| Nhận trả | `/nv/nhan-tra` | Tìm phiếu mượn, kiểm tra và ghi kết quả trả |
| Biên bản và thu phạt | `/nv/bien-ban` | Biên bản chưa nộp, ghi nhận đã nộp tiền |
| Quá hạn 30 ngày | `/nv/qua-han-30-ngay` | Phiếu chưa trả quá 30 ngày, lập biên bản mất |
| Danh sách chờ | `/nv/danh-sach-cho` | Hàng chờ theo loại thiết bị, chuyển lượt |
| Bảo trì | `/nv/bao-tri` | Bảo trì định kỳ và sửa chữa |

### 3.1 Duyệt phiếu yêu cầu (SCR-NV-02, NV-03)

1. Mở **Phiếu yêu cầu**, chọn một phiếu.
2. Đối chiếu khối **Số lượng yêu cầu và khả dụng theo loại**. Số khả dụng do máy chủ tính.
3. Bấm **Duyệt** hoặc **Từ chối** (nhập lý do), xác nhận trong hộp thoại.
4. Nếu phiếu vừa bị người khác xử lý, web báo dữ liệu đã thay đổi và cho **Tải lại danh sách**.

### 3.2 Giao thiết bị (SCR-NV-04…07)

1. **Bước 1 — Quét thẻ:** quét hoặc nhập **Mã thẻ sinh viên**, nhấn Enter. Kiểm tra **Hồ sơ sinh viên**: quyền mượn, phiếu đang mượn, biên bản chưa nộp. Sai sinh viên thì bấm **Quét thẻ khác**.
2. **Bước 2 — Nguồn giao:** chọn **Phiếu yêu cầu** (đã duyệt), **Danh sách chờ** (đang giữ chỗ) hoặc **Mượn trực tiếp**, rồi bấm **Kiểm tra nguồn**. Nguồn không hợp lệ thì máy chủ nêu lý do; sửa rồi kiểm tra lại.
3. **Bước 3 — Thêm thiết bị:** quét **Mã thiết bị** từng chiếc, ghi **Mô tả tình trạng ban đầu** nếu có. Khối **Loại cần giao, số đã thêm và vị trí lấy hàng** cho biết còn thiếu loại nào và lấy ở kệ/tủ nào. Bấm **Lập phiếu mượn**, xác nhận.
4. **Bước 4 — Phiếu vừa lập:** xem mã phiếu mượn và hạn trả do máy chủ tính. **Giao cho sinh viên khác** để bắt đầu lượt mới.

### 3.3 Nhận trả (SCR-NV-08, NV-09, NV-10)

1. Quét **Mã thiết bị** hoặc nhập mã phiếu mượn. Không có phiếu thì hiện "Không tìm thấy phiếu mượn".
2. Với từng thiết bị, chọn tình trạng **Nguyên vẹn**, **Hư hỏng** hoặc **Mất**, ghi **Mô tả tình trạng lúc trả** khi cần.
3. Bấm **Ghi kết quả**, xác nhận. Phí trễ, số ngày trễ và trạng thái phiếu do máy chủ tính.
4. Nếu có hư hỏng, mất hoặc trả trễ: bấm **Xem khoản phạt** để xem **Khoản vi phạm đề xuất**, rồi **Lập biên bản** (SCR-NV-10). Lập biên bản làm quyền mượn của sinh viên chuyển sang tạm khóa cho tới khi nộp đủ.

### 3.4 Biên bản và thu phạt (SCR-NV-11)

1. Lọc theo **Mã số sinh viên**, **Trạng thái**, **Phòng**.
2. Chọn biên bản chưa nộp, bấm **Ghi nhận đã nộp tiền**, xác nhận.
3. Banner kết quả nêu quyền mượn sau khi nộp: **Đã mở khóa quyền mượn**, **Quyền mượn đang bình thường**, hoặc **Quyền mượn vẫn bị khóa** kèm lý do còn lại.

### 3.5 Quá hạn 30 ngày (SCR-NV-12)

Danh sách phiếu chưa trả quá 30 ngày. Chọn phiếu, bấm **Lập biên bản mất**, xác nhận. Thao tác không hoàn tác.

### 3.6 Danh sách chờ (SCR-NV-13)

1. Chọn loại thiết bị để xem hàng chờ theo thứ tự đăng ký (số thứ tự, hạn giữ chỗ do máy chủ trả).
2. Khi lượt đang giữ chỗ không đến nhận, bấm **Chuyển lượt**, xác nhận. Banner "đã tải lại" hiện sau khi bảng đã cập nhật.
3. Giao cho sinh viên đang giữ chỗ: dùng **Giao thiết bị** với nguồn **Danh sách chờ**.

### 3.7 Bảo trì và sửa chữa (SCR-NV-14)

1. **Thiết bị đến hạn bảo trì:** chọn thiết bị, bấm **Lập lịch bảo trì** (loại **Bảo trì định kỳ**). **Thiết bị chờ tiếp nhận sửa chữa** (thiết bị trả về Hư hỏng): bấm **Tiếp nhận sửa chữa**.
2. Khi xong, bấm **Ghi hoàn thành**: nhập ngày hoàn thành, nội dung thực hiện, chọn kết quả **Đưa về Sẵn sàng** hoặc **Đề xuất thanh lý**.
3. Hạn chế: tải lại trang thì mất bản ghi đang mở trên màn (xem G3 ở bảng lỗi đã biết).

---

## 4. Quản trị viên (`/qt`)

| Mục | Tuyến | Việc chính |
|---|---|---|
| Trang chủ | `/qt` | Lối vào các chức năng quản trị |
| Phòng thiết bị | `/qt/danh-muc/phong` | Thêm, sửa phòng |
| Loại thiết bị | `/qt/danh-muc/loai-thiet-bi` | Thêm, sửa loại |
| Thiết bị | `/qt/danh-muc/thiet-bi` | Thêm, sửa thiết bị; lọc theo phòng, loại, trạng thái |
| Cấu hình (QT-05…08) | `/qt/cau-hinh/...` | Quy định mượn, phí trễ, khung phạt, tham số hệ thống. Hướng dẫn chi tiết: D38-L |
| Tài khoản nhân viên (QT-09) | `/qt/tai-khoan-nhan-vien` | Tạo, khóa, cấp quyền phòng. Hướng dẫn chi tiết: D38-L |
| Biên bản vi phạm | `/qt/bien-ban` | **Hủy biên bản** hoặc **Điều chỉnh biên bản** |
| Thanh lý | `/qt/thanh-ly` | **Thiết bị chờ quyết định thanh lý** → **Lập quyết định thanh lý** |
| Báo cáo | `/qt/bao-cao` | Chọn báo cáo, khoảng thời gian, **Xuất Excel** hoặc **Xuất CSV** |

Lưu ý:

- **Hủy biên bản:** hộp xác nhận nêu mã, sinh viên, số tiền và hệ quả. Sau khi hủy, máy chủ xét lại quyền mượn của sinh viên.
- **Lập quyết định thanh lý** không hoàn tác: thiết bị chuyển sang trạng thái thanh lý và không còn cho mượn.
- **Báo cáo:** số liệu và tệp xuất do máy chủ tạo; web chỉ hiển thị và tải tệp về.

---

## 5. Lỗi, chờ lâu và thao tác chưa rõ kết quả

| Tình huống | Web hiển thị | Người dùng làm gì |
|---|---|---|
| Máy chủ đang khởi động (Render ngủ, có thể tới khoảng 1 phút) | "Hệ thống đang khởi động, vui lòng chờ" | Chờ; không bấm lại nhiều lần |
| Một vùng dữ liệu tải lỗi | Banner lỗi trong vùng đó kèm **Thử lại**; vùng khác vẫn dùng được | Bấm **Thử lại** |
| Quá nhiều yêu cầu (429) | "Hệ thống đang nhận quá nhiều yêu cầu. Vui lòng chờ một lát rồi thử lại" | Chờ rồi thử lại |
| Dữ liệu vừa bị người khác thay đổi (409) | Banner yêu cầu tải lại | Bấm **Tải lại**, kiểm tra rồi làm lại nếu vẫn cần |
| Lỗi theo trường | Thông báo cạnh ô nhập; dữ liệu đã nhập được giữ | Sửa ô bị báo |
| Không có quyền (403) | "Bạn không có quyền thực hiện thao tác này" | Liên hệ quản trị viên cấp quyền phòng |

### Thao tác ghi chưa rõ kết quả

Khi mất mạng hoặc quá thời gian chờ **sau khi** đã gửi một thao tác ghi (duyệt, lập phiếu mượn, ghi kết quả, lập biên bản, ghi nhận nộp…), web không báo thành công cũng không báo thất bại. Màn hiện **"Chưa xác định được kết quả"** kèm nút **Kiểm tra lại**.

1. Bấm **Kiểm tra lại**. Web đọc lại trạng thái hiện tại từ máy chủ.
2. Nếu thao tác đã được ghi, màn hiện kết quả; **không** làm lại.
3. Nếu chưa được ghi, web mới cho gửi lại.

Web không tự gửi lại bất kỳ thao tác ghi nào. Nút gửi bị khóa ngay từ lần bấm đầu tới khi có phản hồi, nên bấm đúp không tạo bản ghi trùng.

---

## 6. Hạn chế đã chốt

- Chỉ có 28 màn hình giai đoạn 1; không có UC-04, UC-18 và các chức năng ngoài phạm vi.
- Không hỗ trợ màn hình hẹp hơn 1024 px hay điện thoại.
- Phiên không giữ khi đóng tab; không có "ghi nhớ đăng nhập".
- Web không tự tính phí, số ngày trễ, hạn trả, hạn giữ chỗ hay trạng thái; mọi giá trị nghiệp vụ lấy từ máy chủ.
- Các hạn chế còn mở theo bản dựng được liệt kê ở [D38-T-bang-chung-va-loi-da-biet.md](D38-T-bang-chung-va-loi-da-biet.md) mục 5.
