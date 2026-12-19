using System.Text.Json;
using QuanLyMuonTra.IntegrationTests.Contracts;
using Xunit.Abstractions;
using static QuanLyMuonTra.IntegrationTests.MuonTra.DuLieuD20V;

namespace QuanLyMuonTra.IntegrationTests.MuonTra;

internal sealed class GhiNhanHopDongHttp(MoiTruongHttpD20V mt)
{
    private readonly LuocDoOpenApi _luocDo = LuocDoOpenApi.Hien;

    public List<string> LoiHopDong { get; } = [];

    public HashSet<string> DaChay { get; } = new(StringComparer.Ordinal);

    public void GhiLoi(string noiDung) => LoiHopDong.Add(noiDung);

    public Task<PhanHoiHttp> LayAsync(
        string khoaThaoTac,
        string duongDan,
        string token,
        int kyVong,
        string? maLoiKyVong = null,
        bool dungNgay = false)
    {
        return GoiAsync(khoaThaoTac, HttpMethod.Get, duongDan, token, null, kyVong, maLoiKyVong, dungNgay);
    }

    public Task<PhanHoiHttp> GuiAsync(
        string khoaThaoTac,
        string duongDan,
        string token,
        object? noiDung,
        int kyVong,
        string? maLoiKyVong = null,
        bool dungNgay = false)
    {
        return GoiAsync(khoaThaoTac, HttpMethod.Post, duongDan, token, noiDung, kyVong, maLoiKyVong, dungNgay);
    }

    public async Task<PhanHoiHttp> GoiAsync(
        string khoaThaoTac,
        HttpMethod phuongThuc,
        string duongDan,
        string token,
        object? noiDung,
        int kyVong,
        string? maLoiKyVong = null,
        bool dungNgay = false)
    {
        var phanHoi = await mt.GoiAsync(phuongThuc, duongDan, token, noiDung);
        var ma = (int)phanHoi.Ma;
        var nhan = $"{khoaThaoTac} [{ma}] <- {duongDan}";
        DaChay.Add($"{khoaThaoTac}|{ma}");

        if (ma != kyVong)
        {
            var thongBao = $"{nhan}: kỳ vọng {kyVong}, thực tế {ma}. Thân phản hồi: {phanHoi.Json}";
            if (dungNgay)
            {
                Assert.Fail(thongBao + Environment.NewLine + string.Join(Environment.NewLine, LoiHopDong));
            }

            LoiHopDong.Add(thongBao);
        }

        if (!_luocDo.TryLayPhanHoi(khoaThaoTac, ma, out var khaiBao))
        {
            LoiHopDong.Add($"{nhan}: YAML không khai báo mã {ma} cho thao tác này");

            return phanHoi;
        }

        if (ma is >= 200 and < 300)
        {
            KiemTraThanhCong(nhan, khaiBao, phanHoi);
        }
        else
        {
            KiemTraLoi(nhan, ma, maLoiKyVong, khaiBao, phanHoi);
        }

        return phanHoi;
    }

    public void KhopThuTu(string ten, IReadOnlyList<string> thucTe, IReadOnlyList<string> kyVong)
    {
        if (!thucTe.SequenceEqual(kyVong))
        {
            LoiHopDong.Add($"{ten}: thực tế [{string.Join(", ", thucTe)}], kỳ vọng [{string.Join(", ", kyVong)}]");
        }
    }

    public void KhopCo(string ten, PhanHoiHttp phanHoi, string truong, bool kyVong)
    {
        if (phanHoi.Json.ValueKind != JsonValueKind.Object
            || !phanHoi.Json.TryGetProperty(truong, out var giaTri)
            || giaTri.ValueKind != (kyVong ? JsonValueKind.True : JsonValueKind.False))
        {
            LoiHopDong.Add($"{ten}: trường {truong} phải là {kyVong}. Thân phản hồi: {phanHoi.Json}");
        }
    }

