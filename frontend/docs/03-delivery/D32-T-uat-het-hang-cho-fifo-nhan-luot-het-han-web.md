# D32-T — UAT hết hàng, chờ FIFO, nhận lượt và hết hạn — phía web

Cập nhật: 13/12/2026 · Người lập: Thịnh (FE web)

Nguồn: `BANG_THEO_DOI_40_NGAY.md` D32-T; UF-E2E-02 (`User-Flows.md`); `UI-Screens.md` SCR-NV-04…09, SCR-NV-13; BR-33…BR-37; đối ứng Android `D32-L-uat-het-hang-cho-fifo-nhan-luot-het-han-android.md`. Bằng chứng thô (JSON API) ở `%TEMP%\d32t`, ngoài repo.

Quy ước kết quả: **Đạt · Không đạt · Chưa chạy · Bị chặn · Chưa kết luận**. Mọi dòng **Đạt** là quan sát thật trên web và API, không dùng fixture hay mock.

**Kết luận: Đạt 14/14 ca đã chạy; 1 ca Chưa chạy (hết hạn giữ chỗ, xem mục 3 và 7).** Không phát hiện lỗi chức năng web. Có 2 quan sát (mục 5).

---

## 1. Môi trường

| Hạng mục | Giá trị |
|---|---|
| Nhánh / commit | `test/web-uat-d32t` trên `origin/develop` `e8185df` (cùng bản đã chạy D31-T) |
| Web | `next dev` cục bộ `http://localhost:3000`, khung nhìn 1440 × 900; hai tab cùng đăng nhập NV để thử dữ liệu cũ |
| Backend | Cục bộ `http://localhost:5283` |
| CSDL | Supabase môi trường test (`mpmm…`), dùng chung với nhóm |
| Ngày chạy | 13/12/2026, 14:32–14:51 (giờ quầy 07:00–17:00, `thoiGianGiuChoPhut=30`) |
| Vai trò NV | Web RC30, tài khoản `nvthu01` (cấp Phòng Thiết bị A) |
| Vai trò SV đối ứng | API SV (`24520001`), cùng endpoint Android RC30 dùng |
| Thiết bị | `TEST-LAP-002` (Laptop thử 002). Phòng A chỉ có 1 Laptop sẵn sàng nên mượn 1 chiếc là hết hàng |

Chỉ có một tài khoản SV thử nghiệm được phép dùng (`24520001`). Vì vậy hàng chờ FIFO được dựng bằng hai đăng ký của cùng SV đó; thứ tự vẫn do máy chủ cấp và kiểm được.

---

## 2. Chứng từ và dòng thời gian

| Mốc | Thời điểm API (UTC) | Giờ VN | Ghi chú |
|---|---|---|---|
| SV đăng ký chờ khi còn hàng | — | 14:33 | HTTP `422` `CON_HANG_KHONG_DANG_KY_CHO` |
| NV mượn trực tiếp `PM-261213-001491` trên web | — | 14:36 | Laptop khả dụng về `0` |
| SV đăng ký `DK-261213-000260` | `07:36:43.036639Z` | 14:36 | `DANG_CHO`, thứ tự `1` |
| SV đăng ký `DK-261213-000261` | `07:36:49.202535Z` | 14:36 | `DANG_CHO`, thứ tự `2` |
| NV nhận trả `PM-…1491` Nguyên vẹn trên web | — | 14:38 | Máy chủ giữ chỗ cho `DK-…260` |
| Thông báo `THIET_BI_CHO_SAN_SANG` cho `DK-…260` | `07:38:19.156067Z` | 14:38 | Hạn giữ chỗ `08:08:18Z` (15:08) |
| NV chuyển lượt `DK-…260` trên web (tab 1) | — | 14:39 | `DK-…260` `DA_HUY`; `DK-…261` được giữ đến `08:09:23Z` (15:09) |
| NV chuyển lượt `DK-…260` từ tab 2 (dữ liệu cũ) | — | 14:40 | HTTP `409` |
| NV giao theo nguồn Danh sách chờ, lập `PM-261213-001492` | `07:43:02.731115Z` | 14:43 | `DK-…261` `DA_NHAN` |
| NV nhận trả `PM-…1492` Nguyên vẹn trên web | `07:44:28.535059Z` | 14:44 | Laptop khả dụng về `1` |
| Dựng lại bằng API NV: mượn trực tiếp `PM-261213-001493`, SV đăng ký `DK-261213-000262`, trả | — | 14:49–14:50 | `DK-…262` được giữ đến `08:20:05Z` (15:20) |
| NV chuyển lượt `DK-…262` trên web, hàng chờ rỗng | — | 14:50 | `DA_HUY`; Laptop khả dụng về `1` |

