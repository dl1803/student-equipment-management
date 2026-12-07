INSERT INTO sinh_vien.nhom_sinh_vien (ma_nhom, ten_nhom)
VALUES ('D25_DAI_HOC', 'D25 Đại học'), ('D25_CAO_HOC', 'D25 Cao học')
ON CONFLICT (ma_nhom) DO NOTHING;

INSERT INTO quy_dinh.tham_so_he_thong (id) VALUES (1) ON CONFLICT (id) DO NOTHING;

INSERT INTO tai_khoan.nguoi_dung_he_thong (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten, email)
SELECT ('019c0000-0000-7000-8000-d251' || lpad(g::text, 8, '0'))::uuid,
       'd25-nv-' || g, 'khong-dung-dang-nhap', 'Nhân viên D25 ' || g, 'd25-nv-' || g || '@example.test'
FROM generate_series(1, 5) AS g;

INSERT INTO tai_khoan.nhan_vien_quan_ly (ma_nguoi_dung, ma_nv)
SELECT ('019c0000-0000-7000-8000-d251' || lpad(g::text, 8, '0'))::uuid, 'D25-NV-' || g
FROM generate_series(1, 5) AS g;

INSERT INTO tai_khoan.nguoi_dung_he_thong (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten)
VALUES ('019c0000-0000-7000-8000-d25200000001', 'd25-qt-1', 'khong-dung-dang-nhap', 'Quản trị D25');

INSERT INTO tai_khoan.quan_tri_vien (ma_nguoi_dung, ma_qt)
VALUES ('019c0000-0000-7000-8000-d25200000001', 'D25-QT-1');

INSERT INTO danh_muc.phong_thiet_bi (ma_phong, ten_phong, co_so)
SELECT ('019c0000-0000-7000-8000-d253' || lpad(g::text, 8, '0'))::uuid, 'Phòng D25 ' || g, 'Cơ sở D25'
FROM generate_series(1, 3) AS g;

INSERT INTO danh_muc.loai_thiet_bi (ma_loai, ten_loai, mo_ta, hang_san_xuat, chu_ky_bao_tri, phi_tre_moi_ngay)
SELECT ('019c0000-0000-7000-8000-d254' || lpad(g::text, 8, '0'))::uuid,
       'Loại D25 ' || lpad(g::text, 2, '0'), 'Mô tả loại D25 ' || g, 'Hãng D25', 60 + (g % 4) * 30, 10000 * (1 + g % 5)
FROM generate_series(1, 20) AS g;

INSERT INTO danh_muc.nha_cung_cap (ma_ncc, ten_ncc, thong_tin_lien_he)
SELECT ('019c0000-0000-7000-8000-d255' || lpad(g::text, 8, '0'))::uuid, 'NCC D25 ' || g, 'lien-he-' || g || '@example.test'
FROM generate_series(1, 5) AS g;

INSERT INTO quy_dinh.khung_phat (ma_khung, ten_khung, ty_le_phan_tram)
VALUES ('019c0000-0000-7000-8000-d25600000001', 'Khung D25 Nhẹ', 15.00),
       ('019c0000-0000-7000-8000-d25600000002', 'Khung D25 Vừa', 40.00),
       ('019c0000-0000-7000-8000-d25600000003', 'Khung D25 Nặng', 80.00);

INSERT INTO danh_muc.thiet_bi (ma_thiet_bi, ma_loai, ma_phong, ten_thiet_bi, mo_ta, thong_so_ky_thuat, ngay_nhap_kho, tinh_trang, vi_tri_ke, vi_tri_tu)
SELECT 'D25-TB-' || lpad(g::text, 5, '0'),
       ('019c0000-0000-7000-8000-d254' || lpad((1 + g % 20)::text, 8, '0'))::uuid,
       ('019c0000-0000-7000-8000-d253' || lpad((1 + g % 3)::text, 8, '0'))::uuid,
       'Thiết bị D25 ' || g, 'Mô tả thiết bị D25 ' || g, 'Thông số D25 ' || g,
       DATE '2025-09-01' + (g % 120),
       CASE WHEN g <= 250 THEN 'DANG_DUOC_MUON'
            WHEN g <= 310 THEN 'DANG_BAO_TRI_SUA_CHUA'
            WHEN g <= 330 THEN 'DA_THANH_LY'
            WHEN g <= 335 THEN 'DA_BAO_MAT'
            ELSE 'SAN_SANG' END,
       'Kệ ' || (g % 10), 'Tủ ' || (g % 7)
