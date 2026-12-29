using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuanLyMuonTra.SharedKernel;

namespace QuanLyMuonTra.Modules.ThongBao.Application;

public sealed class TuyChonNgonNguHandler(DbContext db)
{
    private const string SqlLuuSinhVien = """
        INSERT INTO thong_bao.tuy_chon_ngon_ngu (id, ma_sv, ma_nguoi_dung, ngon_ngu)
        VALUES (@id, @maSv, NULL, @ngonNgu)
        ON CONFLICT (ma_sv) DO UPDATE SET ngon_ngu = EXCLUDED.ngon_ngu
        RETURNING ngon_ngu
        """;

    private const string SqlLuuNguoiDung = """
        INSERT INTO thong_bao.tuy_chon_ngon_ngu (id, ma_sv, ma_nguoi_dung, ngon_ngu)
        VALUES (@id, NULL, @maNguoiDung, @ngonNgu)
        ON CONFLICT (ma_nguoi_dung) DO UPDATE SET ngon_ngu = EXCLUDED.ngon_ngu
        RETURNING ngon_ngu
        """;

    public Task<string?> LayCuaSinhVienAsync(string maSv, CancellationToken ct) =>
        db.Database.SqlQuery<string>($"""
            SELECT ngon_ngu AS "Value"
            FROM thong_bao.tuy_chon_ngon_ngu
            WHERE ma_sv = {maSv}
            """)
            .FirstOrDefaultAsync(ct);

    public Task<string?> LayCuaNguoiDungAsync(Guid maNguoiDung, CancellationToken ct) =>
        db.Database.SqlQuery<string>($"""
            SELECT ngon_ngu AS "Value"
            FROM thong_bao.tuy_chon_ngon_ngu
            WHERE ma_nguoi_dung = {maNguoiDung}
            """)
            .FirstOrDefaultAsync(ct);

    public Task<string> LuuCuaSinhVienAsync(string maSv, string ngonNgu, CancellationToken ct)
    {
        KiemTraMaNgonNgu(ngonNgu);
        return ThucThiLuuAsync(SqlLuuSinhVien, "@maSv", maSv, DbType.String, ngonNgu, ct);
    }

    public Task<string> LuuCuaNguoiDungAsync(Guid maNguoiDung, string ngonNgu, CancellationToken ct)
    {
        KiemTraMaNgonNgu(ngonNgu);
        return ThucThiLuuAsync(SqlLuuNguoiDung, "@maNguoiDung", maNguoiDung, DbType.Guid, ngonNgu, ct);
    }

    private async Task<string> ThucThiLuuAsync(
        string sql,
        string tenThamSoChuThe,
        object giaTriChuThe,
        DbType kieuChuThe,
        string ngonNgu,
        CancellationToken ct)
    {
        var ketNoi = db.Database.GetDbConnection();
        var tuMo = ketNoi.State != ConnectionState.Open;
        if (tuMo)
        {
            await db.Database.OpenConnectionAsync(ct);
        }

        try
        {
            await using var lenh = ketNoi.CreateCommand();
            lenh.CommandText = sql;
            lenh.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();

            ThemThamSo(lenh, "@id", Guid.CreateVersion7(), DbType.Guid);
            ThemThamSo(lenh, tenThamSoChuThe, giaTriChuThe, kieuChuThe);
            ThemThamSo(lenh, "@ngonNgu", ngonNgu, DbType.String);

            var ketQua = await lenh.ExecuteScalarAsync(ct);
            return ketQua as string
                ?? throw new InvalidOperationException("Không nhận được giá trị ngôn ngữ sau khi lưu.");
        }
        finally
        {
            if (tuMo)
            {
                await db.Database.CloseConnectionAsync();
            }
        }
    }

    private static void ThemThamSo(IDbCommand lenh, string ten, object giaTri, DbType kieu)
    {
        var thamSo = lenh.CreateParameter();
        thamSo.ParameterName = ten;
        thamSo.DbType = kieu;
        thamSo.Value = giaTri;
        lenh.Parameters.Add(thamSo);
    }

    private static void KiemTraMaNgonNgu(string ngonNgu)
    {
        if (!string.Equals(ngonNgu, NgonNguUngDungExtensions.MaVi, StringComparison.Ordinal)
            && !string.Equals(ngonNgu, NgonNguUngDungExtensions.MaEn, StringComparison.Ordinal))
        {
            throw new ArgumentException("Mã ngôn ngữ phải là vi hoặc en.", nameof(ngonNgu));
        }
    }
}
