INSERT INTO tai_khoan.nguoi_dung_he_thong (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten)
VALUES
    ('019c0000-0000-7000-8000-0000000c1923', 'd19-bt-nv', 'khong-dung-de-dang-nhap', 'Nhân viên D19 BT'),
    ('019c0000-0000-7000-8000-0000000c1924', 'd19-bt-qt', 'khong-dung-de-dang-nhap', 'Quản trị D19 BT');

INSERT INTO tai_khoan.nhan_vien_quan_ly (ma_nguoi_dung, ma_nv)
VALUES ('019c0000-0000-7000-8000-0000000c1923', 'D19-BT-NV');

INSERT INTO tai_khoan.quan_tri_vien (ma_nguoi_dung, ma_qt)
VALUES ('019c0000-0000-7000-8000-0000000c1924', 'D19-BT-QT');

INSERT INTO danh_muc.phong_thiet_bi (ma_phong, ten_phong, co_so)
VALUES
    ('019c0000-0000-7000-8000-0000000c1903', 'Phòng D19 BT1', 'Cơ sở D19'),
    ('019c0000-0000-7000-8000-0000000c1904', 'Phòng D19 BT2', 'Cơ sở D19');

INSERT INTO danh_muc.loai_thiet_bi (ma_loai, ten_loai, chu_ky_bao_tri, phi_tre_moi_ngay)
VALUES
    ('019c0000-0000-7000-8000-0000000c1913', 'Loại D19 BT A', 30, 50000),
    ('019c0000-0000-7000-8000-0000000c1914', 'Loại D19 BT B', 90, 30000);

INSERT INTO danh_muc.thiet_bi (ma_thiet_bi, ma_loai, ma_phong, ten_thiet_bi, ngay_nhap_kho, tinh_trang, ngung_su_dung)
VALUES
    ('D19-TB-11', '019c0000-0000-7000-8000-0000000c1913', '019c0000-0000-7000-8000-0000000c1903', 'Thiết bị D19 11', DATE '2026-01-01', 'DANG_BAO_TRI_SUA_CHUA', false),
    ('D19-TB-12', '019c0000-0000-7000-8000-0000000c1913', '019c0000-0000-7000-8000-0000000c1904', 'Thiết bị D19 12', DATE '2026-01-01', 'DA_THANH_LY', false),
    ('D19-TB-13', '019c0000-0000-7000-8000-0000000c1914', '019c0000-0000-7000-8000-0000000c1903', 'Thiết bị D19 13', DATE '2026-01-01', 'DA_THANH_LY', false),
    ('D19-TB-14', '019c0000-0000-7000-8000-0000000c1914', '019c0000-0000-7000-8000-0000000c1904', 'Thiết bị D19 14', DATE '2026-01-01', 'DA_THANH_LY', false);

INSERT INTO danh_muc.lich_su_gia_tri (ma_lich_su, ma_thiet_bi, gia_tri)
SELECT gen_random_uuid(), ma_thiet_bi, 1000000
FROM danh_muc.thiet_bi
WHERE ma_thiet_bi LIKE 'D19-TB-%';

INSERT INTO bao_tri.bao_tri_sua_chua (ma_bao_tri, ma_thiet_bi, ma_nv_thuc_hien, ma_phieu_muon, loai_thuc_hien, ngay_lap, noi_dung_thuc_hien, ket_qua, ngay_hoan_thanh)
VALUES
    ('019c0000-0000-7000-8000-0000000c1971', 'D19-TB-11', '019c0000-0000-7000-8000-0000000c1923', NULL, 'BAO_TRI_DINH_KY', TIMESTAMPTZ '2026-11-05 09:00:00+07', 'Vệ sinh và kiểm tra tổng thể', 'DUA_VE_SAN_SANG', TIMESTAMPTZ '2026-11-05 11:00:00+07'),
    ('019c0000-0000-7000-8000-0000000c1972', 'D19-TB-11', '019c0000-0000-7000-8000-0000000c1923', NULL, 'SUA_CHUA', TIMESTAMPTZ '2026-11-14 23:59:59+07', NULL, NULL, NULL),
    ('019c0000-0000-7000-8000-0000000c1973', 'D19-TB-12', '019c0000-0000-7000-8000-0000000c1923', NULL, 'SUA_CHUA', TIMESTAMPTZ '2026-11-15 00:00:00+07', 'Hỏng nguồn không sửa được', 'DE_XUAT_THANH_LY', TIMESTAMPTZ '2026-11-16 10:00:00+07'),
    ('019c0000-0000-7000-8000-0000000c1974', 'D19-TB-13', '019c0000-0000-7000-8000-0000000c1923', NULL, 'SUA_CHUA', TIMESTAMPTZ '2026-11-01 08:00:00+07', 'Mainboard hỏng', 'DE_XUAT_THANH_LY', TIMESTAMPTZ '2026-11-02 08:00:00+07'),
    ('019c0000-0000-7000-8000-0000000c1975', 'D19-TB-14', '019c0000-0000-7000-8000-0000000c1923', NULL, 'BAO_TRI_DINH_KY', TIMESTAMPTZ '2026-11-03 08:00:00+07', 'Pin chai không thay được', 'DE_XUAT_THANH_LY', TIMESTAMPTZ '2026-11-04 08:00:00+07');

INSERT INTO bao_tri.quyet_dinh_thanh_ly (ma_quyet_dinh, ma_qt_lap, ngay_thanh_ly)
VALUES
    ('QD-261129-919001', '019c0000-0000-7000-8000-0000000c1924', DATE '2026-11-20'),
    ('QD-261129-919002', '019c0000-0000-7000-8000-0000000c1924', DATE '2026-11-25');

INSERT INTO bao_tri.chi_tiet_thanh_ly (ma_quyet_dinh, ma_thiet_bi)
VALUES
    ('QD-261129-919001', 'D19-TB-12'),
    ('QD-261129-919001', 'D19-TB-13'),
    ('QD-261129-919002', 'D19-TB-14');
