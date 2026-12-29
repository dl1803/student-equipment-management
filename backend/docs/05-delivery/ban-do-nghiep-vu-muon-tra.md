# Bản đồ nghiệp vụ MuonTra, kết quả chuẩn và quyết định G1, G2

Cập nhật lần đầu: 13/11/2026 · Cập nhật theo mã cuối: D38 (candidate `58d723f4`) · Chủ sở hữu: Nguyễn Đại Vương · Trạng thái: **đã hiện thực và đã kiểm thử; G1, G2 đã chốt ngày 03/12/2026 (phương án A)**

Quy ước: dữ liệu mẫu do người lập chọn, kết quả mong đợi suy ra từ công thức trong nguồn (KT 8, BR). Điều nguồn chưa nêu ghi **OPEN**. Thời gian ghi theo giờ Việt Nam (UTC+7), lưu và so sánh bằng UTC.

## 1. Phân rã MuonTra

MuonTra gồm 27 thao tác API trong tổng 88 (đối chiếu `C0-manifest-operation.csv`), sở hữu schema `muon_tra`.

| Nhóm | UC | Thao tác API | Bảng ghi | Ngày (V) | Đọc qua Contracts của |
|---|---|---|---|---|---|
| Tra cứu và dữ liệu chọn | UC-01 | `GET /sv/tra-cuu/thiet-bi`; `GET /sv/tra-cuu/thiet-bi/{maLoai}`; `GET /sv/phong-thiet-bi`; `GET /sv/loai-thiet-bi`; `GET /quay/loai-thiet-bi` | Không ghi | D05 | DanhMuc, TaiKhoan |
| Yêu cầu đặt trước và duyệt | UC-02, UC-06 | `POST /sv/phieu-yeu-cau-muon`; `GET /sv/phieu-yeu-cau-muon`; `GET /sv/phieu-yeu-cau-muon/{ma}`; `GET /quay/phieu-yeu-cau-muon`; `GET /quay/phieu-yeu-cau-muon/{ma}/kiem-tra`; `POST /quay/phieu-yeu-cau-muon/{ma}/duyet`; `POST /quay/phieu-yeu-cau-muon/{ma}/tu-choi` | `phieu_yeu_cau_muon`, `chi_tiet_yeu_cau_muon` | D06, D07, D10 | SinhVien, QuyDinh, DanhMuc, TaiKhoan, ThongBao |
| Danh sách chờ và FIFO | UC-03, UC-10 | `POST /sv/dang-ky-cho`; `GET /sv/dang-ky-cho`; `POST /sv/dang-ky-cho/{ma}/roi`; `GET /quay/danh-sach-cho`; `POST /quay/danh-sach-cho/{ma}/chuyen-luot` | `dang_ky_cho` | D12, D13 | SinhVien, DanhMuc, TaiKhoan, ThongBao |
| Giao thiết bị (ba nguồn) | UC-07 | `POST /quay/phieu-muon/kiem-tra-nguon`; `POST /quay/phieu-muon/kiem-tra-thiet-bi`; `POST /quay/phieu-muon` | `phieu_muon`, `chi_tiet_phieu_muon` | D08, D09, D10 | SinhVien, QuyDinh, DanhMuc, TaiKhoan, ThongBao |
| Lịch sử và đọc phiếu | UC-05 | `GET /sv/phieu-muon`; `GET /sv/phieu-muon/{ma}`; `GET /quay/phieu-muon`; `GET /quay/phieu-muon/{ma}`; `GET /quay/phieu-muon/qua-han-30-ngay` | Không ghi | D11 | TaiKhoan |
| Nhận trả và kiểm tra | UC-08 | `GET /quay/thiet-bi/{maThietBi}/ban-giao`; `POST /quay/phieu-muon/{ma}/ket-qua-kiem-tra` | `chi_tiet_phieu_muon`, `phieu_muon` | D14, D15, D16 | DanhMuc (chuyển tình trạng thiết bị), QuyDinh, TaiKhoan, ThongBao |

Job của MuonTra (KT 9.2): J1 `NhacHanTra` (D17), J2 `DanhDauQuaHan` (D17), J5 `HetHieuLucPhieuChoDuyet` (D17), J4 `HetHanGiuCho` (D18, D19). Tổng thao tác API: 5 + 7 + 5 + 3 + 5 + 2 = 27.

Cùng luồng nhưng **không thuộc** MuonTra (theo kế hoạch và KT):

| Thao tác | Module sở hữu | Căn cứ |
|---|---|---|
| `GET /quay/sinh-vien/the/{maThe}`; `GET /sv/toi` | SinhVien (Khôi, gói C4) | Kế hoạch D07 ghép dữ liệu qua bộ đọc D02-V và D03-K |
| `GET /quay/phieu-muon/{ma}/de-xuat-bien-ban`; các thao tác biên bản; `POST /quay/sinh-vien/{maSV}/xac-nhan-nhan-du-thiet-bi` | ViPham (Khôi) | UC-09; KT 8.6; kế hoạch D14-K |
| `GET /quay/khung-phat` | QuyDinh (Lợi) | Kế hoạch D06-N |
| `GET /quay/bao-tri/cho-tiep-nhan-sua-chua` | BaoTri (Lợi) | KT 8.1 |

