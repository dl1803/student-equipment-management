INSERT INTO quy_dinh.tham_so_he_thong (id, gio_mo_cua, gio_dong_cua)
VALUES (1, TIME '07:00', TIME '17:00')
ON CONFLICT (id) DO UPDATE SET gio_mo_cua = EXCLUDED.gio_mo_cua, gio_dong_cua = EXCLUDED.gio_dong_cua;

INSERT INTO tai_khoan.nguoi_dung_he_thong (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten)
VALUES
    ('019c0000-0000-7000-8000-0d210a000001', 'd21v-nv1', 'khong-dung-de-dang-nhap', 'Nhân viên D21-V 1'),
    ('019c0000-0000-7000-8000-0d210a000002', 'd21v-nv2', 'khong-dung-de-dang-nhap', 'Nhân viên D21-V 2')
ON CONFLICT DO NOTHING;

INSERT INTO tai_khoan.nhan_vien_quan_ly (ma_nguoi_dung, ma_nv)
VALUES
    ('019c0000-0000-7000-8000-0d210a000001', 'D21V-NV1'),
    ('019c0000-0000-7000-8000-0d210a000002', 'D21V-NV2')
ON CONFLICT DO NOTHING;

INSERT INTO danh_muc.phong_thiet_bi (ma_phong, ten_phong, co_so)
VALUES ('019c0000-0000-7000-8000-0d210b000001', 'D21-V Phong P1', 'D21-V Co so')
ON CONFLICT DO NOTHING;

INSERT INTO tai_khoan.nhan_vien_phong (ma_nguoi_dung, ma_phong)
VALUES
    ('019c0000-0000-7000-8000-0d210a000001', '019c0000-0000-7000-8000-0d210b000001'),
    ('019c0000-0000-7000-8000-0d210a000002', '019c0000-0000-7000-8000-0d210b000001')
ON CONFLICT DO NOTHING;

INSERT INTO danh_muc.loai_thiet_bi (ma_loai, ten_loai, chu_ky_bao_tri, phi_tre_moi_ngay, ngung_su_dung)
VALUES
    ('019c0000-0000-7000-8000-0d210c000001', 'D21-V Loai A', 30, 50000, false),
    ('019c0000-0000-7000-8000-0d210c000002', 'D21-V Loai B', 30, 30000, false),
    ('019c0000-0000-7000-8000-0d210c000003', 'D21-V Loai C', 30, 20000, false),
    ('019c0000-0000-7000-8000-0d210c000004', 'D21-V Loai G', 30, 20000, false),
    ('019c0000-0000-7000-8000-0d210c000005', 'D21-V Loai H', 30, 20000, false)
ON CONFLICT DO NOTHING;

INSERT INTO sinh_vien.nhom_sinh_vien (ma_nhom, ten_nhom)
VALUES ('D21V-NHOM', 'Nhóm D21-V');

INSERT INTO quy_dinh.quy_dinh_muon (ma_quy_dinh, ma_nhom, ma_loai, so_thiet_bi_toi_da, thoi_gian_muon_toi_da_gio)
VALUES ('019c0000-0000-7000-8000-0d210d000001', 'D21V-NHOM', NULL, 1, 5);

INSERT INTO sinh_vien.sinh_vien (ma_sv, ho_ten, lop, khoa, email, ma_nhom, han_the, trang_thai_hoc, trang_thai_quyen_muon, hoc_ky)
VALUES
    ('D21V-SV-A1', 'Sinh viên D21-V A1', 'L1', 'K1', 'd21v-a1@example.test', 'D21V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D21V-SV-A2', 'Sinh viên D21-V A2', 'L1', 'K1', 'd21v-a2@example.test', 'D21V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D21V-SV-B1', 'Sinh viên D21-V B1', 'L1', 'K1', 'd21v-b1@example.test', 'D21V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D21V-SV-B2', 'Sinh viên D21-V B2', 'L1', 'K1', 'd21v-b2@example.test', 'D21V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D21V-SV-C1', 'Sinh viên D21-V C1', 'L1', 'K1', 'd21v-c1@example.test', 'D21V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D21V-SV-C2', 'Sinh viên D21-V C2', 'L1', 'K1', 'd21v-c2@example.test', 'D21V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D21V-SV-CH', 'Sinh viên D21-V giữ chỗ', 'L1', 'K1', 'd21v-ch@example.test', 'D21V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D21V-SV-D1', 'Sinh viên D21-V D1', 'L1', 'K1', 'd21v-d1@example.test', 'D21V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1');

