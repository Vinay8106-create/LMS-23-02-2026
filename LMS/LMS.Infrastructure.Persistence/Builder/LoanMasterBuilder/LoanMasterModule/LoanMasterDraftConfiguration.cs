using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMasterDraftConfiguration : BaseEntityConfiguration<LoanMasterDraft>
    {
        public override void Configure(EntityTypeBuilder<LoanMasterDraft> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanMasterDraft> builder)
        {
            builder.HasKey(l => l.Id);
            builder.ToTable("LoanMasterDraft");
            builder.Property(l => l.LoanCode).HasMaxLength(10).IsUnicode(true);
            builder.Property(l => l.EffectiveDate).HasColumnType("datetime");
            builder.Property(l => l.DraftStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.LoanMasterStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.LoanTypeValue).HasMaxLength(5).IsUnicode(false);

        }
        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanMasterDraft> builder)
        {
            builder.HasOne(x => x.DraftStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.DraftStatusId, x.DraftStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.LoanMasterStatus)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.LoanMasterStatusId, x.LoanMasterStatusValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);

            builder.HasOne(x => x.LoanType)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.LoanTypeId, x.LoanTypeValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMasterDraft> builder)
        {
            builder.HasMany(re => re.LoanMasterDraftAssignedOfficers)
                   .WithOne(ne => ne.LoanMasterDraft)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.LoanMasterCheckListDrafts)
                   .WithOne(ne => ne.LoanMasterDraft)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.LoanMasterDocumentDrafts)
                   .WithOne(ne => ne.LoanMasterDraft)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.LoanMasterDraftDetails)
                   .WithOne(ne => ne.LoanMasterDraft)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.LoanMasterDraftNotes)
                   .WithOne(ne => ne.LoanMasterDraft)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.LoanMasterFeeDrafts)
                   .WithOne(ne => ne.LoanMasterDraft)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.LoanMasterDraftStatusHistories)
                   .WithOne(ne => ne.LoanMasterDraft)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.LoanMasterAmountTypeDrafts)
                   .WithOne(ne => ne.LoanMasterDraft)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