MuonTra **dùng** nhưng không sở hữu: dữ liệu SV và nhóm (SinhVien), phòng, loại, thiết bị và tình trạng (DanhMuc), quy định mượn, tham số, khung phạt (QuyDinh), quyền phòng và NV (TaiKhoan), outbox thông báo (ThongBao). Không tham chiếu `ViPham`; giao tiếp qua sự kiện `GiuChoHetHan` và `IPhieuMuonReader`.

### 1.1 Sơ đồ module (theo mã cuối)

```mermaid
flowchart LR
    API["Api: TraCuuEndpoints, 27 thao tác MuonTra"]
    subgraph MT["Module MuonTra, schema muon_tra"]
        MTC["MuonTra.Contracts"]
        MTM["MuonTra: Application, Domain, Infrastructure, Jobs J1 J2 J4 J5"]
    end
    SK["SharedKernel: IClock, VnTime, IAvailabilityService, IAdvisoryLockService, IBoTinhHanTra"]
    DMC["DanhMuc.Contracts"]
    SVC["SinhVien.Contracts"]
    QDC["QuyDinh.Contracts"]
    TBC["ThongBao.Contracts"]
    TKC["TaiKhoan.Contracts"]
    VP["ViPham: TinhPhi, GhiViPhamKhongDenNhan"]
    BT["BaoTri"]
    API --> MTM
    MTM --> MTC
    MTM --> SK
    MTM --> DMC
    MTM --> SVC
    MTM --> QDC
    MTM --> TBC
    MTM --> TKC
    VP --> MTC
    BT --> MTC
    MTM -.->|GiuChoHetHanEvent qua IBoPhatSuKien| VP
    API -.->|IMuonTraReader| MTC
```

Quy tắc phụ thuộc đã xác minh trong `*.csproj`:

- `MuonTra` chỉ tham chiếu `Contracts` của `DanhMuc`, `SinhVien`, `QuyDinh`, `ThongBao`, `TaiKhoan` và `SharedKernel`; **không tham chiếu `ViPham`** (bộ tính phí `TinhPhi` nằm ở `ViPham/Domain`, MuonTra chỉ dùng `IBoTinhHanTra` của chính mình).
- Chỉ `ViPham` và `BaoTri` tham chiếu `MuonTra.Contracts`. `SinhVien` **không** tham chiếu MuonTra: số thiết bị đang cầm trong hồ sơ SV do `Api` (`LayHoSoSinhVienHandler`) ghép qua `IMuonTraReader`.
- `DanhMuc` và `BaoTri` dùng `IAvailabilityService`, `IAdvisoryLockService` ở `SharedKernel.Contracts`; hiện thực nằm ở `MuonTra/Infrastructure`.

### 1.2 Hợp đồng