    public static List<string> ChuoiTrongDanhSach(PhanHoiHttp phanHoi, string truong)
    {
        if (phanHoi.Json.ValueKind != JsonValueKind.Object
            || !phanHoi.Json.TryGetProperty("danhSach", out var danhSach)
            || danhSach.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return danhSach.EnumerateArray()
            .Select(p => p.TryGetProperty(truong, out var giaTri) && giaTri.ValueKind == JsonValueKind.String
                ? giaTri.GetString()!
                : string.Empty)
            .ToList();
    }

    private void KiemTraThanhCong(string nhan, PhanHoiThaoTac khaiBao, PhanHoiHttp phanHoi)
    {
        if (khaiBao.Schema is null)
        {
            LoiHopDong.Add($"{nhan}: YAML không khai báo schema cho phản hồi thành công");

            return;
        }

        foreach (var loi in _luocDo.KiemTraJson(khaiBao.Schema, phanHoi.Json))
        {
            LoiHopDong.Add($"{nhan}: {loi}");
        }
    }

    private void KiemTraLoi(string nhan, int ma, string? maLoiKyVong, PhanHoiThaoTac khaiBao, PhanHoiHttp phanHoi)
    {
        if (phanHoi.Json.ValueKind != JsonValueKind.Object)
        {
            LoiHopDong.Add($"{nhan}: thân phản hồi lỗi không phải JSON object");

            return;
        }

        var tenSchemaLoi = phanHoi.Json.TryGetProperty("errors", out _) ? "ValidationProblemDetails" : "ProblemDetails";
        foreach (var loi in _luocDo.KiemTraJson(tenSchemaLoi, phanHoi.Json))
        {
            LoiHopDong.Add($"{nhan}: {loi}");
        }

        if (phanHoi.Json.TryGetProperty("status", out var trangThai)
            && trangThai.ValueKind == JsonValueKind.Number
            && trangThai.GetInt32() != ma)
        {
            LoiHopDong.Add($"{nhan}: trường status trong thân là {trangThai.GetInt32()}");
        }

        if (!phanHoi.Json.TryGetProperty("maLoi", out var maLoiJson) || maLoiJson.ValueKind != JsonValueKind.String)
        {
            LoiHopDong.Add($"{nhan}: thân phản hồi lỗi không có maLoi");

            return;
        }

        var maLoi = maLoiJson.GetString()!;
        if (maLoiKyVong is not null && maLoi != maLoiKyVong)
        {
            LoiHopDong.Add($"{nhan}: maLoi là {maLoi}, kỳ vọng {maLoiKyVong}");
        }

        IReadOnlyList<string> dsKhaiBao = khaiBao.DsMaLoi;
        if (dsKhaiBao.Count == 0 && khaiBao.PhanHoiChung is not null)
        {
            dsKhaiBao = _luocDo.MaLoiPhanHoiChung(khaiBao.PhanHoiChung);
        }

        if (dsKhaiBao.Count > 0 && !dsKhaiBao.Contains(maLoi))
        {
            LoiHopDong.Add($"{nhan}: maLoi {maLoi} không nằm trong danh sách YAML [{string.Join(", ", dsKhaiBao)}]");
        }
    }
}

public class D27VHopDongJsonHttpTests(ITestOutputHelper output)
{
    private const string SvYc = "/api/v1/sv/phieu-yeu-cau-muon";
    private const string SvDk = "/api/v1/sv/dang-ky-cho";
    private const string QuayYc = "/api/v1/quay/phieu-yeu-cau-muon";
    private const string QuayPm = "/api/v1/quay/phieu-muon";
    private const string QuayCho = "/api/v1/quay/danh-sach-cho";
    private const string MaLoiDuLieu = "DU_LIEU_KHONG_HOP_LE";
    private const string MaLoiTrangThai = "TRANG_THAI_KHONG_HOP_LE";
    private const string MaLoiPhong = "PHONG_CHUA_CAP_QUYEN";
    private const string MaLoiKhongDuQuyen = "KHONG_DU_QUYEN";

    private const string SqlThemNvKhongPhong = """
        INSERT INTO tai_khoan.nguoi_dung_he_thong (ma_nguoi_dung, ten_dang_nhap, mat_khau_bam, ho_ten)
        VALUES ('019c0000-0000-7000-8000-0d270a000001', 'd27v-nv-khong-phong', 'khong-dung-de-dang-nhap', 'Nhân viên D27-V không phòng')
        ON CONFLICT DO NOTHING;
        INSERT INTO tai_khoan.nhan_vien_quan_ly (ma_nguoi_dung, ma_nv)
        VALUES ('019c0000-0000-7000-8000-0d270a000001', 'D27V-NV2')
        ON CONFLICT DO NOTHING;
        """;

    private const string SqlXoaNvKhongPhong = """
        DELETE FROM tai_khoan.nhan_vien_quan_ly WHERE ma_nguoi_dung = '019c0000-0000-7000-8000-0d270a000001';
        DELETE FROM tai_khoan.nguoi_dung_he_thong WHERE ma_nguoi_dung = '019c0000-0000-7000-8000-0d270a000001';
        """;

    private const string SqlHetHanTheSvC = "UPDATE sinh_vien.sinh_vien SET han_the = DATE '2020-01-01' WHERE ma_sv = 'D20V-SV-C';";

    private const string SqlPhucHoiTheSvC = "UPDATE sinh_vien.sinh_vien SET han_the = DATE '2030-12-31' WHERE ma_sv = 'D20V-SV-C';";

    private static readonly Guid NvKhongPhong = Guid.Parse("019c0000-0000-7000-8000-0d270a000001");

    private static readonly string[] CacThaoTacMuonTra =
    [
        Op.SvTraCuu, Op.SvTraCuuChiTiet, Op.SvGuiYeuCau, Op.SvDsYeuCau, Op.SvChiTietYeuCau,
        Op.SvDangKyCho, Op.SvDsDangKy, Op.SvRoi, Op.SvDsPhieu, Op.SvChiTietPhieu, Op.SvDsPhong, Op.SvDsLoai,
        Op.QuayDsLoai, Op.QuayDsYeuCau, Op.QuayKiemTraYeuCau, Op.QuayDuyet, Op.QuayTuChoi,
        Op.QuayKiemTraThietBi, Op.QuayKiemTraNguon, Op.QuayLapPhieu, Op.QuayDsPhieu, Op.QuayQuaHan,
        Op.QuayChiTietPhieu, Op.QuayBanGiao, Op.QuayGhiKetQua, Op.QuayDsCho, Op.QuayChuyenLuot
    ];

