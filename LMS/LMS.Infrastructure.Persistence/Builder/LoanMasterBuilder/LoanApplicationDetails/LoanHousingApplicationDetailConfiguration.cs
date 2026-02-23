using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanHousingApplicationDetailConfiguration : BaseEntityConfiguration<LoanHousingApplicationDetail>
    {
        public override void Configure(EntityTypeBuilder<LoanHousingApplicationDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanHousingApplicationDetail> builder)
        {
            builder.ToTable("LoanHousingApplicationDetail");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AssistanceTypeValue).HasMaxLength(5);
            builder.Property(x => x.LoanPurposeTypeValue).HasMaxLength(5);
            builder.Property(x => x.PropertyAddress).HasMaxLength(500);
            builder.Property(x => x.LandCost).HasPrecision(18, 2);
            builder.Property(x => x.ConstructionCost).HasPrecision(18, 2);
            builder.Property(x => x.IncidentCost).HasPrecision(18, 2);
            builder.Property(x => x.OtherCost).HasPrecision(18, 2);
            builder.Property(x => x.TotalRequiredCost).HasPrecision(18, 2);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanHousingApplicationDetail> builder)
        {
            builder.HasOne(x => x.Assistance)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.AssistanceTypeId, x.AssistanceTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.LoanPurpose)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LoanPurposeTypeId, x.LoanPurposeTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanHousingApplicationDetail> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanHousingApplicationDetails)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
