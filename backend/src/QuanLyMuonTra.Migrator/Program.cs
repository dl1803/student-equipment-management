using System.Reflection;
using System.Text.RegularExpressions;
using Npgsql;
using NpgsqlTypes;

namespace QuanLyMuonTra.Migrator;

public static class Program
{
    private const string PhienBanNen = "0001_nen";
    // Tạo từ schema.sql trên CSDL sạch bằng dau-van-tay-nen.sql với search_path = pg_catalog.
    private const string DauVanTayNen = "4bcff97246183bf402c46f6437fcb79f";

    private const string SqlTaoBangLichSu = """
        CREATE TABLE IF NOT EXISTS public.lich_su_migration (
            phien_ban text NOT NULL,
            ap_dung_luc timestamptz NOT NULL DEFAULT now(),
            CONSTRAINT pk_lich_su_migration PRIMARY KEY (phien_ban)
        );
        ALTER TABLE public.lich_su_migration ENABLE ROW LEVEL SECURITY;
        """;

    private const string SqlKhoaBundle = "SELECT pg_catalog.pg_advisory_xact_lock(125, 127)";

    public static async Task<int> Main(string[] args)
    {
        if (!DocThamSo(args, out var chuoiKetNoi, out var phienBanDich))
        {
            Console.Error.WriteLine("Cach dung: QuanLyMuonTra.Migrator [<phien_ban>] --connection <chuoi_ket_noi_npgsql>");
            return 2;
        }

        try
        {
            return await ChayAsync(chuoiKetNoi, phienBanDich);
        }
        catch (Exception loi)
        {
            Console.Error.WriteLine("Loi migration: " + loi.Message);
            return 1;
        }
    }

    private static bool DocThamSo(string[] args, out string chuoiKetNoi, out string? phienBanDich)
    {
        chuoiKetNoi = string.Empty;
        phienBanDich = null;
        for (var i = 0; i < args.Length; i++)
        {
            if (args[i] == "--connection" && i + 1 < args.Length)
            {
                chuoiKetNoi = args[++i];
            }
            else if (!args[i].StartsWith("--", StringComparison.Ordinal) && phienBanDich is null)
            {
                phienBanDich = args[i];
            }
            else
            {
                return false;
            }
        }

        return chuoiKetNoi.Length > 0;
    }

    private static async Task<int> ChayAsync(string chuoiKetNoi, string? phienBanDich)
    {
        var cacMigration = DocCacMigration();
        if (phienBanDich is not null && cacMigration.All(m => m.PhienBan != phienBanDich))
        {
            Console.Error.WriteLine($"Khong co phien ban {phienBanDich}.");
            return 2;
        }

        await using var ketNoi = new NpgsqlConnection(chuoiKetNoi);
        await ketNoi.OpenAsync();

        await using (var giaoDich = await ketNoi.BeginTransactionAsync())
        {
            await ThucThiAsync(giaoDich, SqlKhoaBundle);
            await ThucThiAsync(giaoDich, SqlTaoBangLichSu);
            var (nenHopLe, daNhanNen) = await CoLichSuAsync(giaoDich)
                ? (true, false)
                : await NhanNenNeuDaCoAsync(giaoDich);
            await giaoDich.CommitAsync();
            if (!nenHopLe)
            {
                return 2;
            }

            if (daNhanNen)
            {
                Console.WriteLine($"Da nhan nen hien co la {PhienBanNen}.");
            }
        }

        foreach (var (phienBan, sql) in cacMigration)
        {
            if (phienBanDich is not null && string.CompareOrdinal(phienBan, phienBanDich) > 0)
            {
                break;
            }

            await using var giaoDich = await ketNoi.BeginTransactionAsync();
            await ThucThiAsync(giaoDich, SqlKhoaBundle);
            if (await CoLichSuAsync(giaoDich, phienBan))
            {
                continue;
            }

            var noiDung = phienBan == PhienBanNen ? BoGiaoDichCuaSchemaSql(sql) : sql;
            await ApDungSqlAsync(giaoDich, noiDung);
            await GhiLichSuAsync(giaoDich, phienBan);
            await giaoDich.CommitAsync();

            Console.WriteLine($"Da ap dung {phienBan}.");
        }

        Console.WriteLine("Hoan tat.");
        return 0;
    }

