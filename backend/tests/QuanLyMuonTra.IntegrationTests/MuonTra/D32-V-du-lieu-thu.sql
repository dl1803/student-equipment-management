INSERT INTO quy_dinh.tham_so_he_thong (id, gio_mo_cua, gio_dong_cua)
VALUES (1, TIME '07:00', TIME '17:00')
ON CONFLICT (id) DO UPDATE SET gio_mo_cua = EXCLUDED.gio_mo_cua, gio_dong_cua = EXCLUDED.gio_dong_cua;

INSERT INTO tai_khoan.nguoi_dung_he_thong (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten)
VALUES ('019c0000-0000-7000-8000-0d320a000001', 'd32v-nv1', 'khong-dung-de-dang-nhap', 'Nhan vien D32-V')
ON CONFLICT DO NOTHING;

INSERT INTO tai_khoan.nhan_vien_quan_ly (ma_nguoi_dung, ma_nv)
VALUES ('019c0000-0000-7000-8000-0d320a000001', 'D32V-NV1')
ON CONFLICT DO NOTHING;

INSERT INTO danh_muc.phong_thiet_bi (ma_phong, ten_phong, co_so)
VALUES
    ('019c0000-0000-7000-8000-0d320b000001', 'D32-V Phong P1', 'D32-V Co so'),
    ('019c0000-0000-7000-8000-0d320b000002', 'D32-V Phong P2', 'D32-V Co so')
ON CONFLICT DO NOTHING;

INSERT INTO tai_khoan.nhan_vien_phong (ma_nguoi_dung, ma_phong)
VALUES
    ('019c0000-0000-7000-8000-0d320a000001', '019c0000-0000-7000-8000-0d320b000001'),
    ('019c0000-0000-7000-8000-0d320a000001', '019c0000-0000-7000-8000-0d320b000002')
ON CONFLICT DO NOTHING;

INSERT INTO danh_muc.loai_thiet_bi (ma_loai, ten_loai, chu_ky_bao_tri, phi_tre_moi_ngay, ngung_su_dung)
VALUES
    ('019c0000-0000-7000-8000-0d320c000001', 'D32-V Loai L1', 30, 50000, false),
    ('019c0000-0000-7000-8000-0d320c000002', 'D32-V Loai L2', 30, 30000, false)
ON CONFLICT DO NOTHING;

INSERT INTO sinh_vien.nhom_sinh_vien (ma_nhom, ten_nhom)
VALUES ('D32V-NHOM', 'Nhom D32-V');

INSERT INTO quy_dinh.quy_dinh_muon (ma_quy_dinh, ma_nhom, ma_loai, so_thiet_bi_toi_da, thoi_gian_muon_toi_da_gio)
VALUES ('019c0000-0000-7000-8000-0d320d000001', 'D32V-NHOM', NULL, 4, 5);

INSERT INTO sinh_vien.sinh_vien (ma_sv, ho_ten, lop, khoa, email, ma_nhom, han_the, trang_thai_hoc, trang_thai_quyen_muon, hoc_ky)
VALUES
    ('D32V-SV-A1', 'Sinh vien D32-V A1', 'L1', 'K1', 'd32v-a1@example.test', 'D32V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D32V-SV-A2', 'Sinh vien D32-V A2', 'L1', 'K1', 'd32v-a2@example.test', 'D32V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D32V-SV-A3', 'Sinh vien D32-V A3', 'L1', 'K1', 'd32v-a3@example.test', 'D32V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D32V-SV-B1', 'Sinh vien D32-V B1', 'L1', 'K1', 'd32v-b1@example.test', 'D32V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D32V-SV-B2', 'Sinh vien D32-V B2', 'L1', 'K1', 'd32v-b2@example.test', 'D32V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D32V-SV-C1', 'Sinh vien D32-V C1', 'L1', 'K1', 'd32v-c1@example.test', 'D32V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D32V-SV-C2', 'Sinh vien D32-V C2', 'L1', 'K1', 'd32v-c2@example.test', 'D32V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D32V-SV-C3', 'Sinh vien D32-V C3', 'L1', 'K1', 'd32v-c3@example.test', 'D32V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D32V-SV-D1', 'Sinh vien D32-V D1', 'L1', 'K1', 'd32v-d1@example.test', 'D32V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1'),
    ('D32V-SV-D2', 'Sinh vien D32-V D2', 'L1', 'K1', 'd32v-d2@example.test', 'D32V-NHOM', DATE '2030-12-31', 'DANG_HOC', 'BINH_THUONG', '2026-1');

