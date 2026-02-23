using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class DepositBookChequeDetailConfiguration : BaseEntityConfiguration<DepositBookChequeDetail>
    {
        public override void Configure(EntityTypeBuilder<DepositBookChequeDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        public virtual void ConfigureModelProperties(EntityTypeBuilder<DepositBookChequeDetail> builder)
        {
            builder.ToTable("DepositBookChequeDetail");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.ChequeNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.ChequeAmount).HasPrecision(18, 2).IsUnicode(false);
            builder.Property(e => e.IssuedBankName).HasMaxLength(500).IsUnicode(false);
            builder.Property(e => e.LocationValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.BranchCode).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.IsOpeningCheque).HasMaxLength(1).IsUnicode(false);
            builder.Property(e => e.CollectedByFinance).HasMaxLength(1).IsUnicode(false);
            builder.Property(e => e.IssuedDate).HasColumnType("datetime");
        }

        public virtual void ConfigureModelRelationships(EntityTypeBuilder<DepositBookChequeDetail> builder)
        {
            builder.HasOne(re => re.depositBookSummary)
                   .WithMany(ne => ne.depositBookChequeDetails)
                   .HasForeignKey(fk => fk.DepositBookSummaryId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.NoAction);
        }

        public virtual void ConfigureModelDescriptionProperties(EntityTypeBuilder<DepositBookChequeDetail> builder)
        {
            builder.HasOne(x => x.Location)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LocationId, x.LocationValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
