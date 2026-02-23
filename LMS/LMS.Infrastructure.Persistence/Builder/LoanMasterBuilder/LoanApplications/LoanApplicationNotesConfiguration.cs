using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationNotesConfiguration : BaseEntityConfiguration<LoanApplicationNotes>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationNotes> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationNotes> builder)
        {
            builder.ToTable("LoanApplicationNotes");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Notes);
            builder.Property(x => x.StatusValue)
                   .HasMaxLength(5);
            builder.Property(x => x.EnteredBy)
                   .HasMaxLength(50);
            builder.Property(x => x.EnteredDate)
                   .HasColumnType("datetime")
                   .IsRequired();
        }
        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicationNotes> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationNotes> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationNotes)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
