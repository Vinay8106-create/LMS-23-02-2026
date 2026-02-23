using Galaxy.Infra.EntityConfig;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class AddressConfiguration : BaseEntityConfiguration<Address>
    {
        public override void Configure(EntityTypeBuilder<Address> builder)
        {
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        public virtual void ConfigureModelProperties(EntityTypeBuilder<Address> builder)
        {
            builder.ToTable("Address");

            builder.Property(a => a.Line1).HasMaxLength(200);

            builder.Property(a => a.Line2).HasMaxLength(200);

            builder.Property(a => a.Line3).HasMaxLength(200);

            builder.Property(a => a.ProvinceValue).HasMaxLength(5);

            builder.Property(a => a.IsLandValue).HasMaxLength(5);

            builder.Property(a => a.VillageValue).HasMaxLength(5);

            builder.Property(a => a.LocationValue).HasMaxLength(5);

            builder.Property(a => a.AreaValue).HasMaxLength(5);

            builder.Property(a => a.PostBoxNo).HasMaxLength(20);

        }

        public virtual void ConfigureModelDescriptionProperties(EntityTypeBuilder<Address> builder)
        {

            builder.HasOne(a => a.Province)

                .WithMany()

                .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })

                .HasForeignKey(a => new { a.ProvinceId, a.ProvinceValue })

                .OnDelete(DeleteBehavior.NoAction)

                .IsRequired(false);

            builder.HasOne(a => a.IsLand)

                .WithMany()

                .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })

                .HasForeignKey(a => new { a.IsLandId, a.IsLandValue })

                .OnDelete(DeleteBehavior.NoAction)

                .IsRequired(false);

            builder.HasOne(a => a.Village)

                .WithMany()

                .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })

                .HasForeignKey(a => new { a.VillageId, a.VillageValue })

                .OnDelete(DeleteBehavior.NoAction)

                .IsRequired(false);

            builder.HasOne(a => a.Location)

                .WithMany()

                .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })

                .HasForeignKey(a => new { a.LocationId, a.LocationValue })

                .OnDelete(DeleteBehavior.NoAction)

                .IsRequired(false);

            builder.HasOne(a => a.Area)

                .WithMany()

                .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })

                .HasForeignKey(a => new { a.AreaId, a.AreaValue })

                .OnDelete(DeleteBehavior.NoAction)

                .IsRequired(false);
        }
    }
}

