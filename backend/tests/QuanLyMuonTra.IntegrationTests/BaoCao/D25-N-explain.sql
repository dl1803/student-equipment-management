-- @@ Kho
SELECT l.ma_loai AS "MaLoai", l.ten_loai AS "TenLoai", p.ma_phong AS "MaPhong", p.ten_phong AS "TenPhong",
       (count(*) FILTER (WHERE t.tinh_trang = 'SAN_SANG'))::integer AS "SoSanSang",
       (count(*) FILTER (WHERE t.tinh_trang = 'DANG_DUOC_MUON'))::integer AS "SoDangDuocMuon",
       (count(*) FILTER (WHERE t.tinh_trang = 'DANG_BAO_TRI_SUA_CHUA'))::integer AS "SoDangBaoTriSuaChua",
       (count(*) FILTER (WHERE t.tinh_trang = 'DA_THANH_LY'))::integer AS "SoDaThanhLy",
       (count(*) FILTER (WHERE t.tinh_trang = 'DA_BAO_MAT'))::integer AS "SoDaBaoMat",
       count(*)::integer AS "Tong"
FROM danh_muc.thiet_bi t
JOIN danh_muc.loai_thiet_bi l ON l.ma_loai = t.ma_loai
JOIN danh_muc.phong_thiet_bi p ON p.ma_phong = t.ma_phong
GROUP BY l.ma_loai, l.ten_loai, p.ma_phong, p.ten_phong
ORDER BY l.ten_loai, p.ten_phong, l.ma_loai, p.ma_phong
-- @@ QuaHan
SELECT p.ma_phieu AS "MaPhieu", p.ma_sv AS "MaSv", s.ho_ten AS "HoTen", s.lop AS "Lop",
       p.ngay_gio_muon AS "NgayGioMuon", p.ngay_gio_hen_tra AS "NgayGioHenTra",
       (CASE
            WHEN '2026-11-23T05:00:00Z'::timestamptz <= p.ngay_gio_hen_tra + make_interval(mins => ts.an_han_phut) THEN 0
            ELSE GREATEST(
                1,
                ('2026-11-23T05:00:00Z'::timestamptz AT TIME ZONE 'Asia/Ho_Chi_Minh')::date
                    - (p.ngay_gio_hen_tra AT TIME ZONE 'Asia/Ho_Chi_Minh')::date)
        END)::integer AS "SoNgayTre",
       c.ma_thiet_bi AS "MaThietBi", t.ten_thiet_bi AS "TenThietBi", ph.ten_phong AS "TenPhong"
