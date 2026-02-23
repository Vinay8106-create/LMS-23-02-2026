using Galaxy.Infra.EntityConfig;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class VendorBankDetailConfiguration : BaseEntityConfiguration<VendorBankDetail>
    {
        public override void Configure(EntityTypeBuilder<VendorBankDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        public virtual void ConfigureModelProperties(EntityTypeBuilder<VendorBankDetail> builder)
        {

            builder.ToTable("VendorBankDetail");
            builder.Property(c => c.AccountNo).HasMaxLength(500);
            builder.Property(c => c.AccountTypeValue).HasMaxLength(5);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<VendorBankDetail> builder)
        {
            builder.HasOne(x => x.Account)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.AccountTypeId, x.AccountTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
