using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace LMS.Persistence
{
    public class RefundRequestStatusHistoryConfiguration : BaseEntityConfiguration<RefundRequestStatusHistory>
    {
        public override void Configure(EntityTypeBuilder<RefundRequestStatusHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<RefundRequestStatusHistory> builder)
        {
            builder.ToTable("RefundRequestStatusHistory");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.ChangedBy).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.ChangedDate).HasColumnType("datetime");
            builder.Property(e => e.TatInHours).HasPrecision(8, 2);
            builder.Property(e => e.RefundRequestStatusValue).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<RefundRequestStatusHistory> builder)
        {

            builder.HasOne(re => re.RefundRequest)
                   .WithMany(ne => ne.refundRequestStatusHistories)
                   .HasForeignKey(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RefundRequestStatusHistory> builder)
        {
            builder.HasOne(x => x.RefundRequestStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.RefundRequestStatusId, x.RefundRequestStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.ChangedUser)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.UserLoginId })
                   .HasForeignKey(x => new { x.ChangedBy })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}

