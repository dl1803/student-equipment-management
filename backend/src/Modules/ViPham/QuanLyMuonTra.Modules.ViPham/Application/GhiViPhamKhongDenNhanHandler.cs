using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuanLyMuonTra.Modules.MuonTra.Contracts;
using QuanLyMuonTra.Modules.ViPham.Domain;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.ViPham.Application;

public sealed class GhiViPhamKhongDenNhanHandler(DbContext db, IClock dongHo, IAuditLogger nhatKy)
    : IXuLySuKien<GiuChoHetHanEvent>
{
    private const string ThaoTacNhatKy = "GHI_VI_PHAM_KHONG_DEN_NHAN";

    public async Task XuLyAsync(GiuChoHetHanEvent suKien, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(suKien);

        if (db.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException("Ghi vi phạm không đến nhận phải nằm trong giao dịch của bên phát sự kiện.");
        }

        var maYeuCau = ChuanHoa(suKien.MaYeuCau);
        var maDangKy = ChuanHoa(suKien.MaDangKy);
        if ((maYeuCau is null) == (maDangKy is null))
        {
            throw new InvalidOperationException(
                "Sự kiện GiuChoHetHan phải có đúng một trong hai: mã yêu cầu hoặc mã đăng ký chờ.");
        }

        var hocKy = await db.Database.SqlQuery<string>($"""
                SELECT hoc_ky AS "Value" FROM sinh_vien.sinh_vien WHERE ma_sv = {suKien.MaSv}
                """)
            .SingleOrDefaultAsync(ct)
            ?? throw new LoiNghiepVuException(MaLoi.KhongTimThay, "Không tìm thấy sinh viên.");

        var maViPham = Guid.CreateVersion7();
        var bayGio = dongHo.UtcNow.ToUniversalTime();

        var soDong = await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO vi_pham.vi_pham
                (ma_vi_pham, ma_sv, loai_vi_pham, thoi_diem_ghi_nhan, hoc_ky, ma_yeu_cau, ma_dang_ky)
            VALUES
                ({maViPham}, {suKien.MaSv}, {MaLoaiViPham.KhongDenNhan}, {bayGio}, {hocKy},
                 {maYeuCau}::text, {maDangKy}::text)
            ON CONFLICT DO NOTHING
            """, ct);

        if (soDong == 0)
        {
            return;
        }

        await nhatKy.GhiAsync(
            ThaoTacNhatKy,
            "vi_pham.vi_pham",
            maViPham.ToString(),
            null,
            new Dictionary<string, object?>
            {
                ["MaSV"] = suKien.MaSv,
                ["LoaiViPham"] = MaLoaiViPham.KhongDenNhan,
                ["HocKy"] = hocKy,
                ["MaYeuCau"] = maYeuCau,
                ["MaDangKy"] = maDangKy,
                ["ThoiDiemHetHan"] = suKien.ThoiDiemHetHan.ToString("O", CultureInfo.InvariantCulture)
            },
            ct);
    }

    private static string? ChuanHoa(string? ma) => string.IsNullOrWhiteSpace(ma) ? null : ma.Trim();
}

