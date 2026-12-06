using System.Data;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using QuanLyMuonTra.Modules.BaoCao.Application;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

internal static class OracleSqlBaoCao
{
    public static readonly IReadOnlyDictionary<string, int> SoCot = new Dictionary<string, int>
    {
        [LoaiBaoCao.TinhTrangKho] = 10,
        [LoaiBaoCao.QuaHan] = 10,
        [LoaiBaoCao.HuHongMat] = 12,
        [LoaiBaoCao.TanSuatMuon] = 4,
        [LoaiBaoCao.ViPhamSinhVien] = 8,
        [LoaiBaoCao.BaoTriThanhLy] = 11
    };

    private const string TaoHamThoiDiem = """
        CREATE OR REPLACE FUNCTION pg_temp.d21_ts(ts timestamptz) RETURNS text
        LANGUAGE sql IMMUTABLE STRICT AS $$
            SELECT to_char(ts AT TIME ZONE 'UTC', 'YYYY-MM-DD"T"HH24:MI:SS')
                   || CASE WHEN (extract(microseconds FROM ts AT TIME ZONE 'UTC')::bigint % 1000000) <> 0
                           THEN '.' || rtrim(to_char(ts AT TIME ZONE 'UTC', 'US'), '0')
                           ELSE '' END
                   || 'Z'
        $$;
        """;

    private const string KhoangTu = "COALESCE(NULLIF(@tu, '')::date, '-infinity'::date)";

    private const string KhoangDen = "COALESCE(NULLIF(@den, '')::date, 'infinity'::date)";

    private const string SqlKho = """
        SELECT l.ma_loai::text, l.ten_loai, p.ma_phong::text, p.ten_phong,
               (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong AND x.tinh_trang = 'SAN_SANG')::text,
               (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong AND x.tinh_trang = 'DANG_DUOC_MUON')::text,
               (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong AND x.tinh_trang = 'DANG_BAO_TRI_SUA_CHUA')::text,
               (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong AND x.tinh_trang = 'DA_THANH_LY')::text,
               (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong AND x.tinh_trang = 'DA_BAO_MAT')::text,
               (SELECT count(*) FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong)::text
        FROM danh_muc.loai_thiet_bi l
        CROSS JOIN danh_muc.phong_thiet_bi p
        WHERE EXISTS (SELECT 1 FROM danh_muc.thiet_bi x WHERE x.ma_loai = l.ma_loai AND x.ma_phong = p.ma_phong)
        ORDER BY l.ten_loai, p.ten_phong, l.ma_loai, p.ma_phong
        """;

    private static readonly string SqlQuaHan = $"""
        SELECT p.ma_phieu, p.ma_sv, s.ho_ten, COALESCE(s.lop, ''),
               pg_temp.d21_ts(p.ngay_gio_muon), pg_temp.d21_ts(p.ngay_gio_hen_tra),
               (CASE WHEN @tao::timestamptz <= p.ngay_gio_hen_tra + (SELECT an_han_phut FROM quy_dinh.tham_so_he_thong WHERE id = 1) * interval '1 minute'
                     THEN 0
                     ELSE GREATEST(1, (@tao::timestamptz AT TIME ZONE 'Asia/Ho_Chi_Minh')::date - (p.ngay_gio_hen_tra AT TIME ZONE 'Asia/Ho_Chi_Minh')::date)
                END)::text,
               c.ma_thiet_bi, t.ten_thiet_bi,
               (SELECT ph.ten_phong FROM danh_muc.phong_thiet_bi ph WHERE ph.ma_phong = t.ma_phong)
        FROM muon_tra.phieu_muon p
        JOIN sinh_vien.sinh_vien s ON s.ma_sv = p.ma_sv
        JOIN muon_tra.chi_tiet_phieu_muon c ON c.ma_phieu = p.ma_phieu
        JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = c.ma_thiet_bi
        WHERE p.trang_thai = 'QUA_HAN'
          AND c.ket_qua_kiem_tra IS NULL
          AND (p.ngay_gio_hen_tra AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {KhoangTu} AND {KhoangDen}
        ORDER BY p.ngay_gio_hen_tra, p.ma_phieu, c.ma_thiet_bi
        """;