| Hợp đồng | Vị trí | Hiện thực | Bên dùng | Ngữ nghĩa chính |
|---|---|---|---|---|
| `IMuonTraReader.DemThietBiDangCamAsync` | `MuonTra.Contracts` | `Infrastructure/MuonTraReader` | `Api` (`LayHoSoSinhVienHandler`), MuonTra | Đếm chi tiết phiếu mượn **chưa có kết quả** của SV; **không** tính giữ chỗ chưa giao (O5, theo BR-24) |
| `IPhieuMuonReader` | `MuonTra.Contracts` | `Infrastructure/PhieuMuonReader` | `ViPham` (đề xuất/lập biên bản, truy vấn biên bản), `BaoTri` (lập bảo trì) | Đọc phiếu mượn và thời điểm ghi nhận mất, không ghi |
| `IPortGhiNhanMat.GhiNhanMatAsync` | `MuonTra.Contracts` | `Infrastructure/PortGhiNhanMat` | `ViPham` (`LapBienBanHandler`) | Ghi kết quả `MAT` qua cùng đường `GhiDongKetQuaNhanTra` và `XetDaTra`; cần giao dịch của bên gọi |
| `IFifoService.CapLuotChoAsync` | `MuonTra.Contracts` | `Infrastructure/FifoService` | MuonTra (trả, J4, rời, chuyển lượt), `BaoTri` (hoàn thành bảo trì) | Chỉ chạy trong giao dịch; khóa tư vấn (phòng, loại); chỉ cấp khi khả dụng > 0; đầu hàng theo `(thoi_diem_dang_ky, ma_dang_ky)`; đánh lại `so_thu_tu_cho` |
| `IThamChieuMuonTraProvider` (và các provider tham chiếu của DanhMuc, QuyDinh) | `MuonTra.Contracts` | `Infrastructure/ThamChieuMuonTraProvider` | Chức năng xóa/ngưng của module khác | Cho biết thực thể có đang được MuonTra tham chiếu |
| `GiuChoHetHanEvent` | `MuonTra.Contracts` | Phát bởi J4 qua `IBoPhatSuKien` | `ViPham` (`GhiViPhamKhongDenNhanHandler : IXuLySuKien`) | Đúng **một** trong `MaYeuCau`, `MaDangKy`; xử lý **trong cùng giao dịch** của bên phát |
| `IAvailabilityService` | `SharedKernel.Contracts` | `MuonTra/Infrastructure/AvailabilityService` | `DanhMuc`, `BaoTri`, MuonTra | Khả dụng = số thiết bị `SAN_SANG` và không ngưng − số lượng yêu cầu `DA_DUYET` còn `han_giu_cho > now` − số đăng ký `DA_THONG_BAO` còn `han_giu_cho > now`, cắt tối thiểu 0 |
| `IAdvisoryLockService` | `SharedKernel.Contracts` | `MuonTra/Infrastructure/AdvisoryLockService` | `DanhMuc`, `BaoTri`, MuonTra | `pg_advisory_xact_lock` theo (phòng, loại); danh sách khóa được loại trùng và **sắp theo `MaPhong` rồi `MaLoai`** để tránh deadlock; bắt buộc có giao dịch đang mở |
| `IBoTinhHanTra` | `SharedKernel.Contracts` | `MuonTra/Domain/BoTinhHanTra` | `GiaoThietBiHandler` | Hạn trả = `min(giờ giao + thời gian mượn áp dụng, giờ đóng cửa cùng ngày giờ Việt Nam)` |
| `TinhPhi` (lớp tĩnh, không qua interface) | `ViPham/Domain/TinhPhi.cs` | — | `ViPham` | Phí trễ, bồi thường hư hỏng, mốc mất; thuộc module ViPham, tài liệu này chỉ mô tả công thức ở mục 2 |

### 1.3 Quy trình xử lý

#### 1.3.1 Giao thiết bị (`POST /quay/phieu-muon`, trả 201) theo G1 và G2

Trước khi gọi `POST` (G1, phương án A): giao diện gọi `GET /quay/sinh-vien/the/{maThe}` và **tự đối chiếu** SV trên thẻ với SV của nguồn. Khác SV hoặc `hopLe = false` thì dừng và hiển thị lý do (BR-38); **không** gọi `POST`. Backend **không nhận thông tin thẻ** trong `LapPhieuMuonRequest` và `KiemTraNguonRequest`, nên không có nhánh "khác SV" và không thêm mã lỗi mới.

Thứ tự trong `GiaoThietBiHandler` (mã lỗi → HTTP theo `MaLoiNghiepVu`):

1. Kiểm dữ liệu vào ở `Api`: nguồn ∈ {`PHIEU_YEU_CAU`, `DANG_KY_CHO`, `TRUC_TIEP`}; danh sách thiết bị không rỗng; ảnh tối đa 5 và không trùng; sai thì 400 `DU_LIEU_KHONG_HOP_LE`.
2. Mã thiết bị **trùng nhau** trong danh sách giao: 400 `DU_LIEU_KHONG_HOP_LE` (G2).
3. Xác định nguồn và quyền: nguồn không có: 404 `KHONG_TIM_THAY`; NV không có quyền phòng: 403 `PHONG_CHUA_CAP_QUYEN`. Nguồn `TRUC_TIEP`: phòng tồn tại, loại không ngưng, SV tồn tại theo `maSV` trong request.
4. Mở giao dịch; khóa dòng SV; khóa tư vấn danh sách (phòng, loại) theo thứ tự cố định.
5. Nguồn `PHIEU_YEU_CAU`/`DANG_KY_CHO`: trạng thái phải `DA_DUYET`/`DA_THONG_BAO` (sai: 409 `TRANG_THAI_KHONG_HOP_LE`) và `han_giu_cho > now` (hết: 409 `GIU_CHO_HET_HAN`).
6. Điều kiện SV, báo **lý do đầu tiên** theo thứ tự: 422 `SV_THE_HET_HAN`, `SV_KHONG_CON_THEO_HOC`, `SV_BI_KHOA_QUYEN_MUON`, `VUOT_GIOI_HAN_THIET_BI`.
7. Hạn trả: thời gian mượn áp dụng = nhỏ nhất giữa thời gian dự kiến và mức tối đa theo nhóm/loại (BR-25); chưa cấu hình giờ quầy: 409 `CHUA_CAU_HINH_GIO_QUAY`; giao từ giờ đóng cửa: 422 `GIAO_SAU_GIO_DONG_CUA`.
8. Chỉ nguồn `TRUC_TIEP`: khả dụng từng loại phải đủ, không đủ thì 409 `SO_LUONG_KHA_DUNG_THAY_DOI` (nguồn yêu cầu/đăng ký đã giữ chỗ nên không kiểm lại).
9. Mỗi thiết bị, theo thứ tự mã tăng dần: không có: 404; không `SAN_SANG` hoặc đã ngưng: 422 `THIET_BI_KHONG_SAN_SANG`; khác phòng: 422 `THIET_BI_SAI_PHONG`; loại không nằm trong nguồn: 422 `THIET_BI_SAI_LOAI`.
10. **Khớp số lượng (G2):** số thiết bị đã chọn của mỗi loại phải **đúng bằng** số lượng nguồn; thiếu hoặc thừa: 400 `DU_LIEU_KHONG_HOP_LE`, không ghi gì.
11. Ghi trong cùng giao dịch: chèn phiếu; mỗi thiết bị cập nhật có điều kiện sang `DANG_DUOC_MUON` (0 dòng: 409 `THIET_BI_DA_DUOC_GIAO`); chèn chi tiết kèm `phi_tre_moi_ngay` của loại tại thời điểm giao (BR-43); gắn ảnh; chuyển nguồn sang `DA_NHAN`; ghi nhật ký; commit.
12. Vi phạm ràng buộc duy nhất được dịch: `ux_ctpm_thiet_bi_dang_muon` thành 409 `THIET_BI_DA_DUOC_GIAO`; `uq_pm_ma_yeu_cau`, `uq_pm_ma_dang_ky` thành 409 `TRANG_THAI_KHONG_HOP_LE`.

