using Finance.Domain;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class RemittanceAllocationBatchMessageConfiguration : BaseEntityConfiguration<RemittanceAllocationBatchMessage>
    {
        public override void Configure(EntityTypeBuilder<RemittanceAllocationBatchMessage> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<RemittanceAllocationBatchMessage> builder)
        {

            builder.HasOne(re => re.RemittanceAllocationBatch)
                   .WithMany(ne => ne.remittanceAllocationBatchMessages)
                   .HasForeignKey(fk => fk.RemittanceAllocationBatchId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<RemittanceAllocationBatchMessage> builder)
        {
            //builder.HasOne(x => x.MessageType)
            //       .WithMany()
            //       .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
            //       .HasForeignKey(x => new { x.MessageTypeId, x.MessageTypeValue })
            //       .OnDelete(DeleteBehavior.NoAction)
            //       .IsRequired(false);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<RemittanceAllocationBatchMessage> entity)
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("RemittanceAllocationBatchMessage");
            entity.Property(e => e.MessageTypeValue).HasMaxLength(5);
            entity.Property(e => e.Message).HasMaxLength(1000);
        }
    }
}
