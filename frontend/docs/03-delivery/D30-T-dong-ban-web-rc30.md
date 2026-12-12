# D30-T — Đóng bản web tích hợp và bộ chứng cứ RC30

Cập nhật: 12/12/2026 · Người lập: Thịnh (FE web)

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D30-T; FC 10.2–10.3; FA 4.14–4.15; `D28-T-tich-hop-web-day-du.md`; `D29-T-kiem-tiep-can-cors-bao-mat-web.md`; sổ quyết định `backend/docs/05-delivery/C0-decision-register.md`.

Quy ước kết quả: **Đạt**, **Không đạt**, **Chưa chạy**, **Bị chặn**. **Kết luận RC30 web: CHƯA KÝ HOÀN THÀNH.** Mã đóng được, nhưng còn thiếu bằng chứng live ở mục 4 và mục 6.

---

## 1. Thành phần bản RC30 web

RC30 web là `develop` cộng ba PR web đang chờ review. Ba PR phải được merge theo thứ tự #178 → #179 → PR D30-T. Khi chưa merge, bản kiểm thử độc lập dùng commit gộp cục bộ dưới đây.

| Thành phần | Commit | Nội dung |
|---|---|---|
| `origin/develop` | `81323f8` | Nền chung (backend RC30 #173, Android RC30 #176) |
| PR #178 (D28-T) | `5e1dbf5` | CMP-10 `QuantityStepper`, sửa NV-11 (Làm mới, tràn 1280 px), ma trận 28 màn |
| PR #179 (D29-T) | `efab0e6`, `0e7f8bb` | Trả tiêu điểm khi gỡ hộp thoại, lý do vô hiệu NV-12, biên bản tiếp cận/CORS |
| PR D30-T | `daf9cdf` | Đồng bộ `openapi.yaml`; xử lý `SO_LUONG_KHA_DUNG_THAY_DOI` ở SCR-QT-04 (UF-QT-01 E5) |
| **Commit RC30 kiểm thử** | `aa937cb` (gộp cục bộ ba nhánh trên `daf9cdf`) | Bản đã chạy mục 2 |

### 1.1 Hợp đồng API

| Tệp | SHA-256 |
|---|---|
| `backend/docs/04-api/openapi.yaml` (`develop`) | `70563808355c8f555ee77ef96f2378e5a6616992c97ee5b3b7f0af78ff83973d` |
| `frontend/web/openapi/openapi.yaml` trước đồng bộ | `d7c5f1250c6cd395a3a0233b3a2d741c8b5930860f04efe5343444d6d669300f` |
| `frontend/web/openapi/openapi.yaml` sau đồng bộ | trùng byte với backend (`cmp` không khác) |

Khác biệt duy nhất là mô tả mã `SO_LUONG_KHA_DUNG_THAY_DOI` ở 409 của `PUT /api/v1/quan-tri/thiet-bi/{ma}`. Tài liệu đã sửa trước: User-Flows UF-QT-01 thêm E5; UI-Screens 7.4 thêm cách hiển thị. Mã: `ThietBiNgan` báo `warning` trong ngăn và giữ dữ liệu đang nhập. Test: `ThietBiScreen.test.tsx` "UF-QT-01 E5…".

---

## 2. Chạy sạch từ checkout mới

Checkout mới bằng `git worktree add --detach` tại `aa937cb` (không có `node_modules`, `.next`, `.env.local`). Biến build `NEXT_PUBLIC_API_BASE_URL=https://quan-ly-muon-tra-api.onrender.com`.

Node `v26.13.1`, npm `11.20.0`, Next.js `16.4.3`. Ngày chạy 12/12/2026.

| Lệnh | Kết quả | Số đo |
|---|---|---|
| `npm ci` | Đạt | 465 gói, theo `package-lock.json` |
| `npm run gen:api` | Đạt | `git status` sau khi sinh không có thay đổi: `schema.d.ts` không lệch |
| `npm run format:check` | Đạt | "All matched files use Prettier code style!" |
| `npm run lint` | Đạt | exit 0 |
| `npm run typecheck` | Đạt | exit 0 |
| `npx vitest run` | Đạt | 71 file, **886** test pass |
| `npm run build` | Đạt (lần 2) | Lần 1: dựng đủ 30/30 trang rồi dừng với `SecurityFatalError` (Next.js chặn một lần để nhắc nâng cấp). Lần 2: exit 0, 30/30 trang, `BUILD_ID` `NMX_8cdKf6RF4mUGQhyCY` |
| `npm audit --omit=dev` | **Không đạt** | `next` 16.0.0–16.4.4 có 7 advisory mức *moderate* (GHSA-mfr8-8qww-v76h, GHSA-vc7v-qv4w-wrv8, GHSA-7qx7-33qx-rqx2, GHSA-f3mh-rxg3-f5g2, GHSA-pc58-hwjq-p385, GHSA-rhh4-g77r-r9qj, GHSA-vvgp-ww4w-46vf). Phần lớn liên quan `use cache`, Cache Components, tối ưu ảnh, cookie Edge. Web không dùng `next/image`, cookie hay Route Handler, nhưng có bật `cacheComponents`. Bản sửa: `next` 16.5.1 (mục 6) |

---

## 3. Seed và tài khoản dùng cho UAT

Dữ liệu nằm trên CSDL Supabase môi trường test (chuỗi kết nối đặt bằng `dotnet user-secrets`). Mật khẩu không ghi trong repo; người kiểm lấy từ nhóm.

| Hạng mục | Giá trị |
|---|---|
| NV | `nvthu01` (Nhân viên thử 01), cấp Phòng Thiết bị A · Cơ sở 1 |
| QT | `admin-e2e-d04k` (mật khẩu chưa có trong phiên D30-T) |
| SV | `24520001` (Sinh viên Kiểm thử), Bình thường, 0/2 thiết bị |
| Loại / thiết bị | Laptop (khả dụng 1), Máy chiếu (khả dụng 1); `TEST-LAP-002` đến hạn bảo trì, `TEST-LAP-003` đang mượn |
| Chứng từ có sẵn | `YC-261212-000569` Chờ duyệt (Laptop 1, Máy chiếu 1); biên bản `BB-261209-001015..017` Đã nộp |
| Còn thiếu | Không có loại nào hết hàng (`soLuongKhaDung = 0`) cho UAT D32; không có biên bản Chưa nộp cho UAT D33 (phải tạo trong UAT) |

---

## 4. Smoke web RC30

| Mục | Kết quả | Ghi chú |
|---|---|---|
| Đăng nhập NV + 12 màn NV, CM-02, CM-03 trên API thật (cục bộ) | Đạt | D28-T mục 3 (cùng mã nghiệp vụ, trước khi thêm D30-T) |
| Đăng nhập QT + QT-01..12 | Bị chặn | Thiếu mật khẩu QT thử |
| Web triển khai Vercel production `https://quan-ly-muon-tra-web.vercel.app` | **Không đạt** | API Render chặn CORS origin Vercel (`render.yaml` `Cors__AllowedOrigins: http://localhost:3000`); đã báo Khôi. Bản đang chạy trên Vercel được deploy bằng CLI, không nối Git; chưa có bản RC30 trên Vercel |
| Build/deploy web kiểm thử với API_BASE_URL đúng | Chưa chạy | Triển khai Vercel cần chủ tài khoản thực hiện và phải chờ CORS được sửa |

---

## 5. Trạng thái quyết định G1–G3

| Mã | Trạng thái | Ảnh hưởng web RC30 |
|---|---|---|
| G1 | Đã chốt 03/12 (phương án A) | NV-04/05 dừng khi SV trên thẻ khác SV nguồn; đã cài |
| G2 | Đã chốt 03/12 (exact-match) | NV-06 giao đủ đúng số lượng từng loại; đã cài |
| G3 | Đã chốt 12/12 (K-142): `GET /quay/bao-tri/dang-mo`, làm ở buffer D36 | NV-14 vẫn chỉ ghi hoàn thành cho bản ghi lập trong phiên (ĐX-UI-11). **UC-11 chưa trọn ở RC30** đến D36-T |

---

## 6. Lỗi và việc còn mở

| # | Mức | Việc | Owner |
|---|---|---|---|
| 1 | Chặn | CORS production chặn web Vercel | Khôi |
| 2 | Chặn | Smoke QT-01..12 thật; gate API thật QT-10/11/12 | Thịnh (cần mật khẩu QT) |
| 3 | Cao | Triển khai web RC30 lên Vercel (hoặc nối Vercel với repo) | Thịnh (chủ tài khoản Vercel) |
| 4 | Trung bình | G3 `bao-tri/dang-mo` (D36) | Lợi, Thịnh, Khôi |
| 5 | Trung bình | Nâng `next` 16.4.3 → bản đã vá (16.5.1) theo `npm audit`; chạy lại toàn bộ mục 2 | Thịnh (cần nhóm đồng ý vì đổi phiên bản lúc đóng bản) |
| 6 | Thấp | Edge, Firefox, Safari chưa chạy; TC-10 thật, TC-13, TC-15 cài đặt OS | UAT |
| 7 | Quy trình | PR #178, #179 và PR D30-T chưa review/merge | Long review |

---

## 7. Kịch bản UAT D31–D34 phía web

Manifest: web tại commit RC30 ở mục 1 (sau khi merge là SHA `develop` tương ứng); API cùng `develop`; seed mục 3. Mỗi ca ghi số chứng từ, ảnh chụp và kết quả thật. Không sửa dữ liệu trực tiếp trong CSDL.

| Ngày | Ca | Màn hình | Bước chính | Kỳ vọng kiểm |
|---|---|---|---|---|
| D31 | U31-W1 | NV-02, NV-03 | NV duyệt phiếu yêu cầu SV tạo trên Android | Chỉ thấy phiếu phòng được cấp; khả dụng do máy chủ trả |
| D31 | U31-W2 | NV-04 → NV-07 | Quét thẻ, chọn nguồn Phiếu yêu cầu, quét thiết bị, lập phiếu | G1 dừng khi SV khác; G2 giao đủ số lượng; nguồn Đã nhận |
| D31 | U31-W3 | NV-08, NV-09 | Nhận trả Nguyên vẹn | Phiếu Đã trả; thiết bị Sẵn sàng hoặc giữ chỗ; khớp Android |
| D32 | U32-W1 | NV-13 | Theo dõi danh sách chờ khi loại hết hàng | Thứ tự FIFO do máy chủ trả; không tự tính |
| D32 | U32-W2 | NV-09 → NV-13 | Trả thiết bị cấp lượt; chuyển lượt thủ công; 409 khi trạng thái đã đổi | Banner tải lại, không gửi lại |
| D32 | U32-W3 | NV-04 → NV-07 | Giao nguồn Danh sách chờ | Nguồn chờ Đã nhận |
| D33 | U33-W1 | NV-09 → NV-10 | Trả trễ/hư hỏng, chọn khung phạt, lập biên bản | Tiền, ngày trễ do máy chủ tính |
| D33 | U33-W2 | NV-11 | Ghi nhận đã nộp; SV đủ/không đủ điều kiện mở khóa | Không có mở khóa thủ công |
| D33 | U33-W3 | QT-10 | QT hủy biên bản | Trạng thái Đã hủy; chỉ xem |
| D33 | U33-W4 | NV-12 | Quá 30 ngày báo mất (hồi quy) | Biên bản Mất 100% giá trị |
| D34 | U34-W1 | NV-14 | Tiếp nhận sửa chữa, ghi hoàn thành → Sẵn sàng | Hạn chế G3: tải lại trang mất bản ghi phiên (ghi rõ) |
| D34 | U34-W2 | QT-11 | Đề xuất và quyết định thanh lý | Thiết bị không trở lại khả dụng |
| D34 | U34-W3 | QT-12 | Báo cáo kho, bảo trì-thanh lý; xuất xlsx/csv | Số liệu khớp màn hình và API |