Hệ quả của G2: **mỗi nguồn chỉ giao một lần** (phiếu mượn duy nhất theo nguồn); không có giao một phần và không có giữ chỗ phần còn lại.

#### 1.3.2 Nhận trả (`POST /quay/phieu-muon/{maPhieu}/ket-qua-kiem-tra`)

1. Danh sách kết quả không rỗng, mã phiếu đúng định dạng (400); phiếu không có (404); NV phải có quyền phòng của phiếu và của từng thiết bị (403).
2. Thiết bị phải thuộc phiếu: 422 `THIET_BI_KHONG_THUOC_PHIEU`.
3. Giao dịch: khóa SV; khóa (phòng, loại) cho các dòng `NGUYEN_VEN`; khung phạt phải tồn tại và đang dùng cho dòng có phạt (400).
4. Mỗi dòng ghi kết quả và đổi tình trạng thiết bị: `NGUYEN_VEN` → `SAN_SANG`; `HU_HONG`/`THIEU_PHU_KIEN` → `DANG_BAO_TRI_SUA_CHUA`; `MAT` → `DA_BAO_MAT` (BR-51).
5. `XetDaTra`: phiếu thành `DA_TRA` khi **mọi** chi tiết đã có kết quả (BR-53); ngược lại giữ `DANG_MUON` hoặc `QUA_HAN`.
6. Mỗi thiết bị `NGUYEN_VEN` gọi `IFifoService.CapLuotChoAsync` (chỉ thiết bị nguyên vẹn mới cấp lượt cho hàng chờ).

#### 1.3.3 Giữ chỗ, hết hạn và FIFO

- Duyệt yêu cầu: `han_giu_cho = thời điểm duyệt + thoi_gian_giu_cho_phut` (mặc định 30). Cấp lượt đăng ký chờ: cùng công thức.
- **Hiệu lực giữ chỗ:** `han_giu_cho > now`. Tại `han_giu_cho = now` giữ chỗ **đã hết hiệu lực**; khả dụng, kiểm tra giao và J4 dùng chung quy tắc này (O4, xem mục 4).
- J4 (mỗi phút): `DA_DUYET`/`DA_THONG_BAO` có `han_giu_cho <= now` → `HET_HAN`; phát `GiuChoHetHanEvent`; cấp lượt cho hàng chờ. Mỗi phần tử xử lý trong giao dịch riêng, có khóa SV và khóa (phòng, loại).
- Rời hoặc chuyển lượt đăng ký `DA_THONG_BAO` (BR-36, QĐ-35V-1 phương án A, D36-V): **trước hạn** → `DA_HUY` và cấp lượt cho người kế tiếp; **từ `han_giu_cho <= now`** → 409 `TRANG_THAI_KHONG_HOP_LE`, giữ `DA_THONG_BAO` để J4 chuyển `HET_HAN` và ghi vi phạm `KHONG_DEN_NHAN`.
- J1 nhắc hạn: phiếu `DANG_MUON` có hạn trả trong khoảng `(now, now + 1 giờ]`, không nhắc trùng. J2 quá hạn: `DANG_MUON` và `ngay_gio_hen_tra < now − an_han_phut` thành `QUA_HAN`. J5: phiếu `CHO_DUYET` gửi trước 00:00 giờ Việt Nam hôm nay thành `HET_HAN`.

## 2. Kết quả chuẩn

