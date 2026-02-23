using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMasterDocumentDraftConfiguration : BaseEntityConfiguration<LoanMasterDocumentDraft>
    {
        public override void Configure(EntityTypeBuilder<LoanMasterDocumentDraft> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanMasterDocumentDraft> builder)
        {
            builder.HasKey(l => l.Id);
            builder.ToTable("LoanMasterDocumentDraft");
            builder.Property(l => l.LoanApplicationTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.DocumentTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.EffectiveDate).HasColumnType("datetime");
            builder.Property(l => l.IsMandatory).HasMaxLength(1).IsUnicode(false);
            builder.Property(l => l.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.LoanApplicationSubTypeValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.MemberTypeValue).HasMaxLength(5).IsUnicode(false);

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanMasterDocumentDraft> builder)
        {
            builder.HasOne(x => x.LoanApplicationType)
                 .WithMany()
                 .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                 .HasForeignKey(x => new { x.LoanApplicationTypeId, x.LoanApplicationTypeValue })
                 .OnDelete(DeleteBehavior.NoAction)
                 .IsRequired(false);

            builder.HasOne(x => x.DocumentType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.DocumentTypeId, x.DocumentTypeValue })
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

            builder.HasOne(x => x.StatusType)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMasterDocumentDraft> builder)
        {
            builder.HasOne(re => re.LoanMasterDraft)
                   .WithMany(ne => ne.LoanMasterDocumentDrafts)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
