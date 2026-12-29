CREATE TABLE thong_bao.tuy_chon_ngon_ngu (
    id uuid NOT NULL,
    ma_sv text,
    ma_nguoi_dung uuid,
    ngon_ngu text NOT NULL,
    CONSTRAINT pk_tuy_chon_ngon_ngu PRIMARY KEY (id),
    CONSTRAINT fk_tcnn_ma_sv FOREIGN KEY (ma_sv) REFERENCES sinh_vien.sinh_vien(ma_sv) ON DELETE CASCADE,
    CONSTRAINT fk_tcnn_ma_nguoi_dung FOREIGN KEY (ma_nguoi_dung) REFERENCES tai_khoan.nguoi_dung_he_thong(ma_nguoi_dung) ON DELETE CASCADE,
    CONSTRAINT uq_tcnn_ma_sv UNIQUE (ma_sv),
    CONSTRAINT uq_tcnn_ma_nguoi_dung UNIQUE (ma_nguoi_dung),
    CONSTRAINT ck_tcnn_dung_mot_chu_the CHECK (num_nonnulls(ma_sv, ma_nguoi_dung) = 1),
    CONSTRAINT ck_tcnn_ngon_ngu CHECK (ngon_ngu IN ('vi', 'en'))
);

ALTER TABLE thong_bao.thong_bao
    ADD COLUMN noi_dung_en text,
    ADD COLUMN ngon_ngu_email text,
    ADD COLUMN tieu_de_email text,
    ADD CONSTRAINT ck_tb_noi_dung_en CHECK (
        noi_dung_en IS NULL OR (kenh_gui = 'UNG_DUNG' AND btrim(noi_dung_en) <> '')
    ),
    ADD CONSTRAINT ck_tb_thong_tin_email CHECK (
        (ngon_ngu_email IS NULL AND tieu_de_email IS NULL)
        OR (
            ngon_ngu_email IS NOT NULL
            AND tieu_de_email IS NOT NULL
            AND kenh_gui = 'EMAIL'
            AND ngon_ngu_email IN ('vi', 'en')
            AND btrim(tieu_de_email) <> ''
            AND position(chr(13) in tieu_de_email) = 0
            AND position(chr(10) in tieu_de_email) = 0
        )
    );

REVOKE ALL ON TABLE thong_bao.tuy_chon_ngon_ngu FROM PUBLIC;

DO $$
DECLARE
    v_role text;
BEGIN
    FOREACH v_role IN ARRAY ARRAY['anon', 'authenticated'] LOOP
        IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = v_role) THEN
            EXECUTE format('REVOKE ALL ON TABLE thong_bao.tuy_chon_ngon_ngu FROM %I', v_role);
        END IF;
    END LOOP;
END
$$;

GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE thong_bao.tuy_chon_ngon_ngu TO app_backend;

ALTER TABLE thong_bao.tuy_chon_ngon_ngu ENABLE ROW LEVEL SECURITY;

CREATE POLICY app_backend_toan_quyen ON thong_bao.tuy_chon_ngon_ngu
    AS PERMISSIVE FOR ALL TO app_backend
    USING (true) WITH CHECK (true);
