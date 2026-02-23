using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CashCounterStatusHistoryConfiguration : BaseEntityConfiguration<CashCounterStatusHistory>
    {
        public override void Configure(EntityTypeBuilder<CashCounterStatusHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<CashCounterStatusHistory> builder)
        {
            builder.ToTable("CashCounterStatusHistory");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CashCounterStatusValue).HasMaxLength(50).IsUnicode(false);
            builder.Property(x => x.ChangedBy).HasMaxLength(100).IsUnicode(false);
            builder.Property(x => x.ChangedDate).HasColumnType("datetime");
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<CashCounterStatusHistory> builder)
        {
            builder.HasOne(x => x.CashCounter)
                  .WithMany(x => x.CashCounterStatusHistories)
                  .HasForeignKey(x => x.CashCounterId)
                  .OnDelete(DeleteBehavior.Cascade)
                  .IsRequired(true);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<CashCounterStatusHistory> builder)
        {
            builder.HasOne(x => x.CashCounterStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.CashCounterStatusId, x.CashCounterStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.ChangedByUserFullName)
                   .WithMany()
                   .HasPrincipalKey(Usr => new { Usr.UserLoginId })
                   .HasForeignKey(x => new { x.ChangedBy })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
