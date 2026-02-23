using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class PenaltyWaiverRequestEmailHistoryConfiguration : BaseEntityConfiguration<PenaltyWaiverRequestEmailHistory>
    {
        public override void Configure(EntityTypeBuilder<PenaltyWaiverRequestEmailHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<PenaltyWaiverRequestEmailHistory> builder)
        {
            builder.ToTable("PenaltyWaiverRequestEmailHistory");

            builder.Property(e => e.PenaltyWaiverRequestId).IsRequired();
            builder.Property(e => e.EmailTrackingId).IsRequired();
            builder.Property(e => e.StatusId).IsRequired();
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false).IsRequired();
            builder.Property(e => e.SentBy).HasMaxLength(45).IsUnicode(false).IsRequired();
            builder.Property(e => e.SentOn).HasColumnType("datetime").IsRequired();
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<PenaltyWaiverRequestEmailHistory> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired();
        }
    }
}
