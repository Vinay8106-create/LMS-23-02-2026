using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CashCounterAssignedOfficerHistoryConfiguration : BaseEntityConfiguration<CashCounterAssignedOfficerHistory>
    {
        public override void Configure(EntityTypeBuilder<CashCounterAssignedOfficerHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureRelationships(builder);
            ConfigureDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<CashCounterAssignedOfficerHistory> builder)
        {
            builder.ToTable("CashCounterAssignedOfficerHistory");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AssignedOfficer).HasMaxLength(50).IsUnicode(false);
            builder.Property(x => x.AssignedBy).HasMaxLength(50).IsUnicode(false);
            builder.Property(x => x.AssignedDate).HasColumnType("datetime");
            builder.Property(x => x.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(x => x.BranchValue).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureRelationships(EntityTypeBuilder<CashCounterAssignedOfficerHistory> builder)
        {
            builder.HasOne(x => x.CashCounter)
                   .WithMany(x => x.CashCounterAssignedOfficerHistories)
                   .HasForeignKey(x => x.CashCounterId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .IsRequired(true);
        }

        private void ConfigureDescriptionProperties(EntityTypeBuilder<CashCounterAssignedOfficerHistory> builder)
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

            builder.HasOne(x => x.AssignedByUser)
                   .WithMany()
                   .HasPrincipalKey(Usr => new { Usr.UserLoginId })
                   .HasForeignKey(x => new { x.AssignedBy })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.AssignedOfficerUser)
                   .WithMany()
                   .HasPrincipalKey(Usr => new { Usr.UserLoginId })
                   .HasForeignKey(x => new { x.AssignedOfficer })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
