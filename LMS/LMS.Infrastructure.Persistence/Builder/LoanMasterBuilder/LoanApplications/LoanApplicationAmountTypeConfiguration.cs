using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationAmountTypeConfiguration : BaseEntityConfiguration<LoanApplicationAmountType>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationAmountType> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationAmountType> builder)
        {
            builder.ToTable("LoanApplicationAmountType");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.LoanAmountTypeRefValue)
                   .HasMaxLength(5);
            builder.Property(x => x.InterestRate)
                   .HasPrecision(5, 2);
            builder.Property(x => x.LoanAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.ExistingLoanAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.TotalLoanAmount)
                   .HasPrecision(18, 2);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicationAmountType> builder)
        {
            builder.HasOne(x => x.LoanAmountTypeRef)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LoanAmountTypeRefId, x.LoanAmountTypeRefValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationAmountType> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationAmountTypes)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
