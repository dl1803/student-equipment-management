# D25-K — Kiểm thứ tự CI, migration và triển khai

Người lập: Đinh Nhật Khôi · Ngày lập: 2026-12-07 · Trạng thái: bàn giao nội bộ nhóm (còn mục OPEN chờ Thịnh cung cấp origin Vercel và K-114 giữ `Log`)

## 1. Phạm vi và môi trường kiểm chứng

- Phạm vi gồm cấu hình triển khai Render theo CI, cổng migration nền, kiểm nhanh bản triển khai, diễn tập CI đỏ/xanh và quay lui. Thời gian bên dưới dùng UTC+7.
- Working tree sạch lúc bắt đầu trên `chore/d25-k-trien-khai-sau-ci`, HEAD `1cbff357ae1e7b5104c2b9ab0056ac978e47887b`, trùng `develop` trên GitHub tại thời điểm kiểm. Bàn giao D24-K và `.github/workflows/keep-awake.yml` có trên `develop`.
- GitHub xác nhận kho công khai, nhánh mặc định `main`. `gh secret list` có `API_URL` và `DB_ADMIN_PROD`, không có `DB_ADMIN_TEST` và `ConnectionStrings__Test` ở cấp kho. CI nền thực sự khởi tạo PostgreSQL container. `main` có `protected: false`, API branch protection trả `404`, không có quy tắc áp dụng từ rulesets.
- API Render là `https://quan-ly-muon-tra-api.onrender.com`. Khôi xác nhận dịch vụ do Blueprint quản lý (Đường A) và Blueprint đang theo dõi nhánh `develop`.
- Supabase #2 là dự án prod theo K-53. Khôi xác nhận đã hoàn tất kiểm tra Supabase prod (trạng thái hoạt động, quyền `app_backend`, dung lượng, pooler/SSL, hai bucket Storage) và dùng bằng chứng migration prod đã có của nhóm. Kết quả kiểm tra tên miền email có `example.com` (`count: 1`, không phải hộp thư do nhóm kiểm soát) nên giữ `Email__Provider: Log` theo K-114.
- Mã web đọc `NEXT_PUBLIC_API_BASE_URL`. Cấu hình trên Vercel và origin production còn chờ Thịnh xác nhận.

## 2. Hạn mức hiện hành

