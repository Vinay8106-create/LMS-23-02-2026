using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class RemittanceConfiguration : BaseEntityConfiguration<Remittance>
    {
        public override void Configure(EntityTypeBuilder<Remittance> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }
        private void ConfigureModelProperties(EntityTypeBuilder<Remittance> builder)
        {
            builder.ToTable("Remittance");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.RemittanceCodeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.CustomerName).HasMaxLength(500).IsUnicode(false);
            builder.Property(e => e.CustomerNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.RemittanceStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.AllocationStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.RemittanceAmount).HasPrecision(18, 2);
            builder.Property(e => e.RemittanceCurrencyValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ConversionRate).HasPrecision(12, 8);
            builder.Property(e => e.ConversionAmount).HasPrecision(18, 2);
            builder.Property(e => e.ConversionDate).HasColumnType("date");
        }
        private void ConfigureModelRelationships(EntityTypeBuilder<Remittance> builder)
        {
            builder.HasOne(re => re.Receipt)
                   .WithMany(ne => ne.Remittances)
                   .HasForeignKey(fk => fk.ReceiptId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);

            //builder.HasOne(re => re.LoanApplicant)
            //       .WithMany(ne => ne.Remittances)
            //       .HasForeignKey(fk => fk.ReceiptId)
            //       .IsRequired(true)
            //       .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(cm => cm.CreditMemo).WithOne(r => r.Remittance).HasForeignKey<CreditMemo>(cm => cm.RemittanceId).IsRequired().OnDelete(DeleteBehavior.NoAction);
        }
        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<Remittance> builder)
        {
            builder.HasOne(x => x.RemittanceCode)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.RemittanceCodeId, x.RemittanceCodeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.AllocationStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.AllocationStatusId, x.AllocationStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.RemittanceCurrency)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.RemittanceCurrencyId, x.RemittanceCurrencyValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.RemittanceStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.RemittanceStatusId, x.RemittanceStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

        }
    }
}
