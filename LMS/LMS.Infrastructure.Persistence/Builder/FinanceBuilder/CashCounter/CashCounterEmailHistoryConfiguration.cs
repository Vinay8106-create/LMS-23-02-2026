using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CashCounterEmailHistoryConfiguration : BaseEntityConfiguration<CashCounterEmailHistory>
    {
        public override void Configure(EntityTypeBuilder<CashCounterEmailHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<CashCounterEmailHistory> builder)
        {
            builder.HasKey(x => x.Id);
            builder.ToTable("CashCounterEmailHistory");
            builder.Property(x => x.SentBy).HasMaxLength(20).IsUnicode(false);
            builder.Property(x => x.SentDate).HasColumnType("datetime");
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<CashCounterEmailHistory> builder)
        {
            builder.HasOne(x => x.CashCounter)
                   .WithMany(x => x.CashCounterEmailHistories)
                   .HasForeignKey(x => x.CashCounterId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .IsRequired(true);
        }
    }
}
