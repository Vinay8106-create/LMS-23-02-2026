using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationAssetsConfiguration : BaseEntityConfiguration<LoanApplicationAssets>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationAssets> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationAssets> builder)
        {
            builder.ToTable("LoanApplicationAssets");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.HousePropertyAmount)
                   .HasPrecision(12, 2);
            builder.Property(x => x.MotorVehiclesAmount)
                   .HasPrecision(12, 2);
            builder.Property(x => x.FurnitureHouseholdAmount)
                   .HasPrecision(12, 2);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationAssets> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationAssets)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
