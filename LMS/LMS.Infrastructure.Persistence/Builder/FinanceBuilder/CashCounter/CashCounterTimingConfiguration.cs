using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CashCounterTimingConfiguration : BaseEntityConfiguration<CashCounterTiming>
    {
        public override void Configure(EntityTypeBuilder<CashCounterTiming> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<CashCounterTiming> builder)
        {
            builder.ToTable("CashCounterTiming");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DayValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(x => x.StartTime).HasColumnType("datetime");
            builder.Property(x => x.EndTime).HasColumnType("datetime");
            builder.Property(x => x.BreakStartTime).HasColumnType("datetime");
            builder.Property(x => x.BreakEndTime).HasColumnType("datetime");
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<CashCounterTiming> builder)
        {
            builder.HasOne(x => x.CashCounter)
                   .WithMany(x => x.CashCounterTimings)
                   .HasForeignKey(x => x.CashCounterId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .IsRequired(true);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<CashCounterTiming> builder)
        {
            builder.HasOne(x => x.Day)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.DayId, x.DayValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
