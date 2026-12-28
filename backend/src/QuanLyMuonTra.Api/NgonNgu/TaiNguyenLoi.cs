using System.Text;
using System.Text.RegularExpressions;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Api.NgonNgu;

public sealed record CapChuoiSongNgu(string Vi, string En);

/// <summary>
/// Danh mục tài nguyên vi/en bất biến cho lớp API (tiêu đề HTTP, 33 mã lỗi nghiệp vụ,
/// khóa nội bộ đa nguyên nhân cho F03/F04 và quy tắc kiểm tra FluentValidation).
/// Được xác thực đầy đủ khi khởi động ứng dụng.
/// </summary>
public static partial class TaiNguyenLoi
{
    private static readonly IReadOnlyDictionary<int, CapChuoiSongNgu> TieuDeHttp =
        new Dictionary<int, CapChuoiSongNgu>
        {
            [StatusCodes.Status400BadRequest] = new("Dữ liệu không hợp lệ", "Invalid data"),
            [StatusCodes.Status401Unauthorized] = new("Chưa xác thực", "Authentication required"),
            [StatusCodes.Status403Forbidden] = new("Không đủ quyền", "Access denied"),
            [StatusCodes.Status404NotFound] = new("Không tìm thấy", "Not found"),
            [StatusCodes.Status409Conflict] = new("Xung đột", "Conflict"),
            [StatusCodes.Status413PayloadTooLarge] = new("Nội dung quá lớn", "Content too large"),
            [StatusCodes.Status415UnsupportedMediaType] = new("Định dạng nội dung không được hỗ trợ", "Unsupported media type"),
            [StatusCodes.Status422UnprocessableEntity] = new("Vi phạm quy tắc nghiệp vụ", "Business rule violation"),
            [StatusCodes.Status429TooManyRequests] = new("Quá nhiều yêu cầu", "Too many requests"),
            [StatusCodes.Status500InternalServerError] = new("Lỗi hệ thống", "System error")
        };

