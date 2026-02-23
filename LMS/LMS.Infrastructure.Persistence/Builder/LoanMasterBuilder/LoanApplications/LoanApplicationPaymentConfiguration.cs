using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationPaymentConfiguration : BaseEntityConfiguration<LoanApplicationPayment>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationPayment> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationPayment> builder)
        {
            builder.ToTable("LoanApplicationPayment");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ApprovedAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.DisbursedAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.TransferRefNo)
                   .HasMaxLength(20);
            builder.Property(x => x.PaymentModeValue)
                   .HasMaxLength(5);
            builder.Property(x => x.ChequeNo)
                   .HasMaxLength(20);
            builder.Property(x => x.PaymentDate)
                   .HasColumnType("datetime")
                   .IsRequired(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicationPayment> builder)
        {
            builder.HasOne(x => x.PaymentMode)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.PaymentModeId, x.PaymentModeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationPayment> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationPayments)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
