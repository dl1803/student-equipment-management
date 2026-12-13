# D31-N — Bàn giao UAT danh mục và cấu hình trong luồng mượn trả

Người lập: Trần Lê Đức Lợi · Ngày: 13/12/2026 · Giờ thực tế: 10:40–10:45 (UTC+7) · Nhánh: `feature/uat-catalog-config-borrowing` · PR: <điền sau khi tạo>

## 1. Phạm vi
UAT HTTP trên Render Live (`dep-dcej2ll9el5s73au6h2g`, commit `782216fa520d4ff1b738ea51ab7e2a87df5fc4ca` do Khôi xác nhận — chỉ cập nhật `Cors__AllowedOrigins`, không đổi logic backend so với bản `766b6d37` / RC30 `87a83679271340472ee0b45abd233b61f53608dc`) + SQL chỉ đọc trên Supabase #2 (`K-136` = 0 dòng). Không qua client Android/web. Không đổi mã production, `openapi.yaml`, `schema.sql`, tham số dùng chung. Namespace `D31N-*`, SV `24520000`.

## 2. Kết quả ca

Trạng thái chung các ca HTTP + SQL trên Render Live + Supabase #2: **Đã kiểm chứng (HTTP+SQL trên RC30)** (ngoại trừ `N10b-mo-khoa` ghi nhận chi tiết bên dưới).

| Ca | Kết quả | Mong đợi | Thực tế |
|---|---|---|---|
| N0-sv | DAT | SV BINH_THUONG, dang muon 0 | HTTP 200, BINH_THUONG, dang muon 0 |
| N0-gio-quay | DAT | co gioMoCua va gioDongCua (G7: 07:00-17:00) | mo=07:00:00, dong=17:00:00 |
| N1-cau-hinh | DAT | 200, ngoai le tang tu 1 len 3 | HTTP 200, 3 ngoai le |
| N1a-vuot-min | DAT | 422 VUOT_THOI_GIAN_MUON_TOI_DA, toi da 2 gio (nho nhat A=2,B=3,nhom=5) | HTTP 422, VUOT_THOI_GIAN_MUON_TOI_DA, Thời gian mượn tối đa cho phép là 2 giờ. |
| N1b-bang-min | DAT | 201 CHO_DUYET (2 gio = muc nho nhat) | HTTP 201, CHO_DUYET, YC-261213-000005 |
| N2a-the | DAT | quet the hop le | HTTP 200, hopLe=True |
| N2b-kha-dung-truoc | DAT | A=1, B=2 | A=1, B=2 |
| N2c-kiem-tra | DAT | duocDuyet=true | HTTP 200, duocDuyet=True |
| N2d-duyet | DAT | 200 DA_DUYET, co hanGiuCho | HTTP 200, DA_DUYET, hanGiuCho=2026-12-13T04:13:40.907693+00:00 |
| N2e-kha-dung-giu-cho | DAT | A=0, B=1 (da tru giu cho) | A=0, B=1 |
| N3a-nguon | DAT | kiem tra nguon hop le | HTTP 200, hopLe=True |
| N3b-TB-A1 | DAT | 200 (SAN_SANG, dung phong, dung loai) | HTTP 200 |
| N3b-TB-B1 | DAT | 200 (SAN_SANG, dung phong, dung loai) | HTTP 200 |
| N3c-han-tra | DAT | hanTra = min(gio giao + 2 gio, gio dong cua) | hanTra=12:43:52, mong doi=12:43:52, lech=0 giay |
| N3d-phi-luu | DAT | A1=20000, B1=50000 (phi luc giao) | A1=20000, B1=50000 |
| N3e-thiet-bi | DAT | A1,B1 DANG_DUOC_MUON; B2 SAN_SANG | A1=DANG_DUOC_MUON/10000000; B1=DANG_DUOC_MUON/6000000; B2=SAN_SANG/6000000 |
| N4a-doi-phi | DAT | 200, phiTreMoiNgay=30000 | HTTP 200, phi=30000 |
| N4b-doi-gia-tri | DAT | 200, giaTri=12000000 | HTTP 200, giaTri=12000000, ngayCapNhat=2026-12-13T03:44:11.3115392+00:00 |
| N5a-phieu-nv | DAT | A1 van 20000 (khong thanh 30000), B1 50000 | A1=20000, B1=50000 |
| N5b-phieu-sv | DAT | SV thay cung muc phi da luu | A1=20000, B1=50000 |
| N5c-gia-tri-hien-hanh | DAT | giaTriHienHanh A1 = 12000000 | A1=DANG_DUOC_MUON/12000000 |
| N6a-tra | DAT | 200 | HTTP 200 |
| N6b-phieu-da-tra | DAT | DA_TRA, phi luu A1 van 20000 | DA_TRA, A1=20000 |
| N6c-thiet-bi-san-sang | DAT | A1,B1 quay lai SAN_SANG | A1=SAN_SANG/12000000; B1=SAN_SANG/6000000 |
| N7a-nguon-truc-tiep | DAT | kiem tra nguon TRUC_TIEP hop le | HTTP 200, hopLe=True |
| N7b-han-truc-tiep | DAT | hanTra = min(giao + 2 gio [min(A=2,B=3,nhom=5)], dong cua) | lech=0 giay |
| N7c-phi-moi-ap-dung-sau | DAT | A1=30000 (phi moi, giao dich sau), B2=50000 | A1=30000, B2=50000 |
| N8a-doi-phi-B | DAT | 200, 70000 | HTTP 200 |
| N8b-doi-gia-tri-B2 | DAT | 200, 8000000 | HTTP 200 |
| N8c-phi-luu-sau-doi | DAT | B2 van 50000 (khong thanh 70000) | A1=30000, B2=50000 |
| N8d-tra-hu-hong | DAT | 200 | HTTP 200 |
| N8e-de-xuat | DAT | soTien = lamTron(8000000 x 12.50/100) = 1000000 (gia tri hien hanh luc de xuat) | HTTP 200, soTien=1000000 |
| N8f-lap-bien-ban | DAT | 201, tongTien=1000000 | HTTP 201, BB-261213-000001, tongTien=1000000 |
| N8g-doi-gia-tri-sau-lap | DAT | 200, 9000000 | HTTP 200 |
| N8h-bien-ban-khong-hoi-to | DAT | bien ban van 1000000 du gia tri hien hanh da thanh 9000000 | tongTien=1000000, soTien=1000000 |
| N10a-da-nop | DAT | 200 DA_NOP | HTTP 200, DA_NOP |
| N10b-mo-khoa | KHONG DAT | daMoKhoa=true | HTTP 200, daMoKhoa=False, BINH_THUONG |
| N10c-khoi-phuc-quy-dinh | DAT | ve dung 1 ngoai le, 2 thiet bi, 5 gio | HTTP 200, 1 ngoai le |