INSERT INTO danh_muc.thiet_bi (ma_thiet_bi, ma_loai, ma_phong, ten_thiet_bi, ngay_nhap_kho, tinh_trang, ngung_su_dung)
VALUES
    ('D21V-TB-A1', '019c0000-0000-7000-8000-0d210c000001', '019c0000-0000-7000-8000-0d210b000001', 'TB A1', DATE '2026-01-01', 'SAN_SANG', false),
    ('D21V-TB-A2', '019c0000-0000-7000-8000-0d210c000001', '019c0000-0000-7000-8000-0d210b000001', 'TB A2', DATE '2026-01-01', 'SAN_SANG', false),
    ('D21V-TB-B1', '019c0000-0000-7000-8000-0d210c000002', '019c0000-0000-7000-8000-0d210b000001', 'TB B1', DATE '2026-01-01', 'SAN_SANG', false),
    ('D21V-TB-C1', '019c0000-0000-7000-8000-0d210c000003', '019c0000-0000-7000-8000-0d210b000001', 'TB C1', DATE '2026-01-01', 'SAN_SANG', false),
    ('D21V-TB-C2', '019c0000-0000-7000-8000-0d210c000003', '019c0000-0000-7000-8000-0d210b000001', 'TB C2', DATE '2026-01-01', 'SAN_SANG', false),
    ('D21V-TB-G1', '019c0000-0000-7000-8000-0d210c000004', '019c0000-0000-7000-8000-0d210b000001', 'TB G1', DATE '2026-01-01', 'SAN_SANG', false),
    ('D21V-TB-H1', '019c0000-0000-7000-8000-0d210c000005', '019c0000-0000-7000-8000-0d210b000001', 'TB H1', DATE '2026-01-01', 'SAN_SANG', false);

INSERT INTO danh_muc.lich_su_gia_tri (ma_lich_su, ma_thiet_bi, gia_tri)
VALUES
    ('019c0000-0000-7000-8000-0d210e000001', 'D21V-TB-A1', 10000000),
    ('019c0000-0000-7000-8000-0d210e000002', 'D21V-TB-A2', 10000000),
    ('019c0000-0000-7000-8000-0d210e000003', 'D21V-TB-B1', 10000000),
    ('019c0000-0000-7000-8000-0d210e000004', 'D21V-TB-C1', 10000000),
    ('019c0000-0000-7000-8000-0d210e000005', 'D21V-TB-C2', 10000000),
    ('019c0000-0000-7000-8000-0d210e000006', 'D21V-TB-G1', 10000000),
    ('019c0000-0000-7000-8000-0d210e000007', 'D21V-TB-H1', 10000000);

INSERT INTO muon_tra.phieu_yeu_cau_muon (ma_yeu_cau, ma_sv, ma_phong, ma_nv_duyet, thoi_gian_gui, thoi_gian_muon_du_kien_gio, trang_thai, ly_do_tu_choi, thoi_diem_duyet, han_giu_cho)
VALUES
    ('YC-261130-921001', 'D21V-SV-B1', '019c0000-0000-7000-8000-0d210b000001', NULL, TIMESTAMPTZ '2026-11-30 01:00:00+00', 2, 'CHO_DUYET', NULL, NULL, NULL),
    ('YC-261130-921002', 'D21V-SV-B2', '019c0000-0000-7000-8000-0d210b000001', NULL, TIMESTAMPTZ '2026-11-30 01:00:00+00', 2, 'CHO_DUYET', NULL, NULL, NULL),
    ('YC-261130-921003', 'D21V-SV-CH', '019c0000-0000-7000-8000-0d210b000001', '019c0000-0000-7000-8000-0d210a000001', TIMESTAMPTZ '2026-11-30 01:30:00+00', 2, 'DA_DUYET', NULL, TIMESTAMPTZ '2026-11-30 02:00:00+00', TIMESTAMPTZ '2026-11-30 03:30:00+00');

INSERT INTO muon_tra.chi_tiet_yeu_cau_muon (ma_yeu_cau, ma_loai, so_luong)
VALUES
    ('YC-261130-921001', '019c0000-0000-7000-8000-0d210c000002', 1),
    ('YC-261130-921002', '019c0000-0000-7000-8000-0d210c000002', 1),
    ('YC-261130-921003', '019c0000-0000-7000-8000-0d210c000003', 1);