### 2.1 Trạng thái (KT 8.1, DDL)

| Mã ca | Trạng thái đầu | Thao tác | Kết quả mong đợi |
|---|---|---|---|
| TT-01 | Yêu cầu `CHO_DUYET` | `Duyet` | `DA_DUYET`; `ma_nv_duyet`, `thoi_diem_duyet`, `han_giu_cho` đều có giá trị (ràng buộc `ck_yc_duyet`) |
| TT-02 | Yêu cầu `DA_DUYET` | `Duyet` lần hai | 409 `TRANG_THAI_KHONG_HOP_LE` |
| TT-03 | Yêu cầu `CHO_DUYET` | `TuChoi` thiếu lý do | Không đổi trạng thái; 400 `DU_LIEU_KHONG_HOP_LE` (`TuChoiValidator`: `LyDo` không được rỗng hoặc chỉ khoảng trắng) |
| TT-04 | Yêu cầu `CHO_DUYET` | `TuChoi` có lý do | `TU_CHOI`, lưu lý do, không ghi vi phạm (BR-64) |
| TT-05 | Đăng ký `DANG_CHO` | `ThongBaoDenLuot` | `DA_THONG_BAO`; `han_giu_cho` có giá trị (`ck_dk_han_giu_cho`) |
| TT-06 | Đăng ký `DA_THONG_BAO` còn hạn (`han_giu_cho > now`) | `Roi` | `DA_HUY`; không ghi vi phạm; người kế tiếp được cấp lượt trong cùng giao dịch |
| TT-07 | Đăng ký `DA_THONG_BAO` quá hạn | `HetHan` | `HET_HAN`; phát `GiuChoHetHan` |
| TT-08 | Phiếu mượn hai chi tiết, một chi tiết đã có kết quả | `XetDaTra` | Phiếu giữ `DANG_MUON` hoặc `QUA_HAN` |
| TT-09 | Phiếu mượn hai chi tiết, cả hai đã có kết quả (một là `MAT`) | `XetDaTra` | `DA_TRA` (BR-53) |
| TT-10 | Thiết bị `SAN_SANG` | `Giao` | `DANG_DUOC_MUON` |
| TT-11 | Thiết bị `DANG_DUOC_MUON` (hai NV cùng giao một thiết bị) | `Giao` bởi giao dịch thứ hai | Giao dịch thua không ghi gì và hoàn tác. Mã lỗi quan sát được ở `D21VTuongTranhGiuChoVaGiaoTests`: 422 `THIET_BI_KHONG_SAN_SANG` (hai giao dịch cùng khóa (phòng, loại) chạy tuần tự nên giao dịch thua thấy thiết bị không còn `SAN_SANG`). KT 8, CV 6.7, API-Notes và OpenAPI ghi 409 `THIET_BI_DA_DUOC_GIAO`: mã này là lưới an toàn khi cập nhật có điều kiện trả 0 dòng hoặc vi phạm `ux_ctpm_thiet_bi_dang_muon`. **QĐ-35V-3 còn OPEN** |
| TT-12 | Thiết bị `DANG_DUOC_MUON` | Nhận trả `NGUYEN_VEN`, `HU_HONG` hoặc `THIEU_PHU_KIEN`, `MAT` | `SAN_SANG`; `DANG_BAO_TRI_SUA_CHUA`; `DA_BAO_MAT` (BR-51) |
| TT-13 | Chi tiết kết quả `MAT` | Ghi nhận | `ngay_gio_tra_thuc_te` rỗng, `ma_khung` rỗng, `ma_nv_nhan_tra` có giá trị (`ck_ctpm_ket_qua_dong_bo`) |
| TT-14 | Mọi trạng thái | Quan sát | Không tồn tại tình trạng thiết bị "Chờ xác nhận" (kế hoạch D02) |
| TT-15 | Đăng ký `DA_THONG_BAO` đã quá hạn (`han_giu_cho <= now`), J4 chưa quét | `Roi` hoặc chuyển lượt | 409 `TRANG_THAI_KHONG_HOP_LE`; giữ `DA_THONG_BAO`; J4 chuyển `HET_HAN` và ghi đúng một vi phạm `KHONG_DEN_NHAN` (BR-36, QĐ-35V-1 phương án A, D36-V) |

### 2.2 Thời gian (KT 8.5, BR-42, BR-57, BR-61)

Quy ước: `anHanPhut` = 15 (mặc định `quy_dinh.tham_so_he_thong`).

