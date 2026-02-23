using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class TaxConfiguration : BaseEntityConfiguration<Tax>
    {
        public override void Configure(EntityTypeBuilder<Tax> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<Tax> builder)
        {
            builder.ToTable("Tax");
            builder.Property(e => e.TaxCodeValue).HasMaxLength(5).IsUnicode(false).IsRequired();
            builder.Property(e => e.TaxName).HasMaxLength(250).IsUnicode(false).IsRequired();
            builder.Property(e => e.EffectiveDate).HasColumnType("date").IsRequired();
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false).IsRequired();
            builder.Property(e => e.TaxPercentage).HasPrecision(12, 2).IsRequired();

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<Tax> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(true);

            builder.HasOne(x => x.TaxCode)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.TaxCodeId, x.TaxCodeValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(true);
        }

    }
}