---

## 3. Bảng ca U32T-01…U32T-15

| Ca | Màn hình / cách | Expected | Actual | Đối chiếu API | Kết quả |
|---|---|---|---|---|---|
| U32T-01 | API SV, NV | Nền sạch: SV `BINH_THUONG`, `0/2`; Laptop, Máy chiếu phòng A khả dụng `1`; danh sách chờ NV rỗng | Đúng như expected. Mốc đếm SV: `dk=2`, `pm=6`, `tb=17`, `vp=5`; NV `tongSo=0` | `U32T-01_*.json` | Đạt |
| U32T-02 | API SV | Còn hàng → không cho đăng ký chờ (BR-33) | HTTP `422`, `maLoi=CON_HANG_KHONG_DANG_KY_CHO` | `U32T-02_dk_con_hang.json` | Đạt |
| U32T-03 | Web SCR-NV-04 → 07, nguồn "Mượn trực tiếp" | Lập phiếu mượn trực tiếp làm hết hàng | Nguồn liệt kê Laptop `1`, Máy chiếu `1`; "Kiểm tra nguồn" → "Hợp lệ". Sau xác nhận: "Đã lập phiếu mượn PM-261213-001491", hẹn trả 17:00 (giờ đóng cửa, do máy chủ tính), `Đang mượn` | SV đọc chi tiết loại Laptop: `soLuongKhaDung=0`, `ngayDuKienCoSan=10:00Z` | Đạt |
| U32T-04 | API SV | Hết hàng → đăng ký chờ được, thứ tự FIFO do máy chủ cấp | `DK-…260` thứ tự `1`, `DK-…261` thứ tự `2`, cả hai `DANG_CHO` | `U32T-03_sv_dk_A.json`, `U32T-03_sv_dk_trung.json` | Đạt |
| U32T-05 | Web SCR-NV-13 | Danh sách chờ hiện đúng thứ tự, trạng thái, chưa có nút chuyển lượt cho đăng ký `Đang chờ` | Hai dòng `Laptop · Phòng Thiết bị A`, số thứ tự `1`, `2`, `Đang chờ`, hạn giữ chỗ `—`, không có nút thao tác | Khớp U32T-04 | Đạt |
| U32T-06 | Web SCR-NV-08 → 09 | Nhận trả Nguyên vẹn → máy chủ giữ chỗ cho người đứng đầu, không trả về khả dụng (BR-35) | "Đã ghi kết quả kiểm tra", phiếu `Đã trả`. Màn NV-13 tải lại: `DK-…260` `Đã thông báo`, hạn 15:08, có nút "Chuyển lượt"; `DK-…261` lên thứ tự `1` | SV: `DK-…260` `DA_THONG_BAO`, `hanGiuCho=08:08:18Z`; thông báo `THIET_BI_CHO_SAN_SANG` mới (`tb` 17→18); khả dụng Laptop vẫn `0` | Đạt |
| U32T-07 | Web SCR-NV-13 | Hộp xác nhận chuyển lượt nêu đúng hệ quả | Hộp "Chuyển lượt" nêu SV, loại, phòng và "Đăng ký chuyển Đã hủy, không tính vi phạm. Sinh viên kế tiếp được giữ chỗ và thông báo; nếu không còn ai chờ, số lượng trở lại khả dụng." Khi đang gửi, nút đổi thành "Đang xử lý" | — | Đạt |
| U32T-08 | Web SCR-NV-13 (tab 1) | Chuyển lượt → đăng ký hủy, không vi phạm, người kế tiếp được giữ chỗ (BR-36c) | `POST …/DK-261213-000260/chuyen-luot` HTTP `200`. Banner "Đã chuyển lượt: … chuyển Đã hủy, không tính vi phạm." Bảng cập nhật còn một dòng `DK-…261` `Đã thông báo`, hạn 15:09 (xem O-D32T-01 về độ trễ) | NV: `tongSo=1`, `DK-…261` `DA_THONG_BAO`, `hanGiuCho=08:09:23Z`; SV: thông báo mới (`tb` 18→19), `vp` giữ `5` | Đạt |
| U32T-09 | Web SCR-NV-13 (tab 2, chưa tải lại) | Thao tác trên dữ liệu cũ → API `409`, web báo trạng thái đã đổi và tải lại, không tự đoán trạng thái | `POST …/DK-261213-000260/chuyen-luot` HTTP `409`. Banner cảnh báo "Đăng ký không còn ở trạng thái Đã thông báo (đã nhận, hết hạn hoặc đã chuyển lượt). Danh sách đã tải lại theo trạng thái mới." Bảng tải lại về đúng trạng thái máy chủ (`DK-…261`, hạn 15:09) | Khớp U32T-08 | Đạt |
| U32T-10 | Web SCR-NV-04 → 05, nguồn "Danh sách chờ" | Giao bắt đầu ở bước thẻ; nguồn chỉ liệt kê đăng ký đang được giữ chỗ của phòng, đánh dấu SV đang giao; kiểm tra nguồn hợp lệ | Bảng "Đăng ký chờ của phòng": một dòng `24520001 (sinh viên đang giao)`, Laptop, hạn 15:09, `Đã thông báo`. "Kiểm tra nguồn" → "Hợp lệ", cần giao `Laptop × 1`, sẵn sàng `1` | — | Đạt |
| U32T-11 | Web SCR-NV-06 → 07 | Lập phiếu từ lượt chờ → đăng ký `DA_NHAN`, phiếu gắn mã đăng ký | "Đã lập phiếu mượn PM-261213-001492", mượn 14:43, hẹn trả 17:00, `Đang mượn`, tình trạng ban đầu đúng chữ đã nhập | SV: `PM-…1492` `DANG_MUON`, `maDangKy=DK-261213-000261`; `DK-…261` `DA_NHAN`; NV danh sách chờ `tongSo=0`; `vp` giữ `5` | Đạt |
| U32T-12 | Web SCR-NV-08 → 09 | Trả khi hàng chờ rỗng → khả dụng về `1` | `PM-…1492` `Đã trả`, Nguyên vẹn | `DA_TRA`, `NGUYEN_VEN`; Laptop khả dụng `1` | Đạt |
| U32T-13 | Web SCR-NV-13 | Chuyển lượt khi không còn ai chờ → số lượng trở lại khả dụng | Bối cảnh dựng bằng API NV (`PM-…1493` mượn trực tiếp, `DK-…262`, trả Nguyên vẹn → `DK-…262` giữ đến 15:20). Trên web: "Chuyển lượt" → banner thành công, bảng "Không có đăng ký chờ" | SV: `DK-…262` `DA_HUY`; Laptop khả dụng `1`; `vp` giữ `5` | Đạt |
| U32T-14 | API SV + trình duyệt | Trạng thái cuối sạch, không lộ token, web không tự tính trạng thái | SV `BINH_THUONG`, `0/2`. Laptop khả dụng `1`, NV danh sách chờ rỗng. Mốc đếm: `dk=5` (+3), `pm=9` (+3), `tb=20` (+3), `vp=5` (+0). Mọi trạng thái, hạn giữ chỗ, hẹn trả, số thứ tự trên web lấy từ phản hồi API (đối chiếu từng ca). 38 tệp bằng chứng: 0 tệp chứa `eyJ` hay mật khẩu | `U32T-09_*.json`, `U32T-11_*.json` | Đạt |
| U32T-15 | — | Quá 30 phút giữ chỗ → `HET_HAN`, ghi 1 vi phạm `KHONG_DEN_NHAN`, chuyển lượt (BR-36d) | Không chạy. Lý do ở mục 7 | — | Chưa chạy |

