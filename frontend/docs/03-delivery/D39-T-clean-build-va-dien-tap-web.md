# D39-T — Clean build và diễn tập demo cuối: web NV/QT và shared

Cập nhật: 22/12/2026 · Người lập: Nguyễn Huỳnh Quốc Thịnh

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D39-T; FC 10.3; FA 4.14/5.8; UF-E2E-01–04; [D38-T-bang-chung-va-loi-da-biet.md](D38-T-bang-chung-va-loi-da-biet.md), [D38-T-huong-dan-web-nv-qt.md](D38-T-huong-dan-web-nv-qt.md); backend D39-K.

Quy ước: **Đạt** chỉ khi có bằng chứng chạy trên bản dựng sạch với API thật; phần không chạy ghi **Chưa chạy** hoặc **Bị chặn**.

---

## 1. Artefact, build và phiên bản

| Hạng mục | Giá trị |
|---|---|
| Mã nguồn | Checkout sạch (worktree mới) `origin/develop` `3bb848c` (đã gồm D39-K #230, D39-V, D39-N #233, #231) |
| Hợp đồng API | `frontend/web/openapi/openapi.yaml` 89 `operationId`, trùng byte với `backend/docs/04-api/openapi.yaml` sau chuẩn hóa LF; đã có `GET /quay/bao-tri/dang-mo` |
| Node.js / npm | 26.13.1 / cài bằng `npm ci` (1 phút 47 giây) |
| `next` / `react` | 16.4.3 / 19.3.0 (khóa bằng `package-lock.json`) |
| Cấu hình | `.env.local` chép từ `.env.example` (`NEXT_PUBLIC_API_BASE_URL=http://localhost:5283`), không commit |
| `BUILD_ID` | `CzpIxUhMnivIeXgWZCFQr` |
| Artefact cục bộ | `web-3bb848c-local.tgz` (`.next` trừ `cache`, `package.json`, `package-lock.json`, `next.config.ts`), 3 649 505 byte, SHA-256 `3f0ab1817c3c20372d2fd5caa1757fdc8610b9915ea19716ddeacae01802be25`. Lưu ngoài repo trên máy Thịnh; dựng lại bằng mục 2 |
| API dùng diễn tập | Backend cục bộ từ cùng `3bb848c`, `dotnet run --launch-profile http` (cổng 5283), CSDL Supabase **dự án kiểm thử**; không gửi email thật, bộ lập lịch tắt |

---

## 2. Log clean build (22/12, `3bb848c`)

| Bước (thư mục `frontend/web`) | Kết quả |
|---|---|
| `npm ci` | Đạt |
| `npm run gen:api` | Không làm lệch `schema.d.ts` (`git status` sạch) |
| `npm run format:check` | Đạt |
| `npm run lint` | Đạt |
| `npm run typecheck` | Đạt |
| `npx vitest run` (2 phân đoạn) | 36 + 35 tệp, **513 + 377 = 890/890** đạt |
| `npm run build` | Lần chạy sau khi xóa `.next` dừng `SecurityFatalError` (B-01); chạy lại giữ `.next` thì **đạt**, 30 trang tĩnh |
| `npm audit` | Toàn bộ: 9 (8 moderate, 1 critical `cross-spawn` chỉ ở công cụ dev). `--omit=dev`: chỉ `next` moderate (bản sửa 16.5.3) |
| Bí mật | `.env.local` không được theo dõi; tài liệu này không chứa mật khẩu, token, chuỗi kết nối |

**Nguyên nhân B-01 (mới xác định):** `next` 16.4.3, tệp `lib/upgrade/nudge.js`, chủ động dừng build bằng `SecurityFatalError` khi phát hiện build do tác tử tự động chạy, và lưu dấu đã nhắc trong `.next/cache/next-agentic-upgrade-retries`. Do đó xóa `.next` trước mỗi lần build thì lần nào cũng lỗi, còn giữ `.next` rồi chạy lại thì đạt. Thông điệp lỗi yêu cầu chạy `next upgrade`. Lệnh này **không** chạy vì việc nâng phiên bản là quyết định của nhóm. Người chạy build trực tiếp trong terminal đi nhánh mã khác (chưa kiểm). Môi trường CI hoặc Vercel có thể bị nhận là tự động, nên B-01 giữ mức Trung bình.

---

## 3. Smoke đường chính (`next start` + API thật)

| Mã | Đường | Kết quả |
|---|---|---|
| S-01 | `/dang-nhap` → NV `nvthu01` → `/nv` | Đạt |
| S-02 | `/nv/phieu-yeu-cau`, `/nv/bien-ban`, `/nv/qua-han-30-ngay` | Đạt, tải dữ liệu thật |
| S-03 | `/nv/danh-sach-cho` | Đạt (đăng ký chờ Laptop `DK-261217-000322` Đang chờ) |
| S-04 | `/nv/bao-tri` | Đạt (`TEST-LAP-002/003` đến hạn) |
| S-05 | Tab riêng: QT `admin-e2e-d04k` → `/qt/danh-muc/thiet-bi` + bộ lọc | Đạt |
| S-06 | QT-04 Nhập kho 3 thiết bị mới cho diễn tập (mục 4) | Đạt |
| S-07 | `/qt/bao-cao` "Tình trạng thiết bị trong kho": Xem, Xuất CSV, Xuất Excel | Đạt (3 yêu cầu `200`, bảng khớp trạng thái sau diễn tập) |
| S-08 | Console trình duyệt hai tab trong toàn bộ diễn tập | Không có lỗi |

---

## 4. Diễn tập bốn luồng UAT bằng dữ liệu mới

Dữ liệu tạo mới hôm nay qua QT-04 (Phòng Thiết bị A, Sẵn sàng): `D39T-MC-01`, `D39T-MC-02` (Máy chiếu, 3 000 000), `D39T-LAP-01` (Laptop, 15 000 000). SV thử `24520001`. Không dùng `DEMO-MC-001`, `TEST-LAP-001`, không sửa CSDL tay. Phiên mới, đăng nhập ở tab riêng cho NV và QT.

| Luồng | Bước và mã | Kết quả |
|---|---|---|
| UF-E2E-01 Đặt trước → duyệt → giao → trả đúng hạn | SV tạo `YC-261222-000709` (Máy chiếu ×1) qua API → NV-03 Duyệt (hộp xác nhận có tóm tắt, hậu quả; giữ chỗ tới 15:43) → NV-05..08 Giao: thẻ SV → nguồn Phiếu yêu cầu, Kiểm tra nguồn Hợp lệ → quét `D39T-MC-01`, mô tả tình trạng → **`PM-261222-002419`**, hẹn trả 17:00 → NV-09 trả Nguyên vẹn, phiếu Đã trả | **Đạt** |
| O-D31T-01 | Đo 50 ms/lần + MutationObserver suốt lúc bấm "Lập phiếu mượn" đến khi hiện kết quả (12 giây, 244 mẫu): vùng `main` không lần nào rỗng, độ dài văn bản nhỏ nhất 428 ký tự | **Đạt**, đóng O-D31T-01 |
| UF-E2E-02 Hết hàng → chờ FIFO → nhận lượt | Nguồn Mượn trực tiếp Laptop → **`PM-261222-002420`** (`D39T-LAP-01`) → trả Nguyên vẹn → hệ thống cấp lượt cho `DK-261217-000322` (Đã thông báo, giữ chỗ tới 15:48; thấy cả ở API SV và NV-13) → Giao nguồn Danh sách chờ → **`PM-261222-002422`** → trả Nguyên vẹn | **Đạt** |
| UF-E2E-03 Hư hỏng → biên bản → nộp phạt → mở khóa | Mượn trực tiếp `D39T-MC-02` → **`PM-261222-002421`** → trả Hư hỏng (form bắt buộc mô tả và khung phạt; chọn Nhẹ 15%) → Xem khoản phạt: máy chủ đề xuất 450 000 VNĐ → Lập biên bản **`BB-261222-001386`**, SV chuyển Tạm khóa → NV-11 Ghi nhận đã nộp → SV về Bình thường | **Đạt** |
| UF-E2E-04 Sửa chữa → Sẵn sàng | NV-14 tab Chờ tiếp nhận: `D39T-MC-02` kèm phiếu liên quan → Tiếp nhận sửa chữa → Ghi hoàn thành (nội dung, Đưa về Sẵn sàng, ngày giờ) → thiết bị Sẵn sàng | **Đạt** |
| UF-E2E-04 Thanh lý | Không chạy: thao tác không hoàn tác (U34T-10) | Chưa chạy |

Trạng thái cuối (QT-12): Laptop Phòng Thiết bị A Sẵn sàng 1; Máy chiếu Sẵn sàng 3; ba thiết bị `D39T-*` đều Sẵn sàng; SV `24520001` Bình thường, 0/2 thiết bị.

Ghi nhận khi diễn tập (không phải lỗi):

- Nguồn Mượn trực tiếp chỉ chọn một loại mỗi lần. Muốn mượn hai loại thì lập hai phiếu (đúng NV-06 hiện hành).
- Ô "Phòng" ở bước Nguồn giao mặc định là phòng đầu danh sách (`D18-V Phong P1`). Khi demo cần chọn lại phòng.

---

## 5. Blocker cuối và đề nghị

| ID | Mức | Nội dung | Trạng thái 22/12 |
|---|---|---|---|
| K38T-01 | Cao | Vercel vẫn phục vụ bản dựng cũ: `/dang-nhap` trả `200` với `Age: 1211367` (≈ 14 ngày), chưa có sửa D31–D37 và giao diện mới. Render `/health` `200`; preflight CORS từ origin Vercel `204` đúng origin | **Mở**. Cần triển khai lại Vercel từ `develop` rồi kiểm đăng nhập trên production |
| B-01 | Trung bình | `next` 16.4.3: advisory moderate và chặn build có chủ đích (mục 2) | Mở. Nhóm chọn nâng 16.5.3 |
| G3 | Trung bình | Hợp đồng đã có `GET /quay/bao-tri/dang-mo` nhưng NV-14 chưa dùng. Sau Tiếp nhận vẫn hiện "chưa hỗ trợ tìm lại bản ghi…" | Mở. Diễn tập ghi hoàn thành ngay, không tải lại |
| CI web | Thấp | Repo chưa có workflow GitHub cho `frontend/web` (chỉ backend-ci, backend-migrate, keep-awake); kiểm chứng web hiện chạy tay | Mở |
| O-D31T-01 | — | Màn trắng sau "Lập phiếu mượn" | **Đóng** (mục 4) |
| U34T-10, TC-13, TC-07/08 trình duyệt khác | Thấp | Như D38-T mục 5 | Chưa chạy |

**Đề nghị:** bản dựng web tái lập được từ checkout sạch và chạy đủ bốn luồng trên API thật. **Chưa đề nghị ký nghiệm thu production** khi K38T-01 còn mở. Sau khi triển khai lại Vercel, cần chạy lại S-01 và một luồng UF-E2E-01 trên production rồi ghi kết quả vào D40-T.

---

## 6. Đề xuất cập nhật cột Theo dõi

- **Trạng thái:** Chờ review
- **PR/build/test evidence:** PR D39-T (tài liệu này); `3bb848c` clean build: 890/890 test, build đạt (B-01 ghi nguyên nhân), artefact SHA-256 `3f0ab181…02be25`; UAT 4 luồng: `PM-261222-002419..002422`, `BB-261222-001386`.
