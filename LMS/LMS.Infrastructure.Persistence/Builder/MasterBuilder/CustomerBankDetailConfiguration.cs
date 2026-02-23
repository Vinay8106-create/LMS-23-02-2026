using Galaxy.Infra.EntityConfig;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class CustomerBankDetailConfiguration : BaseEntityConfiguration<CustomerBankDetail>
    {
        public override void Configure(EntityTypeBuilder<CustomerBankDetail> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<CustomerBankDetail> builder)
        {
            builder.ToTable("CustomerBankDetail");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AccountNo).HasMaxLength(500);
            builder.Property(x => x.AccountTypeValue).HasMaxLength(20);
        }
        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<CustomerBankDetail> builder)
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
