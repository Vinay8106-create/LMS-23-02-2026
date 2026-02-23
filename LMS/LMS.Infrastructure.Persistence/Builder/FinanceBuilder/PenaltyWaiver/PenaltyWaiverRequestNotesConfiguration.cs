using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class PenaltyWaiverRequestNotesConfiguration : BaseEntityConfiguration<PenaltyWaiverRequestNotes>
    {
        public override void Configure(EntityTypeBuilder<PenaltyWaiverRequestNotes> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<PenaltyWaiverRequestNotes> builder)
        {
            builder.ToTable("PenaltyWaiverRequestNotes");

            builder.Property(e => e.PenaltyWaiverRequestId).IsRequired();
            builder.Property(e => e.Notes).HasMaxLength(500).IsUnicode(true).IsRequired();
            builder.Property(e => e.StatusId).IsRequired();
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsUnicode(false).IsRequired();
            builder.Property(e => e.EnteredBy).HasMaxLength(50).IsUnicode(false).IsRequired();
            builder.Property(e => e.EnteredOn).HasColumnType("datetime").IsRequired();
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<PenaltyWaiverRequestNotes> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired();
        }
    }
}
