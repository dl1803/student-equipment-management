using System.Globalization;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.MuonTra.Application;

internal static class DinhDangThoiDiemThongBao
{
    public static string Tao(DateTimeOffset thoiDiem) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"{VnTime.GioLich(thoiDiem):HH:mm} ngày {VnTime.NgayLich(thoiDiem):dd/MM/yyyy}");
}
