# Migration lược đồ (tiến thẳng)

- Phiên bản `0001_nen` là `docs/03-database/schema.sql`, được bundle nhúng trực tiếp; không đặt tệp `0001_*` ở đây.
- Mỗi thay đổi là một tệp `NNNN_mo-ta.sql`, bắt đầu từ `0002`, số 4 chữ số, áp dụng theo thứ tự tên tệp.
- Mỗi tệp tự chứa `BEGIN` và `COMMIT`, chỉ tiến, không có bước hoàn tác.
- Bảng mới phải `GRANT` cho `app_backend`, bật RLS và có policy cho `app_backend` (DatabaseDesign mục 13.1).
- Không sửa tệp đã gộp vào `develop` hoặc `main`; sai thì thêm tệp mới (Backend-Conventions mục 18.3).
- Áp dụng bằng `QuanLyMuonTra.Migrator` (xem C0-decision-register K-125 đến K-129), trước khi triển khai, sau khi sao lưu CSDL.
