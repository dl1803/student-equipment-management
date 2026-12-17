# Bàn giao D35-K — Tổng hợp UAT và quyết định đủ điều kiện phát hành (Gate 35)

- **Ngày thực hiện:** 2026-12-17 (UTC+7)
- **Người thực hiện:** Đinh Nhật Khôi (Backend)
- **Nhánh thực hiện:** `docs/d35-k-tong-hop-uat-va-quyet-dinh-phat-hanh` (tách từ `develop` `b99297b`)
- **Căn cứ:** `KE_HOACH_CHI_TIET_40_NGAY.md` (`D35-K`), `NFR-01`–`NFR-09`, `backend-architecture.md` (mục 17), `C0-decision-register.md` (`K-140`–`K-153`), tài liệu bàn giao `D30`–`D34` của cả nhóm.
- **Kết luận cổng phát hành (D35-K):** **NO-GO** — Còn lỗi chặn P1 (`BR-36`, `BR-60`, `G3`/`K-142`), thiếu bàn giao `D34-N`, lỗi hiển thị web (`D-D33T-01`, `D-D33T-02`), cổng RC30 phía Android (`D30-L`: KHÔNG ĐẠT) và Web (`D30-T`: CHƯA KÝ HOÀN THÀNH) chưa đạt trên môi trường triển khai thật, và `NFR-03` không đạt trên hạ tầng miễn phí.

---

## 1. Trạng thái bản ứng viên & phạm vi thay đổi từ RC30