| Mã ca | Dữ liệu | Kết quả mong đợi |
|---|---|---|
| TG-01 | Hạn trả 16/11/2026 10:00; trả 10:15 | 0 ngày trễ (đúng mốc ân hạn) |
| TG-02 | Hạn trả 16/11/2026 10:00; trả 10:16 | 1 ngày (`max(1, 0)`) |
| TG-03 | Hạn trả 16/11/2026 23:50; trả 17/11/2026 00:05 | 0 ngày (đúng 15 phút) |
| TG-04 | Hạn trả 16/11/2026 23:50; trả 17/11/2026 00:06 | 1 ngày (qua nửa đêm giờ Việt Nam) |
| TG-05 | Hạn trả `2026-11-16T16:00:00Z`; trả `2026-11-16T17:30:00Z` | 1 ngày: theo giờ Việt Nam là 23:00 ngày 16 và 00:30 ngày 17. Tính theo ngày UTC sẽ ra 0 là **sai** |
| TG-06 | Hạn trả 16/11/2026 10:00; trả 19/11/2026 09:00 | 3 ngày |
| TG-07 | Hạn trả ngày lịch 14/10/2026; hôm nay ngày lịch 13/11/2026 | Chênh 30 ngày, **chưa** `> 30` nên chưa thuộc diện mất |
| TG-08 | Như TG-07, hôm nay 14/11/2026 | Chênh 31 ngày, thuộc diện quá 30 ngày |
| TG-09 | Giờ đóng cửa 21:00; giao 18:00; thời gian mượn 5 giờ | Hạn trả 21:00 (`min(23:00, 21:00)`) |
| TG-10 | Giờ đóng cửa 21:00; giao 15:00; thời gian mượn 5 giờ | Hạn trả 20:00 |
| TG-11 | Giờ đóng cửa 21:00; giao 21:00 | 422 `GIAO_SAU_GIO_DONG_CUA` |
| TG-12 | `gio_mo_cua`, `gio_dong_cua` chưa cấu hình | 409 `CHUA_CAU_HINH_GIO_QUAY` |
| TG-13 | Nhóm tối đa 5 giờ; loại A có ngoại lệ 3 giờ; phiếu gồm loại A và B | Mức áp dụng 3 giờ (nhỏ nhất theo loại, BR-25) |
| TG-14 | Phiếu yêu cầu gửi 16/11/2026 09:00, chưa duyệt | Hết hiệu lực từ 17/11/2026 00:00 giờ Việt Nam (BR-30, J5), không vi phạm |

Ghi chú: `TG-09` đến `TG-11` dùng giờ đóng cửa 21:00 làm ví dụ của kiểm thử đơn vị. Giờ quầy áp dụng thực tế được cấu hình qua `PUT /api/v1/quan-tri/cau-hinh/tham-so` (quyết định G7: 07:00 đến 17:00); seed bắt buộc để `gio_mo_cua`, `gio_dong_cua` rỗng nên chưa cấu hình thì giao thiết bị trả 409 `CHUA_CAU_HINH_GIO_QUAY` (`TG-12`).

### 2.3 Giữ chỗ và khả dụng (KT 8.2, 8.3, 9.2, BR-29 đến BR-37)

Dữ liệu nền cho GC-01 đến GC-03: phòng P, loại X có 7 thiết bị: 5 thiết bị `SAN_SANG` và `ngung_su_dung = false`; 1 thiết bị `SAN_SANG` nhưng `ngung_su_dung = true`; 1 thiết bị `DANG_DUOC_MUON`. Yêu cầu A `DA_DUYET` số lượng 2 có `han_giu_cho` 09:30:00. Đăng ký B `DA_THONG_BAO` có `han_giu_cho` 09:30:00. Yêu cầu C `CHO_DUYET` số lượng 3 và yêu cầu D `DA_NHAN` số lượng 1 không tính.

| Mã ca | Thời điểm hiện tại | Kết quả mong đợi |
|---|---|---|
| GC-01 | 09:29:59 | `khaDung = 5 − 2 − 1 = 2` |
| GC-02 | 09:30:00 (đúng hạn), J4 chưa quét | `khaDung = 5`: giữ chỗ hết hiệu lực khi `han_giu_cho <= now` (khớp `AvailabilityService` và `KhaDungVaKhoaTests`); J4 vẫn chuyển `HET_HAN`, ghi vi phạm và cấp lượt ở lần quét sau (D18-V) |
| GC-03 | 09:30:01, J4 quét chuyển `HET_HAN` | Kích hoạt cấp lượt FIFO cho người kế tiếp trong cùng giao dịch; nếu hết hàng chờ mới hoàn trả `khaDung = 5` |
| GC-04 | `khaDung = 1`, hai NV cùng duyệt yêu cầu số lượng 1 | Một thành công, một 409 `SO_LUONG_KHA_DUNG_THAY_DOI`; sau đó `khaDung ≥ 0` |
| GC-05 | Ba đăng ký `DANG_CHO` của (P, X) lúc 08:00, 08:05, 08:10; một thiết bị X về `SAN_SANG` | Đăng ký 08:00 → `DA_THONG_BAO`, `han_giu_cho` = thời điểm cấp + 30 phút; hai đăng ký còn lại giữ `DANG_CHO`; `khaDung` sau cấp = 0 |
| GC-06 | Như GC-05, đăng ký 08:00 để quá hạn | `HET_HAN`, một vi phạm `KHONG_DEN_NHAN`, đăng ký 08:05 → `DA_THONG_BAO` ngay trong cùng giao dịch |
| GC-07 | Như GC-06 nhưng không còn ai `DANG_CHO` | Không cấp lượt; `khaDung` tăng 1 |
| GC-08 | Đăng ký `DA_THONG_BAO` rời | `DA_HUY`, không vi phạm, người kế tiếp được cấp lượt trong cùng giao dịch |
| GC-09 | Chờ tại phòng Q đăng ký sớm hơn chờ tại phòng P; thiết bị về tại P | Không cấp cho đăng ký tại Q (FIFO theo từng loại, từng phòng, BR-34) |