    [CanKetNoiTestFact]
    public async Task MuonTra_27ThaoTac_JsonVaMaPhanHoiKhopOpenApi()
    {
        var dongHo = new DongHoD20V(BayGio);

        await MoiTruongHttpD20V.ChayAsync(dongHo, async mt =>
        {
            await MoiTruongHttpD20V.ThucThiAsync(SqlThemNvKhongPhong);
            try
            {
                var ghi = new GhiNhanHopDongHttp(mt);
                var tk = new BoToken(
                    MoiTruongHttpD20V.TokenSv(SvA),
                    MoiTruongHttpD20V.TokenSv(SvB),
                    MoiTruongHttpD20V.TokenSv(SvC),
                    MoiTruongHttpD20V.TokenNv(Nv),
                    MoiTruongHttpD20V.TokenNv(NvKhongPhong));

                await Chay400Async(ghi, tk);
                await ChayLuongAsync(ghi, dongHo, tk);
                KiemTraBaoPhu(ghi);

                Assert.True(ghi.LoiHopDong.Count == 0, string.Join(Environment.NewLine, ghi.LoiHopDong));
            }
            finally
            {
                await MoiTruongHttpD20V.ThucThiAsync(SqlXoaNvKhongPhong);
            }
        });
    }

    [CanKetNoiTestFact]
    public async Task PhanTrang_DanhSachDanhMuc_DuyetTungTrangKhongTrungKhongThieuVaThuTuOnDinh()
    {
        var dongHo = new DongHoD20V(BayGio);

        await MoiTruongHttpD20V.ChayAsync(dongHo, async mt =>
        {
            var ghi = new GhiNhanHopDongHttp(mt);
            var tokenSv = MoiTruongHttpD20V.TokenSv(SvA);
            var tokenNv = MoiTruongHttpD20V.TokenNv(Nv);

            (string Khoa, string DuongDan, string Token, Func<JsonElement, string> LayKhoaPhanTu)[] cacDanhSach =
            [
                (Op.SvDsPhong, "/api/v1/sv/phong-thiet-bi", tokenSv, p => p.GetProperty("maPhong").GetString()!),
                (Op.SvDsLoai, "/api/v1/sv/loai-thiet-bi", tokenSv, p => p.GetProperty("maLoai").GetString()!),
                (Op.QuayDsLoai, "/api/v1/quay/loai-thiet-bi", tokenNv,
                    p => p.GetProperty("maLoai").GetString() + "|" + p.GetProperty("maPhong").GetString())
            ];

            foreach (var (khoa, duongDan, token, layKhoaPhanTu) in cacDanhSach)
            {
                var trangDau = await ghi.LayAsync(khoa, duongDan + "?kichThuoc=100", token, 200, dungNgay: true);
                var tongSo = trangDau["tongSo"].GetInt32();
                var gioiHan = Math.Min(tongSo, 60);
                var chuan = trangDau["danhSach"].EnumerateArray().Select(layKhoaPhanTu).Take(gioiHan).ToList();

                var duyet = new List<string>();
                for (var trang = 1; duyet.Count < gioiHan; trang++)
                {
                    var phanHoi = await ghi.LayAsync(khoa, $"{duongDan}?trang={trang}&kichThuoc=2", token, 200, dungNgay: true);
                    if (phanHoi["tongSo"].GetInt32() != tongSo)
                    {
                        ghi.GhiLoi($"{khoa}: tongSo đổi từ {tongSo} sang {phanHoi["tongSo"].GetInt32()} ở trang {trang}");
                    }

                    var phanTu = phanHoi["danhSach"].EnumerateArray().Select(layKhoaPhanTu).ToList();
                    if (phanTu.Count == 0)
                    {
                        break;
                    }

                    duyet.AddRange(phanTu);
                }

                duyet = duyet.Take(gioiHan).ToList();
                if (duyet.Distinct().Count() != duyet.Count)
                {
                    ghi.GhiLoi($"{khoa}: duyệt kichThuoc=2 có phần tử trùng giữa các trang");
                }

                ghi.KhopThuTu($"{khoa}: duyệt kichThuoc=2 so với kichThuoc=100", duyet, chuan);

                var vuotCuoi = await ghi.LayAsync(khoa, duongDan + "?trang=1000&kichThuoc=100", token, 200, dungNgay: true);
                if (vuotCuoi["danhSach"].GetArrayLength() != 0 || vuotCuoi["tongSo"].GetInt32() != tongSo)
                {
                    ghi.GhiLoi($"{khoa}: trang vượt cuối phải trả danhSach rỗng và giữ tongSo {tongSo}");
                }
            }

            Assert.True(ghi.LoiHopDong.Count == 0, string.Join(Environment.NewLine, ghi.LoiHopDong));
        });
    }

    private static object BodyGui(Guid maLoai, int soLuong, int gio)
    {
        return new
        {
            maPhong = P1,
            thoiGianMuonDuKienGio = gio,
            dsLoaiVaSoLuong = new[] { new { maLoai, soLuong } }
        };
    }