FROM generate_series(1, 2000) AS g;

INSERT INTO danh_muc.lich_su_gia_tri (ma_lich_su, ma_thiet_bi, gia_tri, ngay_cap_nhat)
SELECT ('019c0000-0000-7000-8000-d257' || lpad(g::text, 8, '0'))::uuid,
       'D25-TB-' || lpad(g::text, 5, '0'), 1000000 + (g % 50) * 10000, TIMESTAMPTZ '2025-09-01 08:00+07'
FROM generate_series(1, 2000) AS g;

INSERT INTO danh_muc.lich_su_gia_tri (ma_lich_su, ma_thiet_bi, gia_tri, ngay_cap_nhat)
SELECT ('019c0000-0000-7000-8000-d258' || lpad(g::text, 8, '0'))::uuid,
       'D25-TB-' || lpad(g::text, 5, '0'), 900000 + (g % 50) * 10000, TIMESTAMPTZ '2026-06-01 08:00+07'
FROM generate_series(5, 2000, 5) AS g;

INSERT INTO danh_muc.thiet_bi_nha_cung_cap (ma_thiet_bi, ma_ncc)
SELECT 'D25-TB-' || lpad(g::text, 5, '0'), ('019c0000-0000-7000-8000-d255' || lpad((1 + g % 5)::text, 8, '0'))::uuid
FROM generate_series(1, 2000) AS g;

INSERT INTO danh_muc.thiet_bi_nha_cung_cap (ma_thiet_bi, ma_ncc)
SELECT 'D25-TB-' || lpad(g::text, 5, '0'), ('019c0000-0000-7000-8000-d255' || lpad((1 + (g + 2) % 5)::text, 8, '0'))::uuid
FROM generate_series(3, 2000, 3) AS g;

INSERT INTO luu_tru.anh_tai_len (ma_anh, bucket, khoa_luu_tru, loai_noi_dung, kich_thuoc, nguoi_tai_len, thoi_diem, doi_tuong_loai, doi_tuong_id, giai_doan)
SELECT ('019c0000-0000-7000-8000-d259' || lpad((g * 2 + k)::text, 8, '0'))::uuid,
       'thiet-bi-anh', 'thiet-bi/d25/' || g || '-' || k, 'image/jpeg', 1000,
       '019c0000-0000-7000-8000-d25100000001', TIMESTAMPTZ '2026-01-10 08:00+07' + (g * 2 + k) * INTERVAL '1 minute',
       'THIET_BI', 'D25-TB-' || lpad(g::text, 5, '0'), 'THIET_BI'
FROM generate_series(3, 2000, 3) AS g, generate_series(0, 1) AS k;

INSERT INTO sinh_vien.sinh_vien (ma_sv, ho_ten, lop, khoa, email, ma_nhom, han_the, trang_thai_hoc, hoc_ky)
SELECT 'D25SV' || lpad(g::text, 5, '0'), 'Sinh viên D25 ' || g, 'LOP' || (g % 20), 'Khoa D25',
       'd25sv' || g || '@example.test', CASE WHEN g % 4 = 0 THEN 'D25_CAO_HOC' ELSE 'D25_DAI_HOC' END,
       DATE '2027-06-30', 'DANG_HOC', '2026-1'
FROM generate_series(1, 1000) AS g;

INSERT INTO muon_tra.phieu_muon (ma_phieu, ma_sv, ma_nv_lap, ngay_gio_muon, ngay_gio_hen_tra, trang_thai)
SELECT 'PM-' || to_char(m, 'YYMMDD') || '-' || lpad((900000 + g)::text, 6, '0'),
       'D25SV' || lpad((1 + g % 1000)::text, 5, '0'),
       ('019c0000-0000-7000-8000-d251' || lpad((1 + g % 5)::text, 8, '0'))::uuid,
       m,
       m + CASE WHEN g <= 150 THEN INTERVAL '3 days' WHEN g <= 250 THEN INTERVAL '2 days' ELSE INTERVAL '5 hours' END,
       CASE WHEN g <= 150 THEN 'DANG_MUON' WHEN g <= 250 THEN 'QUA_HAN' ELSE 'DA_TRA' END
