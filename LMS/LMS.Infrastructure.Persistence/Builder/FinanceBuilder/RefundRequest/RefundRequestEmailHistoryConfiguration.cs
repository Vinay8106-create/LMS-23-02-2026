using Finance.Domain;
using Galaxy.Domain.Models;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class RefundRequestEmailHistoryConfiguration : BaseEntityConfiguration<RefundRequestEmailHistory>
    {
        public override void Configure(EntityTypeBuilder<RefundRequestEmailHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<RefundRequestEmailHistory> builder)
        {
            builder.ToTable("RefundRequestEmailHistory");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.SentBy).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.SentDate).HasColumnType("datetime");
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<RefundRequestEmailHistory> builder)
        {

            builder.HasOne(re => re.RefundRequest)
                   .WithMany(ne => ne.refundRequestEmailHistories)
                   .HasForeignKey(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(re => re.CommunicationTracking)
                   .WithOne()
                   .HasPrincipalKey<CommunicationTracking>(re => new { re.Id })
                   .HasForeignKey<RefundRequestEmailHistory>(x => new { x.CommunicationTrackingId })
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RefundRequestEmailHistory> builder)
        {
            builder.HasOne(x => x.SendUser)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.UserLoginId })
                   .HasForeignKey(x => new { x.SentBy })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
