using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class PenaltyWaiverRequestAssignedOfficerConfiguration : BaseEntityConfiguration<PenaltyWaiverRequestAssignedOfficer>
    {
        public override void Configure(EntityTypeBuilder<PenaltyWaiverRequestAssignedOfficer> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<PenaltyWaiverRequestAssignedOfficer> builder)
        {
            builder.ToTable("PenaltyWaiverRequestAssignedOfficer");

            builder.Property(e => e.AssignedTo).HasMaxLength(50).IsUnicode(false).IsRequired();
            builder.Property(e => e.AssignedDate).HasColumnType("datetime").IsRequired(false);
            builder.Property(e => e.AssignedBy).HasMaxLength(50).IsUnicode(false).IsRequired(false);
            builder.Property(e => e.StatusId).IsRequired();
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false).IsRequired();
            builder.Property(e => e.PenaltyWaiverRequestId).IsRequired();
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<PenaltyWaiverRequestAssignedOfficer> builder)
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
