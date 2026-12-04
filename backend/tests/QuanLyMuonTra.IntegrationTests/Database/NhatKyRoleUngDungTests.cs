using Npgsql;
using QuanLyMuonTra.IntegrationTests.MuonTra;

namespace QuanLyMuonTra.IntegrationTests.Database;

public sealed class NhatKyRoleUngDungTests
{
    [CanKetNoiTestFact]
    public async Task NFR02_RoleApp_ThemVaDocNhatKy_DuocPhep()
    {
        await using var phien = await PhienRoleApp.MoAsync();

        var ma = await phien.ThemDongAsync();
        var soDong = await phien.DemDongAsync(ma);

        Assert.Equal("app_backend", await phien.LayRoleHienTaiAsync());
        Assert.Equal(1L, soDong);
    }

    [CanKetNoiTestFact]
    public async Task NFR02_RoleApp_UpdateNhatKy_BiTuChoiQuyen()
    {
        await using var phien = await PhienRoleApp.MoAsync();
        var ma = await phien.ThemDongAsync();

        var loi = await Assert.ThrowsAsync<PostgresException>(() => phien.ThucThiAsync(
            "UPDATE nhat_ky.nhat_ky_he_thong SET thao_tac = 'SUA' WHERE ma_nhat_ky = @ma", ma));

        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, loi.SqlState);
    }

    [CanKetNoiTestFact]
    public async Task NFR02_RoleApp_DeleteNhatKy_BiTuChoiQuyen()
    {
        await using var phien = await PhienRoleApp.MoAsync();
        var ma = await phien.ThemDongAsync();

        var loi = await Assert.ThrowsAsync<PostgresException>(() => phien.ThucThiAsync(
            "DELETE FROM nhat_ky.nhat_ky_he_thong WHERE ma_nhat_ky = @ma", ma));

        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, loi.SqlState);
    }

    [CanKetNoiTestFact]
    public async Task NFR02_RoleApp_TruncateNhatKy_BiTuChoiQuyen()
    {
        await using var phien = await PhienRoleApp.MoAsync();
        await phien.ThemDongAsync();

        var loi = await Assert.ThrowsAsync<PostgresException>(() => phien.ThucThiAsync(
            "TRUNCATE nhat_ky.nhat_ky_he_thong", null));

        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, loi.SqlState);
    }

    private sealed class PhienRoleApp : IAsyncDisposable
    {
        private PhienRoleApp(NpgsqlConnection ketNoi, NpgsqlTransaction giaoDich)
        {
            KetNoi = ketNoi;
            GiaoDich = giaoDich;
        }

        public NpgsqlConnection KetNoi { get; }

        public NpgsqlTransaction GiaoDich { get; }

        public static async Task<PhienRoleApp> MoAsync()
        {
            var ketNoi = await KetNoiKiemThu.MoAsync();
            var giaoDich = await ketNoi.BeginTransactionAsync();
            try
            {
                await using var lenh = new NpgsqlCommand("SET LOCAL ROLE app_backend", ketNoi, giaoDich);
                await lenh.ExecuteNonQueryAsync();
            }
            catch (PostgresException loi) when (loi.SqlState == PostgresErrorCodes.InsufficientPrivilege)
            {
                await giaoDich.DisposeAsync();
                await ketNoi.DisposeAsync();
                Assert.Fail("BLOCKED: role của ConnectionStrings:Test không SET ROLE được app_backend. Cấp quyền trên môi trường test (xem K-97) rồi chạy lại.");
            }

            return new PhienRoleApp(ketNoi, giaoDich);
        }

        public async Task<Guid> ThemDongAsync()
        {
            var ma = Guid.NewGuid();
            await ThucThiAsync(
                "INSERT INTO nhat_ky.nhat_ky_he_thong (ma_nhat_ky, thao_tac, doi_tuong) VALUES (@ma, 'KIEM_THU_D22K', 'kiem_thu')",
                ma);

            return ma;
        }

        public async Task<long> DemDongAsync(Guid ma)
        {
            await using var lenh = new NpgsqlCommand(
                "SELECT count(*) FROM nhat_ky.nhat_ky_he_thong WHERE ma_nhat_ky = @ma", KetNoi, GiaoDich);
            lenh.Parameters.AddWithValue("ma", ma);

            return (long)(await lenh.ExecuteScalarAsync())!;
        }

        public async Task<string> LayRoleHienTaiAsync()
        {
            await using var lenh = new NpgsqlCommand("SELECT current_user", KetNoi, GiaoDich);

            return (string)(await lenh.ExecuteScalarAsync())!;
        }

        public async Task ThucThiAsync(string cauLenh, Guid? ma)
        {
            await using var lenh = new NpgsqlCommand(cauLenh, KetNoi, GiaoDich);
            if (ma is not null)
            {
                lenh.Parameters.AddWithValue("ma", ma.Value);
            }

            await lenh.ExecuteNonQueryAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await GiaoDich.RollbackAsync();
            await GiaoDich.DisposeAsync();
            await KetNoi.DisposeAsync();
        }
    }
}