## 3. Đối chiếu SQL (`sql-doi-chieu.txt` giữ ngoài repo)
| Hạng mục | Mong đợi | Thực tế | Kết luận |
|---|---|---|---|
| N9-lich-su-gia-tri (A1 / B1 / B2) | A1: `10000000` → `12000000`; B1: `6000000`; B2: `6000000` → `8000000` → `9000000`, `ngay_cap_nhat` tăng dần | Khớp 6 dòng: A1 `10000000` (`03:42:58Z`) → `12000000` (`03:44:11Z`); B1 `6000000` (`03:43:01Z`); B2 `6000000` (`03:43:03Z`) → `8000000` (`03:44:56Z`) → `9000000` (`03:45:13Z`) | Đạt |
| N9-phi-luu (Phiếu 1 / Phiếu 2 & loại hiện hành) | Phiếu 1: A1 `20000`, B1 `50000`; Phiếu 2: A1 `30000`, B2 `50000`; loại hiện hành: A `30000`, B `70000` | `PM-261213-000009`: A1 `20000` (`NGUYEN_VEN`), B1 `50000` (`NGUYEN_VEN`); `PM-261213-000010`: A1 `30000` (`NGUYEN_VEN`), B2 `50000` (`HU_HONG`); loại A `30000`, B `70000` | Đạt |
| N9-bien-ban (Giá trị tại mốc lập / hiện hành) | `gia_tri_tai_moc_lap = 8000000`, `gia_tri_hien_hanh = 9000000`, `so_tien = 1000000` (`12.50%`) | `BB-261213-000001` (`ngay_lap = 03:45:10Z`): `tong_tien = 1000000`, `so_tien = 1000000`, `ty_le_phan_tram = 12.50`, `gia_tri_tai_moc_lap = 8000000`, `gia_tri_hien_hanh = 9000000` | Đạt |

