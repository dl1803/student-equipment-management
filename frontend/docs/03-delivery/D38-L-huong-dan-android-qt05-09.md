# Hướng dẫn cài đặt và sử dụng — Android sinh viên và Quản trị QT05–09

Áp dụng cho build ghi ở [D38-L-bang-chung-va-loi-da-biet.md](D38-L-bang-chung-va-loi-da-biet.md). Bản này **chưa được duyệt phát hành**; xem lỗi còn mở trong tệp đó.

## 1. Cài đặt

### 1.1. Cần có

- Git, JDK 17, Android SDK (API 36), emulator Android 8.0 (API 26) trở lên.
- Node.js 22.22.2 trở lên (hoặc 24) và npm. Bản 24.14 vẫn chạy được, npm có thể cảnh báo `EBADENGINE`.
- .NET SDK 9 và quyền truy cập CSDL test theo [hướng dẫn kết nối](../../../backend/docs/05-delivery/HUONG-DAN-KET-NOI-POSTGRESQL.md). Không gửi chuỗi kết nối qua chat hay đưa vào Git.
- Internet ở lần dựng đầu (Gradle, npm, Google Fonts).

### 1.2. Backend cục bộ

Ở gốc repo:

    dotnet run --project backend/src/QuanLyMuonTra.Api --launch-profile http

Mở `http://localhost:5283/health/ready`, thấy `Healthy` là sẵn sàng.

### 1.3. Ứng dụng Android

`frontend/android/local.properties` do Android Studio tạo, chỉ chứa đường dẫn SDK của máy, ví dụ `sdk.dir=C\:\\Users\\<ten>\\AppData\\Local\\Android\\Sdk`. Không commit.

    cd frontend/android
    .\gradlew.bat :app:assembleDebug
    adb install -r app\build\outputs\apk\debug\app-debug.apk

Bản debug gọi `http://10.0.2.2:5283/`, là máy tính đang chạy emulator. Bản này không dùng được trên điện thoại thật. Bản release chưa được ký nên chưa cài được.

### 1.4. Web quản trị

    cd frontend/web
    if (-not (Test-Path .env.local)) { Copy-Item .env.example .env.local }
    npm ci
    npm run build
    npm run start

Mở `http://localhost:3000`. `.env.local` chứa `NEXT_PUBLIC_API_BASE_URL=http://localhost:5283`; giá trị này nhúng lúc build, đổi thì build lại. Web dùng cho màn rộng từ 1024 px.

## 2. Sinh viên — đăng nhập và điều hướng

1. Mở ứng dụng, nhập `Mã số sinh viên` và `Mật khẩu`, bấm `Đăng nhập`. Tài khoản do người quản môi trường cấp.
2. `Trang chủ` hiện quyền mượn, số thiết bị đang mượn và 8 lối vào. Thanh dưới có `Trang chủ`, `Tra cứu`, `Thông báo`, `Hồ sơ`.
3. Đăng xuất: `Hồ sơ mượn` → `Đăng xuất`.
4. Mở lại ứng dụng khi phiên còn hiệu lực thì vào thẳng `Trang chủ`.

## 3. Sinh viên — các luồng

### 3.1. Tra cứu

Ở `Tra cứu`, tìm theo tên loại thiết bị; lọc theo `Loại thiết bị`, `Phòng thiết bị`, `Tình trạng hàng`. Chạm một dòng để xem chi tiết: còn hàng có nút `Đặt trước`, hết hàng có nút `Đăng ký chờ`.

### 3.2. Đặt trước

1. Chọn `Đặt trước thiết bị`, chọn phòng. Mỗi phiếu chỉ một phòng; đổi phòng sẽ xóa các loại đã chọn.
2. Chọn số lượng từng loại, nhập `Thời gian mượn dự kiến (giờ)` là số nguyên từ 1.
3. `Xem lại` → `Sửa` hoặc `Gửi`.
4. Theo dõi ở `Phiếu yêu cầu của tôi`: Chờ duyệt, Đã duyệt, Từ chối, Đã nhận, Hết hạn, Đã hủy.

Lưu ý:

- Phiếu **Chờ duyệt** chưa giữ chỗ. Chưa được duyệt trong ngày thì hết hiệu lực, không tính vi phạm.
- Phiếu **Đã duyệt** được giữ chỗ (mặc định 30 phút) và có đếm ngược. Đến quầy trước hạn; quá hạn được ghi vi phạm "Không đến nhận".
- Ứng dụng chỉ đặt trước. Giao và trả thiết bị thực hiện tại quầy.

### 3.3. Danh sách chờ

1. Ở loại hết hàng, bấm `Đăng ký chờ`; hộp thoại cho biết mã và số thứ tự.
2. Mỗi đăng ký dành cho một thiết bị. Không đăng ký lại loại đã đăng ký tại cùng phòng; máy chủ có PR #209 sẽ từ chối và ứng dụng báo `Bạn đã đăng ký chờ loại thiết bị này tại phòng này rồi.` Máy chủ cũ hơn chưa chặn.
3. Ở `Đăng ký chờ của tôi`: trạng thái Đang chờ có nút `Rời danh sách`; trạng thái Đã thông báo có đếm ngược và nút `Từ chối nhận`. Hai thao tác này không tính vi phạm khi còn hạn.
4. Khi đã quá hạn giữ chỗ, coi như lượt đã mất.

### 3.4. Lịch sử, biên bản, vi phạm, thông báo

- `Lịch sử mượn/trả`: phiếu Đang mượn, Quá hạn, Đã trả; chạm để xem chi tiết, hạn trả và biên bản.
- `Biên bản và phí phạt`: trạng thái Chưa nộp, Đã nộp, Đã hủy; `Xem các khoản` để xem chi tiết. Nộp tiền trực tiếp cho nhân viên tại quầy.
- `Vi phạm`: danh sách theo học kỳ.
- `Thông báo`: chỉ xem trong ứng dụng, không có thông báo đẩy. Chạm thông báo nhắc hạn/quá hạn để mở lịch sử; thiết bị chờ để mở đăng ký chờ; duyệt/từ chối để mở phiếu yêu cầu; vi phạm/phí phạt để mở biên bản.

### 3.5. Khi bị khóa quyền mượn

`Trang chủ` hiện cảnh báo và `Xem lý do`. `Hồ sơ mượn` nêu lý do và cách mở lại:

- **Tạm khóa:** trả đủ thiết bị quá hạn và nộp đủ tiền phạt tại quầy.
- **Cấm mượn dài hạn:** chỉ quản trị viên gỡ; giai đoạn 1 chưa có chức năng gỡ.

## 4. Quản trị viên — đăng nhập

Mở `/dang-nhap`, nhập `Tên đăng nhập`, `Mật khẩu`. Quản trị viên vào `/qt`. Phiên chỉ tồn tại trong tab: đóng tab thì phải đăng nhập lại. `Đăng xuất` ở đầu trang. Đăng nhập sai quá số lần cấu hình thì tài khoản bị tạm khóa đăng nhập.

## 5. Quản trị viên — QT05–09

Giá trị cấu hình mới chỉ áp dụng cho giao dịch phát sinh sau. Lưu cấu hình, tắt/xóa khung phạt, cấp quyền phòng, khóa, mở khóa và đặt lại mật khẩu có hộp xác nhận; tạo và sửa tài khoản thì lưu ngay khi bấm nút trong biểu mẫu.

### 5.1. Quy định mượn (`Cấu hình` → `Quy định mượn`)

Mỗi nhóm sinh viên có một thẻ. Bấm `Sửa`, nhập `Số thiết bị tối đa mượn cùng lúc`, `Thời gian mượn tối đa (giờ)` và ngoại lệ theo loại (`Thêm dòng`). Các số phải là số nguyên lớn hơn 0. Lưu sẽ **thay toàn bộ** quy định của nhóm: ngoại lệ bị xóa khỏi danh sách sẽ mất.

### 5.2. Phí trả trễ

Ở dòng loại thiết bị, chọn `Sửa phí`, nhập số nguyên không âm (VNĐ mỗi ngày). Phiếu đã giao giữ phí cũ.