    private static List<(string PhienBan, string Sql)> DocCacMigration()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var ketQua = new List<(string PhienBan, string Sql)>();
        var cacTen = assembly.GetManifestResourceNames()
            .Where(ten => ten.EndsWith(".sql", StringComparison.Ordinal))
            .OrderBy(ten => ten, StringComparer.Ordinal);

        foreach (var ten in cacTen)
        {
            ketQua.Add((Path.GetFileNameWithoutExtension(ten), DocTaiNguyen(ten)));
        }

        return ketQua;
    }

    private static string DocTaiNguyen(string ten)
    {
        using var luong = Assembly.GetExecutingAssembly().GetManifestResourceStream(ten)!;
        using var doc = new StreamReader(luong);
        return doc.ReadToEnd();
    }

    private static string BoGiaoDichCuaSchemaSql(string sql)
    {
        // schema.sql vẫn chạy độc lập qua psql. Chỉ bỏ lớp BEGIN/COMMIT ngoài cùng của tệp nền.
        var dau = Regex.Match(sql, @"\A(?:[ \t]*(?:--[^\r\n]*)?\r?\n)*[ \t]*BEGIN;[ \t]*\r?\n");
        var cuoi = Regex.Match(sql, @"\n[ \t]*COMMIT;\s*\z");
        if (!dau.Success || !cuoi.Success)
        {
            throw new InvalidOperationException("schema.sql phai co BEGIN va COMMIT bao quanh noi dung.");
        }

        return sql[dau.Length..cuoi.Index];
    }

    private static async Task<(bool HopLe, bool DaNhan)> NhanNenNeuDaCoAsync(NpgsqlTransaction giaoDich)
    {
        await using var lenh = new NpgsqlCommand("SET LOCAL search_path = pg_catalog", giaoDich.Connection, giaoDich);
        await lenh.ExecuteNonQueryAsync();
        lenh.CommandText = DocTaiNguyen("dau-van-tay-nen");

        long soSchema;
        string? dauVanTay;
        await using (var doc = await lenh.ExecuteReaderAsync())
        {
            await doc.ReadAsync();
            soSchema = doc.GetInt64(0);
            dauVanTay = doc.IsDBNull(1) ? null : doc.GetString(1);
        }

        if (soSchema == 0)
        {
            return (true, false);
        }

        if (dauVanTay != DauVanTayNen)
        {
            Console.Error.WriteLine($"Khong nhan nen: luoc do ung dung khong khop {PhienBanNen}.");
            return (false, false);
        }

        if (!await KiemTraQuyenAppBackendAsync(giaoDich))
        {
            return (false, false);
        }

        await GhiLichSuAsync(giaoDich, PhienBanNen);
        return (true, true);
    }

    private static async Task<bool> KiemTraQuyenAppBackendAsync(NpgsqlTransaction giaoDich)
    {
        await using var lenhRole = new NpgsqlCommand(
            "SELECT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname = 'app_backend')",
            giaoDich.Connection,
            giaoDich);
        if ((bool)(await lenhRole.ExecuteScalarAsync())! is false)
        {
            Console.Error.WriteLine("Khong nhan nen: thieu role app_backend.");
            return false;
        }

        await using var lenhQuyen = new NpgsqlCommand("""
            WITH schema_ung_dung AS (
                SELECT oid, nspname
                FROM pg_catalog.pg_namespace
                WHERE nspname IN ('tai_khoan', 'sinh_vien', 'danh_muc', 'quy_dinh', 'muon_tra', 'vi_pham',
                                  'bao_tri', 'thong_bao', 'nhat_ky', 'luu_tru', 'truong_gia_lap')
            ), thieu_quyen (mo_ta) AS (
                SELECT 'schema ' || n.nspname || ' (USAGE)'
                FROM schema_ung_dung n
                WHERE NOT pg_catalog.has_schema_privilege('app_backend', n.oid, 'USAGE')
                UNION ALL
                SELECT 'bang ' || n.nspname || '.' || c.relname ||
                       CASE n.nspname
                           WHEN 'nhat_ky' THEN ' (SELECT, INSERT)'
                           WHEN 'truong_gia_lap' THEN ' (SELECT)'
                           ELSE ' (SELECT, INSERT, UPDATE, DELETE)'
                       END
                FROM pg_catalog.pg_class c
                JOIN schema_ung_dung n ON n.oid = c.relnamespace
                WHERE c.relkind IN ('r', 'p')
                  AND NOT pg_catalog.has_table_privilege(
                      'app_backend',
                      c.oid,
                      CASE n.nspname
                          WHEN 'nhat_ky' THEN 'SELECT, INSERT'
                          WHEN 'truong_gia_lap' THEN 'SELECT'
                          ELSE 'SELECT, INSERT, UPDATE, DELETE'
                      END)
                UNION ALL
                SELECT 'sequence ' || n.nspname || '.' || c.relname || ' (USAGE, SELECT)'
                FROM pg_catalog.pg_class c
                JOIN schema_ung_dung n ON n.oid = c.relnamespace
                WHERE c.relkind = 'S'
                  AND n.nspname IN ('muon_tra', 'vi_pham', 'bao_tri')
                  AND NOT (
                      pg_catalog.has_sequence_privilege('app_backend', c.oid, 'USAGE')
                      AND pg_catalog.has_sequence_privilege('app_backend', c.oid, 'SELECT'))
            )
            SELECT mo_ta FROM thieu_quyen ORDER BY mo_ta LIMIT 10;
            """, giaoDich.Connection, giaoDich);

        var thieu = new List<string>();
        await using (var doc = await lenhQuyen.ExecuteReaderAsync())
        {
            while (await doc.ReadAsync())
            {
                thieu.Add(doc.GetString(0));
            }
        }

        if (thieu.Count > 0)
        {
            Console.Error.WriteLine($"Khong nhan nen: role app_backend thieu quyen toi thieu ({string.Join(", ", thieu)}).");
            return false;
        }

        return true;
    }

    private static async Task<bool> CoLichSuAsync(NpgsqlTransaction giaoDich, string? phienBan = null)
    {
        await using var lenh = new NpgsqlCommand("""
            SELECT EXISTS (
                SELECT FROM public.lich_su_migration
                WHERE @phienBan IS NULL OR phien_ban = @phienBan
            )
            """, giaoDich.Connection, giaoDich);
        lenh.Parameters.AddWithValue("phienBan", NpgsqlDbType.Text, (object?)phienBan ?? DBNull.Value);
        return (bool)(await lenh.ExecuteScalarAsync())!;
    }

    private static async Task GhiLichSuAsync(NpgsqlTransaction giaoDich, string phienBan)
    {
        await using var lenh = new NpgsqlCommand(
            "INSERT INTO public.lich_su_migration (phien_ban) VALUES (@phienBan)", giaoDich.Connection, giaoDich);
        lenh.Parameters.AddWithValue("phienBan", phienBan);
        await lenh.ExecuteNonQueryAsync();
    }

    private static async Task ApDungSqlAsync(NpgsqlTransaction giaoDich, string sql)
    {
        // EXECUTE trong khối DO đang chạy trong giao dịch sẽ từ chối lệnh COMMIT/ROLLBACK.
        string ma;
        do
        {
            ma = Guid.NewGuid().ToString("N");
        }
        while (sql.Contains(ma, StringComparison.Ordinal));

        await ThucThiAsync(giaoDich, $"DO $do_{ma}$ BEGIN EXECUTE $sql_{ma}$\n{sql}\n$sql_{ma}$; END; $do_{ma}$;");
    }

    private static async Task ThucThiAsync(NpgsqlTransaction giaoDich, string sql)
    {
        await using var lenh = new NpgsqlCommand(sql, giaoDich.Connection, giaoDich) { CommandTimeout = 300 };
        await lenh.ExecuteNonQueryAsync();
    }
}