## 4. Lỗi
Không phát sinh lỗi thuộc bốn module (`DanhMuc`, `QuyDinh`, `BaoTri`, `BaoCao`).

Ghi nhận ở bước dọn dẹp `N10b-mo-khoa`: `POST /api/v1/quay/bien-ban-vi-pham/BB-261213-000001/da-nop` (`N10a-da-nop`) đã tự đưa SV `24520000` về `BINH_THUONG` (biên bản `HU_HONG` không giữ thiết bị chưa trả), nên khi gọi tiếp `POST /api/v1/quay/sinh-vien/24520000/xac-nhan-nhan-du-thiet-bi`, API trả `HTTP 200` với `daMoKhoa=False` và `trangThaiQuyenMuon=BINH_THUONG`.

## 5. Dữ liệu còn lại trên DB #2 (K-133)
- 1 phòng: `D31N-PHONG-1` (`01a26d7f-1989-7ccb-ab78-5852ce414211`)
- 2 loại thiết bị (đã ngưng sử dụng): `D31N-LOAI-A` (`01a26d7f-1de7-7399-b738-9f03dab713f2`, phí `30000`), `D31N-LOAI-B` (`01a26d7f-210c-7a28-9bd3-54b31f5bbf9b`, phí `70000`)
- 3 thiết bị (đã ngưng sử dụng): `D31N-TB-A1` (`SAN_SANG`, giá trị `12000000`), `D31N-TB-B1` (`SAN_SANG`, giá trị `6000000`), `D31N-TB-B2` (`DANG_BAO_TRI_SUA_CHUA`, giá trị `9000000`)
- Lịch sử giá trị (6 dòng), 1 phiếu yêu cầu (`YC-261213-000005`), 2 phiếu mượn (`PM-261213-000009`, `PM-261213-000010`), 1 biên bản `DA_NOP` (`BB-261213-000001`), thông báo/nhật ký
- SV `24520000` đã về `BINH_THUONG`; quy định nhóm `DAI_HOC` đã khôi phục (1 ngoại lệ, 2 thiết bị, 5 giờ); NV `d31n-nv` (`01a26d7f-418d-7b67-bf33-e02f4d39f563`) đã khóa.

## 6. Chưa kiểm chứng / BLOCKED
- Qua client Android/web RC30: Chưa kiểm chứng (`D30-T` chưa có bàn giao trong repo; `D30-L` smoke chạy trên API cục bộ).
- Ca giao sau giờ đóng cửa (`N3-sau-gio-dong-cua`): Chưa chạy trên deployed (UAT chạy lúc 10:40–10:45 UTC+7 trong giờ quầy `07:00–17:00`, không đổi tham số dùng chung; mức cô lập đã có `BoTinhHanTraTests`, `GiaoThietBiTests`).
- G3 (UC-11 tìm lại hồ sơ bảo trì mở): làm ở D36-N (`K-142`).
- Email thật: BLOCKED (`K-114`, `K-146`).
- Trả trễ/mất/nộp phạt: thuộc D33.
- `N10b-mo-khoa`: KHONG DAT theo điều kiện `daMoKhoa=true` vì `N10a-da-nop` đã đưa SV về `BINH_THUONG` trước đó (thực tế `HTTP 200, daMoKhoa=False, BINH_THUONG`).

## 7. Chốt ngày 31
| Mục | Ghi |
|---|---|
| Giờ thực tế | 10:40–10:45 (UTC+7) ngày 13/12/2026 |
| PR / CI / review | <điền sau khi tạo PR>; người review: Khôi (N review K theo quy ước) |
| Build/test evidence | `%TEMP%\d31n` (ngoài repo) + bảng mục 2 và mục 3 |
| BLOCKED | Email thật (`K-114`, `K-146`); client web/Android trên deployed chưa kiểm chứng trong D31-N |
| Dependencies D32 | D32-N cần D30-N: đã có. D32-N dùng hàng chờ hai phòng, bảo trì, ngưng/xóa khi giữ chỗ: cần dữ liệu `D32V-*` của Vương và thiết bị `D31N` đã ngưng không bị dùng lại |
