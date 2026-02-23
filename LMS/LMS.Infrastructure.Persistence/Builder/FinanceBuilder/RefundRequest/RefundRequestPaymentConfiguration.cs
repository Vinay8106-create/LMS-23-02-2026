using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class RefundRequestPaymentConfiguration : BaseEntityConfiguration<RefundRequestPayment>
    {
        public override void Configure(EntityTypeBuilder<RefundRequestPayment> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<RefundRequestPayment> builder)
        {
            builder.ToTable("RefundRequestPayment");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.RefundAmount).HasPrecision(18, 2);
            builder.Property(e => e.PaymentStatusValue).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<RefundRequestPayment> builder)
        {

            builder.HasOne(re => re.RefundRequest)
                   .WithOne(ne => ne.refundRequestPayment)
                   .HasForeignKey<RefundRequestPayment>(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.RefundRequestPaymentBanks)
                   .WithOne(ne => ne.RefundRequestPayment)
                   .HasForeignKey(fk => fk.RefundRequestPaymentId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RefundRequestPayment> builder)
        {
            builder.HasOne(x => x.PaymentStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.PaymentStatusId, x.PaymentStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}

