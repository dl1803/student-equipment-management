# Bàn giao D32-K — UAT luồng 2: hàng chờ FIFO, các mốc thời gian và outbox/lịch chạy (RC30)

- **Ngày thực hiện:** 2026-12-14 (UTC+7)
- **Người thực hiện:** Đinh Nhật Khôi (Backend)
- **Căn cứ:** `KE_HOACH_CHI_TIET_40_NGAY.md` (D32-K, mục Ngày 32), `C0-decision-register.md` (`K-140`, `K-143`, `K-146`–`K-153`)

---

## 1. Manifest

| Hạng mục | Giá trị thực tế |
|---|---|
| Nhánh thực hiện | `test/uat-luong-1` (nền `2e0f85e`) |
| `SHA_RC30` (K-140) | `87a83679271340472ee0b45abd233b61f53608dc` (0 thay đổi runtime C#) |
| `origin/main` | `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` |
| Render Live | `https://quan-ly-muon-tra-api.onrender.com` · Deploy ID: `dep-dcej2ll9el5s73au6h2g` (`Scheduler__Bat=true`, `Email__Provider=Log`) |
| CSDL UAT | Supabase #2 (`BEGIN READ ONLY … ROLLBACK` cho đối chiếu; 1 lệnh `INSERT` cho 4 SV `D32K0001`–`D32K0004` vào `truong_gia_lap.sinh_vien_truong`) |
| Giờ chạy thực tế (UTC+7) | `2026-12-14 10:15` – `10:19` (`tham_so_he_thong`: `07:00:00`–`17:00:00`, `thoi_gian_giu_cho_phut=30`, `an_han_phut=15`, `so_ngay_khoa=3`) |
| Kiểm tra K-136 trước UAT (`K-143`) | `0` nhóm sinh viên thiếu quy định mượn chung (`ma_loai IS NULL`) |

---

## 2. Dữ liệu đầu vào (`D32K`)

- **Phòng 1:** `D32K-PHONG-1` (`maPhong = 01a2728b-9a66-78b2-a649-952cb1fc3fc3`, `coSo = D32K`), **Loại 1:** `D32K-LOAI-1` (`01a2728b-a05b-724a-be22-b3ce799dd294`, `phiTreMoiNgay = 20000`), **Thiết bị:** `D32K-TB-11`
- **Phòng 2:** `D32K-PHONG-2` (`maPhong = 01a2728b-9d62-7577-a5ff-93c5f1881ce9`, `coSo = D32K`), **Loại 2:** `D32K-LOAI-2` (`01a2728b-a35d-72df-a2bc-a2a1fe28e674`, `phiTreMoiNgay = 30000`), **Thiết bị:** `D32K-TB-21`
- **Nhân viên quầy (cấp quyền cả 2 phòng):** `d32k-nv` (`D32K-NV`, `maNguoiDung = 01a2728b-ba05-7b0f-8178-55eff3cbeaf4`)
- **4 Sinh viên UAT (`DAI_HOC`, `han_the = 2028-12-31`, `DANG_HOC`):** `D32K0001`, `D32K0002`, `D32K0003`, `D32K0004`
- **Chứng từ phát sinh:**
  - Phiếu mượn Phòng 1: `PM-261214-000011` (`TRUC_TIEP`, `D32K0001`), `PM-261214-000012` (`DANG_KY_CHO`, `D32K0004`)
  - Bảo trì Phòng 2: `01a2728e-50bf-7a4c-9902-0d9b8316b321` (`BAO_TRI_DINH_KY` → `DUA_VE_SAN_SANG`)
  - Đăng ký chờ: `DK-261214-000005` (`D32K0002`, P1), `DK-261214-000006` (`D32K0003`, P1), `DK-261214-000007` (`D32K0004`, P1), `DK-261214-000008` (`D32K0002`, P2), `DK-261214-000009` (`D32K0004`, P2)

---

## 3. Kết quả chạy hàng chờ FIFO hai phòng trên Render Live + Supabase #2

| Hạng mục | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|
| **Phòng 1 — Giao trực tiếp & đăng ký chờ 3 SV** | Giao `D32K-TB-11` (`PM-261214-000011`) → khả dụng `0`; `D32K0002`, `D32K0003`, `D32K0004` đăng ký chờ | `PM-261214-000011` `DANG_MUON`, khả dụng `0`; tạo `DK-261214-000005`, `000006`, `000007` | PASS |
| **Phòng 1 — Rời danh sách (`DANG_CHO`)** | `D32K0003` rời `DK-261214-000006` → `DA_HUY`, `0` vi phạm | `DK-261214-000006` = `DA_HUY`, hàng chờ quầy còn `2` | PASS |
| **Phòng 1 — Trả thiết bị về sẵn sàng → cấp lượt FIFO** | Trả `PM-261214-000011` (`NGUYEN_VEN`) → `DK-261214-000005` lên `DA_THONG_BAO` (`+30 phút`) | `PM-261214-000011` = `DA_TRA`; `DK-261214-000005` = `DA_THONG_BAO` (`han_giu_cho = 2026-12-14T03:46:48Z`); `000007` vẫn `DANG_CHO` | PASS |
| **Phòng 1 — Từ chối nhận (`DA_THONG_BAO`) → chuyển lượt** | `D32K0002` từ chối → `DA_HUY`, `0` vi phạm; `D32K0004` lên `DA_THONG_BAO` | `DK-261214-000005` = `DA_HUY`; `DK-261214-000007` = `DA_THONG_BAO` (`han_giu_cho = 2026-12-14T03:46:55Z`) | PASS |
| **Phòng 1 — Giao từ danh sách chờ & nhận trả** | Giao `PM-261214-000012` nguồn `DANG_KY_CHO` → `DK-261214-000007` = `DA_NHAN`; trả `NGUYEN_VEN` → khả dụng `1` | `DK-261214-000007` = `DA_NHAN`, `PM-261214-000012` = `DA_TRA`, khả dụng = `1` | PASS |
| **Phòng 2 — Hoàn thành bảo trì về sẵn sàng → cấp lượt FIFO** | Lập bảo trì `01a2728e-50bf-7a4c-9902-0d9b8316b321` → hoàn thành `DUA_VE_SAN_SANG` → `DK-261214-000008` lên `DA_THONG_BAO` | `D32K-TB-21` `SAN_SANG`, `DK-261214-000008` = `DA_THONG_BAO` (`han_giu_cho = 2026-12-14T03:48:08Z`) | PASS |
| **Phòng 2 — Chuyển lượt thủ công (`chuyen-luot`) & rời lượt** | NV chuyển lượt `DK-261214-000008` → `DA_HUY`, `0` vi phạm; `DK-261214-000009` lên `DA_THONG_BAO`, rồi rời → khả dụng `1` | `DK-261214-000008` = `DA_HUY`; `DK-261214-000009` = `DA_THONG_BAO` (`03:48:13Z`) → `DA_HUY`; khả dụng = `1`; `vi_pham` cả 4 SV = `0` | PASS |

---

## 4. Outbox, độ trễ J7, mốc thời gian (J4/J5) và giới hạn hạ tầng miễn phí

### 4.1. Outbox (`thong_bao.thong_bao`) & độ trễ thực tế của J7 (`GuiEmailJob`)

| Sinh viên | Khóa chống trùng (`khoa_trung_lap`) | Kênh `UNG_DUNG` | Kênh `EMAIL` | Độ trễ J7 (`lan_thu_cuoi - thoi_diem_gui`) |
|---|---|---|---|---|
| `D32K0002` | `GIU_CHO:DK-261214-000005` | `DA_GUI` (`so_lan_thu=0`) | `DA_GUI` (`so_lan_thu=1`) | `24.65s` |
| `D32K0004` | `GIU_CHO:DK-261214-000007` | `DA_GUI` (`so_lan_thu=0`) | `DA_GUI` (`so_lan_thu=1`) | `17.66s` |
| `D32K0002` | `GIU_CHO:DK-261214-000008` | `DA_GUI` (`so_lan_thu=0`) | `DA_GUI` (`so_lan_thu=1`) | `2.54s` |
| `D32K0004` | `GIU_CHO:DK-261214-000009` | `DA_GUI` (`so_lan_thu=0`) | `DA_GUI` (`so_lan_thu=1`) | `57.19s` |
| `D32K0002` *(Http thật — duyệt phiếu)* | `DUYET:YC-261214-000006` | `DA_GUI` (`so_lan_thu=0`) | `DA_GUI` (`so_lan_thu=1`, `dep-dcfmdat6e07s73d9n6j0`) | `12.68s` *(chờ tới lúc bắt đầu thử gửi)* |
| `D32K0002` *(Http thật — cấp chỗ FIFO)* | `GIU_CHO:DK-261214-000015` | `DA_GUI` (`so_lan_thu=0`) | `DA_GUI` (`so_lan_thu=1`, `dep-dcfmdat6e07s73d9n6j0`) | `54.93s` *(chờ tới lúc bắt đầu thử gửi)* |

- Toàn bộ `4/4` lượt cấp lượt (dưới `Email__Provider=Log`, deploy `dep-dcej2ll9el5s73au6h2g`) sinh đủ `8` bản ghi outbox đúng `khoa_trung_lap`; J7 xử lý trong đúng chu kỳ quét `1 phút` (`2.54s`–`57.19s`).
- Lưu ý cách đo: `GuiEmailJob` ghi `lan_thu_cuoi` **trước** khi gọi Brevo, nên `lan_thu_cuoi - thoi_diem_gui` là **độ trễ chờ tới lúc J7 bắt đầu thử gửi**; thời điểm giao thư thực tế được đối chiếu trực tiếp tại hộp thư nhận.
- Khi bật tạm `Email__Provider=Http` trên Render (`dep-dcfmdat6e07s73d9n6j0`, cùng commit `782216fa`), cả 2 lượt gửi thật tới `D32K0002` (`email = nhatkhoi31@gmail.com`) gồm duyệt phiếu `DUYET:YC-261214-000006` (`12.68s`, người thực hiện đã xác nhận thư đến hộp thư) và cấp chỗ FIFO `GIU_CHO:DK-261214-000015` (`thoi_diem_gui = 04:33:21Z`, `lan_thu_cuoi = 04:34:16Z`, `54.93s`) đều gọi Brevo HTTP 2xx và đánh dấu `DA_GUI` (lượt `GIU_CHO:DK-261214-000015` chờ người thực hiện xác nhận thời điểm thư đến trong hộp thư `nhatkhoi31@gmail.com`).
- Ngay sau khi chạy xong 2 ca `Http`, đã **khôi phục `Email__Provider=Log`** trên cả `render.yaml` và Render Dashboard (`dep-dcfn3mq9lscs739gqoj0`) theo `K-114`/`K-146`/`K-147` vì `K-114` (xác nhận toàn bộ địa chỉ nhận trên prod do nhóm kiểm soát) vẫn đang mở.

### 4.2. Mốc thời gian J4 trên Render Live & giới hạn hạ tầng miễn phí

- **J4 (`HetHanGiuChoJob`) nhánh phiếu yêu cầu (`YC-*`) trên Render Live (`dep-dcfmdat6e07s73d9n6j0`):** Tạm đặt `ThoiGianGiuChoPhut = 1`, duyệt `YC-261214-000007` cho `D32K0003` (`hanGiuCho = 2026-12-14T04:01:24Z`), khôi phục ngay `ThoiGianGiuChoPhut = 30`. Sau nhịp quét J4: `YC-261214-000007` chuyển `HET_HAN`, `D32K0003` ghi đúng **`1` vi phạm `KHONG_DEN_NHAN`** (**PASS**).
- **J4 (`HetHanGiuChoJob`) nhánh đăng ký chờ (`DK-*` ở `DA_THONG_BAO`) trên Render Live (`dep-dcfmdat6e07s73d9n6j0`):** Tạm đặt `ThoiGianGiuChoPhut = 1`, trả `PM-261214-000015` để cấp lượt cho `DK-261214-000014` (`D32K0004`, `DA_THONG_BAO`, `hanGiuCho = 2026-12-14T04:32:53Z`) với `DK-261214-000015` (`D32K0002`) đang chờ kế tiếp, rồi khôi phục ngay `ThoiGianGiuChoPhut = 30`. Sau nhịp quét J4: `DK-261214-000014` tự chuyển `HET_HAN`, ghi đúng **`1` vi phạm `KHONG_DEN_NHAN`** (`01a272d3-97d7-7d3f-b5c7-f7681b9e1070`, `04:33:19Z`), và tự động cấp lượt cho `DK-261214-000015` (`DA_THONG_BAO`, `05:03:20Z`), sau đó `D32K0002` từ chối trả khả dụng về `1` (**PASS**).
- **Render Free (`plan: free`):** Tự ngủ sau 15 phút không có request HTTP (cold start `24.89s` đo tại D24-K), khiến `SchedulerHostedService` tạm dừng khi ngủ và giới hạn `750 giờ/tháng`.

### 4.3. Kiểm tra tự động trong phiên

| Kiểm tra | Phạm vi | Kết quả |
|---|---|---|
| `dotnet test QuanLyMuonTra.UnitTests.csproj --no-build` | Toàn bộ unit test backend | **638/638 PASSED** |
| `dotnet test QuanLyMuonTra.IntegrationTests.csproj --no-build --filter "FullyQualifiedName~HetHanGiuChoJobTests\|FullyQualifiedName~HetHanGiuChoDongThoiTests\|FullyQualifiedName~GuiEmailJobTests\|FullyQualifiedName~BoChayLichChinJobTests\|FullyQualifiedName~EmailLoiNghiepVuDaCommitTests\|FullyQualifiedName~HetHieuLucPhieuChoDuyetJobTests"` (Docker `postgres-test` sạch, `schema.sql`) | Toàn bộ J4, J5, J7, scheduler 9 job, đồng thời và outbox | **43/43 PASSED** (`9s`) |

---

## 5. Lỗi, sửa mã và trạng thái cuối

- **Sửa outbox/lịch chạy:** Không phát sinh lỗi runtime trong luồng D32-K, nên **không sửa mã C#** (`SHA_RC30` `87a83679` giữ nguyên theo `K-140`/`K-152`).
- **Trạng thái `K-114` & hộp thư thử:** `render.yaml` và Render Dashboard giữ `Email__Provider=Log` theo `K-114`/`K-146`/`K-147`. Ca gửi thật `DUYET:YC-261214-000006` đã xác nhận nhận thư; ca cấp chỗ FIFO `GIU_CHO:DK-261214-000015` đã ghi nhận `DA_GUI` trên server và chờ người thực hiện xác nhận thời điểm thư đến trong hộp thư `nhatkhoi31@gmail.com`.
- **Ghi chú J5 (`HetHieuLucPhieuChoDuyetJob` — phiếu chờ duyệt qua ngày không vi phạm):** Đã `4/4 PASSED` qua `HetHieuLucPhieuChoDuyetJobTests`; trên Render Live job chỉ kích hoạt sau mốc `00:00` UTC+7 theo đúng thiết kế (không sửa timestamp DB trực tiếp theo `K-148`).

