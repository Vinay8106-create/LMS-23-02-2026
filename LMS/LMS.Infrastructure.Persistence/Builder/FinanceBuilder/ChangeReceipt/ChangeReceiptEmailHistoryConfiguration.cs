using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class ChangeReceiptEmailHistoryConfiguration : BaseEntityConfiguration<ChangeReceiptEmailHistory>
    {
        public override void Configure(EntityTypeBuilder<ChangeReceiptEmailHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<ChangeReceiptEmailHistory> builder)
        {
            builder.ToTable("ChangeReceiptEmailHistory");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.SentBy).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.SentDate).HasColumnType("datetime");
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<ChangeReceiptEmailHistory> builder)
        {
            builder.HasOne(e => e.ChangeReceipt)
                   .WithMany(r => r.ChangeReceiptEmailHistories)
                   .HasForeignKey(e => e.ChangeReceiptId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.CommunicationTracking)
                   .WithMany()
                   .HasForeignKey(e => e.CommunicationTrackingId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
