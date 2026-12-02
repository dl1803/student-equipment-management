using System.Text;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public static class GhiCsvBaoCao
{
    private static readonly UTF8Encoding Utf8CoBom = new(encoderShouldEmitUTF8Identifier: true);

    private static readonly char[] KyTuCanBaoNhay = [',', '"', '\r', '\n'];

    private static readonly char[] KyTuDauCongThuc = ['=', '+', '-', '@', '\t', '\r'];

    public static byte[] Ghi<TDong>(IReadOnlyList<CotBaoCao<TDong>> cacCot, IReadOnlyList<TDong> dsDong)
    {
        var noiDung = new StringBuilder();
        noiDung.Append(string.Join(',', cacCot.Select(c => ThoatO(ChongCongThuc(c.TieuDe))))).Append("\r\n");
        foreach (var dong in dsDong)
        {
            noiDung
                .Append(string.Join(',', cacCot.Select(c => ThoatO(LayChuoi(c.LayGiaTri(dong))))))
                .Append("\r\n");
        }

        var thanTep = Utf8CoBom.GetBytes(noiDung.ToString());

        return [.. Utf8CoBom.GetPreamble(), .. thanTep];
    }

    private static string LayChuoi(object? giaTri) => giaTri switch
    {
        null => string.Empty,
        int so => DinhDangGiaTri.ChuoiHoa(so),
        _ => ChongCongThuc(DinhDangGiaTri.ChuoiHoa(giaTri))
    };

    private static string ChongCongThuc(string giaTri)
    {
        if (giaTri.Length > 0 && Array.IndexOf(KyTuDauCongThuc, giaTri[0]) >= 0)
        {
            return "'" + giaTri;
        }

        return giaTri;
    }

    private static string ThoatO(string giaTri)
    {
        if (giaTri.IndexOfAny(KyTuCanBaoNhay) < 0)
        {
            return giaTri;
        }

        return "\"" + giaTri.Replace("\"", "\"\"") + "\"";
    }
}
