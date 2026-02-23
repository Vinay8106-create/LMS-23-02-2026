
using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class RefundRequestAssignedOfficerHistoryConfiguration : BaseEntityConfiguration<RefundRequestAssignedOfficerHistory>
    {
        public override void Configure(EntityTypeBuilder<RefundRequestAssignedOfficerHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<RefundRequestAssignedOfficerHistory> builder)
        {
            builder.ToTable("RefundRequestAssignedOfficerHistory");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.AssignedTo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.AssignedBy).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.AssignedDate).HasColumnType("datetime");
            builder.Property(e => e.TatInHours).HasPrecision(8, 2);
            builder.Property(e => e.RefundRequestStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.BranchValue).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<RefundRequestAssignedOfficerHistory> builder)
        {

            builder.HasOne(re => re.RefundRequest)
                   .WithMany(ne => ne.refundRequestAssignedOfficerHistories)
                   .HasForeignKey(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RefundRequestAssignedOfficerHistory> builder)
        {
            builder.HasOne(x => x.RefundRequestStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.RefundRequestStatusId, x.RefundRequestStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Branch)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.BranchId, x.BranchValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.AssignedByUser)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.UserLoginId })
                   .HasForeignKey(x => new { x.AssignedBy })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.AssignedToUser)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.UserLoginId })
                   .HasForeignKey(x => new { x.AssignedTo })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
