using System.Globalization;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public static class DinhDangGiaTri
{
    public static string ChuoiHoa(object giaTri) => giaTri switch
    {
        string chuoi => chuoi,
        int so => so.ToString(CultureInfo.InvariantCulture),
        Guid ma => ma.ToString("D"),
        DateTimeOffset thoiDiem => ThoiDiem(thoiDiem),
        DateOnly ngay => Ngay(ngay),
        _ => throw new InvalidOperationException($"Kiểu giá trị {giaTri.GetType().Name} chưa được hỗ trợ trong báo cáo.")
    };

    public static string ThoiDiem(DateTimeOffset thoiDiem)
    {
        var utc = thoiDiem.UtcDateTime;
        var phanNguyen = utc.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);
        var phanLe = utc.ToString("FFFFFFF", CultureInfo.InvariantCulture);

        return phanLe.Length == 0 ? $"{phanNguyen}Z" : $"{phanNguyen}.{phanLe}Z";
    }

    public static string Ngay(DateOnly ngay) => ngay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
