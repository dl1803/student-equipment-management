INSERT INTO quy_dinh.tham_so_he_thong (id, gio_mo_cua, gio_dong_cua)
VALUES (1, TIME '07:00', TIME '17:00')
ON CONFLICT (id) DO UPDATE SET gio_mo_cua = EXCLUDED.gio_mo_cua, gio_dong_cua = EXCLUDED.gio_dong_cua;

INSERT INTO tai_khoan.nguoi_dung_he_thong (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten)
VALUES ('019c0000-0000-7000-8000-0d200a000001', 'd20v-nv1', 'khong-dung-de-dang-nhap', 'Nhân viên D20-V')
ON CONFLICT DO NOTHING;

INSERT INTO tai_khoan.nhan_vien_quan_ly (ma_nguoi_dung, ma_nv)
VALUES ('019c0000-0000-7000-8000-0d200a000001', 'D20V-NV1')
ON CONFLICT DO NOTHING;

INSERT INTO danh_muc.phong_thiet_bi (ma_phong, ten_phong, co_so)
VALUES ('019c0000-0000-7000-8000-0d200b000001', 'D20-V Phong P1', 'D20-V Co so')
ON CONFLICT DO NOTHING;

INSERT INTO tai_khoan.nhan_vien_phong (ma_nguoi_dung, ma_phong)
VALUES ('019c0000-0000-7000-8000-0d200a000001', '019c0000-0000-7000-8000-0d200b000001')
ON CONFLICT DO NOTHING;

INSERT INTO danh_muc.loai_thiet_bi (ma_loai, ten_loai, chu_ky_bao_tri, phi_tre_moi_ngay, ngung_su_dung)
VALUES
    ('019c0000-0000-7000-8000-0d200c000001', 'D20-V Loai A', 30, 50000, false),
    ('019c0000-0000-7000-8000-0d200c000002', 'D20-V Loai B', 30, 50000, false),
    ('019c0000-0000-7000-8000-0d200c000003', 'D20-V Loai C', 30, 30000, false),
    ('019c0000-0000-7000-8000-0d200c000004', 'D20-V Loai D', 30, 20000, false)
ON CONFLICT DO NOTHING;

INSERT INTO quy_dinh.khung_phat (ma_khung, ten_khung, ty_le_phan_tram)
VALUES ('019c0000-0000-7000-8000-0d200e000001', 'Khung D20-V', 12.5)
ON CONFLICT DO NOTHING;

INSERT INTO sinh_vien.nhom_sinh_vien (ma_nhom, ten_nhom)
VALUES ('D20V-NHOM', 'Nhóm D20-V')
ON CONFLICT DO NOTHING;

INSERT INTO quy_dinh.quy_dinh_muon (ma_quy_dinh, ma_nhom, ma_loai, so_thiet_bi_toi_da, thoi_gian_muon_toi_da_gio)
VALUES ('019c0000-0000-7000-8000-0d200d000001', 'D20V-NHOM', NULL, 4, 5)
ON CONFLICT DO NOTHING;

INSERT INTO sinh_vien.sinh_vien (ma_sv, ho_ten, lop, khoa, email, ma_nhom, han_the, trang_thai_hoc, trang_thai_quyen_muon, hoc_ky)
VALUES
    ('D20V-SV-A', 'Sinh viên D20-V A', 'L1', 'K1', 'd20v-a@example.test', 'D20V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D20V-SV-B', 'Sinh viên D20-V B', 'L1', 'K1', 'd20v-b@example.test', 'D20V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D20V-SV-C', 'Sinh viên D20-V C', 'L1', 'K1', 'd20v-c@example.test', 'D20V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1')
ON CONFLICT (ma_sv) DO UPDATE SET
    han_the = EXCLUDED.han_the,
    trang_thai_hoc = 'DANG_HOC',
    trang_thai_quyen_muon = 'BINH_THUONG';

INSERT INTO danh_muc.thiet_bi (ma_thiet_bi, ma_loai, ma_phong, ten_thiet_bi, ngay_nhap_kho, tinh_trang, ngung_su_dung)
VALUES
    ('D20V-TB-A1', '019c0000-0000-7000-8000-0d200c000001', '019c0000-0000-7000-8000-0d200b000001', 'TB A1', DATE '2026-01-01', 'SAN_SANG', false),
    ('D20V-TB-B1', '019c0000-0000-7000-8000-0d200c000002', '019c0000-0000-7000-8000-0d200b000001', 'TB B1', DATE '2026-01-01', 'SAN_SANG', false),
    ('D20V-TB-C1', '019c0000-0000-7000-8000-0d200c000003', '019c0000-0000-7000-8000-0d200b000001', 'TB C1', DATE '2026-01-01', 'SAN_SANG', false),
    ('D20V-TB-D1', '019c0000-0000-7000-8000-0d200c000004', '019c0000-0000-7000-8000-0d200b000001', 'TB D1', DATE '2026-01-01', 'SAN_SANG', false);

INSERT INTO danh_muc.lich_su_gia_tri (ma_lich_su, ma_thiet_bi, gia_tri)
VALUES
    ('019c0000-0000-7000-8000-0d200f000001', 'D20V-TB-A1', 1000000),
    ('019c0000-0000-7000-8000-0d200f000002', 'D20V-TB-B1', 2000000),
    ('019c0000-0000-7000-8000-0d200f000003', 'D20V-TB-C1', 2000000),
    ('019c0000-0000-7000-8000-0d200f000004', 'D20V-TB-D1', 1000000);
