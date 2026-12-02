using Microsoft.Extensions.Configuration;
using QuanLyMuonTra.IntegrationTests.Database;

namespace QuanLyMuonTra.IntegrationTests.ThongBao;

public sealed record CauHinhEmailThat(string ApiKey, string NguoiGui, string NguoiNhan)
{
    public static CauHinhEmailThat? Doc()
    {
        var cauHinh = new ConfigurationBuilder()
            .AddUserSecrets(typeof(CauHinhEmailThat).Assembly)
            .AddEnvironmentVariables()
            .Build();
        var apiKey = cauHinh["EmailThat:ApiKey"];
        var nguoiGui = cauHinh["EmailThat:From"];
        var nguoiNhan = cauHinh["EmailThat:NguoiNhan"];
        if (string.IsNullOrWhiteSpace(apiKey)
            || string.IsNullOrWhiteSpace(nguoiGui)
            || string.IsNullOrWhiteSpace(nguoiNhan))
        {
            return null;
        }

        return new CauHinhEmailThat(apiKey, nguoiGui, nguoiNhan);
    }
}

public sealed class CoEmailThatFactAttribute : FactAttribute
{
    public CoEmailThatFactAttribute()
    {
        if (CauHinhEmailThat.Doc() is null)
        {
            Skip = "Chưa cấu hình EmailThat:ApiKey, EmailThat:From, EmailThat:NguoiNhan.";
            return;
        }

        try
        {
            _ = KetNoiKiemThu.LayChuoiKetNoi();
        }
        catch (Exception)
        {
            Skip = "Chưa cấu hình ConnectionStrings:Test.";
        }
    }
}

