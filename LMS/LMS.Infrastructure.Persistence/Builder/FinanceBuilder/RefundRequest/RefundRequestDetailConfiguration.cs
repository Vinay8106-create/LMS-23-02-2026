using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class RefundRequestDetailConfiguration : BaseEntityConfiguration<RefundRequestDetail>
    {
        public override void Configure(EntityTypeBuilder<RefundRequestDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<RefundRequestDetail> builder)
        {
            builder.ToTable("RefundRequestDetail");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CurrencyValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.CreditMemoAmount).HasPrecision(18, 5);
            builder.Property(e => e.ConversionRate).HasPrecision(10, 2);
            builder.Property(e => e.ConversionAmount).HasPrecision(18, 2);
            builder.Property(e => e.AvailableAmount).HasPrecision(18, 2);
            builder.Property(e => e.RefundAmount).HasPrecision(18, 2);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<RefundRequestDetail> builder)
        {

            builder.HasOne(re => re.CreditMemo)
                   .WithOne()
                   .HasPrincipalKey<CreditMemo>(re => new { re.Id })
                   .HasForeignKey<RefundRequestDetail>(x => new { x.CreditMemoId })
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(re => re.RefundRequest)
                   .WithMany(ne => ne.refundRequestDetails)
                   .HasForeignKey(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RefundRequestDetail> builder)
        {
            builder.HasOne(x => x.Currency)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.CurrencyId, x.CurrencyValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);



        }
    }
}

