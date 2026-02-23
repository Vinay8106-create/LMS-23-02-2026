using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class RemittanceAllocationBatchStatusHistoryConfiguration : BaseEntityConfiguration<RemittanceAllocationBatchStatusHistory>
    {
        public override void Configure(EntityTypeBuilder<RemittanceAllocationBatchStatusHistory> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<RemittanceAllocationBatchStatusHistory> builder)
        {

            builder.HasOne(re => re.RemittanceAllocationBatch)
                   .WithMany(ne => ne.remittanceAllocationBatchStatusHistory)
                   .HasForeignKey(fk => fk.RemittanceAllocationBatchId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RemittanceAllocationBatchStatusHistory> builder)
        {
            //builder.HasOne(x => x.Status)
            //       .WithMany()
            //       .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
            //       .HasForeignKey(x => new { x.StatusId, x.StatusValue })
            //       .OnDelete(DeleteBehavior.NoAction)
            //       .IsRequired(false);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<RemittanceAllocationBatchStatusHistory> entity)
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("RemittanceAllocationBatchStatusHistory");
            entity.Property(e => e.ChangedBy).HasMaxLength(50);
            entity.Property(e => e.ChangedDate).HasColumnType("datetime");
            entity.Property(e => e.StatusValue).HasMaxLength(5);
        }
    }
}