Đồng bộ giữ chỗ và outbox (bước 3 của gói việc): ở mọi lần cấp lượt (U32T-06, U32T-08, dựng U32T-13), `hanGiuCho` trên đăng ký và giờ trong nội dung thông báo `THIET_BI_CHO_SAN_SANG` trùng nhau (ví dụ `08:08:18Z` và "giữ chỗ đến 15:08"), thông báo có ngay khi gọi lại API. Web không đọc outbox; web chỉ hiển thị `trangThai` và `hanGiuCho` từ `GET /quay/danh-sach-cho`.

---

## 4. Khớp với Android (D32-L)

SV dùng cùng endpoint Android RC30 (`sv/dang-ky-cho`, `sv/thong-bao`, `sv/tra-cuu/thiet-bi/{maLoai}`, `sv/phieu-muon/{ma}`). Trạng thái, thứ tự chờ và hạn giữ chỗ web hiển thị trùng giá trị các endpoint SV trả về.

Trong phiên này **chưa mở app Android** để chụp màn danh sách chờ và thông báo của SV cho `DK-261213-000260…262` (Chưa chạy). D32-L đã kiểm các màn đó trên Android với dữ liệu của D32-L.

---

## 5. Lỗi và quan sát

| ID | Ca | Nội dung | Mức | Owner | Kết quả |
|---|---|---|---|---|---|
| — | — | Không phát hiện lỗi chức năng web trong 14 ca đã chạy | — | — | — |
| O-D32T-01 | U32T-08 | Sau khi chuyển lượt thành công, banner "… Danh sách đã tải lại." hiện ngay, nhưng bảng còn giữ dữ liệu cũ khoảng 3 giây tới khi lần tải lại xong. Nguyên nhân trong mã: `useChuyenLuotMutation.onSuccess` gọi `invalidateQueries` không chờ rồi gọi `onThanhCong` ngay (`features/quay/danh-sach-cho/hooks.ts`). Trong thời gian đó nút "Chuyển lượt" ở dòng cũ vẫn bấm được; nếu bấm thì nhận `409` và được xử lý đúng như U32T-09. Không sai dữ liệu. Đề xuất: chờ tải lại xong mới hiện banner, như nhánh lỗi `409` đang làm | Nhẹ | Thịnh | Ghi nhận, sửa ở gói việc sửa lỗi UAT |
| O-D32T-02 | U32T-04 | Một SV đăng ký chờ cùng loại, cùng phòng hai lần, cả hai đều được nhận (`DK-…260`, `DK-…261`). BR-33…BR-37 không cấm, nên không phải lỗi. Cần BE/BA xác nhận đây là hành vi mong muốn | Hỏi | Khôi (BE) | Chưa kết luận |

