using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationProgressivePaymentConfiguration : BaseEntityConfiguration<LoanApplicationProgressivePayment>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationProgressivePayment> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationProgressivePayment> builder)
        {
            builder.ToTable("LoanApplicationProgressivePayment");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ApprovedAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.PaymentModeValue)
                   .HasMaxLength(5);
            builder.Property(x => x.PayeeName)
                   .HasMaxLength(500);
            builder.Property(x => x.PaymentDescription)
                   .HasMaxLength(500);
            builder.Property(x => x.AccountTypeValue)
                   .HasMaxLength(5);
            builder.Property(x => x.BankCode)
                   .HasMaxLength(20);
            builder.Property(x => x.SwiftCode)
                   .HasMaxLength(20);
            builder.Property(x => x.BankName)
                   .HasMaxLength(250);
            builder.Property(x => x.BankAccountNo)
                   .HasMaxLength(250);
            builder.Property(x => x.CurrencyTypeValue)
                   .HasMaxLength(5);
            builder.Property(x => x.ConversionRate)
                   .HasPrecision(8, 4);
            builder.Property(x => x.ReportingCurrencyAmount)
                   .HasPrecision(18, 2);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicationProgressivePayment> builder)
        {
            builder.HasOne(x => x.PaymentMode)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.PaymentModeId, x.PaymentModeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.AccountType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.AccountTypeId, x.AccountTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.CurrencyType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.CurrencyTypeId, x.CurrencyTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationProgressivePayment> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationProgressivePayments)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(re => re.LoanApplicant)
                   .WithMany(ne => ne.LoanApplicationProgressivePayments)
                   .HasForeignKey(fk => fk.LoanApplicantId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
