using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMasterDraftStatusHistoryConfiguration : BaseEntityConfiguration<LoanMasterDraftStatusHistory>
    {
        public override void Configure(EntityTypeBuilder<LoanMasterDraftStatusHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanMasterDraftStatusHistory> builder)
        {
            builder.HasKey(l => l.Id);
            builder.ToTable("LoanMasterDraftStatusHistory");
            builder.Property(l => l.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.ChangedBy).HasMaxLength(50).IsUnicode(true);
            builder.Property(l => l.ChangedDate).HasColumnType("datetime");
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanMasterDraftStatusHistory> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMasterDraftStatusHistory> builder)
        {
            builder.HasOne(re => re.LoanMasterDraft)
                   .WithMany(ne => ne.LoanMasterDraftStatusHistories)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}