using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanVehicleApplicationDetailConfiguration : BaseEntityConfiguration<LoanVehicleApplicationDetail>
    {
        public override void Configure(EntityTypeBuilder<LoanVehicleApplicationDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanVehicleApplicationDetail> builder)
        {
            builder.ToTable("LoanVehicleApplicationDetail");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.LoanPurposeTypeValue).HasMaxLength(5);
            builder.Property(x => x.VehicleTypeValue).HasMaxLength(5);
            builder.Property(x => x.VehicleManufacturerName).HasMaxLength(200);
            builder.Property(x => x.VehicleMakeName).HasMaxLength(100);
            builder.Property(x => x.VehicleModelName).HasMaxLength(100);
            builder.Property(x => x.VehicleVariantName).HasMaxLength(100);
            builder.Property(x => x.ManufacturedDate).HasColumnType("datetime");
            builder.Property(x => x.VehicleCategoryValue).HasMaxLength(5);
            builder.Property(x => x.ChassisNo).HasMaxLength(100);
            builder.Property(x => x.DealerName).HasMaxLength(200);
            builder.Property(x => x.DealerCode).HasMaxLength(20);
            builder.Property(x => x.VehicleCost).HasPrecision(18, 2);
            builder.Property(x => x.InsuranceCost).HasPrecision(18, 2);
            builder.Property(x => x.RoadTax).HasPrecision(18, 2);
            builder.Property(x => x.AccessoriesCost).HasPrecision(18, 2);
            builder.Property(x => x.OtherCost).HasPrecision(18, 2);
            builder.Property(x => x.OtherCostReason).HasMaxLength(250);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanVehicleApplicationDetail> builder)
        {
            builder.HasOne(x => x.Vehicle)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.VehicleTypeId, x.VehicleTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.LoanPurpose)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LoanPurposeTypeId, x.LoanPurposeTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.VehicleCategory)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.VehicleCategoryId, x.VehicleCategoryValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanVehicleApplicationDetail> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanVehicleApplicationDetails)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
