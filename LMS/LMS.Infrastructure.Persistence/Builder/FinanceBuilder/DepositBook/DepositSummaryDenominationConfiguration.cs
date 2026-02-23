using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class DepositBookSummaryDenominationConfiguration : BaseEntityConfiguration<DepositBookSummaryDenomination>
    {

        public override void Configure(EntityTypeBuilder<DepositBookSummaryDenomination> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<DepositBookSummaryDenomination> builder)
        {
            builder.ToTable("DepositBookSummaryDenomination");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.TotalAmount).HasPrecision(18, 2);
            builder.Property(e => e.DenominationValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ForClosingAmount).HasMaxLength(50).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<DepositBookSummaryDenomination> builder)
        {
            builder.HasOne(re => re.DepositBookSummary)
                  .WithMany(ne => ne.depositBookSummaryDenominations)
                  .HasForeignKey(fk => fk.DepositBookSummaryId)
                  .IsRequired(false)
                  .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<DepositBookSummaryDenomination> builder)
        {
            builder.HasOne(x => x.denomination).WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.DenominationId, x.DenominationValue })
                   .OnDelete(DeleteBehavior.NoAction).IsRequired(false);
        }
    }
}