FROM muon_tra.phieu_muon p
JOIN muon_tra.chi_tiet_phieu_muon c ON c.ma_phieu = p.ma_phieu
JOIN sinh_vien.sinh_vien s ON s.ma_sv = p.ma_sv
JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = c.ma_thiet_bi
JOIN danh_muc.phong_thiet_bi ph ON ph.ma_phong = t.ma_phong
CROSS JOIN (SELECT an_han_phut FROM quy_dinh.tham_so_he_thong WHERE id = 1) ts
WHERE p.trang_thai = 'QUA_HAN'
  AND c.ket_qua_kiem_tra IS NULL
  AND (p.ngay_gio_hen_tra AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN '0001-01-01'::date AND '9999-12-31'::date
ORDER BY p.ngay_gio_hen_tra, p.ma_phieu, c.ma_thiet_bi
-- @@ HuHongMat
SELECT c.ma_thiet_bi AS "MaThietBi", t.ten_thiet_bi AS "TenThietBi", l.ten_loai AS "TenLoai", ph.ten_phong AS "TenPhong",
       c.ket_qua_kiem_tra AS "KetQuaKiemTra", c.tinh_trang_khi_tra AS "TinhTrangKhiTra",
       p.ma_phieu AS "MaPhieu", p.ma_sv AS "MaSv", s.ho_ten AS "HoTen", p.ngay_gio_muon AS "NgayGioMuon",
       c.ngay_gio_tra_thuc_te AS "NgayGioTraThucTe", bb.ma_bien_ban AS "MaBienBan"
FROM muon_tra.chi_tiet_phieu_muon c
JOIN muon_tra.phieu_muon p ON p.ma_phieu = c.ma_phieu
JOIN sinh_vien.sinh_vien s ON s.ma_sv = p.ma_sv
JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = c.ma_thiet_bi
JOIN danh_muc.loai_thiet_bi l ON l.ma_loai = t.ma_loai
JOIN danh_muc.phong_thiet_bi ph ON ph.ma_phong = t.ma_phong
LEFT JOIN vi_pham.chi_tiet_bien_ban bb
       ON bb.ma_phieu_muon = c.ma_phieu
      AND bb.ma_thiet_bi = c.ma_thiet_bi
      AND bb.loai_vi_pham = (CASE WHEN c.ket_qua_kiem_tra = 'MAT' THEN 'MAT' ELSE 'HU_HONG' END)
      AND NOT bb.bien_ban_da_huy
WHERE c.ket_qua_kiem_tra IN ('HU_HONG', 'THIEU_PHU_KIEN', 'MAT')
  AND (p.ngay_gio_muon AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN '0001-01-01'::date AND '9999-12-31'::date
ORDER BY p.ngay_gio_muon, p.ma_phieu, c.ma_thiet_bi
-- @@ TanSuatMuon
SELECT l.ma_loai AS "MaLoai", l.ten_loai AS "TenLoai",
       count(*)::integer AS "SoLuotMuon",
       count(DISTINCT p.ma_phieu)::integer AS "SoPhieuMuon"
FROM muon_tra.chi_tiet_phieu_muon c
JOIN muon_tra.phieu_muon p ON p.ma_phieu = c.ma_phieu
JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = c.ma_thiet_bi
JOIN danh_muc.loai_thiet_bi l ON l.ma_loai = t.ma_loai
WHERE (p.ngay_gio_muon AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN '0001-01-01'::date AND '9999-12-31'::date
GROUP BY l.ma_loai, l.ten_loai
ORDER BY l.ten_loai, l.ma_loai
-- @@ ViPhamSinhVien
SELECT s.ma_sv AS "MaSv", s.ho_ten AS "HoTen", s.lop AS "Lop",
       (count(*) FILTER (WHERE v.loai_vi_pham = 'TRA_TRE'))::integer AS "SoTraTre",
       (count(*) FILTER (WHERE v.loai_vi_pham = 'HU_HONG'))::integer AS "SoHuHong",
       (count(*) FILTER (WHERE v.loai_vi_pham = 'MAT'))::integer AS "SoMat",
       (count(*) FILTER (WHERE v.loai_vi_pham = 'KHONG_DEN_NHAN'))::integer AS "SoKhongDenNhan",
       count(*)::integer AS "TongSoViPham"
FROM vi_pham.vi_pham v
JOIN sinh_vien.sinh_vien s ON s.ma_sv = v.ma_sv
WHERE (v.thoi_diem_ghi_nhan AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN '0001-01-01'::date AND '9999-12-31'::date
GROUP BY s.ma_sv, s.ho_ten, s.lop
ORDER BY s.ma_sv
-- @@ BaoTriThanhLy
SELECT x."LoaiBanGhi", x."MaThietBi", x."TenThietBi", x."TenPhong", x."LoaiThucHien",
       x."NgayLap", x."NgayHoanThanh", x."KetQuaBaoTri", x."NoiDungThucHien",
       x."MaQuyetDinh", x."NgayThanhLy"
FROM (
    SELECT 'BAO_TRI'::text AS "LoaiBanGhi", bt.ma_thiet_bi AS "MaThietBi", t.ten_thiet_bi AS "TenThietBi",
           ph.ten_phong AS "TenPhong", bt.loai_thuc_hien AS "LoaiThucHien", bt.ngay_lap AS "NgayLap",
           bt.ngay_hoan_thanh AS "NgayHoanThanh", bt.ket_qua AS "KetQuaBaoTri", bt.noi_dung_thuc_hien AS "NoiDungThucHien",
           NULL::text AS "MaQuyetDinh", NULL::date AS "NgayThanhLy", bt.ma_bao_tri AS "MaBaoTri"
    FROM bao_tri.bao_tri_sua_chua bt
    JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = bt.ma_thiet_bi
    JOIN danh_muc.phong_thiet_bi ph ON ph.ma_phong = t.ma_phong
    WHERE (bt.ngay_lap AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN '0001-01-01'::date AND '9999-12-31'::date
    UNION ALL
    SELECT 'THANH_LY'::text, ct.ma_thiet_bi, t.ten_thiet_bi, ph.ten_phong, NULL::text, NULL::timestamptz, NULL::timestamptz,
           NULL::text, NULL::text, qd.ma_quyet_dinh, qd.ngay_thanh_ly, NULL::uuid
    FROM bao_tri.chi_tiet_thanh_ly ct
    JOIN bao_tri.quyet_dinh_thanh_ly qd ON qd.ma_quyet_dinh = ct.ma_quyet_dinh
    JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = ct.ma_thiet_bi
    JOIN danh_muc.phong_thiet_bi ph ON ph.ma_phong = t.ma_phong
    WHERE qd.ngay_thanh_ly BETWEEN '0001-01-01'::date AND '9999-12-31'::date
) x
ORDER BY x."LoaiBanGhi", x."NgayLap", x."NgayThanhLy", x."MaQuyetDinh", x."MaThietBi", x."MaBaoTri"
-- @@ DsDenHanBaoTri
SELECT t.ma_thiet_bi AS "MaThietBi", t.ten_thiet_bi AS "TenThietBi", t.ma_loai AS "MaLoai", l.ten_loai AS "TenLoai",
       t.ma_phong AS "MaPhong", p.ten_phong AS "TenPhong", t.tinh_trang AS "TinhTrang",
       (COALESCE((bt.lan_cuoi AT TIME ZONE 'Asia/Ho_Chi_Minh')::date, t.ngay_nhap_kho) + l.chu_ky_bao_tri) AS "NgayDenHan"
FROM danh_muc.thiet_bi t
JOIN danh_muc.loai_thiet_bi l ON l.ma_loai = t.ma_loai
JOIN danh_muc.phong_thiet_bi p ON p.ma_phong = t.ma_phong
LEFT JOIN LATERAL (
    SELECT max(b.ngay_hoan_thanh) AS lan_cuoi
    FROM bao_tri.bao_tri_sua_chua b
    WHERE b.ma_thiet_bi = t.ma_thiet_bi
      AND b.loai_thuc_hien = 'BAO_TRI_DINH_KY'
      AND b.ngay_hoan_thanh IS NOT NULL) bt ON true
WHERE t.tinh_trang IN ('SAN_SANG', 'DANG_DUOC_MUON')
  AND t.ma_phong = ANY(ARRAY(SELECT ma_phong FROM danh_muc.phong_thiet_bi))
  AND '2026-11-23'::date >= (COALESCE((bt.lan_cuoi AT TIME ZONE 'Asia/Ho_Chi_Minh')::date, t.ngay_nhap_kho) + l.chu_ky_bao_tri)
ORDER BY (COALESCE((bt.lan_cuoi AT TIME ZONE 'Asia/Ho_Chi_Minh')::date, t.ngay_nhap_kho) + l.chu_ky_bao_tri), t.ma_thiet_bi
OFFSET 0 LIMIT 100
-- @@ DsChoTiepNhanSuaChua
SELECT t.ma_thiet_bi AS "MaThietBi", t.ten_thiet_bi AS "TenThietBi",
       t.ma_phong AS "MaPhong", p.ten_phong AS "TenPhong",
       (SELECT c.ma_phieu
        FROM muon_tra.chi_tiet_phieu_muon c
        WHERE c.ma_thiet_bi = t.ma_thiet_bi
          AND c.ket_qua_kiem_tra IN ('HU_HONG', 'THIEU_PHU_KIEN')
        ORDER BY c.ngay_gio_tra_thuc_te DESC, c.ma_chi_tiet DESC
        LIMIT 1) AS "MaPhieuMuon"
FROM danh_muc.thiet_bi t
JOIN danh_muc.phong_thiet_bi p ON p.ma_phong = t.ma_phong
WHERE t.tinh_trang = 'DANG_BAO_TRI_SUA_CHUA'
  AND t.ma_phong = ANY(ARRAY(SELECT ma_phong FROM danh_muc.phong_thiet_bi))
  AND NOT EXISTS (
      SELECT 1 FROM bao_tri.bao_tri_sua_chua b
      WHERE b.ma_thiet_bi = t.ma_thiet_bi AND b.ket_qua IS NULL)
ORDER BY t.ma_thiet_bi OFFSET 0 LIMIT 100
-- @@ DsChoQuyetDinhThanhLy
SELECT t.ma_thiet_bi AS "MaThietBi", t.ten_thiet_bi AS "TenThietBi",
       t.ma_loai AS "MaLoai", t.ma_phong AS "MaPhong", p.ten_phong AS "TenPhong",
       g.ma_bao_tri AS "MaBaoTri", g.noi_dung_thuc_hien AS "NoiDungThucHien",
       g.ngay_hoan_thanh AS "NgayHoanThanh",
       (SELECT v.gia_tri FROM danh_muc.lich_su_gia_tri v
        WHERE v.ma_thiet_bi = t.ma_thiet_bi
        ORDER BY v.ngay_cap_nhat DESC, v.ma_lich_su DESC LIMIT 1)::bigint AS "GiaTriHienHanh"
FROM (
    SELECT DISTINCT ON (b.ma_thiet_bi)
           b.ma_thiet_bi, b.ma_bao_tri, b.noi_dung_thuc_hien, b.ket_qua, b.ngay_hoan_thanh
    FROM bao_tri.bao_tri_sua_chua b
    WHERE b.ket_qua IS NOT NULL
    ORDER BY b.ma_thiet_bi, b.ngay_hoan_thanh DESC, b.ma_bao_tri DESC) g
JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = g.ma_thiet_bi
JOIN danh_muc.phong_thiet_bi p ON p.ma_phong = t.ma_phong
WHERE g.ket_qua = 'DE_XUAT_THANH_LY'
  AND t.tinh_trang = 'DANG_BAO_TRI_SUA_CHUA'
  AND NOT EXISTS (
      SELECT 1 FROM bao_tri.chi_tiet_thanh_ly c WHERE c.ma_thiet_bi = t.ma_thiet_bi)
ORDER BY g.ngay_hoan_thanh, t.ma_thiet_bi OFFSET 0 LIMIT 100
