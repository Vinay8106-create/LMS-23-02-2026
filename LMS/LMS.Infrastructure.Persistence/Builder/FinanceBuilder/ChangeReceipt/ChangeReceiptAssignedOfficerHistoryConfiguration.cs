using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class ChangeReceiptAssignedOfficerHistoryConfiguration : BaseEntityConfiguration<ChangeReceiptAssignedOfficerHistory>
    {
        public override void Configure(EntityTypeBuilder<ChangeReceiptAssignedOfficerHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<ChangeReceiptAssignedOfficerHistory> builder)
        {
            builder.ToTable("ChangeReceiptAssignedOfficerHistory");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.AssignedTo).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.AssignedBy).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.AssignedDate).HasColumnType("datetime");
            builder.Property(e => e.BranchValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.TatInHours).HasPrecision(8, 2);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<ChangeReceiptAssignedOfficerHistory> builder)
        {
            builder.HasOne(e => e.ChangeReceipt)
                   .WithMany(p => p.ChangeReceiptAssignedOfficerHistories)
                   .HasForeignKey(e => e.ChangeReceiptId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<ChangeReceiptAssignedOfficerHistory> builder)
        {
            builder.HasOne(e => e.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(e => new { e.StatusId, e.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(e => e.Branch)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(e => new { e.BranchId, e.BranchValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
