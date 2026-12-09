using System.Reflection;
using Npgsql;

namespace QuanLyMuonTra.Migrator;

public static class Program
{
    private const string PhienBanNen = "0001_nen";
    private const int SoSchemaNen = 11;
    private const int SoBangNen = 35;

    private const string SqlTaoBangLichSu = """
        CREATE TABLE IF NOT EXISTS public.lich_su_migration (
            phien_ban text NOT NULL,
            ap_dung_luc timestamptz NOT NULL DEFAULT now(),
            CONSTRAINT pk_lich_su_migration PRIMARY KEY (phien_ban)
        );
        ALTER TABLE public.lich_su_migration ENABLE ROW LEVEL SECURITY;
        """;

    private const string SqlDemSchema = "SELECT count(*) FROM pg_namespace WHERE nspname::text = ANY(@cacSchema)";

    private const string SqlDemBang = "SELECT count(*) FROM pg_tables WHERE schemaname::text = ANY(@cacSchema)";

    private static readonly string[] CacSchema =
    [
        "tai_khoan", "sinh_vien", "danh_muc", "quy_dinh", "muon_tra", "vi_pham",
        "bao_tri", "thong_bao", "nhat_ky", "luu_tru", "truong_gia_lap"
    ];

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
        await ThucThiAsync(ketNoi, SqlTaoBangLichSu);

        var daApDung = await DocDaApDungAsync(ketNoi);
        if (daApDung.Count == 0 && !await NhanNenNeuDaCoAsync(ketNoi, daApDung))
        {
            return 2;
        }

        foreach (var (phienBan, sql) in cacMigration)
        {
            if (daApDung.Contains(phienBan))
            {
                continue;
            }

            if (phienBanDich is not null && string.CompareOrdinal(phienBan, phienBanDich) > 0)
            {
                break;
            }

            await ThucThiAsync(ketNoi, sql);
            await GhiLichSuAsync(ketNoi, phienBan);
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
            using var luong = assembly.GetManifestResourceStream(ten)!;
            using var doc = new StreamReader(luong);
            ketQua.Add((Path.GetFileNameWithoutExtension(ten), doc.ReadToEnd()));
        }

        return ketQua;
    }

    private static async Task<bool> NhanNenNeuDaCoAsync(NpgsqlConnection ketNoi, HashSet<string> daApDung)
    {
        var soSchema = await DemAsync(ketNoi, SqlDemSchema);
        if (soSchema == 0)
        {
            return true;
        }

        var soBang = await DemAsync(ketNoi, SqlDemBang);
        if (soSchema != SoSchemaNen || soBang != SoBangNen)
        {
            Console.Error.WriteLine(
                $"Khong nhan nen: co {soSchema} schema va {soBang} bang ung dung, can {SoSchemaNen} schema va {SoBangNen} bang.");
            return false;
        }

        await GhiLichSuAsync(ketNoi, PhienBanNen);
        daApDung.Add(PhienBanNen);
        Console.WriteLine($"Da nhan nen hien co la {PhienBanNen}.");
        return true;
    }

    private static async Task<HashSet<string>> DocDaApDungAsync(NpgsqlConnection ketNoi)
    {
        var ketQua = new HashSet<string>(StringComparer.Ordinal);
        await using var lenh = new NpgsqlCommand("SELECT phien_ban FROM public.lich_su_migration", ketNoi);
        await using var doc = await lenh.ExecuteReaderAsync();
        while (await doc.ReadAsync())
        {
            ketQua.Add(doc.GetString(0));
        }

        return ketQua;
    }

    private static async Task GhiLichSuAsync(NpgsqlConnection ketNoi, string phienBan)
    {
        await using var lenh = new NpgsqlCommand("INSERT INTO public.lich_su_migration (phien_ban) VALUES (@phienBan)", ketNoi);
        lenh.Parameters.AddWithValue("phienBan", phienBan);
        await lenh.ExecuteNonQueryAsync();
    }

    private static async Task<int> DemAsync(NpgsqlConnection ketNoi, string sql)
    {
        await using var lenh = new NpgsqlCommand(sql, ketNoi);
        lenh.Parameters.AddWithValue("cacSchema", CacSchema);
        return Convert.ToInt32(await lenh.ExecuteScalarAsync());
    }

    private static async Task ThucThiAsync(NpgsqlConnection ketNoi, string sql)
    {
        await using var lenh = new NpgsqlCommand(sql, ketNoi) { CommandTimeout = 300 };
        await lenh.ExecuteNonQueryAsync();
    }
}
