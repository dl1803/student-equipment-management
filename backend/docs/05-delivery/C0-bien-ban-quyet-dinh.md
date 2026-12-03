# C0 — Biên bản quyết định (D02-K)

Ngày họp: ____ · Người ghi: Đinh Nhật Khôi · Người tham dự: ____

## G1 — SV trên thẻ và nguồn

| Mục | Nội dung |
|---|---|
| Câu hỏi | Khi SV trên thẻ khác SV của nguồn giao thì xử lý thế nào? Ghi danh tính cuối, lỗi, cách xóa ngữ cảnh, dữ liệu gửi khi lập phiếu |
| Nguồn/mục | Kế hoạch G1; API-Notes (`GET /quay/sinh-vien/the/{maThe}`); ĐX-API-08; sổ C0 dòng G1 |
| Phương án | Dừng · Quét lại · Đổi nguồn · Phương án khác do nhóm duyệt |
| Người quyết định | Khôi cùng Vương, Thịnh; nhóm quyết định nghiệp vụ |
| Ngày/trạng thái | 2026-12-03 · **ĐÃ CHỐT (Phương án A)** |
| Quyết định | Chốt Phương án A (D08-V mục 8 & D09-V mục 3): dừng khi SV trên thẻ khác SV của nguồn giao; BE không nhận thông tin thẻ khi lập phiếu (lấy SV từ nguồn YC/DK hoặc `maSV` trực tiếp); FE thực hiện đối chiếu thẻ |
| Thay đổi API/DB/UI | Không đổi API/DB (`GET /quay/sinh-vien/the/{maThe}` giữ nguyên); FE kiểm tra đối chiếu SV trên thẻ trước khi lập phiếu |
| Dữ liệu thử và kết quả mong đợi | SV trên thẻ khớp nguồn → cho lập phiếu; khác SV → FE chặn, không gửi lập phiếu |
| Công việc bị ảnh hưởng | Kiểm nguồn/lập phiếu giao thật và UAT tương ứng (D08-V, D09-V, D20-V, D14-T, D16-T) |
| Kiểm thử | Đã kiểm trong D08-V, D09-V, D20-V |
| Ghi chú rà soát (D13-K) | Đã xác nhận chốt phương án A ngày 2026-12-03 (đóng phần chờ xác nhận ở K-58) |

## G2 — Lượng giao và giữ chỗ

| Mục | Nội dung |
|---|---|
| Câu hỏi | Mỗi loại phải giao đủ hay cho phép giao một phần? Xử lý thiếu/thừa/sai loại/trùng mã; tiêu thụ giữ chỗ, lượng dư, trạng thái YC/DK, giao lại |
| Nguồn/mục | Kế hoạch G2; sổ C0 dòng G2 |
| Phương án | Giao đủ (exact-match) · Cho phép một phần (partial) · Khác — kèm bảng đầu vào → kết quả |
| Người quyết định | Vương chủ trì nghiệp vụ, Khôi ghi quyết định |
| Ngày/trạng thái | 2026-12-03 · **ĐÃ CHỐT (Phương án A — exact-match)** |
| Quyết định / Thay đổi / Dữ liệu thử / Kiểm thử | Chốt Phương án A (D09-V mục 3): giao đủ đúng số lượng mỗi loại của nguồn, không giao một phần; mỗi nguồn tối đa 1 phiếu (giữ nguyên DDL); thiếu/thừa hoặc trùng mã thiết bị → `400 DU_LIEU_KHONG_HOP_LE`; sai loại → `422 THIET_BI_SAI_LOAI`; không tìm thấy → `404 KHONG_TIM_THAY`. Đã kiểm trong D09-V, D20-V |
| Công việc bị ảnh hưởng | Giao dịch giao thật (D09-V, D20-V, D15-T) |
| Ghi chú rà soát (D13-K) | Đã xác nhận chốt phương án A (exact-match) ngày 2026-12-03 (đóng phần chờ xác nhận ở K-58) |

## G3 — Tìm lại hồ sơ bảo trì mở sau khi tải lại

| Mục | Nội dung |
|---|---|
| Câu hỏi | Cách tìm lại hồ sơ mở/`maBaoTri` sau tải lại. Nếu cần GET mới: đường dẫn, DTO, quyền, lỗi |
| Dữ kiện đã xác minh | `openapi.yaml` hiện có `POST /quay/bao-tri`, `POST /quay/bao-tri/{ma}/hoan-thanh`, `GET /quay/bao-tri/den-han`, `GET /quay/bao-tri/cho-tiep-nhan-sua-chua`. `maBaoTri` chỉ xuất hiện trong phản hồi `POST /quay/bao-tri` (schema `BaoTriSuaChua`) và trong `ThietBiChoQuyetDinhThanhLy` (sau hoàn thành). Danh sách `cho-tiep-nhan-sua-chua` là thiết bị **chưa có** bản ghi mở. Chưa có GET nào trả bản ghi mở của một thiết bị |
| Phương án | Thêm GET mới (nhóm chốt đường dẫn/DTO/quyền/lỗi) · Giải pháp khác không cần API mới và không lưu bền dữ liệu nghiệp vụ ở client (trái FA) |
| Người quyết định | Lợi, Khôi, Thịnh |
| Ngày/trạng thái | OPEN |
| Quyết định / Thay đổi / Dữ liệu thử / Kiểm thử | (điền sau họp) |
| Công việc bị ảnh hưởng | D13-N, D14-N, D15-N, D24-N, D24-T. UC-11 chưa trọn vẹn khi chưa có giải pháp được kiểm |