FROM (
    SELECT g,
           CASE WHEN g <= 150 THEN TIMESTAMPTZ '2026-11-22 08:00+07' - (g % 3) * INTERVAL '1 hour'
                WHEN g <= 250 THEN TIMESTAMPTZ '2026-11-10 08:00+07' + (g % 10) * INTERVAL '1 day'
                ELSE TIMESTAMPTZ '2026-01-05 08:00+07' + (g % 330) * INTERVAL '1 day' + (g % 9) * INTERVAL '1 hour' END AS m
    FROM generate_series(1, 20000) AS g
) AS x;

INSERT INTO muon_tra.chi_tiet_phieu_muon (ma_chi_tiet, ma_phieu, ma_thiet_bi, tinh_trang_ban_dau, phi_tre_moi_ngay)
SELECT ('019c0000-0000-7000-8000-d25a' || lpad((g * 10)::text, 8, '0'))::uuid,
       p.ma_phieu, 'D25-TB-' || lpad(g::text, 5, '0'), 'Bình thường', 10000
FROM generate_series(1, 250) AS g
JOIN muon_tra.phieu_muon p ON p.ma_sv LIKE 'D25SV%' AND right(p.ma_phieu, 6) = lpad((900000 + g)::text, 6, '0');

INSERT INTO muon_tra.chi_tiet_phieu_muon (ma_chi_tiet, ma_phieu, ma_thiet_bi, tinh_trang_ban_dau, phi_tre_moi_ngay,
                                          tinh_trang_khi_tra, ket_qua_kiem_tra, ngay_gio_tra_thuc_te, ma_nv_nhan_tra, ma_khung)
SELECT ('019c0000-0000-7000-8000-d25a' || lpad((g * 10 + k + 1)::text, 8, '0'))::uuid,
       p.ma_phieu,
       'D25-TB-' || lpad((336 + (g * 7 + k * 13) % 1665)::text, 5, '0'),
       'Bình thường', 10000,
       CASE WHEN r BETWEEN 90 AND 97 THEN 'Hỏng khi trả D25' END,
       CASE WHEN r < 90 THEN 'NGUYEN_VEN' WHEN r < 96 THEN 'HU_HONG' WHEN r < 98 THEN 'THIEU_PHU_KIEN' WHEN r = 98 THEN 'MAT' ELSE 'NGUYEN_VEN' END,
       CASE WHEN r = 98 THEN NULL
            WHEN g % 10 = 0 THEN p.ngay_gio_hen_tra + INTERVAL '2 days'
            ELSE p.ngay_gio_hen_tra - INTERVAL '30 minutes' END,
       ('019c0000-0000-7000-8000-d251' || lpad((1 + g % 5)::text, 8, '0'))::uuid,
       CASE WHEN r BETWEEN 90 AND 97 THEN '019c0000-0000-7000-8000-d25600000002'::uuid END
FROM (
    SELECT g, k, (g * 31 + k * 17) % 100 AS r
    FROM generate_series(251, 20000) AS g, generate_series(0, 2) AS k
    WHERE k <= g % 3
) AS d
JOIN muon_tra.phieu_muon p ON p.ma_sv LIKE 'D25SV%' AND right(p.ma_phieu, 6) = lpad((900000 + d.g)::text, 6, '0');

INSERT INTO vi_pham.bien_ban_vi_pham (ma_bien_ban, ma_phieu_muon, ma_nv_lap, ngay_lap, tong_tien, trang_thai, thoi_diem_nop)
SELECT 'BB-' || to_char(p.ngay_gio_hen_tra, 'YYMMDD') || '-' || lpad((800000 + row_number() OVER (ORDER BY p.ma_phieu))::text, 6, '0'),
       p.ma_phieu, '019c0000-0000-7000-8000-d25100000001', p.ngay_gio_hen_tra + INTERVAL '3 days',
       t.tong, CASE WHEN row_number() OVER (ORDER BY p.ma_phieu) % 3 = 0 THEN 'DA_NOP' ELSE 'CHUA_NOP' END,
       CASE WHEN row_number() OVER (ORDER BY p.ma_phieu) % 3 = 0 THEN p.ngay_gio_hen_tra + INTERVAL '4 days' END
