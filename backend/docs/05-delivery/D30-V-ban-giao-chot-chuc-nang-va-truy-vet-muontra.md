# D30-V — Bàn giao chốt chức năng và truy vết MuonTra

Người lập: Nguyễn Đại Vương · Ngày: 12/12/2026 · Giờ thực tế: chưa chốt (kế hoạch 3 giờ gồm họp tuần 45–60 phút) · Trạng thái: chờ review

## 1. Phạm vi đã làm
- Đã làm: hồi quy MuonTra (ba nguồn giao, bốn kết quả trả, FIFO, J1/J2/J4/J5) trên PostgreSQL test; đối chiếu truy vết UC/FR/BR/27 thao tác/job/port; kê dữ liệu UAT; ghi lỗi chặn còn mở.
- Không đổi: mã production, `openapi.yaml`, `schema.sql`, migration, `Program.cs`, `render.yaml`, CI, mã/test của module khác.
- Không nhận sở hữu: SinhVien, DanhMuc, QuyDinh, BaoTri, BaoCao, ViPham (kể cả `TinhPhi.cs`, chỉ chạy test).
- Nhánh: `feature/borrowing-freeze-and-traceability` (tách từ `origin/develop` tại `87a8367`).
- Ghi chú: `ban-do-nghiep-vu-muon-tra.md` còn dòng đầu "chưa có bản hiện thực" (13/11/2026); không còn đúng, tài liệu này thay thế.

