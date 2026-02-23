using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMasterDraftNotesConfiguration : BaseEntityConfiguration<LoanMasterDraftNotes>
    {
        public override void Configure(EntityTypeBuilder<LoanMasterDraftNotes> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanMasterDraftNotes> builder)
        {
            builder.ToTable("LoanMasterDraftNotes");
            builder.HasKey(l => l.Id);
            builder.Property(n => n.Notes).HasMaxLength(500).IsUnicode(true);
            builder.Property(n => n.EnteredBy).HasMaxLength(50).IsUnicode(true);
            builder.Property(n => n.EnteredDate).HasColumnType("datetime");
            builder.Property(n => n.StatusValue).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanMasterDraftNotes> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMasterDraftNotes> builder)
        {
            builder.HasOne(re => re.LoanMasterDraft)
                   .WithMany(ne => ne.LoanMasterDraftNotes)
                   .HasForeignKey(fk => fk.LoanMasterDraftId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