    private static readonly IReadOnlyDictionary<string, CapChuoiSongNgu> ThongDiepMaLoi =
        new Dictionary<string, CapChuoiSongNgu>(StringComparer.Ordinal)
        {
            ["DANG_NHAP_SAI"] = new("Sai thông tin đăng nhập.", "Invalid sign-in details."),
            ["CHUA_XAC_THUC"] = new("Cần đăng nhập.", "Sign in to continue."),
            ["TAI_KHOAN_BI_KHOA"] = new("Tài khoản đã bị khóa.", "This account is locked."),
            ["KHONG_DU_QUYEN"] = new("Không đủ quyền.", "You do not have permission for this action."),
            ["PHONG_CHUA_CAP_QUYEN"] = new("Chưa được cấp quyền tại phòng này.", "You do not have access to this room."),
            ["SV_THE_HET_HAN"] = new("Thẻ sinh viên đã hết hạn.", "The student card has expired."),
            ["SV_KHONG_CON_THEO_HOC"] = new("Sinh viên không còn theo học.", "The student is no longer enrolled."),
            ["SV_BI_KHOA_QUYEN_MUON"] = new("Quyền mượn đang bị khóa.", "Borrowing privileges are suspended."),
            ["VUOT_GIOI_HAN_THIET_BI"] = new("Vượt giới hạn số thiết bị.", "The equipment limit would be exceeded."),
            ["VUOT_THOI_GIAN_MUON_TOI_DA"] = new("Vượt thời gian mượn tối đa.", "The requested loan period is too long."),
            ["CON_HANG_KHONG_DANG_KY_CHO"] = new("Còn thiết bị, không thể đăng ký chờ.", "Equipment is available. You cannot join the waiting list."),
            ["THIET_BI_KHONG_SAN_SANG"] = new("Thiết bị chưa sẵn sàng.", "The equipment is unavailable."),
            ["THIET_BI_SAI_PHONG"] = new("Thiết bị không thuộc phòng đã chọn.", "The equipment belongs to a different room."),
            ["THIET_BI_SAI_LOAI"] = new("Thiết bị không đúng loại.", "The equipment type does not match."),
            ["THIET_BI_KHONG_THUOC_PHIEU"] = new("Thiết bị không thuộc phiếu.", "The equipment is not on this loan."),
            ["THIEU_MO_TA_HOAC_KHUNG_PHAT"] = new("Thiếu mô tả hoặc khung phạt.", "Provide the required description and penalty tier."),
            ["GIA_TRI_CAU_HINH_KHONG_HOP_LE"] = new("Giá trị cấu hình không hợp lệ.", "Invalid configuration value."),
            ["GIAO_SAU_GIO_DONG_CUA"] = new("Đã qua giờ giao thiết bị.", "The service counter is closed for pickups."),
            ["SO_LUONG_KHA_DUNG_THAY_DOI"] = new("Số lượng khả dụng đã thay đổi.", "Availability has changed. Check again."),
            ["GIU_CHO_HET_HAN"] = new("Đã hết hạn giữ chỗ.", "The reservation has expired."),
            ["THIET_BI_DA_DUOC_GIAO"] = new("Thiết bị đã được giao.", "The equipment has already been issued."),
            ["TRANG_THAI_KHONG_HOP_LE"] = new("Trạng thái không cho phép thao tác này.", "The current status does not allow this action."),
            ["MA_THIET_BI_TRUNG"] = new("Mã thiết bị đã tồn tại.", "This equipment ID is already in use."),
            ["TEN_DANG_NHAP_TRUNG"] = new("Tên đăng nhập đã tồn tại.", "This username is already in use."),
            ["MA_NV_TRUNG"] = new("Mã nhân viên đã tồn tại.", "This staff ID is already in use."),
            ["KHUNG_PHAT_DA_DUNG_KHONG_XOA"] = new("Không thể xóa khung phạt đã dùng.", "A penalty tier already in use cannot be deleted."),
            ["CHUA_CAU_HINH_GIO_QUAY"] = new("Chưa cấu hình giờ quầy.", "Service hours have not been configured."),
            ["XUNG_DOT_CAP_NHAT"] = new("Dữ liệu đã thay đổi, vui lòng tải lại.", "The data has changed. Reload to continue."),
            ["DA_CO_LICH_SU_CHI_NGUNG_SU_DUNG"] = new("Đã có lịch sử, chỉ có thể ngưng sử dụng.", "This item has a history. You can only deactivate it."),
            ["DA_DANG_KY_CHO"] = new("Bạn đã đăng ký chờ.", "You are already on this waiting list."),
            ["DU_LIEU_KHONG_HOP_LE"] = new("Dữ liệu gửi lên không hợp lệ.", "The submitted data is invalid."),
            ["KHONG_TIM_THAY"] = new("Không tìm thấy dữ liệu.", "Record not found."),
            ["QUA_NHIEU_YEU_CAU"] = new("Quá nhiều yêu cầu, vui lòng thử lại sau.", "Too many requests. Try again later.")
        };

