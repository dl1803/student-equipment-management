using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.ThongBao.Application;

internal sealed class LoiTaiNguyenNgonNguException(string thongDiep) : Exception(thongDiep);

public static class MauThongBao
{
    public const string TieuDeDuPhongVi = "Thông báo từ EquiLend";

    private static readonly Regex ThamSoRegex = new(@"\{(?<ten>[A-Za-z]+)\}", RegexOptions.Compiled);

    private static readonly string[] ThangEn =
    [
        "Jan", "Feb", "Mar", "Apr", "May", "Jun",
        "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
    ];

    private static readonly Dictionary<string, string> CacTieuDeVi = new()
    {
        [MaLoaiThongBao.NhacHanTra] = "Nhắc hạn trả thiết bị",
        [MaLoaiThongBao.QuaHan] = "Phiếu mượn đã quá hạn",
        [MaLoaiThongBao.ThietBiChoSanSang] = "Thiết bị bạn đăng ký chờ đã sẵn sàng",
        [MaLoaiThongBao.DuyetHoacTuChoi] = "Kết quả xử lý yêu cầu mượn",
        [MaLoaiThongBao.ViPhamPhiPhat] = "Biên bản vi phạm mới",
        [MaLoaiThongBao.NhacBaoTri] = "Thiết bị đến hạn bảo trì"
    };

    private static readonly Dictionary<string, string> CacTieuDeEn = new()
    {
        [MaLoaiThongBao.NhacHanTra] = "Equipment return reminder",
        [MaLoaiThongBao.QuaHan] = "Overdue loan",
        [MaLoaiThongBao.ThietBiChoSanSang] = "Your equipment is ready",
        [MaLoaiThongBao.DuyetHoacTuChoi] = "Loan request decision",
        [MaLoaiThongBao.ViPhamPhiPhat] = "New violation record",
        [MaLoaiThongBao.NhacBaoTri] = "Maintenance reminder"
    };

    public static string TieuDe(string loaiThongBao, NgonNguUngDung ngonNgu = NgonNguUngDung.Vi)
    {
        if (ngonNgu == NgonNguUngDung.En)
        {
            if (CacTieuDeEn.TryGetValue(loaiThongBao, out var tieuDeEn) && !string.IsNullOrWhiteSpace(tieuDeEn))
            {
                return LoaiBoXuongDong(tieuDeEn);
            }

            if (CacTieuDeVi.ContainsKey(loaiThongBao))
            {
                throw new LoiTaiNguyenNgonNguException($"Thiếu tiêu đề tiếng Anh cho loại thông báo {loaiThongBao}.");
            }
        }

        return CacTieuDeVi.TryGetValue(loaiThongBao, out var tieuDeVi)
            ? LoaiBoXuongDong(tieuDeVi)
            : throw new ArgumentException($"Loại thông báo không có mẫu: {loaiThongBao}.", nameof(loaiThongBao));
    }

    public static string TieuDeHoacDuPhongVi(string loaiThongBao) =>
        CacTieuDeVi.TryGetValue(loaiThongBao, out var tieuDeVi) && !string.IsNullOrWhiteSpace(tieuDeVi)
            ? LoaiBoXuongDong(tieuDeVi)
            : TieuDeDuPhongVi;