INSERT INTO danh_muc.thiet_bi (ma_thiet_bi, ma_loai, ma_phong, ten_thiet_bi, ngay_nhap_kho, tinh_trang, ngung_su_dung)
VALUES
    ('D32V-TB-11', '019c0000-0000-7000-8000-0d320c000001', '019c0000-0000-7000-8000-0d320b000001', 'TB 11', DATE '2026-01-01', 'SAN_SANG', false),
    ('D32V-TB-12', '019c0000-0000-7000-8000-0d320c000002', '019c0000-0000-7000-8000-0d320b000001', 'TB 12', DATE '2026-01-01', 'SAN_SANG', false),
    ('D32V-TB-21', '019c0000-0000-7000-8000-0d320c000001', '019c0000-0000-7000-8000-0d320b000002', 'TB 21', DATE '2026-01-01', 'SAN_SANG', false),
    ('D32V-TB-22', '019c0000-0000-7000-8000-0d320c000002', '019c0000-0000-7000-8000-0d320b000002', 'TB 22', DATE '2026-01-01', 'DANG_DUOC_MUON', false);

INSERT INTO danh_muc.lich_su_gia_tri (ma_lich_su, ma_thiet_bi, gia_tri)
VALUES
    ('019c0000-0000-7000-8000-0d320e000001', 'D32V-TB-11', 10000000),
    ('019c0000-0000-7000-8000-0d320e000002', 'D32V-TB-12', 10000000),
    ('019c0000-0000-7000-8000-0d320e000003', 'D32V-TB-21', 10000000),
    ('019c0000-0000-7000-8000-0d320e000004', 'D32V-TB-22', 10000000);

INSERT INTO muon_tra.phieu_yeu_cau_muon (ma_yeu_cau, ma_sv, ma_phong, ma_nv_duyet, thoi_gian_gui, thoi_gian_muon_du_kien_gio, trang_thai, ly_do_tu_choi, thoi_diem_duyet, han_giu_cho)
VALUES
    ('YC-261213-932001', 'D32V-SV-C1', '019c0000-0000-7000-8000-0d320b000002', '019c0000-0000-7000-8000-0d320a000001', TIMESTAMPTZ '2026-12-13 04:00:00+00', 2, 'DA_DUYET', NULL, TIMESTAMPTZ '2026-12-13 04:20:00+00', TIMESTAMPTZ '2026-12-13 04:50:00+00');

INSERT INTO muon_tra.chi_tiet_yeu_cau_muon (ma_yeu_cau, ma_loai, so_luong)
VALUES ('YC-261213-932001', '019c0000-0000-7000-8000-0d320c000001', 1);

INSERT INTO muon_tra.dang_ky_cho (ma_dang_ky, ma_sv, ma_phong, ma_loai, thoi_diem_dang_ky, so_thu_tu_cho, trang_thai, han_giu_cho)
VALUES
    ('DK-261213-932001', 'D32V-SV-A1', '019c0000-0000-7000-8000-0d320b000001', '019c0000-0000-7000-8000-0d320c000001', TIMESTAMPTZ '2026-12-13 03:00:00+00', NULL, 'DA_THONG_BAO', TIMESTAMPTZ '2026-12-13 04:50:00+00'),
    ('DK-261213-932002', 'D32V-SV-A2', '019c0000-0000-7000-8000-0d320b000001', '019c0000-0000-7000-8000-0d320c000001', TIMESTAMPTZ '2026-12-13 03:10:00+00', 1, 'DANG_CHO', NULL),
    ('DK-261213-932003', 'D32V-SV-A3', '019c0000-0000-7000-8000-0d320b000001', '019c0000-0000-7000-8000-0d320c000001', TIMESTAMPTZ '2026-12-13 03:20:00+00', 2, 'DANG_CHO', NULL),
    ('DK-261213-932011', 'D32V-SV-B1', '019c0000-0000-7000-8000-0d320b000001', '019c0000-0000-7000-8000-0d320c000002', TIMESTAMPTZ '2026-12-13 03:00:00+00', NULL, 'DA_THONG_BAO', TIMESTAMPTZ '2026-12-13 05:15:00+00'),
    ('DK-261213-932012', 'D32V-SV-B2', '019c0000-0000-7000-8000-0d320b000001', '019c0000-0000-7000-8000-0d320c000002', TIMESTAMPTZ '2026-12-13 03:10:00+00', 1, 'DANG_CHO', NULL),
    ('DK-261213-932021', 'D32V-SV-C2', '019c0000-0000-7000-8000-0d320b000002', '019c0000-0000-7000-8000-0d320c000001', TIMESTAMPTZ '2026-12-13 03:10:00+00', 1, 'DANG_CHO', NULL),
    ('DK-261213-932022', 'D32V-SV-C3', '019c0000-0000-7000-8000-0d320b000002', '019c0000-0000-7000-8000-0d320c000001', TIMESTAMPTZ '2026-12-13 03:20:00+00', 2, 'DANG_CHO', NULL),
    ('DK-261213-932031', 'D32V-SV-D1', '019c0000-0000-7000-8000-0d320b000002', '019c0000-0000-7000-8000-0d320c000002', TIMESTAMPTZ '2026-12-13 03:00:00+00', 1, 'DANG_CHO', NULL),
    ('DK-261213-932032', 'D32V-SV-D2', '019c0000-0000-7000-8000-0d320b000002', '019c0000-0000-7000-8000-0d320c000002', TIMESTAMPTZ '2026-12-13 03:10:00+00', 2, 'DANG_CHO', NULL);
