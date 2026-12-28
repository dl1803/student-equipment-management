using Npgsql;

namespace QuanLyMuonTra.IntegrationTests.Database;

public class MigrationNhanNenTests
{
    private const string SqlDemDong = """
        SELECT table_schema::text || '.' || table_name::text || '|' ||
               (xpath('/row/n/text()', query_to_xml(format('SELECT count(*) AS n FROM %I.%I', table_schema::text, table_name::text), false, true, '')))[1]::text
        FROM information_schema.tables
        WHERE table_schema::text = ANY(@cacSchema) AND table_type = 'BASE TABLE'
        ORDER BY 1
        """;

    [CanBundleMigrationFact]
    public async Task Migration_CsdlTaoBangSchemaSql_BundleNhanNenGiuNguyenDuLieuVaGiongCsdlMoi()
    {
        var bundle = BundleMigration.BatBuocDuongDan();
        await using var csdlCu = await CsdlTamThoi.TaoAsync();
        await using var csdlMoi = await CsdlTamThoi.TaoAsync();
        await ThucThiAsync(csdlCu, await DocTepAsync("schema.sql"));
        await ThucThiAsync(csdlCu, await DocTepAsync("C3-du-lieu-thu.sql"));
        var dongTruoc = await DemDongAsync(csdlCu);

        await ChayBundleAsync(bundle, csdlCu, "0001_nen");
        await ChayBundleAsync(bundle, csdlCu, "0001_nen");
        await ChayBundleAsync(bundle, csdlMoi, "0001_nen");

        Assert.Contains("danh_muc.thiet_bi|10", dongTruoc);
        Assert.Equal(dongTruoc, await DemDongAsync(csdlCu));
        Assert.Equal(new[] { "0001_nen" }, await DocLichSuAsync(csdlCu));
        Assert.Equal(new[] { "0001_nen" }, await DocLichSuAsync(csdlMoi));

        await using var ketNoiCu = await csdlCu.MoAsync();
        await using var ketNoiMoi = await csdlMoi.MoAsync();
        var chenhLech = LuocDoCsdl.SoSanh(
            await LuocDoCsdl.LayDauVanTayAsync(ketNoiMoi),
            await LuocDoCsdl.LayDauVanTayAsync(ketNoiCu));
        Assert.Empty(chenhLech);
    }

