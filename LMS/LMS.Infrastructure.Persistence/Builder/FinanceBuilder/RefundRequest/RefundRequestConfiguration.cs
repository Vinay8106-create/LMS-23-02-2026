using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace LMS.Persistence
{
    public class RefundRequestConfiguration : BaseEntityConfiguration<RefundRequest>
    {
        public override void Configure(EntityTypeBuilder<RefundRequest> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<RefundRequest> builder)
        {
            builder.ToTable("RefundRequest");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.RefundRequestRefNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.RequestedBy).HasMaxLength(500).IsUnicode(false);
            builder.Property(e => e.RequestedDate).HasColumnType("datetime");
            builder.Property(e => e.TotalRefundAmount).HasPrecision(18, 2);
            builder.Property(e => e.RefundRequestStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.RefundCurrencyValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.RefundRequestTypeValue).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<RefundRequest> builder)
        {
            builder.HasMany(re => re.refundRequestAssignedOfficerHistories)
                   .WithOne(ne => ne.RefundRequest)
                   .HasForeignKey(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.refundRequestEmailHistories)
                   .WithOne(ne => ne.RefundRequest)
                   .HasForeignKey(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.refundRequestDetails)
                   .WithOne(ne => ne.RefundRequest)
                   .HasForeignKey(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.refundRequestStatusHistories)
                   .WithOne(ne => ne.RefundRequest)
                   .HasForeignKey(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.refundRequestNotes)
                   .WithOne(ne => ne.RefundRequest)
                   .HasForeignKey(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(re => re.refundRequestPayment)
                   .WithOne(ne => ne.RefundRequest)
                   .HasForeignKey<RefundRequestPayment>(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RefundRequest> builder)
        {
            builder.HasOne(x => x.refundRequestStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.RefundRequestStatusId, x.RefundRequestStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.refundCurrency)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.RefundCurrencyId, x.RefundCurrencyValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.RequestedUser)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.UserLoginId })
                   .HasForeignKey(x => new { x.RequestedBy })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}

