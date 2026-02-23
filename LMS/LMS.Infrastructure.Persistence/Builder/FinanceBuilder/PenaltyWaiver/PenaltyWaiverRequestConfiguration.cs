using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class PenaltyWaiverRequestConfiguration : BaseEntityConfiguration<PenaltyWaiverRequest>
    {
        public override void Configure(EntityTypeBuilder<PenaltyWaiverRequest> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<PenaltyWaiverRequest> builder)
        {
            builder.ToTable("PenaltyWaiverRequest");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.PenaltyWaiverRequestRefNo).HasMaxLength(20).IsRequired();
            builder.Property(e => e.CustomerId).IsRequired();
            builder.Property(e => e.RequestedBy).HasMaxLength(50).IsRequired();
            builder.Property(e => e.RequestedDate).IsRequired();
            builder.Property(e => e.ApprovedDate).IsRequired(false);
            builder.Property(e => e.ApprovedBy).HasMaxLength(50).IsRequired(false);
            builder.Property(e => e.StatusId).IsRequired();
            builder.Property(e => e.StatusValue).HasMaxLength(5).IsRequired();
        }
        private void ConfigureModelRelationships(EntityTypeBuilder<PenaltyWaiverRequest> builder)
        {
            // Example (if details table exists)
            // builder.HasMany(e => e.Details)
            //        .WithOne(d => d.PenaltyWaiverRequest)
            //        .HasForeignKey(d => d.PenaltyWaiverRequestId)
            //        .OnDelete(DeleteBehavior.Cascade);
        }
        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<PenaltyWaiverRequest> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired();

            builder.HasOne(x => x.RequestedByUser)
             .WithMany()
             .HasPrincipalKey(Usr => new { Usr.UserLoginId })
             .HasForeignKey(x => new { x.RequestedBy })
             .OnDelete(DeleteBehavior.NoAction)
             .IsRequired(false);

            builder.HasOne(x => x.ApprovedByUser)
                .WithMany()
                .HasPrincipalKey(Usr => new { Usr.UserLoginId })
                .HasForeignKey(x => new { x.ApprovedBy })
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired(false);
        }
    }

}