    [CanBundleMigrationFact]
    public async Task Migration_NangCapTuNenLenBanMoi_GiuDuLieuCu_BangMoiRong_VaChayLaiAnToan()
    {
        var bundle = BundleMigration.BatBuocDuongDan();
        await using var csdlCu = await CsdlTamThoi.TaoAsync();
        await using var csdlMoi = await CsdlTamThoi.TaoAsync();
        await ThucThiAsync(csdlCu, await DocTepAsync("schema.sql"));
        await ThucThiAsync(csdlCu, await DocTepAsync("C3-du-lieu-thu.sql"));
        await ThucThiAsync(csdlCu, """
            INSERT INTO thong_bao.thong_bao
                (ma_thong_bao, loai_thong_bao, noi_dung, kenh_gui, ma_sv_nhan, trang_thai_gui)
            SELECT gen_random_uuid(), 'QUA_HAN', 'Thong bao app cu', 'UNG_DUNG', ma_sv, 'DA_GUI'
            FROM sinh_vien.sinh_vien LIMIT 1;
            INSERT INTO thong_bao.thong_bao
                (ma_thong_bao, loai_thong_bao, noi_dung, kenh_gui, ma_sv_nhan, trang_thai_gui)
            SELECT gen_random_uuid(), 'QUA_HAN', '<p>Email cu</p>', 'EMAIL', ma_sv, 'CHO_GUI'
            FROM sinh_vien.sinh_vien LIMIT 1;
            INSERT INTO thong_bao.thong_bao
                (ma_thong_bao, loai_thong_bao, noi_dung, kenh_gui, ma_sv_nhan, trang_thai_gui)
            SELECT gen_random_uuid(), 'NHAC_HAN_TRA', 'SMS lich su', 'SMS', ma_sv, 'DA_GUI'
            FROM sinh_vien.sinh_vien LIMIT 1;
            """);
        var dongTruoc = await DemDongAsync(csdlCu);

        await ChayBundleAsync(bundle, csdlCu, "0001_nen");
        await ChayBundleAsync(bundle, csdlCu, null);
        await ChayBundleAsync(bundle, csdlCu, null);
        await ChayBundleAsync(bundle, csdlMoi, null);

        var dongSau = await DemDongAsync(csdlCu);
        Assert.Contains("thong_bao.tuy_chon_ngon_ngu|0", dongSau);
        Assert.Equal(
            dongTruoc,
            dongSau.Where(d => !d.StartsWith("thong_bao.tuy_chon_ngon_ngu|", StringComparison.Ordinal)).ToList());
        Assert.Equal(new[] { "0001_nen", "0002_da-ngon-ngu" }, await DocLichSuAsync(csdlCu));
        Assert.Equal(new[] { "0001_nen", "0002_da-ngon-ngu" }, await DocLichSuAsync(csdlMoi));

        await using var ketNoiCu = await csdlCu.MoAsync();
        await using (var lenh = new NpgsqlCommand("""
            SELECT count(*)
            FROM thong_bao.thong_bao
            WHERE noi_dung_en IS NOT NULL OR ngon_ngu_email IS NOT NULL OR tieu_de_email IS NOT NULL
            """, ketNoiCu))
        {
            Assert.Equal(0L, (long)(await lenh.ExecuteScalarAsync())!);
        }

        await using var ketNoiMoi = await csdlMoi.MoAsync();
        var chenhLech = LuocDoCsdl.SoSanh(
            await LuocDoCsdl.LayDauVanTayAsync(ketNoiMoi),
            await LuocDoCsdl.LayDauVanTayAsync(ketNoiCu));
        Assert.Empty(chenhLech);
    }

    [CanBundleMigrationFact]
    public async Task Migration_CsdlThieuBang_BundleTuChoiNhanNenVaKhongGhiLichSu()
    {
        var bundle = BundleMigration.BatBuocDuongDan();
        await using var csdl = await CsdlTamThoi.TaoAsync();
        await ThucThiAsync(csdl, "CREATE SCHEMA tai_khoan; CREATE TABLE tai_khoan.mau (id integer PRIMARY KEY);");

        var ketQua = await BundleMigration.ChayAsync(bundle, csdl.ChuoiKetNoi, null);

        Assert.Equal(2, ketQua.MaThoat);
        Assert.Empty(await DocLichSuAsync(csdl));
    }

    [CanBundleMigrationFact]
    public async Task Migration_CsdlDuBangNhungDungLpad_BundleTuChoiNhanNen()
    {
        var bundle = BundleMigration.BatBuocDuongDan();
        await using var csdl = await CsdlTamThoi.TaoAsync();
        await ThucThiAsync(csdl, await DocTepAsync("schema.sql"));
        await ThucThiAsync(csdl, """
            ALTER TABLE muon_tra.phieu_yeu_cau_muon ALTER COLUMN ma_yeu_cau SET DEFAULT
                ('YC-' || to_char(now() AT TIME ZONE 'Asia/Ho_Chi_Minh', 'YYMMDD') || '-' ||
                 lpad(nextval('muon_tra.seq_ma_yeu_cau')::text, 6, '0'));
            """);

        var ketQua = await BundleMigration.ChayAsync(bundle, csdl.ChuoiKetNoi, null);

        Assert.Equal(2, ketQua.MaThoat);
        Assert.Empty(await DocLichSuAsync(csdl));
    }

