using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace QuanLyMuonTra.IntegrationTests.Contracts;

internal sealed class TruongLuocDo(string ten)
{
    public string Ten { get; } = ten;

    public string? Kieu { get; set; }

    public string? DinhDang { get; set; }

    public bool ChoPhepNull { get; set; }

    public string? Ref { get; set; }

    public string? KieuPhanTu { get; set; }

    public string? RefPhanTu { get; set; }

    public List<string> GiaTriEnum { get; } = [];

    public long? ToiThieu { get; set; }
}

internal sealed class SchemaLuocDo(string ten)
{
    public string Ten { get; } = ten;

    public string? Kieu { get; set; }

    public Dictionary<string, TruongLuocDo> Truong { get; } = new(StringComparer.Ordinal);

    public HashSet<string> BatBuoc { get; } = new(StringComparer.Ordinal);

    public List<string> RefThanhPhan { get; } = [];

    public List<string> OneOf { get; } = [];

    public string? TenPhanBiet { get; set; }

    public Dictionary<string, string> AnhXaPhanBiet { get; } = new(StringComparer.Ordinal);

    public List<string> GiaTriEnum { get; } = [];
}

internal sealed class PhanHoiThaoTac(int ma)
{
    public int Ma { get; } = ma;

    public string? Schema { get; set; }

    public string? PhanHoiChung { get; set; }

    public List<string> DsMaLoi { get; } = [];
}

internal sealed class LuocDoOpenApi
{
    private static readonly Lazy<LuocDoOpenApi> DaDoc = new(() => new LuocDoOpenApi(DocDong()));

    private static readonly Regex MauTenSchema = new(@"^    ([A-Za-z0-9_]+):\s*$", RegexOptions.CultureInvariant);
    private static readonly Regex MauTenThuocTinh = new(@"^([A-Za-z0-9_]+):\s*$", RegexOptions.CultureInvariant);
    private static readonly Regex MauKhoaGiaTri = new(@"^([A-Za-z$0-9_]+):\s*(.*)$", RegexOptions.CultureInvariant);
    private static readonly Regex MauAnhXa = new(@"^([^:\s]+):\s*(.+)$", RegexOptions.CultureInvariant);
    private static readonly Regex MauRef = new(@"#/components/(?:schemas|responses)/([A-Za-z0-9_]+)", RegexOptions.CultureInvariant);
    private static readonly Regex MauDuongDan = new(@"^  (/[^\s:]*):\s*$", RegexOptions.CultureInvariant);
    private static readonly Regex MauPhuongThuc = new(@"^    (get|post|put|delete|patch):\s*$", RegexOptions.CultureInvariant);
    private static readonly Regex MauKhoaCap6 = new(@"^      \S", RegexOptions.CultureInvariant);
    private static readonly Regex MauMaPhanHoi = new(@"^        '(\d{3})':\s*$", RegexOptions.CultureInvariant);
    private static readonly Regex MauMaLoi = new(@"^- `([A-Z0-9_]+)`", RegexOptions.CultureInvariant);
    private static readonly Regex MauMaLoiChung = new(@"^\s*- `([A-Z0-9_]+)`", RegexOptions.CultureInvariant);

    private readonly Dictionary<string, SchemaLuocDo> _schema;
    private readonly Dictionary<string, List<string>> _maLoiPhanHoiChung;
    private readonly Dictionary<string, Dictionary<int, PhanHoiThaoTac>> _thaoTac;

    private LuocDoOpenApi(string[] dong)
    {
        _schema = DocSchema(dong);
        _maLoiPhanHoiChung = DocPhanHoiChung(dong);
        _thaoTac = DocThaoTac(dong);
    }

    public static LuocDoOpenApi Hien => DaDoc.Value;

    public IEnumerable<string> TatCaThaoTac => _thaoTac.Keys;

    public SchemaLuocDo Schema(string ten)
    {
        return _schema.TryGetValue(ten, out var schema)
            ? schema
            : throw new KeyNotFoundException($"openapi.yaml không có schema {ten}.");
    }