    private static async Task Chay400Async(GhiNhanHopDongHttp ghi, BoToken tk)
    {
        (string Khoa, HttpMethod PhuongThuc, string DuongDan, bool LaNv, object? NoiDung)[] cacCa =
        [
            (Op.SvTraCuu, HttpMethod.Get, "/api/v1/sv/tra-cuu/thiet-bi?trang=0", false, null),
            (Op.SvTraCuuChiTiet, HttpMethod.Get, $"/api/v1/sv/tra-cuu/thiet-bi/{LoaiA}", false, null),
            (Op.SvGuiYeuCau, HttpMethod.Post, SvYc, false,
                new { maPhong = Guid.Empty, thoiGianMuonDuKienGio = 0, dsLoaiVaSoLuong = Array.Empty<object>() }),
            (Op.SvDsYeuCau, HttpMethod.Get, SvYc + "?trang=0", false, null),
            (Op.SvChiTietYeuCau, HttpMethod.Get, SvYc + "/abc", false, null),
            (Op.SvDangKyCho, HttpMethod.Post, SvDk, false, new { maPhong = Guid.Empty }),
            (Op.SvDsDangKy, HttpMethod.Get, SvDk + "?trang=0", false, null),
            (Op.SvRoi, HttpMethod.Post, SvDk + "/abc/roi", false, null),
            (Op.SvDsPhieu, HttpMethod.Get, "/api/v1/sv/phieu-muon?kichThuoc=0", false, null),
            (Op.SvChiTietPhieu, HttpMethod.Get, "/api/v1/sv/phieu-muon/abc", false, null),
            (Op.SvDsPhong, HttpMethod.Get, "/api/v1/sv/phong-thiet-bi?kichThuoc=101", false, null),
            (Op.SvDsLoai, HttpMethod.Get, "/api/v1/sv/loai-thiet-bi?trang=0", false, null),
            (Op.QuayDsLoai, HttpMethod.Get, "/api/v1/quay/loai-thiet-bi?trang=0", true, null),
            (Op.QuayDsYeuCau, HttpMethod.Get, QuayYc + "?trang=0", true, null),
            (Op.QuayKiemTraYeuCau, HttpMethod.Get, QuayYc + "/abc/kiem-tra", true, null),
            (Op.QuayDuyet, HttpMethod.Post, QuayYc + "/abc/duyet", true, null),
            (Op.QuayTuChoi, HttpMethod.Post, QuayYc + "/abc/tu-choi", true, new { lyDo = "Thử mã sai định dạng" }),
            (Op.QuayKiemTraThietBi, HttpMethod.Post, QuayPm + "/kiem-tra-thiet-bi", true,
                new { maThietBi = string.Empty, maPhong = P1, maLoai = LoaiA }),
            (Op.QuayKiemTraNguon, HttpMethod.Post, QuayPm + "/kiem-tra-nguon", true, new { nguon = "KHONG_HOP_LE" }),
            (Op.QuayLapPhieu, HttpMethod.Post, QuayPm, true, new { nguon = "KHONG_HOP_LE" }),
            (Op.QuayDsPhieu, HttpMethod.Get, QuayPm + "?trang=0", true, null),
            (Op.QuayQuaHan, HttpMethod.Get, QuayPm + "/qua-han-30-ngay?trang=0", true, null),
            (Op.QuayChiTietPhieu, HttpMethod.Get, QuayPm + "/abc", true, null),
            (Op.QuayBanGiao, HttpMethod.Get, "/api/v1/quay/thiet-bi/%20/ban-giao", true, null),
            (Op.QuayGhiKetQua, HttpMethod.Post, QuayPm + "/abc/ket-qua-kiem-tra", true,
                new { dsKetQua = new[] { new { maThietBi = A1, ketQua = "NGUYEN_VEN" } } }),
            (Op.QuayDsCho, HttpMethod.Get, QuayCho + "?trang=0", true, null),
            (Op.QuayChuyenLuot, HttpMethod.Post, QuayCho + "/abc/chuyen-luot", true, null)
        ];

        foreach (var (khoa, phuongThuc, duongDan, laNv, noiDung) in cacCa)
        {
            await ghi.GoiAsync(khoa, phuongThuc, duongDan, laNv ? tk.Nv : tk.SvA, noiDung, 400, MaLoiDuLieu);
        }
    }

