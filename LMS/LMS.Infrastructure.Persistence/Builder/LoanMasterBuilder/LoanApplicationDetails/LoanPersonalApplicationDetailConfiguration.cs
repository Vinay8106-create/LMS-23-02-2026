using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanPersonalApplicationDetailConfiguration : BaseEntityConfiguration<LoanPersonalApplicationDetail>
    {
        public override void Configure(EntityTypeBuilder<LoanPersonalApplicationDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanPersonalApplicationDetail> builder)
        {
            builder.ToTable("LoanPersonalApplicationDetail");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RequiredForValue).HasMaxLength(5);
            builder.Property(x => x.PurposeTypeValue).HasMaxLength(5);
            builder.Property(x => x.RequiredAmount).HasPrecision(18, 2);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanPersonalApplicationDetail> builder)
        {
            builder.HasOne(x => x.RequiredFor)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.RequiredForId, x.RequiredForValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Purpose)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.PurposeTypeId, x.PurposeTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanPersonalApplicationDetail> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanPersonalApplicationDetails)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
