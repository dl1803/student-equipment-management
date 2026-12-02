# D20-K — Kiểm email thật và chốt hợp đồng ViPham

Người lập: Đinh Nhật Khôi · Ngày lập: 2026-12-02 · Trạng thái: bàn giao nội bộ nhóm

## 1. Môi trường kiểm chứng
- Ngày chạy: 2026-12-02; .NET SDK: `10.0.401`; CSDL: PostgreSQL thật qua `ConnectionStrings:Test` (lưu trong `user-secrets`); baseline commit: `bf96884` (nhánh `test/email-that`)
- Nhà cung cấp email: Brevo (K-84); cấu hình `EmailThat:*` nạp qua `user-secrets`; không có khóa hay địa chỉ thật trong tài liệu/Git

## 2. Đã bàn giao
- `backend/tests/QuanLyMuonTra.IntegrationTests/ThongBao/GuiEmailJobTests.cs` (+5 ca hermetic: 429/500/503 và dừng tiến trình trước/sau gửi; +2 ca email thật có điều kiện cấu hình)
- `backend/tests/QuanLyMuonTra.IntegrationTests/ThongBao/EmailThatTestSupport.cs` (`CauHinhEmailThat`, `CoEmailThatFactAttribute`)
- `backend/tests/QuanLyMuonTra.IntegrationTests/ViPham/EmailLoiNghiepVuDaCommitTests.cs` (1 test: `UC09_EmailGuiLoi_BienBanDaCommitVanGiuVaEmailThuLaiThanhCong`)
- Quyết định K-84…K-88 trong `backend/docs/05-delivery/C0-decision-register.md`
- Không đổi mã production, `backend/docs/04-api/openapi.yaml`, `backend/docs/05-delivery/C0-manifest-operation.csv`

## 3. Kết quả kiểm chứng
| Hạng mục | Lệnh/Bộ test | Kết quả |
|---|---|---|
| Build, format | `dotnet format backend/QuanLyMuonTra.sln --verify-no-changes --no-restore`, `dotnet build backend/QuanLyMuonTra.sln -c Release --nologo` | 0 Warning, 0 Error; format exit code 0 |
| J7 với 429/500/503 | `UC17_J7_NhaCungCapTraMaLoi_ChuyenLoiKhongLoKhoaRoiThuLaiThanhCong` (429, 500, 503) | 3 Passed / 0 Failed / 0 Skipped (trong bộ `GuiEmailJobTests`: 13 Passed / 0 Failed / 0 Skipped trước khi thêm 2 ca `EmailThat`) |
| Dừng tiến trình trước/sau gửi (G4) | `UC17_J7_TienTrinhDungGiuaLucGui_DongOLaiDangGuiRoiPhucHoiVaGuiLai` (`false`, `true`) | 2 Passed / 0 Failed / 0 Skipped (xác nhận trước gửi: 1 thư, sau gửi: 2 thư theo K-39) |
| Email thật | `UC17_J7_EmailThat_GuiDenHopThuThuVaDanhDauDaGui`, `UC17_J7_EmailThat_KhoaApiSai_ChuyenLoiVaKhongLoKhoa` | 2 Passed / 0 Failed / 0 Skipped (5 s); bản ghi ứng dụng: `DA_GUI` (`so_lan_thu = 1`), khóa sai trả mã `401` (`LOI`, không lộ khóa); nhật ký Brevo & thư nhận (`BB-D20K-001`, `250.000 VNĐ`): chờ người thực hiện đối chiếu trực tiếp trên Brevo/hộp thư thử |
| Nghiệp vụ giữ khi email lỗi | `EmailLoiNghiepVuDaCommitTests.UC09_EmailGuiLoi_BienBanDaCommitVanGiuVaEmailThuLaiThanhCong` | 1 Passed / 0 Failed / 0 Skipped |
| Rà ViPham ↔ OpenAPI | `FullyQualifiedName~ViPham\|FullyQualifiedName~ManifestOperationTests` + bảng mục 3.1 bên dưới | 150 Passed / 0 Failed / 0 Skipped |
| Hồi quy toàn bộ | `dotnet test backend/QuanLyMuonTra.sln -c Release --no-build` | `UnitTests`: 619 Passed / 0 Failed / 0 Skipped; `ArchitectureTests`: 0 test; `IntegrationTests`: 921 Passed / 9 Failed / 7 Skipped (0 lỗi ở `ThongBao`, `ViPham`, `ManifestOperationTests`; 9 lỗi pre-existing ngoài phạm vi D20-K xem mục 4) |

