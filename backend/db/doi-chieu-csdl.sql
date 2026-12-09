WITH app AS (
    SELECT ARRAY['tai_khoan', 'sinh_vien', 'danh_muc', 'quy_dinh', 'muon_tra', 'vi_pham',
                 'bao_tri', 'thong_bao', 'nhat_ky', 'luu_tru', 'truong_gia_lap']::text[] AS cs
)
SELECT 'bang|' || n.nspname || '.' || c.relname || '|loai=' || c.relkind::text || '|rls=' || c.relrowsecurity
       || '|acl=' || coalesce(c.relacl::text, '')
FROM app, pg_class c
JOIN pg_namespace n ON n.oid = c.relnamespace
WHERE n.nspname::text = ANY (app.cs) AND c.relkind IN ('r', 'S')
UNION ALL
SELECT 'trigger|' || n.nspname || '.' || c.relname || '.' || t.tgname || '|' || pg_get_triggerdef(t.oid)
FROM app, pg_trigger t
JOIN pg_class c ON c.oid = t.tgrelid
JOIN pg_namespace n ON n.oid = c.relnamespace
WHERE NOT t.tgisinternal AND n.nspname::text = ANY (app.cs)
UNION ALL
SELECT 'policy|' || p.schemaname || '.' || p.tablename || '.' || p.policyname || '|' || p.permissive || '|' || p.cmd
       || '|' || p.roles::text || '|' || coalesce(p.qual, '') || '|' || coalesce(p.with_check, '')
FROM app, pg_policies p
WHERE p.schemaname::text = ANY (app.cs)
UNION ALL
SELECT 'ham|' || n.nspname || '.' || pr.proname || '|'
       || md5(replace(pg_get_functiondef(pr.oid), E'\r\n', E'\n'))
FROM app, pg_proc pr
JOIN pg_namespace n ON n.oid = pr.pronamespace
WHERE n.nspname::text = ANY (app.cs)
UNION ALL
SELECT 'seq|' || s.schemaname || '.' || s.sequencename || '|' || coalesce(s.last_value::text, 'null')
FROM app, pg_sequences s
WHERE s.schemaname::text = ANY (app.cs)
UNION ALL
SELECT 'dem|' || t.table_schema::text || '.' || t.table_name::text || '|'
       || (xpath('/row/n/text()', query_to_xml(format('SELECT count(*) AS n FROM %I.%I', t.table_schema::text, t.table_name::text), false, true, '')))[1]::text
FROM app, information_schema.tables t
WHERE t.table_schema::text = ANY (app.cs) AND t.table_type = 'BASE TABLE'
ORDER BY 1;
