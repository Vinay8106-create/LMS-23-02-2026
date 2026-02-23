using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class PenaltyWaiverRequestDocumentConfiguration : BaseEntityConfiguration<PenaltyWaiverRequestDocument>
    {
        public override void Configure(EntityTypeBuilder<PenaltyWaiverRequestDocument> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<PenaltyWaiverRequestDocument> builder)
        {
            builder.ToTable("PenaltyWaiverRequestDocument");

            builder.Property(e => e.PenaltyWaiverRequestId).IsRequired();
            builder.Property(e => e.DocumentId).IsRequired();
            builder.Property(e => e.DocumentTypeId).IsRequired();
            builder.Property(e => e.DocumentTypeValue).HasMaxLength(5).IsUnicode(false).IsRequired();
            builder.Property(e => e.IsMandatory).HasMaxLength(1).IsUnicode(false).IsRequired(false);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<PenaltyWaiverRequestDocument> builder)
        {
            builder.HasOne(x => x.DocumentType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.DocumentTypeId, x.DocumentTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired();
        }
    }
}
