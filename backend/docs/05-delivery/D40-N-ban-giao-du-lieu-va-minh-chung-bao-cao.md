# Bàn giao D40-N — Dữ liệu và minh chứng báo cáo

## 1. Phạm vi và phiên bản
- Task: D40-N (UC-11, 12, 13, 15, 16; FR-22). Người thực hiện: Trần Lê Đức Lợi (BE). Ngày: 2026-12-22 20:08 +07:00.
- `develop` bàn giao: `3bb848c3487857661847b1a62f472196cdd32226`. So với bản kiểm chứng D39-N `111a9db` trên `backend/src`, `backend/tests`, `backend/db`, lược đồ, hợp đồng, `frontend/web`: không đổi.
- .NET: `global.json` `9.0.100` (`rollForward: latestFeature`); SDK chạy: `9.0.321`.
- Gói chính: EF Core `9.0.4`, Npgsql EF `9.0.4`, FluentValidation `12.2.0`, ClosedXML `0.105.1`. Phiên bản khai cố định trong `.csproj`, không có `packages.lock.json`.

## 2. Danh mục artefact
| Nhóm | Vị trí |
|---|---|
| Mã nguồn và Contracts | `backend/src/Modules/{DanhMuc,QuyDinh,BaoTri,BaoCao}` |
| Kiểm thử | `backend/tests/QuanLyMuonTra.{UnitTests,IntegrationTests,ArchitectureTests}` |
| Hợp đồng | `backend/docs/04-api/openapi.yaml` (89 thao tác) |
| Migration | Bản nền `0001_nen` = `backend/docs/03-database/schema.sql`; `backend/db/migrations/` chưa có `0002+` |
| Seed bắt buộc | `backend/db/seed-required/quy-dinh-bat-buoc.sql` |
| Dữ liệu demo/nghiệm thu (tách riêng) | `backend/db/seed-demo/`; 5 fixture `D17/D18/D19-N-du-lieu-thu*.sql`; `nap-du-lieu-nghiem-thu-bao-cao.ps1` |
| Kết quả chuẩn | `backend/db/seed-demo/D30-N-ket-qua-chuan/` (11 CSV), `so-sanh-bao-cao-nghiem-thu.ps1` |
| Hướng dẫn | [Dữ liệu và báo cáo](HUONG-DAN-DU-LIEU-VA-BAO-CAO.md), [Vận hành D38-K](D38-K-huong-dan-van-hanh-va-minh-chung-backend.md) |
| Tệp xuất mẫu (ngoài Git) | `D40-N-bao-cao-mau.zip`, 18 tệp, SHA-256 `F07E82909EFF76344C64F4102E377201017D3879D74FD5075B29745B4E9E7A40`; nguồn: tệp D39-N tại `111a9db` |

Id Git từng mục nằm trong `manifest-artefact.csv` trong zip (0 mục lệch so với bản phân tích).

## 3. Tên cấu hình (không ghi giá trị)
- API: `ConnectionStrings__Default`, `Jwt__Secret`, `Jwt__Issuer`, `Jwt__Audience`, `Cors__AllowedOrigins`, `Seed__AdminUser`, `Seed__AdminPassword`.
- Ảnh danh mục: `Supabase__Url`, `Supabase__ServiceRoleKey`. Job J6 nhắc bảo trì: `Scheduler__Bat`.
- Kiểm thử và công cụ: `ConnectionStrings__Test`, `D25N_CHAY_DO`, `URI_NGHIEM_THU`, `MAT_KHAU_QT`.
- Danh sách đầy đủ của API: D38-K mục 2.

## 4. Kiểm chứng
| Hạng mục | Kết quả | Nguồn |
|---|---|---|
| Build Release ngày 40 | `0 Warning(s), 0 Error(s)` | Chạy ở D40-N |
| Unit / Architecture ngày 40 | `642/642` / `7/7` | Chạy ở D40-N |
| Integration bốn module + Contracts, CSDL sạch | `278/0/3/281` (3 ca benchmark bỏ qua theo thiết kế) | D39-N, không chạy lại |
| Sáu báo cáo cục bộ | `48/48` | D39-N |
| Sáu báo cáo trên Live `b7e561f2` | Số dòng ba định dạng khớp `6/6` | D37-N |
| Phục hồi CSDL và Storage | Đạt trên CSDL kiểm thử 09/12 | D27-K, không chạy lại |

