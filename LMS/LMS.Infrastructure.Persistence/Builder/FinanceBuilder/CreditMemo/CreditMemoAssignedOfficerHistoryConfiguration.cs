
using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CreditMemoAssignedOfficerHistoryConfiguration : BaseEntityConfiguration<CreditMemoAssignedOfficerHistory>
    {
        public override void Configure(EntityTypeBuilder<CreditMemoAssignedOfficerHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<CreditMemoAssignedOfficerHistory> builder)
        {
            builder.ToTable("CreditMemoAssignedOfficerHistory");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.AssignedTo).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.CreditMemoStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.AssignedDate).HasColumnType("datetime");
            builder.Property(e => e.TatInHours).HasPrecision(18, 2);
            builder.Property(e => e.BranchValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.AssignedBy).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<CreditMemoAssignedOfficerHistory> builder)
        {
            builder.HasOne(re => re.CreditMemo)
                   .WithMany(ne => ne.CreditMemoAssignedOfficerHistories)
                   .HasForeignKey(fk => fk.CreditMemoId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<CreditMemoAssignedOfficerHistory> builder)
        {
            builder.HasOne(x => x.CreditMemoStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.CreditMemoStatusId, x.CreditMemoStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Branch)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.BranchId, x.BranchValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.AssignedUser)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.UserLoginId })
                   .HasForeignKey(x => new { x.AssignedBy })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}

