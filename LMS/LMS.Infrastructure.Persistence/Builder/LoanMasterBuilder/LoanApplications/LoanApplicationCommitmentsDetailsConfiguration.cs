using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationCommitmentsDetailsConfiguration : BaseEntityConfiguration<LoanApplicationCommitmentsDetails>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationCommitmentsDetails> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationCommitmentsDetails> builder)
        {
            builder.ToTable("LoanApplicationCommitmentsDetails");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RentBoardAmount)
                   .HasPrecision(12, 2);
            builder.Property(x => x.LivingExpensesAmount)
                   .HasPrecision(12, 2);
            builder.Property(x => x.ReportingCurrency)
                   .HasPrecision(12, 2);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationCommitmentsDetails> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationCommitmentsDetails)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
