# D39-V — Bàn giao kiểm bản dựng sạch và diễn tập dữ liệu

Người lập: Nguyễn Đại Vương · Ngày: 21/12/2026 · Giờ thực tế: 10:10–11:25 · Trạng thái: chờ review (Khôi)

## 1. Phạm vi
- Đã làm: Phần 1–7 theo hướng dẫn D39-V (checkout bản sao sạch, cô lập cấu hình, khởi tạo hai CSDL sạch, format/build Release/unit/architecture, đối chiếu 18 fixture/seed lặp/oracle kho/4 truy vấn bất biến/reset và nạp lại, migration bundle khởi tạo mới và nâng cấp `0001_nen`, chạy toàn bộ `IntegrationTests` bao gồm `T9` của `MuonTra` và xác nhận `NFR-06 chongLan`, tổng hợp bảng 17 UC, rà chéo gói `D38-K` R1–R8).
- Không đổi: mã `src/`, `schema.sql`, `openapi.yaml`, migration, seed, `render.yaml`, `frontend/`.
- Không làm: E2E trên Render Live, sáu báo cáo xuất (D39-N), dựng web/Android.

## 2. Candidate và môi trường
| Hạng mục | Giá trị thực tế |
|---|---|
| Candidate (SHA `develop` khi clone) | `18e93096df321d5c14412eb47d38c6807d645b84` (khác `4e0a8d25…`, đã kiểm `git log 4e0a8d25..HEAD -- backend/src backend/db backend/docs/03-database`: không có thay đổi mã hay lược đồ) |
| .NET SDK / psql / PostgreSQL | `9.0.321` / `psql (PostgreSQL) 17.12` / Phương án A (Supabase #1) |
| Cô lập cấu hình | `APPDATA` và `NUGET_PACKAGES` đặt riêng; `user-secrets list` cả hai dự án (`QuanLyMuonTra.Api`, `QuanLyMuonTra.IntegrationTests`): `No secrets configured for this application.` |
| Biến môi trường lạ | Có ở phạm vi `User` trên máy: `Jwt__SigningKey`, `ConnectionStrings__Test`, `ConnectionStrings__Default` (không sửa/xóa biến `User`; đã gỡ khỏi phạm vi `Process` trong phiên chạy sạch, chỉ đặt `ConnectionStrings__Test` trỏ `d39v_test`) |
| CSDL | `d39v_test` (chỉ `schema.sql`, `11` schema / `35` bảng), `d39v_demo` (schema + seed); đã xóa cả hai sau lượt chạy |

## 3. Kết quả dựng và kiểm thử
| Nhóm | Lệnh / phạm vi | Passed / Failed / Skipped / Total | Mức kiểm chứng | Kết luận |
|---|---|---:|---|---|
| Format/Build | `dotnet format --verify-no-changes`, `dotnet build -c Release` | `0` Warning, `0` Error | Build tĩnh | Đạt (`format exit: 0`, `build exit: 0`) |
| Unit | `UnitTests` | `642 / 0 / 0 / 642` | Hàm thuần | Đạt |
| Architecture | `ArchitectureTests` | `7 / 0 / 0 / 7` | Tĩnh | Đạt |
| Migration (khởi tạo mới + nâng cấp `0001_nen`) | `MigrationBundleTests`, `MigrationNhanNenTests` | `7 / 0 / 0 / 7` | PostgreSQL thật | Đạt (nâng cấp `0001_nen` → bundle hiện tại; chưa có `0002`, `K-128` OPEN) |
| Tích hợp toàn bộ | `IntegrationTests` | `1118 / 0 / 9 / 1127` | PostgreSQL thật / host test | Đạt (`Failed: 0`, thời gian `1.0358 Hours`) |
| Toàn bộ MuonTra (T9) | trích từ `integration.trx` (`IntegrationTests.MuonTra.*`) | `376 / 0 / 0 / 376` | PostgreSQL thật | Đạt (khớp mốc `376/376`) |
| NFR-06 `chongLan` | trích từ `integration.trx` | `150` dòng `chongLan=`, `False` = `0` | PostgreSQL thật + barrier | Đạt |

Danh sách `Skipped` (9 ca) và lý do:
1. `Anh.SupabaseAnhStorageThatTests.BucketCongKhai_DocDuocQuaUrlCongKhaiVaXoaLapKhongLoi` — thiếu `Supabase:Url` và `Supabase:ServiceRoleKey` (do cô lập secrets).
2. `Anh.SupabaseAnhStorageThatTests.NFR01_UrlKyHetHan_KhongDocDuocConUrlKyMoiVanDocDuoc` — thiếu `Supabase:Url` và `Supabase:ServiceRoleKey`.
3. `Anh.SupabaseAnhStorageThatTests.BucketRiengTu_UrlKyDocDuocConUrlCongKhaiKhongDocDuoc` — thiếu `Supabase:Url` và `Supabase:ServiceRoleKey`.
4. `Anh.DonAnhMoCoJobTests.UC12_J9_XoaObjectThatTrenSupabaseStorage` — thiếu `Supabase:Url` và `Supabase:ServiceRoleKey`.
5. `ThongBao.GuiEmailJobTests.UC17_J7_EmailThat_KhoaApiSai_ChuyenLoiVaKhongLoKhoa` — thiếu `EmailThat:ApiKey`, `EmailThat:From`, `EmailThat:NguoiNhan`.
6. `ThongBao.GuiEmailJobTests.UC17_J7_EmailThat_GuiDenHopThuThuVaDanhDauDaGui` — thiếu `EmailThat:ApiKey`, `EmailThat:From`, `EmailThat:NguoiNhan`.
7. `BaoCao.D25NDoTruyVanCsdlTests.UC01_D25N_PhanTrangOnDinh_DsThietBiVaDenHanBaoTri` — cần `D25N_CHAY_DO=1` (không chạy mặc định trong CI).
8. `BaoCao.D25NDoTruyVanCsdlTests.NFR03_D25N_DoThoiGianSoLenhVaExplain_DocDanhMucVaBaoCao` — cần `D25N_CHAY_DO=1`.
9. `BaoCao.D26NDoXuatBaoCaoCsdlTests.NFR03_D26N_DoThoiGianVaBoNhoXuatMuoiTamDauRa` — cần `D25N_CHAY_DO=1`.

Ca `Failed`: không có (`0`).

## 4. Kiểm nhanh 17 UC
Nguồn: `08-uc17.txt` (trích từ `unit.trx` và `integration.trx`).

| UC | Tong | Passed | Failed | BoQuaHoacKhac | Unit | TichHop |
|---|---:|---:|---:|---:|---:|---:|
| UC01 | 11 | 10 | 0 | 1 | 0 | 11 |
| UC02 | 41 | 41 | 0 | 0 | 20 | 21 |
| UC03 | 47 | 47 | 0 | 0 | 14 | 33 |
| UC05 | 8 | 8 | 0 | 0 | 0 | 8 |
| UC06 | 49 | 49 | 0 | 0 | 12 | 37 |
| UC07 | 105 | 105 | 0 | 0 | 19 | 86 |
| UC08 | 49 | 49 | 0 | 0 | 11 | 38 |
| UC09 | 133 | 133 | 0 | 0 | 39 | 94 |
| UC10 | 27 | 27 | 0 | 0 | 0 | 27 |
| UC11 | 86 | 86 | 0 | 0 | 42 | 44 |
| UC12 | 238 | 237 | 0 | 1 | 143 | 95 |
| UC13 | 120 | 120 | 0 | 0 | 94 | 26 |
| UC14 | 41 | 41 | 0 | 0 | 21 | 20 |
| UC15 | 20 | 20 | 0 | 0 | 7 | 13 |
| UC16 | 90 | 90 | 0 | 0 | 0 | 90 |
| UC17 | 123 | 121 | 0 | 2 | 0 | 123 |
| UC19 | 53 | 53 | 0 | 0 | 9 | 44 |

- `MuonTra (T9)`: `376 / 376 Passed` · `Ngoài 17 UC`: `528` (gồm cả 5 ca `NFR01/NFR03/Bucket` bị skip).
- Ghi chú `BoQuaHoacKhac`: `UC01` (1 ca `D25N`), `UC12` (1 ca `DonAnhMoCoJob`), `UC17` (2 ca `GuiEmailJob` gửi email thật) đều nằm trong danh sách 9 ca `Skipped` ở mục 3.
- Giới hạn: kết quả cấp UC trên host kiểm thử + PostgreSQL thật, không phải nghiệm thu UAT/Render Live.

## 5. Dữ liệu kiểm thử
| Nội dung | Mong đợi | Thực tế | Kết quả |
|---|---|---|---|
| 18 fixture (chênh lệch 6 bảng) | bảng D38-V mục 2.4 | `18/18 KHOP`, sau hoàn tác còn `0,0` | Đạt |
| Oracle kho | `C3-oracle-tinh-trang-kho.csv` (4 dòng) | `ORACLE KHOP: 4 dong` | Đạt |
| Q1–Q4 trước/sau đặt lại | `0/0/0/2` | `0/0/0/2` (`TEST-MC-102`, `TEST-LAP-003`) | Đạt |
| Seed nạp lặp | không lỗi, `10` thiết bị | không lỗi, `10` thiết bị | Đạt |
| Đặt lại rồi nạp lại | xóa sạch schema (`0`), nạp lại `11/35` | sau reset `0`, nạp lại `11,35` | Đạt |

## 6. Rà chéo gói D38-K (Khôi)
| Mã | Nội dung | Kết quả | Ghi nhận / chuyển cho |
|---|---|---|---|
| R1 | Băm `schema.sql` / `openapi.yaml` (LF) | `schema.sql` LF `1CAF39D2…5EB3`; `openapi.yaml` backend và frontend cùng LF `AFCB3EC6…7419` (khớp) | Đạt |
| R2 | Manifest 89 / operationId 89 / test hợp đồng | Manifest `90` dòng (89 thao tác), `operationId`: `89`, test hợp đồng trong `integration.trx`: `10 Passed` | Đạt |
| R3 | Migration | `db/migrations` chỉ có `README.md` (chưa có `0002`); `QuanLyMuonTra.Migrator.csproj` nhúng `schema.sql` làm `0001_nen.sql`; `K-128/K-129` OPEN | Đạt (ghi nhận `K-128/K-129` OPEN) |
| R4 | Dữ liệu kiểm thử đủ bộ | `18` tệp fixture, `19` dòng khai báo trong `.csproj` (`D12-V-du-lieu-thu.sql` khai báo 2 lần, vô hại); 6 tệp seed/oracle/reset/đối chiếu đều tồn tại (`True`) | Đạt (ghi nhận khai báo `D12` 2 lần) |
| R5 | Tên cấu hình trong mã và `render.yaml` | Đủ 15 khóa (`>= 1`); `render.yaml` đặt `Email__Provider: Log` trong khi `D38-K` mục 2.2 ghi Live dùng `Http` | Chuyển Khôi giải thích chênh lệch tài liệu/Live |
| R6 | Quét bí mật | Chỉ còn đúng 5 vị trí đã hiệu chuẩn (`D22-K`:1, `RoRiBiMat500HttpTests.cs`:1, `D33-L`:3), không lộ bí mật | Đạt |
| R7 | Liên kết D38-K | `0` liên kết thiếu | Đạt |
| R8 | NuGet không lock file | Gói khai báo cố định trong `.csproj`, không có lock file | Chuyển Khôi (quyết định cho D40) |

## 7. Thiếu sót tài liệu khi dựng từ bản sao sạch
Các điểm ghi nhận đối với `D38-V` (không sửa `D38-V` trong D39-V):
1. Mục 2.2 dùng URI cho `psql`, mục 4 dùng chuỗi ADO.NET cho test nhưng chưa nêu rõ sự khác nhau về định dạng. Đề xuất bổ sung ghi chú phân biệt hai định dạng chuỗi kết nối ở đầu mục 2.2.
2. `dotnet user-secrets` của máy cá nhân vẫn được `AddUserSecrets` đọc trên bản sao mới (cùng `UserSecretsId`). Đề xuất ghi rõ cách cô lập `APPDATA` trong phiên kiểm thử sạch.
3. Mục 4 chạy test trên CSDL đã nạp seed trong khi CI chỉ nạp `schema.sql`. Đề xuất tách rõ hai CSDL riêng (một chỉ `schema.sql` cho test tự động, một có seed cho diễn tập dữ liệu).
4. `reset-csdl-kiem-thu.sql` in nhiều dòng `NOTICE: drop cascades`. Đề xuất ghi chú đây là hành vi bình thường.
5. Trên Windows cần đặt `[Console]::OutputEncoding = [System.Text.Encoding]::UTF8` và `PGCLIENTENCODING=UTF8`, nếu không so sánh tiếng Việt từ `psql` với oracle CSV sẽ sai giả. Đề xuất bổ sung vào bước chuẩn bị môi trường.

## 8. Còn mở / BLOCKED / chưa kiểm chứng
- E2E-2 trên Render Live: `BLOCKED` (từ D37-V, không kiểm ở D39-V).
- `QĐ-35V-1/2/3`, `K-114`, `K-128/K-129`, `NFR-03`: OPEN.
- `D37-L` / `D37-T`: đầu ra của Long/Thịnh, nghiệm thu tích hợp thật với client chưa kiểm chứng trong phạm vi D39-V.
- Sáu báo cáo xuất của module `BaoCao`: thuộc `D39-N` (Lợi), ngoài phạm vi D39-V.

## 9. Chốt ngày 39
- Thời gian thực hiện: `10:10–11:25` ngày `21/12/2026`.
- Nơi lưu log ngoài Git: `d:\SE100\plan\D39-V-minh-chung` (16 tệp log/trx + `manifest-sha256.txt`; SHA-256 của `integration.trx`: `1C75A409D4D07B98E6D48E1FE7253AA67A07D80EEB2E630CE28F76BD9F054F74`, `unit.trx`: `601711ECE1A17E14D4B21A62B467510A5C3ED084B47DF784AFB2A24018F15636`, `migration.trx`: `B4A9DE7C6305F7ABD65F691050C90D5436ED67D71549AD132E90A933D9655E1A`).
- Đầu vào cho D40-V: tài liệu này, candidate `18e93096df321d5c14412eb47d38c6807d645b84`, danh sách OPEN ở mục 8.
