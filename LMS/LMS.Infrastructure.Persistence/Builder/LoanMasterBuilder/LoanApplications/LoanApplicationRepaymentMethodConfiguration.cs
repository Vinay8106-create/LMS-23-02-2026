using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanApplicationRepaymentMethodConfiguration : BaseEntityConfiguration<LoanApplicationRepaymentMethod>
    {
        public override void Configure(EntityTypeBuilder<LoanApplicationRepaymentMethod> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelDescriptionProperties(builder);
            ConfigureModelRelationships(builder);
            base.Configure(builder);
        }

        private void ConfigureModelProperties(EntityTypeBuilder<LoanApplicationRepaymentMethod> builder)
        {
            builder.ToTable("LoanApplicationRepaymentMethod");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RepaymentModeValue)
                   .HasMaxLength(5);
            builder.Property(x => x.DeductionAmount)
                   .HasPrecision(18, 2);
            builder.Property(x => x.AccountNo)
                   .HasMaxLength(20);
            builder.Property(x => x.AccountTypeValue)
                   .HasMaxLength(5);
            builder.Property(x => x.NameInBank)
                   .HasMaxLength(500);
            builder.Property(x => x.MemberConsent)
                   .HasColumnType("char(1)")
                   .IsRequired();
        }

        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanApplicationRepaymentMethod> builder)
        {
            builder.HasOne(x => x.RepaymentMode)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.RepaymentModeId, x.RepaymentModeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.Account)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.AccountTypeId, x.AccountTypeValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);
        }

        private void ConfigureModelRelationships(EntityTypeBuilder<LoanApplicationRepaymentMethod> builder)
        {
            builder.HasOne(re => re.LoanApplication)
                   .WithMany(ne => ne.LoanApplicationRepaymentMethods)
                   .HasForeignKey(fk => fk.LoanApplicationId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
