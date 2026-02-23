using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class RemittanceAllocationBatchConfiguration : BaseEntityConfiguration<RemittanceAllocationBatch>
    {
        public override void Configure(EntityTypeBuilder<RemittanceAllocationBatch> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }
        private void ConfigureModelRelationships(EntityTypeBuilder<RemittanceAllocationBatch> builder)
        {

            builder.HasMany(re => re.remittanceAllocationBatchMessages)
                   .WithOne(ne => ne.RemittanceAllocationBatch)
                   .HasForeignKey(fk => fk.RemittanceAllocationBatchId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.remittanceAllocationBatchStatusHistory)
                   .WithOne(ne => ne.RemittanceAllocationBatch)
                   .HasForeignKey(fk => fk.RemittanceAllocationBatchId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RemittanceAllocationBatch> builder)
        {
            //builder.HasOne(x => x.Status)
            //       .WithMany()
            //       .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
            //       .HasForeignKey(x => new { x.statusId, x.StatusValue })
            //       .OnDelete(DeleteBehavior.NoAction)
            //       .IsRequired(false);

            //builder.HasOne(x => x.Mode)
            //      .WithMany()
            //      .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
            //      .HasForeignKey(x => new { x.ModeId, x.ModeValue })
            //      .OnDelete(DeleteBehavior.NoAction)
            //      .IsRequired(false);
        }
        private void ConfigureModelProperties(EntityTypeBuilder<RemittanceAllocationBatch> builder)
        {
            builder.ToTable("RemittanceAllocationBatch");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.BatchRefNo).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.BatchRunDate).HasColumnType("datetime");
            builder.Property(e => e.StatusValue).HasMaxLength(5);
            builder.Property(e => e.ModeValue).HasMaxLength(5);
        }
    }
}
