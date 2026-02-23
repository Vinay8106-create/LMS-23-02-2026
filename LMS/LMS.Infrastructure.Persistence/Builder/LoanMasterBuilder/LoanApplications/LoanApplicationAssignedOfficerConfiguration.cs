using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationAssignedOfficerConfiguration : BaseEntityConfiguration<LoanApplicationAssignedOfficer>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationAssignedOfficer> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationAssignedOfficer> builder)
        {
            builder.ToTable("LoanApplicationAssignedOfficer");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AssignedByOfficer)
                   .HasMaxLength(50);
            builder.Property(x => x.AssignedDate)
                   .HasColumnType("datetime")
                   .IsRequired();
            builder.Property(x => x.StatusValue)
                   .HasMaxLength(5);
            builder.Property(x => x.BranchValue)
                   .HasMaxLength(5);
        }
        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicationAssignedOfficer> builder)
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

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationAssignedOfficer> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationAssignedOfficers)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
