using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMasterDraftEmailHistoryConfiguration : BaseEntityConfiguration<LoanMasterDraftEmailHistory>
    {
        public override void Configure(EntityTypeBuilder<LoanMasterDraftEmailHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanMasterDraftEmailHistory> builder)
        {
            builder.ToTable("LoanMasterDraftEmailHistory");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.SentBy)
                   .HasMaxLength(20)
                   .IsUnicode(false);
            builder.Property(x => x.SentDate)
                   .HasColumnType("datetime");
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMasterDraftEmailHistory> builder)
        {
            builder.HasOne(re => re.LoanMasterDraft)
                   .WithMany(ne => ne.LoanMasterDraftEmailHistories)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
