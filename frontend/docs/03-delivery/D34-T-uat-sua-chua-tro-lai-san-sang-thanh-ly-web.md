# D34-T — UAT sửa chữa, trở lại sẵn sàng và thanh lý — phía web

Cập nhật: 14/12/2026 · Người lập: Thịnh (FE web)

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D34-T; UF-E2E-04 (`User-Flows.md`); `UI-Screens.md` SCR-NV-14 (mục 6.14, ĐX-UI-11), SCR-QT-11, SCR-QT-12; `D30-T-dong-ban-web-rc30.md` mục 5 (G3) và mục 7 (U34-W1…W3). Bằng chứng thô (JSON API) ở `%TEMP%\d34t`, ngoài repo.

Quy ước kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn · Chưa kết luận**. Mọi dòng **Đạt** là quan sát thật trên web và API, không dùng fixture hay mock, không sửa seed.

**Kết luận: 8 ca U34T-01…08 Đạt (U34T-07 chỉ kiểm giao diện), nhánh sửa chữa → Sẵn sàng (U34-W1) chạy trọn. Nhánh thanh lý chỉ kiểm được giao diện phía NV (không gửi); lập quyết định thanh lý (U34-W2) và báo cáo (U34-W3) Bị chặn vì chưa có mật khẩu tài khoản QT thử nghiệm. G3 vẫn là hạn chế thật: hợp đồng chưa có `GET /quay/bao-tri/dang-mo`.** Không phát hiện lỗi chức năng web; có 3 quan sát (mục 5).

---

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh / commit | `test/web-uat-d34t` trên `origin/develop` `3196173` |
| Web | `next dev` cục bộ `http://localhost:3000`, khung nhìn 1440 × 900 |
| Backend | Cục bộ `http://localhost:5283`, cùng commit |
| CSDL | Supabase môi trường test (`mpmm…`), dùng chung với nhóm |
| Ngày chạy | 14/12/2026, 19:16–20:00 |
| Vai trò NV | Web RC30, tài khoản `nvthu01` (Phòng Thiết bị A) |
| Vai trò SV đối ứng | API SV (`24520001`) để đọc khả dụng, cùng endpoint Android RC30 dùng |
| Vai trò QT | Không có (chưa có mật khẩu tài khoản QT thử nghiệm) |
| Thiết bị | `TEST-LAP-002` (Laptop thử 002), vào bảo trì từ ca hư hỏng D33-T (`PM-261213-001495`) |

---

## 2. Chứng từ và dòng thời gian

| Mốc | Giờ VN | Ghi chú |
|---|---|---|
| Nền U34T-01 | 19:16 | Chờ tiếp nhận sửa chữa: `TEST-LAP-001` (`PM-261209-001269`), `TEST-LAP-002` (`PM-261213-001495`). Đến hạn bảo trì: `TEST-LAP-003` (`DANG_DUOC_MUON`, đến hạn 04/07/2026). Laptop phòng A khả dụng `0` |
| Web tiếp nhận sửa chữa `TEST-LAP-002` | 19:56 | `POST /quay/bao-tri` `201`; bản ghi `01a274a0-5c3a-7670-9e0e-0a1d2912e959`, loại Sửa chữa |
| Web ghi hoàn thành với ngày 19:00 (sớm hơn lúc lập) | 19:57 | `POST …/hoan-thanh` `400` `DU_LIEU_KHONG_HOP_LE`, không ghi dữ liệu |
| Web ghi hoàn thành, Đưa về Sẵn sàng, ngày 19:57 | 19:58 | Thành công; Laptop khả dụng `0→1`; danh sách chờ trống nên không giữ chỗ |

---

## 3. Bảng ca U34T-01…U34T-11