    private static readonly IReadOnlyDictionary<string, CapChuoiSongNgu> ThongDiepKhoaNoiBo =
        new Dictionary<string, CapChuoiSongNgu>(StringComparer.Ordinal)
        {
            ["validation.du_lieu_khong_hop_le"] = new("Dữ liệu gửi lên không hợp lệ.", "The submitted data is invalid."),
            ["validation.sai_dinh_dang"] = new("Dữ liệu gửi lên không đúng định dạng.", "The submitted data is not properly formatted."),
            ["validation.thieu_du_lieu"] = new("Thiếu dữ liệu gửi lên.", "Request body is missing."),
            ["db.xung_dot_cap_nhat"] = new(
                "Dữ liệu đã được thay đổi bởi người khác, vui lòng tải lại.",
                "The data has changed. Reload to continue."),
            ["duyet.sai_trang_thai"] = new(
                "Phiếu yêu cầu {maYeuCau} đang ở trạng thái {trangThai}, không thể duyệt.",
                "This request cannot be approved in its current state."),
            ["duyet.het_han_trong_ngay"] = new(
                "Phiếu yêu cầu {maYeuCau} đã hết hiệu lực do quá hạn trong ngày (BR-30).",
                "This request expired at the end of the day."),
            ["duyet.thieu_so_luong"] = new(
                "Loại {tenLoai} chỉ còn {khaDung}, cần {can}.",
                "Only {khaDung} unit(s) of {tenLoai} are available, but {can} requested."),
            ["giao.sai_trang_thai"] = new(
                "Nguồn {maNguon} không ở trạng thái cho phép giao.",
                "Source {maNguon} is not in a status that allows pickup."),
            ["giao.het_han_giu_cho"] = new(
                "Giữ chỗ của {maNguon} đã quá hạn, không giao theo nguồn cũ.",
                "The reservation for {maNguon} has expired."),
            ["giao.thieu_so_luong"] = new(
                "Loại {tenLoai} chỉ còn {khaDung}, cần {can}.",
                "Only {khaDung} unit(s) of {tenLoai} are available, but {can} needed."),
            ["muon.vuot_thoi_gian_toi_da"] = new(
                "Thời gian mượn tối đa cho phép là {gioToiDa} giờ.",
                "The maximum loan period is {gioToiDa} hours."),
            ["muon.vuot_gioi_han_thiet_bi"] = new(
                "Vượt giới hạn {toiDa} thiết bị: đang cầm {dangCam}, yêu cầu thêm {muonThem}.",
                "Exceeds the {toiDa}-item limit: currently holding {dangCam}, requesting {muonThem} more."),
            ["sv.the_het_han"] = new("Thẻ sinh viên đã hết hạn.", "The student card has expired."),
            ["sv.khong_con_theo_hoc"] = new("Sinh viên không còn theo học.", "The student is no longer enrolled."),
            ["sv.bi_khoa_quyen_muon"] = new(
                "Quyền mượn của sinh viên đang bị khóa.",
                "Borrowing privileges are suspended."),
            ["sv.vuot_gioi_han_thiet_bi"] = new(
                "Sinh viên đã đạt giới hạn số thiết bị được mượn.",
                "The student has reached the borrowing limit."),
            ["vipham.cam_muon_dai_han"] = new(
                "Sinh viên đang bị cấm mượn dài hạn.",
                "The student is under a long-term borrowing ban."),
            ["vipham.con_bien_ban_chua_nop"] = new(
                "Còn {soLuong} biên bản vi phạm chưa nộp.",
                "There are {soLuong} unpaid violation records."),
            ["vipham.con_thiet_bi_chua_tra"] = new(
                "Còn {soLuong} thiết bị chưa trả của phiếu quá hạn.",
                "There is {soLuong} unreturned item(s) on an overdue loan."),
            ["ngon_ngu.khong_hop_le"] = new(
                "Chọn tiếng Việt hoặc tiếng Anh.",
                "Choose Vietnamese or English.")
        };

    private static readonly IReadOnlyDictionary<string, CapChuoiSongNgu> QuyTacValidation =
        new Dictionary<string, CapChuoiSongNgu>(StringComparer.Ordinal)
        {
            ["NotEmptyValidator"] = new("Trường này không được để trống.", "This field is required."),
            ["NotNullValidator"] = new("Trường này là bắt buộc.", "This field is required."),
            ["MaximumLengthValidator"] = new("Giá trị vượt quá độ dài tối đa cho phép.", "This value exceeds the maximum length."),
            ["MinimumLengthValidator"] = new("Giá trị chưa đạt độ dài tối thiểu.", "This value is shorter than the minimum length."),
            ["ExactLengthValidator"] = new("Độ dài giá trị không hợp lệ.", "This value has an invalid length."),
            ["GreaterThanValidator"] = new("Giá trị phải lớn hơn ngưỡng tối thiểu.", "This value must be greater than the minimum."),
            ["GreaterThanOrEqualValidator"] = new("Giá trị phải lớn hơn hoặc bằng ngưỡng tối thiểu.", "This value must be at least the minimum."),
            ["LessThanValidator"] = new("Giá trị phải nhỏ hơn ngưỡng tối đa.", "This value must be less than the maximum."),
            ["LessThanOrEqualValidator"] = new("Giá trị phải nhỏ hơn hoặc bằng ngưỡng tối đa.", "This value must be at most the maximum."),
            ["InclusiveBetweenValidator"] = new("Giá trị nằm ngoài phạm vi cho phép.", "This value is out of range."),
            ["ExclusiveBetweenValidator"] = new("Giá trị nằm ngoài phạm vi cho phép.", "This value is out of range."),
            ["RegularExpressionValidator"] = new("Giá trị không đúng định dạng.", "This value is not in the expected format."),
            ["EmailValidator"] = new("Địa chỉ email không hợp lệ.", "Enter a valid email address."),
            ["EqualValidator"] = new("Giá trị không khớp.", "This value does not match."),
            ["PredicateValidator"] = new("Giá trị không hợp lệ.", "This value is invalid."),
            ["DanhSachPhongKhongTrung"] = new(
                "Danh sách mã phòng không được trùng lặp.",
                "Room IDs must not be duplicated."),
            ["DanhSachNccKhongTrung"] = new(
                "Danh sách nhà cung cấp không được trùng.",
                "Supplier IDs must not be duplicated."),
            ["NguonGiaoKhongHopLe"] = new(
                "Nguồn giao phải là PHIEU_YEU_CAU, DANG_KY_CHO hoặc TRUC_TIEP.",
                "Handover source must be PHIEU_YEU_CAU, DANG_KY_CHO, or TRUC_TIEP."),
            ["KetQuaKiemTraKhongHopLe"] = new(
                "Kết quả kiểm tra phải là NGUYEN_VEN, HU_HONG, THIEU_PHU_KIEN hoặc MAT.",
                "Inspection result must be NGUYEN_VEN, HU_HONG, THIEU_PHU_KIEN, or MAT."),
            ["KhungPhatPhaiDeTrong"] = new(
                "Khung phạt phải bỏ trống khi kết quả là nguyên vẹn hoặc mất.",
                "Penalty tier must be empty when the result is intact or lost."),
            ["AnhToiDaNam"] = new(
                "Mỗi thiết bị tối đa 5 ảnh.",
                "Each equipment item may have at most 5 photos."),
            ["MaAnhKhongTrung"] = new(
                "Mã ảnh không được trùng nhau.",
                "Photo IDs must not be duplicated."),
            ["MaAnhKhongHopLe"] = new(
                "Mã ảnh không hợp lệ.",
                "Invalid photo ID."),
            ["ThietBiKhongTrung"] = new(
                "Mỗi thiết bị chỉ xuất hiện một dòng.",
                "Each equipment item may appear only once."),
            ["LoaiThietBiKhongTrung"] = new(
                "Mỗi loại thiết bị chỉ xuất hiện một dòng.",
                "Each equipment type may appear only once."),
            ["LoaiViPhamKhongHopLe"] = new(
                "Loại vi phạm phải là TRA_TRE, HU_HONG hoặc MAT.",
                "Violation type must be TRA_TRE, HU_HONG, or MAT."),
            ["ChiHuHongCoKhungPhat"] = new(
                "Chỉ khoản hư hỏng mới có khung phạt.",
                "Only damage items may specify a penalty tier.")
        };

