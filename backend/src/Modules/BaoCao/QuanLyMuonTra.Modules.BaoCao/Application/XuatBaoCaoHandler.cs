using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.BaoCao.Application;

public sealed class XuatBaoCaoHandler(
    XemBaoCaoTinhTrangKhoHandler tinhTrangKho,
    XemBaoCaoQuaHanHandler quaHan,
    XemBaoCaoHuHongMatHandler huHongMat,
    XemBaoCaoTanSuatMuonHandler tanSuatMuon,
    XemBaoCaoViPhamSinhVienHandler viPhamSinhVien,
    XemBaoCaoBaoTriThanhLyHandler baoTriThanhLy)
{
    public Task<KetQuaXuatBaoCao> XuLyAsync(
        string? loai,
        string? dinhDang,
        string? tuNgay,
        string? denNgay,
        CancellationToken ct) =>
        XuLyAsync(loai, dinhDang, tuNgay, denNgay, NgonNguUngDung.Vi, ct);

    public async Task<KetQuaXuatBaoCao> XuLyAsync(
        string? loai,
        string? dinhDang,
        string? tuNgay,
        string? denNgay,
        NgonNguUngDung ngonNgu,
        CancellationToken ct)
    {
        var thamSo = ThamSoXuatBaoCao.Phan(loai, dinhDang, tuNgay, denNgay);
        var tu = thamSo.TuNgay;
        var den = thamSo.DenNgay;

        switch (thamSo.Loai)
        {
            case LoaiBaoCao.TinhTrangKho:
                return Xuat(thamSo, null, null, await tinhTrangKho.XuLyAsync(ct), BangCotBaoCao.TinhTrangKho, ngonNgu);
            case LoaiBaoCao.QuaHan:
                return Xuat(thamSo, tu, den, await quaHan.XuLyAsync(tu, den, ct), BangCotBaoCao.QuaHan, ngonNgu);
            case LoaiBaoCao.HuHongMat:
                return Xuat(thamSo, tu, den, await huHongMat.XuLyAsync(tu, den, ct), BangCotBaoCao.HuHongMat, ngonNgu);
            case LoaiBaoCao.TanSuatMuon:
                return Xuat(thamSo, tu, den, await tanSuatMuon.XuLyAsync(tu, den, ct), BangCotBaoCao.TanSuatMuon, ngonNgu);
            case LoaiBaoCao.ViPhamSinhVien:
                return Xuat(thamSo, tu, den, await viPhamSinhVien.XuLyAsync(tu, den, ct), BangCotBaoCao.ViPhamSinhVien, ngonNgu);
            case LoaiBaoCao.BaoTriThanhLy:
                return Xuat(thamSo, tu, den, await baoTriThanhLy.XuLyAsync(tu, den, ct), BangCotBaoCao.BaoTriThanhLy, ngonNgu);
            default:
                throw new InvalidOperationException($"Loại báo cáo {thamSo.Loai} chưa được hỗ trợ.");
        }
    }

    private static KetQuaXuatBaoCao Xuat<TDong>(
        ThamSoXuatBaoCao thamSo,
        DateOnly? tuNgay,
        DateOnly? denNgay,
        KetQuaBaoCao<TDong> ketQua,
        IReadOnlyList<CotBaoCao<TDong>> cacCotGoc,
        NgonNguUngDung ngonNgu)
    {
        if (thamSo.DinhDang == DinhDangBaoCao.Json)
        {
            return new KetQuaXuatBaoCao(
                KieuNoiDungBaoCao.Json,
                GhiJsonBaoCao.Ghi(thamSo.Loai, tuNgay, denNgay, ketQua.TaoLuc, cacCotGoc, ketQua.DsDong),
                ngonNgu);
        }

        var cacCot = BangCotBaoCao.LayCot(thamSo.Loai, cacCotGoc, ngonNgu, out var ngonNguThucTe);

        return thamSo.DinhDang switch
        {
            DinhDangBaoCao.Xlsx => new KetQuaXuatBaoCao(
                KieuNoiDungBaoCao.Xlsx,
                GhiXlsxBaoCao.Ghi(thamSo.Loai, cacCot, ketQua.DsDong),
                ngonNguThucTe),
            DinhDangBaoCao.Csv => new KetQuaXuatBaoCao(
                KieuNoiDungBaoCao.Csv,
                GhiCsvBaoCao.Ghi(cacCot, ketQua.DsDong),
                ngonNguThucTe),
            _ => throw new InvalidOperationException($"Định dạng {thamSo.DinhDang} chưa được hỗ trợ.")
        };
    }
}
