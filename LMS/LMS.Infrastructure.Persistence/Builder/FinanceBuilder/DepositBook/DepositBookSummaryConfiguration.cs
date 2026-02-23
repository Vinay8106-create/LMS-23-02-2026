

using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class DepositBookSummaryConfiguration : BaseEntityConfiguration<DepositBookSummary>
    {
        public override void Configure(EntityTypeBuilder<DepositBookSummary> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<DepositBookSummary> builder)
        {
            builder.ToTable("DepositBookSummary");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.ReceiptModeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.ClosingAmount).HasPrecision(18, 2).IsUnicode(false);
            builder.Property(e => e.ComputedAmount).HasPrecision(18, 2).IsUnicode(false);
            builder.Property(e => e.MismatchAmount).HasPrecision(18, 2).IsUnicode(false);
            builder.Property(e => e.OpeningAmount).HasPrecision(18, 2).IsUnicode(false);
            builder.Property(e => e.CollectedByFinance).HasPrecision(18, 2).IsUnicode(false);
            builder.Property(e => e.ChequeReconciled).HasMaxLength(1).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<DepositBookSummary> builder)
        {
            builder.HasOne(re => re.depositBook)
                  .WithMany(ne => ne.depositBookSummaries)
                  .HasForeignKey(fk => fk.DepositBookId)
                  .IsRequired(true)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.depositBookSummaryDenominations)
                  .WithOne(ne => ne.DepositBookSummary)
                  .HasForeignKey(fk => fk.DepositBookSummaryId)
                  .IsRequired(false)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.depositBookChequeDetails)
                  .WithOne(ne => ne.depositBookSummary)
                  .HasForeignKey(fk => fk.DepositBookSummaryId)
                  .IsRequired(true)
                  .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<DepositBookSummary> builder)
        {
            builder.HasOne(x => x.receiptMode).WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ReceiptModeId, x.ReceiptModeValue })
                   .OnDelete(DeleteBehavior.NoAction).IsRequired(false);

            builder.HasOne(x => x.currency).WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.CurrencyId, x.CurrencyValue })
                   .OnDelete(DeleteBehavior.NoAction).IsRequired(false);
        }
    }
}