    public static IReadOnlyDictionary<int, CapChuoiSongNgu> TatCaTieuDeHttp => TieuDeHttp;

    public static IReadOnlyDictionary<string, CapChuoiSongNgu> TatCaThongDiepMaLoi => ThongDiepMaLoi;

    public static IReadOnlyDictionary<string, CapChuoiSongNgu> TatCaThongDiepKhoaNoiBo => ThongDiepKhoaNoiBo;

    public static IReadOnlyDictionary<string, CapChuoiSongNgu> TatCaQuyTacValidation => QuyTacValidation;

    public static string LayTieuDeHttp(int maHttp, NgonNguUngDung ngonNgu)
    {
        var cap = TieuDeHttp.TryGetValue(maHttp, out var found)
            ? found
            : TieuDeHttp[StatusCodes.Status500InternalServerError];
        return Chon(cap, ngonNgu);
    }

    public static string? LayThongDiepMaLoi(string maLoi, NgonNguUngDung ngonNgu)
    {
        return ThongDiepMaLoi.TryGetValue(maLoi, out var cap) ? Chon(cap, ngonNgu) : null;
    }

    public static string? LayThongDiepKhoaNoiBo(
        string? khoaNoiBo,
        IReadOnlyDictionary<string, string>? thamSo,
        NgonNguUngDung ngonNgu)
    {
        if (string.IsNullOrWhiteSpace(khoaNoiBo) || !ThongDiepKhoaNoiBo.TryGetValue(khoaNoiBo, out var cap))
        {
            return null;
        }

        return ThayThamSoMotLan(Chon(cap, ngonNgu), thamSo);
    }

    public static string LayThongDiepQuyTacValidation(string? maQuyTac, string thongDiepGoc, NgonNguUngDung ngonNgu)
    {
        if (!string.IsNullOrWhiteSpace(maQuyTac) && QuyTacValidation.TryGetValue(maQuyTac, out var cap))
        {
            return Chon(cap, ngonNgu);
        }

        if (ngonNgu == NgonNguUngDung.Vi
            && string.IsNullOrWhiteSpace(maQuyTac)
            && !string.IsNullOrWhiteSpace(thongDiepGoc))
        {
            return thongDiepGoc;
        }

        return ngonNgu == NgonNguUngDung.En
            ? "This value is invalid."
            : "Giá trị không hợp lệ.";
    }