### 2.4 Tiền (KT 8.5, 8.7, BR-43, BR-58 đến BR-60)

| Mã ca | Dữ liệu | Kết quả mong đợi |
|---|---|---|
| TI-01 | Laptop 50.000 đồng mỗi ngày và máy chiếu 30.000 đồng mỗi ngày, cùng phiếu, cả hai trễ 3 ngày, giá trị hiện hành đủ lớn | `(50.000 + 30.000) × 3 = 240.000` đồng (NFR-09) |
| TI-02 | Phí 50.000 mỗi ngày, trễ 3 ngày, giá trị hiện hành 120.000 | `min(150.000, 120.000) = 120.000` |
| TI-03 | Như TI-02, giá trị hiện hành 150.000 | 150.000 (chạm đúng trần) |
| TI-04 | Trễ trong ân hạn (0 ngày) | 0 đồng |
| TI-05 | Hư hỏng, giá trị hiện hành 100 đồng, tỷ lệ 12,5% | 12,5 làm tròn `AwayFromZero` thành 13 đồng (làm tròn về số chẵn sẽ ra 12 là **sai**) |
| TI-06 | Hư hỏng, giá trị 1.000.000 đồng, khung 15%, 40%, 80% | 150.000; 400.000; 800.000 (BR-59) |
| TI-07 | Mất, giá trị hiện hành tại thời điểm mất 8.000.000 | 8.000.000 (100%, BR-60) |
| TI-08 | Giao khi phí loại là 50.000; sau đó quản trị đổi phí loại thành 70.000 | Phiếu đã giao vẫn tính 50.000 (đọc `phi_tre_moi_ngay` của chi tiết); phiếu giao sau tính 70.000 (BR-43, KT 8.7) |
| TI-09 | Trả từng phần: thiết bị 1 trả 18/11, thiết bị 2 trả 20/11, hạn trả 16/11 | Số ngày trễ tính riêng theo thời điểm trả thực tế của từng thiết bị |

## 3. Quyết định G1 và G2 (đã chốt ngày 03/12/2026, phương án A)

Nguồn: `C0-bien-ban-quyet-dinh.md`. Đối chiếu mã: `LapPhieuMuonRequest`, `KiemTraNguonRequest` (không có trường thẻ), `GiaoThietBiHandler`, `KiemTraGiaoThietBi`.

### 3.1 G1 — SV trên thẻ và nguồn giao

Quyết định: **giao diện** đối chiếu SV trên thẻ với SV của nguồn; backend không nhận thông tin thẻ; không thêm mã lỗi.

| Mã ca | Tình huống | Kết quả theo mã cuối |
|---|---|---|
| G1-01 | Thẻ là SV-A, nguồn thuộc SV-A | Hợp lệ; giao diện cho phép lập phiếu |
| G1-02 | Thẻ là SV-A nhưng `hopLe = false` | Dừng, hiển thị `dsLyDoKhongHopLe` (BR-38). Nếu vẫn gọi `POST`, backend tự kiểm lại và trả 422 theo lý do đầu tiên (mục 1.3.1 bước 6) |
| G1-03 | Thẻ là SV-B, nguồn thuộc SV-A | Giao diện dừng, không gọi `POST`; backend không có nhánh này |
| G1-04 | Quét thẻ SV-B sau khi đã quét SV-A | Thuộc giao diện; biên bản không mô tả cách xóa ngữ cảnh nên tài liệu này không quy định |
| G1-05 | Nguồn trực tiếp | Danh tính cuối là `maSV` trong request; không có SV: 404 `KHONG_TIM_THAY` |

### 3.2 G2 — Lượng giao và giữ chỗ

Quyết định: số thiết bị giao của mỗi loại phải **đúng bằng** số lượng nguồn; thiếu hoặc thừa bị từ chối; không giao một phần.

