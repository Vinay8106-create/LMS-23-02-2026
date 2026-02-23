using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMasterFeeDraftConfiguration : BaseEntityConfiguration<LoanMasterFeeDraft>
    {
        public override void Configure(EntityTypeBuilder<LoanMasterFeeDraft> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanMasterFeeDraft> builder)
        {
            builder.HasKey(l => l.Id);
            builder.ToTable("LoanMasterFeeDraft");
            builder.Property(l => l.LoanApplicationTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.FeeCategoryValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.FrequencyTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.FeeAmount).HasPrecision(5, 2);
            builder.Property(l => l.FeePercentage).HasPrecision(5, 2);
            builder.Property(l => l.EffectiveDate).HasColumnType("datetime");
            builder.Property(l => l.LoanApplicationSubTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.MemberTypeValue).HasMaxLength(5).IsUnicode(false);

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanMasterFeeDraft> builder)
        {
            builder.HasOne(x => x.LoanApplicationType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LoanApplicationTypeId, x.LoanApplicationTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.FeeCategory)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.FeeCategoryId, x.FeeCategoryValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);

            builder.HasOne(x => x.FrequencyType)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.FrequencyTypeId, x.FrequencyTypeValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
            builder.HasOne(x => x.LoanApplicationSubType)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.LoanApplicationSubTypeId, x.LoanApplicationSubTypeValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
            builder.HasOne(x => x.MemberType)
                 .WithMany()
                 .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                 .HasForeignKey(x => new { x.MemberTypeId, x.MemberTypeValue })
                 .OnDelete(DeleteBehavior.NoAction)
                 .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMasterFeeDraft> builder)
        {
            builder.HasOne(re => re.LoanMasterDraft)
                   .WithMany(ne => ne.LoanMasterFeeDrafts)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}