FROM muon_tra.phieu_muon p
JOIN (
    SELECT c.ma_phieu,
           sum(CASE WHEN c.ket_qua_kiem_tra = 'MAT' THEN 1000000
                    WHEN c.ket_qua_kiem_tra IN ('HU_HONG', 'THIEU_PHU_KIEN') THEN 50000
                    ELSE 0 END)
             + sum(CASE WHEN c.ngay_gio_tra_thuc_te > p2.ngay_gio_hen_tra + INTERVAL '1 day' THEN 20000 ELSE 0 END) AS tong
    FROM muon_tra.chi_tiet_phieu_muon c
    JOIN muon_tra.phieu_muon p2 ON p2.ma_phieu = c.ma_phieu
    WHERE c.ma_thiet_bi LIKE 'D25-TB-%'
      AND (c.ket_qua_kiem_tra IN ('HU_HONG', 'THIEU_PHU_KIEN', 'MAT')
           OR c.ngay_gio_tra_thuc_te > p2.ngay_gio_hen_tra + INTERVAL '1 day')
    GROUP BY c.ma_phieu
) AS t ON t.ma_phieu = p.ma_phieu;

INSERT INTO vi_pham.chi_tiet_bien_ban (ma_bien_ban, ma_phieu_muon, ma_thiet_bi, loai_vi_pham, so_ngay_tre, so_tien, ma_khung)
SELECT b.ma_bien_ban, c.ma_phieu, c.ma_thiet_bi,
       CASE WHEN c.ket_qua_kiem_tra = 'MAT' THEN 'MAT' ELSE 'HU_HONG' END,
       NULL,
       CASE WHEN c.ket_qua_kiem_tra = 'MAT' THEN 1000000 ELSE 50000 END,
       CASE WHEN c.ket_qua_kiem_tra = 'MAT' THEN NULL ELSE '019c0000-0000-7000-8000-d25600000002'::uuid END
FROM muon_tra.chi_tiet_phieu_muon c
JOIN vi_pham.bien_ban_vi_pham b ON b.ma_phieu_muon = c.ma_phieu
WHERE c.ma_thiet_bi LIKE 'D25-TB-%' AND c.ket_qua_kiem_tra IN ('HU_HONG', 'THIEU_PHU_KIEN', 'MAT');

INSERT INTO vi_pham.chi_tiet_bien_ban (ma_bien_ban, ma_phieu_muon, ma_thiet_bi, loai_vi_pham, so_ngay_tre, so_tien, ma_khung)
SELECT b.ma_bien_ban, c.ma_phieu, c.ma_thiet_bi, 'TRA_TRE', 2, 20000, NULL
FROM muon_tra.chi_tiet_phieu_muon c
JOIN muon_tra.phieu_muon p ON p.ma_phieu = c.ma_phieu
JOIN vi_pham.bien_ban_vi_pham b ON b.ma_phieu_muon = c.ma_phieu
WHERE c.ma_thiet_bi LIKE 'D25-TB-%' AND c.ngay_gio_tra_thuc_te > p.ngay_gio_hen_tra + INTERVAL '1 day';

INSERT INTO vi_pham.vi_pham (ma_vi_pham, ma_sv, loai_vi_pham, thoi_diem_ghi_nhan, hoc_ky, ma_bien_ban)
SELECT ('019c0000-0000-7000-8000-d25b' || lpad((row_number() OVER (ORDER BY x.ma_bien_ban, x.loai_vi_pham))::text, 8, '0'))::uuid,
       p.ma_sv, x.loai_vi_pham, b.ngay_lap, '2026-1', x.ma_bien_ban
FROM (SELECT DISTINCT ma_bien_ban, loai_vi_pham FROM vi_pham.chi_tiet_bien_ban WHERE ma_thiet_bi LIKE 'D25-TB-%') AS x
JOIN vi_pham.bien_ban_vi_pham b ON b.ma_bien_ban = x.ma_bien_ban
JOIN muon_tra.phieu_muon p ON p.ma_phieu = b.ma_phieu_muon;

