using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyMuonTra.Modules.ThongBao.Domain;

namespace QuanLyMuonTra.Modules.ThongBao.Infrastructure;

internal sealed class TuyChonNgonNguConfiguration : IEntityTypeConfiguration<TuyChonNgonNgu>
{
    public void Configure(EntityTypeBuilder<TuyChonNgonNgu> builder)
    {
        builder.ToTable("tuy_chon_ngon_ngu", "thong_bao", table =>
        {
            table.HasCheckConstraint("ck_tcnn_dung_mot_chu_the", "num_nonnulls(ma_sv, ma_nguoi_dung) = 1");
            table.HasCheckConstraint("ck_tcnn_ngon_ngu", "ngon_ngu IN ('vi', 'en')");
        });

        builder.HasKey(x => x.Id).HasName("pk_tuy_chon_ngon_ngu");

        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.MaSv).HasColumnName("ma_sv");
        builder.Property(x => x.MaNguoiDung).HasColumnName("ma_nguoi_dung");
        builder.Property(x => x.NgonNgu).HasColumnName("ngon_ngu");

        builder.HasIndex(x => x.MaSv).IsUnique().HasDatabaseName("uq_tcnn_ma_sv");
        builder.HasIndex(x => x.MaNguoiDung).IsUnique().HasDatabaseName("uq_tcnn_ma_nguoi_dung");
    }
}
