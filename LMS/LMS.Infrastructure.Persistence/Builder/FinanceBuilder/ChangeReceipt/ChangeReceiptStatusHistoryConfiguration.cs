using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class ChangeReceiptStatusHistoryConfiguration : BaseEntityConfiguration<ChangeReceiptStatusHistory>
    {
        public override void Configure(EntityTypeBuilder<ChangeReceiptStatusHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<ChangeReceiptStatusHistory> builder)
        {
            builder.ToTable("ChangeReceiptStatusHistory");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ChangedBy).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.ChangedDate).HasColumnType("datetime");
            builder.Property(e => e.TatInHours).HasPrecision(8, 2);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<ChangeReceiptStatusHistory> builder)
        {
            builder.HasOne(h => h.ChangeReceipt)
                   .WithMany(r => r.ChangeReceiptStatusHistories)
                   .HasForeignKey(h => h.ChangeReceiptId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<ChangeReceiptStatusHistory> builder)
        {
            builder.HasOne(h => h.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(h => new { h.StatusId, h.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
