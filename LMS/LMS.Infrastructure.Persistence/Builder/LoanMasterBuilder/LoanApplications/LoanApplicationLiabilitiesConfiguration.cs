using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationLiabilitiesConfiguration : BaseEntityConfiguration<LoanApplicationLiabilities>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationLiabilities> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationLiabilities> builder)
        {
            builder.ToTable("LoanApplicationLiabilities");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.OtherBankMortgagesLoanAmount)
                   .HasPrecision(12, 2);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationLiabilities> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationLiabilities)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
