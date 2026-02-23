using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CashCounterNotesConfiguration : BaseEntityConfiguration<CashCounterNotes>
    {
        public override void Configure(EntityTypeBuilder<CashCounterNotes> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<CashCounterNotes> builder)
        {
            builder.ToTable("CashCounterNotes");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Notes).HasMaxLength(2000).IsUnicode(false);
            builder.Property(x => x.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(x => x.EnteredBy).HasMaxLength(50).IsUnicode(false);
            builder.Property(x => x.EnteredDate).HasColumnType("datetime");
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<CashCounterNotes> builder)
        {
            builder.HasOne(x => x.CashCounter)
                   .WithMany(x => x.CashCounterNotes)
                   .HasForeignKey(x => x.CashCounterId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureDescriptionProperties(EntityTypeBuilder<CashCounterNotes> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.EnteredByUserFullName)
                   .WithMany()
                   .HasPrincipalKey(Usr => new { Usr.UserLoginId })
                   .HasForeignKey(x => new { x.EnteredBy })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