INSERT INTO bao_tri.bao_tri_sua_chua (ma_bao_tri, ma_thiet_bi, ma_nv_thuc_hien, loai_thuc_hien, ngay_lap, noi_dung_thuc_hien, ket_qua, ngay_hoan_thanh)
SELECT ('019c0000-0000-7000-8000-d25c' || lpad((g * 3 + k)::text, 8, '0'))::uuid,
       'D25-TB-' || lpad(g::text, 5, '0'),
       ('019c0000-0000-7000-8000-d251' || lpad((1 + g % 5)::text, 8, '0'))::uuid,
       'BAO_TRI_DINH_KY',
       TIMESTAMPTZ '2026-01-10 08:00+07' + ((g + k * 150) % 320) * INTERVAL '1 day',
       'Bảo trì định kỳ D25',
       'DUA_VE_SAN_SANG',
       TIMESTAMPTZ '2026-01-10 08:00+07' + ((g + k * 150) % 320) * INTERVAL '1 day' + INTERVAL '1 day'
FROM generate_series(400, 1500) AS g, generate_series(0, 1) AS k;

INSERT INTO bao_tri.bao_tri_sua_chua (ma_bao_tri, ma_thiet_bi, ma_nv_thuc_hien, loai_thuc_hien, ngay_lap)
SELECT ('019c0000-0000-7000-8000-d25d' || lpad(g::text, 8, '0'))::uuid, 'D25-TB-' || lpad(g::text, 5, '0'),
       '019c0000-0000-7000-8000-d25100000001', 'SUA_CHUA', TIMESTAMPTZ '2026-11-20 08:00+07'
FROM generate_series(251, 270) AS g;

INSERT INTO bao_tri.bao_tri_sua_chua (ma_bao_tri, ma_thiet_bi, ma_nv_thuc_hien, loai_thuc_hien, ngay_lap, noi_dung_thuc_hien, ket_qua, ngay_hoan_thanh)
SELECT ('019c0000-0000-7000-8000-d25e' || lpad(g::text, 8, '0'))::uuid, 'D25-TB-' || lpad(g::text, 5, '0'),
       '019c0000-0000-7000-8000-d25100000001', 'SUA_CHUA', TIMESTAMPTZ '2026-10-01 08:00+07',
       'Không sửa được D25', 'DE_XUAT_THANH_LY', TIMESTAMPTZ '2026-10-05 08:00+07'
FROM generate_series(291, 330) AS g;

INSERT INTO bao_tri.quyet_dinh_thanh_ly (ma_quyet_dinh, ma_qt_lap, ngay_thanh_ly)
SELECT 'QD-261101-' || lpad((700000 + g)::text, 6, '0'), '019c0000-0000-7000-8000-d25200000001', DATE '2026-11-01' + g
FROM generate_series(1, 4) AS g;

INSERT INTO bao_tri.chi_tiet_thanh_ly (ma_quyet_dinh, ma_thiet_bi)
SELECT 'QD-261101-' || lpad((700000 + 1 + (g - 311) / 5)::text, 6, '0'), 'D25-TB-' || lpad(g::text, 5, '0')
FROM generate_series(311, 330) AS g;

INSERT INTO tai_khoan.nhan_vien_phong (ma_nguoi_dung, ma_phong)
SELECT '019c0000-0000-7000-8000-d25100000001'::uuid, ('019c0000-0000-7000-8000-d253' || lpad(g::text, 8, '0'))::uuid
FROM generate_series(1, 3) AS g;

ANALYZE danh_muc.thiet_bi;
ANALYZE danh_muc.lich_su_gia_tri;
ANALYZE danh_muc.thiet_bi_nha_cung_cap;
ANALYZE luu_tru.anh_tai_len;
ANALYZE sinh_vien.sinh_vien;
ANALYZE muon_tra.phieu_muon;
ANALYZE muon_tra.chi_tiet_phieu_muon;
ANALYZE vi_pham.bien_ban_vi_pham;
ANALYZE vi_pham.chi_tiet_bien_ban;
ANALYZE vi_pham.vi_pham;
ANALYZE bao_tri.bao_tri_sua_chua;
ANALYZE bao_tri.chi_tiet_thanh_ly;