    public bool CoThaoTac(string khoa) => _thaoTac.ContainsKey(khoa);

    public bool TryLayPhanHoi(string khoa, int ma, [NotNullWhen(true)] out PhanHoiThaoTac? phanHoi)
    {
        phanHoi = null;

        return _thaoTac.TryGetValue(khoa, out var cacMa) && cacMa.TryGetValue(ma, out phanHoi);
    }

    public IReadOnlyList<int> CacMaKhaiBao(string khoa)
    {
        return _thaoTac.TryGetValue(khoa, out var cacMa) ? cacMa.Keys.Order().ToList() : [];
    }

    public IReadOnlyList<string> MaLoiPhanHoiChung(string ten)
    {
        return _maLoiPhanHoiChung.TryGetValue(ten, out var ds) ? ds : [];
    }

    public SchemaLuocDo Phang(string ten)
    {
        var goc = Schema(ten);
        var phang = new SchemaLuocDo(ten) { Kieu = goc.Kieu, TenPhanBiet = goc.TenPhanBiet };
        phang.OneOf.AddRange(goc.OneOf);
        phang.GiaTriEnum.AddRange(goc.GiaTriEnum);
        foreach (var (khoa, giaTri) in goc.AnhXaPhanBiet)
        {
            phang.AnhXaPhanBiet[khoa] = giaTri;
        }

        HopNhat(phang, goc, new HashSet<string>(StringComparer.Ordinal));

        return phang;
    }

    public List<string> KiemTraJson(string tenSchema, JsonElement json)
    {
        var loi = new List<string>();
        KiemTraTheoRef(tenSchema, json, "$", loi);

        return loi;
    }

