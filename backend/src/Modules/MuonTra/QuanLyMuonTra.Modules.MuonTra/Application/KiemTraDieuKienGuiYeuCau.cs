using QuanLyMuonTra.Modules.MuonTra.Domain;
using QuanLyMuonTra.Modules.QuyDinh.Contracts;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.MuonTra.Application;

internal static class KiemTraDieuKienGuiYeuCau
{
    public static void KiemTraSinhVien(DongHoSoSinhVien hoSo, DateOnly ngayHienTai)
    {
        if (hoSo.HanThe < ngayHienTai)
        {
            throw new LoiNghiepVuException(MaLoi.SvTheHetHan, "Thẻ sinh viên đã hết hạn.", "sv.the_het_han");
        }

        if (hoSo.TrangThaiHoc != "DANG_HOC")
        {
            throw new LoiNghiepVuException(MaLoi.SvKhongConTheoHoc, "Sinh viên không còn theo học.", "sv.khong_con_theo_hoc");
        }

        if (hoSo.TrangThaiQuyenMuon != "BINH_THUONG")
        {
            throw new LoiNghiepVuException(MaLoi.SvBiKhoaQuyenMuon, "Quyền mượn của sinh viên đang bị khóa.", "sv.bi_khoa_quyen_muon");
        }
    }

    public static void KiemTraThoiGianMuon(QuyDinhNhomDto quyDinh, IEnumerable<Guid> dsMaLoai, int thoiGianGio)
    {
        var toiDa = quyDinh.ThoiGianToiDaGio(dsMaLoai);
        if (thoiGianGio > toiDa)
        {
            throw new LoiNghiepVuException(
                MaLoi.VuotThoiGianMuonToiDa,
                $"Thời gian mượn tối đa cho phép là {toiDa} giờ.",
                "muon.vuot_thoi_gian_toi_da",
                new Dictionary<string, string> { ["gioToiDa"] = toiDa.ToString() });
        }
    }

    public static void KiemTraGioiHanThietBi(QuyDinhNhomDto quyDinh, int soDangCam, long soMuonThem)
    {
        if (quyDinh.VuotGioiHanSoThietBi(soDangCam, soMuonThem))
        {
            throw new LoiNghiepVuException(
                MaLoi.VuotGioiHanThietBi,
                $"Vượt giới hạn {quyDinh.SoThietBiToiDa} thiết bị: đang cầm {soDangCam}, yêu cầu thêm {soMuonThem}.",
                "muon.vuot_gioi_han_thiet_bi",
                new Dictionary<string, string>
                {
                    ["toiDa"] = quyDinh.SoThietBiToiDa.ToString(),
                    ["dangCam"] = soDangCam.ToString(),
                    ["muonThem"] = soMuonThem.ToString()
                });
        }
    }
}