## 2. Bản ứng viên MuonTra
| Mục | Giá trị |
|---|---|
| Commit đã kiểm (`git rev-parse HEAD`) | `87a83679271340472ee0b45abd233b61f53608dc` |
| Quan hệ với RC30 của Khôi | ứng viên tạm trên `origin/develop` (`87a8367`) — chờ Khôi chốt SHA RC30 ở D30-K (Q1) |
| D29-V, D29-N (mã `IAuditable`), D29-K trong commit này | D29-V: Có (PR #167); D29-N (mã `IAuditable`): Có (PR #166); D29-K: Có (PR #171) |
| .NET SDK | `9.0.321` |
| DB test | Supabase #1 (đã xác nhận ở A6; không ghi chuỗi kết nối) |
| API deployed (Render Live SHA, deploy id) | CHƯA KIỂM CHỨNG — chờ Khôi cung cấp |
| Hash `schema.sql` (SHA-256) | `5A334746DD053A1E2F7E4EC184D7ADC14FC1BA591FE950CF033F8780235208A1` — khớp baseline C0 |
| Hash `openapi.yaml` backend / web / android | `CB5EA486A939519E89F515F38F52607A1CBED6C2B2BE948DCA4618845192094C` / `D7C5F1250C6CD395A3A0233B3A2D741C8B5930860F04EFE5343444D6D669300F` / `C9EAE1AE9920E592F742CB7F5BDF07DE88CCC374FA04D4DCEEE70C2678895049` |
| Thao tác MuonTra / manifest | 27 (12 sv + 15 quay) / 88 `DA_CAI` |
| Bộ tệp dữ liệu thử MuonTra | 17 tệp `*.sql`, 17/17 có trong csproj |

## 3. Kết quả hồi quy (trên commit mục 2)
| Hạng mục | Lệnh | Kết quả |
|---|---|---|
| Định dạng | `dotnet format --verify-no-changes --no-restore` | exit `0` |
| Build Release | `dotnet build -c Release --no-restore` | `0 Warning(s), 0 Error(s)` |
| Unit toàn bộ | `dotnet test tests\QuanLyMuonTra.UnitTests -c Release --no-build` | Passed `638` / Failed `0` / Skipped `0` |
| Unit MuonTra / TinhPhi* | lọc theo `testName` trong TRX | `221` / `53` (mốc D29-V tại `49aa3be`: 221 cho MuonTra) |
| Integration MuonTra | `--filter "FullyQualifiedName~QuanLyMuonTra.IntegrationTests.MuonTra"` | Passed `366` / Failed `0` / Skipped `0` (mốc D29-V: 366 / 0 / 0) |
| Kiểm chéo (Lợi/Khôi): ProviderThamChieu*, TraThietBiLapBienBanThat, DiRuntimeViPhamKhongBanGia | filter ở B4 | `11 đạt / 0 lỗi` |

| Nhóm yêu cầu | Tổng | Đạt | Lỗi | Bỏ qua | Lớp thiếu |
|---|---:|---:|---:|---:|---|
| A — Ba nguồn giao | 64 | 64 | 0 | 0 | — |
| B — Bốn kết quả trả | 54 | 54 | 0 | 0 | — |
| C — FIFO | 45 | 45 | 0 | 0 | — |
| D — Job J1 J2 J4 J5 | 36 | 36 | 0 | 0 | — |
| E — Tương tranh NFR-06 (D21/D22) | 29 | 29 | 0 | 0 | — |
| F — Reader / Port / Runtime thật | 40 | 40 | 0 | 0 | — |
| G — Yêu cầu, duyệt, tra cứu | 77 | 77 | 0 | 0 | — |
| H — Hợp đồng JSON, ảnh, lịch sử phí | 17 | 17 | 0 | 0 | — |

Lớp ngoài 8 nhóm trong `MuonTra`: `DuLieuThuD14Tests` (`1/1`), `ViTriSanSangTests` (`3/3`), đều `0` lỗi và `0` bỏ qua (tổng `366/366`).
Lần chạy lại (nếu có lỗi hạ tầng): Không có (chạy đạt ngay lần đầu).
Mức kiểm chứng: PostgreSQL test thật, đồng hồ giả/scheduler theo từng test, HTTP qua Host test. **Không** gồm: deployed Render, email thật, Android/web thật (thuộc D31–D34).

## 4. Truy vết

### 4.1 UC → FR → BR → thao tác/thành phần → nhóm test
| UC | FR (kế hoạch 7.2) | BR (kế hoạch 7.3, phần V) | Thao tác (#) / thành phần | Nhóm test mục 3 |
|---|---|---|---|---|
| UC-01 Tra cứu | FR-01, FR-02 | BR-01, 03, 16, 19, 20 | #9, #10, #23, #24, #30 | G, E |
| UC-02 Đặt trước | FR-03, FR-04 | BR-01, 21–26, 66 | #11, #12, #13 | G |
| UC-03 Đăng ký/rời chờ | FR-05, FR-29 | BR-33, 36, 37, 64, 68 | #14, #15, #16 | C |
| UC-05 Lịch sử | FR-32 | BR-06, 41, 61, 80 | #17, #18, #31, #33, #44 | F, H |
| UC-06 Duyệt/từ chối | FR-30 | BR-22, 28, 29 | #25–#28 | G, E |
| UC-07 Giao ba nguồn | FR-08, 10, 11, 31 | BR-01, 03, 12, 13, 15, 16, 23, 24, 25, 38–44, 66 | #37, #38, #32 | A, E, H |
| UC-08 Nhận trả | FR-12, 13, 36 | BR-01, 03, 15, 48–54 | #39, #40; `IPortGhiNhanMat` | B, F |
| UC-09 (bộ tính phí D04) | FR-14, 15, 43 | BR-17, 25, 42, 57–60 | `TinhPhi`, `BoTinhHanTra`, `QuyTacNhanTra` | unit `TinhPhi*`, `BoTinhHanTraTests`, `QuyTacNhanTraTests`; H |
| UC-10 FIFO | FR-06, FR-28 | BR-32, 34–37 | #45, #46; `IFifoService`; J4 | C, D, E |
| UC-17 Theo dõi tự động | FR-09, 24, 41 | BR-30, 31, 64, 75, 76, 78 | J1, J2, J5, J4 | D |

Mức bằng chứng theo BR (điền từ C4): có nhãn BR trong test: `BR-06, BR-16, BR-20, BR-24, BR-30, BR-40, BR-57, BR-58, BR-61, BR-66` (10/52); gián tiếp qua ca UC (nhóm test mục 4.1): `BR-01, BR-03, BR-12, BR-13, BR-15, BR-17, BR-19, BR-21, BR-22, BR-23, BR-25, BR-26, BR-28, BR-29, BR-31, BR-32, BR-33, BR-34, BR-35, BR-36, BR-37, BR-38, BR-39, BR-41, BR-42, BR-43, BR-44, BR-48, BR-49, BR-50, BR-51, BR-52, BR-53, BR-54, BR-59, BR-60, BR-64, BR-68, BR-75, BR-76, BR-78, BR-80` (42/52); chưa có ca riêng: không có (0/52).
Các BR hoãn theo kế hoạch (BR-27, 45–47, 55, 77) không thuộc bảng này.

### 4.2 27 thao tác MuonTra
Kết quả mỗi dòng = **Đạt** nếu mọi lớp trong cột "Test chính" có `Loi = 0` ở mục 3 (lớp unit tra trong `unit.trx`). `D27VHopDongJsonHttpTests` và `MuonTraDoiChieuOpenApiTests` kiểm JSON/route/chính sách cho cả nhóm.

| # (kế hoạch 7.4) | Thao tác | Handler | Chính sách | Test chính | Kết quả |
|---:|---|---|---|---|---|
| 9 | GET /sv/tra-cuu/thiet-bi | TraCuuThietBiHandler | SinhVien | TraCuuThietBiTests, TraCuuHttpTests; unit BoLocTraCuuTests | Đạt |
| 10 | GET /sv/tra-cuu/thiet-bi/{maLoai} | TraCuuThietBiChiTietHandler | SinhVien | TraCuuThietBiTests, TraCuuHttpTests | Đạt |
| 11 | POST /sv/phieu-yeu-cau-muon | GuiYeuCauMuonHandler | SinhVien | YeuCauMuonSvTests, YeuCauMuonSvHttpTests; unit KiemTraDieuKienGuiYeuCauTests, PhieuYeuCauMuonTests | Đạt |
| 12 | GET /sv/phieu-yeu-cau-muon | DsPhieuYeuCauMuonSvHandler | SinhVien | YeuCauMuonSvTests, YeuCauMuonSvHttpTests | Đạt |
| 13 | GET /sv/phieu-yeu-cau-muon/{ma} | ChiTietPhieuYeuCauMuonSvHandler | SinhVien | YeuCauMuonSvTests, YeuCauMuonSvHttpTests | Đạt |
| 14 | POST /sv/dang-ky-cho | DangKyChoHandler | SinhVien | DangKyChoSvTests, DangKyChoHttpTests, DiRuntimeDangKyChoTests; unit DangKyChoTests, KiemTraDieuKienDangKyChoTests | Đạt |
| 15 | GET /sv/dang-ky-cho | DsDangKyChoSvHandler | SinhVien | DangKyChoSvTests, DangKyChoHttpTests | Đạt |
| 16 | POST /sv/dang-ky-cho/{ma}/roi | RoiDangKyChoHandler | SinhVien | RoiDangKyChoThatTests, DangKyChoSvTests, DangKyChoHttpTests | Đạt |
| 17 | GET /sv/phieu-muon | DsPhieuMuonSvHandler | SinhVien | DocPhieuMuonSvTests, DocPhieuMuonHttpTests | Đạt |
| 18 | GET /sv/phieu-muon/{ma} | ChiTietPhieuMuonSvHandler | SinhVien | DocPhieuMuonSvTests, DocPhieuMuonHttpTests | Đạt |
| 23 | GET /sv/phong-thiet-bi | DsPhongThietBiSvHandler | SinhVien | TraCuuThietBiTests, TraCuuHttpTests | Đạt |
| 24 | GET /sv/loai-thiet-bi | DsLoaiThietBiSvHandler | SinhVien | TraCuuThietBiTests, TraCuuHttpTests | Đạt |
| 25 | GET /quay/phieu-yeu-cau-muon | DsPhieuYeuCauMuonQuayHandler | NhanVien | DuyetTuChoiYeuCauTests, DuyetTuChoiYeuCauHttpTests | Đạt |
| 26 | GET /quay/phieu-yeu-cau-muon/{ma}/kiem-tra | KiemTraPhieuYeuCauMuonHandler | NhanVien | DuyetTuChoiYeuCauTests; unit KiemTraDieuKienDuyetTests | Đạt |
| 27 | POST /quay/phieu-yeu-cau-muon/{ma}/duyet | DuyetPhieuYeuCauMuonHandler | NhanVien | DuyetTuChoiYeuCauTests, TichHopThatDuyetGiaoTests, HoanTacThatTests, D21VTuongTranhGiuChoVaGiaoTests | Đạt |
| 28 | POST /quay/phieu-yeu-cau-muon/{ma}/tu-choi | TuChoiPhieuYeuCauMuonHandler | NhanVien | DuyetTuChoiYeuCauTests, TichHopThatDuyetGiaoTests, TuChoiValidatorTests | Đạt |
| 30 | GET /quay/loai-thiet-bi | QuayDsLoaiThietBiHandler | NhanVien | TraCuuThietBiTests, TraCuuHttpTests | Đạt |
| 31 | GET /quay/phieu-muon | DsPhieuMuonQuayHandler | NhanVien | DocPhieuMuonQuayTests, DocPhieuMuonHttpTests | Đạt |
| 32 | POST /quay/phieu-muon | GiaoThietBiHandler | NhanVien | GiaoThietBiTests, GiaoThietBiHttpTests, TichHopThatDuyetGiaoTests, LapPhieuMuonValidatorTests, D20VLuongSvNvHttpTests | Đạt |
| 33 | GET /quay/phieu-muon/{ma} | ChiTietPhieuMuonQuayHandler | NhanVien | DocPhieuMuonQuayTests, DocPhieuMuonHttpTests | Đạt |
| 37 | POST /quay/phieu-muon/kiem-tra-nguon | KiemTraNguonGiaoHandler | NhanVien | KiemTraNguonGiaoTests, KiemTraThietBiGiaoHttpTests; unit KiemTraDieuKienGiaoTests | Đạt |
| 38 | POST /quay/phieu-muon/kiem-tra-thiet-bi | KiemTraThietBiGiaoHandler | NhanVien | KiemTraThietBiGiaoHttpTests; unit KiemTraThietBiGiaoHandlerTests, KiemTraGiaoThietBiTests | Đạt |
| 39 | GET /quay/thiet-bi/{maThietBi}/ban-giao | BanGiaoThietBiQuayHandler | NhanVien | BanGiaoThietBiTests, BanGiaoThietBiHttpTests | Đạt |
| 40 | POST /quay/phieu-muon/{ma}/ket-qua-kiem-tra | GhiKetQuaKiemTraHandler | NhanVien | GhiKetQuaKiemTraTests, GhiKetQuaKiemTraGiaoDichTests, GhiKetQuaKiemTraHttpTests, GhiKetQuaKiemTraValidatorTests, TraTungPhanBonKetQuaTests, PortGhiNhanMatTests; unit GhiKetQuaKiemTraMienTests, PhieuMuonTests | Đạt |
| 44 | GET /quay/phieu-muon/qua-han-30-ngay | DsPhieuQuaHan30NgayHandler | NhanVien | PhieuQuaHan30NgayTests, DocPhieuMuonHttpTests | Đạt |
| 45 | GET /quay/danh-sach-cho | DsDanhSachChoQuayHandler | NhanVien | DanhSachChoQuayThatTests, DangKyChoHttpTests | Đạt |
| 46 | POST /quay/danh-sach-cho/{ma}/chuyen-luot | ChuyenLuotDanhSachChoHandler | NhanVien | DanhSachChoQuayThatTests, D22VBonCapBatBuocTests, HetHanGiuChoDongThoiTests, DangKyChoHttpTests | Đạt |

403 theo vai trò cho cả 27 thao tác: ma trận D21-K của Khôi (`MaTranPhanQuyenHttpTests`, sở hữu Khôi) — không chạy lại ở D30-V.

### 4.3 Job do V sở hữu (kế hoạch 7.7)
| Job | Lớp | Test |
|---|---|---|
| J1 NhacHanTra | NhacHanTraJob | NhacHanTraJobTests |
| J2 DanhDauQuaHan | DanhDauQuaHanJob | DanhDauQuaHanJobTests |
| J4 HetHanGiuCho (sự kiện `GiuChoHetHanEvent` → ViPham ghi vi phạm, Khôi) | HetHanGiuChoJob | HetHanGiuChoJobTests, HetHanGiuChoJobThongTinTests, HetHanGiuChoHoanTacTests, HetHanGiuChoDongThoiTests, HetHanGiuChoRuntimeThatTests, HetHanGiuChoDoiChieuViPhamTests, D24VDungSchedulerTests |
| J5 HetHieuLucPhieuChoDuyet | HetHieuLucPhieuChoDuyetJob | HetHieuLucPhieuChoDuyetJobTests, D24VDungSchedulerTests |

Kết quả: Đạt (nhóm D: 36/36 đạt, 0 lỗi, 0 bỏ qua). Chưa kiểm ở D30: chạy trên Render với dịch vụ ngủ/hai instance (NFR-08), email thật.

### 4.4 Bộ đọc, provider, port, dịch vụ dùng chung bàn giao
| Hợp đồng | Hiện thực (đã đăng ký DI) | Bên dùng đã xác minh trong mã | Bằng chứng test |
|---|---|---|---|
| `IMuonTraReader` | `MuonTraReader` | `LayHoSoSinhVienHandler` (Api) | MuonTraDuLieuThuTests (BR24) |
| `IPhieuMuonReader` | `PhieuMuonReader` | ViPham: `DeXuatBienBanHandler`, `LapBienBanHandler`; BaoTri: `LapBaoTriHandler` | PhieuMuonReaderTests, DiRuntimeDocPhieuMuonTests |
| `IThamChieuMuonTraProvider` (+ `IThamChieuDanhMucProvider`, `IThamChieuKhungPhatProvider`) | `ThamChieuMuonTraProvider` | module xóa/ngưng của Lợi | MuonTraDuLieuThuTests (KT65), ProviderThamChieuHostTests, ProviderThamChieuKhongBanGiaTests, unit DangKyProviderThamChieuTests |
| `IAvailabilityService`, `IAdvisoryLockService` | `AvailabilityService`, `AdvisoryLockService` | DanhMuc (`XoaThietBi`, `NgungSuDungThietBi`, `SuaThietBi`), BaoTri (`LapBaoTri`, `LapQuyetDinhThanhLy`, `HoanThanhBaoTri`) | KhaDungVaKhoaTests, D21V/D22V, unit AdvisoryLockServiceTests |
| `IFifoService` | `FifoService` | BaoTri `HoanThanhBaoTriHandler`; luồng trả của MuonTra | FifoServiceTests, TraTungPhanBonKetQuaTests |
| `IPortGhiNhanMat` | `PortGhiNhanMat` | ViPham `LapBienBanHandler` (tham số tùy chọn, xem Phần C2) | PortGhiNhanMatTests, DiRuntimeViPhamKhongBanGiaTests, TraThietBiLapBienBanThatTests |
| `IBoTinhHanTra` | `BoTinhHanTra` | MuonTra (giao) | unit BoTinhHanTraTests |
| Bộ tính phí `TinhPhi` (D04, nay thuộc ViPham/Khôi) | static, `ViPham/Domain/TinhPhi.cs` | ViPham | unit TinhPhiTests, TinhPhiBienThoiGianD24VTests, TinhPhiMocBaoMatTests; D23VLichSuPhiTests |
| `GiuChoHetHanEvent` | phát từ J4 | ViPham `GhiViPhamKhongDenNhanHandler` | HetHanGiuChoDoiChieuViPhamTests, HetHanGiuChoRuntimeThatTests |

### 4.5 NFR phần V
| NFR | Bằng chứng | Trạng thái |
|---|---|---|
| NFR-03 | D28-V trên K27 `ab55c19`; **không đo lại ở D30** | **FAIL** (6/6 ngưỡng p95 > 1500 ms) |
| NFR-06 | Nhóm E mục 3 | Đạt (nhóm E: 29/29 đạt) |
| NFR-07 (ảnh/lịch sử MuonTra) | D23VAnhChungTuLuongThatTests, D23VAnhKhiTraTests, D23VLichSuPhiTests | Đạt (nhóm H: 17/17 đạt) |
| NFR-08 (J1/J2/J4/J5) | Nhóm D mục 3 | Đạt trên test cục bộ (nhóm D: 36/36 đạt); chưa kiểm trên Render |
| NFR-09 | TinhPhiTests (ca 240.000 VNĐ, 12,5→13), TinhPhiBienThoiGianD24VTests, TraTungPhanBonKetQuaTests | Đạt (unit `TinhPhi*` 53/53 đạt; nhóm B 54/54 đạt) |
| NFR-02 | TichHopThatDuyetGiaoTests (nhật ký cùng giao dịch duyệt/giao) | Đạt (nhóm A: 64/64 đạt) |

## 5. Dữ liệu UAT
- Tệp dữ liệu thử MuonTra: 17 tệp `*.sql`, trong csproj 17/17.
- Giờ quầy/tham số đọc được ngày 12/12/2026 trên DB prod/Render (Supabase #2): `07:00:00 / 17:00:00 / 30 / 15` (G7: 07:00–17:00); trạng thái: đã đọc chỉ đọc (đóng OPEN-7).
- Nhóm SV thiếu quy định mượn chung: 0 dòng (đã kiểm tra chỉ đọc trên Supabase #2).
- Namespace: `D31V` (E2E-1, ba nguồn giao), `D32V` (E2E-2, FIFO 2×2), `D33V` (E2E-3, tiền), `D34V` (E2E-4, bảo trì/thanh lý) — tối thiểu theo hướng dẫn D30-V mục D2.
- Cách cấp dữ liệu: chờ Khôi (Q3). Môi trường UAT: chờ Khôi (Q4).
- Cam kết: không đổi seed/tham số của namespace V trong D31–D34 trừ khi ghi lại.

## 6. Lỗi chặn và mục OPEN
| Mã | Nội dung | Mức | Chủ | Trạng thái |
|---|---|---|---|---|
| OPEN-1 (K-136) | 5 handler MuonTra ném `InvalidOperationException` khi nhóm SV chưa có quy định mượn chung → HTTP 500 | P1 | Nhóm/Khôi | OPEN — chờ quyết định (còn 5 vị trí `{hoSo.MaNhom}`) |
| OPEN-2 (NFR-03) | p95 vượt 1500 ms, hạ tầng; đề xuất cache hiển thị chưa duyệt | Cao | Nhóm | FAIL |
| OPEN-3 | Ba bản `openapi.yaml` chưa trùng; Android thiếu `404` của `POST /quay/phieu-muon` | Trung bình | Long/Thịnh/Khôi | còn lệch (web thiếu 1 dòng mô tả `PUT /quan-tri/thiet-bi/{ma}`; Android thiếu dòng đó và `404`) |
| OPEN-4 (K-113) | `openapi.json` sinh từ mã chưa làm | Thấp | Nhóm | OPEN |
| OPEN-5 | 403 theo chủ dữ liệu/phòng cho 17 thao tác chưa có kịch bản riêng | Thấp | Vương | OPEN — chưa có ca riêng (403 theo vai trò đã có ở ma trận D21-K của Khôi) |

Không có chức năng cốt lõi MuonTra chưa cài. Không có lỗi hồi quy mới phát hiện trong lần chạy D30-V.

## 7. Chưa kiểm chứng / BLOCKED
- D29-K: đã có tài liệu (`D29-K-ban-giao-sua-loi-xac-thuc-ha-tang-vipham.md`, PR #171); SHA RC30 của Khôi: BLOCKED — chờ Khôi chốt ở D30-K (Q1).
- Deployed Render, email thật, Android/web thật: thuộc D31–D34.
- Lỗi từ D28-T: chưa nhận (`D28-L` đã có trên `develop`).
- 17 thao tác thiếu ca 403 theo chủ dữ liệu: OPEN-5.
- NFR-03 sau bản sửa: chưa đo lại; không ghi đạt.

## 8. Chốt ngày 30
| Mục | Ghi |
|---|---|
| Giờ thực tế | chưa chốt (kế hoạch 3 giờ gồm họp tuần 45–60 phút) |
| PR / CI / review | chưa mở PR (nhánh `feature/borrowing-freeze-and-traceability`; người review dự kiến: Khôi) |
| Build/test evidence | `backend\TestResults\D30V\` (cục bộ, không đưa vào Git) + bảng mục 3 |
| BLOCKED | Chờ Khôi chốt SHA RC30 (Q1), hướng xử lý K-136 (Q2), cách cấp dữ liệu UAT (Q3), môi trường UAT (Q4); chưa nhận D28-T |
| Nguy cơ cho D31 | OPEN-1 (K-136) có thể gây HTTP 500 nếu dữ liệu UAT thiếu quy định mượn chung; OPEN-3 (3 bản `openapi.yaml` lệch) cần đồng bộ trước D31; chưa chốt cách cấp dữ liệu UAT (Q3) |
| Dependencies D31-V | D30-V (tài liệu này, chờ mở PR & review); D30-K: chưa có SHA RC30; D30-N: chưa xác nhận; D30-L (APK RC30): chưa có; D30-T (web RC30): chưa có |
