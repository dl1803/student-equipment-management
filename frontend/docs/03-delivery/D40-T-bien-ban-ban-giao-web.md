# D40-T — Biên bản bàn giao và xác nhận tiêu chí hoàn thành: web NV/QT và shared

Cập nhật: 25/12/2026 · Người bàn giao: Nguyễn Huỳnh Quốc Thịnh · Người nhận: **chưa chỉ định**

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D40-T; Design-System 12; FA 3.5, 3.11, 4.14; FC 9–11; [D38-T bằng chứng](D38-T-bang-chung-va-loi-da-biet.md), [D38-T hướng dẫn](D38-T-huong-dan-web-nv-qt.md), [D39-T](D39-T-clean-build-va-dien-tap-web.md), [D40-K](../../../backend/docs/05-delivery/D40-K-ban-giao-backend-va-ghi-chu-phat-hanh.md).

Quy ước: **Đạt** chỉ khi có bằng chứng chạy. Bằng chứng có trước giao diện mới (ĐX-DS-19, PR #232) được ghi rõ, không tính là đã kiểm trên bản bàn giao. Tài liệu không chứa mật khẩu, token hay chuỗi kết nối.

**Kết luận 25/12/2026:** bản dựng web tái lập được và kiểm tra tự động đạt. **Chưa đủ điều kiện nghiệm thu production**, vì web trên Vercel vẫn là bản cũ (K38T-01) và chưa có người nhận xác nhận. Người bàn giao đã chạy một luồng NV từ dữ liệu mới và kiểm các màn QT trên bản này (mục 3).

---

## 1. Gói bàn giao

| Hạng mục | Giá trị hoặc vị trí |
|---|---|
| Mã nguồn | `origin/develop` `fe9c19b`, gồm giao diện web mới (PR #232) |
| Thư mục web | `frontend/web/` |
| Hợp đồng API | `frontend/web/openapi/openapi.yaml`, 89 `operationId`, trùng `backend/docs/04-api/openapi.yaml` sau chuẩn hóa LF |
| Phiên bản | Node.js đã kiểm 26.13.1 (tối thiểu 20.9); `next` 16.4.3; `react` 19.3.0; khóa bằng `package-lock.json` |
| Cấu hình mẫu | `frontend/web/.env.example`; một biến công khai `NEXT_PUBLIC_API_BASE_URL`, đổi giá trị phải build lại |
| `BUILD_ID` | `CeBnUqrJPKxVBaOzuZpUI` |
| Artefact cục bộ | `web-fe9c19b-local.tgz`, 3 626 733 byte, SHA-256 `4590d1d209743e827da525182272f6be23c553714b8c02d26c9e473da7cfc592`. Trỏ API `http://localhost:5283`, **không dùng cho production**. Lưu ngoài repo trên máy Thịnh |
| Hướng dẫn cài đặt, sử dụng NV và QT | [D38-T hướng dẫn](D38-T-huong-dan-web-nv-qt.md). Quy trình và nhãn thao tác không đổi; phần nhìn theo ĐX-DS-19 |
| Hướng dẫn QT-05…09 | [D38-L](D38-L-huong-dan-android-qt05-09.md) (Long) |
| Ma trận nguồn → việc → kiểm thử | [D38-T bằng chứng](D38-T-bang-chung-va-loi-da-biet.md) mục 4; trạng thái mới ở mục 4 dưới đây |
| Thiết kế | [Design-System](../01-design/Design-System.md) (ĐX-DS-17…19 cho web), [UI-Screens](../01-design/UI-Screens.md), [Wireframes](../01-design/Wireframes.md) |

Artefact này thay cho `web-3bb848c-local.tgz` của D39-T (giao diện cũ).

---

## 2. Dựng sạch (25/12, worktree mới từ `fe9c19b`)

| Bước (thư mục `frontend/web`) | Kết quả |
|---|---|
| `npm ci` | Đạt |
| `npm run gen:api` | Đạt, `schema.d.ts` không lệch |
| `npm run format:check`, `lint`, `typecheck` | Đạt |
| `npx vitest run` (2 phân đoạn) | 71 tệp, **891/891** đạt |
| `npm run build` | Lần 1 dừng `SecurityFatalError` (B-01). Lần 2 giữ `.next` thì đạt, 30 trang tĩnh |
| `npm audit --omit=dev` | 2 mức moderate, đều từ `next`; bản sửa 16.5.3 |
| Bí mật | Chỉ `.env.example` được theo dõi; gói tĩnh không có địa chỉ hay khóa Supabase |

---

## 3. Smoke trên bản bàn giao

`next start` cổng 3000 với bản dựng mục 2; backend cục bộ cổng 5283, CSDL Supabase dự án kiểm thử.

| Mã | Nội dung | Kết quả 25/12 |
|---|---|---|
| B-S01 | Mở `/dang-nhap`: đúng giao diện mới, phông Inter và Be Vietnam Pro nạp được | Đạt |
| B-S02 | Chưa đăng nhập mà mở `/nv/phieu-yeu-cau`, `/qt/bao-cao` | Đạt, đều về `/dang-nhap` |
| B-S03 | Đăng nhập bằng tài khoản không tồn tại | Đạt: preflight `204`, API `401`, web báo "Thông tin đăng nhập không đúng", ô mật khẩu được xóa |
| B-S04 | Không dùng `localStorage`, cookie (đo ở trang đăng nhập) | Đạt, cả hai rỗng |
| B-S05 | NV `nvthu01`: Giao → Trả từ dữ liệu mới. SV thử `24520001`, nguồn Mượn trực tiếp, thiết bị `D39T-MC-01` → **`PM-261225-002424`** (15:53, hẹn trả 17:00) → trả Nguyên vẹn 15:54, phiếu Đã trả, thiết bị Sẵn sàng. Hai hộp xác nhận nêu đúng sinh viên, thiết bị, hệ quả | Đạt. **Chưa có người nhận cùng chạy** |
| B-S06 | QT `admin-e2e-d04k`: mở đủ 12 màn ở menu; Tham số hệ thống chỉ xem, không lưu; Báo cáo "Tình trạng thiết bị trong kho": Xem, Xuất CSV, Xuất Excel | Đạt, ba yêu cầu báo cáo `200`. Chưa mở tệp đã tải để đối chiếu nội dung. **Chưa có người nhận cùng chạy** |
| B-S07 | Bề rộng: 8 màn ở menu NV và 12 màn ở menu QT, ở 1024 và 1280 | Đạt, trang không cuộn ngang, không có thông báo lỗi |

Bốn luồng UF-E2E-01…04 (trừ thanh lý) đã đạt ngày 22/12 trên `3bb848c`, giao diện cũ (D39-T mục 4). PR #232 chỉ đổi phần nhìn và test tự động đạt, nên các luồng còn lại chưa chạy lại trên giao diện mới.

### Production

| Kiểm tra 25/12 | Kết quả |
|---|---|
| API Render `/health` | `200` |
| CORS từ `https://quan-ly-muon-tra-web.vercel.app` | `204`, đúng nguồn |
| Web Vercel `/dang-nhap` | `200` nhưng `Age: 1560346` (khoảng 18 ngày): **vẫn là bản cũ** (K38T-01) |
| Đăng nhập và một luồng trên production | **Bị chặn** bởi K38T-01 |

---

## 4. Đối chiếu tiêu chí hoàn thành

| Tiêu chí | Trạng thái | Bằng chứng và phần còn thiếu |
|---|---|---|
| 23 màn web của Thịnh có tuyến, không có tuyến ngoài giai đoạn 1 | Đạt | `banDoTuyen.test.ts` |
| Bộ lệnh kiểm chứng trước PR | Đạt | Mục 2 |
| UF-E2E-01, 02, 03 | Đạt trên giao diện cũ | D39-T mục 4. Trên giao diện mới mới chạy Giao trực tiếp → Trả nguyên vẹn (B-S05) |
| UF-E2E-04 | Đạt một phần, trên giao diện cũ | Sửa chữa → Sẵn sàng đạt; lập quyết định thanh lý chưa chạy (U34T-10) |
| Phiên và lưu trữ (FA 3.5) | Đạt | Test phiên, B-S04 |
| Chưa rõ kết quả, chống gửi trùng (FA 3.11) | Đạt bằng test | Chưa tái hiện mất mạng thật sau khi gửi |
| TC-01 chỉ dùng token | Đạt | Rà mã D35-T; PR #232 đã qua review |
| TC-02 tương phản | Đạt một phần | Cặp màu mới đã tính lại theo WCAG (Design-System 5.4), chưa đo trên từng màn; QT chưa đo |
| TC-03 mã trạng thái lạ | Đạt | `StatusBadge.test.tsx` |
| TC-04 thang xám | Đạt trên giao diện cũ | Cần xem lại với màu mới |
| TC-07 từ 1024 px không cuộn ngang | Đạt với 20 màn ở menu | B-S07, trình duyệt nhân Chromium. Các bước con của Giao, Trả chưa đo ở 1024. Edge, Firefox, Safari chưa chạy |
| TC-08 bàn phím | Đạt NV trên giao diện cũ | QT chưa chạy, trừ hộp hủy biên bản |
| TC-09 hộp xác nhận | Đạt | UAT D31–D35. Ghi hoàn thành bảo trì không có hộp xác nhận, chờ quyết định (O-D34T-01) |
| TC-10 trạng thái vùng dữ liệu | Đạt một phần | Chưa kiểm mạng chậm, mất mạng, lỗi 500 trên bản thật |
| TC-11, TC-12 | Đạt | UAT; PR #232 không đổi định dạng và lý do vô hiệu |
| TC-13 đính ảnh | **Chưa chạy** | Chưa đính ảnh thật ở NV-09 |
| TC-14 chữ có dấu | Đạt | Phông mới hiển thị đúng ở các màn đã chụp trong B-S01, B-S05, B-S06 |
| TC-15 giảm chuyển động | Đạt rà mã | Chưa bật cài đặt hệ điều hành để kiểm |
| Production dùng được | **Chưa đạt** | K38T-01 |
| Người nhận xác nhận | **Chưa đạt** | Mục 6 |

TC-05, TC-06 thuộc Android (D40-L).

---

## 5. Lỗi, hạn chế và quyết định còn mở

| ID | Mức | Nội dung và ảnh hưởng | Người xử lý | Hướng xử lý |
|---|---|---|---|---|
| K38T-01 | Cao | Vercel phục vụ bản cũ; người dùng gặp lại lỗi đã sửa | Thịnh | Triển khai lại từ mã đã gồm `fe9c19b`, với `NEXT_PUBLIC_API_BASE_URL` trỏ API Render; sau đó đăng nhập và chạy một luồng. Xem nhánh Production của dự án Vercel trước: `main` hiện là `b7e561f`, chưa có giao diện mới |
| B-01 | Trung bình | `next` 16.4.3 có cảnh báo bảo mật moderate và có thể chặn build tự động, kể cả trên Vercel | Nhóm chọn, Thịnh làm | Nâng 16.5.3 ở PR riêng, chạy lại mục 2 |
| G3 | Trung bình | NV-14 chưa dùng `GET /quay/bao-tri/dang-mo`; tải lại trang thì mất bản ghi bảo trì đang mở | Thịnh | PR riêng sau bàn giao. Tạm thời ghi hoàn thành trước khi tải lại trang |
| D40T-01 | Trung bình | Chưa chạy lại trên giao diện mới: duyệt phiếu, danh sách chờ, hư hỏng và nộp phạt, bảo trì | Thịnh và người nhận | Chạy khi bàn giao, theo D39-T mục 4 |
| D40T-02 | Thấp | NV-06 ở 1280: cột "Vị trí lấy hàng" hẹp, chữ xuống tới 6 dòng; vẫn đọc và thao tác được | Thịnh | Chỉnh bề rộng cột ở PR riêng |
| CI web | Thấp | Chưa có workflow GitHub cho `frontend/web`; kiểm tra phải chạy tay | Nhóm quyết | Thêm workflow chạy các lệnh ở mục 2 |
| O-D34T-01 | Thấp | Ghi hoàn thành bảo trì không có bước xác nhận; có thể bấm nhầm | Long quyết | Giữ nguyên tới khi có quyết định |
| O-D33T-01 | Thấp | Chưa kiểm trên web việc tự chuyển Quá hạn khi bật bộ lập lịch | Thịnh, Khôi | Kiểm trên môi trường có bật bộ lập lịch |
| U34T-10 | Thấp | Chưa chạy lập quyết định thanh lý vì không hoàn tác | Nhóm đồng ý trước | Dùng một thiết bị thử |
| TC-02, 04, 07, 08, 10, 13, 15 | Thấp | Phần kiểm giao diện còn thiếu ở mục 4 | Thịnh | Kiểm bổ sung trên bản bàn giao |

Phạm vi và chính sách nghiệp vụ không thay đổi trong D40-T.

---

## 6. Xác nhận bàn giao

Người nhận làm theo [D38-T hướng dẫn](D38-T-huong-dan-web-nv-qt.md) mục 1, sau đó chạy lại B-S05 và B-S06 cùng người bàn giao.

| Nội dung | Kết quả |
|---|---|
| Người nhận | *(điền khi bàn giao)* |
| Ngày giờ | *(điền khi bàn giao)* |
| Cài đặt và mở được web từ hướng dẫn | Chưa xác nhận |
| Luồng NV: mã phiếu mượn, kết quả | Chưa xác nhận |
| Luồng QT: màn đã mở, tệp đã xuất | Chưa xác nhận |
| Kết quả nghiệm thu | Chưa xác nhận |

---

## 7. Đề xuất cập nhật cột Theo dõi

- **Trạng thái:** Chờ review; phần xác nhận của người nhận và production còn mở.
- **PR/build/test evidence:** PR D40-T (tài liệu này); `fe9c19b`: 891/891 test, build đạt ở lần 2, artefact SHA-256 `4590d1d2…a7cfc592`; B-S01…07 đạt (người bàn giao chạy), `PM-261225-002424`; chưa có người nhận xác nhận; K38T-01 còn mở.
