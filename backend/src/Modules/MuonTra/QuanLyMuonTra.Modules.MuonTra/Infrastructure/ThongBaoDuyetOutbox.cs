using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.ThongBao.Contracts;

namespace QuanLyMuonTra.Modules.MuonTra.Infrastructure;

public sealed class ThongBaoDuyetOutbox(IThongBaoOutbox outbox) : IThongBaoDuyetOutbox
{
    public const string TienToKhoaTrungLap = "DUYET";
    public const string DoiTuongLoai = "PHIEU_YEU_CAU";

    public Task GhiAsync(ThongBaoDuyetHoacTuChoi thongBao, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(thongBao);

        DuLieuThongBao duLieu;
        if (!thongBao.DaDuyet)
        {
            if (string.IsNullOrWhiteSpace(thongBao.LyDoTuChoi))
            {
                throw new InvalidOperationException("Thông báo từ chối thiếu lý do.");
            }

            duLieu = new DuLieuTuChoiYeuCau(thongBao.MaYeuCau, thongBao.LyDoTuChoi);
        }
        else
        {
            var han = thongBao.HanGiuCho
                ?? throw new InvalidOperationException("Thông báo duyệt thiếu hạn giữ chỗ.");

            duLieu = new DuLieuDuyetYeuCau(thongBao.MaYeuCau, han);
        }

        var yeuCau = new YeuCauGhiThongBao(
            MaLoaiThongBao.DuyetHoacTuChoi,
            thongBao.MaSv,
            null,
            duLieu,
            DoiTuongLoai,
            thongBao.MaYeuCau,
            $"{TienToKhoaTrungLap}:{thongBao.MaYeuCau}");

        return outbox.GhiAsync(yeuCau, ct);
    }
}
