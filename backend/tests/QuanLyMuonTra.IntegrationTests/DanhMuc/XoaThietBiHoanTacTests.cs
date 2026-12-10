using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.Modules.DanhMuc.Application;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.IntegrationTests.DanhMuc;

public sealed class XoaThietBiHoanTacTests
{
    private const string MaThietBi = "D07-TB-05";
    private static readonly Guid NvD7 = Guid.Parse("019c0000-0000-7000-8000-0000000d7a01");
    private static readonly DateTimeOffset BayGio = new(2026, 11, 18, 3, 0, 0, TimeSpan.Zero);
    private static readonly CancellationToken Ct = CancellationToken.None;

    private const string QuyenD7 = """
        INSERT INTO tai_khoan.nhan_vien_phong (ma_nguoi_dung, ma_phong)
        VALUES ('019c0000-0000-7000-8000-0000000d7a01', '019c0000-0000-7000-8000-0000000d7b01');
        """;

    private const string XoaD7 = """
        DELETE FROM thong_bao.thong_bao WHERE ma_sv_nhan LIKE 'D07-SV-%';
        DELETE FROM muon_tra.chi_tiet_phieu_muon WHERE ma_thiet_bi LIKE 'D07-TB-%';
        DELETE FROM muon_tra.phieu_muon WHERE ma_sv LIKE 'D07-SV-%';
        DELETE FROM muon_tra.chi_tiet_yeu_cau_muon WHERE ma_yeu_cau LIKE 'YC-261118-997%';
        DELETE FROM muon_tra.phieu_yeu_cau_muon WHERE ma_yeu_cau LIKE 'YC-261118-997%';
        DELETE FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi LIKE 'D07-TB-%';
        DELETE FROM danh_muc.thiet_bi WHERE ma_thiet_bi LIKE 'D07-TB-%';
        DELETE FROM danh_muc.loai_thiet_bi WHERE ma_loai IN ('019c0000-0000-7000-8000-0000000d7c01', '019c0000-0000-7000-8000-0000000d7c02', '019c0000-0000-7000-8000-0000000d7c03');
        DELETE FROM tai_khoan.nhan_vien_phong WHERE ma_nguoi_dung IN ('019c0000-0000-7000-8000-0000000d7a01', '019c0000-0000-7000-8000-0000000d7a02');
        DELETE FROM danh_muc.phong_thiet_bi WHERE ma_phong IN ('019c0000-0000-7000-8000-0000000d7b01', '019c0000-0000-7000-8000-0000000d7b02');
        DELETE FROM tai_khoan.nhan_vien_quan_ly WHERE ma_nguoi_dung IN ('019c0000-0000-7000-8000-0000000d7a01', '019c0000-0000-7000-8000-0000000d7a02');
        DELETE FROM tai_khoan.nguoi_dung_he_thong WHERE ma_nguoi_dung IN ('019c0000-0000-7000-8000-0000000d7a01', '019c0000-0000-7000-8000-0000000d7a02');
        DELETE FROM sinh_vien.sinh_vien WHERE ma_sv LIKE 'D07-SV-%';
        DELETE FROM quy_dinh.quy_dinh_muon WHERE ma_nhom = 'D07-NHOM';
        DELETE FROM sinh_vien.nhom_sinh_vien WHERE ma_nhom = 'D07-NHOM';
        """;

    private sealed class AnhGoLoi : IAnhService
    {
        public Task<Guid> TaiLenAsync(string giaiDoan, Stream noiDung, CancellationToken ct) =>
            Task.FromResult(Guid.NewGuid());

        public Task GanAsync(
            IReadOnlyCollection<Guid> dsMaAnh,
            string doiTuongLoai,
            string doiTuongId,
            string giaiDoan,
            CancellationToken ct) =>
            Task.CompletedTask;

        public Task GoAnhThietBiAsync(string maThietBi, IReadOnlyCollection<Guid> dsMaAnh, CancellationToken ct) =>
            Task.FromException(new InvalidOperationException("Giả lập lỗi gỡ ảnh."));

        public Task<IReadOnlyList<AnhRefDto>> LayDsAnhKyAsync(
            string doiTuongLoai,
            string doiTuongId,
            string giaiDoan,
            CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<AnhRefDto>>([]);

        public Task<IReadOnlyList<AnhRefDto>> LayDsAnhCongKhaiAsync(
            string doiTuongLoai,
            string doiTuongId,
            CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<AnhRefDto>>([new AnhRefDto(Guid.NewGuid(), "https://khong-dung.test/anh.jpg")]);

        public Task<IReadOnlyDictionary<string, IReadOnlyList<AnhRefDto>>> LayDsAnhCongKhaiTheoLoAsync(
            string doiTuongLoai,
            IReadOnlyCollection<string> dsDoiTuongId,
            CancellationToken ct) =>
            Task.FromResult<IReadOnlyDictionary<string, IReadOnlyList<AnhRefDto>>>(
                dsDoiTuongId.Distinct().ToDictionary(
                    id => id,
                    _ => (IReadOnlyList<AnhRefDto>)[new AnhRefDto(Guid.NewGuid(), "https://khong-dung.test/anh.jpg")]));
    }

    private static Task<int> DemAsync(DbContext db, FormattableString cauLenh) =>
        db.Database.SqlQuery<int>(cauLenh).SingleAsync();

    [CanKetNoiTestFact]
    public async Task UC12_XoaThietBi_LoiGoAnhSauKhiXoa_HoanTacThietBiLichSuGiaTriVaNhatKy()
    {
        await using var moi = await MoiTruongTichHopMuonTra.TaoAsync(
            NvD7,
            BayGio,
            false,
            dichVu => dichVu.AddScoped<IAnhService, AnhGoLoi>());

        try
        {
            await moi.ThucThiSqlAsync(XoaD7);
            await moi.NapDuLieuAsync("D07-V-du-lieu-thu.sql", QuyenD7);
            var soNhatKyTruoc = await DemAsync(moi.Db, $"""
                SELECT count(*)::integer AS "Value" FROM nhat_ky.nhat_ky_he_thong
                WHERE thao_tac = 'XOA' AND doi_tuong = 'danh_muc.thiet_bi' AND doi_tuong_id = {MaThietBi}
                """);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => moi.Lay<XoaThietBiHandler>().XuLyAsync(MaThietBi, Ct));

            Assert.Equal(1, await DemAsync(moi.Db, $"""
                SELECT count(*)::integer AS "Value" FROM danh_muc.thiet_bi WHERE ma_thiet_bi = {MaThietBi}
                """));
            Assert.Equal(1, await DemAsync(moi.Db, $"""
                SELECT count(*)::integer AS "Value" FROM danh_muc.lich_su_gia_tri WHERE ma_thiet_bi = {MaThietBi}
                """));
            Assert.Equal(soNhatKyTruoc, await DemAsync(moi.Db, $"""
                SELECT count(*)::integer AS "Value" FROM nhat_ky.nhat_ky_he_thong
                WHERE thao_tac = 'XOA' AND doi_tuong = 'danh_muc.thiet_bi' AND doi_tuong_id = {MaThietBi}
                """));
        }
        finally
        {
            await moi.ThucThiSqlAsync(XoaD7);
        }
    }
}