    [CanBundleMigrationFact]
    public async Task Migration_CsdlDuBangNhungAppBackendThieuUsageSchemaMuonTra_BundleTuChoiNhanNen()
    {
        var bundle = BundleMigration.BatBuocDuongDan();
        await using var csdl = await CsdlTamThoi.TaoAsync();
        await ThucThiAsync(csdl, await DocTepAsync("schema.sql"));
        await ThucThiAsync(csdl, "REVOKE USAGE ON SCHEMA muon_tra FROM app_backend;");

        var ketQua = await BundleMigration.ChayAsync(bundle, csdl.ChuoiKetNoi, null);

        Assert.Equal(2, ketQua.MaThoat);
        Assert.Contains("muon_tra", ketQua.DauRa);
        Assert.Empty(await DocLichSuAsync(csdl));
    }

    [CanBundleMigrationFact]
    public async Task Migration_LoiGhiLichSu_HoanTacLuocDoVaChoPhepChayLai()
    {
        var bundle = BundleMigration.BatBuocDuongDan();
        await using var csdl = await CsdlTamThoi.TaoAsync();
        await ThucThiAsync(csdl, """
            CREATE TABLE public.lich_su_migration (
                phien_ban text PRIMARY KEY,
                ap_dung_luc timestamptz NOT NULL DEFAULT now(),
                CONSTRAINT chan_ghi_kiem_thu CHECK (phien_ban <> '0001_nen')
            );
            """);

        var ketQua = await BundleMigration.ChayAsync(bundle, csdl.ChuoiKetNoi, null);

        Assert.Equal(1, ketQua.MaThoat);
        Assert.Contains("chan_ghi_kiem_thu", ketQua.DauRa);
        Assert.Empty(await DocLichSuAsync(csdl));
        await using var ketNoi = await csdl.MoAsync();
        Assert.Equal(0, await LuocDoCsdl.DemSchemaAsync(ketNoi));

        await ThucThiAsync(csdl, "ALTER TABLE public.lich_su_migration DROP CONSTRAINT chan_ghi_kiem_thu;");
        await ChayBundleAsync(bundle, csdl, "0001_nen");
        Assert.Equal(new[] { "0001_nen" }, await DocLichSuAsync(csdl));
    }

    private static async Task ChayBundleAsync(string bundle, CsdlTamThoi csdl, string? phienBan)
    {
        var ketQua = await BundleMigration.ChayAsync(bundle, csdl.ChuoiKetNoi, phienBan);
        if (ketQua.MaThoat != 0)
        {
            Assert.Fail($"Bundle trả mã thoát {ketQua.MaThoat}:{Environment.NewLine}{ketQua.DauRa}");
        }
    }

    private static Task<string> DocTepAsync(string ten) =>
        File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, ten));

    private static async Task ThucThiAsync(CsdlTamThoi csdl, string sql)
    {
        await using var ketNoi = await csdl.MoAsync();
        await using var lenh = new NpgsqlCommand(sql, ketNoi) { CommandTimeout = 300 };
        await lenh.ExecuteNonQueryAsync();
    }

    private static async Task<List<string>> DemDongAsync(CsdlTamThoi csdl)
    {
        await using var ketNoi = await csdl.MoAsync();
        await using var lenh = new NpgsqlCommand(SqlDemDong, ketNoi);
        lenh.Parameters.AddWithValue("cacSchema", LuocDoCsdl.CacSchema);
        return await DocDanhSachAsync(lenh);
    }

    private static async Task<List<string>> DocLichSuAsync(CsdlTamThoi csdl)
    {
        await using var ketNoi = await csdl.MoAsync();
        await using var lenh = new NpgsqlCommand("SELECT phien_ban FROM public.lich_su_migration ORDER BY phien_ban", ketNoi);
        return await DocDanhSachAsync(lenh);
    }

    private static async Task<List<string>> DocDanhSachAsync(NpgsqlCommand lenh)
    {
        var ketQua = new List<string>();
        await using var doc = await lenh.ExecuteReaderAsync();
        while (await doc.ReadAsync())
        {
            ketQua.Add(doc.GetString(0));
        }

        return ketQua;
    }
}
