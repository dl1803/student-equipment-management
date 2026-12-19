# D28-T — Tích hợp web đầy đủ và review năm màn hình Long bàn giao

Cập nhật: 12/12/2026 · Người lập: Thịnh (FE web)

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D28-T; UI-Screens 2.1, 3.1, 6, 7; Design-System 8.1; Frontend-Conventions 11.

Quy ước kết quả: **Đạt**, **Không đạt**, **Chưa chạy**, **Bị chặn**. Dòng **Đạt** ở mục 3 là quan sát thật trên web gọi API thật; không tính màn hình hoàn thành chỉ nhờ fixture.

---

## 1. Môi trường

| Thành phần | Giá trị |
|---|---|
| Mã web | nhánh `feat/web-tich-hop-d28t` tách từ `develop` @ `81323f8` |
| Web | `next dev` tại `http://localhost:3000` (CORS của API chỉ cho phép địa chỉ này) |
| API | `backend/src/QuanLyMuonTra.Api` chạy cục bộ `http://localhost:5283`, bản build 12/12/2026 từ `develop` (gồm các commit backend tới `8da4958`); `GET /health/ready` → `Healthy` |
| CSDL | Supabase môi trường test (chuỗi kết nối đặt bằng `dotnet user-secrets`, không nằm trong Git hay tài liệu) |
| Tài khoản thử | NV `nvthu01` (cấp Phòng Thiết bị A); SV `24520001`. Tài khoản QT thử: chưa có mật khẩu trong phiên này |
| Khung nhìn | Trình duyệt Chromium trong ứng dụng; đo tràn ngang ở 1280 × 800 |

Smoke chỉ đọc: không bấm Duyệt, Từ chối, Lập phiếu, Ghi nhận đã nộp hay thao tác ghi nào khác trên CSDL test.

---

## 2. Review năm màn hình Long bàn giao (SCR-QT-05..09, D25-L)

