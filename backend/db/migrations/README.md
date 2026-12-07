# Migration lược đồ (tiến thẳng)

- Phiên bản `0001_nen` là `docs/03-database/schema.sql`, được bundle nhúng trực tiếp; không đặt tệp `0001_*` ở đây.
- Mỗi thay đổi là một tệp `NNNN_mo-ta.sql`, bắt đầu từ `0002`, số 4 chữ số, áp dụng theo thứ tự tên tệp.
- Bundle chạy mỗi tệp và ghi phiên bản trong cùng một giao dịch. Tệp từ `0002` chỉ chứa SQL tiến thẳng và không có lệnh điều khiển giao dịch.
- `schema.sql` giữ `BEGIN` và `COMMIT` để chạy độc lập. Bundle bỏ hai lệnh bao ngoài khi áp dụng `0001_nen`.
- Bảng mới phải `GRANT` cho `app_backend`, bật RLS và có policy cho `app_backend` (DatabaseDesign mục 13.1).
- Không sửa tệp đã gộp vào `develop` hoặc `main`; sai thì thêm tệp mới (Backend-Conventions mục 18.3).
- Áp dụng bằng `QuanLyMuonTra.Migrator` (xem C0-decision-register K-125 đến K-129), trước khi triển khai, sau khi sao lưu CSDL.
