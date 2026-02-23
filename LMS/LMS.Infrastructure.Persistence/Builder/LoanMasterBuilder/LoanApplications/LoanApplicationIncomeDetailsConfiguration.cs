using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationIncomeDetailsConfiguration : BaseEntityConfiguration<LoanApplicationIncomeDetails>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationIncomeDetails> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationIncomeDetails> builder)
        {
            builder.ToTable("LoanApplicationIncomeDetails");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.SelfSalaryAmount)
                   .HasPrecision(12, 2);
            builder.Property(x => x.SpouseSalaryAmount)
                   .HasPrecision(12, 2);
            builder.Property(x => x.OtherIncomeAmount)
                   .HasPrecision(12, 2);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationIncomeDetails> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationIncomeDetails)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