---

## 6. Tác động dữ liệu (CSDL test dùng chung)

- Đăng ký chờ mới: `DK-261213-000260` (`DA_HUY`), `DK-261213-000261` (`DA_NHAN`), `DK-261213-000262` (`DA_HUY`).
- Phiếu mượn mới: `PM-261213-001491`, `PM-261213-001492`, `PM-261213-001493` (đều `DA_TRA`, `TEST-LAP-002` `NGUYEN_VEN`).
- 3 thông báo `THIET_BI_CHO_SAN_SANG` cho SV `24520001`. Không phát sinh vi phạm hay biên bản.
- `TEST-LAP-002` về Sẵn sàng; Laptop phòng A khả dụng `1`; danh sách chờ rỗng. Không đổi cấu hình hay seed; không sửa trực tiếp CSDL.

---

## 7. Giới hạn kiểm chứng

1. **Hết hạn giữ chỗ (U32T-15) chưa chạy.** Ca này cần chờ đủ 30 phút và sẽ ghi một vi phạm `KHONG_DEN_NHAN` cho SV `24520001`, tài khoản thử nghiệm duy nhất cả nhóm dùng chung, làm lệch mốc cho UAT vi phạm D33. D32-L đã chạy ca này trên Android/backend. Có thể chạy riêng khi nhóm đồng ý, hoặc khi có thêm tài khoản SV thử nghiệm.
2. Hàng chờ FIFO dựng bằng hai đăng ký của cùng một SV (mục 1), chưa kiểm thứ tự giữa hai SV khác nhau.
3. Bối cảnh U32T-13 dựng bằng API NV (cùng endpoint web gọi); thao tác cần kiểm (chuyển lượt) chạy trên web.
4. Web chạy bằng `next dev` cục bộ, chưa chạy trên bản `next build` hay Vercel.
5. Vai trò SV thao tác bằng API SV, không qua app Android (mục 4). Không truy vấn trực tiếp CSDL; mọi đối chiếu qua API.

---

## 8. Đề xuất cập nhật cột Theo dõi

- **Trạng thái D32-T:** Hoàn thành UAT (14/14 ca đã chạy Đạt, 1 ca Chưa chạy), chờ review.
- **PR/build/test evidence:** nhánh `test/web-uat-d32t`; chứng từ `DK-261213-000260…262`, `PM-261213-001491…1493`; `%TEMP%\d32t` (38 tệp JSON).