## G4 — Outbox khi tiến trình dừng

| Mục | Nội dung |
|---|---|
| Câu hỏi | Phục hồi `DANG_GUI` bị bỏ dở; thời hạn giữ quyền xử lý/claim/retry; khả năng gửi lặp; thay đổi schema nếu cần |
| Nguồn/mục | Kế hoạch G4; KT 10.2; CV 13.2; DDL `thong_bao.thong_bao`; sổ C0 dòng G4 |
| Phương án | Một giao dịch cho cả lần chạy · Chiếm từng dòng và commit ngay kèm phục hồi theo hạn · Khác |
| Người quyết định | Khôi; Vương review giao dịch |
| Ngày/trạng thái | 2026-11-22 · ĐÃ CHỐT (K-39); Vương review và hoàn thiện trong PR D10-K |
| Quyết định | Chiếm từng dòng bằng UPDATE có điều kiện và commit ngay; gửi ngoài giao dịch; ghi kết quả bằng UPDATE có điều kiện; bao bọc đọc địa chỉ trong try-catch chống sập batch; bổ sung COALESCE và ELSE trong điều kiện chọn retry; hạn giữ quyền xử lý 5 phút (≥ 10 lần timeout 30 giây của HttpClient); đầu mỗi lần chạy phục hồi `DANG_GUI` quá hạn về `LOI` (hoặc `LOI_VINH_VIEN` khi đã đủ 5 lần, lần thử bỏ dở vẫn được tính); chấp nhận gửi lặp, tối đa 1 dòng đang gửi mỗi sự cố |
| Thay đổi API/DB/UI | Không đổi API, không đổi schema. `ix_tb_gui_cho` không phủ `DANG_GUI`: kiểm bằng EXPLAIN ở D24-K/D25-N, chỉ xử lý nếu có số đo |
| Dữ liệu thử và kết quả mong đợi | Dòng `DANG_GUI` quá hạn → `LOI` rồi gửi lại đúng lịch; `DANG_GUI` còn hạn giữ nguyên; `DANG_GUI` đủ 5 lần → `LOI_VINH_VIEN`; hai lần chạy song song không gửi lặp |
| Công việc bị ảnh hưởng | D10-K (J7), D12-K (đặt `Scheduler__Bat`), D20-K (email thật), D24-K (dừng tiến trình, hai instance, độ trễ) |
| Kiểm thử | `GuiEmailJobTests` (D10-K); dừng tiến trình thật và hai instance thật ở D24-K |

## G5 — Migration chung

| Mục | Nội dung |
|---|---|
| Câu hỏi | Một model/snapshot và một thứ tự migration cho `AppDbContext`; module gửi cấu hình/phần thay đổi riêng; chứng minh tạo mới và nâng cấp |
| Nguồn/mục | Kế hoạch G5; KT 16.4, CV 18.1 (không chạy migration lúc khởi động, dùng bundle); CV 18.3 (mỗi thay đổi lược đồ kèm migration cùng PR, không sửa migration đã vào `develop`/`main`); ĐX-KT-08 (một `AppDbContext`) |
| Điểm tài liệu chưa nhất quán | KT 5.7 và CV 7.4: "mỗi module có thư mục migration riêng, cùng áp dụng vào một CSDL" ≠ yêu cầu một model/snapshot/thứ tự của G5 |
| Phương án | Nhóm chọn cách nhất quán hai điều trên, rồi sửa đồng bộ KT 5.7/CV 7.4 hoặc G5 |
| Người quyết định | Khôi tích hợp; Vương, Lợi gửi phần module |
| Ngày/trạng thái | OPEN |
| Quyết định / Thay đổi / Dữ liệu thử / Kiểm thử | (điền sau họp) |
| Công việc bị ảnh hưởng | Nghiệm thu DB/migration (D12-N, D27-K). Vẫn làm kiểm đơn vị hoặc qua cổng giả |

## G7 — Baseline và môi trường

| Mục | Nội dung |
|---|---|
| Câu hỏi | Duyệt 13 FR nháp (FR-30…FR-41, FR-43 theo sổ C0) và NFR-07/08/09 theo ĐX-07 (SRS); giờ quầy thực tế; thông tin truy cập/hạn mức; CORS; giới hạn tần suất auth; phân biệt seed demo |
| Nguồn/mục | Kế hoạch G7; SRS ĐX-07; sổ C0 dòng G7 |
| Người quyết định | Khôi và toàn nhóm; người quản môi trường cung cấp giá trị |
| Hạn | Baseline D02; dev/test D05; giờ quầy trước vận hành |
| Ngày/trạng thái | 2026-12-03 · **ĐÃ CHỐT baseline & giờ quầy** (thông tin môi trường prod điền khi triển khai Render) |
| Giá trị cung cấp (chỉ điền khi **có người thật sự cung cấp**) | Giờ quầy: **07:00–17:00 (giờ Việt Nam)** · Baseline 13 FR nháp & NFR-07/08/09: **Đã duyệt theo ĐX-07** · Truy cập/hạn mức: điền khi deploy prod · CORS: cấu hình qua `Cors__AllowedOrigins` (K-17) · Giới hạn tần suất auth: cấu hình qua `RateLimitAuth__*` (K-17) · Môi trường test (K-1): dùng chung Supabase #1 theo K-53 |
| Lưu ý | Giờ quầy chính thức `07:00–17:00` khớp seed chuẩn đang dùng ở D20-V |
| Công việc bị ảnh hưởng | Nghiệm thu NFR; giờ quầy chặn lập phiếu giao khi chưa cấu hình |