| Mục kiểm | Kết quả | Căn cứ |
|---|---|---|
| Đã ghép vào `develop` | Đạt | PR D25-L (#139 → #145 → #153) đã merge; tuyến `/qt/cau-hinh/*`, `/qt/tai-khoan-nhan-vien` có trong `banDoTuyen.ts`, mỗi `page.tsx` import đúng một `Screen` |
| Liên kết đổi phí (SCR-QT-03 → SCR-QT-06) | Đạt | `LoaiThietBiDialog` khi sửa hiển thị phí chỉ đọc kèm liên kết tới tuyến `SCR-QT-06` (UI-Screens 7.3); `useLuuPhiTreMutation` đánh dấu lỗi thời cả `quanTriPhiTre` và `quanTriLoaiThietBi` nên bảng loại hiện phí mới (FA 4.7) |
| Quyền phòng (SCR-QT-09) | Đạt | Cấp/thu quyền phòng đánh dấu lỗi thời `quanTriNhanVien`; nguồn phòng nạp đủ trang bằng `taiTatCaTrang`; NV nhận quyền mới qua `GET /auth/toi` của phiên NV (không có bộ nhớ chéo phiên) |
| Không nhân bản core | Đạt | `features/quan-tri/cau-hinh` và `tai-khoan-nhan-vien` chỉ dùng thành phần ở `shared/components`, `useThaoTacGhi`, `thongBaoTheoLoi`, `formatTien`; không có bảng, hộp thoại, client HTTP, định dạng ngày/tiền hay lưu trữ tự viết; không `style` thô, không `localStorage`. `docTyLePhanTram` là bộ đọc riêng của tham số phần trăm, không trùng `shared/format` |
| Bằng chứng API thật | Đạt (kế thừa) | `D25-L` mục 2–4: QT-05..09 chạy trên API thật và giao diện bằng tài khoản QT thử |

---

## 3. Ma trận 28 màn hình web

| Mã | Tuyến | Owner | Smoke API thật (D28-T) | Ghi chú |
|---|---|---|---|---|
| SCR-CM-03 | `/` | Thịnh | Đạt | Còn phiên → vào thẳng `/nv` |
| SCR-CM-02 | `/dang-nhap` | Thịnh | Đạt | Đăng nhập `nvthu01` → `/nv`; NV mở `/qt` bị chuyển về `/nv` |
| SCR-NV-01 | `/nv` | Thịnh | Đạt | Thẻ số liệu thật: 1 phiếu chờ duyệt, 0 quá 30 ngày, 0 đăng ký chờ, Phòng Thiết bị A |
| SCR-NV-02 | `/nv/phieu-yeu-cau` | Thịnh | Đạt | Hiện `YC-261212-000569` (Laptop 1, Máy chiếu 1), có Làm mới |
| SCR-NV-03 | `/nv/phieu-yeu-cau/duyet` | Thịnh | Đạt | Mở từ Xử lý: thông tin SV, bảng yêu cầu/khả dụng, kết luận Được duyệt; không bấm Duyệt. Mở thẳng không có mã → về danh sách |
| SCR-NV-04 | `/nv/giao-thiet-bi/the` | Thịnh | Đạt | Quét `24520001` → hồ sơ đủ trường, Hợp lệ, 0/2 |
| SCR-NV-05 | `/nv/giao-thiet-bi/nguon` | Thịnh | Đạt (phần đọc) | Ba nguồn; Phiếu yêu cầu rỗng đúng dữ liệu; Mượn trực tiếp liệt kê loại kèm khả dụng và bộ chọn số lượng CMP-10 mới. Chưa bấm Kiểm tra nguồn |
| SCR-NV-06 | `/nv/giao-thiet-bi/thiet-bi` | Thịnh | Chưa chạy | Cần lập phiếu thật; bằng chứng API thật ở `D19-T` mục 2 |
| SCR-NV-07 | `/nv/giao-thiet-bi/phieu` | Thịnh | Chưa chạy | Như trên (`D19-T`) |
| SCR-NV-08 | `/nv/nhan-tra` | Thịnh | Đạt (phần đọc) | Hai ô quét theo mã thiết bị và theo SV; chưa quét thiết bị đang mượn |
| SCR-NV-09 | `/nv/nhan-tra/kiem-tra` | Thịnh | Chưa chạy | Cần ghi kết quả kiểm tra; bằng chứng `D19-T`, `D26-L` S1.3 |
| SCR-NV-10 | `/nv/bien-ban/lap` | Thịnh | Chưa chạy | Mở thẳng không có phiếu → chuyển về Nhận trả; lập biên bản cần ghi (`D26-L` S1.4–S1.5 qua API) |
| SCR-NV-11 | `/nv/bien-ban` | Thịnh | Đạt (sau sửa) | Lọc Tất cả → 3 biên bản thật `BB-261209-001015..017`, Đã nộp. Đã sửa thiếu Làm mới và bảng tràn ở 1280 px (mục 5) |
| SCR-NV-12 | `/nv/qua-han-30-ngay` | Thịnh | Đạt | Rỗng: "Không có phiếu chưa trả quá 30 ngày" |
| SCR-NV-13 | `/nv/danh-sach-cho` | Thịnh | Đạt | Rỗng: "Không có đăng ký chờ"; bộ lọc loại nạp Laptop, Máy chiếu |
| SCR-NV-14 | `/nv/bao-tri` | Thịnh | Đạt | Đến hạn: `TEST-LAP-002` (Lập lịch bảo trì), `TEST-LAP-003` Đang được mượn (Lập lịch sau khi trả) |
| SCR-QT-01 | `/qt` | Thịnh | Bị chặn | Chưa có mật khẩu QT thử trong phiên |
| SCR-QT-02 | `/qt/danh-muc/phong` | Thịnh | Bị chặn | Bằng chứng API thật cũ: `D12-T` |
| SCR-QT-03 | `/qt/danh-muc/loai-thiet-bi` | Thịnh | Bị chặn | Như trên |
| SCR-QT-04 | `/qt/danh-muc/thiet-bi` | Thịnh | Bị chặn | Như trên |
| SCR-QT-05 | `/qt/cau-hinh/quy-dinh-muon` | Long | Bị chặn | Đạt trên API thật và giao diện ở `D25-L` |
| SCR-QT-06 | `/qt/cau-hinh/phi-tre` | Long | Bị chặn | Như trên |
| SCR-QT-07 | `/qt/cau-hinh/khung-phat` | Long | Bị chặn | Như trên |
| SCR-QT-08 | `/qt/cau-hinh/tham-so` | Long | Bị chặn | Như trên |
| SCR-QT-09 | `/qt/tai-khoan-nhan-vien` | Long | Bị chặn | Như trên |
| SCR-QT-10 | `/qt/bien-ban` | Thịnh | Bị chặn | Chỉ có test fixture (PR #154); gate API thật OPEN |
| SCR-QT-11 | `/qt/thanh-ly` | Thịnh | Bị chặn | Chỉ có test fixture (PR #169); gate API thật OPEN |
| SCR-QT-12 | `/qt/bao-cao` | Thịnh | Bị chặn | Chỉ có test fixture (PR #170); gate đối chiếu JSON/xlsx/csv OPEN |

Tổng: 28 màn hình; Đạt 14 (trong đó 3 Đạt phần đọc), Chưa chạy 4, Bị chặn 12, Không đạt 0. Không có lỗi console trên các trang đã mở.

Đo tràn ngang ở 1280 × 800 (khung bảng 966 px): NV-02, NV-11 (sau sửa), NV-13, NV-14 đều `scrollWidth = clientWidth = 966`; trang không cuộn ngang (`documentElement.scrollWidth = 1280`).

---

## 4. Đối chiếu 31 thành phần (Design-System 8.1)

| Mã | Thành phần | Nền tảng | Web | Ghi chú |
|---|---|---|---|---|
| CMP-01 | Button | Cả hai | Có `Button` | |
| CMP-02 | IconButton | Cả hai | Có `IconButton` | |
| CMP-03 | Link | Cả hai | Có `TextLink` | |
| CMP-04 | TextField | Cả hai | Có `TextField`, `TextArea`, `FormField` | |
| CMP-05 | SearchField | Android | Không có | Đúng: chỉ Android |
| CMP-06 | Select | Cả hai | Có `Select`, `SelectNhieu` | |
| CMP-07 | Checkbox, Radio | Cả hai | Có `Checkbox`, `RadioGroup` | |
| CMP-08 | SegmentedControl | Cả hai | Có `SegmentedControl` | |
| CMP-09 | Tabs | Web | Có `Tabs` | |
| CMP-10 | QuantityStepper | Cả hai | **Có `QuantityStepper` (thêm ở D28-T)** | Trước D28-T, SCR-NV-05 dùng ô nhập thường; nay dùng CMP-10 tối thiểu 1, tối đa `soLuongKhaDung` |
| CMP-11 | ScanInput | Web | Có `ScanInput` | |
| CMP-12 | PhotoAttach | Web | Có `AnhUploader` | |
| CMP-13 | StatusBadge | Cả hai | Có `StatusBadge` | |
| CMP-14 | KeyValueList | Cả hai | Có `KeyValueList` | |
| CMP-15 | Card | Cả hai | Có `Card`, `TheLoiVao` | |
| CMP-16 | ListRow | Android | Không có | Đúng: chỉ Android |
| CMP-17 | FilterChip | Android | Không có | Đúng: chỉ Android |
| CMP-18 | DataTable | Web | Có `DataTable` (chọn một, chọn nhiều, mở rộng, hành động dòng) | |
| CMP-19 | Pagination | Web | Có `Pagination` | |
| CMP-20 | Menu | Web | Có `Menu` | |
| CMP-21 | Countdown | Cả hai | Không có (đúng quy định) | FC 7.5 / ĐX-FC-20: chỉ viết khi có màn hình web dùng; màn hình NV hiển thị hạn tuyệt đối |
| CMP-22 | ComparePanel | Web | Có `ComparePanel` | |
| CMP-23 | ImageGallery, ImageViewer | Cả hai | Có `AnhGallery`, `ImageViewer` | |
| CMP-24 | Banner | Cả hai | Có `Banner` | |
| CMP-25 | StateView | Cả hai | Có `StateView`, `trangThaiThanBang` | |
| CMP-26 | Dialog | Cả hai | Có `Dialog`, `ConfirmDialog` | |
| CMP-27 | BottomNav | Android | Không có | Đúng: chỉ Android |
| CMP-28 | TopBar | Android | Không có | Đúng: chỉ Android |
| CMP-29 | Sidebar | Web | Có `Sidebar` | |
| CMP-30 | Header | Web | Có `Header` | |
| CMP-31 | Stepper | Web | Có `Stepper` | |

Kết luận: đủ 25 thành phần dành cho web; không có thành phần chỉ dành Android trên web; không có bộ đếm ngược web chưa dùng.

---

## 5. Lỗi phát hiện và đã sửa

| # | SCR | Lỗi | Sửa | Kiểm chứng |
|---|---|---|---|---|
| 1 | SCR-NV-05 | Số lượng nguồn Mượn trực tiếp là ô nhập thường, thiếu CMP-10 (nút giảm/tăng, vô hiệu ở mức tối thiểu/tối đa) | Thêm `shared/components/QuantityStepper.tsx` và biểu tượng `add`, `remove` (DS Phụ lục A); NV-05 dùng bộ chọn với tối thiểu 1, tối đa `soLuongKhaDung`; kiểm tra giới hạn vẫn báo ở `FormField` | `QuantityStepper.test.tsx`; test NV-05 hiện có vẫn xanh; trên API thật ô giá trị rộng 56 px, nút tăng vô hiệu khi khả dụng = 1 |
| 2 | SCR-NV-11 | Không có nút Làm mới (UI-Screens 3.1) | Thêm nút Làm mới cạnh tiêu đề, vô hiệu khi đang tải | `ThuPhat.test.tsx` "nút Làm mới tải lại danh sách biên bản" |
| 3 | SCR-NV-11 | Ở 1280 px bảng rộng 1033 px trong khung 966 px, cột Thao tác bị khuất sau thanh cuộn | Cho cột Ngày lập và Nộp lúc xuống dòng giữa ngày và giờ | Đo lại trên API thật: 966/966 |

---

## 6. Việc còn OPEN

| Việc | Cần ai |
|---|---|
| Smoke SCR-QT-01..12 trên API thật (cần mật khẩu tài khoản QT thử, không lưu trong repo) | Thịnh, Long cung cấp tài khoản |
| Gate API thật SCR-QT-10, 11, 12 (ghi dữ liệu thanh lý/điều chỉnh không hoàn tác được, cần đồng ý trước) | Thịnh |
| Chạy lại luồng ghi NV-05 Kiểm tra nguồn → NV-07, NV-08 → NV-10 trên bản RC | D30-T / UAT D31–D34 |
| Đồng bộ `frontend/web/openapi/openapi.yaml` với `backend/docs/04-api/openapi.yaml` (đang lệch) | D30-T |