| Mã ca | Tình huống | Kết quả theo mã cuối |
|---|---|---|
| G2-01 | Đủ số lượng, đúng loại, đúng phòng | 201; nguồn thành `DA_NHAN` |
| G2-02 | Thiếu (nguồn 2 loại X, giao 1) | 400 `DU_LIEU_KHONG_HOP_LE`; không ghi gì |
| G2-03 | Thừa (nguồn 2 loại X, giao 3) | 400 `DU_LIEU_KHONG_HOP_LE`; không ghi gì |
| G2-04 | Có thiết bị sai loại | 422 `THIET_BI_SAI_LOAI` (kiểm trước bước khớp số lượng) |
| G2-05 | Cùng một mã thiết bị xuất hiện hai lần | 400 `DU_LIEU_KHONG_HOP_LE` (kiểm đầu tiên) |
| G2-06 | Giao lại phần còn lại trên cùng nguồn | Không hỗ trợ; nguồn đã `DA_NHAN` nên 409 `TRANG_THAI_KHONG_HOP_LE` |
| G2-07 | Giữ chỗ phần chưa giao | Không phát sinh (vì không giao một phần) |
| G2-08 | Giao khi `han_giu_cho <= now` | 409 `GIU_CHO_HET_HAN` |

### 3.3 Quy tắc cho bản giả (kế hoạch D01-V)

Không còn bản giả: mọi hợp đồng ở mục 1.2 đã có hiện thực thật. Kiểm chứng bằng `DiRuntimeKhongBanGiaTests` (và `DiRuntimeDangKyChoTests`, `DiRuntimeDocPhieuMuonTests`).

## 4. Trạng thái các điểm OPEN theo mã cuối

"Đang áp dụng" nghĩa là mã đang chạy theo quyết định đó nhưng **chưa thấy biên bản nhóm** chốt trong `C0-decision-register.md`; không coi là đã duyệt.

| Mã | Nội dung | Trạng thái | Căn cứ |
|---|---|---|---|
| O1 | Vị trí C2 (khả dụng và khóa) | Đã giải quyết trong mã: hợp đồng ở `SharedKernel.Contracts`, hiện thực ở `MuonTra/Infrastructure`, đăng ký trong `AddMuonTraModule` | Mã và `*.csproj` |
| O2 | Vị trí bộ tính hạn trả; MuonTra không tham chiếu ViPham | Đã giải quyết trong mã: `IBoTinhHanTra` ở `SharedKernel.Contracts`, `BoTinhHanTra` ở `MuonTra/Domain`, `TinhPhi` ở `ViPham/Domain`. Đề xuất của D04-V: đang áp dụng, chờ nhóm xác nhận | `*.csproj`, D04-V |
| O3 | Tránh cạnh SinhVien → MuonTra | Đã giải quyết: `SinhVien` không tham chiếu MuonTra; `Api` ghép số đang cầm qua `IMuonTraReader` | `*.csproj`, `LayHoSoSinhVienHandler` |
| O4 | Hành vi tại `han_giu_cho = now` | Đang áp dụng `<=` (hết hiệu lực) cho khả dụng, giao, J4. KT 9.2 (bảng J4) còn ghi `han_giu_cho < now`: **QĐ-35V-2 còn OPEN**, chưa sửa nguồn | D18-V, D35-V |
| O5 | Giới hạn tổng có tính giữ chỗ chưa giao | Đang áp dụng: chỉ cộng số đang cầm (`DemThietBiDangCamAsync`), đọc nguyên văn BR-24 | D06-V |
| O6 | FIFO tie-break, đồng thời, `so_thu_tu_cho` | Đang áp dụng, chờ nhóm xác nhận: tie-break `(thoi_diem_dang_ky, ma_dang_ky)`; tuần tự hóa bằng khóa tư vấn; đánh lại liên tục | D13-V |
| O7 | Port MAT: ai đổi tình trạng thiết bị | Đã hiện thực: `PortGhiNhanMat` dùng chung `GhiDongKetQuaNhanTra`, thiết bị sang `DA_BAO_MAT`. Chờ nhóm xác nhận | D15-V |
| O8 | G1 và G2 | **Đã chốt** 03/12/2026, phương án A | `C0-bien-ban-quyet-dinh.md` |
| O9 | Chú thích XML trên Contracts (CV 19.2) với quy tắc không comment | Chưa có quyết định; `IPhieuMuonReader`, `MuonTraDtos` vẫn có `///`; giữ nguyên | Mã |
| QĐ-35V-1 | BR-36: rời/chuyển lượt quá hạn | Phương án A đã áp dụng ở D36-V; sổ C0 chưa có dòng này (nhờ Khôi cập nhật) | D36-V |
| QĐ-35V-2 | `<` hay `<=` tại `han_giu_cho = now` | **OPEN** | D35-V |
| QĐ-35V-3 | Mã lỗi lượt thua giao cùng thiết bị | **OPEN** (tài liệu 409 `THIET_BI_DA_DUOC_GIAO`, mã/test 422 `THIET_BI_KHONG_SAN_SANG`) | D35-V, `D21VTuongTranhGiuChoVaGiaoTests` |
