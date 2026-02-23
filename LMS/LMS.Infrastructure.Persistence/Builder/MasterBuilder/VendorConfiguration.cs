using Galaxy.Infra.EntityConfig;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class VendorConfiguration : BaseEntityConfiguration<Vendor>
    {
        public override void Configure(EntityTypeBuilder<Vendor> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        public virtual void ConfigureModelProperties(EntityTypeBuilder<Vendor> builder)
        {

            builder.ToTable("Vendor");
            builder.Property(c => c.VendorName).HasMaxLength(250);
            builder.Property(c => c.ContactNo).HasMaxLength(20);
            builder.Property(c => c.TinNumber).HasMaxLength(20);
            builder.Property(c => c.StatusValue).HasMaxLength(5);
            builder.Property(c => c.VendorTypeValue).HasMaxLength(5);
            builder.Property(c => c.VendorSubTypeValue).HasMaxLength(5);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<Vendor> builder)
        {
            builder.HasOne(x => x.VendorType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.VendorTypeId, x.VendorTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.VendorSubType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.VendorSubTypeId, x.VendorSubTypeValue })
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