    private static readonly string SqlHuHongMat = $"""
        SELECT c.ma_thiet_bi, t.ten_thiet_bi,
               (SELECT l.ten_loai FROM danh_muc.loai_thiet_bi l WHERE l.ma_loai = t.ma_loai),
               (SELECT ph.ten_phong FROM danh_muc.phong_thiet_bi ph WHERE ph.ma_phong = t.ma_phong),
               c.ket_qua_kiem_tra, COALESCE(c.tinh_trang_khi_tra, ''), p.ma_phieu, p.ma_sv, s.ho_ten,
               pg_temp.d21_ts(p.ngay_gio_muon), COALESCE(pg_temp.d21_ts(c.ngay_gio_tra_thuc_te), ''),
               COALESCE((SELECT min(b.ma_bien_ban)
                         FROM vi_pham.chi_tiet_bien_ban b
                         WHERE b.ma_phieu_muon = c.ma_phieu
                           AND b.ma_thiet_bi = c.ma_thiet_bi
                           AND NOT b.bien_ban_da_huy
                           AND b.loai_vi_pham = (CASE WHEN c.ket_qua_kiem_tra = 'MAT' THEN 'MAT' ELSE 'HU_HONG' END)), '')
        FROM muon_tra.chi_tiet_phieu_muon c
        JOIN muon_tra.phieu_muon p ON p.ma_phieu = c.ma_phieu
        JOIN sinh_vien.sinh_vien s ON s.ma_sv = p.ma_sv
        JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = c.ma_thiet_bi
        WHERE c.ket_qua_kiem_tra IN ('HU_HONG', 'THIEU_PHU_KIEN', 'MAT')
          AND (p.ngay_gio_muon AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {KhoangTu} AND {KhoangDen}
        ORDER BY p.ngay_gio_muon, p.ma_phieu, c.ma_thiet_bi
        """;

    private static readonly string SqlTanSuatMuon = $"""
        WITH luot AS (
            SELECT t.ma_loai, c.ma_phieu
            FROM muon_tra.chi_tiet_phieu_muon c
            JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = c.ma_thiet_bi
            WHERE c.ma_phieu IN (
                SELECT p.ma_phieu FROM muon_tra.phieu_muon p
                WHERE (p.ngay_gio_muon AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {KhoangTu} AND {KhoangDen})
        )
        SELECT l.ma_loai::text, l.ten_loai,
               (SELECT count(*) FROM luot x WHERE x.ma_loai = l.ma_loai)::text,
               (SELECT count(DISTINCT x.ma_phieu) FROM luot x WHERE x.ma_loai = l.ma_loai)::text
        FROM danh_muc.loai_thiet_bi l
        WHERE EXISTS (SELECT 1 FROM luot x WHERE x.ma_loai = l.ma_loai)
        ORDER BY l.ten_loai, l.ma_loai
        """;

    private static readonly string SqlViPhamSinhVien = $"""
        SELECT s.ma_sv, s.ho_ten, COALESCE(s.lop, ''),
               (SELECT count(*) FROM vi_pham.vi_pham v WHERE v.ma_sv = s.ma_sv AND v.loai_vi_pham = 'TRA_TRE'
                   AND (v.thoi_diem_ghi_nhan AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {KhoangTu} AND {KhoangDen})::text,
               (SELECT count(*) FROM vi_pham.vi_pham v WHERE v.ma_sv = s.ma_sv AND v.loai_vi_pham = 'HU_HONG'
                   AND (v.thoi_diem_ghi_nhan AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {KhoangTu} AND {KhoangDen})::text,
               (SELECT count(*) FROM vi_pham.vi_pham v WHERE v.ma_sv = s.ma_sv AND v.loai_vi_pham = 'MAT'
                   AND (v.thoi_diem_ghi_nhan AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {KhoangTu} AND {KhoangDen})::text,
               (SELECT count(*) FROM vi_pham.vi_pham v WHERE v.ma_sv = s.ma_sv AND v.loai_vi_pham = 'KHONG_DEN_NHAN'
                   AND (v.thoi_diem_ghi_nhan AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {KhoangTu} AND {KhoangDen})::text,
               (SELECT count(*) FROM vi_pham.vi_pham v WHERE v.ma_sv = s.ma_sv
                   AND (v.thoi_diem_ghi_nhan AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {KhoangTu} AND {KhoangDen})::text
        FROM sinh_vien.sinh_vien s
        WHERE EXISTS (SELECT 1 FROM vi_pham.vi_pham v WHERE v.ma_sv = s.ma_sv
                      AND (v.thoi_diem_ghi_nhan AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {KhoangTu} AND {KhoangDen})
        ORDER BY s.ma_sv
        """;

    private static readonly string SqlBaoTri = $"""
        SELECT 'BAO_TRI', bt.ma_thiet_bi, t.ten_thiet_bi,
               (SELECT ph.ten_phong FROM danh_muc.phong_thiet_bi ph WHERE ph.ma_phong = t.ma_phong),
               bt.loai_thuc_hien, pg_temp.d21_ts(bt.ngay_lap), COALESCE(pg_temp.d21_ts(bt.ngay_hoan_thanh), ''),
               COALESCE(bt.ket_qua, ''), COALESCE(bt.noi_dung_thuc_hien, ''), '', ''
        FROM bao_tri.bao_tri_sua_chua bt
        JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = bt.ma_thiet_bi
        WHERE (bt.ngay_lap AT TIME ZONE 'Asia/Ho_Chi_Minh')::date BETWEEN {KhoangTu} AND {KhoangDen}
        ORDER BY bt.ngay_lap, bt.ma_thiet_bi, bt.ma_bao_tri
        """;