    private static async Task ChayLuongAsync(GhiNhanHopDongHttp ghi, DongHoD20V dongHo, BoToken tk)
    {
        var traCuu = await ghi.LayAsync(Op.SvTraCuu, $"/api/v1/sv/tra-cuu/thiet-bi?maPhong={P1}", tk.SvA, 200);
        ghi.KhopThuTu(
            "sv/tra-cuu/thiet-bi: tenLoai tăng dần",
            GhiNhanHopDongHttp.ChuoiTrongDanhSach(traCuu, "tenLoai"),
            ["D20-V Loai A", "D20-V Loai B", "D20-V Loai C", "D20-V Loai D"]);
        await ghi.LayAsync(Op.SvTraCuuChiTiet, $"/api/v1/sv/tra-cuu/thiet-bi/{LoaiA}?maPhong={P1}", tk.SvA, 200);
        await ghi.LayAsync(Op.SvDsPhong, "/api/v1/sv/phong-thiet-bi", tk.SvA, 200);
        await ghi.LayAsync(Op.SvDsLoai, "/api/v1/sv/loai-thiet-bi", tk.SvA, 200);
        await ghi.LayAsync(Op.QuayDsLoai, "/api/v1/quay/loai-thiet-bi", tk.Nv, 200);

        var guiYc1 = await ghi.GuiAsync(Op.SvGuiYeuCau, SvYc, tk.SvA, BodyGui(LoaiA, 1, 2), 201, dungNgay: true);
        var maYc1 = guiYc1["maYeuCau"].GetString()!;
        dongHo.UtcNow = BayGio.AddMinutes(1);
        var guiYcX = await ghi.GuiAsync(Op.SvGuiYeuCau, SvYc, tk.SvA, BodyGui(LoaiC, 1, 2), 201, dungNgay: true);
        var maYcX = guiYcX["maYeuCau"].GetString()!;
        dongHo.UtcNow = BayGio.AddMinutes(2);
        var guiYcY = await ghi.GuiAsync(Op.SvGuiYeuCau, SvYc, tk.SvA, BodyGui(LoaiD, 1, 2), 201, dungNgay: true);
        var maYcY = guiYcY["maYeuCau"].GetString()!;

        var dsYcSv = await ghi.LayAsync(Op.SvDsYeuCau, SvYc, tk.SvA, 200);
        ghi.KhopThuTu(
            "sv/phieu-yeu-cau-muon: thoiGianGui giảm dần",
            GhiNhanHopDongHttp.ChuoiTrongDanhSach(dsYcSv, "maYeuCau"),
            [maYcY, maYcX, maYc1]);
        var dsYcQuay = await ghi.LayAsync(Op.QuayDsYeuCau, $"{QuayYc}?maPhong={P1}", tk.Nv, 200);
        ghi.KhopThuTu(
            "quay/phieu-yeu-cau-muon: thoiGianGui tăng dần",
            GhiNhanHopDongHttp.ChuoiTrongDanhSach(dsYcQuay, "maYeuCau"),
            [maYc1, maYcX, maYcY]);

        await ghi.LayAsync(Op.SvChiTietYeuCau, $"{SvYc}/{maYc1}", tk.SvA, 200);
        await ghi.LayAsync(Op.SvChiTietYeuCau, $"{SvYc}/{maYc1}", tk.SvB, 403, MaLoiKhongDuQuyen);

        await ghi.GuiAsync(Op.SvGuiYeuCau, SvYc, tk.SvA, BodyGui(LoaiA, 2, 2), 409, "SO_LUONG_KHA_DUNG_THAY_DOI");
        await ghi.GuiAsync(Op.SvGuiYeuCau, SvYc, tk.SvA, BodyGui(LoaiA, 5, 2), 422, "VUOT_GIOI_HAN_THIET_BI");
        await ghi.GuiAsync(Op.SvGuiYeuCau, SvYc, tk.SvA, BodyGui(LoaiA, 1, 6), 422, "VUOT_THOI_GIAN_MUON_TOI_DA");
        await ghi.GuiAsync(
            Op.SvDangKyCho, SvDk, tk.SvB, new { maPhong = P1, maLoai = LoaiA }, 422, "CON_HANG_KHONG_DANG_KY_CHO");

        dongHo.UtcNow = BayGio.AddMinutes(3);
        var guiYc2 = await ghi.GuiAsync(Op.SvGuiYeuCau, SvYc, tk.SvC, BodyGui(LoaiB, 1, 2), 201, dungNgay: true);
        var maYc2 = guiYc2["maYeuCau"].GetString()!;

        dongHo.UtcNow = BayGio.AddMinutes(5);
        var kiemTraTruoc = await ghi.LayAsync(Op.QuayKiemTraYeuCau, $"{QuayYc}/{maYc1}/kiem-tra", tk.Nv, 200);
        ghi.KhopCo("quay kiem-tra YC1 trước duyệt: duocDuyet", kiemTraTruoc, "duocDuyet", true);
        await ghi.LayAsync(Op.QuayKiemTraYeuCau, $"{QuayYc}/{maYc1}/kiem-tra", tk.NvKhongPhong, 403, MaLoiPhong);
        await ghi.GuiAsync(Op.QuayDuyet, $"{QuayYc}/{maYc1}/duyet", tk.NvKhongPhong, null, 403, MaLoiPhong);

        await ghi.GuiAsync(Op.QuayDuyet, $"{QuayYc}/{maYc1}/duyet", tk.Nv, null, 200, dungNgay: true);
        await ghi.GuiAsync(Op.QuayDuyet, $"{QuayYc}/{maYc1}/duyet", tk.Nv, null, 409, MaLoiTrangThai);
        await ghi.GuiAsync(
            Op.QuayTuChoi, $"{QuayYc}/{maYc1}/tu-choi", tk.Nv, new { lyDo = "Thử từ chối phiếu đã duyệt" }, 409, MaLoiTrangThai);
        var kiemTraSau = await ghi.LayAsync(Op.QuayKiemTraYeuCau, $"{QuayYc}/{maYc1}/kiem-tra", tk.Nv, 200);
        ghi.KhopCo("quay kiem-tra YC1 sau duyệt: duocDuyet", kiemTraSau, "duocDuyet", false);

        await ghi.GuiAsync(
            Op.QuayTuChoi, $"{QuayYc}/{maYcX}/tu-choi", tk.Nv, new { lyDo = "Không đủ điều kiện" }, 200, dungNgay: true);

        await MoiTruongHttpD20V.ThucThiAsync(SqlHetHanTheSvC);
        try
        {
            var kiemTraTheHetHan = await ghi.LayAsync(Op.QuayKiemTraYeuCau, $"{QuayYc}/{maYc2}/kiem-tra", tk.Nv, 200);
            ghi.KhopCo("quay kiem-tra YC2 thẻ hết hạn: duocDuyet", kiemTraTheHetHan, "duocDuyet", false);
            await ghi.GuiAsync(Op.QuayDuyet, $"{QuayYc}/{maYc2}/duyet", tk.Nv, null, 422, "SV_THE_HET_HAN");
        }
        finally
        {
            await MoiTruongHttpD20V.ThucThiAsync(SqlPhucHoiTheSvC);
        }

        dongHo.UtcNow = BayGio.AddMinutes(6);
        var dkB = await ghi.GuiAsync(Op.SvDangKyCho, SvDk, tk.SvB, new { maPhong = P1, maLoai = LoaiA }, 201, dungNgay: true);
        var maDkB = dkB["maDangKy"].GetString()!;
        await ghi.GuiAsync(Op.SvDangKyCho, SvDk, tk.SvB, new { maPhong = P1, maLoai = LoaiA }, 409, "DA_DANG_KY_CHO");
        dongHo.UtcNow = BayGio.AddMinutes(7);
        var dkC = await ghi.GuiAsync(Op.SvDangKyCho, SvDk, tk.SvC, new { maPhong = P1, maLoai = LoaiA }, 201, dungNgay: true);
        var maDkC = dkC["maDangKy"].GetString()!;
        await ghi.LayAsync(Op.SvDsDangKy, SvDk, tk.SvB, 200);
        var dsCho = await ghi.LayAsync(Op.QuayDsCho, $"{QuayCho}?maPhong={P1}&maLoai={LoaiA}", tk.Nv, 200);
        ghi.KhopThuTu(
            "quay/danh-sach-cho: thoiDiemDangKy tăng dần",
            GhiNhanHopDongHttp.ChuoiTrongDanhSach(dsCho, "maDangKy"),
            [maDkB, maDkC]);

        dongHo.UtcNow = BayGio.AddMinutes(10);
        var nguonYc = await ghi.GuiAsync(
            Op.QuayKiemTraNguon, QuayPm + "/kiem-tra-nguon", tk.Nv, new { nguon = "PHIEU_YEU_CAU", maYeuCau = maYc1 }, 200);
        ghi.KhopCo("kiem-tra-nguon PHIEU_YEU_CAU còn giữ chỗ: hopLe", nguonYc, "hopLe", true);
        var nguonHetHang = await ghi.GuiAsync(
            Op.QuayKiemTraNguon,
            QuayPm + "/kiem-tra-nguon",
            tk.Nv,
            new { nguon = "TRUC_TIEP", maSV = SvB, maPhong = P1, dsLoaiVaSoLuong = new[] { new { maLoai = LoaiA, soLuong = 2 } } },
            200);
        ghi.KhopCo("kiem-tra-nguon TRUC_TIEP vượt khả dụng: hopLe", nguonHetHang, "hopLe", false);
        var nguonConHang = await ghi.GuiAsync(
            Op.QuayKiemTraNguon,
            QuayPm + "/kiem-tra-nguon",
            tk.Nv,
            new { nguon = "TRUC_TIEP", maSV = SvB, maPhong = P1, dsLoaiVaSoLuong = new[] { new { maLoai = LoaiB, soLuong = 1 } } },
            200);
        ghi.KhopCo("kiem-tra-nguon TRUC_TIEP còn hàng: hopLe", nguonConHang, "hopLe", true);
        var nguonDangKy = await ghi.GuiAsync(
            Op.QuayKiemTraNguon, QuayPm + "/kiem-tra-nguon", tk.Nv, new { nguon = "DANG_KY_CHO", maDangKy = maDkB }, 200);
        ghi.KhopCo("kiem-tra-nguon DANG_KY_CHO chưa tới lượt: hopLe", nguonDangKy, "hopLe", false);
        await ghi.GuiAsync(
            Op.QuayKiemTraNguon,
            QuayPm + "/kiem-tra-nguon",
            tk.NvKhongPhong,
            new { nguon = "PHIEU_YEU_CAU", maYeuCau = maYc1 },
            403,
            MaLoiPhong);

        await ghi.GuiAsync(
            Op.QuayKiemTraThietBi,
            QuayPm + "/kiem-tra-thiet-bi",
            tk.Nv,
            new { maThietBi = A1, maPhong = P1, maLoai = LoaiA },
            200);
        await ghi.GuiAsync(
            Op.QuayKiemTraThietBi,
            QuayPm + "/kiem-tra-thiet-bi",
            tk.Nv,
            new { maThietBi = B1, maPhong = P1, maLoai = LoaiA },
            422,
            "THIET_BI_SAI_LOAI");
        await ghi.GuiAsync(
            Op.QuayKiemTraThietBi,
            QuayPm + "/kiem-tra-thiet-bi",
            tk.NvKhongPhong,
            new { maThietBi = A1, maPhong = P1, maLoai = LoaiA },
            403,
            MaLoiPhong);

        await ghi.GuiAsync(
            Op.QuayLapPhieu,
            QuayPm,
            tk.Nv,
            new { nguon = "PHIEU_YEU_CAU", maYeuCau = maYc1, dsThietBi = new[] { new { maThietBi = B1, moTa = "Tình trạng tốt" } } },
            422,
            "THIET_BI_SAI_LOAI");
        var lap1 = await ghi.GuiAsync(
            Op.QuayLapPhieu,
            QuayPm,
            tk.Nv,
            new { nguon = "PHIEU_YEU_CAU", maYeuCau = maYc1, dsThietBi = new[] { new { maThietBi = A1, moTa = "Tình trạng tốt" } } },
            201,
            dungNgay: true);
        var maPhieu1 = lap1["maPhieu"].GetString()!;

        await ghi.LayAsync(Op.SvChiTietPhieu, $"/api/v1/sv/phieu-muon/{maPhieu1}", tk.SvA, 200);
        await ghi.LayAsync(Op.SvChiTietPhieu, $"/api/v1/sv/phieu-muon/{maPhieu1}", tk.SvB, 403, MaLoiKhongDuQuyen);
        await ghi.LayAsync(Op.QuayChiTietPhieu, $"{QuayPm}/{maPhieu1}", tk.Nv, 200);
        await ghi.LayAsync(Op.QuayChiTietPhieu, $"{QuayPm}/{maPhieu1}", tk.NvKhongPhong, 403, MaLoiPhong);

        dongHo.UtcNow = BayGio.AddHours(1);
        await ghi.LayAsync(Op.QuayBanGiao, $"/api/v1/quay/thiet-bi/{A1}/ban-giao", tk.Nv, 200);
        await ghi.LayAsync(Op.QuayBanGiao, $"/api/v1/quay/thiet-bi/{A1}/ban-giao", tk.NvKhongPhong, 403, MaLoiPhong);
        await ghi.LayAsync(Op.QuayBanGiao, $"/api/v1/quay/thiet-bi/{B1}/ban-giao", tk.Nv, 422, "THIET_BI_KHONG_THUOC_PHIEU");

        await ghi.GuiAsync(
            Op.QuayGhiKetQua,
            $"{QuayPm}/{maPhieu1}/ket-qua-kiem-tra",
            tk.Nv,
            new { dsKetQua = new[] { new { maThietBi = A1, ketQua = "HU_HONG" } } },
            422,
            "THIEU_MO_TA_HOAC_KHUNG_PHAT");
        await ghi.GuiAsync(
            Op.QuayGhiKetQua,
            $"{QuayPm}/{maPhieu1}/ket-qua-kiem-tra",
            tk.Nv,
            new { dsKetQua = new[] { new { maThietBi = B1, ketQua = "NGUYEN_VEN" } } },
            422,
            "THIET_BI_KHONG_THUOC_PHIEU");
        await ghi.GuiAsync(
            Op.QuayGhiKetQua,
            $"{QuayPm}/{maPhieu1}/ket-qua-kiem-tra",
            tk.Nv,
            new { dsKetQua = new[] { new { maThietBi = A1, ketQua = "NGUYEN_VEN" } } },
            200,
            dungNgay: true);
        await ghi.GuiAsync(
            Op.QuayGhiKetQua,
            $"{QuayPm}/{maPhieu1}/ket-qua-kiem-tra",
            tk.Nv,
            new { dsKetQua = new[] { new { maThietBi = A1, ketQua = "NGUYEN_VEN" } } },
            409,
            MaLoiTrangThai);

        await ghi.LayAsync(Op.SvDsDangKy, SvDk, tk.SvB, 200);
        await ghi.GuiAsync(Op.SvRoi, $"{SvDk}/{maDkB}/roi", tk.SvA, null, 403, MaLoiKhongDuQuyen);
        await ghi.GuiAsync(Op.QuayChuyenLuot, $"{QuayCho}/{maDkC}/chuyen-luot", tk.NvKhongPhong, null, 403, MaLoiPhong);
        await ghi.GuiAsync(Op.QuayChuyenLuot, $"{QuayCho}/{maDkC}/chuyen-luot", tk.Nv, null, 409, MaLoiTrangThai);
        await ghi.GuiAsync(Op.QuayChuyenLuot, $"{QuayCho}/{maDkB}/chuyen-luot", tk.Nv, null, 200, dungNgay: true);
        await ghi.GuiAsync(Op.SvRoi, $"{SvDk}/{maDkC}/roi", tk.SvC, null, 200, dungNgay: true);
        await ghi.GuiAsync(Op.SvRoi, $"{SvDk}/{maDkC}/roi", tk.SvC, null, 409, MaLoiTrangThai);

        dongHo.UtcNow = BayGio.AddHours(2);
        var guiYc3 = await ghi.GuiAsync(Op.SvGuiYeuCau, SvYc, tk.SvA, BodyGui(LoaiA, 1, 2), 201, dungNgay: true);
        var maYc3 = guiYc3["maYeuCau"].GetString()!;
        await ghi.GuiAsync(Op.QuayDuyet, $"{QuayYc}/{maYc3}/duyet", tk.Nv, null, 200, dungNgay: true);
        dongHo.UtcNow = BayGio.AddHours(2).AddMinutes(45);
        await ghi.GuiAsync(
            Op.QuayLapPhieu,
            QuayPm,
            tk.Nv,
            new { nguon = "PHIEU_YEU_CAU", maYeuCau = maYc3, dsThietBi = new[] { new { maThietBi = A1, moTa = "Tình trạng tốt" } } },
            409,
            "GIU_CHO_HET_HAN");

        dongHo.UtcNow = BayGio.AddHours(2).AddMinutes(50);
        var lapTrucTiep = await ghi.GuiAsync(
            Op.QuayLapPhieu,
            QuayPm,
            tk.Nv,
            new
            {
                nguon = "TRUC_TIEP",
                maSV = SvA,
                maPhong = P1,
                dsLoaiVaSoLuong = new[] { new { maLoai = LoaiC, soLuong = 1 } },
                dsThietBi = new[] { new { maThietBi = C1, moTa = "Tình trạng tốt" } }
            },
            201,
            dungNgay: true);
        var maPhieuCuoi = lapTrucTiep["maPhieu"].GetString()!;

        var dsPhieuSv = await ghi.LayAsync(Op.SvDsPhieu, "/api/v1/sv/phieu-muon", tk.SvA, 200);
        ghi.KhopThuTu(
            "sv/phieu-muon: ngayGioMuon giảm dần",
            GhiNhanHopDongHttp.ChuoiTrongDanhSach(dsPhieuSv, "maPhieu"),
            [maPhieuCuoi, maPhieu1]);
        var dsPhieuQuay = await ghi.LayAsync(Op.QuayDsPhieu, $"{QuayPm}?maPhong={P1}", tk.Nv, 200);
        ghi.KhopThuTu(
            "quay/phieu-muon: ngayGioMuon giảm dần",
            GhiNhanHopDongHttp.ChuoiTrongDanhSach(dsPhieuQuay, "maPhieu"),
            [maPhieuCuoi, maPhieu1]);

        dongHo.UtcNow = BayGio.AddDays(32);
        var quaHan = await ghi.LayAsync(Op.QuayQuaHan, $"{QuayPm}/qua-han-30-ngay?maPhong={P1}", tk.Nv, 200);
        if (!GhiNhanHopDongHttp.ChuoiTrongDanhSach(quaHan, "maPhieu").Contains(maPhieuCuoi))
        {
            ghi.GhiLoi($"quay/phieu-muon/qua-han-30-ngay: danh sách phải có phiếu {maPhieuCuoi} sau 32 ngày");
        }
    }

