using System.Globalization;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed record ThamSoXuatBaoCao(string Loai, DinhDangBaoCao DinhDang, DateOnly? TuNgay, DateOnly? DenNgay)
{
    public static ThamSoXuatBaoCao Phan(string? loai, string? dinhDang, string? tuNgay, string? denNgay)
    {
        if (loai is null || !LoaiBaoCao.TatCa.Contains(loai))
        {
            throw new LoiNghiepVuException("KHONG_TIM_THAY", "Loại báo cáo không tồn tại.");
        }

        var dinhDangDaChon = PhanDinhDang(dinhDang);
        var tu = PhanNgay(tuNgay, "tuNgay");
        var den = PhanNgay(denNgay, "denNgay");
        if (tu is { } batDau && den is { } ketThuc && ketThuc < batDau)
        {
            throw DuLieuKhongHopLe("denNgay không được sớm hơn tuNgay.");
        }

        return new ThamSoXuatBaoCao(loai, dinhDangDaChon, tu, den);
    }

    private static DinhDangBaoCao PhanDinhDang(string? giaTri)
    {
        if (string.IsNullOrWhiteSpace(giaTri))
        {
            return DinhDangBaoCao.Json;
        }

        return giaTri switch
        {
            "json" => DinhDangBaoCao.Json,
            "xlsx" => DinhDangBaoCao.Xlsx,
            "csv" => DinhDangBaoCao.Csv,
            _ => throw DuLieuKhongHopLe("dinhDang chỉ nhận json, xlsx hoặc csv.")
        };
    }

    private static DateOnly? PhanNgay(string? giaTri, string tenTruong)
    {
        if (string.IsNullOrWhiteSpace(giaTri))
        {
            return null;
        }

        if (!DateOnly.TryParseExact(giaTri, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var ngay))
        {
            throw DuLieuKhongHopLe($"{tenTruong} phải có dạng yyyy-MM-dd.");
        }

        return ngay;
    }

    private static LoiNghiepVuException DuLieuKhongHopLe(string thongDiep) =>
        new("DU_LIEU_KHONG_HOP_LE", thongDiep);
}
