using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanBusinessApplicationDetailConfiguration : BaseEntityConfiguration<LoanBusinessApplicationDetail>
    {
        public override void Configure(EntityTypeBuilder<LoanBusinessApplicationDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanBusinessApplicationDetail> builder)
        {
            builder.ToTable("LoanBusinessApplicationDetail");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.BusinessTypeValue).HasMaxLength(5);
            builder.Property(x => x.DevelopmentCost).HasPrecision(18, 2);
            builder.Property(x => x.InfrastructureCost).HasPrecision(18, 2);
            builder.Property(x => x.TravelExpense).HasPrecision(18, 2);
            builder.Property(x => x.OtherExpense).HasPrecision(18, 2);
            builder.Property(x => x.OtherExpenseDescription).HasMaxLength(250);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanBusinessApplicationDetail> builder)
        {
            builder.HasOne(x => x.Business)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.BusinessTypeId, x.BusinessTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Purpose)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.PurposeTypeId, x.PurposeTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanBusinessApplicationDetail> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanBusinessApplicationDetails)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