| Ca | Màn hình / cách | Expected | Actual | Đối chiếu API | Kết quả |
|---|---|---|---|---|---|
| U34T-01 | API NV, SV | Ghi nền | Như mục 2 | `U34T-01_*.json` | Đạt |
| U34T-02 | Web SCR-NV-14, tab Đến hạn bảo trì | Dòng Đang được mượn không có nút, ghi "Lập lịch sau khi thiết bị được trả" (A2) | `TEST-LAP-003 · Laptop thử 003`, Laptop, Phòng Thiết bị A, `Đang được mượn`, 04/07/2026, chữ "Lập lịch sau khi thiết bị được trả", không có nút | Khớp `U34T-01_den_han.json` | Đạt |
| U34T-03 | Web SCR-NV-14, tab Chờ tiếp nhận sửa chữa | Bảng đúng thiết bị, phòng, phiếu liên quan; nút ở mọi dòng | 2 dòng `TEST-LAP-001` / `PM-261209-001269`, `TEST-LAP-002` / `PM-261213-001495`, mỗi dòng có "Tiếp nhận sửa chữa" | Khớp `U34T-01_cho_tiep_nhan.json` | Đạt |
| U34T-04 | Web SCR-NV-14, tiếp nhận `TEST-LAP-002` | Hộp xác nhận nêu thiết bị, loại, phiếu, hệ quả; thành công hiện bản ghi kèm nút Ghi hoàn thành và cảnh báo G3 | Hộp nêu "Loại thực hiện: Sửa chữa", "Phiếu mượn liên quan: PM-261213-001495", "Thiết bị chuyển Đang bảo trì/sửa chữa, không còn cho mượn cho tới khi ghi hoàn thành." Sau xác nhận: banner thành công; khối "Bản ghi vừa lập" (mã, thiết bị, Sửa chữa, 14/12/2026 19:56) kèm cảnh báo "Hệ thống chưa hỗ trợ tìm lại bản ghi đang thực hiện sau khi tải lại trang…"; dòng `TEST-LAP-002` rời bảng | `POST /quay/bao-tri` `201` | Đạt |
| U34T-05 | Web hộp Ghi hoàn thành, bấm khi trống | Bắt buộc ba trường | "Nhập nội dung thực hiện", "Chọn kết quả", "Nhập ngày hoàn thành"; không gửi yêu cầu | Không có request | Đạt |
| U34T-06 | Web hộp Ghi hoàn thành, ngày 19:00 < lúc lập 19:56 | Máy chủ từ chối, web hiện lỗi, không ghi | Máy chủ trả `400` `DU_LIEU_KHONG_HOP_LE`, detail "Ngày hoàn thành không được sớm hơn ngày lập."; web hiện ở đầu hộp, giữ nguyên dữ liệu đã nhập (xem O-D34T-02) | Thiết bị vẫn chờ hoàn thành | Đạt |
| U34T-07 | Web hộp Ghi hoàn thành, chọn Đề xuất thanh lý | Hệ quả nêu thiết bị giữ Đang bảo trì/sửa chữa và vào danh sách chờ QT quyết định | Khối "Hệ quả": "Thiết bị giữ trạng thái Đang bảo trì/sửa chữa và vào danh sách chờ quản trị viên quyết định thanh lý." **Không gửi** (mục 7) | — | Đạt (chỉ giao diện) |
| U34T-08 | Web hộp Ghi hoàn thành, Đưa về Sẵn sàng | Hệ quả đúng; thiết bị về Sẵn sàng, khả dụng tăng hoặc giữ chỗ cho người chờ | Hệ quả: "Thiết bị về Sẵn sàng. Nếu có sinh viên chờ đúng loại tại phòng, hệ thống giữ chỗ…". Banner "Đã ghi hoàn thành TEST-LAP-002: thiết bị về Sẵn sàng (có người chờ thì đã được giữ chỗ)." Khối bản ghi biến mất | SV tra cứu Laptop phòng A `soLuongKhaDung` `0→1`; danh sách chờ NV `tongSo=0` (không có giữ chỗ); chờ tiếp nhận còn `TEST-LAP-001` (`U34T-04_*.json`) | Đạt |
| U34T-09 | G3: tải lại trang khi còn bản ghi mở | Ghi rõ hạn chế thật | Hợp đồng (`openapi.yaml` web và backend) và mã backend `develop` chưa có `GET /quay/bao-tri/dang-mo`; web cảnh báo trước (U34T-04); Vitest `bao-tri` 14/14 xanh. Không tải lại thật khi đang mở bản ghi (mục 7) | — | Chưa chạy (hạn chế xác nhận bằng hợp đồng) |
| U34T-10 | Web QT SCR-QT-11: lập quyết định thanh lý, thiết bị không trở lại khả dụng | — | Không đăng nhập được QT | — | Bị chặn |
| U34T-11 | Web QT SCR-QT-12: báo cáo kho, bảo trì-thanh lý, xuất xlsx/csv | — | Không đăng nhập được QT | — | Bị chặn |

---

## 4. Khớp với Android

Phía SV chỉ có thay đổi khả dụng: tra cứu Laptop phòng A qua `sv/tra-cuu/thiet-bi/{maLoai}` (endpoint Android RC30 dùng) trả `0` trước và `1` sau khi ghi hoàn thành. Trong phiên này **chưa mở app Android** để chụp màn tra cứu (Chưa chạy).

---

## 5. Lỗi và quan sát

