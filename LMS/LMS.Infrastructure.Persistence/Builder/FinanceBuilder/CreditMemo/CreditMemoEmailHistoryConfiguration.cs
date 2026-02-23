using Finance.Domain;
using Galaxy.Domain.Models;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CreditMemoEmailHistoryConfiguration : BaseEntityConfiguration<CreditMemoEmailHistory>
    {
        public override void Configure(EntityTypeBuilder<CreditMemoEmailHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<CreditMemoEmailHistory> builder)
        {
            builder.ToTable("CreditMemoEmailHistory");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.SentBy).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.SentDate).HasColumnType("datetime");
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<CreditMemoEmailHistory> builder)
        {
            builder.HasOne(re => re.CreditMemo)
                   .WithMany(ne => ne.CreditMemoEmailHistories)
                   .HasForeignKey(fk => fk.CreditMemoId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<CreditMemoEmailHistory> builder)
        {
            builder.HasOne(re => re.CommunicationTracking)
                .WithOne()
                .HasPrincipalKey<CommunicationTracking>(re => new { re.Id })
                .HasForeignKey<CreditMemoEmailHistory>(x => new { x.CommunicationTrackingId })
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.SendUser)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.UserLoginId })
                  .HasForeignKey(x => new { x.SentBy })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);

        }
    }
}


