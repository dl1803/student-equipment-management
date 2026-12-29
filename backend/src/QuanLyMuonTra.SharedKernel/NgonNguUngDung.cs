using System.Globalization;

namespace QuanLyMuonTra.SharedKernel;

public enum NgonNguUngDung
{
    Vi = 0,
    En = 1
}

public static class NgonNguUngDungExtensions
{
    public const string TenHeaderYeuCau = "X-App-Language";
    public const string TenHeaderPhanHoi = "Content-Language";
    public const string MaVi = "vi";
    public const string MaEn = "en";

    public const NgonNguUngDung MacDinh = NgonNguUngDung.Vi;

    public static string LayMa(this NgonNguUngDung ngonNgu) => ngonNgu switch
    {
        NgonNguUngDung.En => MaEn,
        _ => MaVi
    };

    /// <summary>
    /// Phân giải giá trị header X-App-Language theo hợp đồng I18N-1:
    /// chỉ chấp nhận đúng một giá trị "vi" hoặc "en" viết thường sau khi bỏ khoảng trắng HTTP bao ngoài.
    /// Thiếu, lặp, chứa danh sách, sai hoa/thường hoặc giá trị lạ đều trả về vi.
    /// Không sử dụng Accept-Language và không ném ngoại lệ.
    /// </summary>
    public static NgonNguUngDung PhanGiaiHeader(IReadOnlyCollection<string?>? giaTriHeader)
    {
        if (giaTriHeader is null || giaTriHeader.Count != 1)
        {
            return MacDinh;
        }

        string? tho = null;
        foreach (var item in giaTriHeader)
        {
            tho = item;
            break;
        }

        if (tho is null)
        {
            return MacDinh;
        }

        var chuan = tho.Trim(' ', '\t');
        return chuan switch
        {
            MaEn => NgonNguUngDung.En,
            MaVi => NgonNguUngDung.Vi,
            _ => MacDinh
        };
    }

    public static string DinhDangSoNguyen(long giaTri, NgonNguUngDung ngonNgu)
    {
        var vanHoa = ngonNgu == NgonNguUngDung.En ? CultureInfo.InvariantCulture : VanHoaVi;
        return giaTri.ToString("N0", vanHoa);
    }

    private static readonly CultureInfo VanHoaVi = CultureInfo.GetCultureInfo("vi-VN");
}