| ID | Ca | Nội dung | Mức | Owner | Kết quả |
|---|---|---|---|---|---|
| — | — | Không phát hiện lỗi chức năng web trong các ca đã chạy | — | — | — |
| O-D34T-01 | U34T-06, U34T-07 | Hộp Ghi hoàn thành không có bước xác nhận thứ hai: hệ quả hiện ngay trong hộp theo kết quả đã chọn, bấm "Ghi hoàn thành" là gửi (theo thiết kế trong `GhiHoanThanhDialog.tsx`). Với "Đề xuất thanh lý" (khó đảo ngược, cần QT xử lý), nhóm nên xác nhận cách này đủ với ĐX-UF-05 hay cần thêm bước xác nhận riêng | Hỏi | Thịnh, Long | Chưa kết luận, đưa gate D35 |
| O-D34T-02 | U34T-06 | Máy chủ trả `400` cho ngày sớm hơn lúc lập **không kèm `errors`**, nên web không gắn được lỗi cạnh trường Ngày hoàn thành như E2 (SCR-NV-14) mà hiện detail ở đầu hộp (đường dự phòng đã ghi từ D24-T). Đề xuất BE trả `errors.ngayHoanThanh` | Nhẹ | Khôi (BE) | Ghi nhận |
| O-D34T-03 | U34T-01 | `TEST-LAP-001` nằm ở Chờ tiếp nhận sửa chữa từ phiếu `PM-261209-001269` (09/12), không thuộc phiên này. Không đụng tới; cần chủ dữ liệu xử lý (sửa xong hoặc đề xuất thanh lý khi có QT) | Ghi chú | Nhóm | — |

---

## 6. Tác động dữ liệu (CSDL test dùng chung)

- Bản ghi bảo trì mới `01a274a0-5c3a-7670-9e0e-0a1d2912e959` (Sửa chữa `TEST-LAP-002`, hoàn thành, Đưa về Sẵn sàng).
- `TEST-LAP-002` về Sẵn sàng → Laptop phòng A khả dụng `1` (trả lại dữ liệu D33-T để lại).
- Không tạo đề xuất thanh lý, không đụng `TEST-LAP-001`. Không đổi cấu hình hay seed; không sửa trực tiếp CSDL.

---

## 7. Giới hạn kiểm chứng

1. **QT bị chặn (U34T-10, U34T-11):** chưa có mật khẩu tài khoản QT thử nghiệm, nên chưa chạy lập quyết định thanh lý, đối chiếu thiết bị không trở lại khả dụng, báo cáo kho/lịch sử và xuất tệp.
2. **Không gửi đề xuất thanh lý:** khi không có QT để lập quyết định, thiết bị đề xuất sẽ kẹt ở Đang bảo trì/sửa chữa vô thời hạn, lấy mất Laptop duy nhất của phòng A khỏi dữ liệu dùng chung. Thiết bị chờ khác (`TEST-LAP-001`) không thuộc phiên này. Chạy khi có QT và nhóm đồng ý dùng một thiết bị cho thanh lý.
3. **G3 tải lại trang (U34T-09):** không thử thật vì bản ghi mở sau khi tải lại không còn cách ghi hoàn thành trên web; muốn thử phải lập bản ghi trên thiết bị khác và để lại dữ liệu dở. Hạn chế được xác nhận bằng hợp đồng: chưa có `bao-tri/dang-mo` (K-142 hẹn D36).
4. Web chạy `next dev` cục bộ, chưa chạy trên `next build` hay Vercel. Không mở app Android. Không truy vấn trực tiếp CSDL.
5. Không có ảnh chụp màn hình (như D31-T mục 7); phần web ghi bằng văn bản đọc từ trang. Bằng chứng JSON: `%TEMP%\d34t` (5 tệp), không chứa token hay mật khẩu.

---

## 8. Đề xuất cập nhật cột Theo dõi

- **Trạng thái D34-T:** Hoàn thành phần NV (8 ca Đạt, trong đó U34T-07 chỉ giao diện; U34T-09 Chưa chạy do G3), phần QT Bị chặn; chờ review. Tổng hợp cho gate D35: O-D34T-01 (cần quyết định), G3 (D36), QT gates (cần mật khẩu), và các lỗi trước đó D-D33T-01, D-D33T-02, O-D31T-01, O-D32T-01.
- **PR/build/test evidence:** nhánh `test/web-uat-d34t`; bản ghi bảo trì `01a274a0-…e959`; `%TEMP%\d34t` (5 tệp JSON); Vitest `bao-tri` 14/14.