    private static readonly string SqlThanhLy = $"""
        SELECT 'THANH_LY', ct.ma_thiet_bi, t.ten_thiet_bi,
               (SELECT ph.ten_phong FROM danh_muc.phong_thiet_bi ph WHERE ph.ma_phong = t.ma_phong),
               '', '', '', '', '', qd.ma_quyet_dinh, to_char(qd.ngay_thanh_ly, 'YYYY-MM-DD')
        FROM bao_tri.chi_tiet_thanh_ly ct
        JOIN bao_tri.quyet_dinh_thanh_ly qd ON qd.ma_quyet_dinh = ct.ma_quyet_dinh
        JOIN danh_muc.thiet_bi t ON t.ma_thiet_bi = ct.ma_thiet_bi
        WHERE qd.ngay_thanh_ly BETWEEN {KhoangTu} AND {KhoangDen}
        ORDER BY qd.ngay_thanh_ly, qd.ma_quyet_dinh, ct.ma_thiet_bi
        """;

    public static async Task TaoHamAsync(DbContext db)
    {
        var ketNoi = await MoKetNoiAsync(db);
        await using var lenh = TaoLenh(db, ketNoi, TaoHamThoiDiem);
        await lenh.ExecuteNonQueryAsync();
    }

    public static async Task<List<string[]>> DocAsync(
        DbContext db,
        string loai,
        string? tuNgay,
        string? denNgay,
        DateTimeOffset taoLuc)
    {
        switch (loai)
        {
            case LoaiBaoCao.TinhTrangKho:
                return await ChayAsync(db, SqlKho, 10, tuNgay, denNgay, taoLuc);
            case LoaiBaoCao.QuaHan:
                return await ChayAsync(db, SqlQuaHan, 10, tuNgay, denNgay, taoLuc);
            case LoaiBaoCao.HuHongMat:
                return await ChayAsync(db, SqlHuHongMat, 12, tuNgay, denNgay, taoLuc);
            case LoaiBaoCao.TanSuatMuon:
                return await ChayAsync(db, SqlTanSuatMuon, 4, tuNgay, denNgay, taoLuc);
            case LoaiBaoCao.ViPhamSinhVien:
                return await ChayAsync(db, SqlViPhamSinhVien, 8, tuNgay, denNgay, taoLuc);
            case LoaiBaoCao.BaoTriThanhLy:
                var baoTri = await ChayAsync(db, SqlBaoTri, 11, tuNgay, denNgay, taoLuc);
                baoTri.AddRange(await ChayAsync(db, SqlThanhLy, 11, tuNgay, denNgay, taoLuc));
                return baoTri;
            default:
                throw new ArgumentOutOfRangeException(nameof(loai), loai, null);
        }
    }

    private static async Task<List<string[]>> ChayAsync(
        DbContext db,
        string sql,
        int soCot,
        string? tuNgay,
        string? denNgay,
        DateTimeOffset taoLuc)
    {
        var ketNoi = await MoKetNoiAsync(db);
        await using var lenh = TaoLenh(db, ketNoi, sql);
        if (sql.Contains("@tu", StringComparison.Ordinal))
        {
            lenh.Parameters.AddWithValue("tu", tuNgay ?? string.Empty);
        }

        if (sql.Contains("@den", StringComparison.Ordinal))
        {
            lenh.Parameters.AddWithValue("den", denNgay ?? string.Empty);
        }

        if (sql.Contains("@tao", StringComparison.Ordinal))
        {
            lenh.Parameters.AddWithValue(
                "tao",
                taoLuc.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'", CultureInfo.InvariantCulture));
        }

        await using var doc = await lenh.ExecuteReaderAsync();
        var cacDong = new List<string[]>();
        while (await doc.ReadAsync())
        {
            var dong = new string[soCot];
            for (var i = 0; i < soCot; i++)
            {
                dong[i] = doc.GetString(i);
            }

            cacDong.Add(dong);
        }

        return cacDong;
    }

    private static async Task<NpgsqlConnection> MoKetNoiAsync(DbContext db)
    {
        var ketNoi = (NpgsqlConnection)db.Database.GetDbConnection();
        if (ketNoi.State != ConnectionState.Open)
        {
            await ketNoi.OpenAsync();
        }

        return ketNoi;
    }

    private static NpgsqlCommand TaoLenh(DbContext db, NpgsqlConnection ketNoi, string sql)
    {
        var lenh = new NpgsqlCommand(sql, ketNoi);
        if (db.Database.CurrentTransaction is { } giaoDich)
        {
            lenh.Transaction = (NpgsqlTransaction)giaoDich.GetDbTransaction();
        }

        return lenh;
    }
}
