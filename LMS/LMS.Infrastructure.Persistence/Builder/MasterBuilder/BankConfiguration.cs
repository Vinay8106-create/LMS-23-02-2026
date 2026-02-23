using Galaxy.Infra.EntityConfig;
using Master.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class BankConfiguration : BaseEntityConfiguration<Bank>
    {
        public override void Configure(EntityTypeBuilder<Bank> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<Bank> builder)
        {
            builder.ToTable("Bank");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.BankName).HasMaxLength(500);
            builder.Property(x => x.BankCode).HasMaxLength(20);
            builder.Property(x => x.BranchName).HasMaxLength(500);
            builder.Property(x => x.StatusValue).HasMaxLength(5);
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<Bank> builder)
        {
            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.StatusId, x.StatusValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }
    }
}