## 5. Trạng thái nghiệm thu
| Use case | Backend | Phía client | Kết luận |
|---|---|---|---|
| UC-12 Danh mục | Đã kiểm chứng (D39-N, D34-N) | Diễn tập web D39-N: Chưa kiểm chứng | Backend đạt |
| UC-13 Quy định | Đã kiểm chứng (D39-N); K-136 xử lý bằng ràng buộc vận hành (K-143) | Diễn tập web D39-N: Chưa kiểm chứng | Backend đạt, có ràng buộc |
| UC-11 Bảo trì | Đã kiểm chứng (D37-N, D39-N), gồm G3 | NV-14 chưa dùng `dang-mo` (D37-T) | **Chưa đạt trọn vẹn** |
| UC-15 Thanh lý | Đã kiểm chứng (D34-N, D39-N) | U34T-10 QT lập quyết định: Chưa chạy (D37-T) | Backend đạt; client chưa kiểm chứng |
| UC-16 Sáu báo cáo | Đã kiểm chứng (D39-N, D37-N) | U34T-11 (báo cáo kho, bảo trì–thanh lý) thuộc 9 ca đạt ở D37-T; diễn tập web D39-N: Chưa kiểm chứng | Backend đạt; SQL oracle trên Live chưa kiểm chứng |

- NFR-07 (lịch sử): `D23NLichSuAnhBaoCaoThatTests` đạt ở D39-N.
- GO/NO-GO toàn dự án thuộc D40-K. Quyết định chính thức gần nhất đã đối chiếu: D35-K **NO-GO**. Biên bản này không tuyên bố GO.

## 6. Phạm vi hoãn khỏi giai đoạn 1 (không ghi đã hoàn thành)
UC-04 gia hạn; UC-18 nhắc thủ công; UC-20 hủy phiếu yêu cầu; UC-21 phản hồi sau trả; UC-22 CRUD nhà cung cấp (chỉ có đọc/gán cho UC-12); UC-23 xem nhật ký (nhật ký vẫn được ghi theo NFR-02); UC-24 cấm/gỡ cấm dài hạn (vẫn tôn trọng trạng thái cấm).

## 7. Cách phục hồi
Xem [hướng dẫn dữ liệu mục 7](HUONG-DAN-DU-LIEU-VA-BAO-CAO.md) và D38-K mục 4. Quay lui mã nguồn chỉ dùng khi sự cố nghiêm trọng (D38-K mục 4.4).

## 8. Việc còn mở
| Mục | Mức | Owner | Ghi chú |
|---|---|---|---|
| NV-14 chưa nối `dang-mo`; chạy lại U34T-09 | Trung bình | Thịnh | UC-11 |
| U34T-10 lập quyết định thanh lý trên web | Thấp | Thịnh / nhóm | UC-15 |
| Diễn tập web Q1–Q8, N1–N4, B-01, ba ca 403, bộ đếm sau diễn tập | Trung bình | Lợi | D39-N mục 8 |
| `Q6`/`O-D34N-01` thiết bị đề xuất thanh lý còn trong danh sách chờ tiếp nhận | Cần chốt | Nhóm | D35-N |
| Ca đua đồng thời cho `FOR UPDATE` ở `CapNhatGiaTri` | Thấp | Lợi | D37-N, chưa kiểm chứng |
| SQL oracle sáu báo cáo trên dữ liệu Live | Thấp | Lợi | D37-N |
| Ô văn bản vượt giới hạn Excel làm XLSX lỗi; ngưỡng bộ nhớ xuất | Thấp | Nhóm chốt | D20-N, D26-N |
| Ba ca `DanhMuc` lỗi trên CSDL kiểm thử dùng chung (đạt trên CSDL sạch) | Thấp | Lợi | Nguyên nhân chưa xác định |
| Không có tệp bàn giao riêng D10-N, D36-N | Ghi nhận | Lợi | Bản sửa D36 được kiểm ở D37-N mục 5 |

Lỗi của hạ tầng và phần khác (NFR-03, K-129, K-114, K38T-01): xem D39-K mục 6.

## 9. Bàn giao
- Kênh, thời điểm, người nhận: chưa quyết định.
- Bí mật chuyển qua kênh nhóm cho phép, không nằm trong Git hay gói zip.
