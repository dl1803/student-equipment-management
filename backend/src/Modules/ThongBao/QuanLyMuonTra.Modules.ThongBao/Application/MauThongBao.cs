using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using QuanLyMuonTra.Modules.ThongBao.Contracts;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.ThongBao.Application;

public static class MauThongBao
{
    private static readonly Regex ThamSoRegex = new(@"\{(?<ten>[A-Za-z]+)\}", RegexOptions.Compiled);

    private static readonly Dictionary<string, string> CacTieuDeVi = new()
    {
        [MaLoaiThongBao.NhacHanTra] = "Nhắc hạn trả thiết bị",
        [MaLoaiThongBao.QuaHan] = "Phiếu mượn đã quá hạn",
        [MaLoaiThongBao.ThietBiChoSanSang] = "Thiết bị bạn đăng ký chờ đã sẵn sàng",
        [MaLoaiThongBao.DuyetHoacTuChoi] = "Kết quả xử lý yêu cầu mượn",
        [MaLoaiThongBao.ViPhamPhiPhat] = "Biên bản vi phạm mới",
        [MaLoaiThongBao.NhacBaoTri] = "Thiết bị đến hạn bảo trì"
    };

    public static string TieuDe(string loaiThongBao) =>
        CacTieuDeVi.TryGetValue(loaiThongBao, out var tieuDe)
            ? tieuDe
            : throw new ArgumentException($"Loại thông báo không có mẫu: {loaiThongBao}.", nameof(loaiThongBao));

    public static string TaoNoiDungUngDung(string loaiThongBao, DuLieuThongBao duLieu)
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

        return duLieu switch
        {
            DuLieuNhacHanTra d => ThayThamSo(
                "Phiếu mượn {maPhieu} sắp đến hạn trả lúc {hanTra}. Vui lòng trả thiết bị đúng hạn.",
                new Dictionary<string, string>
                {
                    ["maPhieu"] = BatBuocChuoi(d.MaPhieu, "maPhieu", loaiThongBao),
                    ["hanTra"] = DinhDangThoiDiemVi(d.HanTra)
                }),
            DuLieuQuaHan d => ThayThamSo(
                "Phiếu mượn {maPhieu} đã quá hạn trả (hạn trả: {hanTra}). Vui lòng mang thiết bị đến quầy để trả.",
                new Dictionary<string, string>
                {
                    ["maPhieu"] = BatBuocChuoi(d.MaPhieu, "maPhieu", loaiThongBao),
                    ["hanTra"] = DinhDangThoiDiemVi(d.HanTra)
                }),
            DuLieuThietBiChoSanSang d => ThayThamSo(
                "Thiết bị {tenLoai} bạn đăng ký chờ đã sẵn sàng. Thiết bị được giữ chỗ đến {hanGiuCho}, vui lòng đến quầy nhận trước thời điểm này.",
                new Dictionary<string, string>
                {
                    ["tenLoai"] = BatBuocChuoi(d.TenLoai, "tenLoai", loaiThongBao),
                    ["hanGiuCho"] = DinhDangThoiDiemVi(d.HanGiuCho)
                }),
            DuLieuDuyetYeuCau d => ThayThamSo(
                "Yêu cầu mượn {maYeuCau} đã được duyệt. Thiết bị được giữ chỗ đến {hanGiuCho}. Vui lòng đến quầy nhận thiết bị trước thời điểm này.",
                new Dictionary<string, string>
                {
                    ["maYeuCau"] = BatBuocChuoi(d.MaYeuCau, "maYeuCau", loaiThongBao),
                    ["hanGiuCho"] = DinhDangThoiDiemVi(d.HanGiuCho)
                }),
            DuLieuTuChoiYeuCau d => ThayThamSo(
                "Yêu cầu mượn {maYeuCau} đã bị từ chối. Lý do: {lyDoTuChoi}",
                new Dictionary<string, string>
                {
                    ["maYeuCau"] = BatBuocChuoi(d.MaYeuCau, "maYeuCau", loaiThongBao),
                    ["lyDoTuChoi"] = BatBuocChuoi(d.LyDoTuChoi, "lyDoTuChoi", loaiThongBao)
                }),
            DuLieuViPhamPhiPhat d => ThayThamSo(
                "Biên bản vi phạm {maBienBan} đã được lập với tổng số tiền {tongTien}. Vui lòng nộp tiền trực tiếp tại quầy.",
                new Dictionary<string, string>
                {
                    ["maBienBan"] = BatBuocChuoi(d.MaBienBan, "maBienBan", loaiThongBao),
                    ["tongTien"] = DinhDangTienVi(d.TongTienVnd)
                }),
            DuLieuNhacBaoTri d => ThayThamSo(
                "Thiết bị {maThietBi} đến hạn bảo trì định kỳ vào ngày {ngayDenHan}.",
                new Dictionary<string, string>
                {
                    ["maThietBi"] = BatBuocChuoi(d.MaThietBi, "maThietBi", loaiThongBao),
                    ["ngayDenHan"] = DinhDangNgayVi(d.NgayDenHan)
                }),
            _ => throw new ArgumentException($"Dữ liệu thông báo chưa được hỗ trợ: {duLieu.GetType().Name}.", nameof(duLieu))
        };
    }

    public static string TaoNoiDungEmailHtml(string loaiThongBao, DuLieuThongBao duLieu) =>
        $"<p>{WebUtility.HtmlEncode(TaoNoiDungUngDung(loaiThongBao, duLieu)).Replace("\r\n", "<br/>").Replace("\n", "<br/>")}</p>";

    private static string ThayThamSo(string mau, IReadOnlyDictionary<string, string> thamSo) =>
        ThamSoRegex.Replace(mau, khop => thamSo[khop.Groups["ten"].Value]);

    private static string BatBuocChuoi(string? giaTri, string tenThamSo, string loaiThongBao)
    {
        if (string.IsNullOrWhiteSpace(giaTri))
        {
            throw new ArgumentException($"Thiếu tham số '{tenThamSo}' cho mẫu thông báo {loaiThongBao}.", tenThamSo);
        }

        return giaTri.Trim();
    }

    private static string DinhDangThoiDiemVi(DateTimeOffset thoiDiem) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"{VnTime.GioLich(thoiDiem):HH:mm} ngày {VnTime.NgayLich(thoiDiem):dd/MM/yyyy}");

    private static string DinhDangNgayVi(DateOnly ngay) =>
        ngay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    private static string DinhDangTienVi(long soTien) =>
        soTien.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.') + " đồng";
}
