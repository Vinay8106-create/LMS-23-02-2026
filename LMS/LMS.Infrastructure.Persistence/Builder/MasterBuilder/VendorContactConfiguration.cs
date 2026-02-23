using Galaxy.Infra.EntityConfig;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class VendorContactConfiguration : BaseEntityConfiguration<VendorContact>
    {
        public override void Configure(EntityTypeBuilder<VendorContact> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        public virtual void ConfigureModelProperties(EntityTypeBuilder<VendorContact> builder)
        {

            builder.ToTable("VendorContact");
            builder.Property(c => c.FirstName).HasMaxLength(250);
            builder.Property(c => c.LastName).HasMaxLength(250);
            builder.Property(c => c.ContactNo).HasMaxLength(20);
            builder.Property(c => c.StatusValue).HasMaxLength(5);
            builder.Property(c => c.DesignationValue).HasMaxLength(5);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<VendorContact> builder)
        {
            builder.HasOne(x => x.Designation)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.DesignationId, x.DesignationValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}

