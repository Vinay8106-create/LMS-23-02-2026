using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationCollateralConfiguration : BaseEntityConfiguration<LoanApplicationCollateral>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationCollateral> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationCollateral> builder)
        {
            builder.ToTable("LoanApplicationCollateral");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AvailableInvestmentAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.PromisedInvestmentAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.AvailableMedisaveAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.PromisedMedisaveAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.InvestmentCollateralAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.MedisaveCollateralAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.RetirementCollateralAmount)
                  .HasPrecision(18, 2);
            builder.Property(x => x.CollateralStartDate)
                   .HasColumnType("datetime")
                   .IsRequired();
            builder.Property(x => x.CollateralEndDate)
                   .HasColumnType("datetime")
                   .IsRequired();
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationCollateral> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationCollaterals)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
