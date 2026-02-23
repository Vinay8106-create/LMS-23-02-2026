using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanEligibilityCheckConfiguration : BaseEntityConfiguration<LoanEligibilityCheck>
    {
        public override void Configure(EntityTypeBuilder<LoanEligibilityCheck> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanEligibilityCheck> builder)
        {
            builder.ToTable("LoanEligibilityCheck");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.LoanAmount)
                   .HasPrecision(20, 2);
            builder.Property(x => x.PrimaryIncome)
                   .HasPrecision(20, 2);
            builder.Property(x => x.SecondaryIncome)
                   .HasPrecision(20, 2);
            builder.Property(x => x.OtherIncome)
                   .HasPrecision(20, 2);
            builder.Property(x => x.Groceries)
                   .HasPrecision(20, 2);
            builder.Property(x => x.Rent)
                   .HasPrecision(20, 2);
            builder.Property(x => x.Electricity)
                   .HasPrecision(20, 2);
            builder.Property(x => x.Telephone)
                   .HasPrecision(20, 2);
            builder.Property(x => x.Water)
                   .HasPrecision(20, 2);
            builder.Property(x => x.HouseKeeping)
                   .HasPrecision(20, 2);
            builder.Property(x => x.SchoolFees)
                   .HasPrecision(20, 2);
            builder.Property(x => x.Travelling)
                   .HasPrecision(20, 2);
            builder.Property(x => x.Entertainment)
                   .HasPrecision(20, 2);
            builder.Property(x => x.Internet)
                   .HasPrecision(20, 2);
            builder.Property(x => x.Donation)
                   .HasPrecision(20, 2);
            builder.Property(x => x.ForCourts)
                   .HasPrecision(20, 2);
            builder.Property(x => x.CarpenterFinance)
                   .HasPrecision(20, 2);
            builder.Property(x => x.OtherHirePurchases)
                   .HasPrecision(20, 2);
            builder.Property(x => x.LifeInsurance)
                   .HasPrecision(20, 2);
            builder.Property(x => x.VehicleInsurance)
                   .HasPrecision(20, 2);
            builder.Property(x => x.PropertyInsurance)
                   .HasPrecision(20, 2);
            builder.Property(x => x.CreditCard)
                   .HasPrecision(20, 2);
            builder.Property(x => x.OtherLoan)
                   .HasPrecision(20, 2);
            builder.Property(x => x.SurplusAmount)
                   .HasPrecision(20, 2);
            builder.Property(x => x.MonthlyEMI)
                   .HasPrecision(20, 2);
            builder.Property(x => x.IsEligible)
                   .HasMaxLength(1);
            builder.Property(x => x.IsApplied)
                    .HasMaxLength(1);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanEligibilityCheck> builder)
        {
            builder.HasOne(re => re.LoanEligibilityCustomer)
                   .WithMany(ne => ne.LoanEligibilityChecks)
                   .HasForeignKey(fk => fk.LoanEligibilityCustomerId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(re => re.LoanMaster)
                   .WithMany(ne => ne.LoanEligibilityChecks)
                   .HasForeignKey(fk => fk.LoanMasterId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