    public static string TaoNoiDungUngDung(
        string loaiThongBao,
        DuLieuThongBao duLieu,
        NgonNguUngDung ngonNgu = NgonNguUngDung.Vi)
    {
        ArgumentNullException.ThrowIfNull(duLieu);
        if (!CacTieuDeVi.ContainsKey(loaiThongBao))
        {
            throw new ArgumentException($"Loại thông báo không có mẫu: {loaiThongBao}.", nameof(loaiThongBao));
        }

        if (duLieu.LoaiThongBao != loaiThongBao)
        {
            throw new ArgumentException(
                $"Dữ liệu thông báo loại '{duLieu.LoaiThongBao}' không khớp với '{loaiThongBao}'.",
                nameof(duLieu));
        }

        var (mau, thamSo) = duLieu switch
        {
            DuLieuNhacHanTra d => (
                ngonNgu == NgonNguUngDung.En
                    ? "Loan {maPhieu} is due at {hanTra}. Please return the equipment on time."
                    : "Phiếu mượn {maPhieu} sắp đến hạn trả lúc {hanTra}. Vui lòng trả thiết bị đúng hạn.",
                new Dictionary<string, string>
                {
                    ["maPhieu"] = BatBuocChuoi(d.MaPhieu, "maPhieu", loaiThongBao),
                    ["hanTra"] = DinhDangThoiDiem(d.HanTra, ngonNgu)
                }),
            DuLieuQuaHan d => (
                ngonNgu == NgonNguUngDung.En
                    ? "Loan {maPhieu} was due at {hanTra}. Please return the equipment to the service counter."
                    : "Phiếu mượn {maPhieu} đã quá hạn trả (hạn trả: {hanTra}). Vui lòng mang thiết bị đến quầy để trả.",
                new Dictionary<string, string>
                {
                    ["maPhieu"] = BatBuocChuoi(d.MaPhieu, "maPhieu", loaiThongBao),
                    ["hanTra"] = DinhDangThoiDiem(d.HanTra, ngonNgu)
                }),
            DuLieuThietBiChoSanSang d => (
                ngonNgu == NgonNguUngDung.En
                    ? "{tenLoai} is ready. Please collect it at the service counter before {hanGiuCho}."
                    : "Thiết bị {tenLoai} bạn đăng ký chờ đã sẵn sàng. Thiết bị được giữ chỗ đến {hanGiuCho}, vui lòng đến quầy nhận trước thời điểm này.",
                new Dictionary<string, string>
                {
                    ["tenLoai"] = BatBuocChuoi(d.TenLoai, "tenLoai", loaiThongBao),
                    ["hanGiuCho"] = DinhDangThoiDiem(d.HanGiuCho, ngonNgu)
                }),
            DuLieuDuyetYeuCau d => (
                ngonNgu == NgonNguUngDung.En
                    ? "Loan request {maYeuCau} was approved. Please collect the equipment before {hanGiuCho}."
                    : "Yêu cầu mượn {maYeuCau} đã được duyệt. Thiết bị được giữ chỗ đến {hanGiuCho}. Vui lòng đến quầy nhận thiết bị trước thời điểm này.",
                new Dictionary<string, string>
                {
                    ["maYeuCau"] = BatBuocChuoi(d.MaYeuCau, "maYeuCau", loaiThongBao),
                    ["hanGiuCho"] = DinhDangThoiDiem(d.HanGiuCho, ngonNgu)
                }),
            DuLieuTuChoiYeuCau d => (
                ngonNgu == NgonNguUngDung.En
                    ? "Loan request {maYeuCau} was rejected. Reason: {lyDoTuChoi}"
                    : "Yêu cầu mượn {maYeuCau} đã bị từ chối. Lý do: {lyDoTuChoi}",
                new Dictionary<string, string>
                {
                    ["maYeuCau"] = BatBuocChuoi(d.MaYeuCau, "maYeuCau", loaiThongBao),
                    ["lyDoTuChoi"] = BatBuocChuoi(d.LyDoTuChoi, "lyDoTuChoi", loaiThongBao)
                }),
            DuLieuViPhamPhiPhat d => (
                ngonNgu == NgonNguUngDung.En
                    ? "The total due for violation record {maBienBan} is {tongTien}. Please pay at the service counter."
                    : "Biên bản vi phạm {maBienBan} đã được lập với tổng số tiền {tongTien}. Vui lòng nộp tiền trực tiếp tại quầy.",
                new Dictionary<string, string>
                {
                    ["maBienBan"] = BatBuocChuoi(d.MaBienBan, "maBienBan", loaiThongBao),
                    ["tongTien"] = DinhDangTien(d.TongTienVnd, ngonNgu)
                }),
            DuLieuNhacBaoTri d => (
                ngonNgu == NgonNguUngDung.En
                    ? "Equipment {maThietBi} is due for scheduled maintenance on {ngayDenHan}."
                    : "Thiết bị {maThietBi} đến hạn bảo trì định kỳ vào ngày {ngayDenHan}.",
                new Dictionary<string, string>
                {
                    ["maThietBi"] = BatBuocChuoi(d.MaThietBi, "maThietBi", loaiThongBao),
                    ["ngayDenHan"] = DinhDangNgay(d.NgayDenHan, ngonNgu)
                }),
            _ => throw new ArgumentException($"Dữ liệu thông báo chưa được hỗ trợ: {duLieu.GetType().Name}.", nameof(duLieu))
        };

        return ThamSoRegex.Replace(mau, khop => thamSo[khop.Groups["ten"].Value]);
    }

    public static string TaoNoiDungEmailHtml(
        string loaiThongBao,
        DuLieuThongBao duLieu,
        NgonNguUngDung ngonNgu = NgonNguUngDung.Vi) =>
        MaHoaNoiDungEmailHtml(TaoNoiDungUngDung(loaiThongBao, duLieu, ngonNgu));

    internal static string MaHoaNoiDungEmailHtml(string noiDungVanBan) =>
        $"<p>{WebUtility.HtmlEncode(noiDungVanBan).Replace("\r\n", "<br/>").Replace("\n", "<br/>")}</p>";

    internal static string LoaiBoXuongDong(string tieuDe) =>
        tieuDe.Replace("\r", string.Empty).Replace("\n", string.Empty).Trim();

    internal static string DinhDangThoiDiem(DateTimeOffset thoiDiem, NgonNguUngDung ngonNgu)
    {
        var ngay = VnTime.NgayLich(thoiDiem);
        var gio = VnTime.GioLich(thoiDiem);

        if (ngonNgu == NgonNguUngDung.En)
        {
            return string.Create(
                CultureInfo.InvariantCulture,
                $"{ngay.Day:00} {ThangEn[ngay.Month - 1]} {ngay.Year:0000} {gio:HH:mm}");
        }

        return string.Create(CultureInfo.InvariantCulture, $"{gio:HH:mm} ngày {ngay:dd/MM/yyyy}");
    }

    internal static string DinhDangNgay(DateOnly ngay, NgonNguUngDung ngonNgu)
    {
        if (ngonNgu == NgonNguUngDung.En)
        {
            return string.Create(
                CultureInfo.InvariantCulture,
                $"{ngay.Day:00} {ThangEn[ngay.Month - 1]} {ngay.Year:0000}");
        }

        return ngay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
    }

    internal static string DinhDangTien(long soTien, NgonNguUngDung ngonNgu)
    {
        if (ngonNgu == NgonNguUngDung.En)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{soTien:N0}\u00A0VND");
        }

        return soTien.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.') + " đồng";
    }

    private static string BatBuocChuoi(string? giaTri, string tenThamSo, string loaiThongBao)
    {
        if (string.IsNullOrWhiteSpace(giaTri))
        {
            throw new ArgumentException($"Thiếu tham số '{tenThamSo}' cho mẫu thông báo {loaiThongBao}.", tenThamSo);
        }

        return giaTri.Trim();
    }
}
