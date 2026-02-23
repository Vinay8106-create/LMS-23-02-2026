using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class ChangeReceiptNotesConfiguration : BaseEntityConfiguration<ChangeReceiptNotes>
    {
        public override void Configure(EntityTypeBuilder<ChangeReceiptNotes> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<ChangeReceiptNotes> builder)
        {
            builder.ToTable("ChangeReceiptNotes");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Notes).IsUnicode(true);
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.EnteredBy).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.EnteredDate).HasColumnType("datetime");
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<ChangeReceiptNotes> builder)
        {
            builder.HasOne(e => e.ChangeReceipt)
                   .WithMany(r => r.ChangeReceiptNotes)
                   .HasForeignKey(e => e.ChangeReceiptId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<ChangeReceiptNotes> builder)
        {
            builder.HasOne(e => e.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(e => new { e.StatusId, e.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