| Dịch vụ | Hạn mức công khai và ảnh hưởng tới dự án | Nguồn và ngày đọc | Đối chiếu dashboard |
|---|---|---|---|
| Render Free (web) | 750 giờ/tháng/workspace, ngủ sau 15 phút không có traffic, không có shell/SSH, quay lui được tới hai bản trước gần nhất. Tháng 12 chạy liên tục cần 744 giờ, dư 6 giờ cho workspace. Dựng ảnh dùng phút pipeline. Render công bố 500 phút/tháng cho workspace Hobby. | 2026-12-07 · [Render Free](https://render.com/docs/free), [Build Pipeline](https://render.com/docs/build-pipeline) | Chưa kiểm chứng · Billing → Included usage |
| Supabase Free | Tối đa 2 dự án hoạt động, DB 500 MB/dự án, Storage 1 GB, egress 5 GB, tạm dừng sau một tuần không hoạt động, không có sao lưu tự động. Dự án #2 cần hoạt động khi chạy kiểm prod. | 2026-12-07 · [Supabase Pricing](https://supabase.com/pricing) | Chưa kiểm chứng · Project → Usage và trạng thái dự án |
| Vercel Hobby | Dùng cho mục đích cá nhân hoặc phi thương mại, có 100 GB Fast Data Transfer và tối đa 100 lần triển khai/ngày. | 2026-12-07 · [Vercel Hobby](https://vercel.com/docs/plans/hobby), [Vercel Limits](https://vercel.com/docs/limits), [Điều khoản Vercel](https://vercel.com/legal/terms#4-hobby-plan) | Chưa kiểm chứng · Thịnh đối chiếu Usage dự án web |
| GitHub Actions | `schedule` tối thiểu 5 phút và có thể bị vô hiệu hóa sau 60 ngày kho công khai không có hoạt động. Runner GitHub-hosted chuẩn miễn phí cho kho công khai, áp dụng cho `ubuntu-latest` trong CI. | 2026-12-07 · [Schedule](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#schedule), [Actions billing](https://docs.github.com/en/billing/concepts/product-billing/github-actions) | Chưa kiểm chứng dashboard Billing · đã xác nhận kho công khai và workflow chạy trên runner chuẩn |
| Brevo Free | 300 lượt gửi/ngày, có nhãn Brevo. Khi hết hạn mức, tối đa 1.000 email giao dịch vào hàng đợi thử lại, phần vượt quá không được gửi. Job J7 xử lý tối đa 50 dòng/lần. | 2026-12-07 · [Brevo Free](https://help.brevo.com/hc/en-us/articles/208580669-FAQs-What-are-the-limits-of-the-Free-plan) | Chưa kiểm chứng · Brevo Statistics |

## 3. Kết quả kiểm tra tổng hợp

| Hạng mục | Bằng chứng | Trạng thái |
|---|---|---|
| CI trên `develop` | `backend-ci` hoàn tất thành công ở HEAD nền lúc 22:03:36 ngày 2026-12-06. Log có 634 unit test qua, 1.070 integration test qua và 9 bỏ qua. [Run CI `develop`](https://github.com/dl1803/student-equipment-management/actions/runs/47664155058) | ĐÃ KIỂM CHỨNG |
| Release 1 và CI trên `main` | PR #129 được hợp nhất bằng merge commit `0f767c0a75cc4f51da1998f219d74870f72937b4` lúc 08:52:44 ngày 2026-12-07. GitHub xác nhận `main` và `develop` cùng tree `dfc9911d7d877116d984b113ea30d69667ffa755`. Khôi xác nhận Lợi đã review trước khi merge qua kênh khác. CI của PR hoàn tất xanh lúc 08:55:55, sau merge. CI `push` đúng SHA trên `main` xanh lúc 08:57:09. [PR Release 1](https://github.com/dl1803/student-equipment-management/pull/129), [CI của PR](https://github.com/dl1803/student-equipment-management/actions/runs/47731842238), [CI `main`](https://github.com/dl1803/student-equipment-management/actions/runs/47731852509) | ĐÃ KIỂM CHỨNG merge commit, nội dung hai nhánh và CI `main` · FAIL thứ tự CI của PR trước merge |
| Chuẩn bị Supabase prod và email | Khôi xác nhận đã kiểm tra Supabase #2 prod (không Paused, `app_backend`, dung lượng, pooler/SSL, bucket Storage) và Blueprint đang theo dõi `develop`. Truy vấn SQL email ghi nhận `example.com` (`1`), không phải hộp thư do nhóm kiểm soát nên giữ `Email__Provider: Log` (K-114 `OPEN`). | ĐÃ KIỂM CHỨNG · K-114 giữ `Log` (`OPEN`) |
| Cấu hình Render trong repository | PR #130 được `vuongtapcode` approve lúc 09:18:04 và squash merge vào `develop` (`08f92b568adab6f5042181196c4ed35805a5ba2b`). `render.yaml` cấu hình nhánh `main`, `autoDeployTrigger: checksPass`, giới hạn `30` yêu cầu/`60` giây, forwarded headers và scheduler bật; 6 biến bí mật giữ `sync: false`; email `Log`, CORS `http://localhost:3000`. | ĐÃ KIỂM CHỨNG |
| Rà soát thay đổi và kiểm backend | `git diff --check`, build Release, `dotnet format --verify-no-changes --no-restore` đều đạt. Build có 0 cảnh báo và 0 lỗi. Test cục bộ đạt 634/634 unit test và 12/12 ca API, health, scheduler đã chọn. | ĐÃ KIỂM CHỨNG cục bộ |
| Cài đặt Blueprint và thứ tự CI → triển khai | PR Release 2 (#131) merge `develop → main` bằng merge commit `bfa275904934afd541f8857a4865b0ae458255af` lúc 09:30:03; CI `backend-ci` trên `main` xanh lúc 09:34:23 ([Run #47736014253](https://github.com/dl1803/student-equipment-management/actions/runs/47736014253)). Sau Manual Sync và bổ sung đủ 3 biến mới trên Render Environment, bản mới lên Live và áp dụng đầy đủ cấu hình. | ĐÃ KIỂM CHỨNG |
| Pipeline lỗi và thành công | Trên nhánh tạm `thu/d25-k-pipeline`: run đối chứng `47739397866` (`98425dd`, xanh lúc 10:04:46); commit lỗi `c1ee7db` chạy run `47740052699` báo `failure` lúc 10:07:48 và Render không deploy; commit revert `c2da294` chạy run `47740321073` xanh lúc 10:12:22 ([Run sửa](https://github.com/dl1803/student-equipment-management/actions/runs/47740321073)). Khôi xác nhận Render chỉ deploy sau CI xanh, đã đưa Render về `main` và xóa nhánh tạm trên remote/local. | ĐÃ KIỂM CHỨNG |
| Cổng migration prod | Run `45319519167` ngày 2026-11-24 hoàn tất thành công với `MUC_TIEU: prod` và log `CSDL đã có schema ứng dụng: bỏ qua schema.sql (chỉ dùng cho CSDL mới).` Đối chiếu Git xác nhận workflow và `schema.sql` giống nhau giữa SHA của run, `main` và HEAD nền. Khôi xác nhận dùng run hiện có, nên phiên này không dispatch lại. [Run migration prod](https://github.com/dl1803/student-equipment-management/actions/runs/45319519167) | ĐÃ KIỂM CHỨNG cổng migration |
| HTTPS, header và chuyển hướng | Đo lại bản Live mới lúc 09:48 ngày 2026-12-07: `/health` trả `HTTP/1.1 200 OK`, có `x-content-type-options: nosniff` và `strict-transport-security: max-age=2592000`. HTTP trả `301` với `Location` trỏ tới HTTPS. | ĐÃ KIỂM CHỨNG |
| `/health`, `/health/ready`, auth | Bản Live mới lúc 09:37–09:48 trả `/health` `200`, `/health/ready` `Healthy` và `HTTP 200` trong `0,536327` giây, `/api/v1/auth/toi` `401`. | ĐÃ KIỂM CHỨNG |
| `PORT`, tzdata, scheduler và email trên Render | Dockerfile có `RUN test -f /usr/share/zoneinfo/Asia/Ho_Chi_Minh` ở runtime. Khôi xác nhận log Render của bản Live mới có bước kiểm `tzdata` đạt, `Now listening on: http://0.0.0.0:...` và dòng khởi động `Bộ chạy lịch khởi động, nhịp quét 1 phút.` kèm các `Job J1…J9`. | ĐÃ KIỂM CHỨNG theo xác nhận log của Khôi |
| CORS production, preview và localhost | Mã và test cô lập xác nhận CORS khớp origin đã cấu hình. GitHub không có deployment môi trường `Production` hoặc homepage URL giúp xác định origin. Chưa chạy ba kiểm tra CORS production theo plan. | OPEN · Thịnh cung cấp origin Vercel |
| Giới hạn tần suất auth | Đo trên Render lúc 09:54 ngày 2026-12-07 bằng 70 request `POST /api/v1/auth/nhan-vien/dang-nhap` trong 36 giây: `59` lần `401` và `11` lần `429` (bắt đầu từ request thứ `50`, xen kẽ `401` do phân vùng theo nhiều IP proxy Render/Cloudflare). | ĐÃ KIỂM CHỨNG · ghi nhận phân vùng theo IP proxy |
| Quay lui và khôi phục Auto-Deploy | Khôi xác nhận đã hoàn tất diễn tập Rollback trên Render, bật lại Auto-Deploy (`After CI Checks Pass`) và đưa dịch vụ về bản mới nhất của `main`. Kiểm tra `/health/ready` lúc 10:13 sau khi hoàn tất trả `Healthy` (`HTTP 200`). | ĐÃ KIỂM CHỨNG theo xác nhận của Khôi |
| `keep-awake` và UptimeRobot | Run theo lịch trên `main` có `HTTP 200 sau 0.291908s`. Run chạy tay `workflow_dispatch` trên merge commit Release 1 hoàn tất lúc 08:57:42 ngày 2026-12-07 và có `HTTP 200 sau 0.075349s`. Khôi xác nhận monitor UptimeRobot HTTPS cho `/health` đang Up với chu kỳ 5 phút. [Run theo lịch](https://github.com/dl1803/student-equipment-management/actions/runs/47729323677), [Run chạy tay](https://github.com/dl1803/student-equipment-management/actions/runs/47732355915) | ĐÃ KIỂM CHỨNG log hai lần chạy · UptimeRobot theo xác nhận của Khôi |

## 4. Phát hiện và xử lý

- **CI của PR Release 1 hoàn tất sau merge.** PR #129 merge lúc 08:52:44 và check của chính PR xanh lúc 08:55:55. Tiêu chí xanh trước merge không đạt. CI chạy sau merge trên `main` đã qua. Ở PR cấu hình và Release 2, đợi CI của chính PR hoàn tất xanh trước khi merge.
- **HSTS sau khi đồng bộ biến môi trường.** Bản trước đồng bộ thiếu `strict-transport-security`; sau khi Manual Sync và thêm `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`, phản hồi `/health` có `strict-transport-security: max-age=2592000`.
- **Phân vùng giới hạn tần suất sau proxy.** Với cấu hình `30` yêu cầu/`60` giây, 35 request đầu trả `401`; khi gửi 70 request trong 36 giây, `429` xuất hiện từ request thứ 50 (`59` lần `401`, `11` lần `429`), phù hợp với việc lưu lượng đi qua nhiều IP proxy Render/Cloudflare trong khi `ForwardedHeaders` mặc định chỉ tin loopback.
- **Môi trường kiểm cục bộ.** Build song song thoát mã `1` mà không báo lỗi biên dịch. `dotnet format` bị từ chối kết nối named pipe của Roslyn, và ba test API bị từ chối ghi Windows Event Log. Build một tiến trình đã qua. Khi chạy lại hai lệnh nguyên bản và nhóm test bị ảnh hưởng ngoài sandbox, build, format và cả 12 test đều qua. Mã C# không cần sửa.
- **Docker engine cục bộ không chạy.** Docker CLI báo thiếu pipe của Linux engine. Kiểm tra tzdata vẫn chờ log build Render theo plan. Chỉ áp dụng bước cài `tzdata` dự phòng nếu build Render báo thiếu tệp múi giờ.

## 5. Rủi ro đã biết trong phạm vi bàn giao

- `backend-migrate.yml` là cổng chạy tay cho migration nền. Mọi thay đổi lược đồ phải được áp dụng qua đường nâng cấp trước khi merge `main`. Prod tiếp tục chặn thay đổi lược đồ đến khi có đường nâng cấp D27-K. `checksPass` kiểm CI, còn thứ tự migration do quy trình phát hành kiểm soát.
- KT 16.4 bước 2 và 3 lần lượt thuộc D27-V/D27-N và D27-K. Project `QuanLyMuonTra.ArchitectureTests` hiện không có ca kiểm thử.
- Hành vi phân vùng giới hạn auth theo IP sau proxy còn chờ xác minh. CORS bằng trình duyệt thật thuộc D29-T. Gửi email thật từ prod thuộc UAT D32. Rollback Render chỉ đổi bản ứng dụng, dữ liệu giữ theo trạng thái CSDL hiện hành.

## 6. Chưa kiểm chứng hoặc OPEN

- **Thịnh:** cung cấp origin Vercel production chính xác và xác nhận biến `NEXT_PUBLIC_API_BASE_URL` trên dự án Vercel để hoàn tất cấu hình `Cors__AllowedOrigins` và chạy 3 kiểm tra CORS ở mục 6.5.
- **Khôi:** giữ `Email__Provider: Log` (`OPEN` cho K-114) vì CSDL prod hiện có địa chỉ `@example.com`; chỉ chuyển sang `Http` và nhập `Email__ApiKey`, `Email__From` trên Render khi dữ liệu prod chỉ dùng hộp thư nhóm kiểm soát.
- **Đối chiếu dashboard hạn mức:** các dòng Usage/Billing trên dashboard Render, Supabase, Vercel, GitHub và Brevo vẫn cần ghi nhận số liệu thực tế nếu đối chiếu chi tiết.
- **Họp nhóm D25:** đưa danh sách quyết định `K-110` đến `K-118` trong `C0-decision-register.md` ra xác nhận chính thức.

## 7. Danh sách file đã thêm/sửa

- Sửa `backend/Dockerfile`, `render.yaml`, `backend/docs/02-architecture/backend-architecture.md`, `backend/docs/02-architecture/Backend-Conventions.md` và `backend/docs/05-delivery/C0-decision-register.md`.
- Thêm `backend/docs/05-delivery/D25-K-ban-giao-kiem-thu-tu-ci-migration-va-trien-khai.md`.
