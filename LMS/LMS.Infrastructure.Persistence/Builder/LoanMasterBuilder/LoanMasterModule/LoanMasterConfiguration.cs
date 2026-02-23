using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMasterConfiguration : BaseEntityConfiguration<LoanMaster>
    {
        public override void Configure(EntityTypeBuilder<LoanMaster> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanMaster> builder)
        {
            builder.HasKey(l => l.Id);
            builder.ToTable("LoanMaster");
            builder.Property(l => l.LoanCode).HasMaxLength(10).IsUnicode(true);
            builder.Property(l => l.EffectiveDate).HasColumnType("datetime");
            builder.Property(l => l.LoanMasterStatusValue).HasMaxLength(5).IsUnicode(false);
            builder.Property(l => l.LoanTypeValue).HasMaxLength(5).IsUnicode(false);

        }
        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanMaster> builder)
        {
            builder.HasOne(x => x.LoanMasterStatus)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LoanMasterStatusId, x.LoanMasterStatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
            builder.HasOne(x => x.LoanType)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.LoanTypeId, x.LoanTypeValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);
        }
        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMaster> builder)
        {
            builder.HasMany(re => re.LoanMasterCheckLists)
                   .WithOne(ne => ne.LoanMaster)
                   .HasForeignKey(fk => fk.LoanMasterId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.LoanMasterDocuments)
                   .WithOne(ne => ne.LoanMaster)
                   .HasForeignKey(fk => fk.LoanMasterId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.LoanMasterDetails)
                   .WithOne(ne => ne.LoanMaster)
                   .HasForeignKey(fk => fk.LoanMasterId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(re => re.LoanMasterFees)
                   .WithOne(ne => ne.LoanMaster)
                   .HasForeignKey(fk => fk.LoanMasterId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