### 5.3. Khung phạt

- `Thêm khung phạt`: `Tên khung`, `Tỷ lệ phần trăm` lớn hơn 0 và không quá 100 (ví dụ `15` hoặc `15,5`).
- `Sửa`, `Tắt`, `Xóa` ở từng dòng. **Tắt rồi không bật lại được** trên màn này.
- Khung đã được dùng không xóa được; chỉ tắt.

### 5.4. Tham số hệ thống

Tám trường: số ngày quá hạn để khóa quyền mượn, thời gian giữ chỗ, ân hạn trả trễ, số giờ gia hạn tối đa, ngưỡng vi phạm mỗi học kỳ, số lần nhập sai mật khẩu tối đa, giờ mở cửa, giờ đóng cửa (`HH:mm`, giờ Việt Nam). Giờ mở và đóng cùng nhập hoặc cùng để trống; giờ mở nhỏ hơn giờ đóng. Khi chưa thiết lập giờ quầy, nhân viên không lập được phiếu mượn.

### 5.5. Tài khoản nhân viên

- `Tạo tài khoản`: tên đăng nhập, mật khẩu tối thiểu 8 ký tự, họ tên, mã nhân viên, email (không bắt buộc). Tài khoản mới chưa có quyền phòng.
- Trong menu của từng dòng: `Sửa` (họ tên, email), `Cấp quyền phòng` (danh sách mới **thay** danh sách cũ; bỏ chọn hết là thu hồi), `Khóa`, `Mở khóa`, `Đặt lại mật khẩu`.
- Khóa có hiệu lực ngay ở yêu cầu kế tiếp của nhân viên đó.

## 6. Lỗi và chờ lâu

| Hiện tượng | Cách xử lý |
|---|---|
| `Đang tải` quá 8 giây, hiện `Hệ thống đang khởi động, vui lòng chờ` | Chờ; một yêu cầu tối đa 90 giây |
| `Không tải được dữ liệu. Kiểm tra kết nối rồi thử lại.` | Kiểm mạng và backend, bấm `Thử lại` hoặc làm mới |
| `Đã xảy ra lỗi hệ thống.` kèm `Mã theo dõi` | Ghi lại mã, gửi người vận hành backend |
| Báo quá nhiều yêu cầu/quá nhiều lần | Chờ một lát rồi thử lại |
| Phiên hết hạn | Đăng nhập lại |
| Ảnh: `Không tải được ảnh` | Bấm `Tải lại`; máy cục bộ chưa cấu hình kho ảnh sẽ không tải được |

## 7. Chưa biết thao tác ghi đã thành công hay chưa

Xảy ra khi mất mạng hoặc quá thời gian sau khi đã gửi. **Không gửi lại ngay.** Kiểm tra trạng thái hiện tại trước.

| Thao tác | Ứng dụng làm gì | Bạn kiểm tra |
|---|---|---|
| Gửi phiếu yêu cầu | Mở `Phiếu yêu cầu của tôi` kèm cảnh báo `Chưa xác định được kết quả` | Phiếu mới đã có chưa |
| Đăng ký chờ | Mở `Đăng ký chờ của tôi` kèm cảnh báo | Đăng ký mới đã có chưa |
| Rời danh sách/Từ chối nhận | Tải lại danh sách kèm cảnh báo | Trạng thái của đăng ký |
| Lưu cấu hình hoặc tài khoản (web) | Khóa nút gửi, hiện `Kiểm tra lại` | Bấm `Kiểm tra lại`, xem giá trị hiện tại rồi mới quyết định. Mật khẩu đã bị xóa khỏi biểu mẫu, nhập lại khi cần |

Nếu web báo `Dữ liệu vừa được người khác thay đổi`, đọc giá trị mới rồi sửa và lưu lại.

## 8. Giai đoạn 1 không có

Gia hạn, hủy phiếu yêu cầu, phản hồi tình trạng thiết bị, nhắc nhở thủ công, quản lý nhà cung cấp và bảo hành, xem nhật ký, gỡ cấm mượn dài hạn.