    public static string LayChiTietLoi(
        string? maLoi,
        string? khoaNoiBo,
        IReadOnlyDictionary<string, string>? thamSo,
        string? thongDiepGoc,
        NgonNguUngDung ngonNgu)
    {
        if (ngonNgu == NgonNguUngDung.Vi && !string.IsNullOrWhiteSpace(thongDiepGoc))
        {
            return thongDiepGoc;
        }

        var tuKhoa = LayThongDiepKhoaNoiBo(khoaNoiBo, thamSo, ngonNgu);
        if (tuKhoa is not null)
        {
            return tuKhoa;
        }

        if (!string.IsNullOrWhiteSpace(maLoi))
        {
            var tuMa = LayThongDiepMaLoi(maLoi, ngonNgu);
            if (tuMa is not null)
            {
                return tuMa;
            }
        }

        return ngonNgu == NgonNguUngDung.Vi && !string.IsNullOrWhiteSpace(thongDiepGoc)
            ? thongDiepGoc
            : LayTieuDeHttp(StatusCodes.Status500InternalServerError, ngonNgu);
    }

    /// <summary>
    /// Kiểm tra toàn vẹn tài nguyên vi/en: đủ mọi mã trong MaLoiNghiepVu.TatCa,
    /// không rỗng, chuẩn hóa UTF-8 NFC, và các placeholder {ten} khớp giữa vi và en.
    /// </summary>
    public static void KiemTraHopLe()
    {
        foreach (var maLoi in MaLoiNghiepVu.TatCa.Keys)
        {
            if (!ThongDiepMaLoi.ContainsKey(maLoi))
            {
                throw new InvalidOperationException($"Thiếu bản dịch vi/en cho mã lỗi nghiệp vụ: {maLoi}");
            }
        }

        KiemTraBang("TieuDeHttp", TieuDeHttp.Select(kv => (kv.Key.ToString(), kv.Value)));
        KiemTraBang("ThongDiepMaLoi", ThongDiepMaLoi.Select(kv => (kv.Key, kv.Value)));
        KiemTraBang("ThongDiepKhoaNoiBo", ThongDiepKhoaNoiBo.Select(kv => (kv.Key, kv.Value)));
        KiemTraBang("QuyTacValidation", QuyTacValidation.Select(kv => (kv.Key, kv.Value)));
    }

    private static void KiemTraBang(string tenBang, IEnumerable<(string Khoa, CapChuoiSongNgu Cap)> ds)
    {
        foreach (var (khoa, cap) in ds)
        {
            if (string.IsNullOrWhiteSpace(cap.Vi) || string.IsNullOrWhiteSpace(cap.En))
            {
                throw new InvalidOperationException($"Tài nguyên {tenBang}[{khoa}] có chuỗi rỗng.");
            }

            if (!cap.Vi.IsNormalized(NormalizationForm.FormC) || !cap.En.IsNormalized(NormalizationForm.FormC))
            {
                throw new InvalidOperationException($"Tài nguyên {tenBang}[{khoa}] chưa chuẩn hóa UTF-8 NFC.");
            }

            var thamSoVi = LayTapThamSo(cap.Vi);
            var thamSoEn = LayTapThamSo(cap.En);
            if (!thamSoEn.IsSubsetOf(thamSoVi))
            {
                throw new InvalidOperationException(
                    $"Tài nguyên {tenBang}[{khoa}] có placeholder trong en ({string.Join(",", thamSoEn)}) không tồn tại ở vi ({string.Join(",", thamSoVi)}).");
            }
        }
    }

    private static HashSet<string> LayTapThamSo(string mau) =>
        BieuThucThamSo().Matches(mau).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

    private static string ThayThamSoMotLan(string mau, IReadOnlyDictionary<string, string>? thamSo)
    {
        if (thamSo is null || thamSo.Count == 0)
        {
            return mau;
        }

        return BieuThucThamSo().Replace(mau, khop =>
        {
            var ten = khop.Groups[1].Value;
            return thamSo.TryGetValue(ten, out var giaTri) ? giaTri : khop.Value;
        });
    }

    private static string Chon(CapChuoiSongNgu cap, NgonNguUngDung ngonNgu) =>
        ngonNgu == NgonNguUngDung.En ? cap.En : cap.Vi;

    [GeneratedRegex(@"\{([a-zA-Z0-9_]+)\}", RegexOptions.CultureInvariant)]
    private static partial Regex BieuThucThamSo();
}