### 3.1 Bảng rà soát 10 thao tác ViPham với OpenAPI (`openapi.yaml`)
| # | Method / path | Policy | Test HTTP/tích hợp chạm | Mã HTTP đã đối chiếu |
|---:|---|---|---|---|
| 19 | `GET /api/v1/sv/bien-ban-vi-pham` | SinhVien | `ViPhamHttpTests`, `DocBienBanViPhamTests` | `200` ✔, `401` ✔, `403` ✔; `400`, `500`: chưa có test HTTP trực tiếp |
| 22 | `GET /api/v1/sv/vi-pham` | SinhVien | `ViPhamHttpTests`, `DocBienBanViPhamTests` | `200` ✔, `401` ✔, `403` ✔; `400`, `500`: chưa có test HTTP trực tiếp |
| 34 | `GET /api/v1/quay/bien-ban-vi-pham` | NhanVien | `ViPhamHttpTests`, `ViPhamPhamViHttpTests`, `DocBienBanViPhamTests` | `200` ✔, `400` ✔, `401` ✔, `403` ✔; `500`: chưa có test |
| 35 | `POST /api/v1/quay/bien-ban-vi-pham` | NhanVien | `ViPhamPhamViHttpTests`, `LapBienBanTests`, `ViPhamTuongTranhTests` | `201` ✔, `403` ✔, `409` (`TRANG_THAI_KHONG_HOP_LE`) ✔, `422` (`THIET_BI_KHONG_THUOC_PHIEU`, `THIEU_MO_TA_HOAC_KHUNG_PHAT`) ✔; `400`, `401`, `409` (`XUNG_DOT_CAP_NHAT`), `500`: chưa có test HTTP trực tiếp |
| 41 | `GET /api/v1/quay/phieu-muon/{ma}/de-xuat-bien-ban` | NhanVien | `ViPhamHttpTests`, `ViPhamPhamViHttpTests`, `DeXuatBienBanTests` | `200` ✔, `400` ✔, `401` ✔, `403` ✔, `404` ✔; `500`: chưa có test |
| 42 | `POST /api/v1/quay/bien-ban-vi-pham/{ma}/da-nop` | NhanVien | `ViPhamHttpTests`, `ViPhamPhamViHttpTests`, `NopPhatMoKhoaTests`, `ViPhamTuongTranhTests` | `200` ✔, `400` ✔, `401` ✔, `403` ✔, `404` ✔, `409` (`TRANG_THAI_KHONG_HOP_LE`) ✔; `409` (`XUNG_DOT_CAP_NHAT` — theo K-68), `500`: chưa có test |
| 43 | `POST /api/v1/quay/sinh-vien/{maSV}/xac-nhan-nhan-du-thiet-bi` | NhanVien | `ViPhamHttpTests`, `ViPhamPhamViHttpTests`, `NopPhatMoKhoaTests` | `200` ✔, `401` ✔, `403` ✔, `404` ✔; `400`, `409` (`XUNG_DOT_CAP_NHAT` — theo K-68), `500`: chưa có test |
| 83 | `GET /api/v1/quan-tri/bien-ban-vi-pham` | QuanTri | `ViPhamHttpTests`, `ViPhamPhamViHttpTests`, `DocBienBanViPhamTests` | `200` ✔, `401` ✔, `403` ✔; `400`, `500`: chưa có test HTTP trực tiếp |
| 84 | `POST /api/v1/quan-tri/bien-ban-vi-pham/{ma}/huy` | QuanTri | `ViPhamHttpTests`, `NopPhatMoKhoaTests`, `ViPhamTuongTranhTests` | `200` ✔, `400` ✔, `401` ✔, `403` ✔, `404` ✔, `409` (`TRANG_THAI_KHONG_HOP_LE`) ✔; `409` (`XUNG_DOT_CAP_NHAT` — theo K-68), `500`: chưa có test |
| 85 | `PUT /api/v1/quan-tri/bien-ban-vi-pham/{ma}/dieu-chinh` | QuanTri | `ViPhamHttpTests`, `ViPhamPhamViHttpTests`, `NopPhatMoKhoaTests`, `ViPhamTuongTranhTests` | `200` ✔, `400` ✔, `401` ✔, `403` ✔, `404` ✔, `409` (`TRANG_THAI_KHONG_HOP_LE`) ✔; `409` (`XUNG_DOT_CAP_NHAT` — theo K-68), `500`: chưa có test |

