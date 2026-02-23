using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CashCounterConfiguration : BaseEntityConfiguration<CashCounter>
    {
        public override void Configure(EntityTypeBuilder<CashCounter> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<CashCounter> builder)
        {
            builder.ToTable("CashCounter");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CashCounterName).HasMaxLength(500).IsUnicode(false);
            builder.Property(x => x.CashCounterNo).HasMaxLength(5).IsUnicode(false);
            builder.Property(x => x.CashCounterRefNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(x => x.BranchValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(x => x.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(x => x.EffectiveDate).HasColumnType("datetime");
            builder.Property(x => x.CashCounterCode).HasMaxLength(5).IsUnicode(false);
            builder.Property(x => x.LastReceiptNo).HasMaxLength(30).IsUnicode(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<CashCounter> builder)
        {
            builder.HasOne(x => x.Branch)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.BranchId, x.BranchValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
