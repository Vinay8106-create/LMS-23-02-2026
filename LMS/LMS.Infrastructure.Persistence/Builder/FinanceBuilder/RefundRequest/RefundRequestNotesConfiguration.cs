using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class RefundRequestNotesConfiguration : BaseEntityConfiguration<RefundRequestNotes>
    {
        public override void Configure(EntityTypeBuilder<RefundRequestNotes> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);

        }
        private void ConfigureModelProperties(EntityTypeBuilder<RefundRequestNotes> builder)
        {
            builder.ToTable("RefundRequestNotes");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.EnteredBy).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.Notes).IsUnicode(false);
            builder.Property(e => e.EnteredDate).HasColumnType("datetime");
            builder.Property(e => e.RefundRequestStatusValue).HasMaxLength(5).IsUnicode(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<RefundRequestNotes> builder)
        {

            builder.HasOne(re => re.RefundRequest)
                   .WithMany(ne => ne.refundRequestNotes)
                   .HasForeignKey(fk => fk.RefundRequestId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RefundRequestNotes> builder)
        {
            builder.HasOne(x => x.RefundRequestStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.RefundRequestStatusId, x.RefundRequestStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.EnteredByUSer)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.UserLoginId })
                   .HasForeignKey(x => new { x.EnteredBy })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}

