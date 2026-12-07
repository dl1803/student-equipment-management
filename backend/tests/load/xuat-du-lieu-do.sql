SELECT json_build_object(
    'dsMaThe', (
        SELECT COALESCE(json_agg(s.ma_sv ORDER BY s.ma_sv), '[]'::json)
        FROM (
            SELECT sv.ma_sv
            FROM sinh_vien.sinh_vien sv
            WHERE sv.trang_thai_hoc = 'DANG_HOC'
              AND EXISTS (
                  SELECT 1 FROM quy_dinh.quy_dinh_muon q
                  WHERE q.ma_nhom = sv.ma_nhom AND q.ma_loai IS NULL
              )
            ORDER BY sv.ma_sv
            LIMIT 200
        ) s
    ),
    'dsThietBi', (
        SELECT COALESCE(
            json_agg(json_build_object('maThietBi', t.ma_thiet_bi, 'maPhong', t.ma_phong, 'maLoai', t.ma_loai) ORDER BY t.ma_thiet_bi),
            '[]'::json)
        FROM (
            SELECT tb.ma_thiet_bi, tb.ma_phong, tb.ma_loai
            FROM danh_muc.thiet_bi tb
            WHERE tb.tinh_trang = 'SAN_SANG'
              AND tb.ngung_su_dung = false
              AND tb.ma_phong IN (
                  SELECT nvp.ma_phong
                  FROM tai_khoan.nhan_vien_phong nvp
                  JOIN tai_khoan.nguoi_dung_he_thong nd ON nd.ma_nguoi_dung = nvp.ma_nguoi_dung
                  WHERE nd.ten_dang_nhap = '<TEN_DANG_NHAP_NV>'
              )
            ORDER BY tb.ma_thiet_bi
            LIMIT 200
        ) t
    ),
    'dsMaLoai', (
        SELECT COALESCE(json_agg(l.ma_loai ORDER BY l.ma_loai), '[]'::json)
        FROM danh_muc.loai_thiet_bi l
        WHERE NOT l.ngung_su_dung
    ),
    'dsMaPhong', (
        SELECT COALESCE(json_agg(p.ma_phong ORDER BY p.ma_phong), '[]'::json)
        FROM danh_muc.phong_thiet_bi p
    ),
    'dsTuKhoa', (
        SELECT COALESCE(json_agg(DISTINCT split_part(l.ten_loai, ' ', 1)), '[]'::json)
        FROM danh_muc.loai_thiet_bi l
        WHERE NOT l.ngung_su_dung
    )
) AS du_lieu_do;
