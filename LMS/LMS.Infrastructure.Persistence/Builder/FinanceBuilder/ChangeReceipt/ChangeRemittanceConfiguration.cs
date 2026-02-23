using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class ChangeRemittanceConfiguration : BaseEntityConfiguration<ChangeRemittance>
    {
        public override void Configure(EntityTypeBuilder<ChangeRemittance> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<ChangeRemittance> builder)
        {
            builder.ToTable("ChangeRemittance");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.RemittanceCodeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.CustomerName).HasMaxLength(500).IsUnicode(false);
            builder.Property(e => e.CustomerNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.RemittanceStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.AllocationStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.RemittanceCurrencyValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.BouncedChequeNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.RemittanceAmount).HasPrecision(18, 2);
            builder.Property(e => e.ConversionRate).HasPrecision(5, 2);
            builder.Property(e => e.ConversionAmount).HasPrecision(18, 2);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<ChangeRemittance> builder)
        {
            builder.HasOne(r => r.ChangeReceipt)
                   .WithMany(c => c.ChangeRemittances)
                   .HasForeignKey(r => r.ChangeReceiptId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<ChangeRemittance> builder)
        {
            builder.HasOne(r => r.RemittanceCode)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(r => new { r.RemittanceCodeId, r.RemittanceCodeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(r => r.RemittanceStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(r => new { r.RemittanceStatusId, r.RemittanceStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(r => r.AllocationStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(r => new { r.AllocationStatusId, r.AllocationStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(r => r.RemittanceCurrency)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(r => new { r.RemittanceCurrencyId, r.RemittanceCurrencyValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

        }
    }
}