    private static string[] DocDong()
    {
        return File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "openapi.yaml"));
    }

    private static int Thut(string dong) => dong.Length - dong.TrimStart(' ').Length;

    private static string? TenTuRef(string giaTri)
    {
        var khop = MauRef.Match(giaTri);

        return khop.Success ? khop.Groups[1].Value : null;
    }

    private static string BoNgoac(string giaTri)
    {
        var v = giaTri.Trim();
        if (v.Length >= 2 && (v[0] == '\'' || v[0] == '"') && v[^1] == v[0])
        {
            return v[1..^1];
        }

        return v;
    }

    private static Dictionary<string, SchemaLuocDo> DocSchema(string[] dong)
    {
        var iComponents = Array.IndexOf(dong, "components:");
        var iSchemas = iComponents < 0 ? -1 : Array.IndexOf(dong, "  schemas:", iComponents);
        if (iSchemas < 0)
        {
            throw new InvalidOperationException("openapi.yaml không có mục components/schemas.");
        }

        var cacKhoi = new List<(string Ten, List<string> Dong)>();
        List<string>? khoiHienTai = null;
        for (var k = iSchemas + 1; k < dong.Length; k++)
        {
            var d = dong[k];
            if (string.IsNullOrWhiteSpace(d))
            {
                continue;
            }

            if (Thut(d) <= 2)
            {
                break;
            }

            var khop = MauTenSchema.Match(d);
            if (khop.Success)
            {
                khoiHienTai = [];
                cacKhoi.Add((khop.Groups[1].Value, khoiHienTai));
                continue;
            }

            khoiHienTai?.Add(d);
        }

        var ketQua = new Dictionary<string, SchemaLuocDo>(StringComparer.Ordinal);
        foreach (var (ten, cacDong) in cacKhoi)
        {
            ketQua[ten] = PhanTichSchema(ten, cacDong);
        }

        return ketQua;
    }

    private static SchemaLuocDo PhanTichSchema(string ten, List<string> cacDong)
    {
        var schema = new SchemaLuocDo(ten);
        var trongThuocTinh = false;
        var thutThuocTinh = 0;
        TruongLuocDo? truongHienTai = null;
        var dangEnum = false;
        var dangItems = false;
        string? cheDoDanhSach = null;
        var thutDanhSach = 0;
        var trongAnhXa = false;

        foreach (var d in cacDong)
        {
            if (string.IsNullOrWhiteSpace(d))
            {
                continue;
            }

            var thut = Thut(d);
            var t = d.Trim();

            if (trongThuocTinh)
            {
                if (thut == thutThuocTinh)
                {
                    var khopTen = MauTenThuocTinh.Match(t);
                    if (khopTen.Success)
                    {
                        truongHienTai = new TruongLuocDo(khopTen.Groups[1].Value);
                        schema.Truong[truongHienTai.Ten] = truongHienTai;
                        dangEnum = false;
                        dangItems = false;
                        continue;
                    }
                }

                if (thut > thutThuocTinh && truongHienTai is not null)
                {
                    XuLyThuocTinh(truongHienTai, t, thut, thutThuocTinh + 2, ref dangEnum, ref dangItems);
                    continue;
                }

                trongThuocTinh = false;
            }

            if (cheDoDanhSach is not null)
            {
                if (thut == thutDanhSach && t.StartsWith("- ", StringComparison.Ordinal))
                {
                    var muc = t[2..];
                    if (cheDoDanhSach == "required" && !muc.Contains(':'))
                    {
                        schema.BatBuoc.Add(muc.Trim());
                        continue;
                    }

                    if (cheDoDanhSach == "allof")
                    {
                        var tenRef = TenTuRef(muc);
                        if (muc.StartsWith("$ref:", StringComparison.Ordinal) && tenRef is not null)
                        {
                            schema.RefThanhPhan.Add(tenRef);
                        }

                        continue;
                    }

                    if (cheDoDanhSach == "oneof")
                    {
                        var tenRef = TenTuRef(muc);
                        if (muc.StartsWith("$ref:", StringComparison.Ordinal) && tenRef is not null)
                        {
                            schema.OneOf.Add(tenRef);
                        }

                        continue;
                    }

                    if (cheDoDanhSach == "enum")
                    {
                        schema.GiaTriEnum.Add(BoNgoac(muc));
                        continue;
                    }
                }

                cheDoDanhSach = null;
            }

            if (trongAnhXa)
            {
                if (thut == 10)
                {
                    var khopAnhXa = MauAnhXa.Match(t);
                    var tenRef = khopAnhXa.Success ? TenTuRef(khopAnhXa.Groups[2].Value) : null;
                    if (tenRef is not null)
                    {
                        schema.AnhXaPhanBiet[khopAnhXa.Groups[1].Value] = tenRef;
                        continue;
                    }
                }

                trongAnhXa = false;
            }

            if ((thut == 6 || thut == 8) && t == "properties:")
            {
                trongThuocTinh = true;
                thutThuocTinh = thut + 2;
                truongHienTai = null;
                continue;
            }

            if ((thut == 6 || thut == 8) && t == "required:")
            {
                cheDoDanhSach = "required";
                thutDanhSach = thut;
                continue;
            }

            if (thut == 6 && t == "allOf:")
            {
                cheDoDanhSach = "allof";
                thutDanhSach = thut;
                continue;
            }

            if (thut == 6 && t == "oneOf:")
            {
                cheDoDanhSach = "oneof";
                thutDanhSach = thut;
                continue;
            }

            if (thut == 6 && t == "enum:")
            {
                cheDoDanhSach = "enum";
                thutDanhSach = thut;
                continue;
            }

            if (thut == 6 && t.StartsWith("type:", StringComparison.Ordinal))
            {
                schema.Kieu = t["type:".Length..].Trim();
                continue;
            }

            if (thut == 8 && t.StartsWith("propertyName:", StringComparison.Ordinal))
            {
                schema.TenPhanBiet = t["propertyName:".Length..].Trim();
                continue;
            }

            if (thut == 8 && t == "mapping:")
            {
                trongAnhXa = true;
            }
        }

        return schema;
    }

    private static void XuLyThuocTinh(
        TruongLuocDo truong,
        string t,
        int thut,
        int thutThuocTinhCon,
        ref bool dangEnum,
        ref bool dangItems)
    {
        if (thut == thutThuocTinhCon)
        {
            if (dangEnum && t.StartsWith("- ", StringComparison.Ordinal))
            {
                var giaTriEnum = BoNgoac(t[2..]);
                if (giaTriEnum != "null")
                {
                    truong.GiaTriEnum.Add(giaTriEnum);
                }

                return;
            }

            dangEnum = false;
            dangItems = false;
            var khop = MauKhoaGiaTri.Match(t);
            if (!khop.Success)
            {
                return;
            }

            var khoa = khop.Groups[1].Value;
            var giaTri = khop.Groups[2].Value.Trim();
            switch (khoa)
            {
                case "type":
                    truong.Kieu = giaTri;
                    break;
                case "format":
                    truong.DinhDang = giaTri;
                    break;
                case "nullable":
                    truong.ChoPhepNull = giaTri == "true";
                    break;
                case "$ref":
                    truong.Ref = TenTuRef(giaTri);
                    break;
                case "minimum":
                    if (long.TryParse(giaTri, NumberStyles.Integer, CultureInfo.InvariantCulture, out var toiThieu))
                    {
                        truong.ToiThieu = toiThieu;
                    }

                    break;
                case "enum":
                    dangEnum = giaTri.Length == 0;
                    break;
                case "items":
                    dangItems = giaTri.Length == 0;
                    break;
            }

            return;
        }

        if (thut == thutThuocTinhCon + 2 && dangItems)
        {
            var khopPhanTu = MauKhoaGiaTri.Match(t);
            if (!khopPhanTu.Success)
            {
                return;
            }

            var giaTriPhanTu = khopPhanTu.Groups[2].Value.Trim();
            if (khopPhanTu.Groups[1].Value == "$ref")
            {
                truong.RefPhanTu = TenTuRef(giaTriPhanTu);
            }
            else if (khopPhanTu.Groups[1].Value == "type")
            {
                truong.KieuPhanTu = giaTriPhanTu;
            }
        }
    }

    private static Dictionary<string, List<string>> DocPhanHoiChung(string[] dong)
    {
        var ketQua = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var iComponents = Array.IndexOf(dong, "components:");
        var iResponses = iComponents < 0 ? -1 : Array.IndexOf(dong, "  responses:", iComponents);
        if (iResponses < 0)
        {
            return ketQua;
        }

        List<string>? hienTai = null;
        for (var k = iResponses + 1; k < dong.Length; k++)
        {
            var d = dong[k];
            if (string.IsNullOrWhiteSpace(d))
            {
                continue;
            }

            if (Thut(d) <= 2)
            {
                break;
            }

            var khopTen = MauTenSchema.Match(d);
            if (khopTen.Success)
            {
                hienTai = [];
                ketQua[khopTen.Groups[1].Value] = hienTai;
                continue;
            }

            var khopMa = MauMaLoiChung.Match(d);
            if (khopMa.Success)
            {
                hienTai?.Add(khopMa.Groups[1].Value);
            }
        }

        return ketQua;
    }

    private static Dictionary<string, Dictionary<int, PhanHoiThaoTac>> DocThaoTac(string[] dong)
    {
        var ketQua = new Dictionary<string, Dictionary<int, PhanHoiThaoTac>>(StringComparer.Ordinal);
        var trongPaths = false;
        string? duongDan = null;
        string? khoa = null;
        var trongResponses = false;
        PhanHoiThaoTac? hienTai = null;

        foreach (var d in dong)
        {
            if (d.StartsWith("paths:", StringComparison.Ordinal))
            {
                trongPaths = true;
                continue;
            }

            if (!trongPaths)
            {
                continue;
            }

            if (d.Length > 0 && !char.IsWhiteSpace(d[0]))
            {
                break;
            }

            var khopDuongDan = MauDuongDan.Match(d);
            if (khopDuongDan.Success)
            {
                duongDan = khopDuongDan.Groups[1].Value;
                khoa = null;
                trongResponses = false;
                continue;
            }

            var khopPhuongThuc = MauPhuongThuc.Match(d);
            if (khopPhuongThuc.Success && duongDan is not null)
            {
                khoa = $"{khopPhuongThuc.Groups[1].Value.ToUpperInvariant()} {duongDan}";
                ketQua[khoa] = new Dictionary<int, PhanHoiThaoTac>();
                trongResponses = false;
                hienTai = null;
                continue;
            }

            if (khoa is null)
            {
                continue;
            }

            if (MauKhoaCap6.IsMatch(d))
            {
                trongResponses = d.Trim() == "responses:";
                hienTai = null;
                continue;
            }

            if (!trongResponses)
            {
                continue;
            }

            var khopMa = MauMaPhanHoi.Match(d);
            if (khopMa.Success)
            {
                hienTai = new PhanHoiThaoTac(int.Parse(khopMa.Groups[1].Value, CultureInfo.InvariantCulture));
                ketQua[khoa][hienTai.Ma] = hienTai;
                continue;
            }

            if (hienTai is null)
            {
                continue;
            }

            var t = d.Trim();
            var thut = Thut(d);
            if (thut == 10 && t.StartsWith("$ref:", StringComparison.Ordinal))
            {
                hienTai.PhanHoiChung = TenTuRef(t);
            }
            else if (thut > 10 && t.StartsWith("$ref:", StringComparison.Ordinal))
            {
                hienTai.Schema = TenTuRef(t);
            }
            else
            {
                var khopLoi = MauMaLoi.Match(t);
                if (khopLoi.Success)
                {
                    hienTai.DsMaLoi.Add(khopLoi.Groups[1].Value);
                }
            }
        }

        return ketQua;
    }

    private void HopNhat(SchemaLuocDo dich, SchemaLuocDo nguon, HashSet<string> daTham)
    {
        if (!daTham.Add(nguon.Ten))
        {
            return;
        }

        foreach (var (ten, truong) in nguon.Truong)
        {
            dich.Truong.TryAdd(ten, truong);
        }

        dich.BatBuoc.UnionWith(nguon.BatBuoc);
        foreach (var tenRef in nguon.RefThanhPhan)
        {
            HopNhat(dich, Schema(tenRef), daTham);
        }
    }

    private void KiemTraTheoRef(string tenSchema, JsonElement giaTri, string duongDan, List<string> loi)
    {
        var schema = Schema(tenSchema);
        if (schema.Kieu == "string")
        {
            KiemTraNguyenThuy("string", null, giaTri, duongDan, loi, schema.GiaTriEnum, null);

            return;
        }

        KiemTraDoiTuong(tenSchema, giaTri, duongDan, loi);
    }

    private void KiemTraDoiTuong(string tenSchema, JsonElement json, string duongDan, List<string> loi)
    {
        if (json.ValueKind != JsonValueKind.Object)
        {
            loi.Add($"{duongDan}: schema {tenSchema} cần object, JSON là {json.ValueKind}");

            return;
        }

        var phang = Phang(tenSchema);
        var cacTenCo = new HashSet<string>(StringComparer.Ordinal);
        foreach (var thuocTinh in json.EnumerateObject())
        {
            cacTenCo.Add(thuocTinh.Name);
            if (!phang.Truong.TryGetValue(thuocTinh.Name, out var truong))
            {
                loi.Add($"{duongDan}.{thuocTinh.Name}: có trong JSON nhưng schema {tenSchema} không khai báo");
                continue;
            }

            KiemTraGiaTri(truong, thuocTinh.Value, $"{duongDan}.{thuocTinh.Name}", loi);
        }

        foreach (var ten in phang.BatBuoc.Where(t => !cacTenCo.Contains(t)))
        {
            loi.Add($"{duongDan}.{ten}: schema {tenSchema} bắt buộc nhưng JSON không có");
        }
    }

    private void KiemTraGiaTri(TruongLuocDo truong, JsonElement giaTri, string duongDan, List<string> loi)
    {
        if (giaTri.ValueKind == JsonValueKind.Null)
        {
            if (!truong.ChoPhepNull)
            {
                loi.Add($"{duongDan}: JSON là null nhưng schema không khai báo nullable");
            }

            return;
        }

        if (truong.Ref is not null)
        {
            KiemTraTheoRef(truong.Ref, giaTri, duongDan, loi);

            return;
        }

        if (truong.Kieu == "array")
        {
            if (giaTri.ValueKind != JsonValueKind.Array)
            {
                loi.Add($"{duongDan}: schema cần array, JSON là {giaTri.ValueKind}");

                return;
            }

            var chiSo = 0;
            foreach (var phanTu in giaTri.EnumerateArray())
            {
                var duongDanPhanTu = $"{duongDan}[{chiSo}]";
                chiSo++;
                if (phanTu.ValueKind == JsonValueKind.Null)
                {
                    loi.Add($"{duongDanPhanTu}: phần tử null");
                }
                else if (truong.RefPhanTu is not null)
                {
                    KiemTraTheoRef(truong.RefPhanTu, phanTu, duongDanPhanTu, loi);
                }
                else
                {
                    KiemTraNguyenThuy(truong.KieuPhanTu, null, phanTu, duongDanPhanTu, loi, null, null);
                }
            }

            return;
        }

        KiemTraNguyenThuy(truong.Kieu, truong.DinhDang, giaTri, duongDan, loi, truong.GiaTriEnum, truong.ToiThieu);
    }

    private static void KiemTraNguyenThuy(
        string? kieu,
        string? dinhDang,
        JsonElement giaTri,
        string duongDan,
        List<string> loi,
        IReadOnlyList<string>? giaTriEnum,
        long? toiThieu)
    {
        switch (kieu)
        {
            case "string":
                if (giaTri.ValueKind != JsonValueKind.String)
                {
                    loi.Add($"{duongDan}: schema cần string, JSON là {giaTri.ValueKind}");

                    return;
                }

                var chuoi = giaTri.GetString()!;
                if (dinhDang == "uuid" && !Guid.TryParse(chuoi, out _))
                {
                    loi.Add($"{duongDan}: không phải uuid ({chuoi})");
                }
                else if (dinhDang == "date-time")
                {
                    if (!DateTimeOffset.TryParse(chuoi, CultureInfo.InvariantCulture, DateTimeStyles.None, out var thoiDiem))
                    {
                        loi.Add($"{duongDan}: không phải date-time ({chuoi})");
                    }
                    else if (thoiDiem.Offset != TimeSpan.Zero)
                    {
                        loi.Add($"{duongDan}: date-time không ở UTC ({chuoi})");
                    }
                }
                else if (dinhDang == "uri" && !Uri.TryCreate(chuoi, UriKind.Absolute, out _))
                {
                    loi.Add($"{duongDan}: không phải uri tuyệt đối ({chuoi})");
                }

                if (giaTriEnum is { Count: > 0 } && !giaTriEnum.Contains(chuoi))
                {
                    loi.Add($"{duongDan}: giá trị {chuoi} ngoài enum [{string.Join(", ", giaTriEnum)}]");
                }

                return;
            case "integer":
                if (giaTri.ValueKind != JsonValueKind.Number || !giaTri.TryGetInt64(out var so))
                {
                    loi.Add($"{duongDan}: schema cần integer, JSON là {giaTri.ValueKind} {giaTri}");
                }
                else if (toiThieu is { } nho && so < nho)
                {
                    loi.Add($"{duongDan}: {so} nhỏ hơn minimum {nho}");
                }

                return;
            case "boolean":
                if (giaTri.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                {
                    loi.Add($"{duongDan}: schema cần boolean, JSON là {giaTri.ValueKind}");
                }

                return;
            case "object":
                if (giaTri.ValueKind != JsonValueKind.Object)
                {
                    loi.Add($"{duongDan}: schema cần object, JSON là {giaTri.ValueKind}");
                }

                return;
            default:
                return;
        }
    }
}
