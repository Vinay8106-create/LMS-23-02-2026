using Galaxy.Infra.EntityConfig;
using LoanMasterModule.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence
{
    public class LoanMasterAmountTypeConfiguration : BaseEntityConfiguration<LoanMasterAmountType>
    {
        public override void Configure(EntityTypeBuilder<LoanMasterAmountType> builder)
        {
            ConfigureModelProperties(builder);
            ConfigureModelRelationships(builder);
            ConfigureModelDescriptionProperties(builder);
            base.Configure(builder);
        }
        private void ConfigureModelProperties(EntityTypeBuilder<LoanMasterAmountType> builder)
        {
            builder.ToTable("LoanMasterAmountType");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.EffectiveDate)
                   .HasColumnType("datetime");
            builder.Property(x => x.LoanApplicationTypeValue)
                   .HasMaxLength(5)
                   .IsUnicode(false);
            builder.Property(x => x.LoanAmountTypeRefValue)
                   .HasMaxLength(5)
                   .IsUnicode(false);
            builder.Property(x => x.InterestRate)
                   .HasPrecision(5, 2);
            builder.Property(x => x.LoanApplicationSubTypeValue)
                   .HasMaxLength(5)
                   .IsUnicode(false);
            builder.Property(x => x.MemberTypeValue)
                   .HasMaxLength(5)
                   .IsUnicode(false);
        }
        private void ConfigureModelDescriptionProperties(EntityTypeBuilder<LoanMasterAmountType> builder)
        {
            builder.HasOne(x => x.LoanAmountRefType)
                   .WithMany()
                   .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                   .HasForeignKey(x => new { x.LoanAmountTypeRefId, x.LoanAmountTypeRefValue })
                   .OnDelete(DeleteBehavior.NoAction)
                   .IsRequired(false);

            builder.HasOne(x => x.LoanApplicationType)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.LoanApplicationTypeId, x.LoanApplicationTypeValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);

            builder.HasOne(x => x.LoanApplicationSubType)
                  .WithMany()
                  .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                  .HasForeignKey(x => new { x.LoanApplicationSubTypeId, x.LoanApplicationSubTypeValue })
                  .OnDelete(DeleteBehavior.NoAction)
                  .IsRequired(false);

            builder.HasOne(x => x.MemberType)
                 .WithMany()
                 .HasPrincipalKey(cv => new { cv.ConfigId, cv.ConfigConstant })
                 .HasForeignKey(x => new { x.MemberTypeId, x.MemberTypeValue })
                 .OnDelete(DeleteBehavior.NoAction)
                 .IsRequired(false);
        }
        private void ConfigureModelRelationships(EntityTypeBuilder<LoanMasterAmountType> builder)
        {
            builder.HasOne(re => re.LoanMaster)
                   .WithMany(ne => ne.LoanMasterAmountTypes)
                   .HasForeignKey(fk => fk.LoanMasterId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}