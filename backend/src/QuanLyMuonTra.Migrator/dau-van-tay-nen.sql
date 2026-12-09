-- Chạy với search_path = pg_catalog để định nghĩa đối tượng luôn được xuất cùng cách.
-- Bỏ qua dữ liệu, giá trị hiện tại của sequence, chủ sở hữu và quyền theo môi trường.
WITH schema_ung_dung AS (
    SELECT oid, nspname
    FROM pg_namespace
    WHERE nspname IN ('tai_khoan', 'sinh_vien', 'danh_muc', 'quy_dinh', 'muon_tra', 'vi_pham',
                      'bao_tri', 'thong_bao', 'nhat_ky', 'luu_tru', 'truong_gia_lap')
), dinh_nghia (noi_dung) AS (
    SELECT jsonb_build_array('schema', nspname)::text
    FROM schema_ung_dung
    UNION ALL
    SELECT jsonb_build_array('quan_he', n.nspname, c.relname, c.relkind, c.relpersistence,
                             c.relrowsecurity, c.relforcerowsecurity, c.relispartition,
                             CASE WHEN c.relkind IN ('v', 'm') THEN pg_get_viewdef(c.oid) END,
                             CASE WHEN c.relkind = 'p' THEN pg_get_partkeydef(c.oid) END,
                             pg_get_expr(c.relpartbound, c.oid))::text
    FROM pg_class c JOIN schema_ung_dung n ON n.oid = c.relnamespace
    WHERE c.relkind IN ('r', 'p', 'S', 'v', 'm', 'f', 'c')
    UNION ALL
    SELECT jsonb_build_array('cot', n.nspname, c.relname, a.attnum, a.attname,
                             format_type(a.atttypid, a.atttypmod), a.attnotnull,
                             a.attidentity, a.attgenerated, a.attcollation::regcollation,
                             pg_get_expr(d.adbin, d.adrelid))::text
    FROM pg_attribute a
    JOIN pg_class c ON c.oid = a.attrelid
    JOIN schema_ung_dung n ON n.oid = c.relnamespace
    LEFT JOIN pg_attrdef d ON d.adrelid = a.attrelid AND d.adnum = a.attnum
    WHERE c.relkind IN ('r', 'p', 'v', 'm', 'f', 'c') AND a.attnum > 0 AND NOT a.attisdropped
    UNION ALL
    SELECT jsonb_build_array('rang_buoc', n.nspname, c.relname, k.conname, k.convalidated,
                             pg_get_constraintdef(k.oid))::text
    FROM pg_constraint k
    JOIN pg_class c ON c.oid = k.conrelid
    JOIN schema_ung_dung n ON n.oid = c.relnamespace
    WHERE k.contype <> 'n' -- NOT NULL đã được so sánh qua attnotnull.
    UNION ALL
    SELECT jsonb_build_array('chi_muc', i.schemaname, i.indexname, i.indexdef)::text
    FROM pg_indexes i JOIN schema_ung_dung n ON n.nspname = i.schemaname
    UNION ALL
    SELECT jsonb_build_array('sequence', s.schemaname, s.sequencename, s.data_type,
                             s.start_value, s.min_value, s.max_value, s.increment_by, s.cycle, s.cache_size)::text
    FROM pg_sequences s JOIN schema_ung_dung n ON n.nspname = s.schemaname
    UNION ALL
    SELECT jsonb_build_array('ham', n.nspname, p.proname,
                             replace(pg_get_functiondef(p.oid), E'\r\n', E'\n'))::text
    FROM pg_proc p JOIN schema_ung_dung n ON n.oid = p.pronamespace
    WHERE p.prokind IN ('f', 'p')
    UNION ALL
    SELECT jsonb_build_array('trigger', n.nspname, c.relname, t.tgname, t.tgenabled,
                             pg_get_triggerdef(t.oid))::text
    FROM pg_trigger t
    JOIN pg_class c ON c.oid = t.tgrelid
    JOIN schema_ung_dung n ON n.oid = c.relnamespace
    WHERE NOT t.tgisinternal
    UNION ALL
    SELECT jsonb_build_array('policy', p.schemaname, p.tablename, p.policyname,
                             p.permissive, p.cmd, p.roles, p.qual, p.with_check)::text
    FROM pg_policies p JOIN schema_ung_dung n ON n.nspname = p.schemaname
)
SELECT (SELECT count(*) FROM schema_ung_dung), md5(string_agg(noi_dung, E'\n' ORDER BY noi_dung COLLATE "C"))
FROM dinh_nghia;