| Hạng mục | Giá trị thực tế | Trạng thái |
|---|---|---|
| `SHA_RC30` (`K-140`) | `87a83679271340472ee0b45abd233b61f53608dc` | Đóng băng suốt UAT D31–D34 |
| `develop` đầu phiên D35-K | `b99297b` (sau PR #204 `D34-V`) | Hiện hành |
| Diff runtime từ `SHA_RC30` (`backend/src`, `03-database`, `04-api`) | `0` dòng thay đổi (`16` file chỉ ở `backend/db/` và `IntegrationTests` phục vụ test/seed) | Không phát sinh candidate mới |
| Render Live (`https://quan-ly-muon-tra-api.onrender.com`) | `/health` → `Healthy`, `/health/ready` → `Healthy`, `/api/v1/auth/toi` → `401 CHUA_XAC_THUC` (kiểm ngày 2026-12-17) | Sẵn sàng |
| Đóng lỗi trong D31–D35 | `0` lỗi được đóng (chưa có bản build/candidate sửa lỗi mới sau RC30) | Đúng quy tắc D35-K |

---

## 2. Tổng hợp manifest 4 luồng E2E (`D31–D34`)

| Luồng | Tài liệu đã có | Backend (Render + Supabase #2) | Frontend Web (`T`) & Android (`L`) | Kết luận luồng |
|---|---|---|---|---|
| **E2E-1** (Đặt trước → duyệt → giao → trả nguyên vẹn) | `D31-K`, `D31-V`, `D31-N`, `D31-L`, `D31-T` | **PASS** (API, DB, nhật ký, outbox, 4 ảnh Storage; không lỗi runtime) | Web (`next dev` local): `12/12` Đạt (`O-D31T-01`). Android (APK local `localhost:5283`): `17/17` Đạt (`D30-L` RC30 vẫn **KHÔNG ĐẠT**) | **PASS phần Backend**; FE chưa xác minh trên bản triển khai RC30 |
| **E2E-2** (Hàng chờ FIFO, mốc thời gian, outbox/J4/J5/J7) | `D32-K`, `D32-V`, `D32-N`, `D32-L`, `D32-T` | **CÓ LỖI MỞ P1 (`BR-36` · Biên bản #194)** tại `D32-V`. `D32-K` PASS FIFO 2 phòng + J4/J7 + 2 ca Brevo HTTP thật (`DUYET` đã xác nhận thư đến, `GIU_CHO` chờ xác nhận hộp thư). `D32-N` Đạt HTTP+SQL | Web (`next dev` local): `14/14` Đạt, `1` Chưa chạy (hết hạn giữ chỗ), có `O-D32T-01`, `O-D32T-02`. Android (APK local): `14/14` Đạt | **FAIL / CÓ LỖI MỞ P1 (`BR-36`)** |
| **E2E-3** (Vi phạm, nộp phạt, mở khóa) | `D33-K`, `D33-V`, `D33-N`, `D33-L`, `D33-T` | **FAIL P1 (`Ca P8 · BR-60`)** tại `D33-V` (xác nhận thêm ở `D33-N`). `D33-K` PASS 3 ca live + J2 + `129/129` integration test. `D33-N` Đạt HTTP+SQL khi giá không đổi trước khi lập (ghi nhận `C3/Đ4`, `Q7`) | Web (`next dev` local): `12/14` Đạt, **2 Không đạt** (`D-D33T-01`, `D-D33T-02`), nhánh QT Bị chặn (thiếu mật khẩu QT). Android (APK local): `23/24` Đạt, `U33-15` Bị chặn (thiếu `user-secrets` Supabase Storage local) | **FAIL (`BR-60` P1 + `D-D33T-01/02`)** |
| **E2E-4** (Bảo trì, thanh lý, 6 báo cáo) | `D34-K`, `D34-V`, `D34-L`, `D34-T` (**thiếu `D34-N`**) | `D34-K` & `D34-V` PASS luồng A/B/C + SQL đối chiếu 6 báo cáo (`qua-han` Live chỉ kiểm kỳ rỗng 0 dòng; có dữ liệu kiểm qua integration test). **`G3` (`K-142`) OPEN**. Thiếu bàn giao **`D34-N`** | Web (`next dev` local): `8` Đạt (`U34T-07` chỉ giao diện), `U34T-09` Chưa chạy (`G3`), `U34T-10..11` Bị chặn (thiếu mật khẩu QT), có `O-D34T-01..03`. Android (APK local): `17/18` Đạt, `U34-16` Bị chặn (ảnh Storage), `R34-08` Chưa chạy | **CHƯA ĐẠT GATE (`G3` OPEN + thiếu `D34-N` + QT Web bị chặn)** |

---

## 3. Kiểm tra lại tự động ở D35-K (Bảo mật, Tương tranh, Build/Format, Kiến trúc)

Do không có thay đổi mã nguồn runtime C# sau `SHA_RC30` (`87a83679`), phần hiệu năng (`NFR-03`) không bị ảnh hưởng bởi sửa đổi UAT và giữ nguyên kết quả đo trên RC30 (`D28-V`). Đã chạy lại trực tiếp các kiểm tra build, định dạng, đơn vị, bảo mật/phân quyền và tương tranh trên `develop` + Supabase test (`ConnectionStrings:Test`):

| Hạng mục | Lệnh thực thi | Kết quả | Trạng thái |
|---|---|---|---|
| Định dạng mã nguồn | `dotnet format backend/QuanLyMuonTra.sln --verify-no-changes --no-restore` | Exit `0` | **PASSED** |
| Build Release | `dotnet build backend/QuanLyMuonTra.sln -c Release --disable-build-servers` | `0 Warning(s), 0 Error(s)` | **PASSED** |
| Unit Tests | `dotnet test backend/tests/QuanLyMuonTra.UnitTests/QuanLyMuonTra.UnitTests.csproj -c Release --no-build` | `638/638` Passed (`2s`) | **PASSED** |
| Architecture Tests (`DF-07`) | `dotnet test backend/tests/QuanLyMuonTra.ArchitectureTests/QuanLyMuonTra.ArchitectureTests.csproj -c Release --no-build` | `0` test trong assembly | **CHƯA CÓ TEST (`K-144`)** |
| Bảo mật, Phân quyền, Nhật ký role, Không lưu mật khẩu (`NFR-01/02/05`) | `dotnet test backend/tests/QuanLyMuonTra.IntegrationTests/QuanLyMuonTra.IntegrationTests.csproj -c Release --no-build --filter "FullyQualifiedName~BaoMatHttpTests\|FullyQualifiedName~MaTranPhanQuyenHttpTests\|FullyQualifiedName~MaTranPhanQuyenOpenApiTests\|FullyQualifiedName~RoRiBiMat500HttpTests\|FullyQualifiedName~NhatKyRoleUngDungTests\|FullyQualifiedName~KhongLuuMatKhauSinhVienTests" -- xUnit.ParallelizeTestCollections=false` | `19/19` Passed (`37s`) | **PASSED** |
| Tương tranh PostgreSQL thật (`NFR-06/08/09`) | `dotnet test backend/tests/QuanLyMuonTra.IntegrationTests/QuanLyMuonTra.IntegrationTests.csproj -c Release --no-build --filter "FullyQualifiedName~D21VTuongTranhGiuChoVaGiaoTests\|FullyQualifiedName~HetHanGiuChoDongThoiTests\|FullyQualifiedName~ViPhamTuongTranhTests" --logger "console;verbosity=normal" -- xUnit.ParallelizeTestCollections=false` | `15/15` Passed (`34m26s`: `ViPhamTuongTranhTests` 7/7, `HetHanGiuChoDongThoiTests` 4/4, `D21VTuongTranhGiuChoVaGiaoTests` 4/4) | **PASSED** |
| Hiệu năng (`NFR-03`) | Không chạy lại k6 (0 thay đổi runtime từ `RC30`) | Kế thừa `D28-V` / `D30-K`: `6/6` ngưỡng vượt `p95 < 1500 ms` (`3.563–8.135 ms` trên Render free) | **KHÔNG ĐẠT (hạ tầng)** |

---

## 4. Tình trạng 9 NFR tại Gate 35

| NFR | Trạng thái tại D35-K | Căn cứ |
|---|---|---|
| **NFR-01** Phân quyền | **ĐẠT** (Backend HTTP + UAT) | `19/19` integration test hôm nay; `D33-V` `p5-quyen` `7/7` PASS |
| **NFR-02** Nhật ký | **ĐẠT có hạn chế (`K-94`)** | `NhatKyRoleUngDungTests` trong `19/19` PASS hôm nay; SQL đối chiếu `D31–D34` đủ sự kiện; còn `K-94` (chưa có Serilog JSON) và `Q7` (`D33-N`) |
| **NFR-03** Hiệu năng | **KHÔNG ĐẠT** | `D28-V` / `D30-K`: `6/6` ngưỡng vượt `p95 < 1500 ms` trên Render free (`K-120`, `K-144`) |
| **NFR-04** Giao diện | **CHƯA ĐẠT GATE** | Web có `D-D33T-01`, `D-D33T-02`; Android `D30-L` chưa đạt RC30; Web `D30-T` chưa ký |
| **NFR-05** Mật khẩu/token | **ĐẠT phần Backend; FE còn hạn chế** | `KhongLuuMatKhauSinhVienTests` & `BaoMatHttpTests` PASS hôm nay; Android không rò rỉ token/logcat (`D31–D34`); còn `K-96` (`LogEmailSender`) và kiểm Keystore/HTTPS bản release |
| **NFR-06** Toàn vẹn | **CÓ LỖI MỞ (`BR-36`)** | `15/15` test tương tranh PASS hôm nay; nhưng lỗi `BR-36` (`D32-V` Biên bản #194) làm mất vi phạm `KHONG_DEN_NHAN` khi rời/chuyển lượt quá hạn trước `J4` |
| **NFR-07** Lịch sử | **ĐẠT phần Backend; Android Storage local bị chặn** | `D31-K`, `D34-K`, `D34-V` xác nhận ảnh/lịch sử đọc đủ sau thanh lý trên Render + Storage thật; Android `U33-15`/`U34-16` bị chặn do thiếu `user-secrets` local |
| **NFR-08** Thông báo/mốc thời gian | **BLOCKED một phần (`K-114`, Render free)** | `J2`, `J4`, `J7` chạy đúng trên Render Live khi thức; `Email__Provider=Log` (`K-114`/`K-146`), ca `GIU_CHO` Brevo HTTP thật chờ xác nhận hộp thư, Render free ngủ sau 15 phút |
| **NFR-09** Tiền | **CÓ LỖI MỞ P1 (`BR-60`)** | `D33-V` Ca `P8` & `D33-N`: mất thiết bị lấy giá trị hiện hành thay vì giá trị tại thời điểm ghi nhận mất |

---

## 5. Sổ lỗi mở & Danh sách ưu tiên cho Buffer D36–D38

### 5.1. Nhóm P1 — Bắt buộc xử lý / quyết định trước khi GO

| STT | Mã / Nguồn | Mô tả | Owner | Mục tiêu | Tiêu chí đóng (Retest) |
|---|---|---|---|---|---|
| 1 | **`BR-36`** (`Biên bản #194`, `D32-V`) | Lượt `DA_THONG_BAO` quá `han_giu_cho` vẫn bị hủy qua `roi` / `chuyen-luot` trước khi `J4` quét, làm mất vi phạm `KHONG_DEN_NHAN` | **Vương** (`MuonTra`) | **D36-V** | Sửa kiểm tra `han_giu_cho <= now`, thêm test hồi quy tương tranh + retest E2E-2 trên candidate mới |
| 2 | **`P1 · Ca P8 · BR-60`** (`OPEN-D33V-1`, `D33-V`, `D33-N`) | Bồi thường `MAT` lấy giá trị hiện hành lúc lập biên bản (`8.000.000`) thay vì giá tại thời điểm ghi nhận mất (`7.000.000`) | **Khôi** (`ViPham`, phối hợp `MuonTra`) | **D36-K** | Lưu/đọc đúng giá trị tại thời điểm `MAT`, pass integration test + retest `Ca P8` trên candidate mới |
| 3 | **`G3`** (`K-142`, `D30-K`, `D34-K/V/T`) | Thiếu `GET /api/v1/quay/bao-tri/dang-mo` để tìm lại hồ sơ bảo trì mở sau khi tải lại trang (`UC-11`) | **Lợi** (`D36-N` API), **Thịnh** (`D36-T` Web), **Khôi** (`D36-K` manifest/CI) | **D36** | Có endpoint + OpenAPI + Web tích hợp + test phân quyền `89` operation + retest `U34T-09` |
| 4 | **`D34-N` thiếu bàn giao** | Chưa có tài liệu bàn giao `D34-N` trong `backend/docs/05-delivery/` trên `develop` | **Lợi** | **D36** | Bổ sung biên bản `D34-N` đầy đủ kết quả đối chiếu luồng 4 và báo cáo |
| 5 | **Gate RC30 Android** (`D30-L`) & **Web** (`D30-T`) | Android `D30-L` KHÔNG ĐẠT; Web `D30-T` CHƯA KÝ HOÀN THÀNH; UAT Web/Android mới chạy local, phần QT Web bị chặn thiếu mật khẩu | **Long** (Android), **Thịnh** (Web), **Khôi** (cấp/xác minh tài khoản QT UAT nếu cần) | **D36–D38** | Ký đạt bản build trỏ Render/Vercel thật; chạy thông các ca QT (`U33T-15`, `U34T-10..11`) và ảnh Storage trên Android |
| 6 | **`K-136`** (`D30-K`, `K-143`) | Nhóm sinh viên chưa có quy định mượn chung gây HTTP 500 ở `/sv/toi` và 5 handler `MuonTra` | **Khôi** (ràng buộc vận hành `D38-K`) | **D38-K** | Ghi rõ quy trình kiểm tra `K-136 = 0` trong tài liệu vận hành/seed trước bàn giao |
| 7 | **`NFR-03`** (`D28-V`, `K-120`) | `p95 < 1500 ms` không đạt (`6/6` ngưỡng) trên Render free tier | **Cả nhóm** | **D36–D40** | Chốt quyết định nhóm: chấp nhận giới hạn gói miễn phí (ghi rõ vào biên bản) hoặc nâng cấp instance để đo lại |

### 5.2. Nhóm P2 — Cần sửa / xác nhận trong D36–D37

| Mã / Nguồn | Mô tả | Owner | Mục tiêu |
|---|---|---|---|
| **`D-D33T-01`** (`D33-T`) | `BienBanThuPhatScreen.tsx` giữ state `ketQua` cũ sau khi nộp phạt, hiện banner mâu thuẫn với trạng thái `BINH_THUONG` | **Thịnh** | **D36-T** |
| **`D-D33T-02`** (`D33-T`) | Khi `daMoKhoa=false` và `dsLyDoConKhoa=[]`, banner vẫn hiện "Quyền mượn vẫn bị khóa — Trạng thái quyền mượn: Bình thường" | **Thịnh** | **D36-T** |
| **`K-114` / `K-146`** | `Email__Provider=Log` trên Render Live; xác nhận hộp thư cho ca `GIU_CHO:DK-261214-000015` và chốt chính sách bật gửi mail thật | **Khôi / Nhóm** | **D37–D38** |
| **`E5`** (`D30-K`) | Kiểm tra URL ký ảnh hết hạn trên Android với Supabase Storage thật | **Long** | **D36–D37** |

### 5.3. Nhóm P3 & Câu hỏi nghiệp vụ cần chốt (`OPEN`)

- **`DF-07` (`K-144` — Khôi, `D36-K`):** Bổ sung test kiến trúc tối thiểu cho `QuanLyMuonTra.ArchitectureTests` (hiện `0` test).
- **`O-D34T-02` (Lợi, `D36-N`):** `POST /api/v1/quay/bao-tri/{ma}/hoan-thanh` khi `ngayHoanThanh < ngayLap` trả `400 DU_LIEU_KHONG_HOP_LE` cần kèm `errors.ngayHoanThanh`.
- **`O-D32T-01`, `O-D31T-01` (Thịnh, `D36-T`):** Chờ `invalidateQueries` trước khi hiện banner chuyển lượt; đo lại tốc độ chuyển trang sau lập phiếu trên `next build`.
- **Các điểm hỏi cần nhóm/owner chốt:** `O-D34T-01` (xác nhận 2 bước khi đề xuất thanh lý — Thịnh/Long), `O-D32T-02` (SV đăng ký chờ 2 lần cùng loại/phòng — Khôi/nhóm), `Q6` (thiết bị `DE_XUAT_THANH_LY` còn trong `cho-tiep-nhan-sua-chua` — Lợi), `C3/Đ4` (biên bản `DA_HUY` vẫn đếm vào `vi_pham` — Nhóm), `O1` (cửa sổ `<= 1` phút trước `J4` — Nhóm), `Q7` (khóa `doi_tuong_id` nhật ký biên bản — Khôi/Lợi).
- **Mục nền giữ nguyên từ `D30-K`:** `F-4/F-6/F-7`, `K-124`, `K-94/K-96`, `M5`, `G5`, `npm audit` `next` 16.4.3 (7 moderate).

---

## 6. Phần minh chứng còn thiếu (cần bổ sung trước D39–D40)

1. Tài liệu bàn giao **`D34-N`** (Trần Lê Đức Lợi).
2. Bằng chứng xác minh **Web trên Vercel** và **Android APK trên thiết bị/emulator trỏ Render Live + Storage thật** (đóng `D30-T`, `D30-L`, `E5`).
3. Bằng chứng chạy qua **giao diện Web QT** cho các luồng `D33-T` (hủy/điều chỉnh biên bản) và `D34-T` (`U34T-10`, `U34T-11`) + mở 5 tuyến QT05–09 trên trình duyệt (`R34-08` của `D34-L`).
4. Kết quả kiểm lại toàn bộ luồng chịu ảnh hưởng sau khi gộp các bản sửa `BR-36`, `BR-60`, `G3` thành candidate mới (ví dụ `RC36`).
5. Bộ test `QuanLyMuonTra.ArchitectureTests` (`DF-07` / `K-144`) và xác nhận cuối cùng về `NFR-03` + `K-114` (email thật).
