using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace LMS.Persistence
{
    public class CreditMemoNotesConfiguration : BaseEntityConfiguration<CreditMemoNotes>
    {
        public override void Configure(EntityTypeBuilder<CreditMemoNotes> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<CreditMemoNotes> builder)
        {
            builder.ToTable("CreditMemoNotes");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.EnteredBy).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.CreditMemoStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.EnteredDate).HasColumnType("datetime");
            builder.Property(e => e.Notes).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<CreditMemoNotes> builder)
        {
            builder.HasOne(re => re.CreditMemo)
                   .WithMany(ne => ne.CreditMemoNotes)
                   .HasForeignKey(fk => fk.CreditMemoId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<CreditMemoNotes> builder)
        {
            builder.HasOne(x => x.CreditMemoStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.CreditMemoStatusId, x.CreditMemoStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Entereduser)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.UserLoginId })
                  .HasForeignKey(x => new { x.EnteredBy })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
        }
    }
}

