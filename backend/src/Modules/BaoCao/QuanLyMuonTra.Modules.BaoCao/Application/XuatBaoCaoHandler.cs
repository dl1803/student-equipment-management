namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed class XuatBaoCaoHandler(
    XemBaoCaoTinhTrangKhoHandler tinhTrangKho,
    XemBaoCaoQuaHanHandler quaHan,
    XemBaoCaoHuHongMatHandler huHongMat,
    XemBaoCaoTanSuatMuonHandler tanSuatMuon,
    XemBaoCaoViPhamSinhVienHandler viPhamSinhVien,
    XemBaoCaoBaoTriThanhLyHandler baoTriThanhLy)
{
    public async Task<KetQuaXuatBaoCao> XuLyAsync(
        string? loai,
        string? dinhDang,
        string? tuNgay,
        string? denNgay,
        CancellationToken ct)
    {
        var thamSo = ThamSoXuatBaoCao.Phan(loai, dinhDang, tuNgay, denNgay);
        var tu = thamSo.TuNgay;
        var den = thamSo.DenNgay;

        switch (thamSo.Loai)
        {
            case LoaiBaoCao.TinhTrangKho:
                return Xuat(thamSo, null, null, await tinhTrangKho.XuLyAsync(ct), BangCotBaoCao.TinhTrangKho);
            case LoaiBaoCao.QuaHan:
                return Xuat(thamSo, tu, den, await quaHan.XuLyAsync(tu, den, ct), BangCotBaoCao.QuaHan);
            case LoaiBaoCao.HuHongMat:
                return Xuat(thamSo, tu, den, await huHongMat.XuLyAsync(tu, den, ct), BangCotBaoCao.HuHongMat);
            case LoaiBaoCao.TanSuatMuon:
                return Xuat(thamSo, tu, den, await tanSuatMuon.XuLyAsync(tu, den, ct), BangCotBaoCao.TanSuatMuon);
            case LoaiBaoCao.ViPhamSinhVien:
                return Xuat(thamSo, tu, den, await viPhamSinhVien.XuLyAsync(tu, den, ct), BangCotBaoCao.ViPhamSinhVien);
            case LoaiBaoCao.BaoTriThanhLy:
                return Xuat(thamSo, tu, den, await baoTriThanhLy.XuLyAsync(tu, den, ct), BangCotBaoCao.BaoTriThanhLy);
            default:
                throw new InvalidOperationException($"Loại báo cáo {thamSo.Loai} chưa được hỗ trợ.");
        }
    }

    private static KetQuaXuatBaoCao Xuat<TDong>(
        ThamSoXuatBaoCao thamSo,
        DateOnly? tuNgay,
        DateOnly? denNgay,
        KetQuaBaoCao<TDong> ketQua,
        IReadOnlyList<CotBaoCao<TDong>> cacCot)
    {
        return thamSo.DinhDang switch
        {
            DinhDangBaoCao.Json => new KetQuaXuatBaoCao(
                KieuNoiDungBaoCao.Json,
                GhiJsonBaoCao.Ghi(thamSo.Loai, tuNgay, denNgay, ketQua.TaoLuc, cacCot, ketQua.DsDong)),
            DinhDangBaoCao.Xlsx => new KetQuaXuatBaoCao(
                KieuNoiDungBaoCao.Xlsx,
                GhiXlsxBaoCao.Ghi(thamSo.Loai, cacCot, ketQua.DsDong)),
            DinhDangBaoCao.Csv => new KetQuaXuatBaoCao(
                KieuNoiDungBaoCao.Csv,
                GhiCsvBaoCao.Ghi(cacCot, ketQua.DsDong)),
            _ => throw new InvalidOperationException($"Định dạng {thamSo.DinhDang} chưa được hỗ trợ.")
        };
    }
}
