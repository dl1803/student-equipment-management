# D38-T — Phiên bản, bằng chứng theo tiêu chí và lỗi đã biết: web NV/QT và shared

Cập nhật: 19/12/2026 · Người lập: Nguyễn Huỳnh Quốc Thịnh

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D38-T; FA 4.14/5.8; FC 9–10; Design-System 12; D35-T, D36-T, D37-T; D37-K. Hướng dẫn sử dụng đi kèm: [D38-T-huong-dan-web-nv-qt.md](D38-T-huong-dan-web-nv-qt.md).

Quy ước trạng thái: **Đạt** chỉ khi có bằng chứng chạy; ca không chạy ghi **Chưa chạy** hoặc **Bị chặn**, không suy từ test JVM/fixture sang chạy thật.

---

## 1. Phiên bản, build và API URL

| Hạng mục | Giá trị |
|---|---|
| Mã nguồn kiểm | `origin/develop` `9629e71` (đã gồm D36-T PR #215, D37-T PR #216) |
| Hợp đồng API trong mã kiểm | `frontend/web/openapi/openapi.yaml` 88 `operationId`, có `409 DA_DANG_KY_CHO`; **chưa có** `GET /quay/bao-tri/dang-mo` (PR #224 đồng bộ, đang chờ review) |
| `next` / `react` | 16.4.3 / 19.3.0 (khóa bằng `package-lock.json`) |
| Node.js đã kiểm | 26.13.1 (yêu cầu tối thiểu 20.9) |
| Biến cấu hình | Chỉ `NEXT_PUBLIC_API_BASE_URL`; mẫu ở `frontend/web/.env.example` |

| Môi trường | Web | API | Trạng thái kiểm 19/12 |
|---|---|---|---|
| Cục bộ | `http://localhost:3000` (`next build` + `next start`) | `http://localhost:5283` | Build đạt (mục 2). Chưa chạy smoke trên API thật trong D38-T (mục 3) |
| Production | `https://quan-ly-muon-tra-web.vercel.app` | `https://quan-ly-muon-tra-api.onrender.com` | `GET /health` Render `200`. Vercel trả `200` nhưng phản hồi có `Age: 1048419` (≈ 12 ngày) → đang phục vụ bản dựng khoảng 07/12, **chưa có** sửa D31–D37 (K38T-01) |
| API Render | — | Commit `b7e561f2` (D37-K, live 19/12 02:55 UTC) | Đã có `dang-mo` và `409 DA_DANG_KY_CHO` theo D37-K |

---

## 2. Kiểm chứng bản dựng (19/12, `9629e71`)

| Bước | Kết quả |
|---|---|
| `npm run gen:api` | Không làm lệch `schema.d.ts` (`git status` sạch) |
| `npm run format:check` | Đạt |
| `npm run lint` | Đạt |
| `npm run typecheck` | Đạt |
| `npx vitest run` | 71 tệp, **890/890** đạt |
| `npm run build` (xóa `.next` trước) | Lần 1 dừng `SecurityFatalError` (B-01); lần 2 đạt, 30 trang tĩnh |
| `npm audit --omit=dev` | Còn cảnh báo `next` 16.4.3 (B-01) |
| Bí mật trong gói | `.env.local` không được theo dõi; `.env.example` chỉ có URL công khai; hai tài liệu D38-T không chứa mật khẩu, token hay chuỗi kết nối |

---

## 3. Hồi quy phần sửa ngày 36–37

| ID | Màn | Bằng chứng tự động trên `develop` | Bằng chứng chạy thật |
|---|---|---|---|
| D-D36T-01 | Ô kết quả kiểm tra (NV-09) xuống dòng, không tràn | `SegmentedControl.test.tsx` "D-D36T-01…" **Đạt** | R37-01 **Đạt** (D37-T, nhánh trước merge) |
| D-D33T-01 | NV-11 banner cũ biến mất sau ghi nhận nộp | `ThuPhat.test.tsx` "D-D33T-01…" **Đạt** | R37-03 **Đạt** (D37-T) |
| D-D33T-02 | NV-11 Bình thường thì không báo "vẫn bị khóa" | `ThuPhat.test.tsx` "D-D33T-02…" **Đạt** | R37-04 **Đạt** (D37-T) |
| O-D32T-01 | NV-13 banner "đã tải lại" sau khi bảng cập nhật | `DanhSachCho.test.tsx` "O-D32T-01…" **Đạt** | Mới có test; chưa chạy lại U32T-08 trên API thật |
| `DA_DANG_KY_CHO` | Mã lỗi mới, web không gọi API sinh viên | `tsc` đạt với `nhomLoi.ts` đủ `MaLoi` | Không áp dụng web |
| Smoke sau merge | `/dang-nhap`, `/nv`, `/nv/bien-ban`, `/nv/danh-sach-cho`, `/qt/bao-cao` trên `9629e71` | — | **Chưa chạy**: backend cục bộ không khởi động trong phiên D38-T |

---

## 4. Ma trận nguồn → việc → kiểm thử

| Nguồn / tiêu chí | Việc (gói) | Kiểm thử | Trạng thái | Còn thiếu |
|---|---|---|---|---|
| 23 màn web của Thịnh (`banDoTuyen.ts`) | D05–D30 | `banDoTuyen.test.ts`; UAT D31–D34; D35-T mục 2 | Đạt 23/23 (NV-11 Không đạt ở D35-T, sửa D36-T, retest R37-03/04) | — |
| UF-E2E-01 đặt trước, duyệt, giao, trả đúng hạn | D31-T | 12 ca | Đạt 12/12 | O-D31T-01 đo màn trắng trên `next build` |
| UF-E2E-02 hết hàng, chờ FIFO, nhận lượt | D32-T | 15 ca | Đạt 14, Chưa chạy 1 | Hết hạn giữ chỗ (ghi vi phạm cho SV dùng chung) |
| UF-E2E-03 trả trễ, hư hỏng, nộp phạt, mở khóa | D33-T, D36-T, D37-T | 15 ca | Đạt 15 (2 lỗi sửa ở D36, retest R37; U33T-15 chạy ở D37) | O-D33T-01 bộ lập lịch |
| UF-E2E-04 sửa chữa, sẵn sàng, thanh lý | D34-T | 11 ca | Đạt 9, Chưa chạy 2 | U34T-09 (G3), U34T-10 (thanh lý không hoàn tác) |
| TC-01 token | D04–D30 | Rà mã D35-T mục 1 | Đạt | — |
| TC-02 tương phản | D29-T | Đo 8 màn NV | Đạt NV / Chưa chạy QT | Đo màn QT |
| TC-03 mã trạng thái lạ | D06 | `StatusBadge.test.tsx` | Đạt | — |
| TC-04 thang xám | D29-T | Kiểm thủ công | Đạt | — |
| TC-07 ≥ 1024 px | D29-T | Chrome | Đạt Chrome / Chưa chạy Edge, Firefox, Safari | Trình duyệt khác |
| TC-08 bàn phím | D29-T, D35-T | Kiểm thủ công | Đạt NV / Chưa chạy QT (trừ hộp hủy biên bản) | QT |
| TC-09 hộp xác nhận | D31–D35 | UAT | Đạt (trừ O-D34T-01 chờ quyết định) | — |
| TC-10 trạng thái vùng dữ liệu | D29-T, D33-T | Fixture + quan sát thật 401 | Đạt một phần | Mạng chậm, mất mạng, 500 trên bản thật |
| TC-11 định dạng | D29-T | UAT | Đạt | — |
| TC-12 lý do vô hiệu | D29-T | Kiểm thủ công | Đạt | — |
| TC-13 đính ảnh | — | — | Chưa chạy | Đính ảnh thật ở NV-09 |
| TC-14 chữ có dấu | D29-T | UAT | Đạt | — |
| TC-15 giảm chuyển động | D29-T | Rà mã | Đạt rà mã / Chưa chạy cài đặt OS | Bật cài đặt OS |
| FA 3.11 chưa biết kết quả, chống gửi trùng | D08–D30 | Test các màn ghi ("Chưa xác định được kết quả", "Kiểm tra lại") | Đạt (test) | Chưa tái hiện mất mạng thật sau khi gửi |
| FA 3.5 phiên, không `localStorage`/cookie | D04, D29-T | Test phiên; rà mã; D29-T bảo mật | Đạt | — |
| FA 4.14 CORS production | D29-T, K-147 | Preflight + đăng nhập từ Vercel | **Chưa chạy** | Triển khai lại Vercel rồi kiểm (K38T-01) |
| Hướng dẫn D38-T làm theo được | D38-T | Đối chiếu nhãn với mã nguồn `9629e71` | Đạt đối chiếu mã / **Chưa chạy** trên bản dựng với API thật | Đi lại mục 2–4 của hướng dẫn ở D39-T (clean build) |

---

## 5. Lỗi và hạn chế đã biết cho bàn giao

| ID | Mức | Nội dung | Ảnh hưởng người dùng | Cần ai | Trạng thái |
|---|---|---|---|---|---|
| K38T-01 | Cao | Vercel đang phục vụ bản dựng ≈ 07/12, chưa có sửa D31–D37 và hợp đồng mới | Người dùng production gặp lại lỗi đã sửa | Thịnh (chủ Vercel): triển khai lại từ `develop` sau khi #224 merge, kiểm đăng nhập + CORS | Mở |
| B-01 | Trung bình | `next` 16.4.3: 7 advisory moderate; `next build` lần đầu hay dừng `SecurityFatalError` | Build CI/Vercel có thể lỗi ngẫu nhiên | Nhóm chọn 16.4.6 hay 16.5.x | Mở |
| G3 | Trung bình | Hợp đồng đã có `GET /quay/bao-tri/dang-mo` (PR #224 chờ merge) nhưng NV-14 chưa dùng | Tải lại trang Bảo trì mất bản ghi đang mở; dùng **Tải lại danh sách** để thấy thiết bị theo trạng thái | Thịnh, sau khi #224 merge | Mở |
| O-D34T-01 | Thấp | Ghi hoàn thành bảo trì không có bước xác nhận riêng | Có thể bấm nhầm kết quả | Long quyết | Chờ quyết định |
| O-D31T-01 | Thấp | Chưa đo màn trắng sau "Lập phiếu mượn" trên `next build` | Chưa kết luận | Thịnh | Chưa chạy |
| O-D33T-01 | Thấp | Chưa kiểm tự chuyển Quá hạn khi bật bộ lập lịch cục bộ | Chưa có bằng chứng web cho luồng tự động | Thịnh, Khôi | Chưa chạy |
| U34T-10 | Thấp | Chưa chạy QT lập quyết định thanh lý | Chưa có bằng chứng thao tác không hoàn tác | Nhóm đồng ý bỏ một thiết bị thử | Chưa chạy |
| TC-13, TC-10 thật, TC-07/08 trình duyệt khác | Thấp | Xem mục 4 | Phủ kiểm chưa đủ | Thịnh | Chưa chạy |

Không đưa vào bàn giao: chức năng ngoài giai đoạn 1, đổi giao diện lớn (đề xuất nâng cấp phần nhìn chỉ là bản demo thảo luận, chưa áp dụng vào mã).

---

## 6. Đề xuất cập nhật cột Theo dõi

- **Trạng thái:** Xong phần tài liệu; hồi quy tự động đạt; smoke trên API thật và kiểm production chuyển D39-T.
- **PR/build/test evidence:** PR D38-T (tài liệu); `9629e71`: 890/890 test, build lần 2 đạt; PR #224 (hợp đồng `dang-mo`).
