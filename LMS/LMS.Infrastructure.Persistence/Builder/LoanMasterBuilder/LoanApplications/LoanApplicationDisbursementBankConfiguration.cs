using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationDisbursementBankConfiguration : BaseEntityConfiguration<LoanApplicationDisbursementBank>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationDisbursementBank> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationDisbursementBank> builder)
        {
            builder.ToTable("LoanApplicationDisbursementBank");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AccountNo)
                   .HasMaxLength(20);
            builder.Property(x => x.AccountTypeValue)
                   .HasMaxLength(5);
            builder.Property(x => x.NameInBank)
                   .HasMaxLength(100);
            builder.Property(x => x.LoanAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.LoanAmountPercentage)
                   .HasPrecision(5, 2);
            builder.Property(x => x.DisbursedAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.PaymentModeValue)
                   .HasMaxLength(5);
            builder.Property(x => x.LoanPaymentStatusValue)
                   .HasMaxLength(5);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicationDisbursementBank> builder)
        {
            builder.HasOne(x => x.AccountType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.AccountTypeId, x.AccountTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.PaymentMode)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.PaymentModeId, x.PaymentModeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationDisbursementBank> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationDisbursementBanks)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(re => re.LoanApplicant)
                  .WithMany(ne => ne.LoanApplicationDisbursementBanks)
                  .HasForeignKey(fk => fk.LoanApplicantId)
                  .IsRequired()
                  .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