    private void KiemTraBaoPhu(GhiNhanHopDongHttp ghi)
    {
        var luocDo = LuocDoOpenApi.Hien;
        foreach (var khoa in CacThaoTacMuonTra)
        {
            var khaiBao = luocDo.CacMaKhaiBao(khoa);
            var daChay = khaiBao.Where(ma => ghi.DaChay.Contains($"{khoa}|{ma}")).ToList();
            var chuaChay = khaiBao.Where(ma => ma is 400 or 403 or 409 or 422 && !ghi.DaChay.Contains($"{khoa}|{ma}")).ToList();
            output.WriteLine($"{khoa}: đã chạy [{string.Join(", ", daChay)}]; chưa chạy trong 400/403/409/422 [{string.Join(", ", chuaChay)}]");

            if (!daChay.Any(ma => ma is >= 200 and < 300))
            {
                ghi.GhiLoi($"{khoa}: chưa chạy được phản hồi 2xx");
            }

            foreach (var ma in chuaChay.Where(ma => ma is 400 or 409 or 422))
            {
                ghi.GhiLoi($"{khoa}: YAML khai báo {ma} nhưng kịch bản chưa chạy mã này");
            }
        }
    }

    private sealed record BoToken(string SvA, string SvB, string SvC, string Nv, string NvKhongPhong);

