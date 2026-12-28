namespace QuanLyMuonTra.Api.NgonNgu;

/// <summary>
/// Ba cờ cấu hình độc lập theo kế hoạch phát hành I18N-1:
/// - BatTieuDePhanHoi: bật đọc X-App-Language và trả Content-Language/Vary ở biên HTTP.
/// - BatApiTuyChon: dùng cho Vương ở GET/PUT /api/v1/auth/ngon-ngu.
/// - BatEmailTheoTuyChon: dùng cho Lợi khi tạo email mới theo tùy chọn người nhận.
/// </summary>
public sealed class TuyChonHeThongNgonNgu
{
    public const string TenMucCauHinh = "NgonNgu";

    public bool BatTieuDePhanHoi { get; init; } = true;

    public bool BatApiTuyChon { get; init; }

    public bool BatEmailTheoTuyChon { get; init; }
}

