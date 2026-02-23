
using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class RemittanceAllocationConfiguration : BaseEntityConfiguration<RemittanceAllocation>
    {
        public override void Configure(EntityTypeBuilder<RemittanceAllocation> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }
        private void ConfigureModelProperties(EntityTypeBuilder<RemittanceAllocation> builder)
        {
            builder.ToTable("RemittanceAllocation");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.ToReferenceValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.AllocationDate).HasColumnType("datetime");
            builder.Property(e => e.AllocatedAmount).HasPrecision(18, 2);
        }
        private void ConfigureModelRelationships(EntityTypeBuilder<RemittanceAllocation> builder)
        {

            builder.HasOne(re => re.RemittanceAllocationBatch)
                   .WithMany(ne => ne.RemittanceAllocations)
                   .HasForeignKey(fk => fk.RemittanceAllocationBatchId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RemittanceAllocation> builder)
        {
            builder.HasOne(x => x.ToReference)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.ToReferenceId, x.ToReferenceValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
