# D25-K — Kiểm thứ tự CI, migration và triển khai

Người lập: Đinh Nhật Khôi · Ngày lập: 2026-12-07 · Trạng thái: bàn giao nội bộ nhóm, còn mục BLOCKED

## 1. Phạm vi và môi trường kiểm chứng

- Phạm vi gồm cấu hình triển khai Render theo CI, cổng migration nền, kiểm nhanh bản triển khai, diễn tập CI đỏ/xanh và quay lui. Thời gian bên dưới dùng UTC+7.
- Working tree sạch lúc bắt đầu trên `chore/d25-k-trien-khai-sau-ci`, HEAD `1cbff357ae1e7b5104c2b9ab0056ac978e47887b`, trùng `develop` trên GitHub tại thời điểm kiểm. Bàn giao D24-K và `.github/workflows/keep-awake.yml` có trên `develop`.
- GitHub xác nhận kho công khai, nhánh mặc định `main`. `gh secret list` có `API_URL` và `DB_ADMIN_PROD`, không có `DB_ADMIN_TEST` và `ConnectionStrings__Test` ở cấp kho. CI nền thực sự khởi tạo PostgreSQL container. `main` có `protected: false`, API branch protection trả `404`, không có quy tắc áp dụng từ rulesets.
- API Render là `https://quan-ly-muon-tra-api.onrender.com`. Khôi xác nhận dịch vụ do Blueprint quản lý (Đường A). Nhánh Blueprint đang theo dõi và lần đồng bộ gần nhất còn chờ xác minh trên Render.
- Supabase #2 là dự án prod theo K-53. Khôi xác nhận dùng bằng chứng migration prod đã có của nhóm. Kiểm tra vai trò, dung lượng, pooler, SSL, Storage và người nhận email vẫn cần quyền đọc môi trường prod.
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
| Chuẩn bị Supabase prod và email | Plan yêu cầu dự án không Paused, `app_backend` đăng nhập được và không phải superuser, DB dưới 500 MB, kết nối pooler dùng SSL, bucket `thiet-bi-anh` public và `tinh-trang-anh` private. Chưa kiểm được các tiêu chí này, danh sách người nhận do nhóm kiểm soát hoặc hàng chờ email. | BLOCKED · Khôi xác minh trên Supabase/Brevo |
| Cấu hình Render trong repository | Kiểm cấu trúc YAML đạt. Nhánh `main`, `autoDeployTrigger: checksPass`, giới hạn `30` yêu cầu/`60` giây, forwarded headers và scheduler bật. Sáu biến bí mật giữ `sync: false`. Email dùng `Log` và CORS giữ `http://localhost:3000` theo phương án OPEN trong plan. | ĐÃ KIỂM CHỨNG cục bộ |
| Rà soát thay đổi và kiểm backend | `git diff --check`, build Release, `dotnet format --verify-no-changes --no-restore` đều đạt. Build có 0 cảnh báo và 0 lỗi. Test cục bộ đạt 634/634 unit test và 12/12 ca API, health, scheduler đã chọn. | ĐÃ KIỂM CHỨNG cục bộ |
| Cài đặt Blueprint và thứ tự CI → triển khai | Chưa có PR cấu hình được review/merge, lần đồng bộ Blueprint, ảnh cài đặt đã che bí mật hoặc cặp mốc CI xanh và Render bắt đầu deploy của cùng SHA. | BLOCKED · Khôi, Lợi hoặc Vương theo bước release |
| Pipeline lỗi và thành công | Chưa có nhánh tạm, SHA/log CI lỗi, SHA/log CI sửa hoặc Render Events tương ứng. Chưa tới bước đưa Blueprint/service trở về `main` sau phép thử. | BLOCKED · cần release và thao tác Git theo plan |
| Cổng migration prod | Run `45319519167` ngày 2026-11-24 hoàn tất thành công với `MUC_TIEU: prod` và log `CSDL đã có schema ứng dụng: bỏ qua schema.sql (chỉ dùng cho CSDL mới).` Đối chiếu Git xác nhận workflow và `schema.sql` giống nhau giữa SHA của run, `main` và HEAD nền. Khôi xác nhận dùng run hiện có, nên phiên này không dispatch lại. [Run migration prod](https://github.com/dl1803/student-equipment-management/actions/runs/45319519167) | ĐÃ KIỂM CHỨNG cổng migration |
| HTTPS, header và chuyển hướng | `curl.exe` tới bản đang chạy lúc 08:42 ngày 2026-12-07 xác minh TLS và nhận HTTP `200`, có `x-content-type-options: nosniff`, thiếu `strict-transport-security`. HTTP trả `301` với `Location` trỏ tới HTTPS. | ĐÃ KIỂM CHỨNG mốc trước triển khai · HSTS chưa đạt ở bản đang chạy |
| `/health`, `/health/ready`, auth | Bản đang chạy trả `/health` `200`, `/health/ready` `Healthy` và `200` trong 1,12 giây, `/api/v1/auth/toi` `401`. | ĐÃ KIỂM CHỨNG mốc trước triển khai · còn kiểm lại bản mới |
| `PORT`, tzdata, scheduler và email trên Render | Dockerfile có đúng một dòng `RUN test -f /usr/share/zoneinfo/Asia/Ho_Chi_Minh` ở runtime. Chưa có log build Render, cổng lắng nghe, dòng khởi động scheduler, job thực tế hoặc bằng chứng email `Http` khởi động trên bản mới. | BLOCKED · cần bản deployed và quyền đọc log Render |
| CORS production, preview và localhost | Mã và test cô lập xác nhận CORS khớp origin đã cấu hình. GitHub không có deployment môi trường `Production` hoặc homepage URL giúp xác định origin. Chưa chạy ba kiểm tra CORS production theo plan. | OPEN · Thịnh cung cấp origin Vercel |
| Giới hạn tần suất auth | Test cô lập xác nhận `429` khi vượt ngưỡng. Chưa chạy kiểm `30` yêu cầu/`60` giây và chưa xác minh phân vùng theo IP máy khách trên Render. | BLOCKED · cần bản deployed và cửa sổ ít người dùng |
| Quay lui và khôi phục Auto-Deploy | Chưa có SHA trước/sau, kết quả readiness `200` sau rollback và sau deploy bản mới nhất của `main`, hoặc bằng chứng Auto-Deploy đã bật lại. | BLOCKED · cần bản deployed và quyền Render |
| `keep-awake` và UptimeRobot | Run theo lịch trên `main` có `HTTP 200 sau 0.291908s`. Run chạy tay `workflow_dispatch` trên merge commit Release 1 hoàn tất lúc 08:57:42 ngày 2026-12-07 và có `HTTP 200 sau 0.075349s`. Khôi xác nhận monitor UptimeRobot HTTPS cho `/health` đang Up với chu kỳ 5 phút. [Run theo lịch](https://github.com/dl1803/student-equipment-management/actions/runs/47729323677), [Run chạy tay](https://github.com/dl1803/student-equipment-management/actions/runs/47732355915) | ĐÃ KIỂM CHỨNG log hai lần chạy · UptimeRobot theo xác nhận của Khôi |

## 4. Phát hiện và xử lý

- **CI của PR Release 1 hoàn tất sau merge.** PR #129 merge lúc 08:52:44 và check của chính PR xanh lúc 08:55:55. Tiêu chí xanh trước merge không đạt. CI chạy sau merge trên `main` đã qua. Ở PR cấu hình và Release 2, đợi CI của chính PR hoàn tất xanh trước khi merge.
- **HSTS trên bản đang chạy.** Phản hồi HTTPS `/health` thiếu `strict-transport-security`. Chưa xác định được cài đặt forwarded headers của bản đang phục vụ. Kiểm cài đặt Blueprint và đo lại sau deploy. Nếu vẫn thiếu sau khi đã bật forwarded headers, ghi `DF-D25-K-01` theo plan.
- **Môi trường kiểm cục bộ.** Build song song thoát mã `1` mà không báo lỗi biên dịch. `dotnet format` bị từ chối kết nối named pipe của Roslyn, và ba test API bị từ chối ghi Windows Event Log. Build một tiến trình đã qua. Khi chạy lại hai lệnh nguyên bản và nhóm test bị ảnh hưởng ngoài sandbox, build, format và cả 12 test đều qua. Mã C# không cần sửa.
- **Docker engine cục bộ không chạy.** Docker CLI báo thiếu pipe của Linux engine. Kiểm tra tzdata vẫn chờ log build Render theo plan. Chỉ áp dụng bước cài `tzdata` dự phòng nếu build Render báo thiếu tệp múi giờ.

## 5. Rủi ro đã biết trong phạm vi bàn giao

- `backend-migrate.yml` là cổng chạy tay cho migration nền. Mọi thay đổi lược đồ phải được áp dụng qua đường nâng cấp trước khi merge `main`. Prod tiếp tục chặn thay đổi lược đồ đến khi có đường nâng cấp D27-K. `checksPass` kiểm CI, còn thứ tự migration do quy trình phát hành kiểm soát.
- KT 16.4 bước 2 và 3 lần lượt thuộc D27-V/D27-N và D27-K. Project `QuanLyMuonTra.ArchitectureTests` hiện không có ca kiểm thử.
- Hành vi phân vùng giới hạn auth theo IP sau proxy còn chờ xác minh. CORS bằng trình duyệt thật thuộc D29-T. Gửi email thật từ prod thuộc UAT D32. Rollback Render chỉ đổi bản ứng dụng, dữ liệu giữ theo trạng thái CSDL hiện hành.

## 6. Chưa kiểm chứng hoặc BLOCKED

- **Khôi và reviewer:** review/CI của PR-1, Release 2, PR bàn giao và xác nhận nhóm tại họp D25. Ba commit cấu hình đã có trên nhánh cục bộ của Khôi và nhánh chưa xuất hiện trên GitHub tại thời điểm kiểm.
- **Khôi và người quản dashboard:** nhánh theo dõi của Blueprint, đồng bộ và mốc deploy, các log của bản mới, dashboard hạn mức, Supabase prod và phép thử quay lui.
- **Khôi:** giữ email `Log` cho đến khi xác minh các địa chỉ nhận prod do nhóm kiểm soát và đủ cấu hình Brevo. Nhập các giá trị bí mật qua dashboard khi chuyển sang `Http`.
- **Thịnh:** cung cấp origin Vercel production chính xác và xác nhận biến URL API trên dự án Vercel để hoàn tất cấu hình và kiểm CORS.

## 7. Danh sách file đã thêm/sửa

- Sửa `backend/Dockerfile`, `render.yaml`, `backend/docs/02-architecture/backend-architecture.md`, `backend/docs/02-architecture/Backend-Conventions.md` và `backend/docs/05-delivery/C0-decision-register.md`.
- Thêm `backend/docs/05-delivery/D25-K-ban-giao-kiem-thu-tu-ci-migration-va-trien-khai.md`.
