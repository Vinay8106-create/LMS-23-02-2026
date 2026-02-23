using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class RefundRequestPaymentBankConfiguration : BaseEntityConfiguration<RefundRequestPaymentBank>
    {
        public override void Configure(EntityTypeBuilder<RefundRequestPaymentBank> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<RefundRequestPaymentBank> builder)
        {
            builder.ToTable("RefundRequestPaymentBank");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.RefundAmount).HasPrecision(18, 2);
            builder.Property(e => e.CheckNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.PaymentModeValue).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<RefundRequestPaymentBank> builder)
        {
            builder.HasOne(re => re.RefundRequestPayment)
                   .WithMany(ne => ne.RefundRequestPaymentBanks)
                   .HasForeignKey(fk => fk.RefundRequestPaymentId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RefundRequestPaymentBank> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.PaymentMode)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.PaymentModeId, x.PaymentModeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);


        }
    }
}

