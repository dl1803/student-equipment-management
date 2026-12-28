using QuanLyMuonTra.Api.SinhVien;
using QuanLyMuonTra.Modules.MuonTra.Application;
using QuanLyMuonTra.Modules.SinhVien.Contracts;
using QuanLyMuonTra.Modules.ViPham.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Api.NgonNgu;

/// <summary>
/// Ánh xạ phần trình bày F04 (LyDo.thongDiep) ở biên HTTP cho đúng 5 operation F04
/// trên 4 kiểu DTO: SinhVienTheInfoResponse (svToi + quayLayThongTinSinhVien),
/// KetQuaKiemTraPhieuDto, KetQuaKiemTraNguonDto, KetQuaXetMoKhoaDto.
/// Bảo toàn thứ tự, mã lỗi, số lượng, cờ và các dòng trùng mã.
/// </summary>
public static class BoDichLyDoF04
{
    public static SinhVienTheInfoResponse Dich(SinhVienTheInfoResponse phanHoi, NgonNguUngDung ngonNgu)
    {
        if (ngonNgu == NgonNguUngDung.Vi || phanHoi.DsLyDoKhongHopLe.Count == 0)
        {
            return phanHoi;
        }

        var dsDich = phanHoi.DsLyDoKhongHopLe
            .Select(lyDo => lyDo with
            {
                ThongDiep = TaiNguyenLoi.LayChiTietLoi(lyDo.MaLoi, lyDo.KhoaNoiBo, lyDo.ThamSo, lyDo.ThongDiep, ngonNgu)
            })
            .ToArray();

        return phanHoi with { DsLyDoKhongHopLe = dsDich };
    }

    public static KetQuaKiemTraPhieuDto Dich(KetQuaKiemTraPhieuDto phanHoi, NgonNguUngDung ngonNgu)
    {
        if (ngonNgu == NgonNguUngDung.Vi || phanHoi.DsLyDo.Count == 0)
        {
            return phanHoi;
        }

        var dsDich = DichDsLyDo(phanHoi.DsLyDo, ngonNgu);
        return phanHoi with { DsLyDo = dsDich };
    }

    public static KetQuaKiemTraNguonDto Dich(KetQuaKiemTraNguonDto phanHoi, NgonNguUngDung ngonNgu)
    {
        if (ngonNgu == NgonNguUngDung.Vi || phanHoi.DsLyDo.Count == 0)
        {
            return phanHoi;
        }

        var dsDich = DichDsLyDo(phanHoi.DsLyDo, ngonNgu);
        return phanHoi with { DsLyDo = dsDich };
    }

    public static KetQuaXetMoKhoaDto Dich(KetQuaXetMoKhoaDto phanHoi, NgonNguUngDung ngonNgu)
    {
        if (ngonNgu == NgonNguUngDung.Vi || phanHoi.DsLyDoConKhoa.Count == 0)
        {
            return phanHoi;
        }

        var dsDich = phanHoi.DsLyDoConKhoa
            .Select(lyDo => lyDo with
            {
                ThongDiep = TaiNguyenLoi.LayChiTietLoi(lyDo.MaLoi, lyDo.KhoaNoiBo, lyDo.ThamSo, lyDo.ThongDiep, ngonNgu)
            })
            .ToArray();

        return phanHoi with { DsLyDoConKhoa = dsDich };
    }

    private static LyDoDto[] DichDsLyDo(IReadOnlyList<LyDoDto> dsLyDo, NgonNguUngDung ngonNgu) =>
        dsLyDo
            .Select(lyDo => lyDo with
            {
                ThongDiep = TaiNguyenLoi.LayChiTietLoi(lyDo.MaLoi, lyDo.KhoaNoiBo, lyDo.ThamSo, lyDo.ThongDiep, ngonNgu)
            })
            .ToArray();
}

