using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMasterDraftAssignedOfficerConfiguration : BaseEntityConfiguration<LoanMasterDraftAssignedOfficer>
    {
        public override void Configure(EntityTypeBuilder<LoanMasterDraftAssignedOfficer> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanMasterDraftAssignedOfficer> builder)
        {
            builder.HasKey(l => l.Id);
            builder.ToTable("LoanMasterDraftAssignedOfficer");
            builder.Property(l => l.AssignedToTheOfficer).HasMaxLength(50).IsUnicode(true);
            builder.Property(l => l.AssignedByTheOfficer).HasMaxLength(50).IsUnicode(true);
            builder.Property(l => l.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.AssignedDate).HasColumnType("datetime");
            builder.Property(l => l.BranchValue).HasMaxLength(5).IsUnicode(false);


        }
        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanMasterDraftAssignedOfficer> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Branch)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.BranchId, x.BranchValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
        }
        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMasterDraftAssignedOfficer> builder)
        {
            builder.HasOne(re => re.LoanMasterDraft)
                   .WithMany(ne => ne.LoanMasterDraftAssignedOfficers)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
