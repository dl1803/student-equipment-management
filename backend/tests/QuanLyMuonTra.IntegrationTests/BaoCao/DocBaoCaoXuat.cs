using System.Globalization;
using System.Text;
using System.Text.Json;
using ClosedXML.Excel;

namespace QuanLyMuonTra.IntegrationTests.BaoCao;

internal sealed record BaoCaoJsonDaDoc(
    IReadOnlyList<string> KhoaGoc,
    string Loai,
    string? TuNgay,
    string? DenNgay,
    string TaoLuc,
    IReadOnlyList<IReadOnlyList<string>> KhoaTungDong,
    IReadOnlyList<string[]> Dong);

internal static class DocBaoCaoXuat
{
    public static IReadOnlyList<string[]> DocTheoDinhDang(string dinhDang, byte[] noiDung, int soCot) =>
        dinhDang switch
        {
            "json" => Json(noiDung).Dong,
            "xlsx" => Xlsx(noiDung, soCot),
            "csv" => Csv(noiDung),
            _ => throw new InvalidOperationException($"Định dạng {dinhDang} ngoài dự kiến.")
        };

    public static IReadOnlyList<string[]> Csv(byte[] noiDung)
    {
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, noiDung[..3]);
        var van = new UTF8Encoding(false, true).GetString(noiDung, 3, noiDung.Length - 3);
        var cacDong = new List<string[]>();
        var dong = new List<string>();
        var o = new StringBuilder();
        var trongNhay = false;
        for (var i = 0; i < van.Length; i++)
        {
            var kyTu = van[i];
            if (trongNhay)
            {
                if (kyTu != '"')
                {
                    o.Append(kyTu);
                }
                else if (i + 1 < van.Length && van[i + 1] == '"')
                {
                    o.Append('"');
                    i++;
                }
                else
                {
                    trongNhay = false;
                }
            }
            else if (kyTu == '"')
            {
                trongNhay = true;
            }
            else if (kyTu == ',')
            {
                dong.Add(o.ToString());
                o.Clear();
            }
            else if (kyTu == '\n')
            {
                dong.Add(o.ToString());
                o.Clear();
                cacDong.Add(dong.ToArray());
                dong.Clear();
            }
            else if (kyTu != '\r')
            {
                o.Append(kyTu);
            }
        }

        Assert.False(trongNhay);
        Assert.Empty(dong);
        Assert.Equal(0, o.Length);

        return cacDong;
    }

    public static IReadOnlyList<string[]> Xlsx(byte[] noiDung, int soCot)
    {
        using var luong = new MemoryStream(noiDung);
        using var sach = new XLWorkbook(luong);
        var trang = Assert.Single(sach.Worksheets);
        var soDong = trang.LastRowUsed()?.RowNumber() ?? 0;
        var cacDong = new List<string[]>();
        for (var h = 1; h <= soDong; h++)
        {
            var dong = new string[soCot];
            for (var c = 1; c <= soCot; c++)
            {
                var o = trang.Cell(h, c);
                dong[c - 1] = o.DataType switch
                {
                    XLDataType.Blank => string.Empty,
                    XLDataType.Number => ((long)o.GetDouble()).ToString(CultureInfo.InvariantCulture),
                    XLDataType.Text => o.GetString(),
                    _ => throw new InvalidOperationException($"Ô ({h},{c}) có kiểu {o.DataType} ngoài dự kiến.")
                };
            }

            cacDong.Add(dong);
        }

        return cacDong;
    }

    public static BaoCaoJsonDaDoc Json(byte[] noiDung)
    {
        using var tai = JsonDocument.Parse(noiDung);
        var goc = tai.RootElement;
        var khoaTungDong = new List<IReadOnlyList<string>>();
        var cacDong = new List<string[]>();
        foreach (var dong in goc.GetProperty("dsDong").EnumerateArray())
        {
            khoaTungDong.Add(dong.EnumerateObject().Select(p => p.Name).ToList());
            cacDong.Add(dong.EnumerateObject().Select(p => ChuoiJson(p.Value)).ToArray());
        }

        return new BaoCaoJsonDaDoc(
            goc.EnumerateObject().Select(p => p.Name).ToList(),
            goc.GetProperty("loai").GetString()!,
            goc.GetProperty("tuNgay").GetString(),
            goc.GetProperty("denNgay").GetString(),
            goc.GetProperty("taoLuc").GetString()!,
            khoaTungDong,
            cacDong);
    }

    private static string ChuoiJson(JsonElement giaTri) => giaTri.ValueKind switch
    {
        JsonValueKind.Null => string.Empty,
        JsonValueKind.String => giaTri.GetString()!,
        JsonValueKind.Number => giaTri.GetRawText(),
        _ => throw new InvalidOperationException($"Giá trị JSON kiểu {giaTri.ValueKind} ngoài dự kiến.")
    };
}
