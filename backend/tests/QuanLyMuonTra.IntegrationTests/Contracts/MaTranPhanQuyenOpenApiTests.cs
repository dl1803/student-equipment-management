using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit.Abstractions;

namespace QuanLyMuonTra.IntegrationTests.Contracts;

public class MaTranPhanQuyenOpenApiTests(ITestOutputHelper output)
{
    [Fact]
    public void NFR01_ChinhSachTrenEndpointKhopOpenApi_ThaoTacChuaCaiGhiBlocked()
    {
        var openApi = MaTranPhanQuyen.DocOpenApi();
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:Default", "Host=localhost;Database=khong-dung;Username=khong-dung;Password=khong-dung");
            builder.UseSetting("Jwt:Secret", "khoa-kiem-thu-khong-phai-bi-mat-0123456789");
            builder.UseSetting("Jwt:Issuer", "kiem-thu");
            builder.UseSetting("Jwt:Audience", "kiem-thu");
        });
        var daCai = MaTranPhanQuyen.LayChinhSachDaCai(factory.Services);

        var lech = new List<string>();
        var soDaCai = 0;
        var stt = 0;
        foreach (var thaoTac in openApi)
        {
            stt++;
            var nhan = thaoTac.ChinhSach ?? "CONG_KHAI";
            if (!daCai.TryGetValue(thaoTac.Khoa, out var dsChinhSach))
            {
                output.WriteLine($"MATRAN|{stt}|{thaoTac.Khoa}|{nhan}|CHUA_CAI|BLOCKED");
                continue;
            }

            soDaCai++;
            var mongDoi = thaoTac.ChinhSach is null ? Array.Empty<string>() : new[] { thaoTac.ChinhSach };
            var khop = dsChinhSach.SequenceEqual(mongDoi);
            output.WriteLine($"MATRAN|{stt}|{thaoTac.Khoa}|{nhan}|DA_CAI|{(khop ? "KHOP" : "LECH:" + string.Join(",", dsChinhSach))}");
            if (!khop)
            {
                lech.Add($"{thaoTac.Khoa}: OpenAPI={nhan}, mã=[{string.Join(",", dsChinhSach)}]");
            }
        }

        output.WriteLine($"MATRAN|TONG|{openApi.Count} thao tác; đã cài {soDaCai}; chưa cài {openApi.Count - soDaCai}");
        Assert.Empty(lech);
    }
}