    private static class Op
    {
        public const string SvTraCuu = "GET /api/v1/sv/tra-cuu/thiet-bi";
        public const string SvTraCuuChiTiet = "GET /api/v1/sv/tra-cuu/thiet-bi/{maLoai}";
        public const string SvGuiYeuCau = "POST /api/v1/sv/phieu-yeu-cau-muon";
        public const string SvDsYeuCau = "GET /api/v1/sv/phieu-yeu-cau-muon";
        public const string SvChiTietYeuCau = "GET /api/v1/sv/phieu-yeu-cau-muon/{ma}";
        public const string SvDangKyCho = "POST /api/v1/sv/dang-ky-cho";
        public const string SvDsDangKy = "GET /api/v1/sv/dang-ky-cho";
        public const string SvRoi = "POST /api/v1/sv/dang-ky-cho/{ma}/roi";
        public const string SvDsPhieu = "GET /api/v1/sv/phieu-muon";
        public const string SvChiTietPhieu = "GET /api/v1/sv/phieu-muon/{ma}";
        public const string SvDsPhong = "GET /api/v1/sv/phong-thiet-bi";
        public const string SvDsLoai = "GET /api/v1/sv/loai-thiet-bi";
        public const string QuayDsLoai = "GET /api/v1/quay/loai-thiet-bi";
        public const string QuayDsYeuCau = "GET /api/v1/quay/phieu-yeu-cau-muon";
        public const string QuayKiemTraYeuCau = "GET /api/v1/quay/phieu-yeu-cau-muon/{ma}/kiem-tra";
        public const string QuayDuyet = "POST /api/v1/quay/phieu-yeu-cau-muon/{ma}/duyet";
        public const string QuayTuChoi = "POST /api/v1/quay/phieu-yeu-cau-muon/{ma}/tu-choi";
        public const string QuayKiemTraThietBi = "POST /api/v1/quay/phieu-muon/kiem-tra-thiet-bi";
        public const string QuayKiemTraNguon = "POST /api/v1/quay/phieu-muon/kiem-tra-nguon";
        public const string QuayLapPhieu = "POST /api/v1/quay/phieu-muon";
        public const string QuayDsPhieu = "GET /api/v1/quay/phieu-muon";
        public const string QuayQuaHan = "GET /api/v1/quay/phieu-muon/qua-han-30-ngay";
        public const string QuayChiTietPhieu = "GET /api/v1/quay/phieu-muon/{ma}";
        public const string QuayBanGiao = "GET /api/v1/quay/thiet-bi/{maThietBi}/ban-giao";
        public const string QuayGhiKetQua = "POST /api/v1/quay/phieu-muon/{ma}/ket-qua-kiem-tra";
        public const string QuayDsCho = "GET /api/v1/quay/danh-sach-cho";
        public const string QuayChuyenLuot = "POST /api/v1/quay/danh-sach-cho/{ma}/chuyen-luot";
    }
}