## 4. Chưa kiểm chứng / BLOCKED
| Hạng mục | Lý do | Chờ ai |
|---|---|---|
| Đối chiếu nhật ký giao dịch Brevo & hộp thư nhận thử (lớp 2 & 3 của bằng chứng email thật) | Test `UC17_J7_EmailThat_*` đã Passed; cần người thực hiện mở tài khoản Brevo và hộp thư thử để xác nhận thư đến (`BB-D20K-001`, `250.000 VNĐ`) | Khôi |
| Tắt tiến trình thật, hai instance, chạy bù sau khi dịch vụ ngủ | Thuộc D24-K (K-86) | Khôi |
| Bật `Email__Provider=Http` trên môi trường triển khai | Thuộc D25-K | Khôi |
| Ma trận quyền 88 thao tác qua HTTP | Thuộc D21-K | Khôi |
| Giao thư thật tới nhiều nhà mạng/hộp thư | Ngoài phạm vi; chỉ thử một hộp thư | — |
| 9 ca fail ngoài phạm vi trong hồi quy toàn solution (`GiaoThietBiHttpTests` ×2, `DuyetTuChoiYeuCauHttpTests` ×2, `KiemTraThietBiGiaoHttpTests` ×4, `AppDbContextTests` ×1) | 8 ca `MuonTra` HTTP kiểm tra biến môi trường `ConnectionStrings__Test` thay vì `KetNoiKiemThu.LayChuoiKetNoi()` (`user-secrets`) gây `NullReferenceException`; `AppDbContextTests` lệch số lượng seed (`Expected: 3, Actual: 4`) trên CSDL chung | Vương / nhóm |

## 5. OPEN
- K-84…K-88 chờ nhóm xác nhận
- Gửi lặp sau sự cố dừng tiến trình giữa lúc gửi là hành vi đã chấp nhận (K-39); xác nhận bằng test `UC17_J7_TienTrinhDungGiuaLucGui_DongOLaiDangGuiRoiPhucHoiVaGuiLai(true)`
- Các thao tác `POST /api/v1/quay/bien-ban-vi-pham/{ma}/da-nop`, `POST /api/v1/quay/sinh-vien/{maSV}/xac-nhan-nhan-du-thiet-bi`, `POST /api/v1/quan-tri/bien-ban-vi-pham/{ma}/huy`, `PUT /api/v1/quan-tri/bien-ban-vi-pham/{ma}/dieu-chinh` trong `openapi.yaml` liệt kê `409 XUNG_DOT_CAP_NHAT` (xmin), nhưng theo K-68 code khóa dòng SV trước và dùng `UPDATE` có điều kiện (trả `409 TRANG_THAI_KHONG_HOP_LE`, không phát sinh `XUNG_DOT_CAP_NHAT`); hỏi nhóm có giữ mô tả `XUNG_DOT_CAP_NHAT` trong YAML hay cập nhật ở đợt đồng bộ hợp đồng
- Các mã `400`/`500` ở một số endpoint đọc/ghi ViPham (`GET /sv/bien-ban-vi-pham`, `GET /sv/vi-pham`, `POST /quay/bien-ban-vi-pham`, `GET /quan-tri/bien-ban-vi-pham`, `POST /quay/sinh-vien/{maSV}/xac-nhan-nhan-du-thiet-bi`) chưa có test HTTP trực tiếp (ghi nhận theo Phần 4)

