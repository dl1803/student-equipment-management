using System.Text.Encodings.Web;
using System.Text.Json;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public static class GhiJsonBaoCao
{
    private static readonly JsonWriterOptions TuyChon = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static byte[] Ghi<TDong>(
        string loai,
        DateOnly? tuNgay,
        DateOnly? denNgay,
        DateTimeOffset taoLuc,
        IReadOnlyList<CotBaoCao<TDong>> cacCot,
        IReadOnlyList<TDong> dsDong)
    {
        using var luong = new MemoryStream();
        using (var viet = new Utf8JsonWriter(luong, TuyChon))
        {
            viet.WriteStartObject();
            viet.WriteString("loai", loai);
            GhiNgay(viet, "tuNgay", tuNgay);
            GhiNgay(viet, "denNgay", denNgay);
            viet.WriteString("taoLuc", DinhDangGiaTri.ThoiDiem(taoLuc));
            viet.WriteStartArray("dsDong");
            foreach (var dong in dsDong)
            {
                viet.WriteStartObject();
                foreach (var cot in cacCot)
                {
                    GhiGiaTri(viet, cot.KhoaJson, cot.LayGiaTri(dong));
                }

                viet.WriteEndObject();
            }

            viet.WriteEndArray();
            viet.WriteEndObject();
        }

        return luong.ToArray();
    }

    private static void GhiNgay(Utf8JsonWriter viet, string khoa, DateOnly? ngay)
    {
        if (ngay is { } giaTri)
        {
            viet.WriteString(khoa, DinhDangGiaTri.Ngay(giaTri));
            return;
        }

        viet.WriteNull(khoa);
    }

    private static void GhiGiaTri(Utf8JsonWriter viet, string khoa, object? giaTri)
    {
        switch (giaTri)
        {
            case null:
                viet.WriteNull(khoa);
                break;
            case int so:
                viet.WriteNumber(khoa, so);
                break;
            default:
                viet.WriteString(khoa, DinhDangGiaTri.ChuoiHoa(giaTri));
                break;
        }
    }
}
