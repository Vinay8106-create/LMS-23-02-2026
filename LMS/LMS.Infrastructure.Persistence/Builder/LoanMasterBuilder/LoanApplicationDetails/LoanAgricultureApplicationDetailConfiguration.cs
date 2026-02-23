using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanAgricultureApplicationDetailConfiguration : BaseEntityConfiguration<LoanAgricultureApplicationDetail>
    {
        public override void Configure(EntityTypeBuilder<LoanAgricultureApplicationDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanAgricultureApplicationDetail> builder)
        {
            builder.ToTable("LoanAgricultureApplicationDetail");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.LoanAddress).HasMaxLength(250);
            builder.Property(x => x.AgricultureLandArea).HasPrecision(18, 2);
            builder.Property(x => x.CultivatedCropName).HasMaxLength(100);
            builder.Property(x => x.TotalLandValue).HasPrecision(18, 2);
            builder.Property(x => x.TotalHarvestExpense).HasPrecision(18, 2);
            builder.Property(x => x.MachineryExpense).HasPrecision(18, 2);
            builder.Property(x => x.LabourCost).HasPrecision(18, 2);
            builder.Property(x => x.OtherExpense).HasPrecision(18, 2);
            builder.Property(x => x.OtherExpenseDescription).HasMaxLength(250);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanAgricultureApplicationDetail> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanAgricultureApplicationDetails)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
