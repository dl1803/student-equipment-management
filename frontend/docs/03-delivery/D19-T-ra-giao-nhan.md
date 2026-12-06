# D19-T — Rà giao nhận và xử lý lỗi không xác định trên web

Ngày rà: 03/12/2026. Người rà: Thịnh. Phạm vi: SCR-NV-04 đến SCR-NV-09 (giao thiết bị, nhận trả).
Môi trường thật: backend local (`api-d12t`), CSDL test Supabase `mpmm…`, tài khoản NV `nvthu01`, SV `24520001`.

## 1. Lỗi đã sửa trong lần rà

| Lỗi | Tái hiện | Sửa | Test |
|---|---|---|---|
| Phản hồi lập phiếu đến muộn sau khi NV đã rời bước 3 vẫn kéo NV sang bước 4 (callback của `useMutation` chạy cả khi màn hình đã gỡ) | Bấm Lập phiếu, mạng chậm, bấm bước khác trên thanh tiến trình | `LapPhieuMuon` vẫn ghi phiếu vào ngữ cảnh (không lập trùng) nhưng chỉ `router.push` bước 4 khi còn gắn; áp cho cả "Mở phiếu" sau mất phản hồi | `GiaoThietBiLapPhieu.test.tsx` "rời bước 3 khi đang chờ phản hồi…" |
| Bước 1 trống trơn khi ngữ cảnh đã có phiếu mà NV đang ở bước 1 (hệ quả của lỗi trên) | Như trên, NV đang ở bước 1 khi phản hồi về | Bước 1 hiển thị "Đã lập phiếu mượn …" với Xem phiếu (→ bước 4) và Giao cho sinh viên khác (đặt lại) | `GiaoThietBiLapPhieu.test.tsx`, `GiaoThietBi.test.tsx` |

## 2. Bằng chứng theo màn hình

| Màn hình | Đã kiểm | Cách kiểm | Trạng thái |
|---|---|---|---|
| SCR-NV-04 | Quét thẻ, 404 giữ mã và chọn toàn bộ, tiêu điểm liên tiếp ở ô mã, quay lại giữ hồ sơ | Unit test + API thật (PR #80) | Đạt |
| SCR-NV-05 | Ba biến thể kiểm tra nguồn; E2 `GIU_CHO_HET_HAN` trả 200 `hopLe=false` | Unit test; API thật với phiếu giữ chỗ hết hạn (PR #86) | Đạt |
| SCR-NV-05 G1 | SV nguồn khác thẻ → khóa Tiếp tục | Unit test; chưa có dữ liệu thật | **Gate OPEN (G1 chưa quyết định)** |
| SCR-NV-06 | Kiểm tra mã (422 không sẵn sàng/sai loại, 404, trùng bản nháp), mô tả bắt buộc, ảnh `BAN_DAU` dở chặn lập phiếu | Unit test + API thật (PR #90) | Đạt |
| SCR-NV-06 G2 | Hiển thị số nguồn/số đã thêm, không tự chặn hay cho giao thiếu/thừa | Unit test | **Gate OPEN (G2 chưa quyết định)** |
| SCR-NV-06 lập phiếu | Hộp xác nhận, bấm đúp một POST, lỗi 409/422 giữ bản nháp, mất phản hồi khóa tới khi kiểm tra phiếu của SV, phản hồi đến muộn sau khi đổi tuyến | Unit test; API thật tới bước POST | Đạt (unit) |
| SCR-NV-06 lập phiếu thành công trên API thật | POST trả 422 `GIAO_SAU_GIO_DONG_CUA` cả lúc 17h (30/11) và 14:30 (03/12) | Backend so `VnTime.GioLich(gioGiao) >= gioDongCua` (đúng giờ VN) ⇒ **giờ đóng cửa quầy trên CSDL test đang cấu hình sớm hơn 14:30** | **Bị chặn: cần QT kiểm tra/đặt giờ quầy (SCR-QT-08)** |
| SCR-NV-07 | `maSV` lấy từ phiếu; họ tên chỉ ghép khi khớp nguồn | Unit test | Đạt (unit); chờ phiếu thật |
| SCR-NV-08 | Tra theo mã (422 không thuộc phiếu với `TEST-LAP-003`), tìm theo SV một `trangThai` mỗi lần | Unit test + API thật (PR #96) | Đạt |
| SCR-NV-09 | Chỉ nhận thiết bị của phiếu; 4 kết quả; Hư hỏng/Thiếu bắt buộc mô tả và khung phạt; Mất không ảnh; 409 tải lại phiếu; mất phản hồi khóa tới khi tải lại | Unit test (PR #102) | Đạt (unit); **nhận trả từng phần thật chờ phiếu Đang mượn** |
| Ảnh | Ảnh đang tải/lỗi chưa gỡ chặn gửi (`AnhUploader.coTheGui`); URL ký hết hạn tải lại chi tiết đúng một lần (`AnhGallery`) | Unit test (`AnhUploader.test`, `AnhGallery.test`, `banNhapThietBi`, `ketQuaTra`) | Đạt (unit) |

## 3. Việc còn mở

1. Nhờ QT (hoặc bên backend) kiểm tra giờ mở/đóng cửa quầy trên CSDL test; sau đó chạy lại: lập phiếu Mượn trực tiếp `TEST-LAP-001` → SCR-NV-07 đối chiếu mã/tên SV → nhận trả Nguyên vẹn (thiết bị về Sẵn sàng) và một lần trả từng phần.
2. Nguồn Phiếu yêu cầu và Danh sách chờ cần dữ liệu còn giữ chỗ trên CSDL test.
3. G1, G2 giữ gate OPEN cho tới khi nhóm có quyết định.
