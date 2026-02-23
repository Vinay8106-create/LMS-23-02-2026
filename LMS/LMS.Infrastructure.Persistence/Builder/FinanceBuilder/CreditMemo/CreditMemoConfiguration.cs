using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CreditMemoConfiguration : BaseEntityConfiguration<CreditMemo>
    {
        public override void Configure(EntityTypeBuilder<CreditMemo> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<CreditMemo> builder)
        {
            builder.ToTable("CreditMemo");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CreditMemoRefNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.RemittanceDate).HasColumnType("date");
            builder.Property(e => e.CreditMemoDate).HasColumnType("date");
            builder.Property(e => e.CreditMemoAmount).HasPrecision(18, 2);
            builder.Property(e => e.RemittanceAmount).HasPrecision(18, 2);
            builder.Property(e => e.AvailableAmount).HasPrecision(18, 2);
            builder.Property(e => e.CurrencyValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.CreditMemoStatusValue).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<CreditMemo> builder)
        {
            builder.HasOne(cm => cm.Remittance)
                   .WithOne(r => r.CreditMemo)
                   .HasForeignKey<CreditMemo>(cm => cm.RemittanceId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(re => re.CreditMemoAssignedOfficerHistories)
                   .WithOne(ne => ne.CreditMemo)
                   .HasForeignKey(fk => fk.CreditMemoId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.CreditMemoEmailHistories)
                   .WithOne(ne => ne.CreditMemo)
                   .HasForeignKey(fk => fk.CreditMemoId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.CreditMemoStatusHistories)
                   .WithOne(ne => ne.CreditMemo)
                   .HasForeignKey(fk => fk.CreditMemoId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.CreditMemoNotes)
                   .WithOne(ne => ne.CreditMemo)
                   .HasForeignKey(fk => fk.CreditMemoId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<CreditMemo> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.CreditMemoStatusId, x.CreditMemoStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Currency)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.CurrencyId, x.CurrencyValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

        }
    }
}
