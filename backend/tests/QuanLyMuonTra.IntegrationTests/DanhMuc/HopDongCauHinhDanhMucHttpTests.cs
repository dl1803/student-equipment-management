using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using QuanLyMuonTra.IntegrationTests.MuonTra;
using QuanLyMuonTra.IntegrationTests.TaiKhoan;

namespace QuanLyMuonTra.IntegrationTests.DanhMuc;

public sealed class HopDongCauHinhDanhMucHttpTests : NhanVienQuanTriTestBase
{
    private const string DuongDanPhong = "/api/v1/quan-tri/phong-thiet-bi";
    private const string DuongDanLoai = "/api/v1/quan-tri/loai-thiet-bi";
    private const string DuongDanThamSo = "/api/v1/quan-tri/cau-hinh/tham-so";

    private static readonly string[] KhoaThamSo =
    [
        "soNgayKhoa",
        "thoiGianGiuChoPhut",
        "anHanPhut",
        "soGioGiaHanToiDa",
        "nguongViPham",
        "soLanDangNhapSaiToiDa",
        "gioMoCua",
        "gioDongCua"
    ];

    [CanKetNoiTestFact]
    public async Task UC12_TaoPhongVaLoai_ThieuTruongBatBuoc_Tra400ProblemJsonKemLoiTheoTruongCamelCase()
    {
        var phanHoiPhong = await GuiAsync(HttpMethod.Post, DuongDanPhong, TokenQuanTri, new { });
        await KiemTra400Async(phanHoiPhong, "tenPhong", "coSo");

        var phanHoiLoai = await GuiAsync(HttpMethod.Post, DuongDanLoai, TokenQuanTri, new { phiTreMoiNgay = 0 });
        await KiemTra400Async(phanHoiLoai, "tenLoai", "chuKyBaoTri");
    }

    [CanKetNoiTestFact]
    public async Task UC13_LayThamSo_DungKhoaCamelCaseThuTuVaKieuTheoOpenApi()
    {
        var phanHoi = await GuiAsync(HttpMethod.Get, DuongDanThamSo, TokenQuanTri);

        Assert.Equal(HttpStatusCode.OK, phanHoi.StatusCode);
        Assert.Equal("application/json", phanHoi.Content.Headers.ContentType?.MediaType);
        var json = await DocJsonAsync(phanHoi);
        Assert.Equal(KhoaThamSo, json.EnumerateObject().Select(p => p.Name).ToArray());

        foreach (var khoa in KhoaThamSo.Take(6))
        {
            Assert.Equal(JsonValueKind.Number, json.GetProperty(khoa).ValueKind);
        }

        foreach (var khoa in KhoaThamSo.Skip(6))
        {
            var giaTri = json.GetProperty(khoa);
            Assert.True(giaTri.ValueKind is JsonValueKind.Null or JsonValueKind.String);
            if (giaTri.ValueKind == JsonValueKind.String)
            {
                Assert.Matches(@"^([01][0-9]|2[0-3]):[0-5][0-9](:[0-5][0-9])?$", giaTri.GetString()!);
            }
        }
    }

    [CanKetNoiTestFact]
    public async Task UC13_CapNhatThamSo_GioMoSauGioDong_Tra422ProblemJsonVaKhongDoiDuLieu()
    {
        var truoc = await DocThamSoAsync();
        var yeuCau = new
        {
            soNgayKhoa = truoc.GetProperty("soNgayKhoa").GetInt32(),
            thoiGianGiuChoPhut = truoc.GetProperty("thoiGianGiuChoPhut").GetInt32(),
            anHanPhut = truoc.GetProperty("anHanPhut").GetInt32(),
            soGioGiaHanToiDa = truoc.GetProperty("soGioGiaHanToiDa").GetInt32(),
            nguongViPham = truoc.GetProperty("nguongViPham").GetInt32(),
            soLanDangNhapSaiToiDa = truoc.GetProperty("soLanDangNhapSaiToiDa").GetInt32(),
            gioMoCua = "17:00:00",
            gioDongCua = "07:30:00"
        };

        var phanHoi = await GuiAsync(HttpMethod.Put, DuongDanThamSo, TokenQuanTri, yeuCau);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, phanHoi.StatusCode);
        Assert.Equal("application/problem+json", phanHoi.Content.Headers.ContentType?.MediaType);
        var loi = await DocJsonAsync(phanHoi);
        Assert.Equal("GIA_TRI_CAU_HINH_KHONG_HOP_LE", loi.GetProperty("maLoi").GetString());
        Assert.Equal(422, loi.GetProperty("status").GetInt32());

        var sau = await DocThamSoAsync();
        Assert.Equal(truoc.GetRawText(), sau.GetRawText());
    }

    [CanKetNoiTestFact]
    public async Task UC12_TaoLoai_BodyThieuTruongJsonRequired_MoiTruongProduction_VanTra400ProblemJson()
    {
        using var nhaMay = Factory.WithWebHostBuilder(builder => builder.UseEnvironment("Production"));
        using var khach = nhaMay.CreateClient();
        using var yeuCau = new HttpRequestMessage(HttpMethod.Post, DuongDanLoai);
        yeuCau.Headers.Authorization = new AuthenticationHeaderValue("Bearer", TokenQuanTri);
        yeuCau.Content = new StringContent("{}", Encoding.UTF8, "application/json");

        var phanHoi = await khach.SendAsync(yeuCau);

        Assert.Equal(HttpStatusCode.BadRequest, phanHoi.StatusCode);
        Assert.Equal("application/problem+json", phanHoi.Content.Headers.ContentType?.MediaType);
        var json = await DocJsonAsync(phanHoi);
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", json.GetProperty("maLoi").GetString());
    }

    [CanKetNoiTestFact]
    public async Task UC12_TaoLoai_ContentTypeKhongHoTro_MoiTruongProduction_GiuNguyen415()
    {
        using var nhaMay = Factory.WithWebHostBuilder(builder => builder.UseEnvironment("Production"));
        using var khach = nhaMay.CreateClient();
        using var yeuCau = new HttpRequestMessage(HttpMethod.Post, DuongDanLoai);
        yeuCau.Headers.Authorization = new AuthenticationHeaderValue("Bearer", TokenQuanTri);
        yeuCau.Content = new StringContent("{}", Encoding.UTF8, "text/plain");

        var phanHoi = await khach.SendAsync(yeuCau);

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, phanHoi.StatusCode);
    }

    private static async Task KiemTra400Async(HttpResponseMessage phanHoi, params string[] truongLoiMongDoi)
    {
        Assert.Equal(HttpStatusCode.BadRequest, phanHoi.StatusCode);
        Assert.Equal("application/problem+json", phanHoi.Content.Headers.ContentType?.MediaType);
        var json = await DocJsonAsync(phanHoi);
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", json.GetProperty("maLoi").GetString());
        Assert.Equal(400, json.GetProperty("status").GetInt32());
        var cacTruongLoi = json.GetProperty("errors").EnumerateObject().Select(p => p.Name).ToList();
        foreach (var truong in truongLoiMongDoi)
        {
            Assert.Contains(truong, cacTruongLoi);
        }
    }

    private async Task<JsonElement> DocThamSoAsync()
    {
        var phanHoi = await GuiAsync(HttpMethod.Get, DuongDanThamSo, TokenQuanTri);
        Assert.Equal(HttpStatusCode.OK, phanHoi.StatusCode);
        return await DocJsonAsync(phanHoi);
    }
}
